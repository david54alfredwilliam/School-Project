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
    public partial class FindTeacherByName : Form
    {
        public FindTeacherByName()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text != "" && txtLastName.Text != "")
            {
                if (Teacher.IsTeacherExist(txtFirstName.Text, txtLastName.Text))
                {
                    DataTable dt = Teacher.GetTeacherInfo(txtFirstName.Text, txtLastName.Text);
                    DVGTeacherData.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("Teacher Was Not Found", "", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("First Name and Last Name are requierd", "", MessageBoxButtons.OK);
            }
        }
    }
}
