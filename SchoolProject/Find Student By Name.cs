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
    public partial class FindStudentByName : Form
    {
        public FindStudentByName()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text != "" && txtLastName.Text != "")
            {
                if (Student.IsStudentExist(txtFirstName.Text, txtLastName.Text))
                {
                    DataTable dt = Student.GetStudentInfo(txtFirstName.Text, txtLastName.Text);
                    DVGStudentData.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("Student was not Found", "", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("First name and last name are requierd", "", MessageBoxButtons.OK);
            }
        }
    }
}
