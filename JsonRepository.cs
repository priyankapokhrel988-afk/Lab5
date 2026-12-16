using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

/// <summary>
/// Generic persistence layer (Week 6 generics): saves and loads a List&lt;T&gt; as JSON.
/// Used for both players (results.json) and users (users.json).
/// </summary>
public class JsonRepository<T>
{
    private string filePath;

    public JsonRepository(string filePath)
    {
        this.filePath = filePath;
    }

    public string FilePath
    {
        get { return filePath; }
    }

    public void Save(List<T> items)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(filePath, JsonSerializer.Serialize(items, options));
    }

    public List<T> Load()
    {
        try
        {
            List<T> items = JsonSerializer.Deserialize<List<T>>(File.ReadAllText(filePath));
            return items ?? new List<T>();
        }
        catch (FileNotFoundException)
        {
            Logger.GetInstance().Log(filePath + " not found. Starting with an empty list.");
            return new List<T>();
        }
        catch (JsonException ex)
        {
            Logger.GetInstance().Log("Malformed JSON in " + filePath + ": " + ex.Message);
            return new List<T>();
        }
    }
}
