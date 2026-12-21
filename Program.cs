// ==========================================
//  Správce domácího rozpočtu
//  Semestrální projekt – Informace a systémy
// ==========================================

using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8; // aby fungovala čeština a znak █

// ---------- DATA ----------
string[] kategorie = { "Bydlení", "Jídlo", "Doprava", "Volný čas", "Ostatní" };
string[] mesice = { "Leden", "Únor", "Březen", "Duben", "Květen", "Červen",
                    "Červenec", "Srpen", "Září", "Říjen", "Listopad", "Prosinec" };

double[] prijmy = new double[12];                     // příjem v každém měsíci
double[,] vydaje = new double[12, kategorie.Length];  // výdaje: [měsíc, kategorie]
double[] limity = new double[kategorie.Length];       // limit pro každou kategorii (0 = bez limitu)

const string souborDat = "rozpocet.txt";              // soubor, do kterého se data ukládají

// Při spuštění zkusíme načíst data uložená minule
NactiData();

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
    Console.WriteLine("5 - Roční statistiky");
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
        case "5":
            VypisStatistiky();
            break;
        case "0":
            programBezi = false;
            break;
        default:
            VypisChybu("Neplatná volba, zkus to znovu.");
            break;
    }
}

UlozData();
Console.WriteLine("Data uložena. Nashledanou!");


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
    UlozData();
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
    UlozData();
}

// Nastaví měsíční limit pro vybranou kategorii
void NastavLimit()
{
    int kat = VyberKategorii();
    double limit = NactiCastku("Měsíční limit (Kč, 0 = bez limitu): ", 0, 10000000);

    limity[kat] = limit;
    VypisUspech($"Limit pro {kategorie[kat]} nastaven na {limit:N2} Kč.");
    UlozData();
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

// Roční statistiky: součty, průměr, nejdražší měsíc, seřazení kategorií a top 3
void VypisStatistiky()
{
    Console.WriteLine("===== ROČNÍ STATISTIKY =====");

    // --- 1) Součty: za každý měsíc, za každou kategorii a za celý rok ---
    double[] vydajeMesice = new double[12];
    double[] vydajeKategorie = new double[kategorie.Length];
    double celkemPrijmy = 0;
    double celkemVydaje = 0;

    for (int m = 0; m < 12; m++)
    {
        celkemPrijmy += prijmy[m];

        for (int k = 0; k < kategorie.Length; k++)
        {
            vydajeMesice[m] += vydaje[m, k];     // součet řádku tabulky (měsíc)
            vydajeKategorie[k] += vydaje[m, k];  // součet sloupce tabulky (kategorie)
            celkemVydaje += vydaje[m, k];        // součet celé tabulky
        }
    }

    // Bez výdajů nemá smysl počítat průměr ani řadit
    if (celkemVydaje == 0)
    {
        VypisVarovani("Zatím nejsou zadané žádné výdaje.");
        return;
    }

    Console.WriteLine($"{"Příjmy za rok",-24} {celkemPrijmy,12:N2} Kč");
    Console.WriteLine($"{"Výdaje za rok",-24} {celkemVydaje,12:N2} Kč");

    double rocniZustatek = celkemPrijmy - celkemVydaje;
    if (rocniZustatek < 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Green;
    }
    Console.WriteLine($"{"Roční zůstatek",-24} {rocniZustatek,12:N2} Kč");
    Console.ResetColor();

    // --- 2) PRŮMĚR: průměrné výdaje za měsíc (jen měsíce, kde nějaké výdaje jsou) ---
    int pocetMesicuSVydaji = 0;
    for (int m = 0; m < 12; m++)
    {
        if (vydajeMesice[m] > 0)
        {
            pocetMesicuSVydaji++;
        }
    }
    double prumer = celkemVydaje / pocetMesicuSVydaji; // double / int = desetinné číslo
    Console.WriteLine($"{"Průměrné výdaje/měsíc",-24} {prumer,12:N2} Kč");

    // --- 3) EXTRÉM: nejdražší měsíc (maximum a VŠECHNY jeho pozice) ---
    double max = vydajeMesice[0];
    for (int m = 1; m < 12; m++)
    {
        if (vydajeMesice[m] > max)
        {
            max = vydajeMesice[m];
        }
    }

    string nejdrazsiMesice = "";
    for (int m = 0; m < 12; m++)
    {
        if (vydajeMesice[m] == max)          // může jich být víc se stejnou částkou
        {
            if (nejdrazsiMesice != "")
            {
                nejdrazsiMesice += ", ";
            }
            nejdrazsiMesice += mesice[m];
        }
    }
    Console.WriteLine($"{"Nejdražší měsíc",-24} {nejdrazsiMesice} ({max:N2} Kč)");

    // --- 4) ŘAZENÍ: bubble sort kategorií podle útraty (od největší) ---
    // Uděláme si kopie, aby původní pole zůstala beze změny
    string[] serazeneNazvy = new string[kategorie.Length];
    double[] serazeneCastky = new double[kategorie.Length];
    for (int k = 0; k < kategorie.Length; k++)
    {
        serazeneNazvy[k] = kategorie[k];
        serazeneCastky[k] = vydajeKategorie[k];
    }

    int n = serazeneCastky.Length;
    for (int i = 0; i < n - 1; i++)
    {
        for (int j = 0; j < n - 1 - i; j++)
        {
            // Když je vlevo menší číslo než vpravo, prohodíme je (řadíme sestupně)
            if (serazeneCastky[j] < serazeneCastky[j + 1])
            {
                double pomocnaCastka = serazeneCastky[j];
                serazeneCastky[j] = serazeneCastky[j + 1];
                serazeneCastky[j + 1] = pomocnaCastka;

                // Se stejným prohozením musíme prohodit i názvy, aby k sobě pořád patřily
                string pomocnyNazev = serazeneNazvy[j];
                serazeneNazvy[j] = serazeneNazvy[j + 1];
                serazeneNazvy[j + 1] = pomocnyNazev;
            }
        }
    }

    // Výpis seřazených kategorií s textovým grafem
    Console.WriteLine();
    Console.WriteLine("Kategorie podle útraty:");
    for (int i = 0; i < n; i++)
    {
        // Délka sloupečku: největší kategorie má 20 znaků, ostatní poměrně méně
        int delka = (int)Math.Round(serazeneCastky[i] / serazeneCastky[0] * 20);
        string graf = new string('█', delka);
        Console.WriteLine($"  {serazeneNazvy[i],-12} {graf,-20} {serazeneCastky[i],12:N2} Kč");
    }

    // --- 5) STUPNĚ VÍTĚZŮ: top 3 kategorie (jen ty, kde nějaké výdaje jsou) ---
    Console.WriteLine();
    Console.WriteLine("Stupně vítězů – kde utrácíš nejvíc:");
    for (int i = 0; i < 3 && i < n; i++)
    {
        if (serazeneCastky[i] > 0)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  {i + 1}. místo: {serazeneNazvy[i]} ({serazeneCastky[i]:N2} Kč)");
            Console.ResetColor();
        }
    }
}


