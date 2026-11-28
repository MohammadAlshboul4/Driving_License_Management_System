using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.Licenses
{
    public partial class frmShowLicenseInfo : Form
    {
        int _LDLApplicationID = -1;
        public frmShowLicenseInfo(int LDLApplicationID)
        {
            InitializeComponent();
            _LDLApplicationID = LDLApplicationID;
        }

        private void frmShowLicenseInfo_Load(object sender, EventArgs e)
        {
            if(!ctrlDriverLicenseInfo1.LoadData(_LDLApplicationID))
            {
                MessageBox.Show("Failed Loading License Data for the this Application", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
