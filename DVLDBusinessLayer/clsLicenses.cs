using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDBusinessLayer
{
    public class clsLicenses
    {
        public enum enMode { AddNew = 0, Update = 1 }
        public enMode Mode = enMode.AddNew;

        public enum enIssueReason : byte
        {
            FirstTime = 1,
            Renew = 2,
            ReplacementForLost = 3,
            ReplacementForDamaged = 4
        }

        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClass { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public byte IssueReason { get; set; }
        public int CreatedByUserID { get; set; }

        private clsLicenseClasses _LicenseClassInfo = null;

        public clsLicenseClasses LicenseClassInfo
        {
            get
            {
                if (_LicenseClassInfo == null && this.LicenseClass != -1)
                {
                    _LicenseClassInfo = clsLicenseClasses.FindByID(this.LicenseClass);
                }
                return _LicenseClassInfo;
            }
        }
        private clsDrivers _DriverInfo = null;

        public clsDrivers DriverInfo
        {
            get
            {
                if(_DriverInfo == null && this.DriverID != -1)
                {
                    _DriverInfo = clsDrivers.FindByDriverID(this.DriverID);
                }
                return _DriverInfo;
            }
        }

        public clsLicenses()
        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClass = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = string.Empty;
            this.PaidFees = 0;
            this.IsActive = true;
            this.IssueReason = (byte)enIssueReason.FirstTime;
            this.CreatedByUserID = -1;

            this._LicenseClassInfo = null;
            this._DriverInfo = null;

            Mode = enMode.AddNew;
        }

        private clsLicenses(int licenseID, int applicationID, int driverID, int licenseClass,
            DateTime issueDate, DateTime expirationDate, string notes, decimal paidFees,
            bool isActive, byte issueReason, int createdByUserID)
        {
            this.LicenseID = licenseID;
            this.ApplicationID = applicationID;
            this.DriverID = driverID;
            this.LicenseClass = licenseClass;
            this.IssueDate = issueDate;
            this.ExpirationDate = expirationDate;
            this.Notes = notes;
            this.PaidFees = paidFees;
            this.IsActive = isActive;
            this.IssueReason = issueReason;
            this.CreatedByUserID = createdByUserID;

            this._LicenseClassInfo = null;
            this._DriverInfo = null;

            Mode = enMode.Update;
        }


        public static DataTable GetAllLicenses()
        {
            return clsLicensesData.GetAllLicenses();
        }

        public static DataTable GetDriverLicensesByDriverID(int DriverID)
        {
            return clsLicensesData.GetDriverLicensesByDriverID(DriverID);
        }

        public static DataTable GetDriverLicensesByApplicationID(int ApplicationID)
        {
            return clsLicensesData.GetDriverLicensesByApplicationID(ApplicationID);
        }

        public static clsLicenses FindLicenseByLicenseID(int LicenseID)
        {
            int applicationID = -1;
            int driverID = -1;
            int licenseClass = -1;
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;
            string notes = string.Empty;
            decimal paidFees = 0;
            bool isActive = true;
            byte issueReason = 0;
            int createdByUserID = -1;

            bool isFound = clsLicensesData.GetLicenseInfoByLicenseID(LicenseID, ref applicationID, ref driverID,
                ref licenseClass, ref issueDate, ref expirationDate, ref notes,
                ref paidFees, ref isActive, ref issueReason, ref createdByUserID);

            if (isFound)
            {
                return new clsLicenses(LicenseID, applicationID, driverID, licenseClass,
                    issueDate, expirationDate, notes, paidFees, isActive, issueReason, createdByUserID);
            }
            else
            {
                return null;
            }
        }

        public static clsLicenses FindLicenseByApplicationID(int applicationID)
        {
            int LicenseID = -1;
            int driverID = -1;
            int licenseClass = -1;
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;
            string notes = string.Empty;
            decimal paidFees = 0;
            bool isActive = true;
            byte issueReason = 0;
            int createdByUserID = -1;

            bool isFound = clsLicensesData.GetLicenseInfoByApplicationID(applicationID, ref LicenseID, ref driverID,
                ref licenseClass, ref issueDate, ref expirationDate, ref notes,
                ref paidFees, ref isActive, ref issueReason, ref createdByUserID);

            if (isFound)
            {
                return new clsLicenses(LicenseID, applicationID, driverID, licenseClass,
                    issueDate, expirationDate, notes, paidFees, isActive, issueReason, createdByUserID);
            }
            else
            {
                return null;
            }
        }

        public static clsLicenses FindLicenseByDriverID(int DriverID)
        {
            int LicenseID = -1;
            int applicationID = -1;
            int licenseClass = -1;
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = DateTime.Now;
            string notes = string.Empty;
            decimal paidFees = 0;
            bool isActive = true;
            byte issueReason = 0;
            int createdByUserID = -1;

            bool isFound = clsLicensesData.GetLicenseInfoByDriverID(DriverID, ref LicenseID, ref applicationID, 
                ref licenseClass, ref issueDate, ref expirationDate, ref notes,
                ref paidFees, ref isActive, ref issueReason, ref createdByUserID);

            if (isFound)
            {
                return new clsLicenses(DriverID, LicenseID, applicationID, licenseClass,
                    issueDate, expirationDate, notes, paidFees, isActive, issueReason, createdByUserID);
            }
            else
            {
                return null;
            }
        }

        public static bool IsLicenseExistByApplicationID(int ApplicationID)
        {
            return clsLicensesData.IsLicenseExistByApplicationID(ApplicationID);
        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            return clsLicensesData.GetActiveLicenseIDByPersonID(PersonID, LicenseClassID);
        }

        private bool _AddNewLicense()
        {
            this.LicenseID = clsLicensesData.AddNewLicense(this.ApplicationID, this.DriverID, this.LicenseClass,
                this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees,
                this.IsActive, this.IssueReason, this.CreatedByUserID);

            return (this.LicenseID != -1);
        }

        private bool _UpdateLicense()
        {
            return clsLicensesData.UpdateLicense(this.LicenseID, this.ApplicationID, this.DriverID, this.LicenseClass,
                this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees,
                this.IsActive, this.IssueReason, this.CreatedByUserID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateLicense();
            }

            return false;
        }





    }
}
