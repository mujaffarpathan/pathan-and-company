namespace UksFinanceReact.Server.Models
{
	public class ServerRawMaterial
	{
		public required int page { get; set; }
		public required int per_page { get; set; }
		public required int total { get; set; }
		//public int total_pages { get; set; }
		public required IQueryable<ListRawMaterial> data { get; set; }
	}
}
