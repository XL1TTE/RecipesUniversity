using Wolverine;
using Wolverine.RabbitMQ;
using Worker.Tasks.Messages;

var builder = WebApplication.CreateBuilder(args);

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
        exchange.BindQueue("Task.Recipe.Generate.Logs", "Task.Recipe.Log");
    });
                    
    options.ListenToRabbitQueue("Task.Recipe.Generate.Requests")
        .DefaultIncomingMessage<RecipeGenerateRequested>()
        .UseDurableInbox(); // Will not work until: (https://wolverinefx.net/guide/durability/efcore/)

});

var app = builder.Build();

app.Run();
