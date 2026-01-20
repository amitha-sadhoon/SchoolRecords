namespace SchoolRecords
{
    partial class FormViewResults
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
            this.comboBoxStudentId = new System.Windows.Forms.ComboBox();
            this.labelResults = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelStudentId
            // 
            this.labelStudentId.AutoSize = true;
            this.labelStudentId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStudentId.Location = new System.Drawing.Point(3, 0);
            this.labelStudentId.Name = "labelStudentId";
            this.labelStudentId.Padding = new System.Windows.Forms.Padding(15);
            this.labelStudentId.Size = new System.Drawing.Size(94, 50);
            this.labelStudentId.TabIndex = 0;
            this.labelStudentId.Text = "Studnet Id";
            this.labelStudentId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // comboBoxStudentId
            // 
            this.comboBoxStudentId.Dock = System.Windows.Forms.DockStyle.Left;
            this.comboBoxStudentId.FormattingEnabled = true;
            this.comboBoxStudentId.Location = new System.Drawing.Point(115, 15);
            this.comboBoxStudentId.Margin = new System.Windows.Forms.Padding(15);
            this.comboBoxStudentId.Name = "comboBoxStudentId";
            this.comboBoxStudentId.Size = new System.Drawing.Size(138, 21);
            this.comboBoxStudentId.TabIndex = 1;
            this.comboBoxStudentId.SelectedIndexChanged += new System.EventHandler(this.comboBoxStudentId_SelectedIndexChanged);
            // 
            // labelResults
            // 
            this.labelResults.AutoSize = true;
            this.tableLayoutPanel1.SetColumnSpan(this.labelResults, 2);
            this.labelResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelResults.Font = new System.Drawing.Font("Courier New", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelResults.Location = new System.Drawing.Point(3, 50);
            this.labelResults.Name = "labelResults";
            this.labelResults.Size = new System.Drawing.Size(794, 400);
            this.labelResults.TabIndex = 2;
            this.labelResults.Text = "Select a Student to Generate Grades";
            this.labelResults.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.labelResults, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.comboBoxStudentId, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelStudentId, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 450);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // FormViewResults
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FormViewResults";
            this.Text = "FormViewResults";
            this.Load += new System.EventHandler(this.FormViewResults_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelStudentId;
        private System.Windows.Forms.ComboBox comboBoxStudentId;
        private System.Windows.Forms.Label labelResults;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}