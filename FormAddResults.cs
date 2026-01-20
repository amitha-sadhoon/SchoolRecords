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
    public partial class FormAddResults : Form
    {
        public FormAddResults()
        {
            InitializeComponent();
        }

        private void FormAddResults_Load(object sender, EventArgs e)
        {
            //load all student ids from enrollment to comboBox
            Enrollment enrollment = new Enrollment();   
            List<int> studentIds = enrollment.GetStudnetIds();
            studentIds.Sort();

            studentIds.ForEach(studentId => {
                comboBoxStudentId.Items.Add(studentId);
            });

        }

        private void comboBoxStudentId_SelectedIndexChanged(object sender, EventArgs e)
            
        {
            comboBoxCourseId.Enabled = false;
            comboBoxSemester.Items.Clear();

            comboBoxSemester.Enabled = false;
            comboBoxCourseId.Items.Clear();

            numericUpDownMarks.Enabled = false;
            buttonUpdateMarks.Enabled = false;

            Enrollment enrollment = new Enrollment();   
            List<int> semesters = enrollment.GetSemesters((int)comboBoxStudentId.SelectedItem);
            semesters.Sort();

            semesters.ForEach(semester => {
                comboBoxSemester.Items.Add(semester);
            });
            comboBoxSemester.Enabled = true;
            comboBoxSemester.Text = "";

            // display student info separated by new lines
            Student student = new Student();
            student.LoadStudentInfo((int)comboBoxStudentId.SelectedItem);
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
                $"+-----------------------------------------------------+";

        }

        private void comboBoxSemester_SelectedIndexChanged(object sender, EventArgs e)
        {
            numericUpDownMarks.Enabled = false;
            buttonUpdateMarks.Enabled = false;

            comboBoxCourseId.Items.Clear();
            //load all course ids from enrollment to comboBox
            Enrollment enrollment = new Enrollment();   
            List<int> courseIds = enrollment.GetCourseIds((int)comboBoxStudentId.SelectedItem, (int)comboBoxSemester.SelectedItem);
            courseIds.Sort();

            courseIds.ForEach(courseId => {
                comboBoxCourseId.Items.Add(courseId);
            });
            comboBoxCourseId.Enabled = true;

    
        }

        private void comboBoxCourseId_SelectedIndexChanged(object sender, EventArgs e)
        {

            // display course info separated by new lines
            Course course = new Course();
            course.LoadCourseInfo((int)comboBoxCourseId.SelectedItem);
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

            numericUpDownMarks.Enabled = true;
            buttonUpdateMarks.Enabled = true;
        }

        private void buttonUpdateMarks_Click(object sender, EventArgs e)
        {
            //update marks
            Enrollment enrollment = new Enrollment();
            enrollment.UpdateMarks((int)comboBoxStudentId.SelectedItem, (int)comboBoxCourseId.SelectedItem, (int)numericUpDownMarks.Value);
            
            //msgbox
            MessageBox.Show("Marks Updated", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
