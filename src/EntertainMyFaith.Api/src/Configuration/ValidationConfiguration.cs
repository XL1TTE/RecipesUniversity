
using Api.Validation;
using FluentValidation;
using MicroElements.AspNetCore.OpenApi.FluentValidation;

namespace Api.Configuration;

internal static class ValidationConfiguration
{
    extension(IHostApplicationBuilder builder)
    {
        internal IHostApplicationBuilder IncludeFluentValidation()
        {
            ValidatorOptions.Global.LanguageManager.Enabled = false;
            builder.Services.AddValidatorsFromAssemblyContaining<DispatchValidatorsAssembly>(includeInternalTypes: true);
            return builder;
        }
        internal IHostApplicationBuilder IncludeOpenApiDocumentation()
        {
            builder.Services.AddFluentValidationRulesToOpenApi();

            builder.Services.AddOpenApi(options =>
            {
                options.AddFluentValidationRules();

                options.AddDocumentTransformer<ApiDocumentIntroTransformer>();
                options.AddSchemaTransformer<CreateRecipeRequestTransformer>();
            });

            return builder;
        }
        
    }
}
