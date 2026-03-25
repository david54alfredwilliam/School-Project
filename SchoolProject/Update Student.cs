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
    public partial class UpdateStudent : Form
    {
        public UpdateStudent()
        {
            InitializeComponent();
        }

       private bool _CheckIDIsNotEmpty()
        {
            return (txtID.Text != "");
        }
   

        Student s = new Student();
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (_CheckIDIsNotEmpty())
            {
                s = Student.FindStudent(Convert.ToInt32(txtID.Text));
                if (s != null)
                {
                    txtFirstName.Text = s.FirstName;
                    txtLastName.Text = s.LastName;
                    txtEmail.Text = s.Email;
                    MCDateOfBirth.SelectionEnd = s.DateOfBirth;
                    txtPhone.Text = s.Phone;
                    CbFeesStatus.Text = s.FeesStatus;
                    CbClassID.SelectedIndex = s.ClassID - 1;

                    txtID.Enabled = false;
                    btnOK.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Student is not Exist", "", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("ID is requierd", "", MessageBoxButtons.OK);
            }
        }

        private void _FillObjectWithUpdatedData()
        {
            s.FirstName = txtFirstName.Text;
            s.LastName = txtLastName.Text;
            s.Email = txtEmail.Text;
            s.DateOfBirth = MCDateOfBirth.SelectionEnd;
            s.Phone = txtPhone.Text;
            s.FeesStatus = CbFeesStatus.SelectedItem.ToString();
            s.ClassID = Convert.ToInt32(CbClassID.SelectedItem);
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure Want to Update This Student", "Confirm", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {

                _FillObjectWithUpdatedData();
                if(s.Save())
                {
                    MessageBox.Show("Done");
                }
                else
                {
                    MessageBox.Show("No");
                }
            } 
        }
    }
}
