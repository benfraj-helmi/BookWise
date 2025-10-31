namespace Biblio_Projet.Views
{
    partial class ViewTransactionsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbUsername;
        private System.Windows.Forms.Label lblSelectUsername;
        private System.Windows.Forms.Button btnAfficherTransactions;
        private System.Windows.Forms.Button btnAfficherTout;
        private System.Windows.Forms.DataGridView dataGridViewTransactions;
        private System.Windows.Forms.PictureBox iconPictureBox;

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
            this.cmbUsername = new System.Windows.Forms.ComboBox();
            this.lblSelectUsername = new System.Windows.Forms.Label();
            this.btnAfficherTransactions = new System.Windows.Forms.Button();
            this.btnAfficherTout = new System.Windows.Forms.Button();
            this.dataGridViewTransactions = new System.Windows.Forms.DataGridView();
            this.iconPictureBox = new System.Windows.Forms.PictureBox();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTransactions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox)).BeginInit();

            this.SuspendLayout();

            //
            // iconPictureBox
            //
            this.iconPictureBox.Image = global::Biblio_Projet.Properties.Resources.transaction;
            this.iconPictureBox.Location = new System.Drawing.Point(10, 10);
            this.iconPictureBox.Size = new System.Drawing.Size(32, 32);
            this.iconPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.iconPictureBox.TabStop = false;

            //
            // cmbUsername
            //
            this.cmbUsername.FormattingEnabled = true;
            this.cmbUsername.Location = new System.Drawing.Point(50, 60);
            this.cmbUsername.Name = "cmbUsername";
            this.cmbUsername.Size = new System.Drawing.Size(200, 24);
            this.cmbUsername.TabIndex = 0;
            this.cmbUsername.BackColor = System.Drawing.Color.White;
            this.cmbUsername.ForeColor = System.Drawing.Color.FromArgb(0x3D, 0x40, 0x5B);

            //
            // lblSelectUsername
            //
            this.lblSelectUsername.AutoSize = true;
            this.lblSelectUsername.Location = new System.Drawing.Point(50, 40);
            this.lblSelectUsername.Name = "lblSelectUsername";
            this.lblSelectUsername.Size = new System.Drawing.Size(180, 17);
            this.lblSelectUsername.TabIndex = 1;
            this.lblSelectUsername.Text = "Sélectionnez un utilisateur:";
            this.lblSelectUsername.ForeColor = System.Drawing.Color.FromArgb(0x3D, 0x40, 0x5B);

            //
            // btnAfficherTransactions
            //
            this.btnAfficherTransactions.Location = new System.Drawing.Point(270, 55);
            this.btnAfficherTransactions.Name = "btnAfficherTransactions";
            this.btnAfficherTransactions.Size = new System.Drawing.Size(220, 30);
            this.btnAfficherTransactions.TabIndex = 2;
            this.btnAfficherTransactions.Text = "Afficher les transactions";
            this.btnAfficherTransactions.UseVisualStyleBackColor = true;
            this.btnAfficherTransactions.BackColor = System.Drawing.Color.FromArgb(0xE0, 0x7A, 0x5F); // Accent
            this.btnAfficherTransactions.ForeColor = System.Drawing.Color.White;
            this.btnAfficherTransactions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAfficherTransactions.Click += new System.EventHandler(this.btnAfficherTransactions_Click);

            //
            // btnAfficherTout
            //
            this.btnAfficherTout.Location = new System.Drawing.Point(500, 55);
            this.btnAfficherTout.Name = "btnAfficherTout";
            this.btnAfficherTout.Size = new System.Drawing.Size(220, 30);
            this.btnAfficherTout.TabIndex = 4;
            this.btnAfficherTout.Text = "Afficher toutes les transactions";
            this.btnAfficherTout.UseVisualStyleBackColor = true;
            this.btnAfficherTout.BackColor = System.Drawing.Color.FromArgb(0xE0, 0x7A, 0x5F);
            this.btnAfficherTout.ForeColor = System.Drawing.Color.White;
            this.btnAfficherTout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAfficherTout.Click += new System.EventHandler(this.btnAfficherTout_Click);

            //
            // dataGridViewTransactions
            //
            this.dataGridViewTransactions.AllowUserToAddRows = false;
            this.dataGridViewTransactions.AllowUserToDeleteRows = false;
            this.dataGridViewTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTransactions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "Username", HeaderText = "Nom d'utilisateur" },
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "BookTitle", HeaderText = "Nom du Livre" },
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "TransactionId", HeaderText = "Transaction ID" },
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "BookId", HeaderText = "Livre ID" },
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "BorrowedDate", HeaderText = "Date d'emprunt" },
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "ReturnDate", HeaderText = "Date de retour" }
            });
            this.dataGridViewTransactions.Location = new System.Drawing.Point(50, 100);
            this.dataGridViewTransactions.Name = "dataGridViewTransactions";
            this.dataGridViewTransactions.ReadOnly = true;
            this.dataGridViewTransactions.RowHeadersVisible = false;
            this.dataGridViewTransactions.Size = new System.Drawing.Size(700, 280);
            this.dataGridViewTransactions.TabIndex = 3;
            this.dataGridViewTransactions.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewTransactions.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(0x3D, 0x40, 0x5B);

            //
            // ViewTransactionsForm
            //
            this.ClientSize = new System.Drawing.Size(800, 420);
            this.Controls.Add(this.iconPictureBox);
            this.Controls.Add(this.dataGridViewTransactions);
            this.Controls.Add(this.btnAfficherTout);
            this.Controls.Add(this.btnAfficherTransactions);
            this.Controls.Add(this.lblSelectUsername);
            this.Controls.Add(this.cmbUsername);
            this.Name = "ViewTransactionsForm";
            this.Text = "Visualiser les Transactions";
            this.Load += new System.EventHandler(this.ViewTransactionsForm_Load);
            this.BackColor = System.Drawing.Color.FromArgb(0xFF, 0xF9, 0xF0); // Cream background

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTransactions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
