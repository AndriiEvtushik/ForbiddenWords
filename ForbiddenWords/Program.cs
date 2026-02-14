using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;


namespace ForbiddenWords
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>

        private static Mutex mutex = new Mutex(true, "WordsfilesMutex");

        [DllImport("kernel32.dll")]
        static extern bool AllocConsole();

        [DllImport("kernel32.dll")]
        static extern bool FreeConsole();

        [STAThread]
        static void Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            if (!mutex.WaitOne(TimeSpan.Zero, true))
            {
                MessageBox.Show("Another instance of the application is already running.", "Instance Running", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                bool nogui = args.Contains("nogui") || args.Contains("silent");
                if (nogui)
                {
                    RunConsoleMode(args);
                }
                else
                {
                    RunGuiMode();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                mutex.ReleaseMutex();
            }

        }

        private static void RunGuiMode()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
        private static void RunConsoleMode(string[] args)
        {
            AllocConsole();

            Console.WriteLine("Running in console mode.");
            foreach (var arg in args)
            {
                Console.WriteLine($"Argument: {arg}");
            }

            Console.WriteLine("Press ENTER to exit...");
            Console.ReadLine();

            FreeConsole();
        }

    }
}