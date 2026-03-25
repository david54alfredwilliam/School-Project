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
    public partial class FindTeacherByID : Form
    {
        public FindTeacherByID()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtTeacherID.Text != "")
            {
                if (Teacher.IsTeacherExist(Convert.ToInt32(txtTeacherID.Text)))
                {
                    DataTable dt = Teacher.GetTeacherInfo(Convert.ToInt32(txtTeacherID.Text));
                    DVGTeacherData.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("Teacher was not Found ", "", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Teacher ID is requierd", "", MessageBoxButtons.OK);
            }
        }
    }
}
