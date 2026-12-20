using System;
using System.IO;
using System.Windows.Forms;

namespace SpaceShooterGame
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Application.Run(new Form1());
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show(ex.Message, "Space Shooter - missing image",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
