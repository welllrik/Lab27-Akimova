using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

string dataDirectory = "data";
Directory.CreateDirectory(dataDirectory);


Console.WriteLine("{\"анна\": 80, \"борис\": 90}");


List<int> scores = new List<int> { 80, 90, 70 };
string numbersJson = JsonSerializer.Serialize(scores);
Console.WriteLine(numbersJson);

JsonSerializerOptions options = new JsonSerializerOptions
{
    WriteIndented = true
};

string formattedJson = JsonSerializer.Serialize(scores, options);
Console.WriteLine(formattedJson);


string inputJson = "[80,90,70]";
List<int> restoredScores = JsonSerializer.Deserialize<List<int>>(inputJson)
    ?? throw new JsonException("Ожидается массив чисел, а не null");

Console.WriteLine(restoredScores.Count);
Console.WriteLine(restoredScores[1]);


foreach (string test in new string[] { "[1,2]", "null", "[]]", "[1,\"два\"]" })
{
    try
    {
        List<int> testList = JsonSerializer.Deserialize<List<int>>(test)
            ?? throw new JsonException("Ожидается массив чисел, а не null");
        Console.WriteLine($"Восстановлено: {testList.Count} элементов");
    }
    catch (JsonException)
    {
        Console.WriteLine($"Ошибка JSON: {test}");
    }
}


Dictionary<string, int> resultsExample = new Dictionary<string, int>
{
    { "анна", 80 },
    { "борис", 90 }
};

string dictionaryJson = JsonSerializer.Serialize(
    resultsExample, new JsonSerializerOptions { WriteIndented = true });

Console.WriteLine(dictionaryJson);

Dictionary<string, int> restoredResults =
    JsonSerializer.Deserialize<Dictionary<string, int>>(dictionaryJson)
    ?? throw new JsonException("Ожидается объект результатов");

Console.WriteLine(restoredResults["анна"]);


string correctJson = JsonSerializer.Serialize(resultsExample);
Console.WriteLine(correctJson);

Dictionary<string, int> fromCorrect =
    JsonSerializer.Deserialize<Dictionary<string, int>>(correctJson)
    ?? throw new JsonException("Ожидается объект результатов");
Console.WriteLine(fromCorrect.Count);


string examplePath = Path.Combine(dataDirectory, "example-results.json");
SaveResults(examplePath, resultsExample);
Dictionary<string, int> loadedExample = LoadResults(examplePath);
Console.WriteLine(loadedExample["анна"]);


string damagedPath = Path.Combine(dataDirectory, "damaged-example.json");
File.WriteAllText(damagedPath, "{\"анна\":80,}", Encoding.UTF8);

Dictionary<string, int> loaded;

try
{
    loaded = LoadResults(damagedPath);
}
catch (JsonException)
{
    Console.WriteLine("Ошибка JSON: журнал не изменён");
    return;
}

SaveResults(damagedPath, loaded);

void SaveResults(string path, Dictionary<string, int> results)
{
    JsonSerializerOptions options = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    string json = JsonSerializer.Serialize(results, options);
    File.WriteAllText(path, json, Encoding.UTF8);
}

Dictionary<string, int> LoadResults(string path)
{
    string json = File.ReadAllText(path, Encoding.UTF8);

    Dictionary<string, int> results =
        JsonSerializer.Deserialize<Dictionary<string, int>>(json)
        ?? throw new JsonException("Ожидается объект результатов, а не null");

    foreach (KeyValuePair<string, int> entry in results)
    {
        if (entry.Key.Length == 0 ||
            entry.Key != entry.Key.Trim().ToLowerInvariant() ||
            entry.Value < 0 || entry.Value > 100)
        {
            throw new InvalidDataException("Недопустимое имя или результат в журнале");
        }
    }

    return results;
}
