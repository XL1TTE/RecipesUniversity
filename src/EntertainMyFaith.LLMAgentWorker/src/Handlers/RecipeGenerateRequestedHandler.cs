using System.Text.Json;
using JasperFx.Core;
using Models.Agent.Results;
using Polly.Fallback;
using Wolverine.Attributes;
using Wolverine.ErrorHandling;
using Wolverine.Runtime.Handlers;
using Worker.Extensions;
using Worker.Loggers;
using Worker.Services;
using Worker.Tasks.Messages;

namespace Worker.Tasks.Handlers;

[WolverineHandler]
public static class RecipeGenerateRequestedHandler
{
  public static void Configure(HandlerChain chain)
  {
    chain.OnException<Exception>()
        .RetryWithCooldown(2.Seconds(), 5.Seconds(), 10.Seconds())
        .Then.Discard();
  }

  public static async IAsyncEnumerable<object> Consume(
      RecipeGenerateRequested task,
      RecipeGeneratorService agent,
      SchemaCacheService schemaCache,
      ILogger<RecipeGenerationLogger> logger)
  {
    logger.LogInformation("[AGENT]: Fetching OpenAPI schema from: {SchemaUrl}", task.OpenApiSchemaUrl);

    var schema = await schemaCache.GetSchemaAsync(task.OpenApiSchemaUrl);

    logger.LogInformation("[AGENT]: Schema fetched, length: {Length}", schema.Length);

    logger.LogInformation("[AGENT]: Starting generation.");

    var response = await agent.GenerateRecipeAsync(task.Prompt, schema);

    logger.LogInformation("[AGENT]: {Response}", response);


    if (response.Match<AgentRejection>(out var rejection))
    {
      logger.LogError("[AGENT]: Attempt to create invalid recipe detected. Rejecting!\n\tReason: {Reason}", rejection.RejectionReason);
      yield break;
    }

    logger.LogInformation("[AGENT]: Recipe generated successfully!");
    yield return new RecipeGenerationCompleted(response);
  }
}
