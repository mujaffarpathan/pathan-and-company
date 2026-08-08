using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml;
using Newtonsoft.Json;
using System.Data;

namespace UksFinanceReact.Server.Classes
{
	public class CreateExcel
	{
		public void Generate(List<object> list, string filenameWithPath)
		{
			string dir = filenameWithPath[..filenameWithPath.LastIndexOf("/")];
			if (!File.Exists(dir)) Directory.CreateDirectory(dir);
			if (JsonConvert.DeserializeObject(JsonConvert.SerializeObject(list), typeof(DataTable)) is DataTable table)
			{
				using SpreadsheetDocument document = SpreadsheetDocument.Create(filenameWithPath, SpreadsheetDocumentType.Workbook);
				WorkbookPart workbookPart = document.AddWorkbookPart();
				workbookPart.Workbook = new Workbook();

				WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
				SheetData sheetData = new();
				worksheetPart.Worksheet = new Worksheet(sheetData);

				Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
				Sheet sheet = new() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Sheet1" };

				sheets.Append(sheet);

				Row headerRow = new();

				List<string> columns = new();
				foreach (DataColumn column in table.Columns)
				{
					columns.Add(column.ColumnName);

					Cell cell = new()
					{
						DataType = CellValues.String,
						CellValue = new CellValue(column.ColumnName)
					};
					headerRow.AppendChild(cell);
				}

				sheetData.AppendChild(headerRow);

				foreach (DataRow row in table.Rows)
				{
					Row newRow = new();
					foreach (string col in columns)
					{
						Cell cell = new()
						{
							DataType = CellValues.String,
							CellValue = new CellValue(row[col].ToString() ?? "")
						};
						newRow.AppendChild(cell);
					}

					sheetData.AppendChild(newRow);
				}

				workbookPart.Workbook.Save();

			}

		}
	}
}
