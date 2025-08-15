using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SkillsInternational
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            try
            {
                InitializeComponent();
                if (this != null)
                {
                    InitializeDashboard();
                    LoadDashboardData();
                    FormatDataGridView();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating dashboard: {ex.Message}", "Dashboard Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeDashboard()
        {
            try
            {
                // Set form properties
                if (this != null)
                {
                    this.Text = "Skills International - Dashboard";
                    this.StartPosition = FormStartPosition.CenterScreen;
                    this.WindowState = FormWindowState.Maximized;
                    this.FormBorderStyle = FormBorderStyle.Sizable;
                    this.MinimumSize = new Size(1200, 800);

                    // Set the icon if available
                    // this.Icon = Properties.Resources.AppIcon;

                    // Add welcome message
                    UpdateWelcomeMessage();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing dashboard: {ex.Message}", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateWelcomeMessage()
        {
            try
            {
                if (lblWelcomeMessage != null)
                {
                    string timeGreeting = GetTimeBasedGreeting();
                    lblWelcomeMessage.Text = $"{timeGreeting}! Welcome to Skills International";
                }
            }
            catch
            {
                // Silent fail for welcome message
            }
        }

        private string GetTimeBasedGreeting()
        {
            int hour = DateTime.Now.Hour;
            if (hour < 12) return "Good Morning";
            if (hour < 17) return "Good Afternoon";
            return "Good Evening";
        }

        private void LoadDashboardData()
        {
            try
            {
                // Show loading indicator
                ShowLoadingState(true);

                // Load total student count
                DataTable? dt = null;
                try
                {
                    dt = DatabaseHelper.GetAllStudents();
                }
                catch (Exception dbEx)
                {
                    MessageBox.Show($"Database error: {dbEx.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dt = null;
                }

                if (dt != null && lblTotalStudentsCount != null)
                {
                    int studentCount = dt.Rows.Count;
                    lblTotalStudentsCount.Text = studentCount.ToString();

                    // Animate the count (simple effect)
                    AnimateCountLabel(lblTotalStudentsCount, studentCount);

                    // Load recent students for the grid
                    if (dataGridViewStudents != null)
                    {
                        dataGridViewStudents.DataSource = dt;
                        FormatDataGridView();
                    }

                    // Update statistics
                    UpdateStatistics(dt);
                }
                else
                {
                    ResetDashboardData();
                }

                // Update last refresh time
                UpdateLastRefreshTime();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard data: {ex.Message}", "Dashboard Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetDashboardData();
            }
            finally
            {
                ShowLoadingState(false);
            }
        }

        private void ShowLoadingState(bool isLoading)
        {
            try
            {
                if (lblLoadingIndicator != null)
                {
                    lblLoadingIndicator.Visible = isLoading;
                    lblLoadingIndicator.Text = isLoading ? "Loading data..." : "";
                }

                // Disable buttons during loading
                if (btnNewRegistration != null) btnNewRegistration.Enabled = !isLoading;
                if (btnViewAllStudents != null) btnViewAllStudents.Enabled = !isLoading;
                if (btnSearchStudent != null) btnSearchStudent.Enabled = !isLoading;
                if (btnRefresh != null) btnRefresh.Enabled = !isLoading;
            }
            catch
            {
                // Silent fail for loading state
            }
        }

        private void AnimateCountLabel(Label label, int targetValue)
        {
            // Simple animation effect for count labels
            try
            {
                System.Windows.Forms.Timer animationTimer = new System.Windows.Forms.Timer();
                int currentValue = 0;
                int increment = Math.Max(1, targetValue / 20);

                animationTimer.Interval = 50;
                animationTimer.Tick += (s, e) =>
                {
                    if (currentValue < targetValue)
                    {
                        currentValue = Math.Min(currentValue + increment, targetValue);
                        label.Text = currentValue.ToString();
                    }
                    else
                    {
                        animationTimer.Stop();
                        animationTimer.Dispose();
                    }
                };

                animationTimer.Start();
            }
            catch
            {
                // Fall back to direct assignment
                label.Text = targetValue.ToString();
            }
        }

        private void UpdateStatistics(DataTable dt)
        {
            try
            {
                if (dt == null) return;

                // Calculate gender statistics
                int maleCount = 0, femaleCount = 0;
                foreach (DataRow row in dt.Rows)
                {
                    string gender = row["gender"]?.ToString()?.ToLower() ?? "";
                    if (gender == "male") maleCount++;
                    else if (gender == "female") femaleCount++;
                }

                if (lblMaleCount != null) lblMaleCount.Text = maleCount.ToString();
                if (lblFemaleCount != null) lblFemaleCount.Text = femaleCount.ToString();

                // Calculate recent registrations (last 30 days)
                int recentRegistrations = 0;
                DateTime thirtyDaysAgo = DateTime.Now.AddDays(-30);

                foreach (DataRow row in dt.Rows)
                {
                    if (DateTime.TryParse(row["dateOfBirth"]?.ToString(), out DateTime regDate))
                    {
                        // In a real scenario, you'd have a registration date column
                        // For now, we'll use a placeholder calculation
                        recentRegistrations++;
                    }
                }

                if (lblRecentRegistrations != null)
                    lblRecentRegistrations.Text = Math.Min(recentRegistrations, dt.Rows.Count).ToString();
            }
            catch
            {
                // Silent fail for statistics
            }
        }

        private void UpdateLastRefreshTime()
        {
            try
            {
                if (lblLastRefresh != null)
                {
                    lblLastRefresh.Text = $"Last updated: {DateTime.Now:MMM dd, yyyy HH:mm:ss}";
                }
            }
            catch
            {
                // Silent fail
            }
        }

        private void ResetDashboardData()
        {
            if (lblTotalStudentsCount != null) lblTotalStudentsCount.Text = "0";
            if (lblMaleCount != null) lblMaleCount.Text = "0";
            if (lblFemaleCount != null) lblFemaleCount.Text = "0";
            if (lblRecentRegistrations != null) lblRecentRegistrations.Text = "0";
            if (dataGridViewStudents != null) dataGridViewStudents.DataSource = null;
        }

        private void FormatDataGridView()
        {
            if (dataGridViewStudents?.Columns != null && dataGridViewStudents.Columns.Count > 0 && dataGridViewStudents.DataSource != null)
            {
                try
                {
                    // Set professional styling
                    dataGridViewStudents.EnableHeadersVisualStyles = false;
                    dataGridViewStudents.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 66, 91);
                    dataGridViewStudents.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dataGridViewStudents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    dataGridViewStudents.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 66, 91);

                    // Alternating row colors
                    dataGridViewStudents.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
                    dataGridViewStudents.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 204);
                    dataGridViewStudents.DefaultCellStyle.SelectionForeColor = Color.White;

                    // Row styling
                    dataGridViewStudents.RowsDefaultCellStyle.BackColor = Color.White;
                    dataGridViewStudents.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F);
                    dataGridViewStudents.RowTemplate.Height = 35;
                    dataGridViewStudents.ColumnHeadersHeight = 40;

                    // Format columns
                    FormatGridColumns();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error formatting data grid: {ex.Message}", "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void FormatGridColumns()
        {
            try
            {
                var columns = new[]
                {
                    new { Name = "regNo", Header = "Reg. No", Width = 80 },
                    new { Name = "firstName", Header = "First Name", Width = 120 },
                    new { Name = "lastName", Header = "Last Name", Width = 120 },
                    new { Name = "dateOfBirth", Header = "Date of Birth", Width = 110 },
                    new { Name = "gender", Header = "Gender", Width = 80 },
                    new { Name = "email", Header = "Email Address", Width = 180 },
                    new { Name = "mobilePhone", Header = "Mobile", Width = 120 }
                };

                foreach (var col in columns)
                {
                    if (dataGridViewStudents.Columns.Contains(col.Name) && dataGridViewStudents.Columns[col.Name] != null)
                    {
                        dataGridViewStudents.Columns[col.Name].HeaderText = col.Header;
                        dataGridViewStudents.Columns[col.Name].Width = col.Width;
                    }
                }

                // Hide unnecessary columns
                var hiddenColumns = new[] { "address", "homePhone", "parentName", "nic", "contactNo" };
                foreach (var colName in hiddenColumns)
                {
                    if (dataGridViewStudents.Columns.Contains(colName) && dataGridViewStudents.Columns[colName] != null)
                        dataGridViewStudents.Columns[colName].Visible = false;
                }

                // Format date column
                if (dataGridViewStudents.Columns.Contains("dateOfBirth"))
                {
                    dataGridViewStudents.Columns["dateOfBirth"].DefaultCellStyle.Format = "MMM dd, yyyy";
                }
            }
            catch (Exception ex)
            {
                // Log error but don't show to user
                Console.WriteLine($"Column formatting error: {ex.Message}");
            }
        }

        private void btnNewRegistration_Click(object sender, EventArgs e)
        {
            try
            {
                using (var loadingForm = new Form())
                {
                    // Show a brief loading indication
                    this.Enabled = false;
                    Application.DoEvents();

                    Registerform registrationForm = new Registerform();
                    if (registrationForm != null)
                    {
                        this.Hide();
                        var result = registrationForm.ShowDialog();
                        this.Show();
                        this.Enabled = true;

                        if (result == DialogResult.OK) // Refresh only if registration was successful
                        {
                            LoadDashboardData();
                            ShowNotification("New student registered successfully!", NotificationType.Success);
                        }
                    }
                    else
                    {
                        this.Enabled = true;
                        ShowNotification("Error creating registration form.", NotificationType.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                this.Enabled = true;
                ShowNotification($"Error opening registration form: {ex.Message}", NotificationType.Error);
            }
        }

        private void btnViewAllStudents_Click(object sender, EventArgs e)
        {
            try
            {
                LoadDashboardData();
                if (dataGridViewStudents != null)
                {
                    dataGridViewStudents.Visible = true;
                    dataGridViewStudents.BringToFront();
                }
                if (lblDashboardTitle != null)
                {
                    lblDashboardTitle.Text = "ALL STUDENTS";
                }
                ShowNotification("Displaying all students", NotificationType.Info);
            }
            catch (Exception ex)
            {
                ShowNotification($"Error viewing all students: {ex.Message}", NotificationType.Error);
            }
        }

        private void btnSearchStudent_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void PerformSearch()
        {
            if (txtSearch == null || string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                ShowNotification("Please enter a registration number to search.", NotificationType.Warning);
                txtSearch?.Focus();
                return;
            }

            if (int.TryParse(txtSearch.Text.Trim(), out int regNo))
            {
                try
                {
                    ShowLoadingState(true);
                    Student? student = DatabaseHelper.GetStudentByRegNo(regNo);

                    if (student != null)
                    {
                        ShowStudentDetailsDialog(student);
                    }
                    else
                    {
                        ShowNotification($"No student found with registration number: {regNo}", NotificationType.Warning);
                    }
                }
                catch (Exception dbEx)
                {
                    ShowNotification($"Database error: {dbEx.Message}", NotificationType.Error);
                }
                finally
                {
                    ShowLoadingState(false);
                }
            }
            else
            {
                ShowNotification("Please enter a valid numeric registration number.", NotificationType.Warning);
                txtSearch.SelectAll();
                txtSearch.Focus();
            }
        }

        private void ShowStudentDetailsDialog(Student student)
        {
            try
            {
                using (var detailsForm = new Form())
                {
                    detailsForm.Text = "Student Details";
                    detailsForm.Size = new Size(500, 400);
                    detailsForm.StartPosition = FormStartPosition.CenterParent;
                    detailsForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                    detailsForm.MaximizeBox = false;
                    detailsForm.MinimizeBox = false;

                    var panel = new Panel
                    {
                        Dock = DockStyle.Fill,
                        Padding = new Padding(20),
                        BackColor = Color.White
                    };

                    var lblTitle = new Label
                    {
                        Text = "STUDENT INFORMATION",
                        Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                        ForeColor = Color.FromArgb(45, 66, 91),
                        AutoSize = true,
                        Location = new Point(20, 20)
                    };

                    string studentInfo = $"Registration No: {student.RegNo}\n\n" +
                                       $"Name: {student.FirstName ?? "N/A"} {student.LastName ?? "N/A"}\n\n" +
                                       $"Date of Birth: {student.DateOfBirth:MMMM dd, yyyy}\n\n" +
                                       $"Gender: {student.Gender ?? "N/A"}\n\n" +
                                       $"Email: {student.Email ?? "N/A"}\n\n" +
                                       $"Mobile: {student.MobilePhone}\n\n" +
                                       $"Address: {student.Address ?? "N/A"}";

                    var lblInfo = new Label
                    {
                        Text = studentInfo,
                        Font = new Font("Segoe UI", 10F),
                        Location = new Point(20, 60),
                        Size = new Size(440, 250),
                        ForeColor = Color.FromArgb(64, 64, 64)
                    };

                    var btnOk = new Button
                    {
                        Text = "OK",
                        Size = new Size(100, 35),
                        Location = new Point(380, 320),
                        BackColor = Color.FromArgb(0, 122, 204),
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                    };
                    btnOk.FlatAppearance.BorderSize = 0;
                    btnOk.Click += (s, e) => detailsForm.Close();

                    panel.Controls.AddRange(new Control[] { lblTitle, lblInfo, btnOk });
                    detailsForm.Controls.Add(panel);
                    detailsForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                ShowNotification($"Error displaying student details: {ex.Message}", NotificationType.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                LoadDashboardData();
                if (txtSearch != null)
                {
                    txtSearch.Clear();
                }
                if (lblDashboardTitle != null)
                {
                    lblDashboardTitle.Text = "DASHBOARD";
                }
                ShowNotification("Dashboard refreshed successfully!", NotificationType.Success);
            }
            catch (Exception ex)
            {
                ShowNotification($"Error refreshing dashboard: {ex.Message}", NotificationType.Error);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to logout?",
                    "Confirm Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    this.Hide();
                    Loginform loginForm = new Loginform();
                    if (loginForm != null)
                    {
                        loginForm.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        this.Show();
                        ShowNotification("Error creating login form.", NotificationType.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowNotification($"Error during logout: {ex.Message}", NotificationType.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to exit the application?",
                    "Confirm Exit",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Application.Exit();
                }
            }
            catch (Exception ex)
            {
                ShowNotification($"Error during exit: {ex.Message}", NotificationType.Error);
            }
        }

        private void dataGridViewStudents_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewStudents != null && e.RowIndex >= 0 && e.RowIndex < dataGridViewStudents.Rows.Count)
            {
                try
                {
                    var cellValue = dataGridViewStudents.Rows[e.RowIndex].Cells["regNo"].Value;
                    if (cellValue != null && int.TryParse(cellValue.ToString(), out int regNo))
                    {
                        Student? student = DatabaseHelper.GetStudentByRegNo(regNo);
                        if (student != null)
                        {
                            ShowStudentDetailsDialog(student);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowNotification($"Error opening student details: {ex.Message}", NotificationType.Error);
                }
            }
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only numbers, backspace, and enter
            if (e != null)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
                else if (e.KeyChar == (char)Keys.Enter)
                {
                    e.Handled = true;
                    PerformSearch();
                }
            }
        }

        private enum NotificationType
        {
            Success,
            Warning,
            Error,
            Info
        }

        private void ShowNotification(string message, NotificationType type)
        {
            try
            {
                Color backgroundColor = type switch
                {
                    NotificationType.Success => Color.FromArgb(40, 167, 69),
                    NotificationType.Warning => Color.FromArgb(255, 193, 7),
                    NotificationType.Error => Color.FromArgb(220, 53, 69),
                    NotificationType.Info => Color.FromArgb(23, 162, 184),
                    _ => Color.FromArgb(108, 117, 125)
                };

                MessageBoxIcon icon = type switch
                {
                    NotificationType.Success => MessageBoxIcon.Information,
                    NotificationType.Warning => MessageBoxIcon.Warning,
                    NotificationType.Error => MessageBoxIcon.Error,
                    NotificationType.Info => MessageBoxIcon.Information,
                    _ => MessageBoxIcon.None
                };

                MessageBox.Show(message, $"Skills International - {type}", MessageBoxButtons.OK, icon);
            }
            catch
            {
                // Fallback to simple message box
                MessageBox.Show(message, "Skills International", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            // Additional initialization if needed
            UpdateWelcomeMessage();
        }

        private void dataGridViewStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Reserved for future functionality
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}