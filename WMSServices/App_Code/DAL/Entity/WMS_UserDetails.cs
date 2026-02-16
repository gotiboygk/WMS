//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     
//
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Collections;
using System.Collections.Generic;
using QI;

namespace QI.DAL.Entity
{
    internal partial class UserDetails : DataAccess
    {
        #region ListUserDetails custom collection
        public partial class ListUserDetails : List<UserDetails>
        {
            public ListUserDetails() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<UserDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public UserDetails() { }

        public UserDetails(int userID, string userName, string fullName, string nRIC, string designation, string address, string contactNo, string email, DateTime? dOB, string status, string password, int? updatedBy, DateTime? updatedDate, string departmentID, int? accessLevelID, int? changeWHID, string countryCode, int? opMultiWH, int? superUser)
        {
            this.UserID = userID;
            this.UserName = userName;
            this.FullName = fullName;
            this.NRIC = nRIC;
            this.Designation = designation;
            this.Address = address;
            this.ContactNo = contactNo;
            this.Email = email;
            this.DOB = dOB;
            this.Status = status;
            this.Password = password;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.DepartmentID = departmentID;
            this.AccessLevelID = accessLevelID;
            this.ChangeWHID = changeWHID;
            this.CountryCode = countryCode;
            this.OPMultiWH = opMultiWH;
            this.SuperUser = superUser;
        }
        #endregion

        #region properties
        private int _userID;
        public int UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        private string _userName;
        public string UserName
        {
            get { return _userName; }
            set { _userName = value; }
        }

        private string _fullName;
        public string FullName
        {
            get { return _fullName; }
            set { _fullName = value; }
        }

        private string _nRIC;
        public string NRIC
        {
            get { return _nRIC; }
            set { _nRIC = value; }
        }

        private string _designation;
        public string Designation
        {
            get { return _designation; }
            set { _designation = value; }
        }

        private string _address;
        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }

        private string _contactNo;
        public string ContactNo
        {
            get { return _contactNo; }
            set { _contactNo = value; }
        }

        private string _email;
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        private string _departmentID;
        public string DepartmentID
        {
            get { return this._departmentID; }
            set { this._departmentID = value; }
        }

        private int? _accessLevelID;
        public int? AccessLevelID
        {
            get { return this._accessLevelID; }
            set { this._accessLevelID = value; }
        }

        private DateTime? _dOB;
        public DateTime? DOB
        {
            get { return _dOB; }
            set { _dOB = value; }
        }

        private string _status;
        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }

        private string _password;
        public string Password
        {
            get { return _password; }
            set { _password = value; }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get { return _updatedBy; }
            set { _updatedBy = value; }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get { return _updatedDate; }
            set { _updatedDate = value; }
        }

        private int? _changeWHID;
        public int? ChangeWHID
        {
            get { return this._changeWHID; }
            set { this._changeWHID = value; }
        }

        private string _countryCode;
        public string CountryCode
        {
            get { return this._countryCode; }
            set { this._countryCode = value; }
        }

        private int? _opMultiWH;
        public int? OPMultiWH
        {
            get { return this._opMultiWH; }
            set { this._opMultiWH = value; }
        }

        private int? _superUser;
        public int? SuperUser
        {
            get { return this._superUser; }
            set { this._superUser = value; }
        }

        # endregion
    }
}