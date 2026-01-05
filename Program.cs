using Spectre.Console;

namespace TextAnalyzer
{
	public class Program
	{
		public static void Main()
		{
			AnsiConsole.Write(new FigletText("Анализатор текста").Color(Color.Cyan));
			
			Console.Write("📂 Укажите путь к текстовому файлу: ");
			string ?path = Console.ReadLine();
			
			if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			{
				AnsiConsole.MarkupLine("[red]🔴 Ошибка: файл не найден или путь некорректный.[/]");
				return; 
			}
			
			TextAnalysisResult result;
			try
			{
				result = TextAnalyzer.Analyze(path);
			}
			catch (Exception ex)
			{
				AnsiConsole.MarkupLine($"[red] 🔴 Ошибка при анализе: {ex.Message}[/]");
				return;
			}
			
			var reportService = new ReportService();
			reportService.Display(result);
			reportService.SaveToJson(result);
		}
	}
}

