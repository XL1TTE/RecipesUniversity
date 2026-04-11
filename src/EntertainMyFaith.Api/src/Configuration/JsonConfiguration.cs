using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.Json;

namespace Api.Configuration;

internal static class JsonConfiguration
{
    extension(IHostApplicationBuilder builder)
    {
        internal IHostApplicationBuilder ConfigureJsonOptions()
        {
            builder.Services.Configure<JsonOptions>(options =>
            {
                options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
            
            builder.Services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
            
            return builder;
        }
    }
}
