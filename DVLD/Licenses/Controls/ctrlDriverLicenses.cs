using DVLD.Properties;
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

namespace DVLD.Licenses.Controls
{
    public partial class ctrlDriverLicenses : UserControl
    {
        private int _DriverID = -1;
        private clsDrivers _Driver;
        private DataTable _dtDriverLocalLicensesHistory;

        public ctrlDriverLicenses()
        {
            InitializeComponent();
        }

        private void _LoadLocalLicenseInfo()
        {
            if (_DriverID == -1)
            {
                dgvLocalLicensesHistory.DataSource = null;
                lblLocalLicensesRecords.Text = "0";
                return;
            }

            _dtDriverLocalLicensesHistory = clsLicenses.GetDriverLicensesByDriverID(_DriverID);

            if (_dtDriverLocalLicensesHistory == null || _dtDriverLocalLicensesHistory.Rows.Count == 0)
            {
                dgvLocalLicensesHistory.DataSource = null;
                lblLocalLicensesRecords.Text = "0";
                return;
            }

            dgvLocalLicensesHistory.DataSource = _dtDriverLocalLicensesHistory;
            lblLocalLicensesRecords.Text = dgvLocalLicensesHistory.Rows.Count.ToString();

            if (dgvLocalLicensesHistory.Rows.Count > 0)
            {
                dgvLocalLicensesHistory.Columns[0].HeaderText = "Lic.ID";
                dgvLocalLicensesHistory.Columns[0].Width = 110;

                dgvLocalLicensesHistory.Columns[1].HeaderText = "App.ID";
                dgvLocalLicensesHistory.Columns[1].Width = 110;

                dgvLocalLicensesHistory.Columns[2].HeaderText = "Class Name";
                dgvLocalLicensesHistory.Columns[2].Width = 270;

                dgvLocalLicensesHistory.Columns[3].HeaderText = "Issue Date";
                dgvLocalLicensesHistory.Columns[3].Width = 170;

                dgvLocalLicensesHistory.Columns[4].HeaderText = "Expiration Date";
                dgvLocalLicensesHistory.Columns[4].Width = 170;

                dgvLocalLicensesHistory.Columns[5].HeaderText = "Is Active";
                dgvLocalLicensesHistory.Columns[5].Width = 110;
            }

            dgvLocalLicensesHistory.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            dgvLocalLicensesHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            dgvLocalLicensesHistory.RowHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
        }

        public void LoadInfo(int DriverID)
        {
            _DriverID = DriverID;
            _Driver = clsDrivers.FindByDriverID(_DriverID);

            if (_Driver == null)
            {
                MessageBox.Show("There is no driver with Driver ID = " + _DriverID,
                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _DriverID = -1;
            }

            _LoadLocalLicenseInfo();
        }

        public void LoadInfoByPersonID(int PersonID)
        {
            _Driver = clsDrivers.FindByPersonID(PersonID);

            if (_Driver == null)
            {
                MessageBox.Show("There is no driver linked with Person ID = " + PersonID,
                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _DriverID = -1;
            }
            else
            {
                _DriverID = _Driver.DriverID;
            }

            _LoadLocalLicenseInfo();
        }

        public void Clear()
        {
            _dtDriverLocalLicensesHistory?.Clear();
            dgvLocalLicensesHistory.DataSource = null;
            lblLocalLicensesRecords.Text = "0";
        }

        private void tsmShowLicense_Click(object sender, EventArgs e)
        {
            int LicenseID = Convert.ToInt32(dgvLocalLicensesHistory.SelectedRows[0].Cells["LicenseID"].Value);
            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();
        }
    }
}
