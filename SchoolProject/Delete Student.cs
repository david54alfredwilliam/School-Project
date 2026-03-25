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
    public partial class DeleteStudent : Form
    {
        public DeleteStudent()
        {
            InitializeComponent();
        }

        private void rbDeleteByID_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDeleteByID.Checked)
            {
                lblID.Visible = true;
                txtID.Visible = true;
                lblFirstName.Visible = false;
                lbllastName.Visible = false;
                txtFirstName.Visible = false;
                txtLastName.Visible = false;
            }
        }
        private void rbDeleteByName_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDeleteByName.Checked)
            {
                lblID.Visible = false;
                txtID.Visible = false ;
                lblFirstName.Visible = true;
                lbllastName.Visible = true;
                txtFirstName.Visible = true;
                txtLastName.Visible = true;
            }
        }
        private bool _IsIDFieldEmpty()
        {
            return (txtID.Text == "");
        }
        private bool _IsFirstNameEmpty()
        {
            return (txtFirstName.Text == "");
        }
        private bool _IsLastNameEmpty()
        {
            return (txtLastName.Text == "");
        }
        private void _LoadingStudentData(int StudentID)
        {
            DataTable dt = Student.GetStudentInfo(StudentID);
            DVGStudentInfo.DataSource = dt;
        }
        private void _LoadingStudentData(string FirstName, string LastName)
        {
            DataTable dt = Student.GetStudentInfo(FirstName, LastName);
            DVGStudentInfo.DataSource = dt;
        }
        private void _DisableRadioButtons()
        {
            rbDeleteByID.Enabled = false;
            rbDeleteByName.Enabled = false;
        }
        private void _ResetForm()
        {
            if (rbDeleteByID.Checked)
            {
                txtID.Text = "";
            }
            else
            {
                txtFirstName.Text = "";
                txtLastName.Text = "";
            }
            rbDeleteByID.Enabled = true;
            rbDeleteByName.Enabled = true;
            DVGStudentInfo.DataSource = null;
            
        }
        private void btnOk_Click(object sender, EventArgs e)
        {
            if (rbDeleteByID.Checked)
            {
                if (!_IsIDFieldEmpty())
                {
                    int StudentID = Convert.ToInt32(txtID.Text);
                    if (Student.IsStudentExist(StudentID))
                    {
                        _DisableRadioButtons();
                        txtID.Enabled = false;
                        _LoadingStudentData(StudentID);
                    }
                    else
                    {
                        MessageBox.Show("Student with ID = " + StudentID + " Was Not Found", "", MessageBoxButtons.OK);
                    }
                    
                }
                else
                {
                    MessageBox.Show("ID Is requierd" , "", MessageBoxButtons.OK);
                }
            }
            if (rbDeleteByName.Checked)
            {
                if (!_IsFirstNameEmpty() && !_IsLastNameEmpty())
                {
                    string Fname = txtFirstName.Text ;
                    string LName = txtLastName.Text ;
                    if (Student.IsStudentExist(Fname, LName))
                    {
                        _DisableRadioButtons();
                        txtFirstName.Enabled = false;
                        txtLastName.Enabled = false;
                        _LoadingStudentData(Fname, LName);
                    }
                    else
                    {
                        MessageBox.Show("Student With First Name = " + Fname + " And Last Name = " + LName + " was Not Found", "", MessageBoxButtons.OK);
                    }
                }
                else
                {
                    MessageBox.Show("First Name and Last Name are requierd", "", MessageBoxButtons.OK);
                }
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (rbDeleteByID.Checked)
            {
                int StudentID = Convert.ToInt32(txtID.Text);
                if (Student.DeleteStudent(StudentID))
                {
                    MessageBox.Show("Done", "", MessageBoxButtons.OK);
                    _ResetForm();
                }
                else
                {
                    MessageBox.Show("No", "", MessageBoxButtons.OK);
                }
            }
            if (rbDeleteByName.Checked)
            {
                string Fname = txtFirstName.Text, LName = txtLastName.Text;
                if (Student.DeleteStudent(Fname,LName))
                {
                    MessageBox.Show("Done", "", MessageBoxButtons.OK);
                    _ResetForm();
                }
                else
                {
                    MessageBox.Show("No", "", MessageBoxButtons.OK);
                }
            }
        }

       

       
    }
}
