using System;
using System.Drawing;
using System.Windows.Forms;

namespace Biblio_Projet.Views
{
    partial class ManageUsersForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvUsers;
        private Button btnRegister;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox txtUserId;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtAge;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        private Label lblUserId;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblAge;
        private Label lblUsername;
        private Label lblPassword;
        private Label lblRole;

        private void InitializeComponent()
        {
            this.dgvUsers = new DataGridView();
            this.btnRegister = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.txtUserId = new TextBox();
            this.txtFirstName = new TextBox();
            this.txtLastName = new TextBox();
            this.txtAge = new TextBox();
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.cmbRole = new ComboBox();
            this.lblUserId = new Label();
            this.lblFirstName = new Label();
            this.lblLastName = new Label();
            this.lblAge = new Label();
            this.lblUsername = new Label();
            this.lblPassword = new Label();
            this.lblRole = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();

            //
            // dgvUsers
            //
            this.dgvUsers.Location = new Point(12, 12);
            this.dgvUsers.Size = new Size(600, 200);
            this.dgvUsers.CellClick += new DataGridViewCellEventHandler(this.dgvUsers_CellClick);
            this.dgvUsers.BackgroundColor = Color.White;
            this.dgvUsers.GridColor = Color.FromArgb(46, 139, 87); // Forest Green
            this.dgvUsers.DefaultCellStyle.BackColor = Color.White;
            this.dgvUsers.DefaultCellStyle.ForeColor = Color.FromArgb(61, 64, 91); // Charcoal
            this.dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 122, 95); // Terracotta

            // Layout helpers
            int top = 230, leftLabel = 20, leftTextbox = 150;

            void AddField(Label lbl, Control ctl, string text)
            {
                lbl.Text = text;
                lbl.Location = new Point(leftLabel, top);
                lbl.Size = new Size(100, 25);
                lbl.ForeColor = Color.FromArgb(61, 64, 91); // Charcoal
                lbl.Font = new Font("Segoe UI", 10F);
                ctl.Location = new Point(leftTextbox, top);
                ctl.Size = new Size(150, 25);
                ctl.BackColor = Color.White;
                ctl.ForeColor = Color.FromArgb(61, 64, 91); // Charcoal
                top += 35;
            }

            // Hide UserId field
            this.txtUserId.Visible = false;
            this.lblUserId.Visible = false;

            // Add fields
            AddField(this.lblFirstName, this.txtFirstName, "First Name");
            AddField(this.lblLastName, this.txtLastName, "Last Name");
            AddField(this.lblAge, this.txtAge, "Age");
            AddField(this.lblUsername, this.txtUsername, "Username");
            AddField(this.lblPassword, this.txtPassword, "Password");
            AddField(this.lblRole, this.cmbRole, "Role");

            // Buttons
            void StyleButton(Button btn, string text, int x)
            {
                btn.Text = text;
                btn.Location = new Point(x, top);
                btn.Size = new Size(100, 35);
                btn.BackColor = Color.FromArgb(224, 122, 95); // Terracotta
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                btn.FlatStyle = FlatStyle.Flat;
            }

            StyleButton(this.btnRegister, "Register", 20);
            this.btnRegister.Click += new EventHandler(this.btnRegister_Click);

            StyleButton(this.btnUpdate, "Update", 140);
            this.btnUpdate.Click += new EventHandler(this.btnUpdate_Click);

            StyleButton(this.btnDelete, "Delete", 260);
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);

            // Form settings
            this.ClientSize = new Size(640, 550);
            this.BackColor = Color.FromArgb(255, 249, 240); // Cream
            this.Controls.AddRange(new Control[]
            {
                dgvUsers, txtFirstName, txtLastName, txtAge, txtUsername,
                txtPassword, cmbRole, lblFirstName, lblLastName, lblAge,
                lblUsername, lblPassword, lblRole, btnRegister, btnUpdate, btnDelete,
                txtUserId, lblUserId
            });

            this.Text = "Gestion des Utilisateurs";

            // ✅ Add icon from resources
         //   this.Icon = Biblio_Projet.Properties.Resources.user; // user.png must be in Resources (as an Icon if needed)

            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
