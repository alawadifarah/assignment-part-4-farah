using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_part_4_farah
{
    public class HistoryCommand : ICommand
    {
        public string Name => "history";
        public Task ExecuteAsync(CommandCenter center)
        {
            var history = center.GetHistory();
            if (history.Count == 0)
            {
                Console.WriteLine("No commands have been executed yet.");
                return Task.CompletedTask;
            }
            Console.WriteLine("Command History:");

            for (int i = 0; i < history.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {history[i]}");
            }
            return Task.CompletedTask;
        }

    }
}
