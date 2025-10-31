namespace Biblio_Projet.Views
{
    partial class ReturnBookForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvUnreturnedBooks;
        private System.Windows.Forms.Button btnReturn;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvUnreturnedBooks = new System.Windows.Forms.DataGridView();
            this.btnReturn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUnreturnedBooks)).BeginInit();
            this.SuspendLayout();

            //
            // dgvUnreturnedBooks
            //
            this.dgvUnreturnedBooks.AllowUserToAddRows = false;
            this.dgvUnreturnedBooks.AllowUserToDeleteRows = false;
            this.dgvUnreturnedBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUnreturnedBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUnreturnedBooks.Location = new System.Drawing.Point(12, 12);
            this.dgvUnreturnedBooks.MultiSelect = false;
            this.dgvUnreturnedBooks.Name = "dgvUnreturnedBooks";
            this.dgvUnreturnedBooks.ReadOnly = true;
            this.dgvUnreturnedBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUnreturnedBooks.Size = new System.Drawing.Size(560, 300);
            this.dgvUnreturnedBooks.TabIndex = 0;
            this.dgvUnreturnedBooks.BackgroundColor = System.Drawing.Color.White;
            this.dgvUnreturnedBooks.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvUnreturnedBooks.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(61, 64, 91);
            this.dgvUnreturnedBooks.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.dgvUnreturnedBooks.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvUnreturnedBooks.EnableHeadersVisualStyles = false;

            //
            // btnReturn
            //
            this.btnReturn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnReturn.Location = new System.Drawing.Point(230, 330);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(120, 35);
            this.btnReturn.TabIndex = 1;
            this.btnReturn.Text = "Retourner";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.BackColor = System.Drawing.Color.FromArgb(224, 122, 95); // Terracotta
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.FlatAppearance.BorderSize = 0;
            this.btnReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);

            //
            // ReturnBookForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 249, 240); // Cream background
            this.ClientSize = new System.Drawing.Size(584, 381);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.dgvUnreturnedBooks);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "ReturnBookForm";
            this.Text = "Retourner un Livre";
      //      this.Icon = new System.Drawing.Icon("Resources/open-book.png"); // <-- Icon path
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.ReturnBookForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUnreturnedBooks)).EndInit();
            this.ResumeLayout(false);
        }
    }
}