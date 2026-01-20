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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();

            textBoxUsername.KeyDown += TextBox_KeyDown;
            textBoxPassword.KeyDown += TextBox_KeyDown;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateTablesIfNotExist();
        }

        private void CreateTablesIfNotExist()
        {
            string connectionString = SchoolRecords.Properties.Settings.Default.SchoolDatabaseConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string[] tableCreationQueries = new string[]
                {
            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
              BEGIN
                  CREATE TABLE Users (
                      UserId INT PRIMARY KEY IDENTITY(1,1),
                      Username NVARCHAR(50) NOT NULL,
                      PasswordHash NVARCHAR(255) NOT NULL,
                      Role NVARCHAR(50) NOT NULL CHECK (Role IN ('Admin', 'Standard', 'Guest'))
                  );

                  INSERT INTO Users (Username, PasswordHash, Role)
                  VALUES ('admin', HASHBYTES('SHA2_256', '12345'), 'Admin');
              END",

            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Students' AND xtype='U')
              CREATE TABLE Students (
                  StudentId INT PRIMARY KEY IDENTITY(1,1),
                  FirstName NVARCHAR(50) NOT NULL,
                  MiddleName NVARCHAR(50),
                  LastName NVARCHAR(50) NOT NULL,
                  DateOfBirth DATE,
                  Email NVARCHAR(100),
                  StatusInCanada NVARCHAR(50) CHECK (StatusInCanada IN ('WorkPermit', 'StudyPermit', 'PermanentResident', 'Citizen')),
                  HomeAddress NVARCHAR(MAX),
                  PhoneNumber NVARCHAR(20)
              )",

            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Courses' AND xtype='U')
              CREATE TABLE Courses (
                  CourseId INT PRIMARY KEY IDENTITY(1,1),
                  CourseName NVARCHAR(100) NOT NULL,
                  Semester INT NOT NULL,
                  Credits INT NOT NULL
              )",

            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Enrollments' AND xtype='U')
              CREATE TABLE Enrollments (
                  EnrollmentId INT PRIMARY KEY IDENTITY(1,1),
                  StudentId INT FOREIGN KEY REFERENCES Students(StudentId) ON DELETE CASCADE,
                  CourseId INT FOREIGN KEY REFERENCES Courses(CourseId) ON DELETE CASCADE,
                  Semester NVARCHAR(20),
                  Marks DECIMAL(5,2),
                  EnrollmentDate DATE NOT NULL
              )",

            @"IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Grades' AND xtype='U')
              CREATE TABLE Grades (
                  GradeId INT PRIMARY KEY IDENTITY(1,1),
                  EnrollmentId INT FOREIGN KEY REFERENCES Enrollments(EnrollmentId) ON DELETE CASCADE,
                  Grade NVARCHAR(2)
              )"
                };

                foreach (string query in tableCreationQueries)
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
                textBoxUsername.Focus();
                textBoxUsername.Select();
            }
        }


        private void TextBox_KeyDown(object sender, KeyEventArgs e)
        {
            // Check if the Enter key was pressed
            if (e.KeyCode == Keys.Enter)
            {
                // Trigger the login button click event
                buttonLogin.PerformClick();
            }
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string username = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text.Trim();

            string connectionString = SchoolRecords.Properties.Settings.Default.SchoolDatabaseConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Use HASHBYTES in the SQL query for the password
                string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND PasswordHash = HASHBYTES('SHA2_256',  CAST(@Password AS VARCHAR(256)))";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);

                    LogQuery(command);

                    int userCount = (int)command.ExecuteScalar();
                    if (userCount > 0)
                    {
                        FormDashboard formDashboard = new FormDashboard();
            
                        this.Hide();
                        formDashboard.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password.");
                    }
                }
            }
        }

        private void LogQuery(SqlCommand command)
        {
            // Build the parameterized query string
            var queryString = command.CommandText;

            foreach (SqlParameter parameter in command.Parameters)
            {
                // Replace parameter name with its value (for logging purposes)
                queryString = queryString.Replace(parameter.ParameterName, parameter.Value.ToString());
            }

            // Log the query with parameters
            Console.WriteLine("Executing Query: " + queryString);
        }

    }
}