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
    internal partial class SupplierDetails : DataAccess
    {
        #region ListSupplierDetails custom collection
        public partial class ListSupplierDetails : List<SupplierDetails>
        {
            public ListSupplierDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<SupplierDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public SupplierDetails() { }
        //Amend By Raymond Chiu on 2010-Jan-05
        //Byte isMLAvailable, Byte isMInvAvailable, Byte isActive, Byte? isDummy, Byte? isShowDetail
        public SupplierDetails(string supplierID, string supplierName, int lastPONo, string contactPerson, string telNo, string faxNo, string email, string addr1, string addr2, string city, string state, string countryCode, string zipCode, string currency, Byte isActive)
        {
            this.SupplierID = supplierID;
            this.SupplierName = supplierName;
            this.LastPONo = lastPONo;
            this.ContactPerson = contactPerson;
            this.TelNo = telNo;
            this.FaxNo = faxNo;
            this.Email = email;
            this.Addr1 = addr1;
            this.Addr2 = addr2;
            this.City = city;
            this.State = state;
            this.CountryCode = countryCode;
            this.ZipCode = zipCode;
            this.Currency = currency;
            //this.IsMLAvailable = isMLAvailable;
            //this.IsMInvAvailable = isMInvAvailable;
            this.IsActive = isActive;
            //this.IsDummy = isDummy;
            //this.IsShowDetail = isShowDetail;
        }
        #endregion
        
        #region properties
        private string _supplierID;
        public string SupplierID
        {
            get { return _supplierID; }
            set { _supplierID = value; }
        }

        private string _supplierName;
        public string SupplierName
        {
            get { return _supplierName; }
            set { _supplierName = value; }
        }

        private int _lastPONo;
        public int LastPONo
        {
            get { return _lastPONo; }
            set { _lastPONo = value; }
        }

        private string _contactPerson;
        public string ContactPerson
        {
            get { return _contactPerson; }
            set { _contactPerson = value; }
        }

        private string _telNo;
        public string TelNo
        {
            get { return _telNo; }
            set { _telNo = value; }
        }

        private string _faxNo;
        public string FaxNo
        {
            get { return _faxNo; }
            set { _faxNo = value; }
        }

        private string _email;
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        private string _addr1;
        public string Addr1
        {
            get { return _addr1; }
            set { _addr1 = value; }
        }

        private string _addr2;
        public string Addr2
        {
            get { return _addr2; }
            set { _addr2 = value; }
        }

        private string _city;
        public string City
        {
            get { return _city; }
            set { _city = value; }
        }

        private string _state;
        public string State
        {
            get { return _state; }
            set { _state = value; }
        }

        private string _countryCode;
        public string CountryCode
        {
            get { return _countryCode; }
            set { _countryCode = value; }
        }

        private string _zipCode;
        public string ZipCode
        {
            get { return _zipCode; }
            set { _zipCode = value; }
        }

        private string _currency;
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; }
        }

        private Byte _isMLAvailable;
        public Byte IsMLAvailable
        {
            get { return _isMLAvailable; }
            set { _isMLAvailable = value; }
        }

        private Byte _isMInvAvailable;
        public Byte IsMInvAvailable
        {
            get { return _isMInvAvailable; }
            set { _isMInvAvailable = value; }
        }

        private Byte _isActive;
        public Byte IsActive
        {
            get { return _isActive; }
            set { _isActive = value; }
        }

        private Byte? _isDummy;
        public Byte? IsDummy
        {
            get { return _isDummy; }
            set { _isDummy = value; }
        }

        private Byte? _isShowDetail;
        public Byte? IsShowDetail
        {
            get { return _isShowDetail; }
            set { _isShowDetail = value; }
        }  
        # endregion    
    }
}