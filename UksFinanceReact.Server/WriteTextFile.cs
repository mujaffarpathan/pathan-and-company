namespace UksFinanceReact.Server
{
	public class WriteTextFile
	{
		public static void WriteTextToFile(string filePath, string content)
		{
			if (File.Exists(filePath)) File.AppendAllText(filePath, content);
			else
			{
				using var writer = File.CreateText(filePath);
				writer.Write(content);
			}
		}
	}
}