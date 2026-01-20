namespace SchoolRecords
{
    partial class FormAddResults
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
            this.comboBoxSemester = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.buttonUpdateMarks = new System.Windows.Forms.Button();
            this.comboBoxCourseId = new System.Windows.Forms.ComboBox();
            this.labelCourseId = new System.Windows.Forms.Label();
            this.comboBoxStudentId = new System.Windows.Forms.ComboBox();
            this.labelCourseInfo = new System.Windows.Forms.Label();
            this.labelStudentInfo = new System.Windows.Forms.Label();
            this.labelStudentId = new System.Windows.Forms.Label();
            this.numericUpDownMarks = new System.Windows.Forms.NumericUpDown();
            this.labelMarls = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMarks)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBoxSemester
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.comboBoxSemester, 2);
            this.comboBoxSemester.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxSemester.Enabled = false;
            this.comboBoxSemester.FormattingEnabled = true;
            this.comboBoxSemester.Location = new System.Drawing.Point(161, 65);
            this.comboBoxSemester.Margin = new System.Windows.Forms.Padding(15);
            this.comboBoxSemester.Name = "comboBoxSemester";
            this.comboBoxSemester.Size = new System.Drawing.Size(116, 21);
            this.comboBoxSemester.TabIndex = 16;
            this.comboBoxSemester.SelectedIndexChanged += new System.EventHandler(this.comboBoxSemester_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.label1, 2);
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 50);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(15);
            this.label1.Size = new System.Drawing.Size(140, 50);
            this.label1.TabIndex = 15;
            this.label1.Text = "Semester";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // buttonUpdateMarks
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.buttonUpdateMarks, 2);
            this.buttonUpdateMarks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonUpdateMarks.Enabled = false;
            this.buttonUpdateMarks.Location = new System.Drawing.Point(3, 514);
            this.buttonUpdateMarks.Name = "buttonUpdateMarks";
            this.buttonUpdateMarks.Size = new System.Drawing.Size(140, 44);
            this.buttonUpdateMarks.TabIndex = 14;
            this.buttonUpdateMarks.Text = "Update Marks";
            this.buttonUpdateMarks.UseVisualStyleBackColor = true;
            this.buttonUpdateMarks.Click += new System.EventHandler(this.buttonUpdateMarks_Click);
            // 
            // comboBoxCourseId
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.comboBoxCourseId, 2);
            this.comboBoxCourseId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxCourseId.Enabled = false;
            this.comboBoxCourseId.FormattingEnabled = true;
            this.comboBoxCourseId.Location = new System.Drawing.Point(161, 115);
            this.comboBoxCourseId.Margin = new System.Windows.Forms.Padding(15);
            this.comboBoxCourseId.Name = "comboBoxCourseId";
            this.comboBoxCourseId.Size = new System.Drawing.Size(116, 21);
            this.comboBoxCourseId.TabIndex = 13;
            this.comboBoxCourseId.SelectedIndexChanged += new System.EventHandler(this.comboBoxCourseId_SelectedIndexChanged);
            // 
            // labelCourseId
            // 
            this.labelCourseId.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.labelCourseId, 2);
            this.labelCourseId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCourseId.Location = new System.Drawing.Point(3, 100);
            this.labelCourseId.Name = "labelCourseId";
            this.labelCourseId.Padding = new System.Windows.Forms.Padding(15);
            this.labelCourseId.Size = new System.Drawing.Size(140, 50);
            this.labelCourseId.TabIndex = 12;
            this.labelCourseId.Text = "Course Id";
            this.labelCourseId.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // comboBoxStudentId
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.comboBoxStudentId, 2);
            this.comboBoxStudentId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxStudentId.FormattingEnabled = true;
            this.comboBoxStudentId.Location = new System.Drawing.Point(161, 15);
            this.comboBoxStudentId.Margin = new System.Windows.Forms.Padding(15);
            this.comboBoxStudentId.Name = "comboBoxStudentId";
            this.comboBoxStudentId.Size = new System.Drawing.Size(116, 21);
            this.comboBoxStudentId.TabIndex = 11;
            this.comboBoxStudentId.SelectedIndexChanged += new System.EventHandler(this.comboBoxStudentId_SelectedIndexChanged);
            // 
            // labelCourseInfo
            // 
            this.labelCourseInfo.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.labelCourseInfo, 6);
            this.labelCourseInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCourseInfo.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCourseInfo.Location = new System.Drawing.Point(441, 200);
            this.labelCourseInfo.Name = "labelCourseInfo";
            this.labelCourseInfo.Size = new System.Drawing.Size(440, 311);
            this.labelCourseInfo.TabIndex = 9;
            this.labelCourseInfo.Text = "Select a Course Id";
            this.labelCourseInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelStudentInfo
            // 
            this.labelStudentInfo.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.labelStudentInfo, 6);
            this.labelStudentInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStudentInfo.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStudentInfo.Location = new System.Drawing.Point(3, 200);
            this.labelStudentInfo.Name = "labelStudentInfo";
            this.labelStudentInfo.Size = new System.Drawing.Size(432, 311);
            this.labelStudentInfo.TabIndex = 10;
            this.labelStudentInfo.Text = "Select a Student Id";
            this.labelStudentInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelStudentId
            // 
            this.labelStudentId.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.labelStudentId, 2);
            this.labelStudentId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStudentId.Location = new System.Drawing.Point(3, 0);
            this.labelStudentId.Name = "labelStudentId";
            this.labelStudentId.Padding = new System.Windows.Forms.Padding(15);
            this.labelStudentId.Size = new System.Drawing.Size(140, 50);
            this.labelStudentId.TabIndex = 8;
            this.labelStudentId.Text = "Student Id";
            this.labelStudentId.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // numericUpDownMarks
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.numericUpDownMarks, 2);
            this.numericUpDownMarks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numericUpDownMarks.Enabled = false;
            this.numericUpDownMarks.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numericUpDownMarks.Location = new System.Drawing.Point(161, 165);
            this.numericUpDownMarks.Margin = new System.Windows.Forms.Padding(15);
            this.numericUpDownMarks.Name = "numericUpDownMarks";
            this.numericUpDownMarks.Size = new System.Drawing.Size(116, 20);
            this.numericUpDownMarks.TabIndex = 17;
            // 
            // labelMarls
            // 
            this.labelMarls.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.labelMarls, 2);
            this.labelMarls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelMarls.Location = new System.Drawing.Point(3, 150);
            this.labelMarls.Name = "labelMarls";
            this.labelMarls.Padding = new System.Windows.Forms.Padding(15);
            this.labelMarls.Size = new System.Drawing.Size(140, 50);
            this.labelMarls.TabIndex = 12;
            this.labelMarls.Text = "Marks";
            this.labelMarls.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 12;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.Controls.Add(this.labelStudentId, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.buttonUpdateMarks, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.numericUpDownMarks, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.labelCourseInfo, 6, 4);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.labelStudentInfo, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.comboBoxSemester, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.comboBoxCourseId, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelCourseId, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelMarls, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.comboBoxStudentId, 2, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(884, 561);
            this.tableLayoutPanel1.TabIndex = 18;
            // 
            // FormAddResults
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FormAddResults";
            this.Text = "FormAddResults";
            this.Load += new System.EventHandler(this.FormAddResults_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMarks)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxSemester;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonUpdateMarks;
        private System.Windows.Forms.ComboBox comboBoxCourseId;
        private System.Windows.Forms.Label labelCourseId;
        private System.Windows.Forms.ComboBox comboBoxStudentId;
        private System.Windows.Forms.Label labelCourseInfo;
        private System.Windows.Forms.Label labelStudentInfo;
        private System.Windows.Forms.Label labelStudentId;
        private System.Windows.Forms.NumericUpDown numericUpDownMarks;
        private System.Windows.Forms.Label labelMarls;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}