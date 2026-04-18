using Api.Endpoints.Routing;
using Scalar.AspNetCore;
using Api.Configuration;
using Persistence;
using Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddLogging();
builder.Services.AddHttpContextAccessor();

builder.IncludeFluentValidation();
builder.IncludeAuthentication();

builder.IncludePersistence(builder.Configuration.GetConnectionString("postgres-db") ?? throw new Exception("Unable to find connection string!"));

builder.ConfigureWolverine();
builder.ConfigureJsonOptions();

builder.IncludeOpenApiDocumentation();

var app = builder.Build();

app.UseMiddleware<ExceptionToHttpErrorMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<UserIdentityMiddleware>();
app.UseMiddleware<AuthorSyncMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.IncludeScalar();
    app.UseSwaggerUI(config =>
    {
        config.SwaggerEndpoint("/openapi/v1.json", "Api swagger docs");
    });
    
    await app.IncludeDatabaseAsync<AppDbContext>();
}

app.IncludeRecipes();
app.IncludeIngredients();
app.IncludeAllergens();

app.UseHttpsRedirection();
app.Run();


