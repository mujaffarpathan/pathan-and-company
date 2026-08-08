namespace UksFinanceReact.Server.Classes.quotation
{
	public class SanctionLetterModel
	{
		public int InvoiceNumber { get; set; }
		public DateTime IssueDate { get; set; }
		public required string Date { get; set; }
		public required string Name { get; set; }
		public required string Mobile { get; set; }
		public required string Address { get; set; }
		public required double Amount{ get; set; }
	}
}