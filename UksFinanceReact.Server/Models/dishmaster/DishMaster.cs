namespace UksFinanceReact.Server.Models.dishmaster
{
	public class DishMaster
	{
		//dishMaster{"dish": "Gulabjamun","kg1": 10,"kg2": 20,"kg3": 30,"price1": 100,"price2": 200,"price3": 300,"stall": "abcx"}

		public required string Dish { get; set; }
		public int Kg1 { get; set; }
		public int Kg2 { get; set; }
		public int Kg3 { get; set; }
		public double Price1 { get; set; }
		public double Price2 { get; set; }
		public double Price3 { get; set; }
		public required string Stall { get; set; }
		public int Category { get; set; }
	}
}
