
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Animal
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (login == "" || password == "")
            {
                MessageBox.Show("Заполните логин и пароль.");
                return;
            }

            using (var c = dbHelp.GetConnection())
            {
                c.Open();

                string sql = @"
                    SELECT Id, Login
                    FROM Users
                    WHERE Login = @login AND Password = @password";

                using (var cmd = new SqlCommand(sql, c))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);

                    using (var rd = cmd.ExecuteReader())
                    {
                        if (rd.Read())
                        {
                            UserSession.UserId = Convert.ToInt32(rd["Id"]);
                            UserSession.Login = rd["Login"].ToString();

                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль.");
                        }
                    }
                }
            }
        }

        private void btnRegister_Click_1(object sender, EventArgs e)
        {

            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (login == "" || password == "")
            {
                MessageBox.Show("Введите логин и пароль для регистрации.");
                return;
            }

            if (login.Length < 3 || password.Length < 4)
            {
                MessageBox.Show("Логин должен содержать минимум 3 символа, пароль минимум 4.");
                return;
            }

            using (var c = dbHelp.GetConnection())
            {
                c.Open();

                string checkSql = "SELECT COUNT(*) FROM Users WHERE Login = @login";

                using (var checkCmd = new SqlCommand(checkSql, c))
                {
                    checkCmd.Parameters.AddWithValue("@login", login);

                    if ((int)checkCmd.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("Такой логин уже занят.");
                        return;
                    }
                }

                string sql = @"
                    INSERT INTO Users (Login, Password)
                    VALUES (@login, @password)";

                using (var cmd = new SqlCommand(sql, c))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Регистрация прошла успешно. Теперь войдите в аккаунт.");
            txtPassword.Clear();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
                txtPassword.PasswordChar = '\0';
            else
                txtPassword.PasswordChar = '*';
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Закрыть приложение?",
                "Выход",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            Application.Exit();
        }
    }
}
