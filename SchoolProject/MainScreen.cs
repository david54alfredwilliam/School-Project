using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusnessLayer;

namespace HotelManagmentProject
{
    public partial class MainScreen : Form
    {
        public MainScreen()
        {
            InitializeComponent();
        }

        private void addStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddNewStudent F1 = new AddNewStudent();
            F1.Show();
        }

        private void listOfStudentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StudentsList F1 = new StudentsList();
            F1.Show();
        }

        private void deleteStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteStudent F1 = new DeleteStudent();
            F1.Show();
        }

        private void findStudentByIDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FindStudentByID F1 = new FindStudentByID();
            F1.Show();
        }

        private void findStudentByNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FindStudentByName F1 = new FindStudentByName();
            F1.Show();
        }

        private void addTeacherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddNewTeacher F1 = new AddNewTeacher();
            F1.Show();
        }

        private void findTeacherByIDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FindTeacherByID F1 = new FindTeacherByID();
            F1.Show();
        }

        private void findTeacherByNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FindTeacherByName F1 = new FindTeacherByName();
            F1.Show();
        }

        private void listOfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TeachersList F1 = new TeachersList();
            F1.Show();
        }

        private void deleteTeacherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteTeacher F1 = new DeleteTeacher();
            F1.Show();
        }

        private void updateStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateStudent F1 = new UpdateStudent();
            F1.Show();
        }

        private void classToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClassInfo F1 = new ClassInfo();
            F1.Show();
        }

        private void addNewGradeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddNewGrade F1 = new AddNewGrade();
            F1.Show();
        }

        private void updateGradeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateGrade F1 = new UpdateGrade();
            F1.Show();
        }
    }
}
