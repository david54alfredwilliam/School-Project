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
    public partial class FindStudentByID : Form
    {
        public FindStudentByID()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtStudentID.Text != "")
            {
                if(Student.IsStudentExist(Convert.ToInt32(txtStudentID.Text)))
                {
                    DataTable dt = Student.GetStudentInfo(Convert.ToInt32(txtStudentID.Text));
                    DVGStudentData.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("Student with this ID was not found ", "", MessageBoxButtons.OK);
                }
                
            }
            else
            {
                MessageBox.Show("ID is requierd", "", MessageBoxButtons.OK);
            }
        }
    }
}
