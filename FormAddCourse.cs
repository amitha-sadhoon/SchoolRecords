using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SchoolRecords.Models
{
    public partial class FormAddCourse : Form
    {
        public FormAddCourse()
        {
            InitializeComponent();
        }

        private void buttonAddCourse_Click(object sender, EventArgs e)
        {
            string courseName = textBoxCourseName.Text;
            int semester = comboBoxSemester.SelectedIndex + 1;
            int credits = (int)numericUpDown1.Value;

            Course course = new Course();
            int numberOfRowsAffected = course.AddCourse(courseName, semester, credits);

            if (numberOfRowsAffected > 0)
            {
                MessageBox.Show("Course added successfully");
            }
            else
            {
                MessageBox.Show("Course not added");
            }
        }
    }
}
