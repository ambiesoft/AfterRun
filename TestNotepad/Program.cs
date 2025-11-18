using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestNotepad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Ambiesoft.AfterRunLib.ExeArg> exeArgs = new List<Ambiesoft.AfterRunLib.ExeArg> 
            { 
                new Ambiesoft.AfterRunLib.ExeArg("notepad", "") 
            };

            Ambiesoft.AfterRunLib.FormMain form = new Ambiesoft.AfterRunLib.FormMain(
                new Ambiesoft.AfterRunLib.UserInput(
                        // not shutdown
                        false,

                        // ExeArgs
                        exeArgs,

                        // interval
                        10,

                        // pids to wait
                        null,

                        // WindowStyle
                        System.Diagnostics.ProcessWindowStyle.Normal,

                        // default cancel
                        false
                    ));
            form.OnLaunch += (s, e) =>
            {
                Console.WriteLine("Launch requested: " + e.Requested);
                foreach (var exearg in e.UserInput.ExeArgs)
                {
                    Console.WriteLine("ExeArg: " + exearg.Exe + " " + exearg.Arg);
                }
            };

            System.Windows.Forms.Application.Run(form);
        }
    }
}
