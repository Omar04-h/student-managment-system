using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        private Student[] students = new Student[100];
        private int studentCount = 0;
        private string filePath = "students.txt";

        public Form1()
        {
            InitializeComponent();
            LoadFromFile();  
        }
        private void btnOptions_Click(object sender, EventArgs e)
        {
            comboBox1.DroppedDown = true;
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string choice = comboBox1.SelectedItem.ToString();

            if (choice == "Add Student")
                AddStudent();
            else if (choice == "Delete Student")
                DeleteStudent();
            else if (choice == "Reset")
                ResetAllStudents();
            else if (choice == "Display All")
                DisplayAllStudents();
        }

        private void AddStudent()
        {
            try 
            {
                if (studentCount >= 100)
                {
                    MessageBox.Show("Maximum students reached (100)!");
                    return;
                }

                string id = Interaction.InputBox("Enter Student ID:", "Add Student", "");
                if (string.IsNullOrEmpty(id)) return;

                for (int i = 0; i < studentCount; i++)
                {
                    if (students[i].ID == id)
                    {
                        MessageBox.Show("ID already exists!", "Error");
                        return;
                    }
                }

                string name = Interaction.InputBox("Enter Name:", "Add Student", "");
                if (string.IsNullOrEmpty(name)) return;

                string ageInput = Interaction.InputBox("Enter Age:", "Add Student", "");
                if (string.IsNullOrEmpty(ageInput)) return;

                if (!int.TryParse(ageInput, out int age) || age <= 0 || age > 100)
                {
                    MessageBox.Show("Valid age (1-100) required!", "Error");
                    return;
                }

                string phone = Interaction.InputBox("Enter Phone:", "Add Student", "");
                if (string.IsNullOrEmpty(phone)) return;
                
                               string gradeInput = Interaction.InputBox("Enter Grade (A, B, C, D, F):", "Add Student", "");
                               if (!Enum.TryParse(gradeInput, true, out StudentGrade grade))
                               {
                                   MessageBox.Show("Invalid grade! Use A, B, C, D, F", "Error");
                                   return;
                               }

                               string deptInput = Interaction.InputBox("Enter Department (IS, IT, CS ,AI):", "Add Student", "");
                               if (!Enum.TryParse(deptInput, true, out Department dept))
                               {
                                   MessageBox.Show("Invalid department!", "Error");
                                   return;
                               }
                               
                students[studentCount] = new Student(id, name, age, phone, grade, dept);
                studentCount++;

                SaveToFile();  
                MessageBox.Show($"Student added successfully!\nTotal: {studentCount}", "Done");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error");
            }
        }

        private void DeleteStudent()
        {
            string idToDelete = Interaction.InputBox("Enter Student ID to delete:", "Delete Student", "");
            if (string.IsNullOrEmpty(idToDelete)) return;

            int index = -1;
            for (int i = 0; i < studentCount; i++)
            {
                if (students[i].ID == idToDelete)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                for (int i = index; i < studentCount - 1; i++)
                {
                    students[i] = students[i + 1];
                }
                studentCount--;
                SaveToFile();
                MessageBox.Show($"Student {idToDelete} deleted!\nRemaining: {studentCount}", "Done");
            }
            else
            {
                MessageBox.Show("Student not found!", "Error");
            }
        }

        private void ResetAllStudents()
        {
            if (MessageBox.Show("Delete ALL students?", "Reset", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                studentCount = 0;
                SaveToFile();
                MessageBox.Show("All students deleted!", "Done");
            }
        }

        private void DisplayAllStudents()
        {
            if (studentCount == 0)
            {
                MessageBox.Show("No students found!", "Display");
                return;
            }

            string message = "=== All Students ===\n\n";
            for (int i = 0; i < studentCount; i++)
            {
                message += students[i].GetInfo() + "\n\n";
            }
            MessageBox.Show(message, "Student List");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchId = txtSearchID.Text.Trim();
            if (string.IsNullOrEmpty(searchId))
            {
                MessageBox.Show("Enter ID to search", "Warning");
                return;
            }

            for (int i = 0; i < studentCount; i++)
            {
                if (students[i].ID == searchId)
                {
                    StudentDetailsForm detailsForm = new StudentDetailsForm(students[i]);
                    detailsForm.ShowDialog();
                    return;
                }
            }
            MessageBox.Show("Student not found!", "Search Result");
        }

        private void SaveToFile()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine(studentCount);
                    for (int i = 0; i < studentCount; i++)
                    {
                        writer.WriteLine(students[i].ToFileString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save error: {ex.Message}");
            }
        }

        private void LoadFromFile()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    using (StreamReader reader = new StreamReader(filePath))
                    {
                        studentCount = int.Parse(reader.ReadLine());
                        for (int i = 0; i < studentCount; i++)
                        {
                            string line = reader.ReadLine();
                            students[i] = Student.FromFileString(line);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Load error: {ex.Message}");
                studentCount = 0;
            }
        }
    }
}
