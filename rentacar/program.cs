using System;
using System.Windows.Forms;
using rentacar.data;

namespace rentacar
{
    internal static class program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                db.createdatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bazaya qoşulmaq olmadı!\nrentacar layihəsində App.config faylında server adını yoxlayın.\n\n" + ex.Message);
                return;
            }
            Application.Run(new loginform());
        }
    }
}
