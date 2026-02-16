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

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class Inventory : BaseWMS
    {
        #region ListInventory custom collection
        public partial class ListInventory : List<Inventory>
        {
            public ListInventory () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<Inventory> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public Inventory() 
        {
            this.ProductTransactions = new BLL.WMS.ProductTransaction.ListProductTransaction();
        }

        public Inventory(string lMID, Int64? productSupplimentID, int? quantity, int? reservedQuantity, int? uOM, string batchNo, Int64? locationID, int? stockTypeID, int? subStockTypeID, DateTime? putawayDate, string status, Int64? warehouseSupplimentID, int? updatedBy, DateTime? updatedate, Int64? orderlineID, Int64? auditID, string lotNo, DateTime? expiryDate)
        {
            this.LMID = lMID;
            this.ProductSupplimentID = productSupplimentID;
            this.Quantity = quantity;
            this.ReservedQuantity = reservedQuantity;
            this.UOM = uOM;
            this.BatchNo = batchNo;
            this.LocationID = locationID;
            this.StockTypeID = stockTypeID;
            this.SubStockTypeID = subStockTypeID;
            this.PutawayDate = putawayDate;
            this.Status = status;
            this.WarehouseSupplimentID = warehouseSupplimentID;
            this.UpdatedBy = updatedBy;
            this.Updatedate = updatedate;
            this.OrderLineID = orderlineID;
            this.AuditID = auditID;
            this.LotNo = lotNo;
            this.ExpiryDate = expiryDate;
        }

        public Inventory Clone() 
        { 
            Inventory newInventory = new Inventory(
                this.LMID,
                this.ProductSupplimentID,
                this.Quantity,
                this.ReservedQuantity,
                this.UOM,
                this.BatchNo,
                this.LocationID,
                this.StockTypeID,
                this.SubStockTypeID,
                this.PutawayDate,
                this.Status,
                this.WarehouseSupplimentID,
                this.UpdatedBy,
                this.Updatedate,
                this.OrderLineID,
                this.AuditID,
                this.LotNo,
                this.ExpiryDate);
            newInventory.ProductTransactions = this.ProductTransactions;
            return newInventory;
        }
        #endregion

        #region properties
        private string _lMID;
        public string LMID
        {
            get 
            { 
                return _lMID;
            }
            set 
            { 
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for LMID", value, value.ToString());
                _lMID = value; 
            }
        }

        private Int64? _productSupplimentID;
        public Int64? ProductSupplimentID
        {
            get 
            { 
                return _productSupplimentID;
            }
            set 
            { 
                _productSupplimentID = value; 
            }
        }

        private int? _quantity;
        public int? Quantity
        {
            get 
            { 
                return _quantity;
            }
            set 
            { 
                _quantity = value; 
            }
        }

        private int? _reservedQuantity;
        public int? ReservedQuantity
        {
            get 
            {
                if (!_reservedQuantity.HasValue)
                    _reservedQuantity = 0;
                return _reservedQuantity;
            }
            set 
            {                
                _reservedQuantity = value; 
            }
        }

        private int? _uOM;
        public int? UOM
        {
            get 
            { 
                return _uOM;
            }
            set 
            { 
                _uOM = value; 
            }
        }

        private string _batchNo;
        public string BatchNo
        {
            get 
            { 
                return _batchNo;
            }
            set 
            { 
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for BatchNo", value, value.ToString());
                _batchNo = value; 
            }
        }


        private string _lotNo;
        public string LotNo
        {
            get
            {
                return _lotNo;
            }
            set
            {
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for LotNo", value, value.ToString());
                _lotNo = value;
            }
        }

        private Int64? _locationID;
        public Int64? LocationID
        {
            get 
            { 
                return _locationID;
            }
            set 
            { 
                _locationID = value; 
            }
        }

        private int? _stockTypeID;
        public int? StockTypeID
        {
            get 
            { 
                return _stockTypeID;
            }
            set 
            { 
                _stockTypeID = value; 
            }
        }

        private int? _subStockTypeID;
        public int? SubStockTypeID
        {
            get 
            { 
                return _subStockTypeID;
            }
            set 
            { 
                _subStockTypeID = value; 
            }
        }

        private DateTime? _putawayDate;
        public DateTime? PutawayDate
        {
            get 
            { 
                return _putawayDate;
            }
            set 
            { 
                _putawayDate = value; 
            }
        }

        private string _status;
        public string Status
        {
            get 
            { 
                return _status;
            }
            set 
            { 
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for Status", value, value.ToString());
                _status = value; 
            }
        }

        private Int64? _warehouseSupplimentID;
        public Int64? WarehouseSupplimentID
        {
            get 
            { 
                return _warehouseSupplimentID;
            }
            set 
            { 
                _warehouseSupplimentID = value; 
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

        private DateTime? _updatedate;
        public DateTime? Updatedate
        {
            get 
            { 
                return _updatedate;
            }
            set 
            { 
                _updatedate = value; 
            }
        }

        public int TotalQuantity
        {
            get
            {
                int tempQty = 0;
                if (this.Quantity.HasValue)
                    tempQty += (int)Quantity;
                if (this.ReservedQuantity.HasValue)
                    tempQty += (int)ReservedQuantity;

                return tempQty;
            }
            set { }
        }



        private Int64? _orderLineID;
        public Int64? OrderLineID
        {
            get { return _orderLineID; }
            set { _orderLineID = value; }
        }

        private Int64? _auditID;
        public Int64? AuditID
        {
            get { return _auditID; }
            set { _auditID = value; }
        }

        public string DefaultLookUpText
        {
            get { return this.ProductSupplimentByProductSupplimentID.DefaultLookUpText; }
            set { }
        }

        private DateTime? _expiryDate;
        public DateTime? ExpiryDate
        {
            get { return _expiryDate; }
            set { _expiryDate = value; }
        }
        #endregion     
        
        #region child property collections
        [XmlIgnore]
        public BLL.WMS.ProductTransaction.ListProductTransaction ProductTransactions { get; set; }
        #endregion

        #region parent objects

        private Location _locationLocationID = null;
        public Location LocationByLocationID
        {
            get {
                if (_locationLocationID == null && this.LocationID != null)
                    _locationLocationID = Location.GetLocationByID((Int64)this.LocationID);
                return _locationLocationID;
            }
            set { }
        }

        private ProductSuppliment _productsupplimentProductSupplimentID = null;
        public ProductSuppliment ProductSupplimentByProductSupplimentID
        {
            get {
                if (_productsupplimentProductSupplimentID == null && this.ProductSupplimentID != null)
                    _productsupplimentProductSupplimentID = ProductSuppliment.GetProductSupplimentByID((Int64)this.ProductSupplimentID);
                return _productsupplimentProductSupplimentID;
            }
            set {}
        }

        private StockType _stocktypeStockTypeID = null;
        public StockType StockTypeByStockTypeID
        {
            get {
                if (_stocktypeStockTypeID == null && this.StockTypeID != null)
                    _stocktypeStockTypeID = StockType.GetStockTypeByID((int)this.StockTypeID);
                return _stocktypeStockTypeID;
            }
            set { }
        }

        private StockType _stocktypeSubStockTypeID = null;
        public StockType StockTypeBySubStockTypeID
        {
            get {
                if (_stocktypeSubStockTypeID == null && this.SubStockTypeID != null)
                    _stocktypeSubStockTypeID = StockType.GetStockTypeByID((int)this.SubStockTypeID);
                return _stocktypeSubStockTypeID;
            }
            set { }
        }

        private UnitOfMeasure _unitofmeasureUOM = null;
        public UnitOfMeasure UnitOfMeasureByUOM
        {
            get {
                if (_unitofmeasureUOM == null && this.UOM != null)
                    _unitofmeasureUOM = UnitOfMeasure.GetUnitOfMeasureByID((int)this.UOM);
                return _unitofmeasureUOM;
            }
            set {}
        }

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

        private WarehouseSuppliment _warehousesupplimentWarehouseSupplimentID = null;
        public WarehouseSuppliment WarehouseSupplimentByWarehouseSupplimentID
        {
            get {
                if (_warehousesupplimentWarehouseSupplimentID == null && this.WarehouseSupplimentID != null)
                    _warehousesupplimentWarehouseSupplimentID = WarehouseSuppliment.GetWarehouseSupplimentByID((Int64)this.WarehouseSupplimentID);
                return _warehousesupplimentWarehouseSupplimentID;
            }
            set { }
        }
        #endregion

        #region child collections

        
        private BLL.WMS.ProductTransaction.ListProductTransaction _producttransactionsLMID = null;
        [XmlIgnore]
        public BLL.WMS.ProductTransaction.ListProductTransaction ProductTransactionsByLMID
        {
            get
            {
                if (_producttransactionsLMID == null)
                    _producttransactionsLMID = BLL.WMS.ProductTransaction.GetProductTransactionsLMID(this.LMID);
                return _producttransactionsLMID;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all Inventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventories()
        {
            return Inventory.GetInventories("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Inventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventories(string sortExpression, int startRowIndex, int maximumRows)
        {

            ListInventory list_Inventory = null;
            string key = "WMS_Inventory_GetInventory_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_Inventory = (ListInventory)data;
            }
            else
            {
                list_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventories(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_Inventory);
            }
            return list_Inventory;
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesCount()
        {
            int InventoryCount = 0;
            string key = "WMS_Inventory_GetInventoriesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesCount();
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all Inventory by LocationID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesLocationID(Int64 locationID)
        {
            return Inventory.GetInventoriesLocationID(locationID, false, "", 0, BizObject.MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all Inventory by LocationID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesLocationID(Int64 locationID, bool CheckOnlyAvailableInventory)
        {
            return Inventory.GetInventoriesLocationID(locationID, CheckOnlyAvailableInventory, "", 0, BizObject.MAXROWS);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesLocationID(Int64 locationID, bool CheckOnlyAvailableInventory, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesLocationIDLocationID_" + CheckOnlyAvailableInventory.ToString() + "_" + locationID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesLocationID(locationID, CheckOnlyAvailableInventory, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesLocationIDCount(Int64 locationID, bool CheckOnlyAvailableInventory)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetInventoriesLocationIDLocationID_" + CheckOnlyAvailableInventory.ToString() + "_" + locationID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesLocationIDCount(locationID, CheckOnlyAvailableInventory);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }



        /// <summary>
        ///  Returns a collection with all Inventory by OrderlineID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesOrderlineID(Int64 orderlineID)
        {
            return Inventory.GetInventoriesOrderlineID(orderlineID, false, "", 0, BizObject.MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all Inventory by OrderlineID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesOrderlineID(Int64 orderlineID, bool CheckOnlyAvailableInventory)
        {
            return Inventory.GetInventoriesOrderlineID(orderlineID, CheckOnlyAvailableInventory, "", 0, BizObject.MAXROWS);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesOrderlineID(Int64 orderlineID, bool CheckOnlyAvailableInventory, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesOrderlineIDOrderlineID_" + CheckOnlyAvailableInventory.ToString() + "_" + orderlineID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesOrderlineID(orderlineID, CheckOnlyAvailableInventory, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }


        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesOrderlineIDCount(Int64 orderlineID)
        {
            return GetInventoriesOrderlineIDCount(orderlineID, false);
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesOrderlineIDCount(Int64 orderlineID, bool CheckOnlyAvailableInventory)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetInventoriesOrderlineIDOrderlineID_" + CheckOnlyAvailableInventory.ToString() + "_" + orderlineID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesOrderlineIDCount(orderlineID, CheckOnlyAvailableInventory);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }

        /// <summary>
        ///  Returns a collection with all Inventory by ProductSupplimentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesProductSupplimentID(Int64 productSupplimentID)
        {
            return Inventory.GetInventoriesProductSupplimentID(productSupplimentID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesProductSupplimentID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesProductSupplimentIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesProductSupplimentID(productSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesProductSupplimentIDCount(Int64 productSupplimentID)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetInventoriesProductSupplimentIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesProductSupplimentIDCount(productSupplimentID);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }

        /// <summary>
        ///  Returns a collection with all Inventory by StockTypeID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesStockTypeID(int stockTypeId)
        {
            return Inventory.GetInventoriesStockTypeID(stockTypeId, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesStockTypeID(int stockTypeId, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesStockTypeIDStockTypeId_" + stockTypeId.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesStockTypeID(stockTypeId, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesStockTypeIDCount(int stockTypeId)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetInventoriesStockTypeIDStockTypeId_" + stockTypeId.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesStockTypeIDCount(stockTypeId);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }

        /// <summary>
        ///  Returns a collection with all Inventory by SubStockTypeID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesSubStockTypeID(int stockTypeId)
        {
            return Inventory.GetInventoriesSubStockTypeID(stockTypeId, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesSubStockTypeID(int stockTypeId, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesSubStockTypeIDStockTypeId_" + stockTypeId.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesSubStockTypeID(stockTypeId, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesSubStockTypeIDCount(int stockTypeId)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetInventoriesSubStockTypeIDStockTypeId_" + stockTypeId.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesSubStockTypeIDCount(stockTypeId);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }


        /// <summary>
        ///  Returns a collection with all Inventory by AuditID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesAuditID(int auditID)
        {
            return Inventory.GetInventoriesAuditID(auditID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesAuditID(int auditID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesAuditAuditID_" + auditID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesAuditID(auditID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesAuditIDCount(int auditID)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetInventoriesAuditIDAuditID_" + auditID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesAuditIDCount(auditID);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }

        /// <summary>
        ///  Returns a collection with all Inventory by UOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesUOM(int uOMID)
        {
            return Inventory.GetInventoriesUOM(uOMID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesUOM(int uOMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesUOMUOMID_" + uOMID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesUOM(uOMID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesUOMCount(int uOMID)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetInventoriesUOMUOMID_" + uOMID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesUOMCount(uOMID);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }

        /// <summary>
        ///  Returns a collection with all Inventory by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesUpdatedBy(int userID)
        {
            return Inventory.GetInventoriesUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesUpdatedByCount(int userID)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetInventoriesUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesUpdatedByCount(userID);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }

        /// <summary>
        ///  Returns a collection with all Inventory by WarehouseSupplimentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesWarehouseSupplimentID(Int64 warehouseSupplID)
        {
            return Inventory.GetInventoriesWarehouseSupplimentID(warehouseSupplID, false, "", "", 0, BizObject.MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all Inventory by WarehouseSupplimentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesWarehouseSupplimentID(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            return Inventory.GetInventoriesWarehouseSupplimentID(warehouseSupplID, CheckOnlyAvailableInventory, "", "", 0, BizObject.MAXROWS);
        }

        /// <summary>
        ///  Returns a collection with all Inventory by WarehouseSupplimentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListInventory GetInventoriesWarehouseSupplimentID(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string status)
        {
            return Inventory.GetInventoriesWarehouseSupplimentID(warehouseSupplID, CheckOnlyAvailableInventory, status, "", 0, BizObject.MAXROWS);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListInventory GetInventoriesWarehouseSupplimentID(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string status, string sortExpression, int startRowIndex, int maximumRows)
        {

            ListInventory list_WMS_Inventory = null;

            string key = "WMS_InventoryGetInventoriesWarehouseSupplimentIDWarehouseSupplID_" + CheckOnlyAvailableInventory.ToString() + "_" + warehouseSupplID.ToString() + "_" + status.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Inventory = (ListInventory)data;
            }
            else
            {
                list_WMS_Inventory = Inventory.GetInventoryListFromInventoryDetailsList(SiteProvider.WMS.GetInventoriesWarehouseSupplimentID(warehouseSupplID, CheckOnlyAvailableInventory, status, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Inventory);
            }
            return list_WMS_Inventory;
        }


        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesWarehouseSupplimentIDCount(Int64 warehouseSupplID)
        {
            return GetInventoriesWarehouseSupplimentIDCount(warehouseSupplID, false, "");
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesWarehouseSupplimentIDCount(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            return GetInventoriesWarehouseSupplimentIDCount(warehouseSupplID, CheckOnlyAvailableInventory, "");
        }

        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        public static int GetInventoriesWarehouseSupplimentIDCount(Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string status)
        {
            int InventoryCount = 0;
            string key = "WMS_InventoryGetInventoriesWarehouseSupplimentIDWarehouseSupplID_" + CheckOnlyAvailableInventory.ToString() + "_" + warehouseSupplID.ToString() + "_" + status.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                InventoryCount = (int)data;
            }
            else
            {
                InventoryCount = SiteProvider.WMS.GetInventoriesWarehouseSupplimentIDCount(warehouseSupplID, CheckOnlyAvailableInventory, status);
                BaseWMS.CacheData(key, InventoryCount);
            }
            return InventoryCount;
        }
        #endregion

        #region index methods
        #endregion

        public static void PurgeCacheItems()
        {
            BizObject.PurgeCacheItems("WMS_Inventory");
            BizObject.PurgeCacheItems("WMS_Space_stats");
        }


        /// <summary>
        /// Returns an object of Inventory filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static Inventory GetInventoryByID(string lMID)
        {
            Inventory wMS_InventoryByID = null;
            string key = "WMS_Inventory_GetInventoryByID_" + lMID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_InventoryByID = (Inventory)data;
            }
            else
            {
                wMS_InventoryByID = Inventory.GetInventoryFromInventoryDetails(SiteProvider.WMS.GetInventoryByID(lMID));
                BaseWMS.CacheData(key, wMS_InventoryByID);
            }
            return wMS_InventoryByID;
        }

        /// <summary>
        /// Insert a Inventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertInventory(string lMID, Int64? productSupplimentID, int? quantity, int? reservedQuantity, int? uOM, string batchNo, Int64? locationID, int? stockTypeID, int? subStockTypeID, DateTime? putawayDate, string status, Int64? warehouseSupplimentID, int? updatedBy, DateTime? updatedate, Int64? orderLineID, Int64? auditID, string lotNo, DateTime? expiryDate)
        {
            return InsertInventory(new Inventory(
                lMID,
                productSupplimentID,
                quantity,
                reservedQuantity,
                uOM,
                batchNo,
                locationID,
                stockTypeID,
                subStockTypeID,
                putawayDate,
                status,
                warehouseSupplimentID,
                updatedBy,
                updatedate,
                orderLineID,
                auditID,
                lotNo,
                expiryDate));
        }


        /// <summary>
        /// Insert a Inventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertInventory(Inventory inventory)
        {
            int ret = SiteProvider.WMS.InsertInventory(new InventoryDetails(
                inventory.LMID,
                inventory.ProductSupplimentID,
                inventory.Quantity,
                inventory.ReservedQuantity,
                inventory.UOM,
                inventory.BatchNo,
                inventory.LocationID,
                inventory.StockTypeID,
                inventory.SubStockTypeID,
                inventory.PutawayDate,
                inventory.Status,
                inventory.WarehouseSupplimentID,
                inventory.UpdatedBy,
                inventory.Updatedate,
                inventory.OrderLineID,
                inventory.AuditID,
                inventory.LotNo,
                inventory.ExpiryDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Stock_Movement),
                    inventory.UpdatedBy, "Inventory", Actions.Add.ToString(),
                   String.Format("LMID# " + inventory.LMID + " with Qty# {0} has been Added.", inventory.Quantity.HasValue ? inventory.Quantity.ToString() : "0"));
            }

            BizObject.PurgeCacheItems("WMS_Inventory");
            BizObject.PurgeCacheItems("WMS_Space_stats");
            return ret;
        }

        /// <summary>
        /// Update a Inventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateInventory(string lMID, Int64? productSupplimentID, int? quantity, int? reservedQuantity, int? uOM, string batchNo, Int64? locationID, int? stockTypeID, int? subStockTypeID, DateTime? putawayDate, string status, Int64? warehouseSupplimentID, int? updatedBy, DateTime? updatedate, Int64? orderLineID, Int64? auditID, string lotNo, DateTime? expiryDate)
        {
            return Inventory.UpdateInventory(new Inventory(
                lMID,
                productSupplimentID,
                quantity,
                reservedQuantity,
                uOM,
                batchNo,
                locationID,
                stockTypeID,
                subStockTypeID,
                putawayDate,
                status,
                warehouseSupplimentID,
                updatedBy,
                updatedate,
                orderLineID,
                auditID,
                lotNo,
                expiryDate));
        }

        /// <summary>
        /// Update a Inventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateInventory(Inventory wMS_Inventory)
        {
            bool ret = SiteProvider.WMS.UpdateInventory(new InventoryDetails(
                wMS_Inventory.LMID,
                wMS_Inventory.ProductSupplimentID,
                wMS_Inventory.Quantity,
                wMS_Inventory.ReservedQuantity,
                wMS_Inventory.UOM,
                wMS_Inventory.BatchNo,
                wMS_Inventory.LocationID,
                wMS_Inventory.StockTypeID,
                wMS_Inventory.SubStockTypeID,
                wMS_Inventory.PutawayDate,
                wMS_Inventory.Status,
                wMS_Inventory.WarehouseSupplimentID,
                wMS_Inventory.UpdatedBy,
                wMS_Inventory.Updatedate,
                wMS_Inventory.OrderLineID,
                wMS_Inventory.AuditID,
                wMS_Inventory.LotNo,
                wMS_Inventory.ExpiryDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Stock_Movement),
                    wMS_Inventory.UpdatedBy, "Inventory", Actions.Update.ToString(),
                    String.Format("LMID# " + wMS_Inventory.LMID + " with Qty# {0} And reserved Qty# {1} has been Added.", wMS_Inventory.Quantity.HasValue ? wMS_Inventory.Quantity.ToString() : "0", wMS_Inventory.ReservedQuantity.HasValue ? wMS_Inventory.ReservedQuantity.ToString() : "0"));
            }

            BizObject.PurgeCacheItems("WMS_Inventory");
            BizObject.PurgeCacheItems("WMS_Space_stats");
            return ret;
        }

        /// <summary>
        /// Update a Inventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateInventory(string lMID, int UpdatableQuantity, int UpdatableReservedQuantity, int updatedBy, DateTime updatedate)
        {
            bool ret = SiteProvider.WMS.UpdateInventory(UpdatableQuantity, UpdatableReservedQuantity, lMID, updatedBy, updatedate);

            if (BaseWMS.Settings.EnableChangelog && ret)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Stock_Movement),
                    updatedBy, "Inventory", Actions.Update.ToString(),
                    String.Format("LMID# " + lMID + " with Qty# {0} And reserved Qty# {1} has been updated.", UpdatableQuantity, UpdatableReservedQuantity));
            }

            BizObject.PurgeCacheItems("WMS_Inventory");
            BizObject.PurgeCacheItems("WMS_Space_stats");
            return ret;
        }

        /// <summary>
        /// Delete a Inventory
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteInventory(string lMID)
        {
            bool ret = SiteProvider.WMS.DeleteInventory(lMID);
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Stock_Movement),
                    Globals.LoggedinUserID(), "Inventory", Actions.Delete.ToString(),
                    String.Format("Inventory with LMID# " + lMID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            }


            BizObject.PurgeCacheItems("WMS_Inventory");
            BizObject.PurgeCacheItems("WMS_Space_stats");
            return ret;
        }

        /// <summary>
        /// Returns a Inventory object filled with the data taken from the input InventoryDetails
        /// </summary>
        private static Inventory GetInventoryFromInventoryDetails(InventoryDetails wMS_Inventory)
        {
            return wMS_Inventory != null ? new Inventory(
                wMS_Inventory.LMID,
                wMS_Inventory.ProductSupplimentID,
                wMS_Inventory.Quantity,
                wMS_Inventory.ReservedQuantity,
                wMS_Inventory.UOM,
                wMS_Inventory.BatchNo,
                wMS_Inventory.LocationID,
                wMS_Inventory.StockTypeID,
                wMS_Inventory.SubStockTypeID,
                wMS_Inventory.PutawayDate,
                wMS_Inventory.Status,
                wMS_Inventory.WarehouseSupplimentID,
                wMS_Inventory.UpdatedBy,
                wMS_Inventory.Updatedate,
                wMS_Inventory.OrderLineID,
                wMS_Inventory.AuditID,
                wMS_Inventory.LotNo,
                wMS_Inventory.ExpiryDate) : null;
        }

        /// <summary>
        /// Returns a list of Inventory objects filled with the data taken from the input list of InventoryDetails
        /// </summary>
        internal static ListInventory GetInventoryListFromInventoryDetailsList(InventoryDetails.ListInventoryDetails recordset)
        {
            ListInventory list_wMS_Inventory = new ListInventory();
            recordset.ForEach(delegate(InventoryDetails record)
            {
                list_wMS_Inventory.Add(Inventory.GetInventoryFromInventoryDetails(record));
            });
            return list_wMS_Inventory;
        }
        #endregion
    }
}