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
using static LoginApp.Lib.Enums;

namespace LoginApp.Forms
{
    public partial class AdminMain : Form
    {
        private User user;
        private AdminViews adminView;

        public AdminMain(User user)
        {
            InitializeComponent();
            this.user = user;
        }
        Helper helper = new Helper();
        Factory factory = new Factory();
        private void AdminMain_Load(object sender, EventArgs e)
        {
            this.Text = $"Admin Main - Welcome {user.Name} {user.Surname}";
            helper.ReloadGrid(gv_Data, factory.GetStudentViews(), new List<int> { 0 }, true, true);
            adminView = AdminViews.Students;
        }

        private void AdminMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void btn_Users_Click(object sender, EventArgs e)
        {
            helper.ReloadGrid(gv_Data, factory.GetUserViews(), new List<int> { 0 }, true, true);
            adminView = AdminViews.Users;
        }
        private void GridReload<T>(List<T> dataSource) where T : class
        {
            try
            {
                helper.ReloadGrid(gv_Data, dataSource, new List<int> { 0 }, true, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while reloading the grid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void gv_Data_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var selectedRow = gv_Data.Rows[e.RowIndex].DataBoundItem;


            if (e.ColumnIndex == gv_Data.Columns["btnDelete"].Index)
            {
                switch (selectedRow)
                {
                    case UserView user:
                        {
                            DialogResult result = MessageBox.Show($"Are you sure you want to delete?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                            if (result == DialogResult.Yes)
                            {
                                Result<bool> deleteResult = factory.DeleteUser(user.UserName);
                                if (deleteResult.Data == true)
                                {
                                    GridReload(factory.GetUserViews());
                                }
                                else
                                {
                                    MessageBox.Show("Failed to delete lector.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            break;
                        }
                    case StudentView student:
                        {
                            DialogResult result = MessageBox.Show($"Are you sure you want to delete?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                            if (result == DialogResult.Yes)
                            {
                                Result<bool> deleteResult = factory.DeleteStudent(student.Id_Student);
                                if (deleteResult.Data == true)
                                {
                                    GridReload(factory.GetStudentViews());
                                }
                                else
                                {
                                    MessageBox.Show("Failed to delete student.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            break;
                        }
                }
            }
            else if (e.ColumnIndex == gv_Data.Columns["btnUpdate"].Index)
            {
                switch (selectedRow)
                {
                    case UserView user:
                        {
                            UserUpdate userUpdate = new UserUpdate(user);
                            userUpdate.FormClosed += (s, args) => GridReload(factory.GetUserViews());
                            userUpdate.ShowDialog();
                            break;
                        }
                    case StudentView student:
                        {
                            StudentUpdate studentUpdate = new StudentUpdate(student);
                            studentUpdate.FormClosed += (s, args) => GridReload(factory.GetStudentViews());
                            studentUpdate.ShowDialog();
                            break;
                        }
                }
            }
        }

    }
}
