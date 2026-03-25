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
    public partial class AddNewStudent : Form
    {
        public AddNewStudent()
        {
            InitializeComponent();
        }

        private bool _CheckAllFieldsAreNotEmpty()
        {
            if (txtFirstName.Text == "")
            {
                return false;
            }
            if (txtLastName.Text == "")
            {
                return false;
            }
            if (txtEmail.Text == "")
            {
                return false;
            }
            if (txtPhone.Text == "")
            {
                return false;
            }
            if (CbFeesStatus.SelectedIndex == -1)
            {
                return false;
            }
            if (CbClassID.SelectedIndex == -1)
            {
                return false;
            }
            return true;
        }
        private int _SaveStudentObjectWithData()
        {
            Student Student1 = new Student();

            Student1.FirstName = txtFirstName.Text;
            Student1.LastName = txtLastName.Text;
            Student1.Email = txtEmail.Text;
            Student1.Phone = txtPhone.Text;
            Student1.FeesStatus = CbFeesStatus.SelectedItem.ToString();
            Student1.ClassID = Convert.ToInt32(CbClassID.SelectedItem);
            Student1.DateOfBirth = MCDateOfBirth.SelectionStart;

            if (Student1.Save())
            {
                return Student1.StudentID;
            }
            else
            {
                return -1;
            }
        }

        private void _ResetAllFields()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            CbClassID.SelectedIndex = 0 ;
            CbFeesStatus.SelectedIndex = 0 ;
            MCDateOfBirth.SelectionStart = DateTime.Now;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (_CheckAllFieldsAreNotEmpty())
            {
               int StudentID = _SaveStudentObjectWithData();
               if ( StudentID != -1)
                {
                    if(MessageBox.Show("Student Was Added Succesfully With Student ID = " + StudentID, "Add", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                        _ResetAllFields();
                    }
                }
               else
               {
                    MessageBox.Show("Student Was Not Added " , "Failed" , MessageBoxButtons.OK);
               }

            }
            else
            {
                MessageBox.Show("All Fields Are required", "Alert", MessageBoxButtons.OK);
            }
        }
    }
}
