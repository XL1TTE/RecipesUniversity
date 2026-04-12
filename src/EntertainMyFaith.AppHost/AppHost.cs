using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddPostgres("postgres-db");

var messaging_login = builder.AddParameter("rabbit-mq-login", secret: true);
var messaging_password = builder.AddParameter("rabbit-mq-password", secret: true);

var messaging = builder.AddRabbitMQ(
    "rabbit-mq",
    userName: messaging_login,
    password: messaging_password)
    .WithManagementPlugin();

var api = builder.AddProject<EntertainMyFaith_Api>("api")
    .WithReference(db)
    .WithReference(messaging)
    .WaitFor(db);

var llm_worker = builder.AddProject<EntertainMyFaith_LLMAgentWorker>("llm-worker")
    .WithReference(db)
    .WithReference(messaging)
    .WaitFor(db);

builder.Build().Run();
