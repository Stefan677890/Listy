enum Miesiace
{
    Styczeń,
    Luty,
    Marzec,
    Kwiecień,
    Maj,
    Czerwiec,
    Lipiec,
    Sierpień,
    Wrzesień,
    Pazdziernik,
    Listopad,
    Grudzień
}

class Program
{
    static void Main()
    {
        List<string> listazakupow = new List<string>()
        {
            "Chleb",
            "Maslo",
            "Mleko",
            "Jajka",
            "Ser"
        };

        Console.WriteLine("Lista zakupów\n");
        foreach (string p in listazakupow)
            Console.WriteLine(p);

        listazakupow.Sort();
        Console.WriteLine("\nLista alfabetyczna\n");
        foreach (string p in listazakupow)
            Console.WriteLine(p);

        listazakupow.Remove("Chleb");
        listazakupow.Remove("Maslo");
        listazakupow.Remove("Mleko");

        Console.WriteLine("\nPo usunieciu 3 produktow\n");
        foreach (string p in listazakupow)
            Console.WriteLine(p);

        Console.WriteLine("\nPodaj miesiąc (po polsku z polskimi znakami)\n");
        string inputMiesiac = Console.ReadLine()!;

        Dictionary<string, string> slownik = new Dictionary<string, string>()
        {
            {"Styczeń", "January"},
            {"Luty", "February"},
            {"Marzec", "March"},
            {"Kwiecień", "April"},
            {"Maj", "May"},
            {"Czerwiec", "June"},
            {"Lipiec", "July"},
            {"Sierpień", "August"},
            {"Wrzesień", "September"},
            {"Pazdziernik", "October"},
            {"Listopad", "November"},
            {"Grudzień", "December"}
        };

        if (Enum.TryParse<Miesiace>(inputMiesiac, true, out Miesiace wybranyMiesiac))
        {
            int numerMiesiaca = (int)wybranyMiesiac + 1;
            Console.WriteLine($"Numer miesiąca {inputMiesiac} {numerMiesiaca}");

            if (slownik.ContainsKey(inputMiesiac))
                
                Console.WriteLine($"Po angielsku {slownik[inputMiesiac]}");
        }
        else
        {
            Console.WriteLine("Podaj normalny miesiąc");
        }
    }
}