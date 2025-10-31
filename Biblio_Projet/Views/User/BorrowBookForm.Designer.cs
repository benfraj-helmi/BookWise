using System;
using System.Drawing;
using System.Windows.Forms;

namespace Biblio_Projet
{
    partial class BorrowBookForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.Button btnBorrowBook;
        private System.Windows.Forms.Label lblUserName;
        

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
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.btnBorrowBook = new System.Windows.Forms.Button();
            this.lblUserName = new System.Windows.Forms.Label();
           
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.SuspendLayout();

            //
            // dgvBooks
            //
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooks.Location = new System.Drawing.Point(20, 60);
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.Size = new System.Drawing.Size(760, 300);
            this.dgvBooks.TabIndex = 0;
            this.dgvBooks.BackgroundColor = Color.White;
            this.dgvBooks.GridColor = Color.FromArgb(46, 139, 87); // Forest Green
            this.dgvBooks.DefaultCellStyle.BackColor = Color.White;
            this.dgvBooks.DefaultCellStyle.ForeColor = Color.FromArgb(61, 64, 91); // Charcoal
            this.dgvBooks.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 122, 95); // Terracotta

            //
            // btnBorrowBook
            //
            this.btnBorrowBook.Location = new System.Drawing.Point(20, 380);
            this.btnBorrowBook.Name = "btnBorrowBook";
            this.btnBorrowBook.Size = new System.Drawing.Size(130, 40);
            this.btnBorrowBook.TabIndex = 1;
            this.btnBorrowBook.Text = "Borrow Book";
            this.btnBorrowBook.UseVisualStyleBackColor = false;
            this.btnBorrowBook.BackColor = Color.FromArgb(224, 122, 95); // Terracotta
            this.btnBorrowBook.ForeColor = Color.White;
            this.btnBorrowBook.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnBorrowBook.FlatStyle = FlatStyle.Flat;
            this.btnBorrowBook.Click += new System.EventHandler(this.btnBorrowBook_Click);

            //
            // lblUserName
            //
            this.lblUserName.AutoSize = true;
            this.lblUserName.Location = new System.Drawing.Point(20, 20);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(100, 20);
            this.lblUserName.TabIndex = 2;
            this.lblUserName.Text = "User: Unknown";
            this.lblUserName.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.lblUserName.ForeColor = Color.FromArgb(61, 64, 91); // Charcoal

            //
            // dtpReturnDate
            //
         

            //
            // BorrowBookForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
           
            this.Controls.Add(this.lblUserName);
            this.Controls.Add(this.btnBorrowBook);
            this.Controls.Add(this.dgvBooks);
            this.Name = "BorrowBookForm";
            this.Text = "Borrow Book";
            this.BackColor = Color.FromArgb(255, 249, 240); // Cream

            // ✅ Fixed Icon Assignment
           // this.Icon = Properties.Resources.closed_book; // closed_book.ico must be added as an Icon resource

            this.Load += new System.EventHandler(this.BorrowBookForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
