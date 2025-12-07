using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using static System.Formats.Asn1.AsnWriter;

namespace DictionariesInC_
{
    internal class DictionaryCreateAccessIterate
    {
        //8.Create a Dictionary with country names as keys and capitals as values.
        //Example:
        //Dictionary<string, string> capitals = new Dictionary<string, string>();
        //capitals["Bulgaria"] = "Sofia"; // Add more entries

        static void Main(string[] args)
        {
            Dictionary<string, string> capitals = new Dictionary<string, string>();

            capitals["Bulgaria"] = "Sofia";
            capitals["France"] = "Paris";
            capitals["UK"] = "London";
            capitals["Greece"] = "Athens";
            capitals["Italy"] = "Rome";
            capitals["Austria"] = "Vienna";

            //9.Access a value from the Dictionary using a key.
            //Example:
            //string capital = capitals["Bulgaria"];
            // Print capital

            string capital = capitals["France"];
            Console.WriteLine("The capital of France is: " + capital);

            //10.Iterate over a Dictionary and print each key-value pair.

            foreach (var countryCapital in capitals)
            {
                Console.WriteLine(countryCapital);
            }
        }
    }
}
