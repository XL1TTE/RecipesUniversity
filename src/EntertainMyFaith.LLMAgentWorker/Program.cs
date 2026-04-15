using Models.AgentConfig;
using Wolverine;
using Wolverine.RabbitMQ;
using Worker.Services;
using Worker.Tasks.Messages;

var builder = WebApplication.CreateBuilder(args);

AppContext.SetSwitch("Microsoft.SemanticKernel.Experimental.GenAI.EnableOTelDiagnosticsSensitive", true);
builder.AddServiceDefaults();

builder.Services.AddSingleton(
    (provider) => new AgentConfig(
        ApiKey: builder.Configuration["ApiKey:OpenRouter"] ?? throw new Exception("Api key is not found!"),
        // ModelId: "minimax/minimax-m2.5:free"
        ModelId: "nvidia/nemotron-3-super-120b-a12b:free"
    ));

builder.Services.AddSingleton<SchemaCacheService>();
builder.Services.AddSingleton<RecipeGeneratorService>();

builder.Services.AddLogging(options =>
{
    options.AddConsole();
    options.SetMinimumLevel(LogLevel.Debug);
});

builder.Services.AddWolverine(options =>
{
    var rabbit = options.UseRabbitMqUsingNamedConnection("rabbit-mq").AutoProvision();

    rabbit.DeclareExchange("Recipe.Tasks", exchange =>
    {
        exchange.ExchangeType = ExchangeType.Direct;
        exchange.BindQueue("Task.Recipe.Generate.Requests", "Task.Recipe.Generate");
        exchange.BindQueue("Task.Recipe.Generate.Completed", "Task.Recipe.Complete");
        exchange.BindQueue("Task.Recipe.Generate.Logs", "Task.Recipe.Log");
    });

    options.ListenToRabbitQueue("Task.Recipe.Generate.Requests")
        .DefaultIncomingMessage<RecipeGenerateRequested>()
        .UseDurableInbox(); // Will not work until: (https://wolverinefx.net/guide/durability/efcore/)

    options.PublishMessage<RecipeGenerationCompleted>().ToRabbitRoutingKey("Recipe.Tasks", "Task.Recipe.Complete");

});

var app = builder.Build();

app.Run();
