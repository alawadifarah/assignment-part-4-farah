using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_part_4_farah
{
    public class SearchCommand : ICommand
    {
        public string Name => "search";
        public Task ExecuteAsync(CommandCenter center)
        {
            Console.WriteLine("Enter Keyword:");
            string keyword = Console.ReadLine() ?? "";

            var history = center.GetHistory();

            bool found = false;
            foreach (var item in history)
            {
                if (item.ToLower().Contains(keyword.ToLower()))
                {
                    Console.WriteLine("Found:" + item);
                    found = true;
                }
            }
            if (!found)
            {
                Console.WriteLine("No matching commands found.");
            }

            return Task.CompletedTask;
        }

    }
}
