namespace Pesidas_Activity_2
{
    partial class Form1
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
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.btnBrowse = new System.Windows.Forms.Button();
			this.lblName = new System.Windows.Forms.Label();
			this.lblPrograms = new System.Windows.Forms.Label();
			this.lblStudnum = new System.Windows.Forms.Label();
			this.lblYear = new System.Windows.Forms.Label();
			this.lblEnroll = new System.Windows.Forms.Label();
			this.lblScholar = new System.Windows.Forms.Label();
			this.txtName = new System.Windows.Forms.TextBox();
			this.txtStudnum = new System.Windows.Forms.TextBox();
			this.txtScholar = new System.Windows.Forms.TextBox();
			this.txtYear = new System.Windows.Forms.TextBox();
			this.cmbPrograms = new System.Windows.Forms.ComboBox();
			this.dtpDate = new System.Windows.Forms.DateTimePicker();
			this.btnSubmit = new System.Windows.Forms.Button();
			this.btmNew = new System.Windows.Forms.Button();
			this.lblDay = new System.Windows.Forms.Label();
			this.lblTime = new System.Windows.Forms.Label();
			this.lblUnitLab = new System.Windows.Forms.Label();
			this.lblUnitLec = new System.Windows.Forms.Label();
			this.lblCoursedesc = new System.Windows.Forms.Label();
			this.lblCoursecode = new System.Windows.Forms.Label();
			this.lblCoursenum = new System.Windows.Forms.Label();
			this.txtTime = new System.Windows.Forms.TextBox();
			this.txtDay = new System.Windows.Forms.TextBox();
			this.txtUnitLab = new System.Windows.Forms.TextBox();
			this.txtUnitLec = new System.Windows.Forms.TextBox();
			this.txtCoursedesc = new System.Windows.Forms.TextBox();
			this.txtCoursecode = new System.Windows.Forms.TextBox();
			this.txtCoursenum = new System.Windows.Forms.TextBox();
			this.lblMisc = new System.Windows.Forms.Label();
			this.lblBooklet = new System.Windows.Forms.Label();
			this.lblTution = new System.Windows.Forms.Label();
			this.lblLabFee = new System.Windows.Forms.Label();
			this.lblTotalUnits = new System.Windows.Forms.Label();
			this.lblTotalAll = new System.Windows.Forms.Label();
			this.lblCiscoFee = new System.Windows.Forms.Label();
			this.lblCreditUnit = new System.Windows.Forms.Label();
			this.txtCreditUnit = new System.Windows.Forms.TextBox();
			this.txtTotalAll = new System.Windows.Forms.TextBox();
			this.txtBooklet = new System.Windows.Forms.TextBox();
			this.txtCiscoFee = new System.Windows.Forms.TextBox();
			this.txtMisc = new System.Windows.Forms.TextBox();
			this.txtTuition = new System.Windows.Forms.TextBox();
			this.txtLabFee = new System.Windows.Forms.TextBox();
			this.txtTotalUnits = new System.Windows.Forms.TextBox();
			this.dgvData = new System.Windows.Forms.DataGridView();
			this.Number = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CourseCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CourseDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.UnitLec = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.UnitLab = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CreditUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Time = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Day = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.lblTotalTuitionFee = new System.Windows.Forms.Label();
			this.lblTotalMiscFee = new System.Windows.Forms.Label();
			this.lblOther = new System.Windows.Forms.Label();
			this.lblComLabFee = new System.Windows.Forms.Label();
			this.lblCiscoLabFee = new System.Windows.Forms.Label();
			this.lblBookletFee = new System.Windows.Forms.Label();
			this.lblTotalOther = new System.Windows.Forms.Label();
			this.txtTotalTuitionFee = new System.Windows.Forms.TextBox();
			this.txtTotalMiscFee = new System.Windows.Forms.TextBox();
			this.txtComLabFee = new System.Windows.Forms.TextBox();
			this.txtBookletFee = new System.Windows.Forms.TextBox();
			this.txtCiscoLabFee = new System.Windows.Forms.TextBox();
			this.txtTotalOther = new System.Windows.Forms.TextBox();
			this.lblTotalFee = new System.Windows.Forms.Label();
			this.lblUnits = new System.Windows.Forms.Label();
			this.txtUnits = new System.Windows.Forms.TextBox();
			this.txtTotalFee = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
			this.SuspendLayout();
			// 
			// pictureBox1
			// 
			this.pictureBox1.BackColor = System.Drawing.Color.DarkGray;
			this.pictureBox1.Location = new System.Drawing.Point(12, 11);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(98, 81);
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			// 
			// btnBrowse
			// 
			this.btnBrowse.ForeColor = System.Drawing.Color.Black;
			this.btnBrowse.Location = new System.Drawing.Point(29, 99);
			this.btnBrowse.Name = "btnBrowse";
			this.btnBrowse.Size = new System.Drawing.Size(65, 35);
			this.btnBrowse.TabIndex = 1;
			this.btnBrowse.Text = "Browse";
			this.btnBrowse.UseVisualStyleBackColor = true;
			this.btnBrowse.Click += new System.EventHandler(this.button1_Click);
			// 
			// lblName
			// 
			this.lblName.AutoSize = true;
			this.lblName.BackColor = System.Drawing.Color.Transparent;
			this.lblName.Location = new System.Drawing.Point(130, 11);
			this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblName.Name = "lblName";
			this.lblName.Size = new System.Drawing.Size(76, 12);
			this.lblName.TabIndex = 2;
			this.lblName.Text = "Student Name";
			this.lblName.Click += new System.EventHandler(this.label1_Click);
			// 
			// lblPrograms
			// 
			this.lblPrograms.AutoSize = true;
			this.lblPrograms.BackColor = System.Drawing.Color.Transparent;
			this.lblPrograms.Location = new System.Drawing.Point(130, 32);
			this.lblPrograms.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblPrograms.Name = "lblPrograms";
			this.lblPrograms.Size = new System.Drawing.Size(53, 12);
			this.lblPrograms.TabIndex = 3;
			this.lblPrograms.Text = "Programs";
			// 
			// lblStudnum
			// 
			this.lblStudnum.AutoSize = true;
			this.lblStudnum.BackColor = System.Drawing.Color.Transparent;
			this.lblStudnum.Location = new System.Drawing.Point(130, 51);
			this.lblStudnum.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblStudnum.Name = "lblStudnum";
			this.lblStudnum.Size = new System.Drawing.Size(86, 12);
			this.lblStudnum.TabIndex = 4;
			this.lblStudnum.Text = "Student Number";
			// 
			// lblYear
			// 
			this.lblYear.AutoSize = true;
			this.lblYear.BackColor = System.Drawing.Color.Transparent;
			this.lblYear.Location = new System.Drawing.Point(130, 72);
			this.lblYear.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblYear.Name = "lblYear";
			this.lblYear.Size = new System.Drawing.Size(57, 12);
			this.lblYear.TabIndex = 5;
			this.lblYear.Text = "Year Level";
			// 
			// lblEnroll
			// 
			this.lblEnroll.AutoSize = true;
			this.lblEnroll.BackColor = System.Drawing.Color.Transparent;
			this.lblEnroll.Location = new System.Drawing.Point(130, 98);
			this.lblEnroll.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblEnroll.Name = "lblEnroll";
			this.lblEnroll.Size = new System.Drawing.Size(73, 12);
			this.lblEnroll.TabIndex = 6;
			this.lblEnroll.Text = "Date Enrolled";
			// 
			// lblScholar
			// 
			this.lblScholar.AutoSize = true;
			this.lblScholar.BackColor = System.Drawing.Color.Transparent;
			this.lblScholar.Location = new System.Drawing.Point(130, 123);
			this.lblScholar.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblScholar.Name = "lblScholar";
			this.lblScholar.Size = new System.Drawing.Size(43, 12);
			this.lblScholar.TabIndex = 7;
			this.lblScholar.Text = "Scholar";
			// 
			// txtName
			// 
			this.txtName.Location = new System.Drawing.Point(220, 8);
			this.txtName.Name = "txtName";
			this.txtName.Size = new System.Drawing.Size(252, 18);
			this.txtName.TabIndex = 8;
			// 
			// txtStudnum
			// 
			this.txtStudnum.Location = new System.Drawing.Point(220, 51);
			this.txtStudnum.Name = "txtStudnum";
			this.txtStudnum.Size = new System.Drawing.Size(100, 18);
			this.txtStudnum.TabIndex = 9;
			// 
			// txtScholar
			// 
			this.txtScholar.Location = new System.Drawing.Point(220, 123);
			this.txtScholar.Name = "txtScholar";
			this.txtScholar.Size = new System.Drawing.Size(100, 18);
			this.txtScholar.TabIndex = 10;
			// 
			// txtYear
			// 
			this.txtYear.Location = new System.Drawing.Point(220, 74);
			this.txtYear.Name = "txtYear";
			this.txtYear.Size = new System.Drawing.Size(100, 18);
			this.txtYear.TabIndex = 11;
			// 
			// cmbPrograms
			// 
			this.cmbPrograms.FormattingEnabled = true;
			this.cmbPrograms.Items.AddRange(new object[] {
            "Bachelor of Science in Civil Engineering",
            "Bachelor of Science in Electrical Engineering",
            "Bachelor of Science in Industrial Engineering",
            "Bachelor of Science in Electronic Engineering",
            "Bachelor of Science in Computer Engineering"});
			this.cmbPrograms.Location = new System.Drawing.Point(220, 28);
			this.cmbPrograms.Name = "cmbPrograms";
			this.cmbPrograms.Size = new System.Drawing.Size(252, 20);
			this.cmbPrograms.TabIndex = 12;
			this.cmbPrograms.SelectedIndexChanged += new System.EventHandler(this.cmbPrograms_SelectedIndexChanged);
			// 
			// dtpDate
			// 
			this.dtpDate.Location = new System.Drawing.Point(220, 99);
			this.dtpDate.Name = "dtpDate";
			this.dtpDate.Size = new System.Drawing.Size(200, 18);
			this.dtpDate.TabIndex = 13;
			// 
			// btnSubmit
			// 
			this.btnSubmit.BackColor = System.Drawing.Color.Blue;
			this.btnSubmit.Location = new System.Drawing.Point(505, 12);
			this.btnSubmit.Name = "btnSubmit";
			this.btnSubmit.Size = new System.Drawing.Size(122, 32);
			this.btnSubmit.TabIndex = 14;
			this.btnSubmit.Text = "Submit";
			this.btnSubmit.UseVisualStyleBackColor = false;
			this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
			// 
			// btmNew
			// 
			this.btmNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
			this.btmNew.Location = new System.Drawing.Point(505, 62);
			this.btmNew.Name = "btmNew";
			this.btmNew.Size = new System.Drawing.Size(122, 32);
			this.btmNew.TabIndex = 15;
			this.btmNew.Text = "New / Cancel";
			this.btmNew.UseVisualStyleBackColor = false;
			this.btmNew.Click += new System.EventHandler(this.btmNew_Click);
			// 
			// lblDay
			// 
			this.lblDay.AutoSize = true;
			this.lblDay.BackColor = System.Drawing.Color.Transparent;
			this.lblDay.Location = new System.Drawing.Point(11, 286);
			this.lblDay.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblDay.Name = "lblDay";
			this.lblDay.Size = new System.Drawing.Size(25, 12);
			this.lblDay.TabIndex = 16;
			this.lblDay.Text = "Day";
			// 
			// lblTime
			// 
			this.lblTime.AutoSize = true;
			this.lblTime.BackColor = System.Drawing.Color.Transparent;
			this.lblTime.Location = new System.Drawing.Point(11, 265);
			this.lblTime.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblTime.Name = "lblTime";
			this.lblTime.Size = new System.Drawing.Size(30, 12);
			this.lblTime.TabIndex = 17;
			this.lblTime.Text = "Time";
			// 
			// lblUnitLab
			// 
			this.lblUnitLab.AutoSize = true;
			this.lblUnitLab.BackColor = System.Drawing.Color.Transparent;
			this.lblUnitLab.Location = new System.Drawing.Point(11, 243);
			this.lblUnitLab.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblUnitLab.Name = "lblUnitLab";
			this.lblUnitLab.Size = new System.Drawing.Size(83, 12);
			this.lblUnitLab.TabIndex = 18;
			this.lblUnitLab.Text = "Unit Laboratory";
			// 
			// lblUnitLec
			// 
			this.lblUnitLec.AutoSize = true;
			this.lblUnitLec.BackColor = System.Drawing.Color.Transparent;
			this.lblUnitLec.Location = new System.Drawing.Point(11, 222);
			this.lblUnitLec.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblUnitLec.Name = "lblUnitLec";
			this.lblUnitLec.Size = new System.Drawing.Size(67, 12);
			this.lblUnitLec.TabIndex = 19;
			this.lblUnitLec.Text = "Unit Lecture";
			// 
			// lblCoursedesc
			// 
			this.lblCoursedesc.AutoSize = true;
			this.lblCoursedesc.BackColor = System.Drawing.Color.Transparent;
			this.lblCoursedesc.Location = new System.Drawing.Point(11, 200);
			this.lblCoursedesc.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblCoursedesc.Name = "lblCoursedesc";
			this.lblCoursedesc.Size = new System.Drawing.Size(73, 12);
			this.lblCoursedesc.TabIndex = 20;
			this.lblCoursedesc.Text = "Course Desc.";
			// 
			// lblCoursecode
			// 
			this.lblCoursecode.AutoSize = true;
			this.lblCoursecode.BackColor = System.Drawing.Color.Transparent;
			this.lblCoursecode.Location = new System.Drawing.Point(11, 177);
			this.lblCoursecode.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblCoursecode.Name = "lblCoursecode";
			this.lblCoursecode.Size = new System.Drawing.Size(70, 12);
			this.lblCoursecode.TabIndex = 21;
			this.lblCoursecode.Text = "Course Code";
			// 
			// lblCoursenum
			// 
			this.lblCoursenum.AutoSize = true;
			this.lblCoursenum.BackColor = System.Drawing.Color.Transparent;
			this.lblCoursenum.Location = new System.Drawing.Point(11, 156);
			this.lblCoursenum.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblCoursenum.Name = "lblCoursenum";
			this.lblCoursenum.Size = new System.Drawing.Size(83, 12);
			this.lblCoursenum.TabIndex = 22;
			this.lblCoursenum.Text = "Course Number";
			// 
			// txtTime
			// 
			this.txtTime.Location = new System.Drawing.Point(112, 265);
			this.txtTime.Name = "txtTime";
			this.txtTime.Size = new System.Drawing.Size(194, 18);
			this.txtTime.TabIndex = 30;
			// 
			// txtDay
			// 
			this.txtDay.Location = new System.Drawing.Point(112, 286);
			this.txtDay.Name = "txtDay";
			this.txtDay.Size = new System.Drawing.Size(194, 18);
			this.txtDay.TabIndex = 31;
			// 
			// txtUnitLab
			// 
			this.txtUnitLab.Location = new System.Drawing.Point(112, 243);
			this.txtUnitLab.Name = "txtUnitLab";
			this.txtUnitLab.Size = new System.Drawing.Size(194, 18);
			this.txtUnitLab.TabIndex = 32;
			// 
			// txtUnitLec
			// 
			this.txtUnitLec.Location = new System.Drawing.Point(112, 222);
			this.txtUnitLec.Name = "txtUnitLec";
			this.txtUnitLec.Size = new System.Drawing.Size(194, 18);
			this.txtUnitLec.TabIndex = 33;
			// 
			// txtCoursedesc
			// 
			this.txtCoursedesc.Location = new System.Drawing.Point(112, 200);
			this.txtCoursedesc.Name = "txtCoursedesc";
			this.txtCoursedesc.Size = new System.Drawing.Size(194, 18);
			this.txtCoursedesc.TabIndex = 34;
			// 
			// txtCoursecode
			// 
			this.txtCoursecode.Location = new System.Drawing.Point(112, 177);
			this.txtCoursecode.Name = "txtCoursecode";
			this.txtCoursecode.Size = new System.Drawing.Size(194, 18);
			this.txtCoursecode.TabIndex = 35;
			// 
			// txtCoursenum
			// 
			this.txtCoursenum.Location = new System.Drawing.Point(112, 156);
			this.txtCoursenum.Name = "txtCoursenum";
			this.txtCoursenum.Size = new System.Drawing.Size(194, 18);
			this.txtCoursenum.TabIndex = 36;
			// 
			// lblMisc
			// 
			this.lblMisc.AutoSize = true;
			this.lblMisc.BackColor = System.Drawing.Color.Transparent;
			this.lblMisc.Location = new System.Drawing.Point(323, 243);
			this.lblMisc.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblMisc.Name = "lblMisc";
			this.lblMisc.Size = new System.Drawing.Size(120, 12);
			this.lblMisc.TabIndex = 37;
			this.lblMisc.Text = "Total Miscellanous Fee";
			// 
			// lblBooklet
			// 
			this.lblBooklet.AutoSize = true;
			this.lblBooklet.BackColor = System.Drawing.Color.Transparent;
			this.lblBooklet.Location = new System.Drawing.Point(323, 286);
			this.lblBooklet.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblBooklet.Name = "lblBooklet";
			this.lblBooklet.Size = new System.Drawing.Size(95, 12);
			this.lblBooklet.TabIndex = 38;
			this.lblBooklet.Text = "Exam Booklet Fee";
			// 
			// lblTution
			// 
			this.lblTution.AutoSize = true;
			this.lblTution.BackColor = System.Drawing.Color.Transparent;
			this.lblTution.Location = new System.Drawing.Point(323, 222);
			this.lblTution.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblTution.Name = "lblTution";
			this.lblTution.Size = new System.Drawing.Size(88, 12);
			this.lblTution.TabIndex = 39;
			this.lblTution.Text = "Total Tuition Fee";
			this.lblTution.Click += new System.EventHandler(this.label3_Click);
			// 
			// lblLabFee
			// 
			this.lblLabFee.AutoSize = true;
			this.lblLabFee.BackColor = System.Drawing.Color.Transparent;
			this.lblLabFee.Location = new System.Drawing.Point(323, 200);
			this.lblLabFee.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblLabFee.Name = "lblLabFee";
			this.lblLabFee.Size = new System.Drawing.Size(80, 12);
			this.lblLabFee.TabIndex = 40;
			this.lblLabFee.Text = "Laboratory Fee";
			// 
			// lblTotalUnits
			// 
			this.lblTotalUnits.AutoSize = true;
			this.lblTotalUnits.BackColor = System.Drawing.Color.Transparent;
			this.lblTotalUnits.Location = new System.Drawing.Point(323, 177);
			this.lblTotalUnits.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblTotalUnits.Name = "lblTotalUnits";
			this.lblTotalUnits.Size = new System.Drawing.Size(114, 12);
			this.lblTotalUnits.TabIndex = 41;
			this.lblTotalUnits.Text = "Total Number of Units";
			this.lblTotalUnits.Click += new System.EventHandler(this.lblTotalUnits_Click);
			// 
			// lblTotalAll
			// 
			this.lblTotalAll.AutoSize = true;
			this.lblTotalAll.BackColor = System.Drawing.Color.Transparent;
			this.lblTotalAll.Location = new System.Drawing.Point(323, 308);
			this.lblTotalAll.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblTotalAll.Name = "lblTotalAll";
			this.lblTotalAll.Size = new System.Drawing.Size(109, 12);
			this.lblTotalAll.TabIndex = 42;
			this.lblTotalAll.Text = "Total Tuition and Fee";
			// 
			// lblCiscoFee
			// 
			this.lblCiscoFee.AutoSize = true;
			this.lblCiscoFee.BackColor = System.Drawing.Color.Transparent;
			this.lblCiscoFee.Location = new System.Drawing.Point(323, 265);
			this.lblCiscoFee.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblCiscoFee.Name = "lblCiscoFee";
			this.lblCiscoFee.Size = new System.Drawing.Size(79, 12);
			this.lblCiscoFee.TabIndex = 43;
			this.lblCiscoFee.Text = "Cisco Lab. Fee";
			this.lblCiscoFee.Click += new System.EventHandler(this.label7_Click);
			// 
			// lblCreditUnit
			// 
			this.lblCreditUnit.AutoSize = true;
			this.lblCreditUnit.BackColor = System.Drawing.Color.Transparent;
			this.lblCreditUnit.Location = new System.Drawing.Point(323, 156);
			this.lblCreditUnit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblCreditUnit.Name = "lblCreditUnit";
			this.lblCreditUnit.Size = new System.Drawing.Size(60, 12);
			this.lblCreditUnit.TabIndex = 44;
			this.lblCreditUnit.Text = "Credit Unit";
			// 
			// txtCreditUnit
			// 
			this.txtCreditUnit.Location = new System.Drawing.Point(453, 156);
			this.txtCreditUnit.Name = "txtCreditUnit";
			this.txtCreditUnit.Size = new System.Drawing.Size(216, 18);
			this.txtCreditUnit.TabIndex = 45;
			// 
			// txtTotalAll
			// 
			this.txtTotalAll.Location = new System.Drawing.Point(453, 305);
			this.txtTotalAll.Name = "txtTotalAll";
			this.txtTotalAll.Size = new System.Drawing.Size(216, 18);
			this.txtTotalAll.TabIndex = 46;
			// 
			// txtBooklet
			// 
			this.txtBooklet.Location = new System.Drawing.Point(453, 283);
			this.txtBooklet.Name = "txtBooklet";
			this.txtBooklet.Size = new System.Drawing.Size(216, 18);
			this.txtBooklet.TabIndex = 47;
			// 
			// txtCiscoFee
			// 
			this.txtCiscoFee.Location = new System.Drawing.Point(453, 262);
			this.txtCiscoFee.Name = "txtCiscoFee";
			this.txtCiscoFee.Size = new System.Drawing.Size(216, 18);
			this.txtCiscoFee.TabIndex = 48;
			// 
			// txtMisc
			// 
			this.txtMisc.Location = new System.Drawing.Point(453, 240);
			this.txtMisc.Name = "txtMisc";
			this.txtMisc.Size = new System.Drawing.Size(216, 18);
			this.txtMisc.TabIndex = 49;
			this.txtMisc.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
			// 
			// txtTuition
			// 
			this.txtTuition.Location = new System.Drawing.Point(453, 219);
			this.txtTuition.Name = "txtTuition";
			this.txtTuition.Size = new System.Drawing.Size(216, 18);
			this.txtTuition.TabIndex = 50;
			// 
			// txtLabFee
			// 
			this.txtLabFee.Location = new System.Drawing.Point(453, 197);
			this.txtLabFee.Name = "txtLabFee";
			this.txtLabFee.Size = new System.Drawing.Size(216, 18);
			this.txtLabFee.TabIndex = 51;
			// 
			// txtTotalUnits
			// 
			this.txtTotalUnits.Location = new System.Drawing.Point(453, 177);
			this.txtTotalUnits.Name = "txtTotalUnits";
			this.txtTotalUnits.Size = new System.Drawing.Size(216, 18);
			this.txtTotalUnits.TabIndex = 52;
			// 
			// dgvData
			// 
			this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Number,
            this.CourseCode,
            this.CourseDesc,
            this.UnitLec,
            this.UnitLab,
            this.CreditUnit,
            this.Time,
            this.Day});
			this.dgvData.Location = new System.Drawing.Point(32, 329);
			this.dgvData.Name = "dgvData";
			this.dgvData.Size = new System.Drawing.Size(612, 100);
			this.dgvData.TabIndex = 53;
			this.dgvData.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
			// 
			// Number
			// 
			this.Number.HeaderText = "#";
			this.Number.Name = "Number";
			this.Number.Width = 30;
			// 
			// CourseCode
			// 
			this.CourseCode.HeaderText = "Course Code";
			this.CourseCode.Name = "CourseCode";
			// 
			// CourseDesc
			// 
			this.CourseDesc.HeaderText = "Course Desc.";
			this.CourseDesc.Name = "CourseDesc";
			this.CourseDesc.Width = 130;
			// 
			// UnitLec
			// 
			this.UnitLec.HeaderText = "Unit Lec";
			this.UnitLec.Name = "UnitLec";
			this.UnitLec.Width = 50;
			// 
			// UnitLab
			// 
			this.UnitLab.HeaderText = "Unit Lab";
			this.UnitLab.Name = "UnitLab";
			this.UnitLab.Width = 50;
			// 
			// CreditUnit
			// 
			this.CreditUnit.HeaderText = "Credit Units";
			this.CreditUnit.Name = "CreditUnit";
			this.CreditUnit.Width = 70;
			// 
			// Time
			// 
			this.Time.HeaderText = "Time";
			this.Time.Name = "Time";
			this.Time.Width = 70;
			// 
			// Day
			// 
			this.Day.HeaderText = "Day";
			this.Day.Name = "Day";
			this.Day.Width = 70;
			// 
			// lblTotalTuitionFee
			// 
			this.lblTotalTuitionFee.AutoSize = true;
			this.lblTotalTuitionFee.BackColor = System.Drawing.Color.Transparent;
			this.lblTotalTuitionFee.Location = new System.Drawing.Point(11, 441);
			this.lblTotalTuitionFee.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblTotalTuitionFee.Name = "lblTotalTuitionFee";
			this.lblTotalTuitionFee.Size = new System.Drawing.Size(88, 12);
			this.lblTotalTuitionFee.TabIndex = 54;
			this.lblTotalTuitionFee.Text = "Total Tuition Fee";
			// 
			// lblTotalMiscFee
			// 
			this.lblTotalMiscFee.AutoSize = true;
			this.lblTotalMiscFee.BackColor = System.Drawing.Color.Transparent;
			this.lblTotalMiscFee.Location = new System.Drawing.Point(11, 463);
			this.lblTotalMiscFee.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblTotalMiscFee.Name = "lblTotalMiscFee";
			this.lblTotalMiscFee.Size = new System.Drawing.Size(120, 12);
			this.lblTotalMiscFee.TabIndex = 55;
			this.lblTotalMiscFee.Text = "Total Miscellanous Fee";
			// 
			// lblOther
			// 
			this.lblOther.AutoSize = true;
			this.lblOther.BackColor = System.Drawing.Color.Transparent;
			this.lblOther.Location = new System.Drawing.Point(10, 487);
			this.lblOther.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblOther.Name = "lblOther";
			this.lblOther.Size = new System.Drawing.Size(98, 12);
			this.lblOther.TabIndex = 56;
			this.lblOther.Text = "Other School Fees";
			// 
			// lblComLabFee
			// 
			this.lblComLabFee.AutoSize = true;
			this.lblComLabFee.BackColor = System.Drawing.Color.Transparent;
			this.lblComLabFee.Location = new System.Drawing.Point(30, 509);
			this.lblComLabFee.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblComLabFee.Name = "lblComLabFee";
			this.lblComLabFee.Size = new System.Drawing.Size(132, 12);
			this.lblComLabFee.TabIndex = 57;
			this.lblComLabFee.Text = "Computer Laboratory Fee";
			// 
			// lblCiscoLabFee
			// 
			this.lblCiscoLabFee.AutoSize = true;
			this.lblCiscoLabFee.BackColor = System.Drawing.Color.Transparent;
			this.lblCiscoLabFee.Location = new System.Drawing.Point(30, 531);
			this.lblCiscoLabFee.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblCiscoLabFee.Name = "lblCiscoLabFee";
			this.lblCiscoLabFee.Size = new System.Drawing.Size(87, 12);
			this.lblCiscoLabFee.TabIndex = 58;
			this.lblCiscoLabFee.Text = "CISCO Lab. Fee";
			// 
			// lblBookletFee
			// 
			this.lblBookletFee.AutoSize = true;
			this.lblBookletFee.BackColor = System.Drawing.Color.Transparent;
			this.lblBookletFee.Location = new System.Drawing.Point(30, 553);
			this.lblBookletFee.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblBookletFee.Name = "lblBookletFee";
			this.lblBookletFee.Size = new System.Drawing.Size(74, 12);
			this.lblBookletFee.TabIndex = 59;
			this.lblBookletFee.Text = "Exam Booklet";
			// 
			// lblTotalOther
			// 
			this.lblTotalOther.AutoSize = true;
			this.lblTotalOther.BackColor = System.Drawing.Color.Transparent;
			this.lblTotalOther.Location = new System.Drawing.Point(10, 580);
			this.lblTotalOther.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblTotalOther.Name = "lblTotalOther";
			this.lblTotalOther.Size = new System.Drawing.Size(89, 12);
			this.lblTotalOther.TabIndex = 60;
			this.lblTotalOther.Text = "Total Other Fees";
			this.lblTotalOther.Click += new System.EventHandler(this.label7_Click_1);
			// 
			// txtTotalTuitionFee
			// 
			this.txtTotalTuitionFee.Location = new System.Drawing.Point(152, 435);
			this.txtTotalTuitionFee.Name = "txtTotalTuitionFee";
			this.txtTotalTuitionFee.Size = new System.Drawing.Size(180, 18);
			this.txtTotalTuitionFee.TabIndex = 61;
			// 
			// txtTotalMiscFee
			// 
			this.txtTotalMiscFee.Location = new System.Drawing.Point(152, 457);
			this.txtTotalMiscFee.Name = "txtTotalMiscFee";
			this.txtTotalMiscFee.Size = new System.Drawing.Size(180, 18);
			this.txtTotalMiscFee.TabIndex = 62;
			// 
			// txtComLabFee
			// 
			this.txtComLabFee.Location = new System.Drawing.Point(177, 506);
			this.txtComLabFee.Name = "txtComLabFee";
			this.txtComLabFee.Size = new System.Drawing.Size(155, 18);
			this.txtComLabFee.TabIndex = 63;
			// 
			// txtBookletFee
			// 
			this.txtBookletFee.Location = new System.Drawing.Point(177, 550);
			this.txtBookletFee.Name = "txtBookletFee";
			this.txtBookletFee.Size = new System.Drawing.Size(155, 18);
			this.txtBookletFee.TabIndex = 64;
			// 
			// txtCiscoLabFee
			// 
			this.txtCiscoLabFee.Location = new System.Drawing.Point(177, 528);
			this.txtCiscoLabFee.Name = "txtCiscoLabFee";
			this.txtCiscoLabFee.Size = new System.Drawing.Size(155, 18);
			this.txtCiscoLabFee.TabIndex = 65;
			// 
			// txtTotalOther
			// 
			this.txtTotalOther.Location = new System.Drawing.Point(177, 574);
			this.txtTotalOther.Name = "txtTotalOther";
			this.txtTotalOther.Size = new System.Drawing.Size(155, 18);
			this.txtTotalOther.TabIndex = 66;
			// 
			// lblTotalFee
			// 
			this.lblTotalFee.AutoSize = true;
			this.lblTotalFee.BackColor = System.Drawing.Color.Transparent;
			this.lblTotalFee.Location = new System.Drawing.Point(349, 463);
			this.lblTotalFee.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblTotalFee.Name = "lblTotalFee";
			this.lblTotalFee.Size = new System.Drawing.Size(115, 12);
			this.lblTotalFee.TabIndex = 67;
			this.lblTotalFee.Text = "Total Tuition and Fees";
			// 
			// lblUnits
			// 
			this.lblUnits.AutoSize = true;
			this.lblUnits.BackColor = System.Drawing.Color.Transparent;
			this.lblUnits.Location = new System.Drawing.Point(349, 441);
			this.lblUnits.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblUnits.Name = "lblUnits";
			this.lblUnits.Size = new System.Drawing.Size(114, 12);
			this.lblUnits.TabIndex = 68;
			this.lblUnits.Text = "Total Number of Units";
			// 
			// txtUnits
			// 
			this.txtUnits.Location = new System.Drawing.Point(489, 438);
			this.txtUnits.Name = "txtUnits";
			this.txtUnits.Size = new System.Drawing.Size(180, 18);
			this.txtUnits.TabIndex = 69;
			// 
			// txtTotalFee
			// 
			this.txtTotalFee.Location = new System.Drawing.Point(489, 460);
			this.txtTotalFee.Name = "txtTotalFee";
			this.txtTotalFee.Size = new System.Drawing.Size(180, 18);
			this.txtTotalFee.TabIndex = 70;
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.Gray;
			this.BackgroundImage = global::Pesidas_Activity_2.Properties.Resources.lpu1;
			this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.ClientSize = new System.Drawing.Size(681, 601);
			this.Controls.Add(this.txtTotalFee);
			this.Controls.Add(this.txtUnits);
			this.Controls.Add(this.lblUnits);
			this.Controls.Add(this.lblTotalFee);
			this.Controls.Add(this.txtTotalOther);
			this.Controls.Add(this.txtCiscoLabFee);
			this.Controls.Add(this.txtBookletFee);
			this.Controls.Add(this.txtComLabFee);
			this.Controls.Add(this.txtTotalMiscFee);
			this.Controls.Add(this.txtTotalTuitionFee);
			this.Controls.Add(this.lblTotalOther);
			this.Controls.Add(this.lblBookletFee);
			this.Controls.Add(this.lblCiscoLabFee);
			this.Controls.Add(this.lblComLabFee);
			this.Controls.Add(this.lblOther);
			this.Controls.Add(this.lblTotalMiscFee);
			this.Controls.Add(this.lblTotalTuitionFee);
			this.Controls.Add(this.dgvData);
			this.Controls.Add(this.txtTotalUnits);
			this.Controls.Add(this.txtLabFee);
			this.Controls.Add(this.txtTuition);
			this.Controls.Add(this.txtMisc);
			this.Controls.Add(this.txtCiscoFee);
			this.Controls.Add(this.txtBooklet);
			this.Controls.Add(this.txtTotalAll);
			this.Controls.Add(this.txtCreditUnit);
			this.Controls.Add(this.lblCreditUnit);
			this.Controls.Add(this.lblCiscoFee);
			this.Controls.Add(this.lblTotalAll);
			this.Controls.Add(this.lblTotalUnits);
			this.Controls.Add(this.lblLabFee);
			this.Controls.Add(this.lblTution);
			this.Controls.Add(this.lblBooklet);
			this.Controls.Add(this.lblMisc);
			this.Controls.Add(this.txtCoursenum);
			this.Controls.Add(this.txtCoursecode);
			this.Controls.Add(this.txtCoursedesc);
			this.Controls.Add(this.txtUnitLec);
			this.Controls.Add(this.txtUnitLab);
			this.Controls.Add(this.txtDay);
			this.Controls.Add(this.txtTime);
			this.Controls.Add(this.lblCoursenum);
			this.Controls.Add(this.lblCoursecode);
			this.Controls.Add(this.lblCoursedesc);
			this.Controls.Add(this.lblUnitLec);
			this.Controls.Add(this.lblUnitLab);
			this.Controls.Add(this.lblTime);
			this.Controls.Add(this.lblDay);
			this.Controls.Add(this.btmNew);
			this.Controls.Add(this.btnSubmit);
			this.Controls.Add(this.dtpDate);
			this.Controls.Add(this.cmbPrograms);
			this.Controls.Add(this.txtYear);
			this.Controls.Add(this.txtScholar);
			this.Controls.Add(this.txtStudnum);
			this.Controls.Add(this.txtName);
			this.Controls.Add(this.lblScholar);
			this.Controls.Add(this.lblEnroll);
			this.Controls.Add(this.lblYear);
			this.Controls.Add(this.lblStudnum);
			this.Controls.Add(this.lblPrograms);
			this.Controls.Add(this.lblName);
			this.Controls.Add(this.btnBrowse);
			this.Controls.Add(this.pictureBox1);
			this.Font = new System.Drawing.Font("Verdana", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.ForeColor = System.Drawing.Color.White;
			this.Name = "Form1";
			this.Text = "LESSON ACTIVITY";
			this.Load += new System.EventHandler(this.Form1_Load);
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPrograms;
        private System.Windows.Forms.Label lblStudnum;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label lblEnroll;
        private System.Windows.Forms.Label lblScholar;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtStudnum;
        private System.Windows.Forms.TextBox txtScholar;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.ComboBox cmbPrograms;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btmNew;
        private System.Windows.Forms.Label lblDay;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblUnitLab;
        private System.Windows.Forms.Label lblUnitLec;
        private System.Windows.Forms.Label lblCoursedesc;
        private System.Windows.Forms.Label lblCoursecode;
        private System.Windows.Forms.Label lblCoursenum;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.TextBox txtDay;
        private System.Windows.Forms.TextBox txtUnitLab;
        private System.Windows.Forms.TextBox txtUnitLec;
        private System.Windows.Forms.TextBox txtCoursedesc;
        private System.Windows.Forms.TextBox txtCoursecode;
        private System.Windows.Forms.TextBox txtCoursenum;
        private System.Windows.Forms.Label lblMisc;
        private System.Windows.Forms.Label lblBooklet;
        private System.Windows.Forms.Label lblTution;
        private System.Windows.Forms.Label lblLabFee;
        private System.Windows.Forms.Label lblTotalUnits;
        private System.Windows.Forms.Label lblTotalAll;
        private System.Windows.Forms.Label lblCiscoFee;
        private System.Windows.Forms.Label lblCreditUnit;
        private System.Windows.Forms.TextBox txtCreditUnit;
        private System.Windows.Forms.TextBox txtTotalAll;
        private System.Windows.Forms.TextBox txtBooklet;
        private System.Windows.Forms.TextBox txtCiscoFee;
        private System.Windows.Forms.TextBox txtMisc;
        private System.Windows.Forms.TextBox txtTuition;
        private System.Windows.Forms.TextBox txtLabFee;
        private System.Windows.Forms.TextBox txtTotalUnits;
        private System.Windows.Forms.DataGridView dgvData;
        private System.Windows.Forms.DataGridViewTextBoxColumn Number;
        private System.Windows.Forms.DataGridViewTextBoxColumn CourseCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn CourseDesc;
        private System.Windows.Forms.DataGridViewTextBoxColumn UnitLec;
        private System.Windows.Forms.DataGridViewTextBoxColumn UnitLab;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreditUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Time;
        private System.Windows.Forms.DataGridViewTextBoxColumn Day;
        private System.Windows.Forms.Label lblTotalTuitionFee;
        private System.Windows.Forms.Label lblTotalMiscFee;
        private System.Windows.Forms.Label lblOther;
        private System.Windows.Forms.Label lblComLabFee;
        private System.Windows.Forms.Label lblCiscoLabFee;
        private System.Windows.Forms.Label lblBookletFee;
        private System.Windows.Forms.Label lblTotalOther;
        private System.Windows.Forms.TextBox txtTotalTuitionFee;
        private System.Windows.Forms.TextBox txtTotalMiscFee;
        private System.Windows.Forms.TextBox txtComLabFee;
        private System.Windows.Forms.TextBox txtBookletFee;
        private System.Windows.Forms.TextBox txtCiscoLabFee;
        private System.Windows.Forms.TextBox txtTotalOther;
        private System.Windows.Forms.Label lblTotalFee;
        private System.Windows.Forms.Label lblUnits;
        private System.Windows.Forms.TextBox txtUnits;
        private System.Windows.Forms.TextBox txtTotalFee;
    }
}

