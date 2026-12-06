using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Animal
{
    public partial class Favorites : Form
    {
        public Favorites()
        {
            InitializeComponent();
            this.BackColor = ColorTranslator.FromHtml("#F5F1E8");
        }

        private void LoadFavorites()
        {
            dgvFav.Rows.Clear();

            string sql = @"
                SELECT a.Id, a.Name, a.LatinName,
                       r.Name AS Region, d.Name AS Diet
                FROM Animals a
                JOIN Favorites f ON f.AnimalId = a.Id
                JOIN Regions   r ON r.Id = a.RegionId
                JOIN DietTypes d ON d.Id = a.DietTypeId
                WHERE f.UserId = @userId";
            using (var c = dbHelp.GetConnection())
            {
                c.Open();
                using (var cmd = new SqlCommand(sql, c))
                {
                    cmd.Parameters.AddWithValue("@userId", UserSession.UserId);
                    using (var rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            dgvFav.Rows.Add(
                                rd["Id"],
                                rd["Name"],
                                rd["LatinName"],
                                rd["Region"],
                                rd["Diet"]);
                        }
                    }
                }
            }

            bool empty = dgvFav.Rows.Count == 0;
            dgvFav.Visible = !empty;
            lblEmpty.Visible = empty;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Favorites_Load_1(object sender, EventArgs e)
        {
            LoadFavorites();
        }

        private void dgvFav_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvFav.Rows[e.RowIndex].Cells["Id"].Value);
            new AnimalDetails(id).ShowDialog();

            LoadFavorites();
        }
    }
}