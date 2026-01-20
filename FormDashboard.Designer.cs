namespace SchoolRecords
{
    partial class FormDashboard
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
            this.buttonAddStudent = new System.Windows.Forms.Button();
            this.buttonViewStudents = new System.Windows.Forms.Button();
            this.buttonViewCourses = new System.Windows.Forms.Button();
            this.buttonAddCourse = new System.Windows.Forms.Button();
            this.buttonPopulate = new System.Windows.Forms.Button();
            this.buttonEnrollStudent = new System.Windows.Forms.Button();
            this.buttonAddResults = new System.Windows.Forms.Button();
            this.buttonGetGrades = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.labelDashboard = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonAddStudent
            // 
            this.buttonAddStudent.BackColor = System.Drawing.Color.LemonChiffon;
            this.buttonAddStudent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonAddStudent.Location = new System.Drawing.Point(20, 108);
            this.buttonAddStudent.Margin = new System.Windows.Forms.Padding(20);
            this.buttonAddStudent.Name = "buttonAddStudent";
            this.buttonAddStudent.Size = new System.Drawing.Size(102, 48);
            this.buttonAddStudent.TabIndex = 0;
            this.buttonAddStudent.Text = "Add Student";
            this.buttonAddStudent.UseVisualStyleBackColor = false;
            this.buttonAddStudent.Click += new System.EventHandler(this.buttonAddStudent_Click);
            // 
            // buttonViewStudents
            // 
            this.buttonViewStudents.BackColor = System.Drawing.Color.LemonChiffon;
            this.buttonViewStudents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonViewStudents.Location = new System.Drawing.Point(162, 108);
            this.buttonViewStudents.Margin = new System.Windows.Forms.Padding(20);
            this.buttonViewStudents.Name = "buttonViewStudents";
            this.buttonViewStudents.Size = new System.Drawing.Size(103, 48);
            this.buttonViewStudents.TabIndex = 1;
            this.buttonViewStudents.Text = "View/Edit Students";
            this.buttonViewStudents.UseVisualStyleBackColor = false;
            this.buttonViewStudents.Click += new System.EventHandler(this.buttonViewStudents_Click);
            // 
            // buttonViewCourses
            // 
            this.buttonViewCourses.BackColor = System.Drawing.Color.PaleTurquoise;
            this.buttonViewCourses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonViewCourses.Location = new System.Drawing.Point(162, 196);
            this.buttonViewCourses.Margin = new System.Windows.Forms.Padding(20);
            this.buttonViewCourses.Name = "buttonViewCourses";
            this.buttonViewCourses.Size = new System.Drawing.Size(103, 48);
            this.buttonViewCourses.TabIndex = 1;
            this.buttonViewCourses.Text = "View/Edit Course";
            this.buttonViewCourses.UseVisualStyleBackColor = false;
            this.buttonViewCourses.Click += new System.EventHandler(this.buttonViewCourses_Click);
            // 
            // buttonAddCourse
            // 
            this.buttonAddCourse.BackColor = System.Drawing.Color.PaleTurquoise;
            this.buttonAddCourse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonAddCourse.Location = new System.Drawing.Point(20, 196);
            this.buttonAddCourse.Margin = new System.Windows.Forms.Padding(20);
            this.buttonAddCourse.Name = "buttonAddCourse";
            this.buttonAddCourse.Size = new System.Drawing.Size(102, 48);
            this.buttonAddCourse.TabIndex = 0;
            this.buttonAddCourse.Text = "Add Course";
            this.buttonAddCourse.UseVisualStyleBackColor = false;
            this.buttonAddCourse.Click += new System.EventHandler(this.buttonAddCourse_Click);
            // 
            // buttonPopulate
            // 
            this.buttonPopulate.BackColor = System.Drawing.Color.Red;
            this.buttonPopulate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonPopulate.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonPopulate.Location = new System.Drawing.Point(162, 372);
            this.buttonPopulate.Margin = new System.Windows.Forms.Padding(20);
            this.buttonPopulate.Name = "buttonPopulate";
            this.buttonPopulate.Size = new System.Drawing.Size(103, 49);
            this.buttonPopulate.TabIndex = 2;
            this.buttonPopulate.Text = "Populate Database";
            this.buttonPopulate.UseVisualStyleBackColor = false;
            this.buttonPopulate.Click += new System.EventHandler(this.buttonPopulate_Click);
            // 
            // buttonEnrollStudent
            // 
            this.buttonEnrollStudent.BackColor = System.Drawing.Color.Thistle;
            this.buttonEnrollStudent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonEnrollStudent.Location = new System.Drawing.Point(20, 284);
            this.buttonEnrollStudent.Margin = new System.Windows.Forms.Padding(20);
            this.buttonEnrollStudent.Name = "buttonEnrollStudent";
            this.buttonEnrollStudent.Size = new System.Drawing.Size(102, 48);
            this.buttonEnrollStudent.TabIndex = 3;
            this.buttonEnrollStudent.Text = "Entroll Studnet";
            this.buttonEnrollStudent.UseVisualStyleBackColor = false;
            this.buttonEnrollStudent.Click += new System.EventHandler(this.buttonEnrollStudent_Click);
            // 
            // buttonAddResults
            // 
            this.buttonAddResults.BackColor = System.Drawing.Color.Thistle;
            this.buttonAddResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonAddResults.Location = new System.Drawing.Point(162, 284);
            this.buttonAddResults.Margin = new System.Windows.Forms.Padding(20);
            this.buttonAddResults.Name = "buttonAddResults";
            this.buttonAddResults.Size = new System.Drawing.Size(103, 48);
            this.buttonAddResults.TabIndex = 3;
            this.buttonAddResults.Text = "Add Results";
            this.buttonAddResults.UseVisualStyleBackColor = false;
            this.buttonAddResults.Click += new System.EventHandler(this.buttonAddResults_Click);
            // 
            // buttonGetGrades
            // 
            this.buttonGetGrades.BackColor = System.Drawing.Color.Yellow;
            this.buttonGetGrades.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonGetGrades.Location = new System.Drawing.Point(20, 372);
            this.buttonGetGrades.Margin = new System.Windows.Forms.Padding(20);
            this.buttonGetGrades.Name = "buttonGetGrades";
            this.buttonGetGrades.Size = new System.Drawing.Size(102, 49);
            this.buttonGetGrades.TabIndex = 4;
            this.buttonGetGrades.Text = "Get Results";
            this.buttonGetGrades.UseVisualStyleBackColor = false;
            this.buttonGetGrades.Click += new System.EventHandler(this.buttonGetGrades_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.buttonAddStudent, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.buttonPopulate, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.buttonGetGrades, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.buttonViewStudents, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.buttonAddResults, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.buttonAddCourse, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.buttonEnrollStudent, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.buttonViewCourses, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.labelDashboard, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 5;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(285, 441);
            this.tableLayoutPanel1.TabIndex = 5;
            // 
            // labelDashboard
            // 
            this.labelDashboard.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.labelDashboard, 2);
            this.labelDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelDashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDashboard.Location = new System.Drawing.Point(3, 0);
            this.labelDashboard.Name = "labelDashboard";
            this.labelDashboard.Size = new System.Drawing.Size(279, 88);
            this.labelDashboard.TabIndex = 5;
            this.labelDashboard.Text = "Dashboard";
            this.labelDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(285, 441);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FormDashboard";
            this.Text = "Dashboard";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonAddStudent;
        private System.Windows.Forms.Button buttonViewStudents;
        private System.Windows.Forms.Button buttonViewCourses;
        private System.Windows.Forms.Button buttonAddCourse;
        private System.Windows.Forms.Button buttonPopulate;
        private System.Windows.Forms.Button buttonEnrollStudent;
        private System.Windows.Forms.Button buttonAddResults;
        private System.Windows.Forms.Button buttonGetGrades;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label labelDashboard;
    }
}