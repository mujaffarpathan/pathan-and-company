namespace UksFinanceReact.Server.Models
{
	public class ScheduledMenuDto
	{
		public int SchedularId { get; set; }
		public required string MenuName { get; set; }
		public int People { get; set; }
		public required string Date { get; set; }
		public required string Time { get; set; }
		public required List<string> Dishes { get; set; }
		public int Manpower { get; set; }
		public int WaitersMale { get; set; }
		public int WaitersFemale { get; set; }
		public int Washers { get; set; }
		public int Cooks { get; set; }
		public int Helpers { get; set; }
	}

}