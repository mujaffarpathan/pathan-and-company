using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace UksFinanceReact.Server.Controllers
{
	[Route("api/")]
	[ApiController]
	public class TestController : ControllerBase
	{
		public class UploadFileModel
		{
			public required string name { get; set; }
			public required IFormFile img { get; set; }
		}

		[HttpPost("upload_file")]//,[FromBody] string name
		public object EditNav([FromForm]UploadFileModel ufm)
		{
			try
			{

				return new {e=true, d = "File Uploaded successfully", };
			}
			catch { return new { e = true, d = "File Upload failed", }; }
		}
	}
}
