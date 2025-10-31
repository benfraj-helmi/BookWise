using System;
using System.Windows.Forms;

namespace Biblio_Projet.Views.Index
{
    public partial class RegistrationForm : Form
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtAge;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnRegister;
        private Button btnBackToLogin;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblAge;
        private Label lblUsername;
        private Label lblPassword;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtFirstName = new TextBox();
            this.txtLastName = new TextBox();
            this.txtAge = new TextBox();
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnRegister = new Button();
            this.btnBackToLogin = new Button();
            this.lblFirstName = new Label();
            this.lblLastName = new Label();
            this.lblAge = new Label();
            this.lblUsername = new Label();
            this.lblPassword = new Label();

            this.SuspendLayout();

            // Labels
            this.lblFirstName.Text = "Prénom:";
            this.lblLastName.Text = "Nom:";
            this.lblAge.Text = "Âge:";
            this.lblUsername.Text = "Nom utilisateur:";
            this.lblPassword.Text = "Mot de passe:";

            Label[] labels = { lblFirstName, lblLastName, lblAge, lblUsername, lblPassword };
            string[] labelPositions = { "20", "60", "100", "140", "180" };

            for (int i = 0; i < labels.Length; i++)
            {
                labels[i].Location = new System.Drawing.Point(40, int.Parse(labelPositions[i]));
                labels[i].AutoSize = true;
                labels[i].ForeColor = System.Drawing.ColorTranslator.FromHtml("#3D405B");
                labels[i].Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            }

            // TextBoxes
            TextBox[] textBoxes = { txtFirstName, txtLastName, txtAge, txtUsername, txtPassword };
            for (int i = 0; i < textBoxes.Length; i++)
            {
                textBoxes[i].Location = new System.Drawing.Point(160, int.Parse(labelPositions[i]));
                textBoxes[i].Size = new System.Drawing.Size(200, 25);
                textBoxes[i].BackColor = System.Drawing.Color.White;
                textBoxes[i].ForeColor = System.Drawing.ColorTranslator.FromHtml("#3D405B");
                textBoxes[i].BorderStyle = BorderStyle.FixedSingle;
            }

            this.txtPassword.PasswordChar = '*';

            // Buttons
            this.btnRegister.Text = "S'inscrire";
            this.btnBackToLogin.Text = "Retour à la Connexion";

            Button[] buttons = { btnRegister, btnBackToLogin };
            string[] buttonPositions = { "230", "275" };

            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Location = new System.Drawing.Point(160, int.Parse(buttonPositions[i]));
                buttons[i].Size = new System.Drawing.Size(200, 35);
                buttons[i].FlatStyle = FlatStyle.Flat;
                buttons[i].FlatAppearance.BorderSize = 0;
                buttons[i].Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                buttons[i].Cursor = Cursors.Hand;
                buttons[i].ForeColor = System.Drawing.Color.White;
            }

            this.btnRegister.BackColor = System.Drawing.ColorTranslator.FromHtml("#E07A5F"); // Terracotta
            this.btnBackToLogin.BackColor = System.Drawing.ColorTranslator.FromHtml("#2E8B57"); // Forest Green

            this.btnRegister.Click += new EventHandler(this.btnRegister_Click);
            this.btnBackToLogin.Click += new EventHandler(this.btnBackToLogin_Click);

            // Form properties
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFF9F0"); // Cream
            this.ClientSize = new System.Drawing.Size(420, 340);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "RegistrationForm";
            this.Text = "Inscription";

            // Add controls
            this.Controls.Add(lblFirstName);
            this.Controls.Add(lblLastName);
            this.Controls.Add(lblAge);
            this.Controls.Add(lblUsername);
            this.Controls.Add(lblPassword);
            this.Controls.Add(txtFirstName);
            this.Controls.Add(txtLastName);
            this.Controls.Add(txtAge);
            this.Controls.Add(txtUsername);
            this.Controls.Add(txtPassword);
            this.Controls.Add(btnRegister);
            this.Controls.Add(btnBackToLogin);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

      
    }
}