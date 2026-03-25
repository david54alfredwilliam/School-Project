using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusnessLayer;

namespace HotelManagmentProject
{
    public partial class AddNewGrade : Form
    {
        public AddNewGrade()
        {
            InitializeComponent();
        }

        private bool _CheckGradeIsBetween0And100()
        {
            if (Convert.ToInt32(txtGrade.Text) >= 0 && Convert.ToInt32(txtGrade.Text) <= 100)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private bool _CheckAllFieldsAreNotEmpty()
        {
            if (txtID.Text == "")
            {
                return false;
            }
            if (txtGrade.Text == "")
            {
                return false;
            }
            if (CBSubject.SelectedIndex == -1)
            {
                return false;
            }
            if (CBStatus.SelectedIndex == -1)
            {
                return false;
            }
            return true;
        }
        private int _SubjectID()
        {
            if (CBSubject.SelectedItem.ToString() == "Math-1")
            {
                return 1;
            }
            else if (CBSubject.SelectedItem.ToString() == "English-1")
            {
                return 2;
            }
            else if (CBSubject.SelectedItem.ToString() == "Arabic-1")
            {
                return 3;
            }
            else if (CBSubject.SelectedItem.ToString() == "Math-2")
            {
                return 4;
            }
            else if (CBSubject.SelectedItem.ToString() == "English-2")
            {
                return 5;
            }
            else if (CBSubject.SelectedItem.ToString() == "Arabic-2")
            {
                return 6;
            }
            else if (CBSubject.SelectedItem.ToString() == "Math-3")
            {
                return 7;
            }
            else if (CBSubject.SelectedItem.ToString() == "English-3")
            {
                return 8;
            }
            else if (CBSubject.SelectedItem.ToString() == "Arabic-3")
            {
                return 9;
            }
            else
            {
                return -1;
            }
        }
        private void _Clear()
        {
            txtID.Text = "";
            txtGrade.Text = "";
            CBStatus.SelectedIndex = -1;
            CBSubject.SelectedIndex = -1;
            dtpDateOfExam.Value = DateTime.Now;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (Student.IsStudentExist(Convert.ToInt32(txtID.Text)))
            {
                if (_CheckAllFieldsAreNotEmpty())
                {
                    if (_CheckGradeIsBetween0And100())
                    {
                        Grade g = new Grade();
                        g.StudentID = Convert.ToInt32(txtID.Text);
                        g.SubjectID = _SubjectID();
                        g.grade = Convert.ToInt32(txtGrade.Text);
                        g.DateOfExam = dtpDateOfExam.Value;
                        g.Status = CBStatus.SelectedItem.ToString();
                        if (g.Save())
                        {
                            MessageBox.Show("Grade Added Successfully", "", MessageBoxButtons.OK);
                            _Clear();
                        }
                        else
                        {
                            MessageBox.Show("Grade was not Added ", "", MessageBoxButtons.OK);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Grade must be between 0 and 100", "", MessageBoxButtons.OK);
                    }
                }
                else
                {
                    MessageBox.Show("All Fields are requierd", "", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Student was not exist ", "", MessageBoxButtons.OK);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _Clear();
        }
    }
}
