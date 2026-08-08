using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace UksFinanceReact.Server.Classes.quotation
{
	public class SanctionLetterDocument(SanctionLetterModel Model, Image LogoImage, Image BgImage) : IDocument
	{
		readonly TextStyle fallbackTextStyle = TextStyle.Default.FontFamily(Fonts.Arial);

		public DocumentMetadata GetMetadata()
		{
			DocumentMetadata dm = DocumentMetadata.Default;
			dm.Title = "UKS Finance Sanction Letter";
			dm.Author = "SangliSoftware";
			dm.Creator = "Saurabh Purohit";
			dm.Producer = "finance Software";
			dm.Subject = "UKS Finance by Software";
			dm.Keywords = "UKS Finance Software";
			return dm;
		}

		public void Compose(IDocumentContainer container)
		{
			FontManager.RegisterFontWithCustomName("Forum", File.OpenRead(Path.Combine("Fonts/Forum-Regular.ttf")));

			container.Page(page =>
			{
				page.DefaultTextStyle(TextStyle.Default.FontFamily("Forum").SemiBold());

				page.Background().Image(BgImage).WithCompressionQuality(ImageCompressionQuality.Low).FitArea().UseOriginalImage(false).FitUnproportionally();

				page.Margin(20);

				page.Header().Element(ComposeHeader);
				page.Content().Element(ComposeContent);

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
				column.Item().AlignCenter().Text(text =>
				{
					text.Span("Name: ").ExtraBold().FontSize(19);
					text.Span(Model.Name).FontSize(19);
				});

				column.Spacing(0);
				column.Item().PaddingTop(25).Element(ComposeComments);
				
				column.Item().Text("\nfinance Software");
			});
		}

		void ComposeComments(IContainer container)
		{
			container.ShowEntire().Padding(10).Column(column =>
			{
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
					x.Span(Model.Name).FontColor(Colors.Black).FontSize(14);
				});
				column.Item().PaddingLeft(15).Text(x =>
				{
					x.Span("Event Address: ").ExtraBold().FontColor(Colors.Black).FontSize(14);
					x.Span(Model.Address).FontColor(Colors.Black).FontSize(14);
				});
			});
		}
	}
}