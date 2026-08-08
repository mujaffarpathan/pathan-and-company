namespace UksFinanceReact.Server.Models.dishmaster
{
	public class DishMasterItem
	{
		//dishMasterDataList[{ "id": 0,"content": "khava","qty1": "1.67","qty2": "4.67","qty3": "2","unit": 2,"process": "-"},]
		public int Id { get; set; }
		public required string Content { get; set; }
		public double Qty1 { get; set; }
		public double Qty2 { get; set; }
		public double Qty3 { get; set; }
		public int Unit { get; set; }
		public int Process { get; set; }
	}
}
