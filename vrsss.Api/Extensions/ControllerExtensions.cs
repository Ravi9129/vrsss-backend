using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using vrsss.Api.Common.Models;

namespace vrsss.Api.Extensions;

public static class ControllerExtensions
{
    /// <summary>Controllers that send enums as text and answer form errors in the common response shape.</summary>
    public static IServiceCollection AddApiControllers(this IServiceCollection services)
    {
        services.AddControllers()
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
            .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = CreateFormError);
        return services;
    }

    private static BadRequestObjectResult CreateFormError(ActionContext context)
    {
        // "$..." entries and the whole-body entry only say that the JSON could not be read; they are not for users.
        var message = context.ModelState
            .Where(entry => !entry.Key.StartsWith('$') && entry.Key != "dto")
            .Select(entry => entry.Value)
            .OfType<ModelStateEntry>()
            .SelectMany(state => state.Errors)
            .Select(error => error.ErrorMessage)
            .FirstOrDefault(text => text.Length > 0);
        return new BadRequestObjectResult(ApiResponse.Fail(message ?? "Please check the form and try again."));
    }
}
