namespace Biblio_Projet.Views
{
    partial class Transaction
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewTransactions;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridViewTransactions = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTransactions)).BeginInit();
            this.SuspendLayout();

            //
            // dataGridViewTransactions
            //
            this.dataGridViewTransactions.AllowUserToAddRows = false;
            this.dataGridViewTransactions.AllowUserToDeleteRows = false;
            this.dataGridViewTransactions.AllowUserToOrderColumns = true;
            this.dataGridViewTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewTransactions.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewTransactions.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewTransactions.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dataGridViewTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTransactions.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(46, 139, 87); // Forest Green
            this.dataGridViewTransactions.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dataGridViewTransactions.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dataGridViewTransactions.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dataGridViewTransactions.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(61, 64, 91); // Charcoal
            this.dataGridViewTransactions.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dataGridViewTransactions.GridColor = System.Drawing.Color.LightGray;
            this.dataGridViewTransactions.EnableHeadersVisualStyles = false;
            this.dataGridViewTransactions.RowHeadersVisible = false;
            this.dataGridViewTransactions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.dataGridViewTransactions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "Username", HeaderText = "Utilisateur" },
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "BookTitle", HeaderText = "Livre" },
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "TransactionId", HeaderText = "ID Transaction" },
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "BookId", HeaderText = "ID Livre" },
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "BorrowedDate", HeaderText = "Date d'emprunt" },
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "ReturnDate", HeaderText = "Date de retour" }
            });

            this.dataGridViewTransactions.Location = new System.Drawing.Point(20, 20);
            this.dataGridViewTransactions.Name = "dataGridViewTransactions";
            this.dataGridViewTransactions.Size = new System.Drawing.Size(760, 400);
            this.dataGridViewTransactions.TabIndex = 0;

            //
            // Transaction
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 249, 240); // Cream
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridViewTransactions);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "Transaction";
            this.Text = "Mes Transactions";
            this.Icon = new System.Drawing.Icon("C:\\Users\\CBE\\source\\repos\\Biblio_Projet\\Biblio_Projet\\Resources\\closed_book.ico"); // Convert transaction.png
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Transaction_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTransactions)).EndInit();
            this.ResumeLayout(false);
        }
    }
}