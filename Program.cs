// ==========================================
//  Správce domácího rozpočtu
//  Semestrální projekt – Informace a systémy
// ==========================================

Console.OutputEncoding = System.Text.Encoding.UTF8; // aby fungovala čeština

// ---------- DATA ----------
string[] kategorie = { "Bydlení", "Jídlo", "Doprava", "Volný čas", "Ostatní" };
string[] mesice = { "Leden", "Únor", "Březen", "Duben", "Květen", "Červen",
                    "Červenec", "Srpen", "Září", "Říjen", "Listopad", "Prosinec" };

double[] prijmy = new double[12];                     // příjem v každém měsíci
double[,] vydaje = new double[12, kategorie.Length];  // výdaje: [měsíc, kategorie]
double[] limity = new double[kategorie.Length];       // limit pro každou kategorii (0 = bez limitu)

// ---------- HLAVNÍ MENU ----------
bool programBezi = true;

while (programBezi)
{
    Console.WriteLine();
    Console.WriteLine("===== SPRÁVCE ROZPOČTU =====");
    Console.WriteLine("1 - Přidat příjem");
    Console.WriteLine("2 - Přidat výdaj");
    Console.WriteLine("3 - Nastavit limit");
    Console.WriteLine("4 - Přehled měsíce");
    Console.WriteLine("0 - Konec");
    Console.Write("Vyber možnost: ");

    string? volba = Console.ReadLine();
    Console.WriteLine();

    switch (volba)
    {
        case "1":
            PridejPrijem();
            break;
        case "2":
            PridejVydaj();
            break;
        case "3":
            NastavLimit();
            break;
        case "4":
            VypisPrehledMesice();
            break;
        case "0":
            programBezi = false;
            break;
        default:
            VypisChybu("Neplatná volba, zkus to znovu.");
            break;
    }
}

Console.WriteLine("Nashledanou!");


// =====================================================
//  METODY – hlavní funkce programu
// =====================================================

// Přidá příjem do vybraného měsíce
void PridejPrijem()
{
    int mesic = VyberMesic();
    double castka = NactiCastku("Částka příjmu (Kč): ", 1, 10000000);

    prijmy[mesic] += castka; // += znamená "přičti k tomu, co už tam je"
    VypisUspech($"Příjem {castka:N2} Kč přidán do měsíce {mesice[mesic]}.");
}

// Přidá výdaj do vybraného měsíce a kategorie, zkontroluje limit
void PridejVydaj()
{
    int mesic = VyberMesic();
    int kat = VyberKategorii();
    double castka = NactiCastku("Částka výdaje (Kč): ", 1, 10000000);

    vydaje[mesic, kat] += castka;
    VypisUspech($"Výdaj {castka:N2} Kč přidán: {mesice[mesic]} – {kategorie[kat]}.");

    // Kontrola limitu (0 znamená, že limit není nastavený)
    if (limity[kat] > 0 && vydaje[mesic, kat] > limity[kat])
    {
        VypisVarovani($"Pozor! V kategorii {kategorie[kat]} jsi překročila limit {limity[kat]:N2} Kč.");
    }
}

// Nastaví měsíční limit pro vybranou kategorii
void NastavLimit()
{
    int kat = VyberKategorii();
    double limit = NactiCastku("Měsíční limit (Kč, 0 = bez limitu): ", 0, 10000000);

    limity[kat] = limit;
    VypisUspech($"Limit pro {kategorie[kat]} nastaven na {limit:N2} Kč.");
}

// Vypíše přehled vybraného měsíce: výdaje po kategoriích, barvy podle limitu, zůstatek
void VypisPrehledMesice()
{
    int mesic = VyberMesic();
    Console.WriteLine();
    Console.WriteLine($"===== PŘEHLED: {mesice[mesic].ToUpper()} =====");

    double celkemVydaje = 0;

    // Projdeme všechny kategorie v daném měsíci
    for (int k = 0; k < kategorie.Length; k++)
    {
        double castka = vydaje[mesic, k];

        // Barva podle limitu: červená = překročen, žlutá = nad 80 %, jinak normální
        if (limity[k] > 0 && castka > limity[k])
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        else if (limity[k] > 0 && castka > limity[k] * 0.8)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
        }

        Console.WriteLine($"{kategorie[k],-12} {castka,12:N2} Kč");
        Console.ResetColor();

        celkemVydaje += castka; // přičteme výdaj kategorie k celkovému součtu
    }

    Console.WriteLine("-----------------------------");
    Console.WriteLine($"{"Příjmy",-12} {prijmy[mesic],12:N2} Kč");
    Console.WriteLine($"{"Výdaje",-12} {celkemVydaje,12:N2} Kč");

    // Zůstatek = příjmy měsíce minus všechny výdaje měsíce
    double zustatek = prijmy[mesic] - celkemVydaje;

    // Barva podle zůstatku: v mínusu červeně, jinak zeleně
    if (zustatek < 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
    }

    Console.WriteLine($"{"Zůstatek",-12} {zustatek,12:N2} Kč");
    Console.ResetColor(); // vrátíme normální barvu
}


// =====================================================
//  POMOCNÉ METODY – výběr a bezpečné načítání vstupů
// =====================================================

// Vypíše měsíce a nechá uživatele vybrat. Vrací index 0–11.
int VyberMesic()
{
    for (int i = 0; i < mesice.Length; i++)
    {
        Console.WriteLine($"  {i + 1} - {mesice[i]}");
    }
    return NactiCeleCislo("Vyber měsíc (1-12): ", 1, 12) - 1; // -1, protože pole začíná od 0
}

// Vypíše kategorie a nechá uživatele vybrat. Vrací index 0–4.
int VyberKategorii()
{
    for (int i = 0; i < kategorie.Length; i++)
    {
        Console.WriteLine($"  {i + 1} - {kategorie[i]}");
    }
    return NactiCeleCislo($"Vyber kategorii (1-{kategorie.Length}): ", 1, kategorie.Length) - 1;
}

// Bezpečně načte celé číslo v rozsahu min–max. Ptá se, dokud uživatel nezadá správně.
int NactiCeleCislo(string zprava, int min, int max)
{
    while (true)
    {
        Console.Write(zprava);
        string? vstup = Console.ReadLine();

        if (int.TryParse(vstup, out int cislo) && cislo >= min && cislo <= max)
        {
            return cislo;
        }
        VypisChybu($"Zadej celé číslo od {min} do {max}.");
    }
}

// Bezpečně načte částku (desetinné číslo). Funguje s čárkou i tečkou (12,50 i 12.50).
double NactiCastku(string zprava, double min, double max)
{
    while (true)
    {
        Console.Write(zprava);
        string? vstup = Console.ReadLine()?.Replace(',', '.');

        if (double.TryParse(vstup, System.Globalization.NumberStyles.Float,
                            System.Globalization.CultureInfo.InvariantCulture, out double castka)
            && castka >= min && castka <= max)
        {
            return castka;
        }
        VypisChybu($"Zadej částku od {min} do {max} Kč.");
    }
}

// Barevné výpisy
void VypisChybu(string text)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(text);
    Console.ResetColor();
}

void VypisUspech(string text)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(text);
    Console.ResetColor();
}

void VypisVarovani(string text)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine(text);
    Console.ResetColor();
}