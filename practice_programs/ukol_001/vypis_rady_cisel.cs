Console.Clear();
Console.WriteLine();

string again = "";
/* rozhoduje o opakování programu
je to "a" aby se to dostalo při prvním spuštění do smyčky*/

int is_int ()
{
    int x;
    while(!int.TryParse(Console.ReadLine(),out x))
    {
        Console.Write("Chybný vstup. Zadejte znovu celé číslo: ");
    }
    return x;
}

while(again.ToLower() != "a")
{
    Console.WriteLine("********************************");
    Console.WriteLine("********** VYPIŠ ŘADY **********");
    Console.WriteLine("********************************");

    Console.WriteLine();

    Console.Write("Zadejte první číslo řady (int): ");
    int first;

    Console.WriteLine();

    first = is_int();

    Console.Write("Zadejte poslední číslo řady (int): ");
    int last;

    Console.WriteLine();

    last = is_int();

    Console.Write("Zadejte diferenci (kladné celé číslo): ");
    int step;

    Console.WriteLine();

    step = is_int();
    while (step <= 0 )
    {
        Console.Write("Chybný vstup. Diferenciace musí být kladné celé číslo. Prosím, zadejte znovu: ");
        step = is_int();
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
        Console.WriteLine("Zvolili jste vzestupnou číselnou řadu.");

        int current = first;
        while(current <= last)
        {
            Console.WriteLine(current);
            current += step;
        }
    }
    else
    {
        Console.WriteLine("Zvolili jste sestupnou číselnou řadu.");
        int current = first;
        while(current >= last)
        {
            Console.WriteLine(current);
            current -= step;
        }
    }

    Console.WriteLine();
    Console.WriteLine("Pro ukončení programu stiskněte klávesu a. Následně stiskněte Enter. ");
    Console.WriteLine("V jiném případě se bude program opakovat.");
    Console.WriteLine();
    Console.WriteLine("Chcete program ukončit?");
    again = Console.ReadLine() ?? "";
}