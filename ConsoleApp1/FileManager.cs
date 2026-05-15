using System;

namespace ConsoleApp1;

public interface IFileService
{
    void SaveToFile(DictionaryManager dictionary);
    void ExportWord(Word word);
    void LoadFromFile(DictionaryManager dictionary);
}

public class FileManager : IFileService
{
    public void SaveToFile(DictionaryManager dictionary)
    {
        if (dictionary.GetWords().Count == 0)
        {
            Console.WriteLine("Словник порожній, немає даних для збереження");
            return;
        }
        string fileName = dictionary.DictionaryType + ".txt";
        StreamWriter fileWriter = new StreamWriter(fileName);

        foreach (Word word in dictionary.GetWords())
        {
            string line = word.Name + ":" + string.Join(",", word.Translations);
            fileWriter.WriteLine(line);
        }

        fileWriter.Close();
        Console.WriteLine("Словник успішно збережено у файл");
    }

    public void LoadFromFile(DictionaryManager dictionary)
    {
        string fileName = dictionary.DictionaryType + ".txt";

        if (!File.Exists(fileName))
        {
            Console.WriteLine("Файл словника не знайдено");
            return;
        }

        StreamReader fileReader = new StreamReader(fileName);
        while (!fileReader.EndOfStream)
        {
            string line = fileReader.ReadLine();
            string[] parts = line.Split(':');
            string word = parts[0];
            string[] translations = parts[1].Split(',');

            foreach (string translation in translations)
            {
                dictionary.AddWord(word, translation);
            }
        }
        
        fileReader.Close();
        Console.WriteLine("Словник успішно завантажено");
    }

    public void ExportWord(Word word)
    {
        string fileName = word.Name + "_export.txt";
        StreamWriter fileWriter = new StreamWriter(fileName);

        fileWriter.WriteLine("Слово: " + word.Name);
        fileWriter.WriteLine("Переклади:");
        foreach (string translation in word.Translations)
        {
            fileWriter.WriteLine(translation);
        }

        fileWriter.Close();
        Console.WriteLine("Слово успішно експортовано у файл");
    }

}
