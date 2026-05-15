using System;
using static System.Console;
namespace ConsoleApp1;

class Program
{
    static void Main()
    {
        Write("Введіть тип словника: ");
        string dictionaryType = ReadLine();

        DictionaryManager dictionary = new DictionaryManager(dictionaryType);
        IFileService fileService = new FileManager();
        
        MenuManager menu = new MenuManager(dictionary, fileService);

        menu.Start();
    }
}
