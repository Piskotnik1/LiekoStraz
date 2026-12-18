using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LiekoStraz
{
    internal static class Program
    {
        /// <summary>
        /// Vstupný bod aplikácie – odtiaľto sa celý program spúšťa.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Pri zväčšenom zobrazení vo Windows (napr. 125 %) bude text ostrý, nie rozmazaný.
            // Okno sa samo zväčší vďaka AutoScaleMode = Font.
            if (Environment.OSVersion.Version.Major >= 6)
            {
                SetProcessDPIAware();
            }

            // Zapne moderný vzhľad ovládacích prvkov Windows.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Otvorí hlavné okno a nechá aplikáciu bežať, kým ho používateľ nezavrie.
            Application.Run(new Form1());
        }

        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();
    }
}
