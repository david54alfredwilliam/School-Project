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
    public partial class TeachersList : Form
    {
        public TeachersList()
        {
            InitializeComponent();
        }

        private void TeachersList_Load(object sender, EventArgs e)
        {
            DataTable dt = Teacher.GetAllTeachers();
            DGVTeachersList.DataSource = dt;
        }
    }
}
