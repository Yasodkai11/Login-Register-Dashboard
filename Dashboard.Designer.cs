namespace SkillsInternational
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblDashboardTitle = new Label();
            lblWelcomeMessage = new Label();
            lblLastRefresh = new Label();
            lblLoadingIndicator = new Label();
            pnlSidebar = new Panel();
            btnNewRegistration = new Button();
            btnViewAllStudents = new Button();
            btnRefresh = new Button();
            pnlSidebarStats = new Panel();
            lblTotalStudents = new Label();
            lblTotalStudentsCount = new Label();
            pnlMain = new Panel();
            pnlStats = new Panel();
            pnlStatsCard1 = new Panel();
            lblMaleStudents = new Label();
            lblMaleCount = new Label();
            pnlStatsCard2 = new Panel();
            lblFemaleStudents = new Label();
            lblFemaleCount = new Label();
            pnlStatsCard3 = new Panel();
            lblRecentRegs = new Label();
            lblRecentRegistrations = new Label();
            pnlSearch = new Panel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearchStudent = new Button();
            pnlDataGrid = new Panel();
            dataGridViewStudents = new DataGridView();
            pnlFooter = new Panel();
            btnLogout = new Button();
            btnExit = new Button();
            lblFooterInfo = new Label();
            pnlHeader.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlSidebarStats.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlStats.SuspendLayout();
            pnlStatsCard1.SuspendLayout();
            pnlStatsCard2.SuspendLayout();
            pnlStatsCard3.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlDataGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(45, 66, 91);
            pnlHeader.Controls.Add(lblDashboardTitle);
            pnlHeader.Controls.Add(lblWelcomeMessage);
            pnlHeader.Controls.Add(lblLastRefresh);
            pnlHeader.Controls.Add(lblLoadingIndicator);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(30, 15, 30, 15);
            pnlHeader.Size = new Size(1370, 90);
            pnlHeader.TabIndex = 0;
            pnlHeader.Paint += pnlHeader_Paint;
            // 
            // lblDashboardTitle
            // 
            lblDashboardTitle.AutoSize = true;
            lblDashboardTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblDashboardTitle.ForeColor = Color.White;
            lblDashboardTitle.Location = new Point(30, 20);
            lblDashboardTitle.Name = "lblDashboardTitle";
            lblDashboardTitle.Size = new Size(223, 45);
            lblDashboardTitle.TabIndex = 0;
            lblDashboardTitle.Text = "DASHBOARD";
            // 
            // lblWelcomeMessage
            // 
            lblWelcomeMessage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblWelcomeMessage.AutoSize = true;
            lblWelcomeMessage.Font = new Font("Segoe UI", 11F);
            lblWelcomeMessage.ForeColor = Color.FromArgb(200, 220, 240);
            lblWelcomeMessage.Location = new Point(870, 25);
            lblWelcomeMessage.Name = "lblWelcomeMessage";
            lblWelcomeMessage.Size = new Size(214, 20);
            lblWelcomeMessage.TabIndex = 1;
            lblWelcomeMessage.Text = "Welcome to Skills International";
            // 
            // lblLastRefresh
            // 
            lblLastRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLastRefresh.AutoSize = true;
            lblLastRefresh.Font = new Font("Segoe UI", 9F);
            lblLastRefresh.ForeColor = Color.FromArgb(160, 180, 200);
            lblLastRefresh.Location = new Point(920, 50);
            lblLastRefresh.Name = "lblLastRefresh";
            lblLastRefresh.Size = new Size(91, 15);
            lblLastRefresh.TabIndex = 2;
            lblLastRefresh.Text = "Last updated: --";
            // 
            // lblLoadingIndicator
            // 
            lblLoadingIndicator.AutoSize = true;
            lblLoadingIndicator.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblLoadingIndicator.ForeColor = Color.FromArgb(255, 223, 0);
            lblLoadingIndicator.Location = new Point(300, 35);
            lblLoadingIndicator.Name = "lblLoadingIndicator";
            lblLoadingIndicator.Size = new Size(0, 19);
            lblLoadingIndicator.TabIndex = 3;
            lblLoadingIndicator.Visible = false;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(52, 73, 94);
            pnlSidebar.Controls.Add(btnNewRegistration);
            pnlSidebar.Controls.Add(btnViewAllStudents);
            pnlSidebar.Controls.Add(btnRefresh);
            pnlSidebar.Controls.Add(pnlSidebarStats);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 90);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(20);
            pnlSidebar.Size = new Size(280, 599);
            pnlSidebar.TabIndex = 1;
            // 
            // btnNewRegistration
            // 
            btnNewRegistration.BackColor = Color.FromArgb(46, 204, 113);
            btnNewRegistration.FlatAppearance.BorderSize = 0;
            btnNewRegistration.FlatAppearance.MouseDownBackColor = Color.FromArgb(39, 174, 96);
            btnNewRegistration.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            btnNewRegistration.FlatStyle = FlatStyle.Flat;
            btnNewRegistration.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNewRegistration.ForeColor = Color.White;
            btnNewRegistration.ImageAlign = ContentAlignment.MiddleLeft;
            btnNewRegistration.Location = new Point(20, 30);
            btnNewRegistration.Name = "btnNewRegistration";
            btnNewRegistration.Padding = new Padding(15, 0, 0, 0);
            btnNewRegistration.Size = new Size(240, 50);
            btnNewRegistration.TabIndex = 0;
            btnNewRegistration.Text = "  + New Registration";
            btnNewRegistration.TextAlign = ContentAlignment.MiddleLeft;
            btnNewRegistration.UseVisualStyleBackColor = false;
            btnNewRegistration.Click += btnNewRegistration_Click;
            // 
            // btnViewAllStudents
            // 
            btnViewAllStudents.BackColor = Color.FromArgb(52, 152, 219);
            btnViewAllStudents.FlatAppearance.BorderSize = 0;
            btnViewAllStudents.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            btnViewAllStudents.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 204, 113);
            btnViewAllStudents.FlatStyle = FlatStyle.Flat;
            btnViewAllStudents.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnViewAllStudents.ForeColor = Color.White;
            btnViewAllStudents.Location = new Point(20, 100);
            btnViewAllStudents.Name = "btnViewAllStudents";
            btnViewAllStudents.Padding = new Padding(15, 0, 0, 0);
            btnViewAllStudents.Size = new Size(240, 50);
            btnViewAllStudents.TabIndex = 1;
            btnViewAllStudents.Text = "  📋 View All Students";
            btnViewAllStudents.TextAlign = ContentAlignment.MiddleLeft;
            btnViewAllStudents.UseVisualStyleBackColor = false;
            btnViewAllStudents.Click += btnViewAllStudents_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(142, 68, 173);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatAppearance.MouseDownBackColor = Color.FromArgb(125, 60, 152);
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(155, 89, 182);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(20, 170);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Padding = new Padding(15, 0, 0, 0);
            btnRefresh.Size = new Size(240, 50);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "  🔄 Refresh Data";
            btnRefresh.TextAlign = ContentAlignment.MiddleLeft;
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // pnlSidebarStats
            // 
            pnlSidebarStats.BackColor = Color.FromArgb(44, 62, 80);
            pnlSidebarStats.Controls.Add(lblTotalStudents);
            pnlSidebarStats.Controls.Add(lblTotalStudentsCount);
            pnlSidebarStats.Location = new Point(20, 250);
            pnlSidebarStats.Name = "pnlSidebarStats";
            pnlSidebarStats.Padding = new Padding(20);
            pnlSidebarStats.Size = new Size(240, 120);
            pnlSidebarStats.TabIndex = 3;
            // 
            // lblTotalStudents
            // 
            lblTotalStudents.AutoSize = true;
            lblTotalStudents.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalStudents.ForeColor = Color.FromArgb(189, 195, 199);
            lblTotalStudents.Location = new Point(20, 20);
            lblTotalStudents.Name = "lblTotalStudents";
            lblTotalStudents.Size = new Size(119, 21);
            lblTotalStudents.TabIndex = 0;
            lblTotalStudents.Text = "Total Students";
            // 
            // lblTotalStudentsCount
            // 
            lblTotalStudentsCount.AutoSize = true;
            lblTotalStudentsCount.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            lblTotalStudentsCount.ForeColor = Color.FromArgb(52, 152, 219);
            lblTotalStudentsCount.Location = new Point(20, 50);
            lblTotalStudentsCount.Name = "lblTotalStudentsCount";
            lblTotalStudentsCount.Size = new Size(50, 59);
            lblTotalStudentsCount.TabIndex = 1;
            lblTotalStudentsCount.Text = "0";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(245, 246, 250);
            pnlMain.Controls.Add(pnlStats);
            pnlMain.Controls.Add(pnlSearch);
            pnlMain.Controls.Add(pnlDataGrid);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(280, 90);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(30, 20, 30, 20);
            pnlMain.Size = new Size(1090, 599);
            pnlMain.TabIndex = 2;
            // 
            // pnlStats
            // 
            pnlStats.BackColor = Color.Transparent;
            pnlStats.Controls.Add(pnlStatsCard1);
            pnlStats.Controls.Add(pnlStatsCard2);
            pnlStats.Controls.Add(pnlStatsCard3);
            pnlStats.Dock = DockStyle.Top;
            pnlStats.Location = new Point(30, 100);
            pnlStats.Name = "pnlStats";
            pnlStats.Size = new Size(1030, 120);
            pnlStats.TabIndex = 0;
            // 
            // pnlStatsCard1
            // 
            pnlStatsCard1.BackColor = Color.White;
            pnlStatsCard1.Controls.Add(lblMaleStudents);
            pnlStatsCard1.Controls.Add(lblMaleCount);
            pnlStatsCard1.Location = new Point(0, 10);
            pnlStatsCard1.Name = "pnlStatsCard1";
            pnlStatsCard1.Padding = new Padding(25);
            pnlStatsCard1.Size = new Size(320, 100);
            pnlStatsCard1.TabIndex = 0;
            // 
            // lblMaleStudents
            // 
            lblMaleStudents.AutoSize = true;
            lblMaleStudents.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMaleStudents.ForeColor = Color.FromArgb(108, 117, 125);
            lblMaleStudents.Location = new Point(25, 25);
            lblMaleStudents.Name = "lblMaleStudents";
            lblMaleStudents.Size = new Size(109, 20);
            lblMaleStudents.TabIndex = 0;
            lblMaleStudents.Text = "Male Students";
            // 
            // lblMaleCount
            // 
            lblMaleCount.AutoSize = true;
            lblMaleCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblMaleCount.ForeColor = Color.FromArgb(52, 152, 219);
            lblMaleCount.Location = new Point(25, 45);
            lblMaleCount.Name = "lblMaleCount";
            lblMaleCount.Size = new Size(38, 45);
            lblMaleCount.TabIndex = 1;
            lblMaleCount.Text = "0";
            // 
            // pnlStatsCard2
            // 
            pnlStatsCard2.BackColor = Color.White;
            pnlStatsCard2.Controls.Add(lblFemaleStudents);
            pnlStatsCard2.Controls.Add(lblFemaleCount);
            pnlStatsCard2.Location = new Point(350, 10);
            pnlStatsCard2.Name = "pnlStatsCard2";
            pnlStatsCard2.Padding = new Padding(25);
            pnlStatsCard2.Size = new Size(320, 100);
            pnlStatsCard2.TabIndex = 1;
            // 
            // lblFemaleStudents
            // 
            lblFemaleStudents.AutoSize = true;
            lblFemaleStudents.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFemaleStudents.ForeColor = Color.FromArgb(108, 117, 125);
            lblFemaleStudents.Location = new Point(25, 25);
            lblFemaleStudents.Name = "lblFemaleStudents";
            lblFemaleStudents.Size = new Size(125, 20);
            lblFemaleStudents.TabIndex = 0;
            lblFemaleStudents.Text = "Female Students";
            // 
            // lblFemaleCount
            // 
            lblFemaleCount.AutoSize = true;
            lblFemaleCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblFemaleCount.ForeColor = Color.FromArgb(231, 76, 60);
            lblFemaleCount.Location = new Point(25, 45);
            lblFemaleCount.Name = "lblFemaleCount";
            lblFemaleCount.Size = new Size(38, 45);
            lblFemaleCount.TabIndex = 1;
            lblFemaleCount.Text = "0";
            // 
            // pnlStatsCard3
            // 
            pnlStatsCard3.BackColor = Color.White;
            pnlStatsCard3.Controls.Add(lblRecentRegs);
            pnlStatsCard3.Controls.Add(lblRecentRegistrations);
            pnlStatsCard3.Location = new Point(700, 10);
            pnlStatsCard3.Name = "pnlStatsCard3";
            pnlStatsCard3.Padding = new Padding(25);
            pnlStatsCard3.Size = new Size(320, 100);
            pnlStatsCard3.TabIndex = 2;
            // 
            // lblRecentRegs
            // 
            lblRecentRegs.AutoSize = true;
            lblRecentRegs.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecentRegs.ForeColor = Color.FromArgb(108, 117, 125);
            lblRecentRegs.Location = new Point(25, 25);
            lblRecentRegs.Name = "lblRecentRegs";
            lblRecentRegs.Size = new Size(154, 20);
            lblRecentRegs.TabIndex = 0;
            lblRecentRegs.Text = "Recent Registrations";
            // 
            // lblRecentRegistrations
            // 
            lblRecentRegistrations.AutoSize = true;
            lblRecentRegistrations.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblRecentRegistrations.ForeColor = Color.FromArgb(46, 204, 113);
            lblRecentRegistrations.Location = new Point(25, 45);
            lblRecentRegistrations.Name = "lblRecentRegistrations";
            lblRecentRegistrations.Size = new Size(38, 45);
            lblRecentRegistrations.TabIndex = 1;
            lblRecentRegistrations.Text = "0";
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.White;
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(btnSearchStudent);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(30, 20);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Padding = new Padding(25, 20, 25, 20);
            pnlSearch.Size = new Size(1030, 80);
            pnlSearch.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(73, 80, 87);
            lblSearch.Location = new Point(25, 28);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(185, 21);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search by Registration:";
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.ForeColor = Color.FromArgb(73, 80, 87);
            txtSearch.Location = new Point(220, 25);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Enter Registration Number";
            txtSearch.Size = new Size(250, 27);
            txtSearch.TabIndex = 1;
            txtSearch.KeyPress += txtSearch_KeyPress;
            // 
            // btnSearchStudent
            // 
            btnSearchStudent.BackColor = Color.FromArgb(0, 123, 255);
            btnSearchStudent.FlatAppearance.BorderSize = 0;
            btnSearchStudent.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 86, 179);
            btnSearchStudent.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 105, 217);
            btnSearchStudent.FlatStyle = FlatStyle.Flat;
            btnSearchStudent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearchStudent.ForeColor = Color.White;
            btnSearchStudent.Location = new Point(490, 22);
            btnSearchStudent.Name = "btnSearchStudent";
            btnSearchStudent.Size = new Size(120, 35);
            btnSearchStudent.TabIndex = 2;
            btnSearchStudent.Text = "🔍 Search";
            btnSearchStudent.UseVisualStyleBackColor = false;
            btnSearchStudent.Click += btnSearchStudent_Click;
            // 
            // pnlDataGrid
            // 
            pnlDataGrid.BackColor = Color.White;
            pnlDataGrid.Controls.Add(dataGridViewStudents);
            pnlDataGrid.Dock = DockStyle.Fill;
            pnlDataGrid.Location = new Point(30, 20);
            pnlDataGrid.Name = "pnlDataGrid";
            pnlDataGrid.Padding = new Padding(25);
            pnlDataGrid.Size = new Size(1030, 559);
            pnlDataGrid.TabIndex = 2;
            // 
            // dataGridViewStudents
            // 
            dataGridViewStudents.AllowUserToAddRows = false;
            dataGridViewStudents.AllowUserToDeleteRows = false;
            dataGridViewStudents.AllowUserToResizeRows = false;
            dataGridViewStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewStudents.BackgroundColor = Color.White;
            dataGridViewStudents.BorderStyle = BorderStyle.None;
            dataGridViewStudents.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewStudents.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(45, 66, 91);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(45, 66, 91);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewStudents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewStudents.ColumnHeadersHeight = 45;
            dataGridViewStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(73, 80, 87);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 123, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewStudents.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewStudents.Dock = DockStyle.Fill;
            dataGridViewStudents.EnableHeadersVisualStyles = false;
            dataGridViewStudents.GridColor = Color.FromArgb(234, 236, 238);
            dataGridViewStudents.Location = new Point(25, 25);
            dataGridViewStudents.MultiSelect = false;
            dataGridViewStudents.Name = "dataGridViewStudents";
            dataGridViewStudents.ReadOnly = true;
            dataGridViewStudents.RowHeadersVisible = false;
            dataGridViewStudents.RowTemplate.Height = 40;
            dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStudents.Size = new Size(980, 509);
            dataGridViewStudents.TabIndex = 0;
            dataGridViewStudents.CellContentClick += dataGridViewStudents_CellContentClick;
            dataGridViewStudents.CellDoubleClick += dataGridViewStudents_CellDoubleClick;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.FromArgb(248, 249, 250);
            pnlFooter.Controls.Add(btnLogout);
            pnlFooter.Controls.Add(btnExit);
            pnlFooter.Controls.Add(lblFooterInfo);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 689);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(30, 10, 30, 10);
            pnlFooter.Size = new Size(1370, 60);
            pnlFooter.TabIndex = 3;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.FromArgb(108, 117, 125);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, 98, 104);
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(134, 142, 150);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(1100, 15);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(120, 35);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "🚪 Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExit.BackColor = Color.FromArgb(220, 53, 69);
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatAppearance.MouseDownBackColor = Color.FromArgb(200, 35, 51);
            btnExit.FlatAppearance.MouseOverBackColor = Color.FromArgb(227, 74, 90);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(1240, 15);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 35);
            btnExit.TabIndex = 1;
            btnExit.Text = "❌ Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lblFooterInfo
            // 
            lblFooterInfo.AutoSize = true;
            lblFooterInfo.Font = new Font("Segoe UI", 9F);
            lblFooterInfo.ForeColor = Color.FromArgb(108, 117, 125);
            lblFooterInfo.Location = new Point(30, 22);
            lblFooterInfo.Name = "lblFooterInfo";
            lblFooterInfo.Size = new Size(247, 15);
            lblFooterInfo.TabIndex = 2;
            lblFooterInfo.Text = "© 2025 Skills International. All rights reserved.";
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 246, 250);
            ClientSize = new Size(1370, 749);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlHeader);
            Controls.Add(pnlFooter);
            Font = new Font("Segoe UI", 9F);
            Name = "Dashboard";
            Text = "Skills International - Dashboard";
            WindowState = FormWindowState.Maximized;
            Load += Dashboard_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlSidebarStats.ResumeLayout(false);
            pnlSidebarStats.PerformLayout();
            pnlMain.ResumeLayout(false);
            pnlStats.ResumeLayout(false);
            pnlStatsCard1.ResumeLayout(false);
            pnlStatsCard1.PerformLayout();
            pnlStatsCard2.ResumeLayout(false);
            pnlStatsCard2.PerformLayout();
            pnlStatsCard3.ResumeLayout(false);
            pnlStatsCard3.PerformLayout();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlDataGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewStudents).EndInit();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        // Main Panels
        private Panel pnlHeader;
        private Panel pnlSidebar;
        private Panel pnlMain;
        private Panel pnlFooter;
        private Panel pnlStats;
        private Panel pnlSearch;
        private Panel pnlDataGrid;

        // Header Components
        private Label lblDashboardTitle;
        private Label lblWelcomeMessage;
        private Label lblLastRefresh;
        private Label lblLoadingIndicator;

        // Sidebar Components
        private Button btnNewRegistration;
        private Button btnViewAllStudents;
        private Button btnRefresh;
        private Panel pnlSidebarStats;
        private Label lblTotalStudents;
        private Label lblTotalStudentsCount;

        // Statistics Components
        private Panel pnlStatsCard1;
        private Panel pnlStatsCard2;
        private Panel pnlStatsCard3;
        private Label lblMaleStudents;
        private Label lblMaleCount;
        private Label lblFemaleStudents;
        private Label lblFemaleCount;
        private Label lblRecentRegs;
        private Label lblRecentRegistrations;

        // Search Components
        private TextBox txtSearch;
        private Button btnSearchStudent;
        private Label lblSearch;

        // Data Grid
        private DataGridView dataGridViewStudents;

        // Footer Components
        private Button btnLogout;
        private Button btnExit;
        private Label lblFooterInfo;
    }
}