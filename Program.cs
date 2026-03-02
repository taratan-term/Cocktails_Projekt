using System;
using System.Collections.Generic;
using System.Linq;
 
namespace CocktailConsoleApp
{
    public class Cocktail
    {
        public string Name { get; }
        public string Description { get; }
        public List<string> Ingredients { get; }
        public List<string> Tools { get; }
        public List<string> Steps { get; }
 
        public Cocktail(
            string name,
            string description,
            IEnumerable<string> ingredients,
            IEnumerable<string> tools,
            IEnumerable<string> steps)
        {
            Name = name;
            Description = description;
            Ingredients = ingredients.ToList();
            Tools = tools.ToList();
            Steps = steps.ToList();
        }
    }
 
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
 
            var cocktails = SeedCocktails();
 
            while (true)
            {
                Console.Clear();
                PrintHeader("🍸 Cocktail-Rezepte – Console Manager");
 
                Console.WriteLine("Optionen:");
                Console.WriteLine("  [1] Cocktail auswählen");
                Console.WriteLine("  [2] Suche nach Name");
                Console.WriteLine("  [3] Alle Cocktails anzeigen");
                Console.WriteLine("  [0] Beenden");
                Console.WriteLine();
 
                var choice = ReadInt("Deine Auswahl: ", min: 0, max: 3);
 
                switch (choice)
                {
                    case 0:
                        return;
 
                    case 1:
                        SelectAndRunCocktail(cocktails);
                        break;
 
                    case 2:
                        SearchAndRunCocktail(cocktails);
                        break;
 
                    case 3:
                        ShowAllCocktails(cocktails);
                        Pause("Enter, um zurück ins Menü zu gehen...");
                        break;
                }
            }
        }
 
        private static void SelectAndRunCocktail(List<Cocktail> cocktails)
        {
            Console.Clear();
            PrintHeader("Cocktail auswählen");
 
            for (int i = 0; i < cocktails.Count; i++)
                Console.WriteLine($"  [{i + 1}] {cocktails[i].Name}");
 
            Console.WriteLine("  [0] Abbrechen");
            Console.WriteLine();
 
            int selection = ReadInt("Nummer: ", min: 0, max: cocktails.Count);
            if (selection == 0) return;
 
            RunCocktail(cocktails[selection - 1]);
        }
 
        private static void SearchAndRunCocktail(List<Cocktail> cocktails)
        {
            Console.Clear();
            PrintHeader("Suche nach Name");
 
            Console.Write("Suchbegriff: ");
            string term = (Console.ReadLine() ?? "").Trim();
 
            var results = cocktails
                .Where(c => c.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
                .ToList();
 
            Console.WriteLine();
            if (!results.Any())
            {
                Console.WriteLine("Keine Treffer.");
                Pause("Enter, um zurückzugehen...");
                return;
            }
 
            Console.WriteLine("Treffer:");
            for (int i = 0; i < results.Count; i++)
                Console.WriteLine($"  [{i + 1}] {results[i].Name}");
 
            Console.WriteLine("  [0] Abbrechen");
            Console.WriteLine();
 
            int selection = ReadInt("Nummer: ", min: 0, max: results.Count);
            if (selection == 0) return;
 
            RunCocktail(results[selection - 1]);
        }
 
        private static void ShowAllCocktails(List<Cocktail> cocktails)
        {
            Console.Clear();
            PrintHeader("Alle Cocktails");
            foreach (var c in cocktails.OrderBy(c => c.Name))
                Console.WriteLine($"- {c.Name} – {c.Description}");
            Console.WriteLine();
        }
 
        private static void RunCocktail(Cocktail cocktail)
        {
            Console.Clear();
            PrintHeader(cocktail.Name);
            Console.WriteLine(cocktail.Description);
            Console.WriteLine();
 
            Console.WriteLine("Zutaten:");
            foreach (var ing in cocktail.Ingredients)
                Console.WriteLine($"  • {ing}");
            Console.WriteLine();
 
            Console.WriteLine("Tools:");
            foreach (var tool in cocktail.Tools)
                Console.WriteLine($"  • {tool}");
            Console.WriteLine();
 
            Pause("Enter, um mit der Schritt-für-Schritt-Anleitung zu starten...");
 
            for (int i = 0; i < cocktail.Steps.Count; i++)
            {
                Console.Clear();
                PrintHeader($"{cocktail.Name} – Schritt {i + 1}/{cocktail.Steps.Count}");
                Console.WriteLine(cocktail.Steps[i]);
                Console.WriteLine();
                Pause(i == cocktail.Steps.Count - 1
                    ? "Fertig! Enter, um zurück ins Menü zu gehen..."
                    : "Enter für den nächsten Schritt...");
            }
        }
 
        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                var raw = Console.ReadLine();
 
                if (int.TryParse(raw, out int value) && value >= min && value <= max)
                    return value;
 
                Console.WriteLine($"Bitte eine Zahl zwischen {min} und {max} eingeben.");
            }
        }
 
        private static void Pause(string message)
        {
            Console.WriteLine(message);
            Console.ReadLine();
        }
 
        private static void PrintHeader(string title)
        {
            Console.WriteLine(new string('=', title.Length + 6));
            Console.WriteLine($"== {title} ==");
            Console.WriteLine(new string('=', title.Length + 6));
            Console.WriteLine();
        }
 
        private static List<Cocktail> SeedCocktails()
        {
            return new List<Cocktail>
            {
                new Cocktail(
                    name: "Mojito",
                    description: "Frisch, minzig, limettig – klassischer Rum-Cocktail.",
                    ingredients: new[]
                    {
                        "50 ml weißer Rum",
                        "1 Limette (in Stücke)",
                        "2 TL Zucker (oder Zuckersirup)",
                        "8–10 Minzblätter",
                        "Sodawasser",
                        "Crushed Ice"
                    },
                    tools: new[]
                    {
                        "Highball-Glas",
                        "Stößel",
                        "Barlöffel"
                    },
                    steps: new[]
                    {
                        "Limettenstücke und Zucker ins Glas geben.",
                        "Mit dem Stößel vorsichtig andrücken, damit Saft austritt (nicht zu stark – Bitterstoffe vermeiden).",
                        "Minzblätter dazugeben und ganz leicht anpressen (nur Aroma lösen).",
                        "Glas mit Crushed Ice auffüllen.",
                        "Rum eingießen und kurz umrühren.",
                        "Mit Sodawasser auffüllen, nochmal sanft umrühren und mit Minze/Limette garnieren."
                    }
                ),
 
                new Cocktail(
                    name: "Gin Tonic",
                    description: "Schnell, clean, bitter-frisch – Highball-Klassiker.",
                    ingredients: new[]
                    {
                        "50 ml Gin",
                        "150–200 ml Tonic Water",
                        "Eiswürfel",
                        "Garnitur: Zitrone/Limette oder Gurke (je nach Gin)"
                    },
                    tools: new[]
                    {
                        "Highball- oder Ballonglas",
                        "Barlöffel (optional)"
                    },
                    steps: new[]
                    {
                        "Glas großzügig mit Eis füllen (kalt = weniger Verwässerung).",
                        "Gin über das Eis gießen.",
                        "Mit Tonic Water langsam auffüllen (Kohlensäure behalten).",
                        "Einmal kurz und sanft umrühren.",
                        "Mit passender Garnitur servieren."
                    }
                ),
 
                new Cocktail(
                    name: "Whiskey Sour",
                    description: "Süß-sauer mit Whiskey – optional mit Eiweiß schön cremig.",
                    ingredients: new[]
                    {
                        "60 ml Bourbon/Whiskey",
                        "30 ml Zitronensaft",
                        "20 ml Zuckersirup",
                        "Optional: 20–30 ml Eiweiß (oder Aquafaba)",
                        "Eiswürfel"
                    },
                    tools: new[]
                    {
                        "Shaker",
                        "Sieb/Strainer",
                        "Tumbler oder Coupette"
                    },
                    steps: new[]
                    {
                        "Whiskey, Zitronensaft und Zuckersirup in den Shaker geben.",
                        "Optional: Eiweiß dazugeben.",
                        "Dry Shake: 10–15 Sekunden ohne Eis kräftig shaken (für Schaum).",
                        "Eis dazugeben und nochmal 10–15 Sekunden shaken.",
                        "In ein Glas abseihen (auf Eis oder ohne Eis – je nach Glas).",
                        "Optional garnieren (z.B. Zitronenzeste oder Bitter-Tropfen)."
                    }
                )
            };
        }
    }
}