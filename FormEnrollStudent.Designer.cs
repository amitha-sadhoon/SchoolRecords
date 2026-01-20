namespace SchoolRecords
{
    partial class FormEnrollStudent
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
            this.labelStudentId = new System.Windows.Forms.Label();
            this.labelStudentInfo = new System.Windows.Forms.Label();
            this.comboBoxStudentId = new System.Windows.Forms.ComboBox();
            this.comboBoxCourseId = new System.Windows.Forms.ComboBox();
            this.labelCourseId = new System.Windows.Forms.Label();
            this.labelCourseInfo = new System.Windows.Forms.Label();
            this.buttonEnroll = new System.Windows.Forms.Button();
            this.comboBoxSemester = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelStudentId
            // 
            this.labelStudentId.AutoSize = true;
            this.labelStudentId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStudentId.Location = new System.Drawing.Point(3, 0);
            this.labelStudentId.Name = "labelStudentId";
            this.labelStudentId.Size = new System.Drawing.Size(433, 47);
            this.labelStudentId.TabIndex = 0;
            this.labelStudentId.Text = "Student Id";
            this.labelStudentId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelStudentInfo
            // 
            this.labelStudentInfo.AutoSize = true;
            this.labelStudentInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStudentInfo.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStudentInfo.Location = new System.Drawing.Point(3, 150);
            this.labelStudentInfo.Name = "labelStudentInfo";
            this.tableLayoutPanel1.SetRowSpan(this.labelStudentInfo, 2);
            this.labelStudentInfo.Size = new System.Drawing.Size(436, 350);
            this.labelStudentInfo.TabIndex = 1;
            this.labelStudentInfo.Text = "Select A Student Id";
            this.labelStudentInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // comboBoxStudentId
            // 
            this.comboBoxStudentId.FormattingEnabled = true;
            this.comboBoxStudentId.Location = new System.Drawing.Point(454, 15);
            this.comboBoxStudentId.Margin = new System.Windows.Forms.Padding(15);
            this.comboBoxStudentId.Name = "comboBoxStudentId";
            this.comboBoxStudentId.Size = new System.Drawing.Size(121, 21);
            this.comboBoxStudentId.TabIndex = 2;
            this.comboBoxStudentId.SelectedIndexChanged += new System.EventHandler(this.comboBoxStudentId_SelectedIndexChanged);
            // 
            // comboBoxCourseId
            // 
            this.comboBoxCourseId.Enabled = false;
            this.comboBoxCourseId.FormattingEnabled = true;
            this.comboBoxCourseId.Location = new System.Drawing.Point(454, 109);
            this.comboBoxCourseId.Margin = new System.Windows.Forms.Padding(15);
            this.comboBoxCourseId.Name = "comboBoxCourseId";
            this.comboBoxCourseId.Size = new System.Drawing.Size(121, 21);
            this.comboBoxCourseId.TabIndex = 4;
            this.comboBoxCourseId.SelectedIndexChanged += new System.EventHandler(this.comboBoxCourseId_SelectedIndexChanged);
            // 
            // labelCourseId
            // 
            this.labelCourseId.AutoSize = true;
            this.labelCourseId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCourseId.Location = new System.Drawing.Point(3, 94);
            this.labelCourseId.Name = "labelCourseId";
            this.labelCourseId.Size = new System.Drawing.Size(433, 50);
            this.labelCourseId.TabIndex = 3;
            this.labelCourseId.Text = "Course Id";
            this.labelCourseId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelCourseInfo
            // 
            this.labelCourseInfo.AutoSize = true;
            this.labelCourseInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCourseInfo.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCourseInfo.Location = new System.Drawing.Point(445, 150);
            this.labelCourseInfo.Name = "labelCourseInfo";
            this.tableLayoutPanel1.SetRowSpan(this.labelCourseInfo, 2);
            this.labelCourseInfo.Size = new System.Drawing.Size(436, 350);
            this.labelCourseInfo.TabIndex = 1;
            this.labelCourseInfo.Text = "Select A Course";
            this.labelCourseInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonEnroll
            // 
            this.buttonEnroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonEnroll.Enabled = false;
            this.buttonEnroll.Location = new System.Drawing.Point(445, 503);
            this.buttonEnroll.Name = "buttonEnroll";
            this.buttonEnroll.Size = new System.Drawing.Size(436, 55);
            this.buttonEnroll.TabIndex = 5;
            this.buttonEnroll.Text = "Enroll";
            this.buttonEnroll.UseVisualStyleBackColor = true;
            this.buttonEnroll.Click += new System.EventHandler(this.buttonEnroll_Click);
            // 
            // comboBoxSemester
            // 
            this.comboBoxSemester.FormattingEnabled = true;
            this.comboBoxSemester.Location = new System.Drawing.Point(454, 62);
            this.comboBoxSemester.Margin = new System.Windows.Forms.Padding(15);
            this.comboBoxSemester.Name = "comboBoxSemester";
            this.comboBoxSemester.Size = new System.Drawing.Size(121, 21);
            this.comboBoxSemester.TabIndex = 7;
            this.comboBoxSemester.SelectedIndexChanged += new System.EventHandler(this.comboBoxSemester_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(433, 47);
            this.label1.TabIndex = 6;
            this.label1.Text = "Semester";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelCourseInfo, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.labelStudentInfo, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.buttonEnroll, 1, 5);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(884, 561);
            this.tableLayoutPanel1.TabIndex = 8;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel1.SetColumnSpan(this.tableLayoutPanel2, 2);
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.comboBoxSemester, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.comboBoxCourseId, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.labelStudentId, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.labelCourseId, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.comboBoxStudentId, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel1.SetRowSpan(this.tableLayoutPanel2, 3);
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(878, 144);
            this.tableLayoutPanel2.TabIndex = 9;
            // 
            // FormEnrollStudent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FormEnrollStudent";
            this.Text = "FormEnrollStudent";
            this.Load += new System.EventHandler(this.FormEnrollStudent_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelStudentId;
        private System.Windows.Forms.Label labelStudentInfo;
        private System.Windows.Forms.ComboBox comboBoxStudentId;
        private System.Windows.Forms.ComboBox comboBoxCourseId;
        private System.Windows.Forms.Label labelCourseId;
        private System.Windows.Forms.Label labelCourseInfo;
        private System.Windows.Forms.Button buttonEnroll;
        private System.Windows.Forms.ComboBox comboBoxSemester;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
    }
}