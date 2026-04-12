using Wolverine.Attributes;
using Worker.Loggers;
using Worker.Tasks.Messages;

namespace Worker.Tasks.Handlers;

[WolverineHandler]
public static class RecipeGenerateRequestedHandler
{
    public static async Task Consume(RecipeGenerateRequested task, ILogger<RecipeGenerationLogger> logger)
    {
        logger.LogInformation($"[RETRIVED]->[TASK]-> CREATE_RECIPE:\n\t- {task.Prompt}");
        return;
    } 
}
