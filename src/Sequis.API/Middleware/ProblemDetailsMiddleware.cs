using System.Net;
using System.Text.Json;
namespace Sequis.API.Middleware;
public sealed class ProblemDetailsMiddleware(RequestDelegate next,ILogger<ProblemDetailsMiddleware> logger)
{
 public async Task Invoke(HttpContext context){try{await next(context);}catch(Exception ex){logger.LogError(ex,"Unhandled request error");if(context.Response.HasStarted)throw;context.Response.Clear();context.Response.StatusCode=(int)HttpStatusCode.InternalServerError;context.Response.ContentType="application/problem+json";await context.Response.WriteAsync(JsonSerializer.Serialize(new{type="about:blank",title="An unexpected error occurred",status=500,traceId=context.TraceIdentifier}));}}
}
