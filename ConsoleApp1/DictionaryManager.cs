using System;

namespace ConsoleApp1;

public class DictionaryManager
{
    public string DictionaryType { get; set; }
    private List<Word> words = new List<Word>();
    public DictionaryManager(string dictionaryType) => DictionaryType = dictionaryType;

    public void AddWord(string word, string translation)
    {
        Word foundWord = words.FirstOrDefault(x => x.Name.ToLower() == word.ToLower());
        if (foundWord == null)
        {
            Word newWord = new Word(word);
            newWord.Translations.Add(translation);
            words.Add(newWord);
        }
        else
        {
            if (!foundWord.Translations.Contains(translation))
            {
                foundWord.Translations.Add(translation);
                Console.WriteLine("Переклад успішно додано");
            }
            else
                Console.WriteLine("Такий переклад вже існує");
        }
    }

    public void ShowTranslation(string word)
    {
        Word foundWord = words.FirstOrDefault(x => x.Name.ToLower() == word.ToLower());
        if (foundWord == null)
        {
            Console.WriteLine("Слово не знайдено");
            return;
        }

        Console.WriteLine($"Слово: {foundWord.Name}");
        Console.WriteLine("Переклади:");
        foreach (string translation in foundWord.Translations)
        {
            Console.WriteLine("- " + translation);
        }
    }

    public void ReplaceWord(string oldWord, string newWord)
    {
        Word foundWord = words.FirstOrDefault(x => x.Name.ToLower() == oldWord.ToLower());
        if (foundWord == null)
        {
            Console.WriteLine("Слово не знайдено");
            return;
        }

        foundWord.Name = newWord;
        Console.WriteLine("Слово замінено");
    }

    public void ReplaceTranslation(string word, string oldTranslation, string newTranslation)
    {
        Word foundWord = words.FirstOrDefault(x => x.Name.ToLower() == word.ToLower());
        if (foundWord == null)
        {
            Console.WriteLine("Слово не знайдено");
            return;
        }

        int index = foundWord.Translations.IndexOf(oldTranslation);
        if (index == -1)
        {
            Console.WriteLine("Переклад не знайдено");
            return;
        }

        foundWord.Translations[index] = newTranslation;
        Console.WriteLine("Переклад замінено");

    }

    public void DeleteWord(string word)
    {
        Word foundWord = words.FirstOrDefault(x => x.Name.ToLower() == word.ToLower());
        if (foundWord == null)
        {
            Console.WriteLine("Слово не знайдено");
            return;
        }

        words.Remove(foundWord);
        Console.WriteLine("Слово успішно видалено");

    }

    public void DeleteTranslation(string word, string translation)
    {
        Word foundWord = words.FirstOrDefault(x => x.Name.ToLower() == word.ToLower());
        if (foundWord == null)
        {
           Console.WriteLine("Слово не знайдено");
            return;
        }

        if (foundWord.Translations.Count == 1)
        {
            Console.WriteLine("Не можна видалити останній переклад");
            return;
        }

        bool removed = foundWord.Translations.Remove(translation);
        if (removed)
            Console.WriteLine("Переклад успішно видалено");
        else
            Console.WriteLine("Переклад не знайдено");
    }

    public List<Word> GetWords()
    {
        return words;
    }

    public void ShowAllWords()
    {
        if (words.Count == 0)
        {
            Console.WriteLine("Словник порожній");
            return;
        }
        Console.WriteLine($"\nТип словника: {DictionaryType}");

        foreach (Word word in words)
        {
            Console.Write(word.Name + ": ");
            Console.WriteLine(string.Join(", ", word.Translations));
        }
    }
    
}
