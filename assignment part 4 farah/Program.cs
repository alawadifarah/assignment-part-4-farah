using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_part_4_farah
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting Command Center...");
            var center = new CommandCenter();

            await center.RunAsync();

        }
    }
}
