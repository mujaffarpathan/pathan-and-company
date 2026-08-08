using QuestPDF.Helpers;

namespace UksFinanceReact.Server.Classes.quotation
{
	public static class InvoiceDocumentDataSource
	{
		private static readonly Random Random = new();

		public static QuotationModel GetQuotationDetails()
		{//var items = Enumerable.Range(1, 25).Select(_ => GenerateRandomOrderItem()).ToList();
			return new QuotationModel
			{
				InvoiceNumber = Random.Next(1_000, 10_000),
				IssueDate = DateTime.Now,
				AdditionalCharge = GenerateRandomAdditionalCharge(),
				Address = "This is Event Address",
				Name = "Saurabh Purohit",
				Mobile = "9011392128",
				Event = "This is Event Name",
				SubEvents = GenerateRandomSubEvents(),
				Date = string.Format("{0:dd/MM/yyyy mm:hh tt}", DateTime.Now).Replace("-","/"),
				Discount = 100,
				FoodCost = 1000
			};
		}

		private static List<AdditionalCharge> GenerateRandomAdditionalCharge()
		{
			List<AdditionalCharge> a = [];
			for (int i = 1; i <= 10; i++)
			{
				a.Add(new AdditionalCharge
				{
					Title = "Additional Charge " + i,
					Description="",
					Price = i * 100
				});
			}
			return a;
		}
		private static List<SubEvent> GenerateRandomSubEvents()
		{
			//(decimal)Math.Round(Random.NextDouble() * 100, 2),
			//Random.Next(1, 10)

			List<SubEvent> a = [];
			for (int i = 1; i <= 10; i++)
			{//string[] contents = { "Content 1", "Content 2", "Content 3", "Content 4", "Content 5", };
				List<string> contents = Enumerable.Range(1, 10).Select(_ => Placeholders.Label()).ToList();

				List<Dish> dishes = [];
				for (int j = 0; j <= i; j++)
				{
					dishes.Add(new Dish
					{
						Title = "Dish " + i,
						Contents = string.Join(",",contents.Skip(i - 1).Take(i).ToArray())
					});
				}
				a.Add(new SubEvent
				{//Type ="Buffet",
					Name = Placeholders.Label(),
					Dishes = dishes,
					Details = new DishDetails
					{
						Cost = 100 * i,
						Date = string.Format("{0:dd/MM/yyyy mm:hh tt}", DateTime.Now),
						People = 50 * i,
						Type = (i % 2 == 0) ? "Buffet" : "Sitting"
					}
				});
			}
			return a;
		}
	}
}