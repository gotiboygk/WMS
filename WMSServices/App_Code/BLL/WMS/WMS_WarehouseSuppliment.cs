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
using QI.BLL.Inventory;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class WarehouseSuppliment : BaseWMS
    {
        #region ListWarehouseSuppliment custom collection
        public partial class ListWarehouseSuppliment : List<WarehouseSuppliment>
        {
            public ListWarehouseSuppliment () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<WarehouseSuppliment> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public WarehouseSuppliment() 
        {
            this.Inventories = new BLL.WMS.Inventory.ListInventory();
            this.ProductTransactions = new BLL.WMS.ProductTransaction.ListProductTransaction();
            this.StockLevels = new BLL.WMS.StockLevel.ListStockLevel();
            this.WarehouseUsers = new BLL.WMS.WarehouseUser.ListWarehouseUser();
        }

        public WarehouseSuppliment(Int64 warehouseSupplID, int? warehouseID, string contactNo1,
            string contactNo2, string fax, string email, string address, int? personIncharge,
            int? updatedBy, DateTime? updatedDate, string memo1, string memo2, string memo3, int? warehouseTypeID)
        {
            this.WarehouseSupplID = warehouseSupplID;
            this.WarehouseID = warehouseID;
            this.ContactNo1 = contactNo1;
            this.ContactNo2 = contactNo2;
            this.Fax = fax;
            this.Email = email;
            this.Address = address;
            this.PersonIncharge = personIncharge;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.Memo1 = memo1;
            this.Memo2 = memo2;
            this.Memo3 = memo3;
            this.WarehouseTypeID = warehouseTypeID;

        }

        public WarehouseSuppliment Clone() 
        { 
            WarehouseSuppliment newWarehouseSuppliment = new WarehouseSuppliment(
                this.WarehouseSupplID,
                this.WarehouseID,
                this.ContactNo1,
                this.ContactNo2,
                this.Fax,
                this.Email,
                this.Address,
                this.PersonIncharge,
                this.UpdatedBy,
                this.UpdatedDate,
                this.Memo1,
                this.Memo2,
                this.Memo3,
                this.WarehouseTypeID);
            newWarehouseSuppliment.Inventories = this.Inventories;
            newWarehouseSuppliment.ProductTransactions = this.ProductTransactions;
            newWarehouseSuppliment.StockLevels = this.StockLevels;
            newWarehouseSuppliment.WarehouseUsers = this.WarehouseUsers;
            return newWarehouseSuppliment;
        }
        #endregion

        #region properties
        private Int64 _warehouseSupplID;
        public Int64 WarehouseSupplID
        {
            get 
            { 
                return _warehouseSupplID;
            }
            set 
            { 
                _warehouseSupplID = value; 
            }
        }

        private int? _warehouseID;
        public int? WarehouseID
        {
            get 
            { 
                return _warehouseID;
            }
            set 
            { 
                _warehouseID = value; 
            }
        }

        private string _contactNo1;
        public string ContactNo1
        {
            get 
            { 
                return _contactNo1;
            }
            set 
            { 
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for ContactNo1", value, value.ToString());
                _contactNo1 = value; 
            }
        }

        private string _contactNo2;
        public string ContactNo2
        {
            get 
            { 
                return _contactNo2;
            }
            set 
            { 
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for ContactNo2", value, value.ToString());
                _contactNo2 = value; 
            }
        }

        private string _fax;
        public string Fax
        {
            get 
            { 
                return _fax;
            }
            set 
            { 
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for Fax", value, value.ToString());
                _fax = value; 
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
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for Email", value, value.ToString());
                _email = value; 
            }
        }

        private string _address;
        public string Address
        {
            get 
            { 
                return _address;
            }
            set 
            { 
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Address", value, value.ToString());
                _address = value; 
            }
        }

        private string _memo1;
        public string Memo1
        {
            get
            {
                return _memo1;
            }
            set
            {
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Memo1", value, value.ToString());
                _memo1 = value;
            }
        }

        private string _memo2;
        public string Memo2
        {
            get
            {
                return _memo2;
            }
            set
            {
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Memo2", value, value.ToString());
                _memo2 = value;
            }
        }

        private string _memo3;
        public string Memo3
        {
            get
            {
                return _memo3;
            }
            set
            {
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Memo3", value, value.ToString());
                _memo3 = value;
            }
        }

        private int? _warehouseTypeID;
        public int? WarehouseTypeID
        {
            get
            {
                return _warehouseTypeID;
            }
            set
            {
                _warehouseTypeID = value;
            }
        }


        private int? _personIncharge;
        public int? PersonIncharge
        {
            get 
            { 
                return _personIncharge;
            }
            set 
            { 
                _personIncharge = value; 
            }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get 
            { 
                return _updatedBy;
            }
            set 
            { 
                _updatedBy = value; 
            }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get 
            { 
                return _updatedDate;
            }
            set 
            { 
                _updatedDate = value; 
            }
        }

        private string _warehouseName = null;
        public string WarehouseName
        {
            get
            {
                if (_warehouseName == null)
                {
                    try
                    {
                        _warehouseName = ValidWareHouseByWarehouseID.DefaultLookUpText;
                    }
                    catch
                    {
                        _warehouseName = "NOT AVAILABLE";
                    }

                }

                return _warehouseName;
            }
            set { }
        }

        public string DefaultLookUpText
        {
            get { return this.WarehouseName; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        [XmlIgnore]
        public BLL.WMS.Inventory.ListInventory Inventories { get; set; }
        [XmlIgnore]
        public BLL.WMS.ProductTransaction.ListProductTransaction ProductTransactions { get; set; }
        [XmlIgnore]
        public BLL.WMS.StockLevel.ListStockLevel StockLevels { get; set; }
        [XmlIgnore]
        public BLL.WMS.WarehouseUser.ListWarehouseUser WarehouseUsers { get; set; }
        #endregion

        #region parent objects

        private User _userUpdatedBy = null;       
        public User UserByUpdatedBy
        {
            get {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
            set { }
        }

        private User _userPersonIncharge = null;
        public User UserByPersonIncharge
        {
            get
            {
                if (_userPersonIncharge == null && this.PersonIncharge != null)
                    _userPersonIncharge = User.GetUserByID((int)this.PersonIncharge);
                return _userPersonIncharge;
            }
            set { }
        }

        private BLL.Inventory.ValidWareHouse _validwarehouseWarehouseID = null;
        public BLL.Inventory.ValidWareHouse ValidWareHouseByWarehouseID
        {
            get {
                if (_validwarehouseWarehouseID == null && this.WarehouseID != null)
                    _validwarehouseWarehouseID = BLL.Inventory.ValidWareHouse.GetValidWareHouseByID((int)this.WarehouseID);
                return _validwarehouseWarehouseID;
            }
            set { }
        }

        private WarehouseType _warehousetypeWarehouseTypeID = null;
        public WarehouseType WarehouseTypeByWarehouseTypeID
        {
            get
            {
                if (_warehousetypeWarehouseTypeID == null && this.WarehouseTypeID != null)
                    _warehousetypeWarehouseTypeID = WarehouseType.GetWarehouseTypeByID((int)this.WarehouseTypeID);
                return _warehousetypeWarehouseTypeID;
            }
            set { }
        }
        #endregion

        #region child collections

        private BLL.WMS.Inventory.ListInventory _inventoriesWarehouseSupplimentID = null;
        [XmlIgnore]
        public BLL.WMS.Inventory.ListInventory InventoriesByWarehouseSupplimentID
        {
            get
            {
                if (_inventoriesWarehouseSupplimentID == null)
                    _inventoriesWarehouseSupplimentID = BLL.WMS.Inventory.GetInventoriesWarehouseSupplimentID(this.WarehouseSupplID);
                return _inventoriesWarehouseSupplimentID;
            }
        }

        private BLL.WMS.ProductTransaction.ListProductTransaction _producttransactionsWarehouseSupplimentID = null;
        [XmlIgnore]
        public BLL.WMS.ProductTransaction.ListProductTransaction ProductTransactionsByWarehouseSupplimentID
        {
            get
            {
                if (_producttransactionsWarehouseSupplimentID == null)
                    _producttransactionsWarehouseSupplimentID = BLL.WMS.ProductTransaction.GetProductTransactionsWarehouseSupplimentID(this.WarehouseSupplID);
                return _producttransactionsWarehouseSupplimentID;
            }
        }

        private BLL.WMS.StockLevel.ListStockLevel _stocklevelsWarehouseID = null;
        [XmlIgnore]
        public BLL.WMS.StockLevel.ListStockLevel StockLevelsByWarehouseID
        {
            get
            {
                if (_stocklevelsWarehouseID == null)
                    _stocklevelsWarehouseID = BLL.WMS.StockLevel.GetStockLevelsWarehouseID(this.WarehouseSupplID);
                return _stocklevelsWarehouseID;
            }
        }

        private BLL.WMS.WarehouseUser.ListWarehouseUser _warehouseusersWarehouseID = null;
        [XmlIgnore]
        public BLL.WMS.WarehouseUser.ListWarehouseUser WarehouseUsersByWarehouseID
        {
            get
            {
                if (_warehouseusersWarehouseID == null)
                    _warehouseusersWarehouseID = BLL.WMS.WarehouseUser.GetWarehouseUsersWarehouseID(this.WarehouseSupplID);
                return _warehouseusersWarehouseID;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with All WarehouseSupplement
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWarehouseSuppliment GetWarehouseSuppliments()
        {
            return WarehouseSuppliment.GetWarehouseSuppliments("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with All WarehouseSupplement
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWarehouseSuppliment GetWarehouseSuppliments(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWarehouseSuppliment list_WarehouseSuppliment = null;
            string key = "WMS_WarehouseSuppliment_GetWarehouseSuppliment_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WarehouseSuppliment = (ListWarehouseSuppliment)data;
            }
            else
            {
                list_WarehouseSuppliment = WarehouseSuppliment.GetWarehouseSupplimentListFromWarehouseSupplimentDetailsList(SiteProvider.WMS.GetWarehouseSuppliments(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WarehouseSuppliment);
            }
            return list_WarehouseSuppliment;
        }

        /// <summary>
        /// Returns the total number of WarehouseSuppliment
        /// </summary>
        /// 
        public static string GetSAPLocation(Int64 WarehouseSupplimentID)
        {
            return SiteProvider.WMS.GetSAPLocation(WarehouseSupplimentID);
        }

        public static int GetWarehouseSupplimentsCount()
        {
            int WarehouseSupplimentCount = 0;
            string key = "WMS_WarehouseSuppliment_GetWarehouseSupplimentsCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WarehouseSupplimentCount = (int)data;
            }
            else
            {
                WarehouseSupplimentCount = SiteProvider.WMS.GetWarehouseSupplimentsCount();
                BaseWMS.CacheData(key, WarehouseSupplimentCount);
            }
            return WarehouseSupplimentCount;
        }


        /// <summary>
        /// Returns a collection with All WarehouseSupplement asigned to user
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWarehouseSuppliment GetWarehouseSuppliments(int userID)
        {
            return WarehouseSuppliment.GetWarehouseSuppliments(userID, "", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with All WarehouseSupplement assigned to a User
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWarehouseSuppliment GetWarehouseSuppliments(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWarehouseSuppliment list_WarehouseSuppliment = null;
            string key = "WMS_WarehouseSuppliment_GetWarehouseSuppliment_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WarehouseSuppliment = (ListWarehouseSuppliment)data;
            }
            else
            {
                list_WarehouseSuppliment = WarehouseSuppliment.GetWarehouseSupplimentListFromWarehouseSupplimentDetailsList(SiteProvider.WMS.GetWarehouseSuppliments(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WarehouseSuppliment);
            }
            return list_WarehouseSuppliment;
        }

        /// <summary>
        /// Returns the total number of WarehouseSuppliment assigned to a User
        /// </summary>
        public static int GetWarehouseSupplimentsCount(int userID)
        {
            int WarehouseSupplimentCount = 0;
            string key = "WMS_WarehouseSuppliment_GetWarehouseSupplimentsCount_" + userID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WarehouseSupplimentCount = (int)data;
            }
            else
            {
                WarehouseSupplimentCount = SiteProvider.WMS.GetWarehouseSupplimentsCount(userID);
                BaseWMS.CacheData(key, WarehouseSupplimentCount);
            }
            return WarehouseSupplimentCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with All WarehouseSupplement by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWarehouseSuppliment GetWarehouseSupplimentsUpdatedBy(int userID)
        {
            return WarehouseSuppliment.GetWarehouseSupplimentsUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWarehouseSuppliment GetWarehouseSupplimentsUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWarehouseSuppliment list_WMS_WarehouseSuppliment = null;

            string key = "WMS_WarehouseSupplimentGetWarehouseSupplimentsUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_WarehouseSuppliment = (ListWarehouseSuppliment)data;
            }
            else
            {
                list_WMS_WarehouseSuppliment = WarehouseSuppliment.GetWarehouseSupplimentListFromWarehouseSupplimentDetailsList(SiteProvider.WMS.GetWarehouseSupplimentsUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_WarehouseSuppliment);
            }
            return list_WMS_WarehouseSuppliment;
        }

        /// <summary>
        /// Returns the total number of WarehouseSuppliment
        /// </summary>
        public static int GetWarehouseSupplimentsUpdatedByCount(int userID)
        {
            int WarehouseSupplimentCount = 0;
            string key = "WMS_WarehouseSupplimentGetWarehouseSupplimentsUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WarehouseSupplimentCount = (int)data;
            }
            else
            {
                WarehouseSupplimentCount = SiteProvider.WMS.GetWarehouseSupplimentsUpdatedByCount(userID);
                BaseWMS.CacheData(key, WarehouseSupplimentCount);
            }
            return WarehouseSupplimentCount;
        }

        /// <summary>
        ///  Returns a collection with All WarehouseSupplement by PersonIncharge
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWarehouseSuppliment GetWarehouseSupplimentsPersonIncharge(int userID)
        {
            return WarehouseSuppliment.GetWarehouseSupplimentsPersonIncharge(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWarehouseSuppliment GetWarehouseSupplimentsPersonIncharge(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWarehouseSuppliment list_WMS_WarehouseSuppliment = null;

            string key = "WMS_WarehouseSupplimentGetWarehouseSupplimentsPersonInchargeUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_WarehouseSuppliment = (ListWarehouseSuppliment)data;
            }
            else
            {
                list_WMS_WarehouseSuppliment = WarehouseSuppliment.GetWarehouseSupplimentListFromWarehouseSupplimentDetailsList(SiteProvider.WMS.GetWarehouseSupplimentsPersonIncharge(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_WarehouseSuppliment);
            }
            return list_WMS_WarehouseSuppliment;
        }

        /// <summary>
        /// Returns the total number of WarehouseSuppliment
        /// </summary>
        public static int GetWarehouseSupplimentsPersonInchargeCount(int userID)
        {
            int WarehouseSupplimentCount = 0;
            string key = "WMS_WarehouseSupplimentGetWarehouseSupplimentsPersonInchargeUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WarehouseSupplimentCount = (int)data;
            }
            else
            {
                WarehouseSupplimentCount = SiteProvider.WMS.GetWarehouseSupplimentsPersonInchargeCount(userID);
                BaseWMS.CacheData(key, WarehouseSupplimentCount);
            }
            return WarehouseSupplimentCount;
        }

        /// <summary>
        ///  Returns a collection with All WarehouseSupplement by WarehouseID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWarehouseSuppliment GetWarehouseSupplimentsWarehouseID(int wareHouseID)
        {
            return WarehouseSuppliment.GetWarehouseSupplimentsWarehouseID(wareHouseID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWarehouseSuppliment GetWarehouseSupplimentsWarehouseID(int wareHouseID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWarehouseSuppliment list_WMS_WarehouseSuppliment = null;

            string key = "WMS_WarehouseSupplimentGetWarehouseSupplimentsWarehouseIDWareHouseID_" + wareHouseID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_WarehouseSuppliment = (ListWarehouseSuppliment)data;
            }
            else
            {
                list_WMS_WarehouseSuppliment = WarehouseSuppliment.GetWarehouseSupplimentListFromWarehouseSupplimentDetailsList(SiteProvider.WMS.GetWarehouseSupplimentsWarehouseID(wareHouseID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_WarehouseSuppliment);
            }
            return list_WMS_WarehouseSuppliment;
        }

        /// <summary>
        /// Returns the total number of WarehouseSuppliment
        /// </summary>
        public static int GetWarehouseSupplimentsWarehouseIDCount(int wareHouseID)
        {
            int WarehouseSupplimentCount = 0;
            string key = "WMS_WarehouseSupplimentGetWarehouseSupplimentsWarehouseIDWareHouseID_" + wareHouseID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WarehouseSupplimentCount = (int)data;
            }
            else
            {
                WarehouseSupplimentCount = SiteProvider.WMS.GetWarehouseSupplimentsWarehouseIDCount(wareHouseID);
                BaseWMS.CacheData(key, WarehouseSupplimentCount);
            }
            return WarehouseSupplimentCount;
        }



        /// <summary>
        ///  Returns a collection with All WarehouseSupplement by WarehouseTypeID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWarehouseSuppliment GetWarehouseSupplimentsWarehouseTypeID(int warehouseTypeID)
        {
            return WarehouseSuppliment.GetWarehouseSupplimentsWarehouseTypeID(warehouseTypeID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWarehouseSuppliment GetWarehouseSupplimentsWarehouseTypeID(int warehouseTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWarehouseSuppliment list_WMS_WarehouseSuppliment = null;

            string key = "WMS_WarehouseSupplimentGetWarehouseSupplimentsWarehouseTypeIDWarehouseTypeID_" + warehouseTypeID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_WarehouseSuppliment = (ListWarehouseSuppliment)data;
            }
            else
            {
                list_WMS_WarehouseSuppliment = WarehouseSuppliment.GetWarehouseSupplimentListFromWarehouseSupplimentDetailsList(SiteProvider.WMS.GetWarehouseSupplimentsWarehouseTypeID(warehouseTypeID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_WarehouseSuppliment);
            }
            return list_WMS_WarehouseSuppliment;
        }

        /// <summary>
        /// Returns the total number of WarehouseSuppliment
        /// </summary>
        public static int GetWarehouseSupplimentsWarehouseTypeIDCount(int warehouseTypeID)
        {
            int WarehouseSupplimentCount = 0;
            string key = "WMS_WarehouseSupplimentGetWarehouseSupplimentsWarehouseTypeIDWarehouseTypeID_" + warehouseTypeID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WarehouseSupplimentCount = (int)data;
            }
            else
            {
                WarehouseSupplimentCount = SiteProvider.WMS.GetWarehouseSupplimentsWarehouseTypeIDCount(warehouseTypeID);
                BaseWMS.CacheData(key, WarehouseSupplimentCount);
            }
            return WarehouseSupplimentCount;
        }

        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of WarehouseSuppliment filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static WarehouseSuppliment GetWarehouseSupplimentByID(Int64 warehouseSupplID)
        {
            WarehouseSuppliment wMS_WarehouseSupplimentByID = null;
            string key = "WMS_WarehouseSuppliment_GetWarehouseSupplimentByID_" + warehouseSupplID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_WarehouseSupplimentByID = (WarehouseSuppliment)data;
            }
            else
            {
                wMS_WarehouseSupplimentByID = WarehouseSuppliment.GetWarehouseSupplimentFromWarehouseSupplimentDetails(SiteProvider.WMS.GetWarehouseSupplimentByID(warehouseSupplID));
                BaseWMS.CacheData(key, wMS_WarehouseSupplimentByID);
            }
            return wMS_WarehouseSupplimentByID;
        }

        /// <summary>
        /// Insert a WarehouseSuppliment and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertWarehouseSuppliment(WarehouseSuppliment warehousesuppliment)
        {
            int warehousesupplid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            // insert the master WarehouseSuppliment
            /* 
               we plug the warehousesupplid variable into 
               any child instance where WarehouseSupplID is required
            */
            try
            {
                TransManager.BeginTransaction();

                warehousesupplid = SiteProvider.WMS.InsertWarehouseSuppliment(new WarehouseSupplimentDetails(
                0,
                warehousesuppliment.WarehouseID,
                warehousesuppliment.ContactNo1,
                warehousesuppliment.ContactNo2,
                warehousesuppliment.Fax,
                warehousesuppliment.Email,
                warehousesuppliment.Address,
                warehousesuppliment.PersonIncharge,
                warehousesuppliment.UpdatedBy,
                warehousesuppliment.UpdatedDate,
                warehousesuppliment.Memo1,
                warehousesuppliment.Memo2,
                warehousesuppliment.Memo3,
                warehousesuppliment.WarehouseTypeID));

                // insert the child Inventory
                foreach (BLL.WMS.Inventory item in warehousesuppliment.Inventories)
                {
                    InventoryDetails inventory = new InventoryDetails(
                        item.LMID,
                        item.ProductSupplimentID,
                        item.Quantity,
                        item.ReservedQuantity,
                        item.UOM,
                        item.BatchNo,
                        item.LocationID,
                        item.StockTypeID,
                        item.SubStockTypeID,
                        item.PutawayDate,
                        item.Status,
                        item.WarehouseSupplimentID,
                        item.UpdatedBy,
                        item.Updatedate,
                        item.OrderLineID,
                        item.AuditID,
                        item.LotNo,
                        item.ExpiryDate);
                    SiteProvider.WMS.InsertInventory(inventory);
                }

                // insert the child ProductTransaction
                foreach (BLL.WMS.ProductTransaction item in warehousesuppliment.ProductTransactions)
                {
                    ProductTransactionDetails producttransaction = new ProductTransactionDetails(
                        item.TransactionID,
                        item.LMID,
                        item.Quantity,
                        item.TransactionDate,
                        item.FromLocation,
                        item.ToLocation,
                        item.TransTypeID,
                        item.OrderHeaderID,
                        item.WarehouseSupplimentID,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.TransactionNo);
                    SiteProvider.WMS.InsertProductTransaction(producttransaction);
                }

                // insert the child StockLevel
                foreach (BLL.WMS.StockLevel item in warehousesuppliment.StockLevels)
                {
                    StockLevelDetails stocklevel = new StockLevelDetails(
                        item.ProductID,
                        item.WarehouseID,
                        item.QtyLevel,
                        item.AlertTypeID,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertStockLevel(stocklevel);
                }

                // insert the child WarehouseUser
                foreach (BLL.WMS.WarehouseUser item in warehousesuppliment.WarehouseUsers)
                {
                    WarehouseUserDetails warehouseuser = new WarehouseUserDetails(
                        item.WarehouseID,
                        item.UserID,
                        item.RoleID,
                        item.IsPopMsgAllowed,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertWarehouseUser(warehouseuser);
                }

                TransManager.CommitTransaction();

                BizObject.PurgeCacheItems("WMS_Inventory");
                BizObject.PurgeCacheItems("WMS_ProductTransaction");
                BizObject.PurgeCacheItems("WMS_StockLevel");
                BizObject.PurgeCacheItems("WMS_WarehouseUser");
                BizObject.PurgeCacheItems("WMS_WarehouseSuppliment");
            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
            /////scope.Complete();
            ///// }
            return warehousesupplid;
        }

        /// <summary>
        /// Insert a WarehouseSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertWarehouseSuppliment(int? warehouseID, string contactNo1, string contactNo2,
            string fax, string email, string address, int? personIncharge, int? updatedBy,
            DateTime? updatedDate, string memo1, string memo2, string memo3, int? warehouseTypeID)
        {
            int ret = SiteProvider.WMS.InsertWarehouseSuppliment(new WarehouseSupplimentDetails(
                0,
                warehouseID,
                contactNo1,
                contactNo2,
                fax,
                email,
                address,
                personIncharge,
                updatedBy,
                updatedDate,
                memo1,
                memo2,
                memo3,
                warehouseTypeID));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Warehouse_Supplement),
                    updatedBy, "Warehouse Suppliment", Actions.Add.ToString(),
                    "Warehouse# " + warehouseID.ToString() + " has been Added.");
            }

            BizObject.PurgeCacheItems("WMS_WarehouseSuppliment");
            return ret;
        }

        /// <summary>
        /// Update a WarehouseSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateWarehouseSuppliment(Int64 warehouseSupplID, int? warehouseID,
            string contactNo1, string contactNo2, string fax, string email, string address,
            int? personIncharge, int? updatedBy, DateTime? updatedDate, string memo1, string memo2, string memo3,
             int? warehouseTypeID)
        {
            return WarehouseSuppliment.UpdateWarehouseSuppliment(new WarehouseSuppliment(
                warehouseSupplID,
                warehouseID,
                contactNo1,
                contactNo2,
                fax,
                email,
                address,
                personIncharge,
                updatedBy,
                updatedDate,
                memo1,
                memo2,
                memo3,
                warehouseTypeID));
        }

        /// <summary>
        /// Update a WarehouseSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateWarehouseSuppliment(WarehouseSuppliment wMS_WarehouseSuppliment)
        {
            bool ret = SiteProvider.WMS.UpdateWarehouseSuppliment(new WarehouseSupplimentDetails(
                wMS_WarehouseSuppliment.WarehouseSupplID,
                wMS_WarehouseSuppliment.WarehouseID,
                wMS_WarehouseSuppliment.ContactNo1,
                wMS_WarehouseSuppliment.ContactNo2,
                wMS_WarehouseSuppliment.Fax,
                wMS_WarehouseSuppliment.Email,
                wMS_WarehouseSuppliment.Address,
                wMS_WarehouseSuppliment.PersonIncharge,
                wMS_WarehouseSuppliment.UpdatedBy,
                wMS_WarehouseSuppliment.UpdatedDate,
                wMS_WarehouseSuppliment.Memo1,
                wMS_WarehouseSuppliment.Memo2,
                wMS_WarehouseSuppliment.Memo3,
                wMS_WarehouseSuppliment.WarehouseTypeID));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Warehouse_Supplement),
                    wMS_WarehouseSuppliment.UpdatedBy, "Warehouse Suppliment", Actions.Update.ToString(),
                    "Warehouse# " + wMS_WarehouseSuppliment.WarehouseID.ToString() + " has been Updated.");
            }

            BizObject.PurgeCacheItems("WMS_WarehouseSuppliment");
            return ret;
        }


        /// <summary>
        /// Delete a WarehouseSuppliment
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteWarehouseSuppliment(Int64 warehouseSupplID)
        {
            WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(warehouseSupplID);

            if (warehouse != null)
            {
                WareHouse WMSwarehouse = WareHouse.GetWareHouseByID((int)warehouse.WarehouseID);

                if (WMSwarehouse != null)
                {
                    try
                    {
                        SiteProvider.WMS.DeleteWareHouse((int)warehouse.WarehouseID);
                    }
                    catch
                    {
                    }
                    //throw new InvalidOperationException("You can not delete warehouse supplement, please delete WMS warehose(" + WMSwarehouse.WareHouseID.ToString() + ") to perform this action.");
                }
            }

            bool ret = SiteProvider.WMS.DeleteWarehouseSuppliment(warehouseSupplID);

            BizObject.PurgeCacheItems("WMS_WareHouse");
            BizObject.PurgeCacheItems("Inventory_ValidWareHouse");
            BizObject.PurgeCacheItems("WMS_WarehouseSuppliment");
            return ret;
        }

        /// <summary>
        /// Returns a WarehouseSuppliment object filled with the data taken from the input WarehouseSupplimentDetails
        /// </summary>
        private static WarehouseSuppliment GetWarehouseSupplimentFromWarehouseSupplimentDetails(WarehouseSupplimentDetails wMS_WarehouseSuppliment)
        {
            return wMS_WarehouseSuppliment != null ? new WarehouseSuppliment(
                wMS_WarehouseSuppliment.WarehouseSupplID,
                wMS_WarehouseSuppliment.WarehouseID,
                wMS_WarehouseSuppliment.ContactNo1,
                wMS_WarehouseSuppliment.ContactNo2,
                wMS_WarehouseSuppliment.Fax,
                wMS_WarehouseSuppliment.Email,
                wMS_WarehouseSuppliment.Address,
                wMS_WarehouseSuppliment.PersonIncharge,
                wMS_WarehouseSuppliment.UpdatedBy,
                wMS_WarehouseSuppliment.UpdatedDate,
                wMS_WarehouseSuppliment.Memo1,
                wMS_WarehouseSuppliment.Memo2,
                wMS_WarehouseSuppliment.Memo3,
                wMS_WarehouseSuppliment.WarehouseTypeID) : null;
        }

        /// <summary>
        /// Returns a list of WarehouseSuppliment objects filled with the data taken from the input list of WarehouseSupplimentDetails
        /// </summary>
        internal static ListWarehouseSuppliment GetWarehouseSupplimentListFromWarehouseSupplimentDetailsList(WarehouseSupplimentDetails.ListWarehouseSupplimentDetails recordset)
        {
            ListWarehouseSuppliment list_wMS_WarehouseSuppliment = new ListWarehouseSuppliment();
            recordset.ForEach(delegate(WarehouseSupplimentDetails record)
            {
                list_wMS_WarehouseSuppliment.Add(WarehouseSuppliment.GetWarehouseSupplimentFromWarehouseSupplimentDetails(record));
            });
            return list_wMS_WarehouseSuppliment;
        }
        #endregion
    }
}