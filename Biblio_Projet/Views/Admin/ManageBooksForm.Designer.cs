using System.Drawing;
using System.Windows.Forms;

namespace Biblio_Projet.Views
{
    partial class ManageBooksForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.TextBox txtBookId;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.TextBox txtGenre;
        private System.Windows.Forms.DateTimePicker dtpPublishedDate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblBookId;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblGenre;
        private System.Windows.Forms.Label lblPublishedDate;

        private void InitializeComponent()
        {
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.txtBookId = new System.Windows.Forms.TextBox();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtAuthor = new System.Windows.Forms.TextBox();
            this.txtGenre = new System.Windows.Forms.TextBox();
            this.dtpPublishedDate = new System.Windows.Forms.DateTimePicker();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblBookId = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.lblGenre = new System.Windows.Forms.Label();
            this.lblPublishedDate = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.SuspendLayout();

            // === Form ===
            this.BackColor = System.Drawing.ColorTranslator.FromHtml("#FFF9F0");
            this.ForeColor = System.Drawing.ColorTranslator.FromHtml("#3D405B");
            this.ClientSize = new System.Drawing.Size(540, 400);
            this.Font = new Font("Segoe UI", 10F);

            // === DataGridView ===
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooks.Location = new System.Drawing.Point(12, 12);
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.RowHeadersWidth = 51;
            this.dgvBooks.Size = new System.Drawing.Size(500, 200);
            this.dgvBooks.TabIndex = 0;
            this.dgvBooks.BackgroundColor = System.Drawing.Color.White;
            this.dgvBooks.GridColor = System.Drawing.ColorTranslator.FromHtml("#2E8B57");
            this.dgvBooks.DefaultCellStyle.SelectionBackColor = System.Drawing.ColorTranslator.FromHtml("#2E8B57");
            this.dgvBooks.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.dgvBooks.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBooks_CellClick);

            // === Labels ===
            string[] labelTexts = { "ID Livre :", "Titre :", "Auteur :", "Genre :", "Date de parution :" };
            Label[] labels = { this.lblBookId, this.lblTitle, this.lblAuthor, this.lblGenre, this.lblPublishedDate };
            int[] labelY = { 233, 263, 293, 323, 353 };

            for (int i = 0; i < labels.Length; i++)
            {
                labels[i].AutoSize = true;
                labels[i].Location = new System.Drawing.Point(30, labelY[i]);
                labels[i].Text = labelTexts[i];
            }

            // === TextBoxes ===
            this.txtBookId.Location = new System.Drawing.Point(120, 230);
            this.txtBookId.Size = new System.Drawing.Size(200, 22);
            this.txtBookId.ReadOnly = true;

            this.txtTitle.Location = new System.Drawing.Point(120, 260);
            this.txtTitle.Size = new System.Drawing.Size(200, 22);

            this.txtAuthor.Location = new System.Drawing.Point(120, 290);
            this.txtAuthor.Size = new System.Drawing.Size(200, 22);

            this.txtGenre.Location = new System.Drawing.Point(120, 320);
            this.txtGenre.Size = new System.Drawing.Size(200, 22);

            // === DateTimePicker ===
            this.dtpPublishedDate.Location = new System.Drawing.Point(148, 348);
            this.dtpPublishedDate.Size = new System.Drawing.Size(200, 22);
            this.dtpPublishedDate.CalendarForeColor = System.Drawing.ColorTranslator.FromHtml("#3D405B");
            this.dtpPublishedDate.CalendarMonthBackground = System.Drawing.Color.White;

            // === Buttons Style Function ===
            void StyleButton(Button btn, string text, int x, int y)
            {
                btn.Text = text;
                btn.Location = new System.Drawing.Point(x, y);
                btn.Size = new System.Drawing.Size(100, 30);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderColor = System.Drawing.ColorTranslator.FromHtml("#E07A5F");
                btn.BackColor = System.Drawing.ColorTranslator.FromHtml("#E07A5F");
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }

            StyleButton(this.btnAdd, "Ajouter", 350, 230);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            StyleButton(this.btnUpdate, "Mettre à jour", 350, 270);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            StyleButton(this.btnDelete, "Supprimer", 350, 310);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // === Add controls to Form ===
            this.Controls.Add(this.dgvBooks);
            this.Controls.Add(this.txtBookId);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.txtAuthor);
            this.Controls.Add(this.txtGenre);
            this.Controls.Add(this.dtpPublishedDate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lblBookId);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblAuthor);
            this.Controls.Add(this.lblGenre);
            this.Controls.Add(this.lblPublishedDate);

            this.Name = "ManageBooksForm";
            this.Text = "Gestion des Livres";
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
