using System.Security.Claims;
using Serilog.Context;

namespace LibraryManagementAPIDemo.Middleware
{
    public class LogMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHttpContextAccessor _contextAccessor;
        public LogMiddleware(RequestDelegate next, IHttpContextAccessor contextAccessor)
        {
            _next = next;
            _contextAccessor = contextAccessor;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            LogContext.PushProperty("UserName", _contextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Name) ?? "System");
            LogContext.PushProperty("MethodType", context.Request.Method);
            LogContext.PushProperty("MethodName", context.Request.Path);
            await _next(context);

        }
    }
}
