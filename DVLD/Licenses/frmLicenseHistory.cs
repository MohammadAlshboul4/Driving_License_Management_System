using DVLDBusinessLayer;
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
    public partial class frmLicenseHistory : Form
    {
        int _LDLApplicationID = -1;

        clsLDLApplications _CurrentLDLApplication;
        clsPerson _CurrentPerson;
        public frmLicenseHistory(int LDLApplicationID)
        {
            InitializeComponent();
            _LDLApplicationID = LDLApplicationID;
        }


        
        private void frmLicenseHistory_Load(object sender, EventArgs e)
        {
            _CurrentLDLApplication = clsLDLApplications.FindLDLApplicationDataByLDLAppID(_LDLApplicationID);

            if (_CurrentLDLApplication == null)
            {
                MessageBox.Show("Didnt find LDLApplication!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            
                ctrlPersonCardWithFilter1.FilterEnabled = false;
                ctrlPersonCardWithFilter1.LoadCtrlPersonCard(_CurrentLDLApplication.ApplicantPersonID);
                ctrlDriverLicenses1.LoadDriverLocalLicensesList(_CurrentLDLApplication.ApplicationID);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
