namespace UksFinanceReact.Server.Classes.quotation
{
	public class SubEvent
	{
		public required string Name { get; set; }
		//public required string Date { get; set; }
		public required DishDetails Details { get; set; }
		//public required string Type { get; set; }
		public required List<Dish> Dishes { get; set; }
	}

	public class QuotationModel
	{
		public int InvoiceNumber { get; set; }
		public DateTime IssueDate { get; set; }
		public required string Date { get; set; }
		public required string Name { get; set; }
		public required string Mobile { get; set; }
		public required string Event { get; set; }
		public required string Address { get; set; }
		public required List<SubEvent> SubEvents { get; set; }
		public required double FoodCost { get; set; }
		public required List<AdditionalCharge> AdditionalCharge { get; set; }
		public required double Discount { get; set; }
	}

	public class AdditionalCharge
	{
		public required string Title { get; set; }
		public required string Description { get; set; }
		public required double Price { get; set; }
	}
	public class Dish
	{
		public required string Title { get; set; }
		public required string Contents { get; set; }
	}
	public class DishDetails
	{
		public required int People { get; set; }
		public required string Date { get; set; }
		public required string Type { get; set; }
		public required double Cost { get; set; }
	}
}