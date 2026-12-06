using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Animal
{
    public partial class Main : Form
    {
        public bool LogoutRequested { get; private set; }

        public Main()
        {
            InitializeComponent();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            LoadAnimals();
        }

        private void LoadAnimals(string where = "", string search = "")
        {
            dgvAnimals.Rows.Clear();

            string sql = @"
                SELECT a.Id, a.Name, a.LatinName,
                       r.Name AS Region, d.Name AS Diet
                FROM Animals a
                JOIN Regions   r ON r.Id = a.RegionId
                JOIN DietTypes d ON d.Id = a.DietTypeId
                JOIN Categories c ON c.Id = a.CategoryId " + where;

            using (var c = dbHelp.GetConnection())
            {
                c.Open();
                var cmd = new SqlCommand(sql, c);

                if (!string.IsNullOrEmpty(search))
                {
                    cmd.CommandText += " AND a.Name LIKE @q";
                    cmd.Parameters.AddWithValue("@q", "%" + search + "%");
                }

                var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    dgvAnimals.Rows.Add(
                        rd["Id"],
                        rd["Name"],
                        rd["LatinName"],
                        rd["Region"],
                        rd["Diet"]
                    );
                }
            }
        }

        private void btnAll_Click_1(object sender, EventArgs e)
        {
            LoadAnimals();
        }

        private void btnPredators_Click_1(object sender, EventArgs e)
        {
            LoadAnimals("WHERE d.Name = N'Хищник'");
        }

        private void btnHerbivores_Click_1(object sender, EventArgs e)
        {
            LoadAnimals("WHERE d.Name = N'Травоядный'");
        }

        private void btnBirds_Click_1(object sender, EventArgs e)
        {
            LoadAnimals("WHERE c.Name = N'Птицы'");
        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            LoadAnimals("", txtSearch.Text.Trim());
        }

        private void btnCategories_Click_1(object sender, EventArgs e)
        {
            var catForm = new Categories();
            catForm.ShowDialog();

            if (catForm.SelectedCategoryId.HasValue)
            {
                LoadAnimals("WHERE c.Id = " + catForm.SelectedCategoryId.Value);
            }
        }

        private void btnFavorites_Click_1(object sender, EventArgs e)
        {
            new Favorites().ShowDialog();
        }

        private void btnHome_Click_1(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadAnimals();
        }

        private void dgvAnimals_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(dgvAnimals.Rows[e.RowIndex].Cells["Id"].Value);
            new AnimalDetails(id).ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Выйти из аккаунта?",
                "Выход",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            UserSession.UserId = 0;
            UserSession.Login = null;

            LogoutRequested = true;
            this.Close();
        }
    }
}