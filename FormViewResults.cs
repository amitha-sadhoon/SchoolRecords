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
    public partial class FormViewResults : Form
    {
        public FormViewResults()
        {
            InitializeComponent();
        }

        private void FormViewResults_Load(object sender, EventArgs e)
        {
            comboBoxStudentId.Items.Clear();
            Student student = new Student();
            List<int> ints = student.GetStudentIds();
            foreach (int studentId in ints)
            {
                comboBoxStudentId.Items.Add(studentId);
            }

        }

        private void comboBoxStudentId_SelectedIndexChanged(object sender, EventArgs e)
        {
            //display the grades of a student in a label

            Student student = Student.GetStudent((int)comboBoxStudentId.SelectedItem);
            student.CalculateGrades();

            labelResults.Text =
                    $"+-----------------------------------------------------------------+\n" +
                    $"| {"Student ID:",-25} {student.StudentId,-37} |\n" +
                    $"|-----------------------------------------------------------------|\n" +
                    $"| {"First Name:",-25} {student.FirstName,-37} |\n" +
                    $"|-----------------------------------------------------------------|\n" +
                    $"| {"Middle Name:",-25} {student.MiddleName,-37} |\n" +
                    $"|-----------------------------------------------------------------|\n" +
                    $"| {"Last Name:",-25} {student.LastName,-37} |\n" +
                    $"|-----------------------------------------------------------------|\n" +
                    $"| {"Date of Birth:",-25} {student.DateOfBirth.ToShortDateString(),-37} |\n" +
                    $"|-----------------------------------------------------------------|\n" +
                    $"| {"Email:",-25} {student.Email,-37} |\n" +
                    $"|-----------------------------------------------------------------|\n" +
                    $"| {"Phone Number:",-25} {student.PhoneNumber,-37} |\n" +
                    $"|-----------------------------------------------------------------|\n" +
                    $"| {"Total Marks:",-25} {student.Total,-37} |\n" +
                    $"|-----------------------------------------------------------------|\n" +
                    $"| {"Credits:",-25} {student.TotalCredits,-37} |\n" +
                    $"|-----------------------------------------------------------------|\n" +
                    $"| {"Overall Average:",-25} {Math.Round(student.Average, 2),-37} |\n" +
                    $"+-----------------------------------------------------------------+\n";

        }
    }
}
