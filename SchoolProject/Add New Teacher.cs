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
    public partial class AddNewTeacher : Form
    {
        public AddNewTeacher()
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
            if (txtSalary.Text == "")
            {
                return false;
            }
            if (CbSubject.SelectedIndex == -1)
            {
                return false;
            }
            return true;
        }
        private bool _CheckSalaryIsNotNegative()
        {
            if (Convert.ToInt32(txtSalary.Text) < 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        private bool _CheckWorkEndDateAfterDateOfHiring()
        {
            if (dtpWorkEndDate.Value <= dtpDateOfHiring.Value)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        private Teacher _FillTeacherObjectWithData(ref Teacher teacher)
        {        
            teacher.FirstName = txtFirstName.Text;
            teacher.LastName = txtLastName.Text;
            teacher.Email = txtEmail.Text;
            teacher.DateOfBirth = dtpDateOfBirth.Value;
            teacher.Phone = txtPhone.Text;
            teacher.Salary = Convert.ToInt32(txtSalary.Text);
            teacher.DateOfHiring = dtpDateOfHiring.Value;
            teacher.WorkEndDate = dtpWorkEndDate.Value;
            if (CbSubject.SelectedItem.ToString() == "Math1")
            {
                teacher.SubjectID = 1;
            }
            if (CbSubject.SelectedItem.ToString() == "English1")
            {
                teacher.SubjectID = 2;
            }
            if (CbSubject.SelectedItem.ToString() == "Arabic1")
            {
                teacher.SubjectID = 3;
            }
            if (CbSubject.SelectedItem.ToString() == "Math2")
            {
                teacher.SubjectID = 4;
            }
            if (CbSubject.SelectedItem.ToString() == "English2")
            {
                teacher.SubjectID = 5;
            }
            if (CbSubject.SelectedItem.ToString() == "Arabic2")
            {
                teacher.SubjectID = 6;
            }
            if (CbSubject.SelectedItem.ToString() == "Math3")
            {
                teacher.SubjectID = 7;
            }
            if (CbSubject.SelectedItem.ToString() == "English3")
            {
                teacher.SubjectID = 8;
            }
            if (CbSubject.SelectedItem.ToString() == "Arabic3")
            {
                teacher.SubjectID = 9;
            }
            return teacher;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_CheckAllFieldsAreNotEmpty())
            {
                if (_CheckSalaryIsNotNegative())
                {
                    if (_CheckWorkEndDateAfterDateOfHiring())
                    {
                        Teacher T = new Teacher();
                        _FillTeacherObjectWithData(ref T);
                        if (T.Save())
                        {
                            MessageBox.Show("Teacher Saved Succssfully wiht ID = " + T.TeacherID, "", MessageBoxButtons.OK);
                        }
                        else
                        {
                            MessageBox.Show("Teacher was not Saved", "", MessageBoxButtons.OK);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Work End Date Must be After Date of Hiring", "Alert", MessageBoxButtons.OK);
                    }
                }
                else
                {
                    MessageBox.Show("Salary Must Not be Negative Value ", "Alert", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("All Fields are requierd", "Alert", MessageBoxButtons.OK);
            }
        }
    }
}
