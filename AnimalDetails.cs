using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Animal
{
    public partial class AnimalDetails : Form
    {
        private int animalId;

        public AnimalDetails(int id)
        {
            InitializeComponent();
            animalId = id;
            this.BackColor = ColorTranslator.FromHtml("#F5F1E8");
        }

        private void AnimalDetails_Load_1(object sender, EventArgs e)
        {
            LoadDetails();
            UpdateFavoriteIcon();
        }

        private void UpdateFavoriteIcon()
        {
            using (var c = dbHelp.GetConnection())
            {
                c.Open();

                var cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Favorites WHERE AnimalId=@id AND UserId=@userId", c);
                cmd.Parameters.AddWithValue("@id", animalId);
                cmd.Parameters.AddWithValue("@userId", UserSession.UserId);

                int count = (int)cmd.ExecuteScalar();
                btnFavorite.Text = count > 0 ? "♥" : "♡";
            }
        }

        private void LoadDetails()
        {
            using (var c = dbHelp.GetConnection())
            {
                c.Open();
                var cmd = new SqlCommand(@"
                    SELECT a.*, r.Name AS Region, d.Name AS Diet
                    FROM Animals a
                    JOIN Regions   r ON r.Id = a.RegionId
                    JOIN DietTypes d ON d.Id = a.DietTypeId
                    WHERE a.Id = @id", c);
                cmd.Parameters.AddWithValue("@id", animalId);

                var rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    dgvDetails.Rows.Add("Название", rd["Name"]);
                    dgvDetails.Rows.Add("Латинское", rd["LatinName"]);
                    dgvDetails.Rows.Add("Вес", rd["Weight"] + " кг");
                    dgvDetails.Rows.Add("Длина", rd["Length"] + " м");
                    dgvDetails.Rows.Add("Жизнь", rd["Lifespan"] + " лет");
                    dgvDetails.Rows.Add("Регион", rd["Region"]);
                    dgvDetails.Rows.Add("Питание", rd["Diet"]);
                    dgvDetails.Rows.Add("Среда обитания", rd["Habitat"]);
                    dgvDetails.Rows.Add("Описание", rd["Description"]);

                    string img = rd["ImagePath"].ToString();
                    if (!string.IsNullOrEmpty(img) && File.Exists(img))
                        pbPhoto.Image = Image.FromFile(img);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnFavorite_Click(object sender, EventArgs e)
        {
            using (var c = dbHelp.GetConnection())
            {
                c.Open();

                var check = new SqlCommand(
                    "SELECT COUNT(*) FROM Favorites WHERE AnimalId=@id AND UserId=@userId", c);
                check.Parameters.AddWithValue("@id", animalId);
                check.Parameters.AddWithValue("@userId", UserSession.UserId);

                int count = (int)check.ExecuteScalar();

                if (count > 0)
                {
                    var del = new SqlCommand(
                        "DELETE FROM Favorites WHERE UserId=@userId AND AnimalId=@id", c);
                    del.Parameters.AddWithValue("@userId", UserSession.UserId);
                    del.Parameters.AddWithValue("@id", animalId);
                    del.ExecuteNonQuery();

                    btnFavorite.Text = "♡";
                    MessageBox.Show("Удалено из избранного");
                }
                else
                {
                    var ins = new SqlCommand(
                        "INSERT INTO Favorites (UserId, AnimalId) VALUES (@userId, @id)", c);
                    ins.Parameters.AddWithValue("@userId", UserSession.UserId);
                    ins.Parameters.AddWithValue("@id", animalId);
                    ins.ExecuteNonQuery();

                    btnFavorite.Text = "♥";
                    MessageBox.Show("Добавлено в избранное ♥");
                }
            }
        }


    }
}