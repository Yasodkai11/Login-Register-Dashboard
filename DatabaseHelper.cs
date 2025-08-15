using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SkillsInternational
{
    public class DatabaseHelper
    {
        private static string connectionString = @"Data Source=DELLI153000\SQLEXPRESS;Initial Catalog=Student;Integrated Security=True;Connect Timeout=30";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection failed: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static void CreateDatabase()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    // Create Figure X table if it doesn't exist (Registration table)
                    string createTableQuery = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Figure X' AND xtype='U')
                        CREATE TABLE [Figure X] (
                            regNo INT PRIMARY KEY,
                            firstName VARCHAR(50),
                            lastName VARCHAR(50),
                            dateOfBirth DATETIME,
                            gender VARCHAR(50),
                            address VARCHAR(50),
                            email VARCHAR(50),
                            mobilePhone INT,
                            homePhone INT,
                            parentName VARCHAR(50),
                            nic VARCHAR(50),
                            contactNo INT
                        )";

                    using (SqlCommand cmd = new SqlCommand(createTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Create Figure IX table if it doesn't exist (Users table)
                    string createUsersTableQuery = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Figure IX' AND xtype='U')
                        CREATE TABLE [Figure IX] (
                            username VARCHAR(50) PRIMARY KEY,
                            password VARCHAR(50)
                        )";

                    using (SqlCommand cmd = new SqlCommand(createUsersTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Insert default admin user if not exists
                    string insertAdminQuery = @"
                        IF NOT EXISTS (SELECT * FROM [Figure IX] WHERE username = 'Admin')
                        INSERT INTO [Figure IX] (username, password) VALUES ('Admin', 'Skills@123')";

                    using (SqlCommand cmd = new SqlCommand(insertAdminQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating database: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static bool ValidateUser(string username, string password)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM [Figure IX] WHERE username = @username AND password = @password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error validating user: {ex.Message}", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool InsertStudent(Student student)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO [Figure X] (regNo, firstName, lastName, dateOfBirth, gender, address, email, mobilePhone, homePhone, parentName, nic, contactNo)
                        VALUES (@regNo, @firstName, @lastName, @dateOfBirth, @gender, @address, @email, @mobilePhone, @homePhone, @parentName, @nic, @contactNo)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@regNo", student.RegNo);
                        cmd.Parameters.AddWithValue("@firstName", student.FirstName);
                        cmd.Parameters.AddWithValue("@lastName", student.LastName);
                        cmd.Parameters.AddWithValue("@dateOfBirth", student.DateOfBirth);
                        cmd.Parameters.AddWithValue("@gender", student.Gender);
                        cmd.Parameters.AddWithValue("@address", student.Address);
                        cmd.Parameters.AddWithValue("@email", student.Email);
                        cmd.Parameters.AddWithValue("@mobilePhone", student.MobilePhone);
                        cmd.Parameters.AddWithValue("@homePhone", student.HomePhone);
                        cmd.Parameters.AddWithValue("@parentName", student.ParentName);
                        cmd.Parameters.AddWithValue("@nic", student.NIC);
                        cmd.Parameters.AddWithValue("@contactNo", student.ContactNo);

                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inserting student: {ex.Message}", "Insert Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool UpdateStudent(Student student)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = @"
                        UPDATE [Figure X] 
                        SET firstName = @firstName, lastName = @lastName, dateOfBirth = @dateOfBirth, 
                            gender = @gender, address = @address, email = @email, mobilePhone = @mobilePhone, 
                            homePhone = @homePhone, parentName = @parentName, nic = @nic, contactNo = @contactNo
                        WHERE regNo = @regNo";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@regNo", student.RegNo);
                        cmd.Parameters.AddWithValue("@firstName", student.FirstName);
                        cmd.Parameters.AddWithValue("@lastName", student.LastName);
                        cmd.Parameters.AddWithValue("@dateOfBirth", student.DateOfBirth);
                        cmd.Parameters.AddWithValue("@gender", student.Gender);
                        cmd.Parameters.AddWithValue("@address", student.Address);
                        cmd.Parameters.AddWithValue("@email", student.Email);
                        cmd.Parameters.AddWithValue("@mobilePhone", student.MobilePhone);
                        cmd.Parameters.AddWithValue("@homePhone", student.HomePhone);
                        cmd.Parameters.AddWithValue("@parentName", student.ParentName);
                        cmd.Parameters.AddWithValue("@nic", student.NIC);
                        cmd.Parameters.AddWithValue("@contactNo", student.ContactNo);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating student: {ex.Message}", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool DeleteStudent(int regNo)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM [Figure X] WHERE regNo = @regNo";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@regNo", regNo);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting student: {ex.Message}", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static Student GetStudentByRegNo(int regNo)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM [Figure X] WHERE regNo = @regNo";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@regNo", regNo);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Student
                                {
                                    RegNo = reader["regNo"] != DBNull.Value ? (int)reader["regNo"] : 0,
                                    FirstName = reader["firstName"] != DBNull.Value ? reader["firstName"].ToString() : string.Empty,
                                    LastName = reader["lastName"] != DBNull.Value ? reader["lastName"].ToString() : string.Empty,
                                    DateOfBirth = reader["dateOfBirth"] != DBNull.Value ? (DateTime)reader["dateOfBirth"] : DateTime.Now,
                                    Gender = reader["gender"] != DBNull.Value ? reader["gender"].ToString() : string.Empty,
                                    Address = reader["address"] != DBNull.Value ? reader["address"].ToString() : string.Empty,
                                    Email = reader["email"] != DBNull.Value ? reader["email"].ToString() : string.Empty,
                                    MobilePhone = reader["mobilePhone"] != DBNull.Value ? (int)reader["mobilePhone"] : 0,
                                    HomePhone = reader["homePhone"] != DBNull.Value ? (int)reader["homePhone"] : 0,
                                    ParentName = reader["parentName"] != DBNull.Value ? reader["parentName"].ToString() : string.Empty,
                                    NIC = reader["nic"] != DBNull.Value ? reader["nic"].ToString() : string.Empty,
                                    ContactNo = reader["contactNo"] != DBNull.Value ? (int)reader["contactNo"] : 0
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving student: {ex.Message}", "Retrieve Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }

        public static DataTable GetAllStudents()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT * FROM [Figure X] ORDER BY regNo";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving students: {ex.Message}", "Retrieve Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new DataTable();
            }
        }
    }
}