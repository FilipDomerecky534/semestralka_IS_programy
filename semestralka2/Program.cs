string again = "a";

while (again == "a") // hlavní smyčka hry, umožňuje hrát znovu
{
    PlayGame();
    again = AskPlayAgain();
}

static void PlayGame() // jedna celá hra
{
    int floors = 20; // počet pater

    // obyčejní nepřátelé - na stejném indexu je jméno, životy a útok
    string[] names = { "Krysa", "Pavouk", "Kostlivec", "Netopýr", "Goblin", "Zombie", "Ork" };
    int[] enemyHp = { 40, 50, 60, 30, 45, 70, 70 };
    int[] enemyDmg = { 8, 12, 15, 6, 10, 10, 16 };

    // boss staty
    string bossName = "Drak (boss)";
    int bossHp = 400;
    int bossDmg = 25;

    //hrac staty
    int hp = 120;
    int dmg = 15;
    int potions = 2;

    Console.Clear();
    //lore hry
    WriteColor("Vesnici sužuje hladomor a její obyvatelé pomalu ztrácejí poslední naději. Staré legendy však vyprávějí o dávno zapomenutém pokladu ukrytém hluboko v dungeonu, ve 20. místnosti.\n" + "Říká se, že jeho bohatství by dokázalo zachránit celou vesnici. Nemáš už co ztratit. Popadneš svůj meč, překročíš práh dungeonu a vydáváš se vstříc neznámému nebezpečí.", ConsoleColor.Cyan);

    for (int floor = 1; floor <= floors; floor++) // postupně projdeme všechna patra
    {
        Console.WriteLine();
        Console.WriteLine($"--- Místnost {floor}/{floors} ---");
        Console.WriteLine("Vidíš troje dveře. 1 = levé, 2 = střední, 3 = pravé");
        int door = ReadNumber(1, 3);

        // náhodně určíme, za kterými dveřmi je bedna
        if (door == Random.Shared.Next(1, 4))
        {
            dmg += 10;
            hp += 5;
            potions++;
            WriteColor("Našel jsi bednu! +10 DMG, 5 HP a 1 lektvar.", ConsoleColor.Yellow);
        }
        else
        {
            Console.WriteLine("Za dveřmi žádná bedna není.");
        }

        string name;
        int currentHp;
        int attack;

        if (floor == floors) // poslední patro = boss
        {
            name = bossName;
            currentHp = bossHp;
            attack = bossDmg;
        }
        else // jinak náhodný nepřítel z pole
        {
            int index = Random.Shared.Next(names.Length);
            name = names[index];
            currentHp = enemyHp[index];
            attack = enemyDmg[index];
        }

        WriteColor($"Zaútočil na tebe nepřítel: {name}!", ConsoleColor.Red);

        while (currentHp > 0 && hp > 0) // souboj
        {
            Console.WriteLine();
            Console.WriteLine($"Ty: {hp} HP, {dmg} DMG | {name}: {currentHp} HP");
            Console.WriteLine($"1 = útok, 2 = lektvar ({potions}x), 3 = utéct z dungeonu");
            int choice = ReadNumber(1, 3);

            if (choice == 3)
            {
                WriteColor("Utekl jsi z dungeonu. Poklad tu zůstal.", ConsoleColor.Cyan);
                return; // ukončí hru
            }

            if (choice == 1)
            {
                currentHp -= dmg;
                Console.WriteLine($"Zasáhl jsi za {dmg}.");
            }
            else if (potions > 0)
            {
                potions--;
                hp += 30;
                WriteColor("Vypil jsi lektvar: +30 HP.", ConsoleColor.Green);
            }
            else
            {
                Console.WriteLine("Žádný lektvar nemáš.");
                continue; // nepřítel neútočí, hráč vybírá znovu
            }

            if (currentHp > 0) // živý nepřítel útočí
            {
                hp -= attack;
                WriteColor($"{name} tě zasáhl za {attack}.", ConsoleColor.Red);
            }
        }

        if (hp <= 0)
        {
            WriteColor("Zemřel jsi. Konec hry.", ConsoleColor.Red);
            return;
        }

        WriteColor($"{name} je poražen!", ConsoleColor.Green);
        if (floor < floors) // po bossovi nemažeme
        {
            Console.WriteLine("Stiskni Enter pro vstup do další místnosti...");
            Console.ReadLine();
            Console.Clear();
        }
    }

    WriteColor("Vyhrál jsi a poklad je tvůj!", ConsoleColor.Yellow);
}

static int ReadNumber(int min, int max) // načte číslo v rozsahu, nespadne na špatném vstupu
{
    int number;
    Console.Write("> ");

    while (true)
    {
        string? input = Console.ReadLine();
        if (input == null) Environment.Exit(0); // vstup skončil (Ctrl+Z)
        if (int.TryParse(input, out number) && number >= min && number <= max) break;
        Console.Write($"Zadej číslo od {min} do {max}: ");
    }

    return number;
}

static void WriteColor(string text, ConsoleColor color) // obarvy text a vrati barvu na default
{
    Console.ForegroundColor = color;
    Console.WriteLine(text);
    Console.ResetColor();
}

static string AskPlayAgain() // zeptá se hráče, jestli chce hrát znovu
{
    Console.Write("Chcete hrát znovu? (a/n): ");
    string answer = (Console.ReadLine() ?? "n").ToLower();

    while (answer != "a" && answer != "n")
    {
        Console.Write("Zadejte a nebo n: ");
        answer = (Console.ReadLine() ?? "n").ToLower();
    }

    return answer;
}