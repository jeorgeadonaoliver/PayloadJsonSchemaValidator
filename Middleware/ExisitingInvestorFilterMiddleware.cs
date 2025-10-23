using Json.Schema;
using Payload_JsonSchema_Validator.Attributes;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Payload_JsonSchema_Validator.Middleware;

public class ExisitingInvestorFilterMiddleware
{
    public class JsonSchemaValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public JsonSchemaValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var endpoint = context.GetEndpoint();
            var schemaAttr = endpoint?.Metadata.GetMetadata<JsonSchemaAttribute>();

            if (schemaAttr == null)
            {
                await _next(context);
                return;
            }

            context.Request.EnableBuffering();
            using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            if (string.IsNullOrWhiteSpace(body))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsJsonAsync(new
                {
                    message = "Request body is empty."
                });
                return;
            }

            JsonNode jsonNode;
            try
            {
                jsonNode = JsonNode.Parse(body);
            }
            catch (JsonException ex)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsJsonAsync(new
                {
                    message = "Invalid JSON format.",
                    error = ex.Message
                });
                return;
            }

            var schemaText = await File.ReadAllTextAsync(schemaAttr.SchemaPath);
            var schema = JsonSchema.FromText(schemaText);

            var result = schema.Evaluate(jsonNode, new EvaluationOptions
            {
                RequireFormatValidation = true,
                OutputFormat = OutputFormat.Hierarchical
            });

            if (!result.IsValid)
            {
                var errors = result.Details
                    .Where(d => !d.IsValid)
                    .Select(d => new
                    {
                        Path = d.InstanceLocation.ToString(),
                        Error = d.Errors
                    });

                context.Response.StatusCode = 400;
                await context.Response.WriteAsJsonAsync(new
                {
                    message = "JSON Schema validation failed.",
                    errors
                });
                return;
            }

            await _next(context);
        }
    }

}
