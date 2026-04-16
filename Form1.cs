using System;
using System.Windows.Forms;

namespace WinFormAuth
{
    public partial class Form1 : Form
    {
        private DatabaseHelper dbHelper;

        public Form1()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            dbHelper.InitializeDatabase();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblStatus.Text = "Введите логин и пароль!";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (dbHelper.AuthenticateUser(username, password))
            {
                lblStatus.Text = $"Добро пожаловать, {username}!";
                lblStatus.ForeColor = System.Drawing.Color.Green;

                MainForm mainForm = new MainForm(username);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                lblStatus.Text = "Неверный логин или пароль!";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }
    }
}