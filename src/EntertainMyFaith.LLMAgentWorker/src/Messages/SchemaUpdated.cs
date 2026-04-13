namespace Worker.Tasks.Messages;

/// <summary>
/// Signal from API to worker that OpenAPI schema has been updated
/// </summary>
public record SchemaUpdated(string SchemaUrl);
