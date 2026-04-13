
using System.Text.Json.Serialization;

namespace Models.Agent.Results;

public record AgentRejection
{
    [JsonPropertyName("RejectionReason")]
    public required string RejectionReason {get; init;}
}
