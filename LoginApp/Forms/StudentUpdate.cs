using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LoginApp.Lib;
using LoginApp.Views;

namespace LoginApp.Forms
{
    public partial class StudentUpdate : Form
    {
        private StudentView studentView;
        public StudentUpdate(StudentView studentView)
        {
            this.studentView = studentView;
            InitializeComponent();
        }
        Factory factory = new Factory();
        private void StudentUpdate_Load(object sender, EventArgs e)
        {
            List<Course> courses = factory.GetCourses();
            cb_Course.DataSource = courses;
            cb_Course.DisplayMember = "Name";
            cb_Course.ValueMember = "Id_Course";

            cb_Gender.DataSource = Enum.GetValues(typeof(Enums.Gender));
            cb_Course.SelectedItem = courses.FirstOrDefault(c => c.Name == studentView.CourseName);

            txt_Name.Text = studentView.Name;
            txt_Surname.Text = studentView.Surname;
            cb_Gender.SelectedItem = studentView.Gender == "M" ? Enums.Gender.Male : Enums.Gender.Female;
            dp_BirthYear.Value = studentView.BirthYear ?? DateTime.Now;
            np_Scholarship.Value = studentView.Scholarship ?? 0;

        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            Student student = new Student
            {
                Id_Student = studentView.Id_Student,
                Name = txt_Name.Text,
                Surname = txt_Surname.Text,
                Gender = cb_Gender.SelectedItem.ToString() == "Male" ? "M" : "F",
                BirthYear = dp_BirthYear.Value,
                Scholarship = np_Scholarship.Value,
                Id_Course = (long)cb_Course.SelectedValue
            };
            Result<bool> result = factory.UpdateStudent(student);
            if (result.Data)
            {
                this.Close();
            }
            else
            {
                lb_Error.Text = result.ErrorMessage;
            }
        }
    }
}
