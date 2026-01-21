using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Media;

namespace MozartTerningSpil
{
    public class Throw
    {
        public static void Main()
        {
            List<string> instruments = new List<string> // Laver en liste til til de forskellige instrumenter
            {
                "clarinet",
                "flute-harp",
                "mbira",
                "piano",
            };

            string inputInstrument = "";

            // En while loop der giver brugeren mulighed for at vælge instrument
            while (true)
            {
                Console.WriteLine("What instrument would you like to use?\nClarinet\nFlute-Harp\nMbira\nPiano\n");
                inputInstrument = Console.ReadLine()?.ToLower() ?? "";

                if (!instruments.Contains(inputInstrument)) // In case brugeren vælger noget der ikke er på listen
                {
                    Console.WriteLine("Invalid choice, please select an instrument from the list.");
                    continue;
                }
                break;
            }

            // Skaber den tilfældige mulighed for terningerne + skaber vores soundplayer som vi bruger senere
            Random rnd = new Random();
            SoundPlayer player = new SoundPlayer();

            Console.WriteLine("\nPlaying Minuet (16 phrases)...");
            for (int i = 0; i < 16; i++) // For loop der køre igennem indtil det rammer 16
            {
                // Roller 2 terningere
                int die1 = rnd.Next(1, 7);
                int die2 = rnd.Next(1, 7);
                int sum = die1 + die2; // Finder summen

                // Hvis terningen rammer 6 skal det dokumenteres i en anden klasse
                if (die1 == 6)
                {
                    Count.ThrowCounter();
                }
                if (die2 == 6)
                {
                    Count.ThrowCounter();
                }

                Console.WriteLine($"Phrase {i}: Rolled {die1} + {die2} = {sum}"); // Fortæller slagne + sum
                
                string filePath = Path.Combine("mozart", inputInstrument, $"minuet{i}-{sum}.wav");
                player.SoundLocation = filePath; // Giver vores lydfiler en varible
                player.PlaySync(); // Afspiller musikken 
            }

            Console.WriteLine("\nPlaying Trio (16 phrases)...");
            for (int i = 0; i < 16; i++) // Præcis ligesom før, bare med en terning og i stedet for "minuet" er det "trio"
            {
                int roll = rnd.Next(1, 7);

                if (roll == 6)
                {
                    Count.ThrowCounter();
                }

                Console.WriteLine($"Phrase {i}: Rolled {roll}");
                
                string filePath = Path.Combine("mozart", inputInstrument, $"trio{i}-{roll}.wav");
                player.SoundLocation = filePath;
                player.PlaySync();
            }

            Console.WriteLine("\nWaltz complete!");
            Replay.ReplayGame();
        }
    }
}