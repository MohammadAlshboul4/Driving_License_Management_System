using DVLD.Licenses;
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

namespace DVLD.Drivers
{
    public partial class frmListDrivers : Form
    {
        DataTable _dtListDrivers;

        clsLDLApplications _CurrentLDLApplication;
        public frmListDrivers()
        {
            InitializeComponent();
        }

        void _ApplyFilter()
        {
            string FilterColumn = cbFilterBy.SelectedItem.ToString(); ;
            string SearchValue = txtFilterValue.Text.Trim();

            if (string.IsNullOrEmpty(SearchValue) || FilterColumn == "None")
            {
                _dtListDrivers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvDrivers.Rows.Count.ToString();
                return;
            }

            string FilterExpression = "";

            switch (FilterColumn)
            {
                case "Driver ID":
                    FilterExpression = $"DriverID = {SearchValue}";
                    break;
                case "Person ID":
                    FilterExpression = $"PersonID = {SearchValue}";
                    break;
                case "National No":
                    FilterExpression = $"NationalNo LIKE '%{SearchValue}%'";
                    break;
                case "Full Name":
                    FilterExpression = $"FullName LIKE '%{SearchValue}%'";
                    break;
               
                default:
                    FilterExpression = "";
                    break;
            }


            _dtListDrivers.DefaultView.RowFilter = FilterExpression;

            lblRecordsCount.Text = dgvDrivers.Rows.Count.ToString();

        }
        void _RefreshDriverList()
        {
            _dtListDrivers = clsDrivers.GetAllDrivers();

            dgvDrivers.DataSource = _dtListDrivers;



            if (dgvDrivers.Rows.Count > 0)
            {

                dgvDrivers.Columns[0].HeaderText = "Driver ID";
                dgvDrivers.Columns[0].Width = 110;

                dgvDrivers.Columns[1].HeaderText = "Person ID";
                dgvDrivers.Columns[1].Width = 110;

                dgvDrivers.Columns[2].HeaderText = "National No";
                dgvDrivers.Columns[2].Width = 110;

                dgvDrivers.Columns[3].HeaderText = "Full Name";
                dgvDrivers.Columns[3].Width = 300;

                dgvDrivers.Columns[4].HeaderText = "Date";
                dgvDrivers.Columns[4].Width = 170;

                dgvDrivers.Columns[5].HeaderText = "Active Licenses";
                dgvDrivers.Columns[5].Width = 110;
            }

            // 1. Set the default font for all data cells/rows
            dgvDrivers.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);

            // 2. Set the font for the column headers
            dgvDrivers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            // 3. Set the font for the row headers (the blank gray boxes on the far left)
            dgvDrivers.RowHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);

            lblRecordsCount.Text = dgvDrivers.Rows.Count.ToString();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (cbFilterBy.SelectedIndex == null)
            {
                return;
            }

            string SelectedColumn = cbFilterBy.SelectedItem.ToString();
            txtFilterValue.Visible = (SelectedColumn != "None");

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Focus();
            }

            if (_dtListDrivers != null) _dtListDrivers.DefaultView.RowFilter = "";
            lblRecordsCount.Text = dgvDrivers.Rows.Count.ToString();

        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            _ApplyFilter();

        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.SelectedItem.ToString() == "Driver ID" ||
                cbFilterBy.SelectedItem.ToString() == "Person ID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }

        private void frmListDrivers_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _RefreshDriverList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showApplicationDetToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvDrivers.SelectedRows.Count > 0)
            {
                int personID = Convert.ToInt32(dgvDrivers.SelectedRows[0].Cells["PersonID"].Value);
                Form frmShowDetails = new frmShowPersonInfo(personID);
                frmShowDetails.ShowDialog();
            }
        }

        private void tsmShowPersonLicenseHistroy_Click(object sender, EventArgs e)
        {

            int personID = Convert.ToInt32(dgvDrivers.SelectedRows[0].Cells["PersonID"].Value);
        
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(personID);
            frm.ShowDialog();
        }
    }
}
