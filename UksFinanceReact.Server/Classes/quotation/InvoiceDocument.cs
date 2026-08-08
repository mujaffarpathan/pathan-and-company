using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace UksFinanceReact.Server.Classes.quotation
{
	public class InvoiceDocument(QuotationModel Model, Image LogoImage, Image BgImage) : IDocument
	{
		readonly TextStyle fallbackTextStyle = TextStyle.Default.FontFamily(Fonts.Arial);

		public DocumentMetadata GetMetadata()
		{
			DocumentMetadata dm = DocumentMetadata.Default;
			dm.Title = "finance Quotation";
			dm.Author = "SangliSoftware";
			dm.Creator = "Saurabh Purohit";
			dm.Producer = "finance Software";
			dm.Subject = "finance Quotation by Software";
			dm.Keywords = "finance Quotation Software";
			return dm;
		}

		public void Compose(IDocumentContainer container)
		{
			string fontPath = Path.Combine("Fonts/Forum-Regular.ttf");
			//string fontPath = Path.Combine("Fonts/Poppins-Regular.ttf");

			//FontManager.RegisterFont(File.OpenRead(fontPath));
			FontManager.RegisterFontWithCustomName("Forum", File.OpenRead(fontPath));

			container.Page(page =>
			{
				page.DefaultTextStyle(TextStyle.Default.FontFamily("Forum").SemiBold());

				page.Background().Image(BgImage).WithCompressionQuality(ImageCompressionQuality.Low)
				.FitArea().UseOriginalImage(false).FitUnproportionally();

				page.Margin(20);

				page.Header().Element(ComposeHeader);
				page.Content().Element(ComposeContent);

				// Draw the image on the canvas
				//canvas.DrawImage(BgImage, 0, 0, page.Width, page.Height);
				//page.Background().ExtendHorizontal().ExtendVertical().Image(BgImage);

				page.Footer().AlignCenter().Text(text =>
				{
					text.CurrentPageNumber();
					text.Span(" / ");
					text.TotalPages();
				});
			});
		}

		void ComposeHeader(IContainer container)
		{
			container.Row(row =>
			{
				row.RelativeItem().Column(column =>
				{
					column.Item().Text($"Quotation #{Model.InvoiceNumber}")
						.FontSize(20).SemiBold().FontColor(Colors.Blue.Medium);

					column.Item().Text(text =>
					{
						text.Span("Issue date: ").SemiBold();
						string dt = string.Format("{0:dd/MM/yyyy hh:mm tt}", Model.IssueDate).Replace("-", "/");
						text.Span(dt);
						//text.Span($"{Model.IssueDate:d}".Replace("-","/"));
					});

					//column.Item().Text(text =>
					//{
					//	text.Span("Due date: ").SemiBold();
					//	text.Span($"{Model.DueDate:d}");
					//});
				});
				row.ConstantItem(175).Image(LogoImage);
			});
		}

		void ComposeContent(IContainer container)
		{
			container.Column(column =>
			{
				column.Item().AlignCenter()//.Background(Colors.Amber.Medium).Padding(10)
				.Text(text =>
				{//text.ParagraphSpacing(10);
					text.Span("Event: ").ExtraBold().FontSize(19);
					text.Span(Model.Event).FontSize(19);
				});

				column.Spacing(0);//column.Spacing(10);//double costPerPlate = 0;

				column.Item().PaddingTop(25).Element(ComposeComments);
				//if (!string.IsNullOrWhiteSpace(Model.Comments)) column.Item().PaddingTop(25).Element(ComposeComments);
				int i = 1;
				foreach (SubEvent su in Model.SubEvents)
				{
					column.Item().ShowEntire().Border(2).BorderColor("#FFD700").Row(x =>
					{//Colors.BlueGrey.Medium "#cea97c".Padding(5)
						column.Item().PaddingTop(5)//.Background("#8e6631")
						.ExtendHorizontal().AlignCenter().Padding(8)
						.Text(i++ + ". " + su.Name).Bold()
						.FontColor("#FFD700").FontSize(18);
						//.FontColor(Colors.White)

						//column.Item().Row(row =>{});
						column.Item().Row(row =>
						{//Colors.BlueGrey.Darken1
							row.RelativeItem().Padding(5)//.Background("#a3773d")
							.Component(new SubEventLeftComponent(su.Dishes));

							//row.ConstantItem(5).Background(Colors.BlueGrey.Lighten2);
							//Colors.BlueGrey.Darken2 "#755221" "#946c37"
							row.RelativeItem().Padding(5)//.Background("#a3773d")
							.Component(new SubEventRightComponent(su.Details));
						});//costPerPlate += su.Details.Cost;
					});
				}

				column.Spacing(5);
				column.Item().Text("Additional Charges,").FontSize(14).SemiBold();
				column.Item().PaddingLeft(15).AlignCenter().ScaleToFit().Text(x =>
				{
					int a = 1;
					foreach (var additionalCharge in Model.AdditionalCharge)
					{
						x.Span(a++ + ". " + additionalCharge.Title).ExtraBold().FontColor(Colors.Black).FontSize(14);
						x.Span(additionalCharge.Description + " " + $"Price: {additionalCharge.Price:C}\n")
						//.Fallback(fallbackTextStyle)
						.FontColor(Colors.Black).FontSize(14);
					}
				});

				//column.Item().Element(ComposeTable);
				double foodCost = Model.FoodCost,
				//costs = Model.SubEvents.Sum(s => s.Details.Cost),
				additional = Model.AdditionalCharge.Sum(s => s.Price),
				discount = Model.Discount;
				//+ costs
				var totalPrice = (foodCost + additional) - discount;
				column.Item().Padding(12).AlignRight().ScaleToFit()//.Background(Colors.BlueGrey.Darken4)
				.Text($"Grand total: {totalPrice:C}")
				//.Fallback(fallbackTextStyle)
				.SemiBold()
				.FontSize(20).FontColor(Colors.Black);
				//.FontColor("#FFD700");

				column.Item().Text("\nfinance Software");
			});
		}

		void ComposeComments(IContainer container)
		{
			container.ShowEntire().Padding(10).Column(column =>
			{//.Background(Colors.Grey.Lighten3)
				column.Spacing(5);
				column.Item().Text("Details,").FontSize(14).SemiBold();
				column.Item().PaddingLeft(15).Text(x =>
				{
					x.Span("Client Name: ").ExtraBold().FontColor(Colors.Black).FontSize(14);
					x.Span(Model.Name).FontColor(Colors.Black).FontSize(14);
				});
				column.Item().PaddingLeft(15).Text(x =>
				{
					x.Span("Client Mobile: ").ExtraBold().FontColor(Colors.Black).FontSize(14);
					x.Span(Model.Mobile).FontColor(Colors.Black).FontSize(14);
				});
				column.Item().PaddingLeft(15).Text(x =>
				{
					x.Span("\nEvent Name: ").ExtraBold().FontColor(Colors.Black).FontSize(14);
					x.Span(Model.Event).FontColor(Colors.Black).FontSize(14);
				});
				column.Item().PaddingLeft(15).Text(x =>
				{
					x.Span("Event Address: ").ExtraBold().FontColor(Colors.Black).FontSize(14);
					x.Span(Model.Address).FontColor(Colors.Black).FontSize(14);
				});
				//column.Item().Text(Model.Comments);
				//column.Item().Image(BgImage).FitHeight();
			});
		}
	}

	public class SubEventLeftComponent(List<Dish> DishList) : IComponent
	{
		public void Compose(IContainer container)
		{
			container.Column(column =>
			{
				int i = 1;
				foreach (Dish dish in DishList)
				{
					column.Item().Text(x =>
						{
							x.Span(i++ + ". " + dish.Title + ": ").ExtraBold().FontColor(Colors.Black).FontSize(14);

							//.FontColor("#FFD700");
							//.FontColor(Colors.White);
							x.Span(string.Join(", ", dish.Contents)).FontColor(Colors.Black).FontSize(14);
							//.FontColor("#FFD700");
							//.FontColor(Colors.White);

						});
					//column.Item().Inlined(x =>
					//{
					//	x.Item().Text(dish.Title + ": ").SemiBold().FontColor(Colors.White);
					//	x.Item().Text(string.Join(", ", dish.Contents)).FontColor(Colors.White);
					//});
				}
			});
		}
	}

	public class SubEventRightComponent(DishDetails Details) : IComponent
	{
		public void Compose(IContainer container)
		{
			container.Column(column =>
			{//column.Spacing(2);
				column.Item().Text(x =>
				{
					x.Span("People: ").SemiBold().FontColor(Colors.Black).FontSize(14);
					//.FontColor("#FFD700");
					//.FontColor(Colors.White);
					x.Span(Details.People + "").FontColor(Colors.Black).FontSize(14);
					//.FontColor("#FFD700");
					//.FontColor(Colors.White);


					x.Span(" | Type: ").SemiBold().FontColor(Colors.Black).FontSize(14);
					//.FontColor("#FFD700");
					//.FontColor(Colors.White);
					x.Span(Details.Type).FontColor(Colors.Black).FontSize(14);
					//.FontColor("#FFD700");
					//.FontColor(Colors.White);

				});

				column.Item().Text(x =>
				{
					x.Span("Date: ").SemiBold().FontColor(Colors.Black).FontSize(14);
					//.FontColor("#FFD700");
					//.FontColor(Colors.White);
					x.Span(Details.Date).FontColor(Colors.Black).FontSize(14);
					//.FontColor("#FFD700");
					//.FontColor(Colors.White);

				});
				column.Item().AlignRight().AlignBottom().Text(x =>
				{
					x.Span("Cost Per Plate: ").SemiBold().FontColor(Colors.Black).FontSize(14);
					//.FontColor(Colors.White);
					//.FontColor("#FFD700");
					x.Span(Details.Cost + "").FontColor(Colors.Black).FontSize(14);
					//.FontColor(Colors.White);
					//.FontColor("#FFD700");
				});
			});
		}
	}
}