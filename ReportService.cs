using Spectre.Console;
using Newtonsoft.Json;

namespace TextAnalyzer;

public class ReportService
{
    public void Display(TextAnalysisResult result)
    {
        AnsiConsole.WriteLine();
        AnsiConsole.MarkupLine($"[bold green]Анализ файла:[/] [blue]{result.FileName}[/]");
        AnsiConsole.WriteLine($"Количество слов: {result.WordCount}");
        AnsiConsole.WriteLine($"Количество редложений: {result.SentenceCount}");

        if (result.TopWords?.Count > 0)
        {
            var table = new Table();
            table.AddColumn("[bold yellow]Слово[/]");
            table.AddColumn("[bold yellow]Повторений[/]");
            foreach (var (word, count) in result.TopWords)
                table.AddRow(word, count.ToString());
            AnsiConsole.Write(table);
        }
        else
        {
            AnsiConsole.WriteLine("\n[italic]Топ-5 слов не найдено.[/]");
        }
    }

    public void SaveToJson(TextAnalysisResult result)
    {
        string json = JsonConvert.SerializeObject(result, Formatting.Indented);
        File.WriteAllText("report.json", json);
        AnsiConsole.MarkupLine($"[green]Отчёт сохранён: {Path.GetFullPath("report.json")}[/]");
    }
}
