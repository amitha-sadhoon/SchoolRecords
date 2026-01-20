namespace SchoolRecords.Models
{
    partial class FormAddCourse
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
            this.buttonAddCourse = new System.Windows.Forms.Button();
            this.labelCourseName = new System.Windows.Forms.Label();
            this.textBoxCourseName = new System.Windows.Forms.TextBox();
            this.labelSemester = new System.Windows.Forms.Label();
            this.comboBoxSemester = new System.Windows.Forms.ComboBox();
            this.labelCredits = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonAddCourse
            // 
            this.buttonAddCourse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonAddCourse.Location = new System.Drawing.Point(145, 123);
            this.buttonAddCourse.Name = "buttonAddCourse";
            this.buttonAddCourse.Size = new System.Drawing.Size(136, 35);
            this.buttonAddCourse.TabIndex = 0;
            this.buttonAddCourse.Text = "Add Course";
            this.buttonAddCourse.UseVisualStyleBackColor = true;
            this.buttonAddCourse.Click += new System.EventHandler(this.buttonAddCourse_Click);
            // 
            // labelCourseName
            // 
            this.labelCourseName.AutoSize = true;
            this.labelCourseName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCourseName.Location = new System.Drawing.Point(3, 0);
            this.labelCourseName.Name = "labelCourseName";
            this.labelCourseName.Padding = new System.Windows.Forms.Padding(10);
            this.labelCourseName.Size = new System.Drawing.Size(136, 40);
            this.labelCourseName.TabIndex = 1;
            this.labelCourseName.Text = "Course Name";
            this.labelCourseName.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // textBoxCourseName
            // 
            this.textBoxCourseName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxCourseName.Location = new System.Drawing.Point(152, 10);
            this.textBoxCourseName.Margin = new System.Windows.Forms.Padding(10);
            this.textBoxCourseName.Name = "textBoxCourseName";
            this.textBoxCourseName.Size = new System.Drawing.Size(122, 20);
            this.textBoxCourseName.TabIndex = 2;
            // 
            // labelSemester
            // 
            this.labelSemester.AutoSize = true;
            this.labelSemester.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelSemester.Location = new System.Drawing.Point(3, 40);
            this.labelSemester.Name = "labelSemester";
            this.labelSemester.Padding = new System.Windows.Forms.Padding(10);
            this.labelSemester.Size = new System.Drawing.Size(136, 40);
            this.labelSemester.TabIndex = 1;
            this.labelSemester.Text = "Semester";
            this.labelSemester.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // comboBoxSemester
            // 
            this.comboBoxSemester.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxSemester.FormattingEnabled = true;
            this.comboBoxSemester.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6"});
            this.comboBoxSemester.Location = new System.Drawing.Point(152, 50);
            this.comboBoxSemester.Margin = new System.Windows.Forms.Padding(10);
            this.comboBoxSemester.Name = "comboBoxSemester";
            this.comboBoxSemester.Size = new System.Drawing.Size(122, 21);
            this.comboBoxSemester.TabIndex = 3;
            // 
            // labelCredits
            // 
            this.labelCredits.AutoSize = true;
            this.labelCredits.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCredits.Location = new System.Drawing.Point(3, 80);
            this.labelCredits.Name = "labelCredits";
            this.labelCredits.Padding = new System.Windows.Forms.Padding(10);
            this.labelCredits.Size = new System.Drawing.Size(136, 40);
            this.labelCredits.TabIndex = 1;
            this.labelCredits.Text = "Credits";
            this.labelCredits.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numericUpDown1.Location = new System.Drawing.Point(152, 90);
            this.numericUpDown1.Margin = new System.Windows.Forms.Padding(10);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(122, 20);
            this.numericUpDown1.TabIndex = 4;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.textBoxCourseName, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.buttonAddCourse, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.labelCredits, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.numericUpDown1, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelCourseName, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.comboBoxSemester, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.labelSemester, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(284, 161);
            this.tableLayoutPanel1.TabIndex = 5;
            // 
            // FormAddCourse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 161);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FormAddCourse";
            this.Text = "FormAddCourse";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonAddCourse;
        private System.Windows.Forms.Label labelCourseName;
        private System.Windows.Forms.TextBox textBoxCourseName;
        private System.Windows.Forms.Label labelSemester;
        private System.Windows.Forms.ComboBox comboBoxSemester;
        private System.Windows.Forms.Label labelCredits;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}