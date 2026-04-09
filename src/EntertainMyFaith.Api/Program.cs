using Api.Endpoints.Routing;
using Scalar.AspNetCore;
using Api.Configuration;
using MicroElements.AspNetCore.OpenApi.FluentValidation;
using Persistence;
using Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLogging();

builder.IncludeFluentValidation();
builder.IncludePersistence(builder.Configuration.GetConnectionString("postgres-db") ?? throw new Exception("Unable to find connection string!"));

builder.IncludeOpenApiDocumentation();

var app = builder.Build();

app.UseMiddleware<ExceptionToInternalErrorMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/scalar");
    app.UseSwaggerUI(config =>
    {
        config.SwaggerEndpoint("/openapi/v1.json", "Api swagger docs");
    });
    
    await app.IncludeDatabaseAsync<AppDbContext>();
}

app.IncludeRecepies();
app.IncludeIngredients();
app.IncludeAllergens();

app.UseHttpsRedirection();
app.Run();

