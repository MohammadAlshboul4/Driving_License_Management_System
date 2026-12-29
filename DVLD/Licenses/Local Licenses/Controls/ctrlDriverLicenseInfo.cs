using DVLD.Classes;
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
using System.IO;


namespace DVLD.Licenses.Controls
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        private int _LicenseID;

        clsLicenses _CurrentLicense;

        public int LicenseID
        {
            get { return _LicenseID; }
        }

        public clsLicenses SelectedLicenseInfo
        {

            get { return _CurrentLicense; } 

        }

        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }



        public bool LoadData(int LicenseID)
        {

            _CurrentLicense = clsLicenses.FindLicenseByLicenseID(LicenseID);

            if (_CurrentLicense == null)
            {
                //MessageBox.Show("Didnt find License!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            /////


            lblClass.Text = _CurrentLicense.LicenseClassInfo.ClassName;
            lblFullName.Text = _CurrentLicense.DriverInfo.PersonInfo.FullName; 
            lblLicenseID.Text = _CurrentLicense.LicenseID.ToString();
            lblNationalNo.Text = _CurrentLicense.DriverInfo.PersonInfo.NationalNo;
            lblGender.Text = (_CurrentLicense.DriverInfo.PersonInfo.Gendor == 0) ? "Male" : "Female";
            lblIssueDate.Text = clsFormat.DateToShort(_CurrentLicense.IssueDate);
            lblIssueReason.Text = ((clsLicenses.enIssueReason)_CurrentLicense.IssueReason).ToString(); 
            lblNotes.Text = string.IsNullOrEmpty(_CurrentLicense.Notes) ? "No Notes" : _CurrentLicense.Notes;

           
            lblIsActive.Text = _CurrentLicense.IsActive ? "Yes" : "No";
            lblDateOfBirth.Text = clsFormat.DateToShort(_CurrentLicense.DriverInfo.PersonInfo.DateOfBirth);
            lblDriverID.Text = _CurrentLicense.DriverID.ToString();
            lblExpirationDate.Text = clsFormat.DateToShort(_CurrentLicense.ExpirationDate);
            lblIsDetained.Text = "No"; // gonna change 

            _LoadPersonImage();

            return true;


        }

        private void _LoadPersonImage()
        {
            pbPersonImage.ImageLocation = null;

            if (_CurrentLicense.DriverInfo.PersonInfo.Gendor == 0)
                pbPersonImage.Image = Resources.Male_512;
            else
                pbPersonImage.Image = Resources.Female_512;

            string ImagePath = _CurrentLicense.DriverInfo.PersonInfo.ImagePath;

            if (!string.IsNullOrEmpty(ImagePath))
            {
                string DestinationFolder = @"C:\SavedPersonImages\";
                string FinalPath = Path.Combine(DestinationFolder, ImagePath);

                if (File.Exists(ImagePath))
                {
                    pbPersonImage.ImageLocation = ImagePath;
                }
                else if (File.Exists(FinalPath))
                {
                    pbPersonImage.ImageLocation = FinalPath;
                }
                else
                {
                    MessageBox.Show("Could not find this image: " + ImagePath, "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


    }
}
