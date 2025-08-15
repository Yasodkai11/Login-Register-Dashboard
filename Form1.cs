using System;
using System.Windows.Forms;

namespace SkillsInternational
{
    public partial class Loginform : Form
    {
        public Loginform()
        {
            InitializeComponent();
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                DatabaseHelper.CreateDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing database: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Set focus to username textbox
            textBox1.Focus();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Picture box click event (if needed)
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Label click event (if needed)
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Login button
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DatabaseHelper.ValidateUser(username, password))
            {
                // Successful login - show dashboard
                this.Hide();
                Dashboard dashboardForm = new Dashboard();
                dashboardForm.ShowDialog();
                this.Close();
            }
            else
            {
                // Invalid credentials
                MessageBox.Show("Invalid Login credentials, please check Username and Password and try again.", 
                    "Invalid Login Details", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Clear();
                textBox2.Focus();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Clear button
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Exit button
            DialogResult result = MessageBox.Show("Are you sure, Do you really want to Exit...?", 
                "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
