using System;

while (true)
{
    Console.WriteLine("=== VÝPIS ČÍSELNÉ ŘADY ===");

    if (ReadInteger("Zadejte první číslo řady: ") is not int first ||
        ReadInteger("Zadejte poslední číslo řady: ") is not int last)
    {
        return;
    }

    int step;
    while (true)
    {
        if (ReadInteger("Zadejte krok řady: ") is not int enteredStep)
        {
            return;
        }

        if (enteredStep == 0)
        {
            Console.WriteLine("Krok musí být nenulový.");
        }
        else if ((first < last && enteredStep < 0) || (first > last && enteredStep > 0))
        {
            Console.WriteLine(first < last
                ? "Pro vzestupnou řadu zadejte kladný krok."
                : "Pro sestupnou řadu zadejte záporný krok.");
        }
        else
        {
            step = enteredStep;
            break;
        }
    }

    Console.WriteLine("Výpis číselné řady:");
    // Další člen může překročit rozsah int ještě před kontrolou meze.
    for (long current = first; step > 0 ? current <= last : current >= last; current += step)
    {
        Console.WriteLine(current);
    }

    Console.Write("Chcete program ukončit? Zadejte a pro ano: ");
    string? answer = Console.ReadLine();
    if (answer is null || string.Equals(answer.Trim(), "a", StringComparison.OrdinalIgnoreCase))
    {
        return;
    }
}

static int? ReadInteger(string prompt)
{
    Console.Write(prompt);
    while (Console.ReadLine() is string input)
    {
        if (int.TryParse(input, out int value))
        {
            return value;
        }

        Console.Write("Neplatný vstup. Zadejte celé číslo v rozsahu int: ");
    }

    return null;
}
