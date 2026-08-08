using Microsoft.EntityFrameworkCore;

namespace UksFinanceReact.Server.Models
{
	[Keyless]
	public class SpData
	{
		public string? Content { get; set; }
		public double Qty { get; set; }
		public string? Unit { get; set; }
		public string? Process { get; set; }
	}
}