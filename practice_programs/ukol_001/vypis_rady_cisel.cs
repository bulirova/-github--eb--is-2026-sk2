Console.Clear();
string again = "";
/* rozhoduje o opakování programu
je to "a" aby se to dostalo při prvním spuštění do smyčky*/

while(again.ToLower() != "a")
{
    Console.WriteLine("********************************");
    Console.WriteLine("********** VYPIŠ ŘADY **********");
    Console.WriteLine("********************************");

    Console.Write("Zadejte první číslo řady (int): ");
    int first;

    Console.WriteLine();

    while(!int.TryParse(Console.ReadLine(), out first))
    {
        Console.Write("Chybný vstup. Zadejte znovu celé číslo (int): ");
    }


    Console.Write("Zadejte poslední číslo řady (int): ");
    int last;

    Console.WriteLine();

    while(!int.TryParse(Console.ReadLine(), out last))
    {
        Console.Write("Chybný vstup. Zadejte znovu celé číslo (int): ");
    }


    Console.Write("Zadejte diferenci (kladné celé číslo): ");
    int step;

    Console.WriteLine();

    while(!int.TryParse(Console.ReadLine(), out step) || step <= 0)
    {
        Console.Write("Chybný stup. Zadejte znovu celé kladné číslo: ");
    }

    Console.WriteLine();
    Console.WriteLine("===============================================");

    Console.WriteLine($"První číslo: {first}");
    Console.WriteLine($"Druhé číslo: {last}");
    Console.WriteLine($"Diference: {step}");

    Console.WriteLine("===============================================");
    Console.WriteLine();

    Console.WriteLine("Výpis číselné řady: ");

    if(first<=last)
    {
        int current = first;
        while(current <= last)
        {
            Console.WriteLine(current);
            current += step;
        }
    }
    else
    {
        Console.WriteLine("Řadu nelze vypsat.");
        Console.WriteLine("První číslo je větší, než poslední.");
        Console.WriteLine("Tento program umí vypsat pouze vzestupnou řadu.");
    }

    Console.WriteLine();
    Console.WriteLine("Pro ukončení programu stiskněte klávesu a. Následně stiskněte Enter. ");
    Console.WriteLine("V jiném případě se bude program opakovat.");
    Console.WriteLine();
    Console.WriteLine("Chcete program ukončit?");
    again = Console.ReadLine() ?? "";
}