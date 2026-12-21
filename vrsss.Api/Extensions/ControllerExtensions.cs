using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using vrsss.Application.Common.Models;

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
        var message = context.ModelState.Values
            .SelectMany(entry => entry.Errors)
            .Select(error => error.ErrorMessage)
            .FirstOrDefault(text => text.Length > 0);
        return new BadRequestObjectResult(ApiResponse.Fail(message ?? "Please check the form and try again."));
    }
}
