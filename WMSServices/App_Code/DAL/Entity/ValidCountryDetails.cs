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
    internal partial class ValidCountryDetails : DataAccess
    {
        #region ListValidCountryDetails custom collection
        public partial class ListValidCountryDetails : List<ValidCountryDetails>
        {
            public ListValidCountryDetails () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ValidCountryDetails> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
        
        #region constructors
        public ValidCountryDetails() { }

        public ValidCountryDetails(string countryCode, string countryName, string longName, string shortName, Byte countryGroup, string zipCodeFlag, string statusFlag, string nationality, Byte shipFlag, string iSOCode, string phoneCountryCode, bool oPFlag, bool uTCFlag, Byte? zoneFlag, Byte comChequeFlag, string currency, Byte? isCCAllowed)
        {
            this.CountryCode = countryCode;
            this.CountryName = countryName;
            this.LongName = longName;
            this.ShortName = shortName;
            this.CountryGroup = countryGroup;
            this.ZipCodeFlag = zipCodeFlag;
            this.StatusFlag = statusFlag;
            this.Nationality = nationality;
            this.ShipFlag = shipFlag;
            this.ISOCode = iSOCode;
            this.PhoneCountryCode = phoneCountryCode;
            this.OPFlag = oPFlag;
            this.UTCFlag = uTCFlag;
            this.ZoneFlag = zoneFlag;
            this.ComChequeFlag = comChequeFlag;
            this.Currency = currency;
            this.IsCCAllowed = isCCAllowed;
        }
        #endregion
        
        #region properties
        private string _countryCode;
        public string CountryCode
        {
            get { return _countryCode; }
            set { _countryCode = value; }
        }

        private string _countryName;
        public string CountryName
        {
            get { return _countryName; }
            set { _countryName = value; }
        }

        private string _longName;
        public string LongName
        {
            get { return _longName; }
            set { _longName = value; }
        }

        private string _shortName;
        public string ShortName
        {
            get { return _shortName; }
            set { _shortName = value; }
        }

        private Byte _countryGroup;
        public Byte CountryGroup
        {
            get { return _countryGroup; }
            set { _countryGroup = value; }
        }

        private string _zipCodeFlag;
        public string ZipCodeFlag
        {
            get { return _zipCodeFlag; }
            set { _zipCodeFlag = value; }
        }

        private string _statusFlag;
        public string StatusFlag
        {
            get { return _statusFlag; }
            set { _statusFlag = value; }
        }

        private string _nationality;
        public string Nationality
        {
            get { return _nationality; }
            set { _nationality = value; }
        }

        private Byte _shipFlag;
        public Byte ShipFlag
        {
            get { return _shipFlag; }
            set { _shipFlag = value; }
        }

        private string _iSOCode;
        public string ISOCode
        {
            get { return _iSOCode; }
            set { _iSOCode = value; }
        }

        private string _phoneCountryCode;
        public string PhoneCountryCode
        {
            get { return _phoneCountryCode; }
            set { _phoneCountryCode = value; }
        }

        private bool _oPFlag;
        public bool OPFlag
        {
            get { return _oPFlag; }
            set { _oPFlag = value; }
        }

        private bool _uTCFlag;
        public bool UTCFlag
        {
            get { return _uTCFlag; }
            set { _uTCFlag = value; }
        }

        private Byte? _zoneFlag;
        public Byte? ZoneFlag
        {
            get { return _zoneFlag; }
            set { _zoneFlag = value; }
        }

        private Byte _comChequeFlag;
        public Byte ComChequeFlag
        {
            get { return _comChequeFlag; }
            set { _comChequeFlag = value; }
        }

        private string _currency;
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; }
        }

        private Byte? _isCCAllowed;
        public Byte? IsCCAllowed
        {
            get { return _isCCAllowed; }
            set { _isCCAllowed = value; }
        }  
        # endregion    
    }
}