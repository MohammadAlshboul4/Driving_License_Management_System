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
        private DataTable _FilterList;
        public ctrlDriverLicenses()
        {
            InitializeComponent();
        }

        public void LoadDriverLocalLicensesList(int ApplicationID)
        {
            DataTable _dtLicenses = clsLicenses.GetDriverLicensesByApplicationID(ApplicationID);

            if (_dtLicenses == null || _dtLicenses.Rows.Count == 0)
            {
                dgvLocalLicensesHistory.DataSource = null;
                lblLocalLicensesRecords.Text = "0";
                return;
            }

            _FilterList = _dtLicenses.DefaultView.ToTable(false, "LicenseID", "ApplicationID", "ClassName",
                "IssueDate", "ExpirationDate", "IsActive");


            dgvLocalLicensesHistory.DataSource = _FilterList;

            if (dgvLocalLicensesHistory.Rows.Count >= 0)
            {

                dgvLocalLicensesHistory.Columns[0].HeaderText = "License ID";
                dgvLocalLicensesHistory.Columns[0].Width = 110;

                dgvLocalLicensesHistory.Columns[1].HeaderText = "Application ID";
                dgvLocalLicensesHistory.Columns[1].Width = 110;

                dgvLocalLicensesHistory.Columns[2].HeaderText = "Class Name";
                dgvLocalLicensesHistory.Columns[2].Width = 250;

                dgvLocalLicensesHistory.Columns[3].HeaderText = "Issue Date";
                dgvLocalLicensesHistory.Columns[3].Width = 190;

                dgvLocalLicensesHistory.Columns[4].HeaderText = "Expiration Date";
                dgvLocalLicensesHistory.Columns[4].Width = 190;

                dgvLocalLicensesHistory.Columns[5].HeaderText = "Is Active";
                dgvLocalLicensesHistory.Columns[5].Width = 100;


            }

            // 1. Set the default font for all data cells/rows
            dgvLocalLicensesHistory.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);

            // 2. Set the font for the column headers
            dgvLocalLicensesHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            // 3. Set the font for the row headers (the blank gray boxes on the far left)
            dgvLocalLicensesHistory.RowHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);

            lblLocalLicensesRecords.Text = dgvLocalLicensesHistory.Rows.Count.ToString();

        }
        
    }
}
