using System;

namespace ConsoleApp1;

public class Word
{
    public string Name {get; set;}
    public List<string> Translations { get; set; }
    public Word(string name)
    {
        Name = name;
        Translations = new List<string>();
    }

}
