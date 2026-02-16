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
    public partial class Supplier : BaseInventory
    {
        #region ListSupplier custom collection
        public partial class ListSupplier : List<Supplier>
        {
            public ListSupplier () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<Supplier> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public Supplier() 
        {
        }

        public Supplier(string supplierID, string supplierName, int lastPONo, string contactPerson, string telNo, string faxNo, string email, string addr1, string addr2, string city, string state, string countryCode, string zipCode, string currency, Byte isMLAvailable, Byte isMInvAvailable, Byte isActive, Byte? isDummy, Byte? isShowDetail)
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
            this.IsMLAvailable = isMLAvailable;
            this.IsMInvAvailable = isMInvAvailable;
            this.IsActive = isActive;
            this.IsDummy = isDummy;
            this.IsShowDetail = isShowDetail;
        }

        public Supplier Clone() 
        { 
            Supplier newSupplier = new Supplier(
                this.SupplierID,
                this.SupplierName,
                this.LastPONo,
                this.ContactPerson,
                this.TelNo,
                this.FaxNo,
                this.Email,
                this.Addr1,
                this.Addr2,
                this.City,
                this.State,
                this.CountryCode,
                this.ZipCode,
                this.Currency,
                this.IsMLAvailable,
                this.IsMInvAvailable,
                this.IsActive,
                this.IsDummy,
                this.IsShowDetail);
            return newSupplier;
        }
        #endregion

        #region properties
        private string _supplierID;
        public string SupplierID
        {
            get 
            { 
                return _supplierID;
            }
            set 
            { 
                if (value != null && value.Length > 10)
                    throw new ArgumentOutOfRangeException("Invalid value for SupplierID", value, value.ToString());
                _supplierID = value; 
            }
        }

        private string _supplierName;
        public string SupplierName
        {
            get 
            { 
                return _supplierName;
            }
            set 
            { 
                if (value != null && value.Length > 200)
                    throw new ArgumentOutOfRangeException("Invalid value for SupplierName", value, value.ToString());
                _supplierName = value; 
            }
        }


        private int _lastPONo;
        public int LastPONo
        {
            get 
            { 
                return _lastPONo;
            }
            set 
            { 
                _lastPONo = value; 
            }
        }

        private string _contactPerson;
        public string ContactPerson
        {
            get 
            { 
                return _contactPerson;
            }
            set 
            { 
                if (value != null && value.Length > 200)
                    throw new ArgumentOutOfRangeException("Invalid value for ContactPerson", value, value.ToString());
                _contactPerson = value; 
            }
        }

        private string _telNo;
        public string TelNo
        {
            get 
            { 
                return _telNo;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for TelNo", value, value.ToString());
                _telNo = value; 
            }
        }

        private string _faxNo;
        public string FaxNo
        {
            get 
            { 
                return _faxNo;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for FaxNo", value, value.ToString());
                _faxNo = value; 
            }
        }

        private string _email;
        public string Email
        {
            get 
            { 
                return _email;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for Email", value, value.ToString());
                _email = value; 
            }
        }

        private string _addr1;
        public string Addr1
        {
            get 
            { 
                return _addr1;
            }
            set 
            { 
                if (value != null && value.Length > 120)
                    throw new ArgumentOutOfRangeException("Invalid value for Addr1", value, value.ToString());
                _addr1 = value; 
            }
        }

        private string _addr2;
        public string Addr2
        {
            get 
            { 
                return _addr2;
            }
            set 
            { 
                if (value != null && value.Length > 120)
                    throw new ArgumentOutOfRangeException("Invalid value for Addr2", value, value.ToString());
                _addr2 = value; 
            }
        }

        private string _city;
        public string City
        {
            get 
            { 
                return _city;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for City", value, value.ToString());
                _city = value; 
            }
        }

        private string _state;
        public string State
        {
            get 
            { 
                return _state;
            }
            set 
            { 
                if (value != null && value.Length > 40)
                    throw new ArgumentOutOfRangeException("Invalid value for State", value, value.ToString());
                _state = value; 
            }
        }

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

        private string _zipCode;
        public string ZipCode
        {
            get 
            { 
                return _zipCode;
            }
            set 
            { 
                if (value != null && value.Length > 20)
                    throw new ArgumentOutOfRangeException("Invalid value for ZipCode", value, value.ToString());
                _zipCode = value; 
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

        private Byte _isMLAvailable;
        public Byte IsMLAvailable
        {
            get 
            { 
                return _isMLAvailable;
            }
            set 
            { 
                _isMLAvailable = value; 
            }
        }

        private Byte _isMInvAvailable;
        public Byte IsMInvAvailable
        {
            get 
            { 
                return _isMInvAvailable;
            }
            set 
            { 
                _isMInvAvailable = value; 
            }
        }

        private Byte _isActive;
        public Byte IsActive
        {
            get 
            { 
                return _isActive;
            }
            set 
            { 
                _isActive = value; 
            }
        }

        private Byte? _isDummy;
        public Byte? IsDummy
        {
            get 
            { 
                return _isDummy;
            }
            set 
            { 
                _isDummy = value; 
            }
        }

        private Byte? _isShowDetail;
        public Byte? IsShowDetail
        {
            get 
            { 
                return _isShowDetail;
            }
            set 
            { 
                _isShowDetail = value; 
            }
        }

         public string DefaultLookUpText
        {
            get { return this.SupplierName; }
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
        /// Returns a collection with all Supplier
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListSupplier GetSuppliers()
        {
            return Supplier.GetSuppliers("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Supplier
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListSupplier GetSuppliers(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListSupplier list_Supplier = null;
            string key = "Inventory_Supplier_GetSuppliers_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (data != null)
            {
                list_Supplier = (ListSupplier)data;
            }
            else
            {
                list_Supplier = Supplier.GetSupplierListFromSupplierDetailsList(SiteProvider.Inventory.GetSuppliers(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_Supplier);
            }
            return list_Supplier;
        }

        /// <summary>
        /// Returns the total number of Supplier
        /// </summary>
        public static int GetSuppliersCount()
        {
            int SupplierCount = 0;
            string key = "Inventory_Supplier_GetSuppliersCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                SupplierCount = (int)data;
            }
            else
            {
                SupplierCount = SiteProvider.Inventory.GetSuppliersCount();
                BaseInventory.CacheData(key, SupplierCount);
            }
            return SupplierCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of Supplier filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static Supplier GetSupplierByID(string supplierID)
        {
            Supplier supplierByID = null;
            string key = "Inventory_Supplier_GetSupplierByID_" + supplierID.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                supplierByID = (Supplier)data;
            }
            else
            {
                supplierByID = Supplier.GetSupplierFromSupplierDetails(SiteProvider.Inventory.GetSupplierByID(supplierID));
                BaseInventory.CacheData(key, supplierByID);
            }
            return supplierByID;
        }
        
        
        /// <summary>
        /// Insert a Supplier
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSupplier(string supplierID, string supplierName, int lastPONo, string contactPerson, string telNo, string faxNo, string email, string addr1, string addr2, string city, string state, string countryCode, string zipCode, string currency, Byte isMLAvailable, Byte isMInvAvailable, Byte isActive, Byte? isDummy, Byte? isShowDetail)
        {//Amend by raymond chiu on 2010-Jan-05
            int ret = SiteProvider.Inventory.InsertSupplier(new SupplierDetails(
                supplierID,
                supplierName,
                lastPONo,
                contactPerson,
                telNo,
                faxNo,
                email,
                addr1,
                addr2,
                city,
                state,
                countryCode,
                zipCode,
                currency,
                //isMLAvailable,
                //isMInvAvailable,
                isActive
                //isDummy,
                //isShowDetail
                ));

            BizObject.PurgeCacheItems("Inventory_Supplier");
            return ret;
        }
        //Amend by raymond chiu on 04-JAn-2010
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSupplier(Supplier supplier)
        {
            //Amend by raymond chiu on 2010-Jan-05
            int ret = SiteProvider.Inventory.InsertSupplier(new SupplierDetails(
                supplier.SupplierID,
                supplier.SupplierName,
                supplier.LastPONo,
                supplier.ContactPerson,
                supplier.TelNo,
                supplier.FaxNo,
                supplier.Email,
                supplier.Addr1,
                supplier.Addr2,
                supplier.City,
                supplier.State,
                supplier.CountryCode,
                supplier.ZipCode,
                supplier.Currency,
                //supplier.IsMLAvailable,
                //supplier.IsMInvAvailable,
                supplier.IsActive
                //supplier.IsDummy,
                //supplier.IsShowDetail
                ));

            BizObject.PurgeCacheItems("Inventory_Supplier");
            return ret;
        }
        /// <summary>
        /// Update a Supplier
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        //Amend by raymond chiu on 2010-Jan-05
        //public static bool UpdateSupplier(string supplierID, string supplierName, int lastPONo, string contactPerson, string telNo, string faxNo, string email, string addr1, string addr2, string city, string state, string countryCode, string zipCode, string currency, Byte isActive)
        public static bool UpdateSupplier(string supplierID, string supplierName, int lastPONo, string contactPerson, string telNo, string faxNo, string email, string addr1, string addr2, string city, string state, string countryCode, string zipCode, string currency, Byte isMLAvailable, Byte isMInvAvailable, Byte isActive, Byte? isDummy, Byte? isShowDetail)
        {
            //Amend by raymond chiu on 2010-Jan-05
            return Supplier.UpdateSupplier(new Supplier(
                supplierID,
                supplierName,
                lastPONo,
                contactPerson,
                telNo,
                faxNo,
                email,
                addr1,
                addr2,
                city,
                state,
                countryCode,
                zipCode,
                currency,
                isMLAvailable,
                isMInvAvailable,
                isActive,
                isDummy,
                isShowDetail
                ));
        }

        /// <summary>
        /// Update a Supplier
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateSupplier(Supplier supplier)
        {
            //Amend by raymond chiu on 2010-Jan-05
            bool ret = SiteProvider.Inventory.UpdateSupplier(new SupplierDetails(
                supplier.SupplierID,
                supplier.SupplierName,
                supplier.LastPONo,
                supplier.ContactPerson,
                supplier.TelNo,
                supplier.FaxNo,
                supplier.Email,
                supplier.Addr1,
                supplier.Addr2,
                supplier.City,
                supplier.State,
                supplier.CountryCode,
                supplier.ZipCode,
                supplier.Currency,
                //supplier.IsMLAvailable,
                //supplier.IsMInvAvailable,
                supplier.IsActive
                //supplier.IsDummy,
                //supplier.IsShowDetail
                ));

            BizObject.PurgeCacheItems("Update_Supplier");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a Supplier
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteSupplier(string supplierID)
        {
            bool ret = SiteProvider.Inventory.DeleteSupplier(supplierID);

            BizObject.PurgeCacheItems("Delete_Supplier");
            return ret;
        }

        /// <summary>
        /// Returns a Supplier object filled with the data taken from the input SupplierDetails
        /// </summary>
        private static Supplier GetSupplierFromSupplierDetails(SupplierDetails supplier)
        {
            return supplier != null ? new Supplier(
                supplier.SupplierID,
                supplier.SupplierName,
                supplier.LastPONo,
                supplier.ContactPerson,
                supplier.TelNo,
                supplier.FaxNo,
                supplier.Email,
                supplier.Addr1,
                supplier.Addr2,
                supplier.City,
                supplier.State,
                supplier.CountryCode,
                supplier.ZipCode,
                supplier.Currency,
                supplier.IsMLAvailable,
                supplier.IsMInvAvailable,
                supplier.IsActive,
                supplier.IsDummy,
                supplier.IsShowDetail) : null;
        }

        /// <summary>
        /// Returns a list of Supplier objects filled with the data taken from the input list of SupplierDetails
        /// </summary>
        internal static ListSupplier GetSupplierListFromSupplierDetailsList(SupplierDetails.ListSupplierDetails recordset)
        {
            ListSupplier list_supplier = new ListSupplier();
            recordset.ForEach(delegate(SupplierDetails record)
            {
                list_supplier.Add(Supplier.GetSupplierFromSupplierDetails(record));
            });
            return list_supplier;
        }
        #endregion
    }
}