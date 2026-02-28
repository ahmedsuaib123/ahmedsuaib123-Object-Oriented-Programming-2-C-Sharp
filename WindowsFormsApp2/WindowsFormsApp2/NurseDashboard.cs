using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_Managment_Sytem
{
    public partial class NurseDashboard : Form
    {
         
        public NurseDashboard()
        {
            InitializeComponent();
        }

        private void NurseProfileBTN_Click(object sender, EventArgs e)
        {

            NurseProfile nurseprofile = new NurseProfile();
            nurseprofile.Show();
            this.Hide();
        }

        private void DepartmentInfoBTN_Click(object sender, EventArgs e)
        {
            //DepartmentInfo departmentInfo = new DepartmentInfo();
           // departmentInfo.Show();
            this.Hide();
        }
    
    }
}