// =====================================================
//  UKLÁDÁNÍ A NAČÍTÁNÍ DAT (soubor rozpocet.txt)
// =====================================================
// Formát souboru:
//   1. řádek:      limity kategorií oddělené středníkem
//   2.–13. řádek:  jeden měsíc: příjem;výdaj kat. 1;výdaj kat. 2;...

// Uloží všechna data do souboru
void UlozData()
{
    try
    {
        string[] radky = new string[13];

        // 1. řádek: limity
        string[] limityText = new string[kategorie.Length];
        for (int k = 0; k < kategorie.Length; k++)
        {
            limityText[k] = limity[k].ToString(CultureInfo.InvariantCulture);
        }
        radky[0] = string.Join(";", limityText);

        // Další řádky: měsíce
        for (int m = 0; m < 12; m++)
        {
            string radek = prijmy[m].ToString(CultureInfo.InvariantCulture);
            for (int k = 0; k < kategorie.Length; k++)
            {
                radek += ";" + vydaje[m, k].ToString(CultureInfo.InvariantCulture);
            }
            radky[m + 1] = radek;
        }

        File.WriteAllLines(souborDat, radky);
    }
    catch (Exception)
    {
        // try/catch zajistí, že program nespadne, když se soubor nedá zapsat
        VypisChybu("Data se nepodařilo uložit.");
    }
}

// Načte data ze souboru (pokud existuje)
void NactiData()
{
    if (!File.Exists(souborDat))
    {
        return; // první spuštění – žádná data zatím nejsou
    }

    try
    {
        string[] radky = File.ReadAllLines(souborDat);

        if (radky.Length < 13)
        {
            VypisVarovani("Soubor s daty je neúplný, začínám s prázdným rozpočtem.");
            return;
        }

        // 1. řádek: limity
        string[] limityText = radky[0].Split(';');
        for (int k = 0; k < kategorie.Length && k < limityText.Length; k++)
        {
            double.TryParse(limityText[k], NumberStyles.Float, CultureInfo.InvariantCulture, out limity[k]);
        }

        // Další řádky: příjem a výdaje každého měsíce
        for (int m = 0; m < 12; m++)
        {
            string[] casti = radky[m + 1].Split(';');

            double.TryParse(casti[0], NumberStyles.Float, CultureInfo.InvariantCulture, out prijmy[m]);

            for (int k = 0; k < kategorie.Length && k + 1 < casti.Length; k++)
            {
                double.TryParse(casti[k + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out vydaje[m, k]);
            }
        }

        VypisUspech("Data načtena ze souboru.");
    }
    catch (Exception)
    {
        VypisChybu("Soubor se nepodařilo načíst, začínám s prázdným rozpočtem.");
    }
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

        if (double.TryParse(vstup, NumberStyles.Float, CultureInfo.InvariantCulture, out double castka)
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