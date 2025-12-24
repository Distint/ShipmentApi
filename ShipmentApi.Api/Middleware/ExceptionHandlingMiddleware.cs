using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;

namespace ShipmentApi.Api.Middleware;

public sealed class ExceptionHandlingMiddleware : IMiddleware
{
  private readonly IHostEnvironment _env;

  public ExceptionHandlingMiddleware(IHostEnvironment env)
  {
    _env = env;
  }

  public async Task InvokeAsync(HttpContext context, RequestDelegate next)
  {
    try
    {
      await next(context);
    }
    catch (InvalidOperationException ex)
    {
      //Business conflict (e.g., duplicate tracking number)
      await WriteProblemDetails(context, StatusCodes.Status409Conflict, ex.Message);
    }
    catch (ArgumentException ex)
    {
      //Client sent invalid input
      await WriteProblemDetails(context, StatusCodes.Status400BadRequest, ex.Message);
    }
    catch (Exception ex)
    {
      //If the response already started, we can't write a ProblemDetails payload safely.
      if (context.Response.HasStarted)
        throw;

      //Unhandled/unexpected errors
      var message = _env.IsDevelopment()
          ? ex.Message
          : "An unexpected error occurred.";

      await WriteProblemDetails(context, StatusCodes.Status500InternalServerError, message);
    }
  }

  private static async Task WriteProblemDetails(HttpContext context, int statusCode, string detail)
  {
    //Clear anything that may have been written before the exception
    context.Response.Clear();

    context.Response.StatusCode = statusCode;
    context.Response.ContentType = MediaTypeNames.Application.ProblemJson;

    var problem = new ProblemDetails
    {
      Status = statusCode,
      Title = statusCode switch
      {
        StatusCodes.Status400BadRequest => "Bad Request",
        StatusCodes.Status409Conflict => "Conflict",
        StatusCodes.Status500InternalServerError => "Server Error",
        _ => "Error"
      },
      Detail = detail,
      Instance = context.Request.Path
    };

    //Useful for correlating client errors with server logs
    problem.Extensions["traceId"] = context.TraceIdentifier;

    await context.Response.WriteAsJsonAsync(problem);
  }
}
