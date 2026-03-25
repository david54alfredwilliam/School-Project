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
    public partial class ClassInfo : Form
    {
        public ClassInfo()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (CBClassID.SelectedIndex != -1)
            {
                DataTable Students = Class.GetStudentsList(Convert.ToInt32(CBClassID.SelectedItem));
                DGVStudentsList.DataSource = Students;
                DataTable Subjects = Class.GetSubjectsList(Convert.ToInt32(CBClassID.SelectedItem));
                DGVSubjects.DataSource = Subjects;
            }
            else
            {
                MessageBox.Show("Class ID is requierd", "", MessageBoxButtons.OK);
            }
        }
    }
}
