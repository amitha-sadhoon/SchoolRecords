using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using SchoolRecords.Properties;
using SchoolRecords.Models;

namespace SchoolRecords
{
    public partial class FormViewStudents : Form
    {
        public FormViewStudents()
        {
            InitializeComponent();
            dataGridViewStudents.CellEndEdit += dataGridViewStudents_CellEndEdit;
            dataGridViewStudents.CellEnter += dataGridViewStudents_CellEnter;
            dataGridViewStudents.UserDeletingRow += dataGridViewStudents_UserDeletingRow;

        }

        private void FormViewStudents_Load(object sender, EventArgs e)
        {
            textBoxSearch.Select();
            //load students from the database to the datagridview
            Student student = new Student();
            DataTable studentsTable = student.LoadStudents();
            dataGridViewStudents.DataSource = studentsTable;
        }



        //if StudentId is selected, read only the gridview
        private void dataGridViewStudents_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewStudents.Columns[e.ColumnIndex].Name == "StudentId")
            {
                dataGridViewStudents.ReadOnly = true;
            }
            else
            {
                dataGridViewStudents.ReadOnly = false;
            }
        }

        //update when datagridview is edited
        private void dataGridViewStudents_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            //get the student id and the column name
            int studentId = (int)dataGridViewStudents.Rows[e.RowIndex].Cells["StudentId"].Value;
            string columnName = dataGridViewStudents.Columns[e.ColumnIndex].Name;
            string newValue = dataGridViewStudents.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();

            //update the database
            Student student = new Student();
            DataTable studentsTable = student.UpdateStudent(studentId, columnName, newValue);
            dataGridViewStudents.DataSource = studentsTable;
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            //search the students table
            //wait untill the user stops typing


            Student student = new Student();
            DataTable studentsTable = student.SearchStudents(textBoxSearch.Text);
            dataGridViewStudents.DataSource = studentsTable;
        }

        private void dataGridViewStudents_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            //ask user to confirm delete
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete this student?", "Delete Student", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }

            //delete the student
            int studentId = (int)dataGridViewStudents.Rows[e.Row.Index].Cells["StudentId"].Value;
            Student student = new Student();
            int numberOfRowsAffected = student.DeleteStudent(studentId);
            if (numberOfRowsAffected > 0) {
                MessageBox.Show("Student deleted successfully");
            }
            else
            {
                MessageBox.Show("Student not deleted");
            }
            dataGridViewStudents.DataSource = student.LoadStudents();
        }
    }
}
