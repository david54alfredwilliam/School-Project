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
    public partial class StudentsList : Form
    {
        public StudentsList()
        {
            InitializeComponent();
        }

        private void StudentsList_Load(object sender, EventArgs e)
        {
            DataTable dt = Student.GellAllStudents();
            DGVStudentsList.DataSource = dt;
        }
    }
}
