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
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();
            this.FormClosed += FormDashboard_FormClosed;
        }

        private void FormDashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();

        }

        private void buttonAddStudent_Click(object sender, EventArgs e)
        {
            //load the form to add student if not already loaded
            // Check if AddStudent form is already open
            foreach (Form form in Application.OpenForms)
            {
                if (form is FormAddStudent)
                {
                    form.BringToFront(); // Bring existing form to the front
                    return;
                }
            }

            FormAddStudent formAddStudent = new FormAddStudent();
            formAddStudent.Show();
        }

        private void buttonViewStudents_Click(object sender, EventArgs e)
        {
            // Check if ViewStudents form is already open
            foreach (Form form in Application.OpenForms)
            {
                if (form is FormViewStudents)
                {
                    form.BringToFront(); // Bring existing form to the front
                    return;
                }
            }

            FormViewStudents formViewStudents = new FormViewStudents();
            formViewStudents.Show();

        }

        private void buttonViewCourses_Click(object sender, EventArgs e)
        {
            // Check if ViewCourses form is already open
            foreach (Form form in Application.OpenForms)
            {
                if (form is FormViewCourses)
                {
                    form.BringToFront(); // Bring existing form to the front
                    return;
                }
            }

            FormViewCourses formViewCourses = new FormViewCourses();
            formViewCourses.Show();
        }

        private void buttonAddCourse_Click(object sender, EventArgs e)
        {
            // Check if AddCourse form is already open
            foreach (Form form in Application.OpenForms)
            {
                if (form is FormAddCourse)
                {
                    form.BringToFront(); // Bring existing form to the front
                    return;
                }
            }

            FormAddCourse formAddCourse = new FormAddCourse();
            formAddCourse.Show();
        }

        private void buttonPopulate_Click(object sender, EventArgs e)
        {
            //confirm deletion of existing data on the databse before populating
            DialogResult result = MessageBox.Show("Are you sure you want to populate the database? \nThis will delete all the data!\nOperation Cannot be undone!", "Populate Database", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
            if (result == DialogResult.No)
            {
                return;
            }

            this.Enabled = false;

            Populate populate = new Populate();
            bool doneStudent = populate.PopulateStudentsTable();
            bool doneCourse = populate.PopulateCoursesTable();
            bool doneEnrollment = populate.PopulateEnrollmentsTable();

            if (doneStudent && doneCourse && doneEnrollment)
            {
                MessageBox.Show("Database populated successfully");
            }
            else
            {
                MessageBox.Show("Database not populated");
            }

            this.Enabled = true;
        }

        private void buttonEnrollStudent_Click(object sender, EventArgs e)
        {
            // Check if EnrollStudent form is already open
            foreach (Form form in Application.OpenForms)
            {
                if (form is FormEnrollStudent)
                {
                    form.BringToFront(); // Bring existing form to the front
                    return;
                }
            }

            FormEnrollStudent formEnrollStudent = new FormEnrollStudent();
            formEnrollStudent.Show();
        }

        private void buttonAddResults_Click(object sender, EventArgs e)
        {
            // Check if AddResults form is already open
            foreach (Form form in Application.OpenForms)
            {
                if (form is FormAddResults)
                {
                    form.BringToFront(); // Bring existing form to the front
                    return;
                }
            }

            FormAddResults formAddResults = new FormAddResults();
            formAddResults.Show();
        }

        private void buttonGetGrades_Click(object sender, EventArgs e)
        {
            // Check if FormViewResult form is already open
            foreach (Form form in Application.OpenForms)
            {
                if (form is FormViewResults)
                {
                    form.BringToFront(); // Bring existing form to the front
                    return;
                }
            }


            FormViewResults formViewResults = new FormViewResults();
            formViewResults.Show();

        }
    }
}
