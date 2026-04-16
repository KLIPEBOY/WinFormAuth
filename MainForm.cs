using System;
using System.Windows.Forms;

namespace WinFormAuth
{
    public partial class MainForm : Form
    {
        private string currentUser;

        public MainForm(string username)
        {
            InitializeComponent();
            currentUser = username;
            lblWelcome.Text = $"Добро пожаловать, {currentUser}!";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 authForm = new Form1();
            authForm.Show();
            this.Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}