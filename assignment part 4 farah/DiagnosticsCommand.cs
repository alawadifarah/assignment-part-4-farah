using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_part_4_farah
{
    public class DiagnosticsCommand : ICommand
    {
      
            public string Name => "diagnose";
            public async Task ExecuteAsync(CommandCenter center)
            {
                Console.WriteLine("Running Diagnostics...");
                await Task.Delay(5000);
                Console.WriteLine("Diagnostics complete. All systems nominal.");


            }
        }

    }

