using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using vrsss.Api.Common.Models;
using vrsss.Api.Interfaces.Forms;

namespace vrsss.Api.Filters;

/// <summary>Answers a bot as if its form was saved, without saving anything.</summary>
[AttributeUsage(AttributeTargets.Method)]
public class IgnoreBotsAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ActionArguments.Values.OfType<IBotCheckedForm>().Any(form => !string.IsNullOrEmpty(form.BotCheck)))
        {
            context.Result = new OkObjectResult(ApiResponse.Ok());
        }
    }
}
