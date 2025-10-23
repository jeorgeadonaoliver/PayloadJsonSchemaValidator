using Json.Schema;
using System.Collections.Concurrent;

namespace Payload_JsonSchema_Validator.Service
{
    public class JsonSchemaCacheService
    {
        // Use a thread-safe dictionary to store compiled schemas
        private readonly ConcurrentDictionary<string, JsonSchema> _schemaCache = new();
        private readonly IWebHostEnvironment _environment;

        public JsonSchemaCacheService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<JsonSchema> GetOrAddSchemaAsync(string schemaPath)
        {
            // Try to get from cache
            if (_schemaCache.TryGetValue(schemaPath, out var cachedSchema))
            {
                return cachedSchema;
            }

            // If not found, load and compile
            var fullPath = Path.Combine(_environment.ContentRootPath, schemaPath);

            // Ensure file exists before attempting to read
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException($"JSON Schema file not found at: {fullPath}");
            }

            var schemaText = await File.ReadAllTextAsync(fullPath);
            var schema = JsonSchema.FromText(schemaText);

            // Add to cache for future requests
            _schemaCache.TryAdd(schemaPath, schema);

            return schema;
        }
    }
}
