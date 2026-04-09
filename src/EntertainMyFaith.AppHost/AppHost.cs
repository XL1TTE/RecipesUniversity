using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddPostgres("postgres-db");

var api = builder.AddProject<EntertainMyFaith_Api>("api")
    .WithReference(db)
    .WaitFor(db);

builder.Build().Run();
