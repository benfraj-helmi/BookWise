using System.Drawing;
using System.Windows.Forms;

namespace Biblio_Projet.Views.User
{
    partial class MyProfileForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtRole;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblRole;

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
    System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyProfileForm));
    this.txtFirstName = new System.Windows.Forms.TextBox();
    this.txtLastName = new System.Windows.Forms.TextBox();
    this.txtAge = new System.Windows.Forms.TextBox();
    this.txtUsername = new System.Windows.Forms.TextBox();
    this.txtRole = new System.Windows.Forms.TextBox();
    this.btnUpdate = new System.Windows.Forms.Button();
    this.lblFirstName = new System.Windows.Forms.Label();
    this.lblLastName = new System.Windows.Forms.Label();
    this.lblAge = new System.Windows.Forms.Label();
    this.lblUsername = new System.Windows.Forms.Label();
    this.lblRole = new System.Windows.Forms.Label();

    //
    // txtFirstName
    //
    this.txtFirstName.Location = new System.Drawing.Point(120, 30);
    this.txtFirstName.Name = "txtFirstName";
    this.txtFirstName.Size = new System.Drawing.Size(200, 20);
    this.txtFirstName.TabIndex = 0;
    this.txtFirstName.BackColor = Color.White;
    this.txtFirstName.ForeColor = ColorTranslator.FromHtml("#3D405B");

    //
    // txtLastName
    //
    this.txtLastName.Location = new System.Drawing.Point(120, 70);
    this.txtLastName.Name = "txtLastName";
    this.txtLastName.Size = new System.Drawing.Size(200, 20);
    this.txtLastName.TabIndex = 1;
    this.txtLastName.BackColor = Color.White;
    this.txtLastName.ForeColor = ColorTranslator.FromHtml("#3D405B");

    //
    // txtAge
    //
    this.txtAge.Location = new System.Drawing.Point(120, 110);
    this.txtAge.Name = "txtAge";
    this.txtAge.Size = new System.Drawing.Size(200, 20);
    this.txtAge.TabIndex = 2;
    this.txtAge.BackColor = Color.White;
    this.txtAge.ForeColor = ColorTranslator.FromHtml("#3D405B");

    //
    // txtUsername
    //
    this.txtUsername.Location = new System.Drawing.Point(120, 150);
    this.txtUsername.Name = "txtUsername";
    this.txtUsername.ReadOnly = true;
    this.txtUsername.Size = new System.Drawing.Size(200, 20);
    this.txtUsername.TabIndex = 3;
    this.txtUsername.BackColor = Color.WhiteSmoke;
    this.txtUsername.ForeColor = ColorTranslator.FromHtml("#3D405B");

    //
    // txtRole
    //
    this.txtRole.Location = new System.Drawing.Point(120, 190);
    this.txtRole.Name = "txtRole";
    this.txtRole.ReadOnly = true;
    this.txtRole.Size = new System.Drawing.Size(200, 20);
    this.txtRole.TabIndex = 4;
    this.txtRole.BackColor = Color.WhiteSmoke;
    this.txtRole.ForeColor = ColorTranslator.FromHtml("#3D405B");

    //
    // btnUpdate
    //
    this.btnUpdate.Location = new System.Drawing.Point(120, 230);
    this.btnUpdate.Name = "btnUpdate";
    this.btnUpdate.Size = new System.Drawing.Size(200, 35);
    this.btnUpdate.TabIndex = 5;
    this.btnUpdate.Text = "Update Profile";
    this.btnUpdate.UseVisualStyleBackColor = false;
    this.btnUpdate.BackColor = ColorTranslator.FromHtml("#E07A5F");
    this.btnUpdate.ForeColor = Color.White;
    this.btnUpdate.FlatStyle = FlatStyle.Flat;
    this.btnUpdate.FlatAppearance.BorderSize = 0;
    this.btnUpdate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
    this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

    //
    // Labels (common style)
    //
    Font labelFont = new Font("Segoe UI", 9F, FontStyle.Bold);
    Color labelColor = ColorTranslator.FromHtml("#3D405B");

    //
    // lblFirstName
    //
    this.lblFirstName.AutoSize = true;
    this.lblFirstName.Location = new System.Drawing.Point(30, 30);
    this.lblFirstName.Name = "lblFirstName";
    this.lblFirstName.Size = new System.Drawing.Size(55, 13);
    this.lblFirstName.TabIndex = 6;
    this.lblFirstName.Text = "First Name";
    this.lblFirstName.Font = labelFont;
    this.lblFirstName.ForeColor = labelColor;

    //
    // lblLastName
    //
    this.lblLastName.AutoSize = true;
    this.lblLastName.Location = new System.Drawing.Point(30, 70);
    this.lblLastName.Name = "lblLastName";
    this.lblLastName.Size = new System.Drawing.Size(56, 13);
    this.lblLastName.TabIndex = 7;
    this.lblLastName.Text = "Last Name";
    this.lblLastName.Font = labelFont;
    this.lblLastName.ForeColor = labelColor;

    //
    // lblAge
    //
    this.lblAge.AutoSize = true;
    this.lblAge.Location = new System.Drawing.Point(30, 110);
    this.lblAge.Name = "lblAge";
    this.lblAge.Size = new System.Drawing.Size(26, 13);
    this.lblAge.TabIndex = 8;
    this.lblAge.Text = "Age";
    this.lblAge.Font = labelFont;
    this.lblAge.ForeColor = labelColor;

    //
    // lblUsername
    //
    this.lblUsername.AutoSize = true;
    this.lblUsername.Location = new System.Drawing.Point(30, 150);
    this.lblUsername.Name = "lblUsername";
    this.lblUsername.Size = new System.Drawing.Size(58, 13);
    this.lblUsername.TabIndex = 9;
    this.lblUsername.Text = "Username";
    this.lblUsername.Font = labelFont;
    this.lblUsername.ForeColor = labelColor;

    //
    // lblRole
    //
    this.lblRole.AutoSize = true;
    this.lblRole.Location = new System.Drawing.Point(30, 190);
    this.lblRole.Name = "lblRole";
    this.lblRole.Size = new System.Drawing.Size(29, 13);
    this.lblRole.TabIndex = 10;
    this.lblRole.Text = "Role";
    this.lblRole.Font = labelFont;
    this.lblRole.ForeColor = labelColor;

    //
    // MyProfileForm
    //
    this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
    this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
    this.BackColor = ColorTranslator.FromHtml("#FFF9F0");
    this.ClientSize = new System.Drawing.Size(360, 280);
    this.Controls.Add(this.lblRole);
    this.Controls.Add(this.lblUsername);
    this.Controls.Add(this.lblAge);
    this.Controls.Add(this.lblLastName);
    this.Controls.Add(this.lblFirstName);
    this.Controls.Add(this.btnUpdate);
    this.Controls.Add(this.txtRole);
    this.Controls.Add(this.txtUsername);
    this.Controls.Add(this.txtAge);
    this.Controls.Add(this.txtLastName);
    this.Controls.Add(this.txtFirstName);
   // this.Icon = Properties.Resources.user; // ✅ Make sure this is an actual Icon (.ico)
    this.Name = "MyProfileForm";
    this.Text = "My Profile";
    this.FormBorderStyle = FormBorderStyle.FixedDialog;
    this.MaximizeBox = false;
}

    }
}
