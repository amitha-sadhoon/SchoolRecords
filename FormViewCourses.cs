using SchoolRecords.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SchoolRecords
{
    public partial class FormViewCourses : Form
    {
        public FormViewCourses()
        {
            InitializeComponent();
            this.dataGridViewCourses.UserDeletingRow += dataGridViewCourses_UserDeletingRow;
        }

        private void FormViewCourses_Load(object sender, EventArgs e)
        {
            //load courses
            Course course = new Course();
            DataTable coursesTable = course.LoadCourses();
            dataGridViewCourses.DataSource = coursesTable;
        }

        private void dataGridViewCourses_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewCourses.Columns[e.ColumnIndex].Name == "CourseId")
            {
                dataGridViewCourses.ReadOnly = true;
            }
            else
            {
                dataGridViewCourses.ReadOnly = false;
            }
        }

        private void dataGridViewCourses_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //get the course id and the column name
            int courseId = (int)dataGridViewCourses.Rows[e.RowIndex].Cells["CourseId"].Value;
            string columnName = dataGridViewCourses.Columns[e.ColumnIndex].Name;
            string newValue = dataGridViewCourses.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();

            //update the database
            Course course = new Course();
            DataTable coursesTable = course.UpdateCourse(courseId, columnName, newValue);
            dataGridViewCourses.DataSource = coursesTable;
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            //search for courses
            Course course = new Course();
            DataTable coursesTable = course.SearchCourses(textBoxSearch.Text);
            dataGridViewCourses.DataSource = coursesTable;
        }

        private void dataGridViewCourses_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            //ask user to confirm delete
            DialogResult result = MessageBox.Show("Are you sure you want to delete this course?", "Delete Course", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            Course course = new Course();
            int numberOfRowsAffected = 0;
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                //delete the course
                int courseId = (int)e.Row.Cells["CourseId"].Value;
                numberOfRowsAffected = course.DeleteCourse(courseId);
            }

            if (numberOfRowsAffected > 0)
            {
                MessageBox.Show("Course deleted successfully");
            }
            else
            {
                MessageBox.Show("Course not deleted");
            }

            DataTable coursesTable = course.LoadCourses();
            dataGridViewCourses.DataSource = coursesTable;
            return;
        }
    }
}
