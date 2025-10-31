
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Biblio_Projet.Admin
{
    public partial class AdminDashboardForm : Form
    {
        private TableLayoutPanel dashboardGrid;
        private Label lblWelcome;
        private Panel topPanel;

        private Button btnManageUsers;
        private Button btnManageBooks;
        private Button btnViewTransactions;
        private Button btnLogout;

        private ImageList iconList;

        

        private void InitializeComponent()
        {
            // Theme Colors
            Color primary = ColorTranslator.FromHtml("#2E8B57");
            Color accent = ColorTranslator.FromHtml("#E07A5F");
            Color background = ColorTranslator.FromHtml("#FFF9F0");
            Color text = ColorTranslator.FromHtml("#3D405B");

            Font buttonFont = new Font("Segoe UI", 11F, FontStyle.Bold);

            this.iconList = new ImageList();
            this.iconList.ImageSize = new Size(32, 32);
            // You must add these images to your project resources or load them manually.
           // this.iconList.Images.Add("users", Properties.Resources.user);
          //  this.iconList.Images.Add("books", Properties.Resources.open_book);
          //  this.iconList.Images.Add("transactions", Properties.Resources.transaction);
          //  this.iconList.Images.Add("logout", Properties.Resources.logout);

            //
            // Form
            //
            this.Text = "Tableau de Bord Administrateur";
            this.ClientSize = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = background;

            //
            // Top Panel (Welcome Message)
            //
            topPanel = new Panel
            {
                BackColor = ColorTranslator.FromHtml("#F1ECE4"),
                Height = 60,
                Dock = DockStyle.Top,
            };

            lblWelcome = new Label
            {
                Text = "Bienvenue, Administrateur",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            topPanel.Controls.Add(lblWelcome);
            this.Controls.Add(topPanel);

            //
            // Dashboard Grid (2x2)
            //
            dashboardGrid = new TableLayoutPanel
            {
                RowCount = 2,
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                Padding = new Padding(40, 20, 40, 40),
                BackColor = background
            };
            dashboardGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            dashboardGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            dashboardGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            dashboardGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            //
            // Buttons
            //
            btnManageUsers = CreateStyledButton("Gérer les Utilisateurs", "users", primary, buttonFont);
            btnManageUsers.Click += btnManageUsers_Click;

            btnManageBooks = CreateStyledButton("Gérer les Livres", "books", primary, buttonFont);
            btnManageBooks.Click += btnManageBooks_Click;

            btnViewTransactions = CreateStyledButton("Voir les Transactions", "transactions", primary, buttonFont);
            btnViewTransactions.Click += btnViewTransactions_Click;

            btnLogout = CreateStyledButton("Se Déconnecter", "logout", accent, buttonFont);
            btnLogout.Click += btnLogout_Click;

            //
            // Add buttons to grid
            //
            dashboardGrid.Controls.Add(btnManageUsers, 0, 0);
            dashboardGrid.Controls.Add(btnManageBooks, 1, 0);
            dashboardGrid.Controls.Add(btnViewTransactions, 0, 1);
            dashboardGrid.Controls.Add(btnLogout, 1, 1);

            this.Controls.Add(dashboardGrid);
        }

        private Button CreateStyledButton(string text, string iconKey, Color bgColor, Font font)
        {
            var button = new Button
            {
                Text = "   " + text,
                TextAlign = ContentAlignment.MiddleLeft,
                ImageAlign = ContentAlignment.MiddleLeft,
                Font = font,
                Height = 100,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = bgColor,
                ForeColor = Color.White,
                Margin = new Padding(10),
                Image = iconList.Images[iconKey]
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(bgColor);

            return button;
        }

       
    }
}