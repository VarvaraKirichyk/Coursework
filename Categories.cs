using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Animal
{
    public partial class Categories : Form
    {
        public int? SelectedCategoryId { get; private set; }

        public Categories()
        {
            InitializeComponent();
        }

        private void LoadCategories()
        {
            flpCats.Controls.Clear();

            string sql = @"
                SELECT c.Id, c.Name, c.Icon, COUNT(a.Id) AS Cnt
                FROM Categories c
                LEFT JOIN Animals a ON a.CategoryId = c.Id
                GROUP BY c.Id, c.Name, c.Icon
                ORDER BY c.Id";

            using (var c = dbHelp.GetConnection())
            {
                c.Open();
                var rd = new SqlCommand(sql, c).ExecuteReader();

                while (rd.Read())
                    flpCats.Controls.Add(CreateTile(
                        (int)rd["Id"],
                        rd["Icon"].ToString(),
                        rd["Name"].ToString(),
                        (int)rd["Cnt"]));
            }
        }

        private Label MakeLabel(string text, Font font, int top, int height, Color color)
        {
            return new Label
            {
                Text = text,
                Font = font,
                ForeColor = color,
                Location = new Point(0, top),
                Size = new Size(180, height),
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private Panel CreateTile(int catId, string icon, string name, int count)
        {
            var panel = new Panel();
            panel.Size = new Size(180, 130);
            panel.BackColor = Color.White;
            panel.Margin = new Padding(10);
            panel.Cursor = Cursors.Hand;
            panel.Tag = catId;

            var lblIcon = MakeLabel(icon, new Font("Segoe UI Emoji", 28), 10, 50, ColorTranslator.FromHtml("#2B2B2B"));
            var lblName = MakeLabel(name, new Font("Segoe UI", 11, FontStyle.Bold), 65, 25, ColorTranslator.FromHtml("#2B2B2B"));
            var lblCount = MakeLabel("(" + count + ")", new Font("Segoe UI", 9), 95, 20, ColorTranslator.FromHtml("#7A7A7A"));

            panel.Click += Tile_Click;
            lblIcon.Click += Tile_Click;
            lblName.Click += Tile_Click;
            lblCount.Click += Tile_Click;

            panel.Controls.Add(lblIcon);
            panel.Controls.Add(lblName);
            panel.Controls.Add(lblCount);

            return panel;
        }

        private void Tile_Click(object sender, EventArgs e)
        {
            Control ctrl = sender as Control;
            while (ctrl != null && !(ctrl is Panel))
                ctrl = ctrl.Parent;

            if (ctrl != null)
            {
                SelectedCategoryId = (int)ctrl.Tag;
                this.Close();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Categories_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }
    }
}