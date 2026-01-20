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
    public partial class FormEnrollStudent : Form
    {
        public FormEnrollStudent()
        {
            InitializeComponent();
        }

        private void FormEnrollStudent_Load(object sender, EventArgs e)
        {
            //add student ids to comboBox
            Student student = new Student();
            List<int> studentIds = student.GetStudentIds();
            foreach (int studentId in studentIds)
            {
                comboBoxStudentId.Items.Add(studentId);
            }

            //add course ids to comboBox
            Course course = new Course();
            List<int> courseIds = course.GetCourseIds(null);
            foreach (int courseId in courseIds)
            {
                comboBoxCourseId.Items.Add(courseId);
            }

            List<int>  semesters = course.GetSemesters();
            foreach (int semester in semesters)
            {
                comboBoxSemester.Items.Add(semester);
            }
        }

        //when selected student id changes, load student info
        private void comboBoxStudentId_SelectedIndexChanged(object sender, EventArgs e)
        {
    
            Student student = new Student();
            student.LoadStudentInfo((int)comboBoxStudentId.SelectedItem);

            // display student info separated by new lines
            labelStudentInfo.Text =
                $"+-----------------------------------------------------+\n" +
                $"| {"Student ID:",-20} {student.StudentId,-30} |\n" +
                $"|-----------------------------------------------------|\n" +
                $"| {"First Name:",-20} {student.FirstName,-30} |\n" +
                $"|-----------------------------------------------------|\n" +
                $"| {"Middle Name:",-20} {student.MiddleName,-30} |\n" +
                $"|-----------------------------------------------------|\n" +
                $"| {"Last Name:",-20} {student.LastName,-30} |\n" +
                $"|-----------------------------------------------------|\n" +
                $"| {"Date of Birth:",-20} {student.DateOfBirth.ToShortDateString(),-30} |\n" +
                $"|-----------------------------------------------------|\n" +
                $"| {"Email:",-20} {student.Email,-30} |\n" +
                $"|-----------------------------------------------------|\n" +
                $"| {"Phone Number:",-20} {student.PhoneNumber,-30} |\n" +
                $"|-----------------------------------------------------|\n" +
                $"| {"Home Address:",-20} {student.HomeAddress,-30} |\n" +
                $"|-----------------------------------------------------|\n" +
                $"| {"Status in Canada:",-20} {student.StatusInCanada,-30} |\n" +
                $"+-----------------------------------------------------+";


        }

        //when selected course id changes, load course info
        private void comboBoxCourseId_SelectedIndexChanged(object sender, EventArgs e)
        {
            Course course = new Course();
            course.LoadCourseInfo((int)comboBoxCourseId.SelectedItem);

            // display course info separated by new lines
            labelCourseInfo.Text =
               $"+-----------------------------------------------------+\n" +
               $"| {"Course ID:",-20} {course.CourseID,-30} |\n" +
               $"|-----------------------------------------------------|\n" +
               $"| {"Course Name:",-20} {course.CourseName,-30} |\n" +
               $"|-----------------------------------------------------|\n" +
               $"| {"Semester:",-20} {course.Semester,-30} |\n" +
               $"|-----------------------------------------------------|\n" +
               $"| {"Credits:",-20} {course.Credits,-30} |\n" +
               $"+-----------------------------------------------------+";

            buttonEnroll.Enabled = true;
        }


        private void comboBoxSemester_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBoxCourseId.Items.Clear();
            comboBoxCourseId.Text = "";
            labelCourseInfo.Text = "Select A Course";
            buttonEnroll.Enabled = false;

            Course course = new Course();
            List<int> courseIds = course.GetCourseIds((int)comboBoxSemester.SelectedItem);
            foreach (int courseId in courseIds)
            {
                comboBoxCourseId.Items.Add(courseId);
            }
            comboBoxCourseId.Enabled = true;
        }


        private void buttonEnroll_Click(object sender, EventArgs e)
        {
            //enroll student in course
            Enrollment enrollment = new Enrollment();
            enrollment.StudentId = (int)comboBoxStudentId.SelectedItem;
            enrollment.CourseId = (int)comboBoxCourseId.SelectedItem;
            enrollment.EnrollStudent((int)comboBoxStudentId.SelectedItem, (int)comboBoxCourseId.SelectedItem, (int)comboBoxSemester.SelectedItem, null);
            MessageBox.Show("Student enrolled in course");

        }
    }
}
