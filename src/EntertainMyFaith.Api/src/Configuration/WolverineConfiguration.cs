using Api.Contracts.Messages;
using Wolverine;
using Wolverine.RabbitMQ;

namespace Api.Configuration;

internal static class WolverineConfiguration
{
    extension(IHostApplicationBuilder builder)
    {
        internal IHostApplicationBuilder ConfigureWolverine()
        {
            builder.Services.AddWolverine(options =>
            {
                options.UseRabbitMqUsingNamedConnection("rabbit-mq");
                
                options.PublishMessage<RequestRecipeGeneration>().ToRabbitRoutingKey("Recipe.Tasks", "Task.Recipe.Generate");
                options.PublishMessage<LogRecipeGeneration>().ToRabbitRoutingKey("Recipe.Tasks", "Task.Recipe.Log");

                options.ListenToRabbitQueue("Task.Recipe.Generate.Completed").DefaultIncomingMessage<RecipeGenerationCompleted>();
            });

            return builder;
        }
    }
}
