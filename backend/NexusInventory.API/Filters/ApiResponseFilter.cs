using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace NexusInventory.API.Filters;

public class ApiResponseFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context) { }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Exception is not null || context.Result is not ObjectResult result) return;

        context.Result = new ObjectResult(new
        {
            success = true,
            data = result.Value
        })
        { StatusCode = result.StatusCode };
    }
}
