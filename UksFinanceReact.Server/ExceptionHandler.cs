using Microsoft.AspNetCore.Diagnostics;
using SendGrid.Helpers.Errors.Model;

namespace UksFinanceReact.Server
{
	public class ExceptionHandler : IExceptionHandler
	{
		public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
		{
			(int statusCode, string? errMsg) = exception switch
			{
				ForbiddenException => (403, ""),
				BadRequestException bre => (400, bre.Message),
				NotFoundException nfe => (404, nfe.Message),
				Exception e => (505, e.Message),
				_ => (500, "Something went wrong"),
				//_ => default
			};
			httpContext.Response.StatusCode = statusCode;
			object err = new { e = true, errMsg };
			await httpContext.Response.WriteAsJsonAsync(err, cancellationToken: cancellationToken);

			return true;
		}
	}
}