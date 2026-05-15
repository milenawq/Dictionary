using System;
using static System.Console;
namespace ConsoleApp1;

public class MenuManager
{
    private DictionaryManager dictionary;
    private IFileService fileService;
    public MenuManager(DictionaryManager dictionary, IFileService fileService)
    {
        this.dictionary = dictionary;
        this.fileService = fileService;
    }

    public void Start()
    {
        while (true)
        {
            ShowMenu();

            Write("Ваш вибір: ");
            string choice = ReadLine();

            switch (choice)
            {
                case "1":
                    AddWordMenu();
                    break;

                case "2":
                    ShowTranslationMenu();
                    break;

                case "3":
                    ReplaceWordMenu();
                    break;

                case "4":
                    ReplaceTranslationMenu();
                    break;

                case "5":
                    DeleteWordMenu();
                    break;

                case "6":
                    DeleteTranslationMenu();
                    break;

                case "7":
                    fileService.SaveToFile(dictionary);
                    break;

                case "8":
                    fileService.LoadFromFile(dictionary);
                    break;

                case "9":
                    ExportWordMenu();
                    break;

                case "10":
                    dictionary.ShowAllWords();
                    break;

                case "0":
                    WriteLine("Ви вийшли з програми!");
                    return;

                default:
                    WriteLine("Невірний пункт меню");
                    break;
            }
        }
    }

    private void ShowMenu()
    {
        WriteLine("\n========== МЕНЮ ==========");
        WriteLine("1 - Додати слово");
        WriteLine("2 - Показати переклад");
        WriteLine("3 - Замінити слово");
        WriteLine("4 - Замінити переклад");
        WriteLine("5 - Видалити слово");
        WriteLine("6 - Видалити переклад");
        WriteLine("7 - Зберегти у файл");
        WriteLine("8 - Завантажити словник з файлу");
        WriteLine("9 - Експортувати слово у файл");
        WriteLine("10 - Показати весь словник");
        WriteLine("0 - Вихід");
    }

    private void AddWordMenu()
    {
        Write("Введіть слово: ");
        string word = ReadLine();

        Write("Введіть переклад: ");
        string translation = ReadLine();

        dictionary.AddWord(word, translation);
        WriteLine("Слово успішно додано!");
    }

    private void ShowTranslationMenu()
    {
        Write("Введіть слово: ");
        string word = ReadLine();

        dictionary.ShowTranslation(word);
    }

    private void ReplaceWordMenu()
    {
        Write("Введіть старе слово: ");
        string oldWord = ReadLine();

        Write("Введіть нове слово: ");
        string newWord = ReadLine();

        dictionary.ReplaceWord(oldWord, newWord);
    }

    private void ReplaceTranslationMenu()
    {
        Write("Введіть слово: ");
        string word = ReadLine();

        Write("Введіть старий переклад: ");
        string oldTranslation = ReadLine();

        Write("Введіть новий переклад: ");
        string newTranslation = ReadLine();

        dictionary.ReplaceTranslation(word, oldTranslation, newTranslation);
    }

    private void DeleteWordMenu()
    {
        Write("Введіть слово: ");
        string word = ReadLine();

        dictionary.DeleteWord(word);
    }

    private void DeleteTranslationMenu()
    {
        Write("Введіть слово: ");
        string word = ReadLine();

        Write("Введіть переклад: ");
        string translation = ReadLine();

        dictionary.DeleteTranslation(word, translation);
    }

    private void ExportWordMenu()
    {
        Write("Введіть слово: ");
        string wordName = ReadLine();

        Word foundWord = dictionary.GetWords().FirstOrDefault(x => x.Name.ToLower() == wordName.ToLower());

        if (foundWord == null)
        {
            WriteLine("Слово не знайдено");
            return; 
        }

        fileService.ExportWord(foundWord);
    }   
}