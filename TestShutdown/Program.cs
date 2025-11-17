using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestShutdown
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Ambiesoft.AfterRunLib.FormMain form = new Ambiesoft.AfterRunLib.FormMain(
                new Ambiesoft.AfterRunLib.UserInput(
                    true,
                    null,
                    500,
                    null,
                    System.Diagnostics.ProcessWindowStyle.Normal,
                    false));
            form.OnLaunch+= (s, e) =>
            {
                Console.WriteLine("Launch requested: " + e.Requested);
                foreach (var exearg in e.UserInput.ExeArgs)
                {
                    Console.WriteLine("ExeArg: " + exearg.Exe + " " + exearg.Arg);
                }
            };
            Application.Run(form);
        }
    }
}
