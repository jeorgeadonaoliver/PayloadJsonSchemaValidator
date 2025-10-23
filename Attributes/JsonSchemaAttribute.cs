namespace Payload_JsonSchema_Validator.Attributes
{
    public class JsonSchemaAttribute : Attribute
    {
        public string SchemaPath { get; }

        public JsonSchemaAttribute(string schemaPath)
        {
            // A simple check to ensure the path isn't empty
            if (string.IsNullOrWhiteSpace(schemaPath))
            {
                throw new ArgumentException("Schema path cannot be null or empty.", nameof(schemaPath));
            }
            SchemaPath = schemaPath;
        }
    }
}
