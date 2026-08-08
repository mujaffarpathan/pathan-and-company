namespace UksFinanceReact.Server.Models.dishmaster2
{
	public class DishMasterItem2
	{
		//dishMasterDataList[{ "id": 0,"content": "khava","qty1": "1.67","qty2": "4.67","qty3": "2","unit": 2,"process": "-"},]
		////"list":[{"id":0,"content":"Ata","val":["10","20"],
		//"unit":"2","process":"1"},{ "id":1,"content":"batata","val":["10","20"],"unit":"1","process":"2"}]}
		public int Id { get; set; }
		public required string Content { get; set; }
		public required double[] Val { get; set; }
		public int Unit { get; set; }
		public int Process { get; set; }
	}
}
