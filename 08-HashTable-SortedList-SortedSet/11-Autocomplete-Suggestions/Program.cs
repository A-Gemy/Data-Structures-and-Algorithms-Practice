using System;
using System.Collections.Generic;

namespace Autocomplete_Suggestions
{
    class Program
    {
        private static IEnumerable<string> GetSuggestions(SortedSet<string> words, string prefix)
        {
            var suggestions = new List<string>();

            foreach (var word in words)
            {
                if (word.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    suggestions.Add(word);
                }
            }

            return suggestions;

            //foreach (var word in words)
            //{
            //    if (word.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            //    {
            //        yield return word;
            //    }
            //}
        }

        static void Main()
        {
            SortedSet<string> searchTerms = new SortedSet<string>
            {
                "program",
                "programming",
                "programming books",
                "programming courses",
                "product design",
                "productivity",
                "project",
                "project management",
                "project planning",
                "prototyping",
                "python",
                "python tutorials",
                "software architecture",
                "software development",
                "sql server",
                "web api",
                "web development",
                "programming" // Duplicate
            };

            Console.Write("Enter a prefix: ");
            string prefix = Console.ReadLine();

            var suggestions = GetSuggestions(searchTerms, prefix);

            Console.WriteLine("Suggestions:");
            foreach (var word in suggestions)
            {
                Console.WriteLine(word);
            }


            Console.ReadKey();
        }
    }
}
