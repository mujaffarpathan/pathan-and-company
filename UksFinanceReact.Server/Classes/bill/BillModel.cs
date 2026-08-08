namespace UksFinanceReact.Server.Classes.bill
{
	public class BillSubEvent
	{
		public required string Name { get; set; }
		//public required string Date { get; set; }
		public required BillDishDetails Details { get; set; }
		//public required string Type { get; set; }
		public required List<BillDish> Dishes { get; set; }
	}

	public class BillModel
	{
		public int InvoiceNumber { get; set; }
		public DateTime IssueDate { get; set; }
		public required string Date { get; set; }
		public required string Name { get; set; }
		public required string Mobile { get; set; }
		public required string Event { get; set; }
		public required string Address { get; set; }
		public required List<BillSubEvent> SubEvents { get; set; }
		public required double FoodCost { get; set; }
		public required List<BillAdditionalCharge> AdditionalCharge { get; set; }
		public required double Discount { get; set; }
	}

	public class BillAdditionalCharge
	{
		public required string Title { get; set; }
		public required string Description { get; set; }
		public required double Price { get; set; }
	}
	public class BillDish
	{
		public required string Title { get; set; }
		public required string Contents { get; set; }
	}
	public class BillDishDetails
	{
		public required int People { get; set; }
		public required string Date { get; set; }
		public required string Type { get; set; }
		public required double Cost { get; set; }
	}
}