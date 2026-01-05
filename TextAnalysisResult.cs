namespace TextAnalyzer;

public class TextAnalysisResult
{
    public string? FileName { get; set; }
    public int WordCount { get; set; }

    public int SentenceCount { get; set; }

    public Dictionary<string, int>? TopWords { get; set; }
}
