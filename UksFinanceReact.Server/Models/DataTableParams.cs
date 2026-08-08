namespace UksFinanceReact.Server.Models
{
	public class DataTableParams
	{
		public required int page { get; set; }
		public required int per_page { get; set; }
		public required int column { get; set; }
		public required string sortDirection { get; set; }
	}
}