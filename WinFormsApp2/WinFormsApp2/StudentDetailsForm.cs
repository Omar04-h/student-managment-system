using System;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class StudentDetailsForm : Form
    {
        private Student studentToShow;

        public StudentDetailsForm(Student student)
        {
            InitializeComponent();
            studentToShow = student;
        }

        private void StudentDetailsForm_Load(object sender, EventArgs e)
        {
            if (studentToShow != null)
            {
                lblID.Text = studentToShow.ID;
                lblName.Text = studentToShow.Name;
                lblAge.Text = studentToShow.Age.ToString();
                lblPhone.Text = studentToShow.Phone;
                lblGrade.Text = studentToShow.Grade.ToString();
                lblDepartment.Text = studentToShow.Dept.ToString();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
    }
}