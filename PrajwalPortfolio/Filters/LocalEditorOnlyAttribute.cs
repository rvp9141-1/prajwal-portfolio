using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
namespace PrajwalPortfolio.Filters
{
    // Publish profile changes through deployments. No public editor is exposed.
    public sealed class LocalEditorOnlyAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var environment = context.HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
            var address = context.HttpContext.Connection.RemoteIpAddress;
            if (!environment.IsDevelopment() || address == null || !IPAddress.IsLoopback(address))
                context.Result = new NotFoundResult();
        }
    }
}
