using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SkillsInternational
{
    public partial class Registerform : Form
    {
        private Student currentStudent;

        public Registerform()
        {
            InitializeComponent();
            InitializeForm();
            LoadRegistrationNumbers();
        }

        private void InitializeForm()
        {
            // Set default date
            dateTimePicker1.Value = DateTime.Now;

            // Set default gender
            radioButton1.Checked = true;

            // Set current student to null initially
            currentStudent = null;
        }

        private void LoadRegistrationNumbers()
        {
            try
            {
                DataTable dt = DatabaseHelper.GetAllStudents();
                comboBox1.Items.Clear();
                comboBox1.Items.Add(""); // Empty option for new registration

                foreach (DataRow row in dt.Rows)
                {
                    comboBox1.Items.Add(row["regNo"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading registration numbers: {ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            // Group box enter event
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {
            // Group box enter event
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // Label click event
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            // Radio button change event
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Search functionality when Reg No is selected
            if (comboBox1.SelectedItem != null && !string.IsNullOrEmpty(comboBox1.SelectedItem.ToString()))
            {
                if (int.TryParse(comboBox1.SelectedItem.ToString(), out int regNo))
                {
                    LoadStudentData(regNo);
                }
            }
            else
            {
                ClearForm();
            }
        }

        private void LoadStudentData(int regNo)
        {
            try
            {
                currentStudent = DatabaseHelper.GetStudentByRegNo(regNo);
                if (currentStudent != null)
                {
                    // Populate form fields
                    textBox1.Text = currentStudent.FirstName;
                    textBox2.Text = currentStudent.LastName;
                    dateTimePicker1.Value = currentStudent.DateOfBirth;

                    if (currentStudent.Gender.ToLower() == "male")
                        radioButton1.Checked = true;
                    else
                        radioButton2.Checked = true;

                    textBox3.Text = currentStudent.Address;
                    textBox4.Text = currentStudent.Email;
                    textBox5.Text = currentStudent.MobilePhone.ToString();
                    textBox6.Text = currentStudent.HomePhone.ToString();
                    textBox7.Text = currentStudent.ParentName;
                    textBox8.Text = currentStudent.NIC;
                    textBox9.Text = currentStudent.ContactNo.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student data: {ex.Message}", "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            currentStudent = null;
            textBox1.Clear();
            textBox2.Clear();
            dateTimePicker1.Value = DateTime.Now;
            radioButton1.Checked = true;
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            comboBox1.Text = "";
        }

        private Student GetStudentFromForm()
        {
            if (!int.TryParse(comboBox1.Text, out int regNo) || regNo <= 0)
            {
                MessageBox.Show("Please enter a valid Registration Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            if (!int.TryParse(textBox5.Text, out int mobilePhone))
            {
                MessageBox.Show("Please enter a valid Mobile Phone number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            if (!int.TryParse(textBox6.Text, out int homePhone))
            {
                MessageBox.Show("Please enter a valid Home Phone number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            if (!int.TryParse(textBox9.Text, out int contactNo))
            {
                MessageBox.Show("Please enter a valid Contact Number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            string gender = radioButton1.Checked ? "Male" : "Female";

            return new Student
            {
                RegNo = regNo,
                FirstName = textBox1.Text.Trim(),
                LastName = textBox2.Text.Trim(),
                DateOfBirth = dateTimePicker1.Value,
                Gender = gender,
                Address = textBox3.Text.Trim(),
                Email = textBox4.Text.Trim(),
                MobilePhone = mobilePhone,
                HomePhone = homePhone,
                ParentName = textBox7.Text.Trim(),
                NIC = textBox8.Text.Trim(),
                ContactNo = contactNo
            };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Register button
            Student student = GetStudentFromForm();
            if (student == null) return;

            if (!student.IsValid())
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DatabaseHelper.InsertStudent(student))
            {
                MessageBox.Show("Record Added Successfully", "Register Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadRegistrationNumbers();

                // Show dashboard after successful registration
                this.Hide();
                Dashboard dashboardForm = new Dashboard();
                dashboardForm.ShowDialog();
                this.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Update button
            if (currentStudent == null)
            {
                MessageBox.Show("Please select a student to update.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Student student = GetStudentFromForm();
            if (student == null) return;

            if (!student.IsValid())
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (DatabaseHelper.UpdateStudent(student))
            {
                MessageBox.Show("Record Updated Successfully", "Update Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                currentStudent = student;
                LoadRegistrationNumbers();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Clear button
            ClearForm();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Delete button
            if (currentStudent == null)
            {
                MessageBox.Show("Please select a student to delete.", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure, Do you really want to Delete this Record...?",
                "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (DatabaseHelper.DeleteStudent(currentStudent.RegNo))
                {
                    MessageBox.Show("Record Deleted Successfully", "Delete Student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadRegistrationNumbers();
                }
            }
        }

        private void linkLabel1_Click(object sender, EventArgs e)
        {
            // Show dashboard instead of login form
            this.Hide();
            Dashboard dashboardForm = new Dashboard();
            dashboardForm.ShowDialog();
            this.Close();
        }

        private void linkLabel2_Click(object sender, EventArgs e)
        {
            // Exit link
            DialogResult result = MessageBox.Show("Are you sure, Do you really want to Exit...?",
                "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Registerform_Load(object sender, EventArgs e)
        {

        }
    }
}
