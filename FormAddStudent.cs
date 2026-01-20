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

namespace SchoolRecords
{
    public partial class FormAddStudent : Form
    {
        public FormAddStudent()
        {
            InitializeComponent();
        }

        private void FormAddStudent_Load(object sender, EventArgs e)
        {

        }

        private void buttonAddStudentConfirm_Click(object sender, EventArgs e)
        {
            //add student details to the database
            Student student = new Student();
            student.FirstName = textBoxFirstName.Text;
            student.MiddleName = textBoxMiddleName.Text;
            student.LastName = textBoxLastName.Text;
            student.DateOfBirth = dateTimePickerDateOfBirth.Value;
            student.Email = textBoxEmail.Text;
            student.PhoneNumber = textBoxPhoneNumber.Text;
            student.HomeAddress = textBoxHomeAddress.Text;
            student.StatusInCanada = comboBoxStatusInCanada.Text == "Citizen" ? Student.StatusInCanadaEnum.Citizen :
                comboBoxStatusInCanada.Text == "Permanent Resident" ? Student.StatusInCanadaEnum.PermanentResident :
                comboBoxStatusInCanada.Text == "Work Permit" ? Student.StatusInCanadaEnum.WorkPermit :
                Student.StatusInCanadaEnum.StudyPermit;

            AddStudentToDatabase(student);

        }

        // add student to the sql database by making a connection to the database
        private void AddStudentToDatabase(Student student)
        {
            string connectionString = SchoolRecords.Properties.Settings.Default.SchoolDatabaseConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"INSERT INTO Students (FirstName, MiddleName, LastName, DateOfBirth, Email, PhoneNumber, HomeAddress, StatusInCanada)
                                 VALUES (@FirstName, @MiddleName, @LastName, @DateOfBirth, @Email, @PhoneNumber, @HomeAddress, @StatusInCanada);";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FirstName", student.FirstName);
                    command.Parameters.AddWithValue("@MiddleName", student.MiddleName);
                    command.Parameters.AddWithValue("@LastName", student.LastName);
                    command.Parameters.AddWithValue("@DateOfBirth", student.DateOfBirth);
                    command.Parameters.AddWithValue("@Email", student.Email);
                    command.Parameters.AddWithValue("@PhoneNumber", student.PhoneNumber);
                    command.Parameters.AddWithValue("@HomeAddress", student.HomeAddress);
                    command.Parameters.AddWithValue("@StatusInCanada", student.StatusInCanada.ToString());

                    //display data to confirm data before running command. if no return to form else run command
                    DialogResult dialogResult =
                    MessageBox.Show("First Name: " + student.FirstName + "\n" +
                                    "Middle Name: " + student.MiddleName + "\n" +
                                    "Last Name: " + student.LastName + "\n" +
                                    "Date of Birth: " + student.DateOfBirth + "\n" +
                                    "Email: " + student.Email + "\n" +
                                    "Phone Number: " + student.PhoneNumber + "\n" +
                                    "Home Address: " + student.HomeAddress + "\n" +
                                    "Status in Canada: " + student.StatusInCanada.ToString(), "Confirm New Student Data" , MessageBoxButtons.YesNo);

                    if (dialogResult == DialogResult.No)
                    {
                        return;
                    }   

                    //run command and log output
                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0) {
                        MessageBox.Show("Student added successfully");
                    }
                    else {
                        MessageBox.Show("Student not added");
                    }
                }
            }
        }

    }
}
