//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Transactions; // 'Distributed Transaction Coordinator' must be running
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.Inventory
{
    public partial class ValidCountry : BaseInventory
    {
        #region ListValidCountry custom collection
        public partial class ListValidCountry : List<ValidCountry>
        {
            public ListValidCountry () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ValidCountry> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public ValidCountry() 
        {
        }

        public ValidCountry(string countryCode, string countryName, string longName, string shortName, Byte countryGroup, string zipCodeFlag, string statusFlag, string nationality, Byte shipFlag, string iSOCode, string phoneCountryCode, bool oPFlag, bool uTCFlag, Byte? zoneFlag, Byte comChequeFlag, string currency, Byte? isCCAllowed)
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

        public ValidCountry Clone() 
        { 
            ValidCountry newValidCountry = new ValidCountry(
                this.CountryCode,
                this.CountryName,
                this.LongName,
                this.ShortName,
                this.CountryGroup,
                this.ZipCodeFlag,
                this.StatusFlag,
                this.Nationality,
                this.ShipFlag,
                this.ISOCode,
                this.PhoneCountryCode,
                this.OPFlag,
                this.UTCFlag,
                this.ZoneFlag,
                this.ComChequeFlag,
                this.Currency,
                this.IsCCAllowed);
            return newValidCountry;
        }
        #endregion

        #region properties
        private string _countryCode;
        public string CountryCode
        {
            get 
            { 
                return _countryCode;
            }
            set 
            { 
                if (value != null && value.Length > 3)
                    throw new ArgumentOutOfRangeException("Invalid value for CountryCode", value, value.ToString());
                _countryCode = value; 
            }
        }

        private string _countryName;
        public string CountryName
        {
            get 
            { 
                return _countryName;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for CountryName", value, value.ToString());
                _countryName = value; 
            }
        }

        private string _longName;
        public string LongName
        {
            get 
            { 
                return _longName;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for LongName", value, value.ToString());
                _longName = value; 
            }
        }

        private string _shortName;
        public string ShortName
        {
            get 
            { 
                return _shortName;
            }
            set 
            { 
                if (value != null && value.Length > 8)
                    throw new ArgumentOutOfRangeException("Invalid value for ShortName", value, value.ToString());
                _shortName = value; 
            }
        }

        private Byte _countryGroup;
        public Byte CountryGroup
        {
            get 
            { 
                return _countryGroup;
            }
            set 
            { 
                _countryGroup = value; 
            }
        }

        private string _zipCodeFlag;
        public string ZipCodeFlag
        {
            get 
            { 
                return _zipCodeFlag;
            }
            set 
            { 
                if (value != null && value.Length > 1)
                    throw new ArgumentOutOfRangeException("Invalid value for ZipCodeFlag", value, value.ToString());
                _zipCodeFlag = value; 
            }
        }

        private string _statusFlag;
        public string StatusFlag
        {
            get 
            { 
                return _statusFlag;
            }
            set 
            { 
                if (value != null && value.Length > 1)
                    throw new ArgumentOutOfRangeException("Invalid value for StatusFlag", value, value.ToString());
                _statusFlag = value; 
            }
        }

        private string _nationality;
        public string Nationality
        {
            get 
            { 
                return _nationality;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for Nationality", value, value.ToString());
                _nationality = value; 
            }
        }

        private Byte _shipFlag;
        public Byte ShipFlag
        {
            get 
            { 
                return _shipFlag;
            }
            set 
            { 
                _shipFlag = value; 
            }
        }

        private string _iSOCode;
        public string ISOCode
        {
            get 
            { 
                return _iSOCode;
            }
            set 
            { 
                if (value != null && value.Length > 3)
                    throw new ArgumentOutOfRangeException("Invalid value for ISOCode", value, value.ToString());
                _iSOCode = value; 
            }
        }

        private string _phoneCountryCode;
        public string PhoneCountryCode
        {
            get 
            { 
                return _phoneCountryCode;
            }
            set 
            { 
                if (value != null && value.Length > 3)
                    throw new ArgumentOutOfRangeException("Invalid value for PhoneCountryCode", value, value.ToString());
                _phoneCountryCode = value; 
            }
        }

        private bool _oPFlag;
        public bool OPFlag
        {
            get 
            { 
                return _oPFlag;
            }
            set 
            { 
                _oPFlag = value; 
            }
        }

        private bool _uTCFlag;
        public bool UTCFlag
        {
            get 
            { 
                return _uTCFlag;
            }
            set 
            { 
                _uTCFlag = value; 
            }
        }

        private Byte? _zoneFlag;
        public Byte? ZoneFlag
        {
            get 
            { 
                return _zoneFlag;
            }
            set 
            { 
                _zoneFlag = value; 
            }
        }

        private Byte _comChequeFlag;
        public Byte ComChequeFlag
        {
            get 
            { 
                return _comChequeFlag;
            }
            set 
            { 
                _comChequeFlag = value; 
            }
        }

        private string _currency;
        public string Currency
        {
            get 
            { 
                return _currency;
            }
            set 
            { 
                if (value != null && value.Length > 3)
                    throw new ArgumentOutOfRangeException("Invalid value for Currency", value, value.ToString());
                _currency = value; 
            }
        }

        private Byte? _isCCAllowed;
        public Byte? IsCCAllowed
        {
            get 
            { 
                return _isCCAllowed;
            }
            set 
            { 
                _isCCAllowed = value; 
            }
        }

        public string DefaultLookUpText
        {
            get { return this.CountryName; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects
        #endregion

        #region child collections
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all ValidCountry
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListValidCountry GetValidCountries()
        {
            return ValidCountry.GetValidCountries("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all ValidCountry
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListValidCountry GetValidCountries(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListValidCountry list_ValidCountry = null;
            string key = "Inventory_ValidCountry_GetValidCountry_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_ValidCountry = (ListValidCountry)data;
            }
            else
            {
                list_ValidCountry = ValidCountry.GetValidCountryListFromValidCountryDetailsList(SiteProvider.Inventory.GetValidCountries(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_ValidCountry);
            }
            return list_ValidCountry;
        }

        /// <summary>
        /// Returns the total number of ValidCountry
        /// </summary>
        public static int GetValidCountriesCount()
        {
            int ValidCountryCount = 0;
            string key = "Inventory_ValidCountry_GetValidCountriesCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                ValidCountryCount = (int)data;
            }
            else
            {
                ValidCountryCount = SiteProvider.Inventory.GetValidCountriesCount();
                BaseInventory.CacheData(key, ValidCountryCount);
            }
            return ValidCountryCount;
        }

        /// <summary>
        /// Returns the total number of ValidCountry
        /// </summary>
        public static string GetCountryCode(String countryName)
        {
            string ValidCountryCode = null;
            string key = "Inventory_ValidCountry_GetCountryCode";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                ValidCountryCode = (string)data;
            }
            else
            {
                ValidCountryCode = SiteProvider.Inventory.GetCoutryCode(countryName);
                BaseInventory.CacheData(key, ValidCountryCode);
            }
            return ValidCountryCode;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of ValidCountry filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ValidCountry GetValidCountryByID(string countryCode)
        {
            ValidCountry validCountryByID = null;
            string key = "Inventory_ValidCountry_GetValidCountryByID_" + countryCode.ToString();
        
            object data = BizObject.Cache[key];
            
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                validCountryByID = (ValidCountry)data;
            }
            else
            {
                validCountryByID = ValidCountry.GetValidCountryFromValidCountryDetails(SiteProvider.Inventory.GetValidCountryByID(countryCode));
                BaseInventory.CacheData(key, validCountryByID);
            }
            return validCountryByID;
        }
        
        
        /// <summary>
        /// Insert a ValidCountry
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertValidCountry(string countryCode, string countryName, string longName, string shortName, Byte countryGroup, string zipCodeFlag, string statusFlag, string nationality, Byte shipFlag, string iSOCode, string phoneCountryCode, bool oPFlag, bool uTCFlag, Byte? zoneFlag, Byte comChequeFlag, string currency, Byte? isCCAllowed)
        {
            int ret = SiteProvider.Inventory.InsertValidCountry(new ValidCountryDetails(
                countryCode,
                countryName,
                longName,
                shortName,
                countryGroup,
                zipCodeFlag,
                statusFlag,
                nationality,
                shipFlag,
                iSOCode,
                phoneCountryCode,
                oPFlag,
                uTCFlag,
                zoneFlag,
                comChequeFlag,
                currency,
                isCCAllowed));

            BizObject.PurgeCacheItems("Inventory_ValidCountry");
            return ret;
        }
        
        /// <summary>
        /// Update a ValidCountry
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateValidCountry(string countryCode, string countryName, string longName, string shortName, Byte countryGroup, string zipCodeFlag, string statusFlag, string nationality, Byte shipFlag, string iSOCode, string phoneCountryCode, bool oPFlag, bool uTCFlag, Byte? zoneFlag, Byte comChequeFlag, string currency, Byte? isCCAllowed)
        {
            return ValidCountry.UpdateValidCountry(new ValidCountry(
                countryCode,
                countryName,
                longName,
                shortName,
                countryGroup,
                zipCodeFlag,
                statusFlag,
                nationality,
                shipFlag,
                iSOCode,
                phoneCountryCode,
                oPFlag,
                uTCFlag,
                zoneFlag,
                comChequeFlag,
                currency,
                isCCAllowed));
        }

        /// <summary>
        /// Update a ValidCountry
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateValidCountry(ValidCountry validCountry)
        {
            bool ret = SiteProvider.Inventory.UpdateValidCountry(new ValidCountryDetails(
                validCountry.CountryCode,
                validCountry.CountryName,
                validCountry.LongName,
                validCountry.ShortName,
                validCountry.CountryGroup,
                validCountry.ZipCodeFlag,
                validCountry.StatusFlag,
                validCountry.Nationality,
                validCountry.ShipFlag,
                validCountry.ISOCode,
                validCountry.PhoneCountryCode,
                validCountry.OPFlag,
                validCountry.UTCFlag,
                validCountry.ZoneFlag,
                validCountry.ComChequeFlag,
                validCountry.Currency,
                validCountry.IsCCAllowed));

            BizObject.PurgeCacheItems("Inventory_ValidCountry");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a ValidCountry
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteValidCountry(string countryCode)
        {
            bool ret = SiteProvider.Inventory.DeleteValidCountry(countryCode);

            BizObject.PurgeCacheItems("Inventory_ValidCountry");
            return ret;
        }

        /// <summary>
        /// Returns a ValidCountry object filled with the data taken from the input ValidCountryDetails
        /// </summary>
        private static ValidCountry GetValidCountryFromValidCountryDetails(ValidCountryDetails validCountry)
        {
            return validCountry != null ? new ValidCountry(
                validCountry.CountryCode,
                validCountry.CountryName,
                validCountry.LongName,
                validCountry.ShortName,
                validCountry.CountryGroup,
                validCountry.ZipCodeFlag,
                validCountry.StatusFlag,
                validCountry.Nationality,
                validCountry.ShipFlag,
                validCountry.ISOCode,
                validCountry.PhoneCountryCode,
                validCountry.OPFlag,
                validCountry.UTCFlag,
                validCountry.ZoneFlag,
                validCountry.ComChequeFlag,
                validCountry.Currency,
                validCountry.IsCCAllowed) : null;
        }

        /// <summary>
        /// Returns a list of ValidCountry objects filled with the data taken from the input list of ValidCountryDetails
        /// </summary>
        internal static ListValidCountry GetValidCountryListFromValidCountryDetailsList(ValidCountryDetails.ListValidCountryDetails recordset)
        {
            ListValidCountry list_validCountry = new ListValidCountry();
            recordset.ForEach(delegate(ValidCountryDetails record)
            {
                list_validCountry.Add(ValidCountry.GetValidCountryFromValidCountryDetails(record));
            });
            return list_validCountry;
        }
        #endregion
    }
}