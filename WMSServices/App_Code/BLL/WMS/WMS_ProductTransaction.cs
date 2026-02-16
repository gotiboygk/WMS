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
    public partial class ProductTransaction : BaseWMS
    {
        #region ListProductTransaction custom collection
        public partial class ListProductTransaction : List<ProductTransaction>
        {
            public ListProductTransaction() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ProductTransaction> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public ProductTransaction()
        {
        }

        public ProductTransaction(Int64 transactionID, string lMID, int? quantity, DateTime? transactionDate, Int64? fromLocation, Int64? toLocation, int? transTypeID, Int64? orderHeaderID, Int64? warehouseSupplimentID, int? updatedBy, DateTime? updatedDate, decimal? transactionNo)
        {
            this.TransactionID = transactionID;
            this.LMID = lMID;
            this.Quantity = quantity;
            this.TransactionDate = transactionDate;
            this.FromLocation = fromLocation;
            this.ToLocation = toLocation;
            this.TransTypeID = transTypeID;
            this.OrderHeaderID = orderHeaderID;
            this.WarehouseSupplimentID = warehouseSupplimentID;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.TransactionNo = transactionNo;
        }

        public ProductTransaction Clone()
        {
            ProductTransaction newProductTransaction = new ProductTransaction(
                this.TransactionID,
                this.LMID,
                this.Quantity,
                this.TransactionDate,
                this.FromLocation,
                this.ToLocation,
                this.TransTypeID,
                this.OrderHeaderID,
                this.WarehouseSupplimentID,
                this.UpdatedBy,
                this.UpdatedDate,
                this.TransactionNo);
            return newProductTransaction;
        }
        #endregion

        #region properties
        private Int64 _transactionID;
        public Int64 TransactionID
        {
            get
            {
                return _transactionID;
            }
            set
            {
                _transactionID = value;
            }
        }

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

        private DateTime? _transactionDate;
        public DateTime? TransactionDate
        {
            get
            {
                return _transactionDate;
            }
            set
            {
                _transactionDate = value;
            }
        }

        private Int64? _fromLocation;
        public Int64? FromLocation
        {
            get
            {
                return _fromLocation;
            }
            set
            {
                _fromLocation = value;
            }
        }

        private Int64? _toLocation;
        public Int64? ToLocation
        {
            get
            {
                return _toLocation;
            }
            set
            {
                _toLocation = value;
            }
        }

        private int? _transTypeID;
        public int? TransTypeID
        {
            get
            {
                return _transTypeID;
            }
            set
            {
                _transTypeID = value;
            }
        }

        private Int64? _orderHeaderID;
        public Int64? OrderHeaderID
        {
            get
            {
                return _orderHeaderID;
            }
            set
            {
                _orderHeaderID = value;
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

        private decimal? _transactionNo;
        public decimal? TransactionNo
        {
            get { return _transactionNo; }
            set { _transactionNo = value; }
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

        public long? OrderLineID { get; set; }
        public int? IsStockTake { get; set; }
        public string Remark { get; set; }

        #endregion

        #region child property collections
        #endregion

        #region parent objects

        private Inventory _inventoryLMID = null;
        public Inventory InventoryByLMID
        {
            get
            {
                if (_inventoryLMID == null && this.LMID != null)
                    _inventoryLMID = Inventory.GetInventoryByID((string)this.LMID);
                return _inventoryLMID;
            }
            set { }
        }


        private Location _locationFromLocation = null;
        public Location LocationByFromLocation
        {
            get
            {
                if (_locationFromLocation == null && this.FromLocation != null)
                    _locationFromLocation = Location.GetLocationByID((Int64)this.FromLocation);
                return _locationFromLocation;
            }
            set { }
        }

        private Location _locationToLocation = null;
        public Location LocationByToLocation
        {
            get
            {
                if (_locationToLocation == null && this.ToLocation != null)
                    _locationToLocation = Location.GetLocationByID((Int64)this.ToLocation);
                return _locationToLocation;
            }
            set { }
        }

        private OrderHeader _orderheaderOrderHeaderID = null;
        public OrderHeader OrderHeaderByOrderHeaderID
        {
            get
            {
                if (_orderheaderOrderHeaderID == null && this.OrderHeaderID != null)
                    _orderheaderOrderHeaderID = OrderHeader.GetOrderHeaderByID((Int64)this.OrderHeaderID);
                return _orderheaderOrderHeaderID;
            }
            set { }
        }

        private TransactionType _transactiontypeTransTypeID = null;
        public TransactionType TransactionTypeByTransTypeID
        {
            get
            {
                if (_transactiontypeTransTypeID == null && this.TransTypeID != null)
                    _transactiontypeTransTypeID = TransactionType.GetTransactionTypeByID((int)this.TransTypeID);
                return _transactiontypeTransTypeID;
            }
            set { }
        }

        private User _userUpdatedBy = null;
        public User UserByUpdatedBy
        {
            get
            {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
            set { }
        }

        private WarehouseSuppliment _warehousesupplimentWarehouseSupplimentID = null;
        public WarehouseSuppliment WarehouseSupplimentByWarehouseSupplimentID
        {
            get
            {
                if (_warehousesupplimentWarehouseSupplimentID == null && this.WarehouseSupplimentID != null)
                    _warehousesupplimentWarehouseSupplimentID = WarehouseSuppliment.GetWarehouseSupplimentByID((Int64)this.WarehouseSupplimentID);
                return _warehousesupplimentWarehouseSupplimentID;
            }
            set { }
        }
        #endregion

        #region child collections
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all ProductTransaction
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductTransaction GetProductTransactions()
        {
            return ProductTransaction.GetProductTransactions("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all ProductTransaction
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductTransaction GetProductTransactions(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductTransaction list_ProductTransaction = null;
            string key = "WMS_ProductTransaction_GetProductTransaction_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_ProductTransaction = (ListProductTransaction)data;
            }
            else
            {
                list_ProductTransaction = ProductTransaction.GetProductTransactionListFromProductTransactionDetailsList(SiteProvider.WMS.GetProductTransactions(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_ProductTransaction);
            }
            return list_ProductTransaction;
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>
        public static int GetProductTransactionsCount()
        {
            int ProductTransactionCount = 0;
            string key = "WMS_ProductTransaction_GetProductTransactionsCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductTransactionCount = (int)data;
            }
            else
            {
                ProductTransactionCount = SiteProvider.WMS.GetProductTransactionsCount();
                BaseWMS.CacheData(key, ProductTransactionCount);
            }
            return ProductTransactionCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all ProductTransaction by LMID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductTransaction GetProductTransactionsLMID(string lMID)
        {
            return ProductTransaction.GetProductTransactionsLMID(lMID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductTransaction GetProductTransactionsLMID(string lMID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductTransaction list_WMS_ProductTransaction = null;

            string key = "WMS_ProductTransactionGetProductTransactionsLMIDLMID_" + lMID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductTransaction = (ListProductTransaction)data;
            }
            else
            {
                list_WMS_ProductTransaction = ProductTransaction.GetProductTransactionListFromProductTransactionDetailsList(SiteProvider.WMS.GetProductTransactionsLMID(lMID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductTransaction);
            }
            return list_WMS_ProductTransaction;
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>
        public static int GetProductTransactionsLMIDCount(string lMID)
        {
            int ProductTransactionCount = 0;
            string key = "WMS_ProductTransactionGetProductTransactionsLMIDLMID_" + lMID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductTransactionCount = (int)data;
            }
            else
            {
                ProductTransactionCount = SiteProvider.WMS.GetProductTransactionsLMIDCount(lMID);
                BaseWMS.CacheData(key, ProductTransactionCount);
            }
            return ProductTransactionCount;
        }

        /// <summary>
        ///  Returns a collection with all ProductTransaction by FromLocation
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductTransaction GetProductTransactionsFromLocation(Int64 locationID)
        {
            return ProductTransaction.GetProductTransactionsFromLocation(locationID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductTransaction GetProductTransactionsFromLocation(Int64 locationID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductTransaction list_WMS_ProductTransaction = null;

            string key = "WMS_ProductTransactionGetProductTransactionsFromLocationLocationID_" + locationID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductTransaction = (ListProductTransaction)data;
            }
            else
            {
                list_WMS_ProductTransaction = ProductTransaction.GetProductTransactionListFromProductTransactionDetailsList(SiteProvider.WMS.GetProductTransactionsFromLocation(locationID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductTransaction);
            }
            return list_WMS_ProductTransaction;
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>
        public static int GetProductTransactionsFromLocationCount(Int64 locationID)
        {
            int ProductTransactionCount = 0;
            string key = "WMS_ProductTransactionGetProductTransactionsFromLocationLocationID_" + locationID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductTransactionCount = (int)data;
            }
            else
            {
                ProductTransactionCount = SiteProvider.WMS.GetProductTransactionsFromLocationCount(locationID);
                BaseWMS.CacheData(key, ProductTransactionCount);
            }
            return ProductTransactionCount;
        }

        /// <summary>
        ///  Returns a collection with all ProductTransaction by ToLocation
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductTransaction GetProductTransactionsToLocation(Int64 locationID)
        {
            return ProductTransaction.GetProductTransactionsToLocation(locationID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductTransaction GetProductTransactionsToLocation(Int64 locationID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductTransaction list_WMS_ProductTransaction = null;

            string key = "WMS_ProductTransactionGetProductTransactionsToLocationLocationID_" + locationID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductTransaction = (ListProductTransaction)data;
            }
            else
            {
                list_WMS_ProductTransaction = ProductTransaction.GetProductTransactionListFromProductTransactionDetailsList(SiteProvider.WMS.GetProductTransactionsToLocation(locationID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductTransaction);
            }
            return list_WMS_ProductTransaction;
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>
        public static int GetProductTransactionsToLocationCount(Int64 locationID)
        {
            int ProductTransactionCount = 0;
            string key = "WMS_ProductTransactionGetProductTransactionsToLocationLocationID_" + locationID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductTransactionCount = (int)data;
            }
            else
            {
                ProductTransactionCount = SiteProvider.WMS.GetProductTransactionsToLocationCount(locationID);
                BaseWMS.CacheData(key, ProductTransactionCount);
            }
            return ProductTransactionCount;
        }

        /// <summary>
        ///  Returns a collection with all ProductTransaction by OrderHeaderID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductTransaction GetProductTransactionsOrderHeaderID(Int64 orderHeaderID)
        {
            return ProductTransaction.GetProductTransactionsOrderHeaderID(orderHeaderID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductTransaction GetProductTransactionsOrderHeaderID(Int64 orderHeaderID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductTransaction list_WMS_ProductTransaction = null;

            string key = "WMS_ProductTransactionGetProductTransactionsOrderHeaderIDOrderHeaderID_" + orderHeaderID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductTransaction = (ListProductTransaction)data;
            }
            else
            {
                list_WMS_ProductTransaction = ProductTransaction.GetProductTransactionListFromProductTransactionDetailsList(SiteProvider.WMS.GetProductTransactionsOrderHeaderID(orderHeaderID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductTransaction);
            }
            return list_WMS_ProductTransaction;
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>
        public static int GetProductTransactionsOrderHeaderIDCount(Int64 orderHeaderID)
        {
            int ProductTransactionCount = 0;
            string key = "WMS_ProductTransactionGetProductTransactionsOrderHeaderIDOrderHeaderID_" + orderHeaderID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductTransactionCount = (int)data;
            }
            else
            {
                ProductTransactionCount = SiteProvider.WMS.GetProductTransactionsOrderHeaderIDCount(orderHeaderID);
                BaseWMS.CacheData(key, ProductTransactionCount);
            }
            return ProductTransactionCount;
        }

        /// <summary>
        ///  Returns a collection with all ProductTransaction by TransTypeID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductTransaction GetProductTransactionsTransTypeID(int transID)
        {
            return ProductTransaction.GetProductTransactionsTransTypeID(transID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductTransaction GetProductTransactionsTransTypeID(int transID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductTransaction list_WMS_ProductTransaction = null;

            string key = "WMS_ProductTransactionGetProductTransactionsTransTypeIDTransID_" + transID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductTransaction = (ListProductTransaction)data;
            }
            else
            {
                list_WMS_ProductTransaction = ProductTransaction.GetProductTransactionListFromProductTransactionDetailsList(SiteProvider.WMS.GetProductTransactionsTransTypeID(transID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductTransaction);
            }
            return list_WMS_ProductTransaction;
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>
        public static int GetProductTransactionsTransTypeIDCount(int transID)
        {
            int ProductTransactionCount = 0;
            string key = "WMS_ProductTransactionGetProductTransactionsTransTypeIDTransID_" + transID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductTransactionCount = (int)data;
            }
            else
            {
                ProductTransactionCount = SiteProvider.WMS.GetProductTransactionsTransTypeIDCount(transID);
                BaseWMS.CacheData(key, ProductTransactionCount);
            }
            return ProductTransactionCount;
        }

        /// <summary>
        ///  Returns a collection with all ProductTransaction by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductTransaction GetProductTransactionsUpdatedBy(int userID)
        {
            return ProductTransaction.GetProductTransactionsUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductTransaction GetProductTransactionsUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductTransaction list_WMS_ProductTransaction = null;

            string key = "WMS_ProductTransactionGetProductTransactionsUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductTransaction = (ListProductTransaction)data;
            }
            else
            {
                list_WMS_ProductTransaction = ProductTransaction.GetProductTransactionListFromProductTransactionDetailsList(SiteProvider.WMS.GetProductTransactionsUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductTransaction);
            }
            return list_WMS_ProductTransaction;
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>
        public static int GetProductTransactionsUpdatedByCount(int userID)
        {
            int ProductTransactionCount = 0;
            string key = "WMS_ProductTransactionGetProductTransactionsUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductTransactionCount = (int)data;
            }
            else
            {
                ProductTransactionCount = SiteProvider.WMS.GetProductTransactionsUpdatedByCount(userID);
                BaseWMS.CacheData(key, ProductTransactionCount);
            }
            return ProductTransactionCount;
        }

        /// <summary>
        ///  Returns a collection with all ProductTransaction by WarehouseSupplimentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductTransaction GetProductTransactionsWarehouseSupplimentID(Int64 warehouseSupplID)
        {
            return ProductTransaction.GetProductTransactionsWarehouseSupplimentID(warehouseSupplID, null, null);
        }

        /// <summary>
        ///  Returns a collection with all ProductTransaction by WarehouseSupplimentID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListProductTransaction GetProductTransactionsWarehouseSupplimentID(Int64 warehouseSupplID, Int64? OrderHeaderID, int? transTypeID)
        {
            return ProductTransaction.GetProductTransactionsWarehouseSupplimentID(warehouseSupplID, OrderHeaderID, transTypeID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListProductTransaction GetProductTransactionsWarehouseSupplimentID(Int64 warehouseSupplID, Int64? OrderHeaderID, int? transTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListProductTransaction list_WMS_ProductTransaction = null;

            string key = "WMS_ProductTransactionGetProductTransactionsWarehouseSupplimentIDWarehouseSupplID_" + warehouseSupplID.ToString() + "_" + OrderHeaderID.ToString() + "_" + transTypeID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ProductTransaction = (ListProductTransaction)data;
            }
            else
            {
                list_WMS_ProductTransaction = ProductTransaction.GetProductTransactionListFromProductTransactionDetailsList(SiteProvider.WMS.GetProductTransactionsWarehouseSupplimentID(warehouseSupplID, OrderHeaderID, transTypeID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ProductTransaction);
            }
            return list_WMS_ProductTransaction;
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>
        public static int GetProductTransactionsWarehouseSupplimentIDCount(Int64 warehouseSupplID, Int64? OrderHeaderID, int? transTypeID)
        {
            int ProductTransactionCount = 0;
            string key = "WMS_ProductTransactionGetProductTransactionsWarehouseSupplimentIDWarehouseSupplID_" + warehouseSupplID.ToString() + "_" + OrderHeaderID.ToString() + "_" + transTypeID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ProductTransactionCount = (int)data;
            }
            else
            {
                ProductTransactionCount = SiteProvider.WMS.GetProductTransactionsWarehouseSupplimentIDCount(warehouseSupplID, OrderHeaderID, transTypeID);
                BaseWMS.CacheData(key, ProductTransactionCount);
            }
            return ProductTransactionCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of ProductTransaction filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ProductTransaction GetProductTransactionByID(Int64 transactionID)
        {
            ProductTransaction wMS_ProductTransactionByID = null;
            string key = "WMS_ProductTransaction_GetProductTransactionByID_" + transactionID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_ProductTransactionByID = (ProductTransaction)data;
            }
            else
            {
                wMS_ProductTransactionByID = ProductTransaction.GetProductTransactionFromProductTransactionDetails(SiteProvider.WMS.GetProductTransactionByID(transactionID));
                BaseWMS.CacheData(key, wMS_ProductTransactionByID);
            }
            return wMS_ProductTransactionByID;
        }

        /// <summary>
        /// Insert a ProductTransaction
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertProductTransaction(string lMID, int? quantity, DateTime? transactionDate, Int64? fromLocation, Int64? toLocation, int? transTypeID, Int64? orderHeaderID, Int64? warehouseSupplimentID, int? updatedBy, DateTime? updatedDate, decimal? transactionNo)
        {
            return InsertProductTransaction(new ProductTransaction(
              0,
              lMID,
              quantity,
              transactionDate,
              fromLocation,
              toLocation,
              transTypeID,
              orderHeaderID,
              warehouseSupplimentID,
              updatedBy,
              updatedDate,
              transactionNo));

        }


        /// <summary>
        /// Insert a ProductTransaction
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertProductTransaction(ProductTransaction productTransaction)
        {
            int ret = SiteProvider.WMS.InsertProductTransaction(new ProductTransactionDetails(
                0,
                productTransaction.LMID,
                productTransaction.Quantity,
                productTransaction.TransactionDate,
                productTransaction.FromLocation,
                productTransaction.ToLocation,
                productTransaction.TransTypeID,
                productTransaction.OrderHeaderID,
                productTransaction.WarehouseSupplimentID,
                productTransaction.UpdatedBy,
                productTransaction.UpdatedDate,
                productTransaction.TransactionNo));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Stock_Relocation),
                    productTransaction.UpdatedBy, "Product Transaction", Actions.Add.ToString(),
                    "Product Transaction#" + ret.ToString() + " has been Added.");
            }

            BizObject.PurgeCacheItems("WMS_ProductTransaction");
            return ret;
        }

        /// <summary>
        /// Update a ProductTransaction
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateProductTransaction(Int64 transactionID, string lMID, int? quantity, DateTime? transactionDate, Int64? fromLocation, Int64? toLocation, int? transTypeID, Int64? orderHeaderID, Int64? warehouseSupplimentID, int? updatedBy, DateTime? updatedDate, decimal? transactionNo)
        {
            return ProductTransaction.UpdateProductTransaction(new ProductTransaction(
                transactionID,
                lMID,
                quantity,
                transactionDate,
                fromLocation,
                toLocation,
                transTypeID,
                orderHeaderID,
                warehouseSupplimentID,
                updatedBy,
                updatedDate,
                transactionNo));

        }

        /// <summary>
        /// Update a ProductTransaction
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateProductTransaction(ProductTransaction wMS_ProductTransaction)
        {
            bool ret = SiteProvider.WMS.UpdateProductTransaction(new ProductTransactionDetails(
                wMS_ProductTransaction.TransactionID,
                wMS_ProductTransaction.LMID,
                wMS_ProductTransaction.Quantity,
                wMS_ProductTransaction.TransactionDate,
                wMS_ProductTransaction.FromLocation,
                wMS_ProductTransaction.ToLocation,
                wMS_ProductTransaction.TransTypeID,
                wMS_ProductTransaction.OrderHeaderID,
                wMS_ProductTransaction.WarehouseSupplimentID,
                wMS_ProductTransaction.UpdatedBy,
                wMS_ProductTransaction.UpdatedDate,
                wMS_ProductTransaction.TransactionNo));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Stock_Movement),
                    wMS_ProductTransaction.UpdatedBy, "Product Transaction", Actions.Update.ToString(),
                    "Product Transaction#" + wMS_ProductTransaction.TransactionID.ToString() + " has been Updated.");
            }

            BizObject.PurgeCacheItems("WMS_ProductTransaction");
            return ret;
        }


        /// <summary>
        /// Delete a ProductTransaction
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteProductTransaction(Int64 transactionID)
        {
            bool ret = SiteProvider.WMS.DeleteProductTransaction(transactionID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Stock_Movement),
                    Globals.LoggedinUserID(), "Product Transaction", Actions.Delete.ToString(),
                    String.Format("Transaction #" + transactionID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            }

            BizObject.PurgeCacheItems("WMS_ProductTransaction");
            return ret;
        }

        /// <summary>
        /// Returns a ProductTransaction object filled with the data taken from the input ProductTransactionDetails
        /// </summary>
        private static ProductTransaction GetProductTransactionFromProductTransactionDetails(ProductTransactionDetails wMS_ProductTransaction)
        {
            return wMS_ProductTransaction != null ? new ProductTransaction(
                wMS_ProductTransaction.TransactionID,
                wMS_ProductTransaction.LMID,
                wMS_ProductTransaction.Quantity,
                wMS_ProductTransaction.TransactionDate,
                wMS_ProductTransaction.FromLocation,
                wMS_ProductTransaction.ToLocation,
                wMS_ProductTransaction.TransTypeID,
                wMS_ProductTransaction.OrderHeaderID,
                wMS_ProductTransaction.WarehouseSupplimentID,
                wMS_ProductTransaction.UpdatedBy,
                wMS_ProductTransaction.UpdatedDate,
                wMS_ProductTransaction.TransactionNo) : null;
        }

        /// <summary>
        /// Returns a list of ProductTransaction objects filled with the data taken from the input list of ProductTransactionDetails
        /// </summary>
        internal static ListProductTransaction GetProductTransactionListFromProductTransactionDetailsList(ProductTransactionDetails.ListProductTransactionDetails recordset)
        {
            ListProductTransaction list_wMS_ProductTransaction = new ListProductTransaction();
            recordset.ForEach(delegate(ProductTransactionDetails record)
            {
                list_wMS_ProductTransaction.Add(ProductTransaction.GetProductTransactionFromProductTransactionDetails(record));
            });
            return list_wMS_ProductTransaction;
        }
        #endregion
    }
}