using System;
using System.Windows.Forms;

namespace WinFormAuth
{
    public partial class RegisterForm : Form
    {
        private DatabaseHelper dbHelper;

        public RegisterForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                lblStatus.Text = "Введите логин!";
                return;
            }

            if (username.Length < 3)
            {
                lblStatus.Text = "Логин должен содержать минимум 3 символа!";
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                lblStatus.Text = "Введите пароль!";
                return;
            }

            if (password.Length < 6)
            {
                lblStatus.Text = "Пароль должен содержать минимум 6 символов!";
                return;
            }

            if (password != confirmPassword)
            {
                lblStatus.Text = "Пароли не совпадают!";
                return;
            }

            try
            {
                if (dbHelper.RegisterUser(username, password, email))
                {
                    lblStatus.ForeColor = System.Drawing.Color.Green;
                    lblStatus.Text = "Регистрация успешна!";
                    System.Threading.Thread.Sleep(1000);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = System.Drawing.Color.Red;
                lblStatus.Text = ex.Message;
            }
        }
    }
}