using System;
using System.Windows.Forms;

namespace Animal
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (var login = new Login())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                using (var main = new Main())
                {
                    Application.Run(main);

                    if (!main.LogoutRequested)
                        return;
                }
            }
        }
    }
}
