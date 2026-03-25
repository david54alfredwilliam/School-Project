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
    public partial class UpdateGrade : Form
    {
        public UpdateGrade()
        {
            InitializeComponent();
        }
        private bool _CheckIDAndSubjectAreNotEmpty()
        {
            return (txtID.Text != "" && CBSubject.SelectedIndex != -1);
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
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (_CheckIDAndSubjectAreNotEmpty())
            {
                int SubjectID = _SubjectID();
                Grade g = Grade.FindGrade(Convert.ToInt32(txtID.Text), SubjectID);
                if (g != null)
                {
                    txtGrade.Text = g.grade.ToString();
                    CBStatus.SelectedItem = g.Status;
                    dtpDateOfExam.Value = g.DateOfExam;
                }
                else
                {
                    MessageBox.Show("Grade was not Found", "", MessageBoxButtons.OK);
                }
            }
        }
    }
}
