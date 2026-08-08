namespace UksFinanceReact.Server.Models.dishmaster
{
	public class DishMasterParameters
	{
		public required DishMaster Dm { get; set; }
		public required List<DishMasterItem> List { get; set; }
	}
}
