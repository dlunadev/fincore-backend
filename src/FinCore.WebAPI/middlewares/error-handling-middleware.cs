using System.Net;
using System.Text.Json;

namespace FinCore.WebAPI.Middlewares;

public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
  public async Task InvokeAsync(HttpContext context)
  {
    try
    {
      await next(context);
    }
    catch (Exception ex)
    {
      logger.LogError(ex, "Unhandled exception: {Message} | Path: {Path}", ex.Message, context.Request.Path);
      await WriteErrorAsync(context, ex);
    }
  }

  private static Task WriteErrorAsync(HttpContext context, Exception ex)
  {
    var (statusCode, message) = ex switch
    {
      KeyNotFoundException      => (HttpStatusCode.NotFound,            ex.Message),
      InvalidOperationException => (HttpStatusCode.BadRequest,          ex.Message),
      UnauthorizedAccessException => (HttpStatusCode.Unauthorized,      "No tenés permisos para realizar esta acción."),
      _ => (HttpStatusCode.InternalServerError, "Error interno del servidor. Intentá de nuevo en unos momentos.")
    };

    context.Response.StatusCode = (int)statusCode;
    context.Response.ContentType = "application/json";

    var body = JsonSerializer.Serialize(new { error = message });
    return context.Response.WriteAsync(body);
  }
}
