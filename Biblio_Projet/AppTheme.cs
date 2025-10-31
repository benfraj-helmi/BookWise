using System.Drawing;
using System.Windows.Forms;

namespace Biblio_Projet
{
    public static class AppTheme
    {
        public static void ApplyTheme(Form form)
        {
            form.BackColor = Color.White;
            form.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            foreach (Control control in form.Controls)
            {
                ApplyThemeToControl(control);
            }
        }

        private static void ApplyThemeToControl(Control control)
        {
            if (control is Label)
            {
                control.ForeColor = Color.Black;
            }
            else if (control is TextBox)
            {
                control.BackColor = Color.WhiteSmoke;
                control.ForeColor = Color.Black;
                (control as TextBox).BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is Button)
            {
                control.BackColor = Color.DodgerBlue;
                control.ForeColor = Color.White;
                (control as Button).FlatStyle = FlatStyle.Flat;
                (control as Button).FlatAppearance.BorderSize = 0;
                (control as Button).Cursor = Cursors.Hand;
            }

            foreach (Control child in control.Controls)
            {
                ApplyThemeToControl(child);
            }
        }
    }
}
