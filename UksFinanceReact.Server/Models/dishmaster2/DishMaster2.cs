namespace UksFinanceReact.Server.Models.dishmaster2
{
	public class DishMaster2
	{
		//dishMaster{"dish": "Gulabjamun","kg1": 10,"kg2": 20,"kg3": 30,"price1": 100,"price2": 200,"price3": 300,"stall": "abcx"}
		//{"dm":{"dish":"Dish1","priority":0,"people":[10,20],
		//"kg":[8,10],"price":[100,200],"stall":"dfbdb","category":1},
		
		public required string Dish { get; set; }
		public required int Priority { get; set; }
		public required int[] people { get; set; }
		public required int[] Kg { get; set; }
		public required double[] Price { get; set; }
		public required string Stall { get; set; }
		public int Category { get; set; }
	}
}
