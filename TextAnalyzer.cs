namespace TextAnalyzer;

public static class TextAnalyzer
{
    public static TextAnalysisResult Analyze(string path)
    {
        string text = File.ReadAllText(path);
        string fileName = Path.GetFileName(path);

        int sentenceCount = 0;
        bool hasLetter = false;
        
        foreach (char c in text)
        {
            if (char.IsLetter(c))
            {
                hasLetter = true;
            }
            else if (c == '.' || c == '!' || c == '?')
            {
                if (hasLetter)
                {
                    sentenceCount++;
                    hasLetter = false;
                }
            }
        }
        
        if (sentenceCount == 0 && hasLetter)
        {
            sentenceCount = 1;
        }

        var words = new List<string>();
        string currentWord = "";
        
        foreach (char c in text)
        {
            if (char.IsLetter(c) || c == '\'')
            {
                currentWord += c;
            }
            else
            {
                if (!string.IsNullOrEmpty(currentWord))
                {
                    string cleanedWord = currentWord.Trim('\'');
                    if (!string.IsNullOrEmpty(cleanedWord))
                    {
                        words.Add(cleanedWord.ToLowerInvariant());
                    }

                    currentWord = "";
                }
            }
        }
        if (!string.IsNullOrEmpty(currentWord))
        {
            string cleanedWord = currentWord.Trim('\'');
            if (!string.IsNullOrEmpty(cleanedWord))
            {
                words.Add(cleanedWord.ToLowerInvariant());
            }
        }
        int wordCount = words.Count;
        
        Dictionary<string, int> countsWord = new Dictionary<string, int>();
        
        foreach (string word in words)
        {
            if (countsWord.ContainsKey(word))
            {
                countsWord[word]++;
            }
            else
            {
                countsWord[word] = 1;
            }
        }

        Dictionary<string, int> top5 = new Dictionary<string, int>();
        
        for (int i = 0; i < 5 && countsWord.Count > 0; i++)
        {
            string? maxWord = null;
            int maxCount = -1;

            foreach (var pair in countsWord)
            {
                if (pair.Value > maxCount)
                {
                    maxCount = pair.Value;
                    maxWord = pair.Key;
                }
            }
            
            if (maxWord != null)
            {
                top5[maxWord] = maxCount;
                countsWord.Remove(maxWord);
            }
        }

        return new TextAnalysisResult
        {
            TopWords = top5,
            SentenceCount = sentenceCount,
            WordCount = wordCount,
            FileName = fileName
        };
    }
}