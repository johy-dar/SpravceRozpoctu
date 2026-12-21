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
double[] limity = new double[kategorie.Length];       // limit pro každou kategorii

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

    switch (volba)
    {
        case "1":
            Console.WriteLine("Tady bude přidání příjmu.");
            break;
        case "2":
            Console.WriteLine("Tady bude přidání výdaje.");
            break;
        case "3":
            Console.WriteLine("Tady bude nastavení limitu.");
            break;
        case "4":
            Console.WriteLine("Tady bude přehled.");
            break;
        case "0":
            programBezi = false;
            break;
        default:
            Console.WriteLine("Neplatná volba, zkus to znovu.");
            break;
    }
}

Console.WriteLine("Nashledanou!");