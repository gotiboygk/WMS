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
    public partial class POHeader : BaseInventory
    {
        #region ListPOHeader custom collection
        public partial class ListPOHeader : List<POHeader>
        {
            public ListPOHeader () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<POHeader> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public POHeader() 
        {
            this.PODetails = new BLL.Inventory.PODetail.ListPODetail();
            this.POLogs = new BLL.Inventory.POLog.ListPOLog();
        }

        public POHeader(decimal pONo, string supplierID, int masterLotNo, DateTime pODate, Byte pOPriority, string currency, double exRate, string userID, DateTime createDate, string refNo, DateTime? deliveryDate, int warehouseid)
        {
            this.PONo = pONo;
            this.SupplierID = supplierID;
            this.MasterLotNo = masterLotNo;
            this.PODate = pODate;
            this.POPriority = pOPriority;
            this.Currency = currency;
            this.ExRate = exRate;
            this.UserID = userID;
            this.CreateDate = createDate;
            this.RefNo = refNo;
            this.DeliveryDate = deliveryDate;
            this.Warehouseid = warehouseid;
        }

        public POHeader Clone() 
        { 
            POHeader newPOHeader = new POHeader(
                this.PONo,
                this.SupplierID,
                this.MasterLotNo,
                this.PODate,
                this.POPriority,
                this.Currency,
                this.ExRate,
                this.UserID,
                this.CreateDate,
                this.RefNo,
                this.DeliveryDate,
                this.Warehouseid);
            newPOHeader.PODetails = this.PODetails;
            newPOHeader.POLogs = this.POLogs;
            return newPOHeader;
        }
        #endregion

        #region properties
        private decimal _pONo;
        public decimal PONo
        {
            get 
            { 
                return _pONo;
            }
            set 
            { 
                _pONo = value; 
            }
        }

        private string _supplierID;
        public string SupplierID
        {
            get 
            { 
                return _supplierID;
            }
            set 
            { 
                if (value != null && value.Length > 5)
                    throw new ArgumentOutOfRangeException("Invalid value for SupplierID", value, value.ToString());
                _supplierID = value; 
            }
        }

        private int _masterLotNo;
        public int MasterLotNo
        {
            get 
            { 
                return _masterLotNo;
            }
            set 
            { 
                _masterLotNo = value; 
            }
        }

        private DateTime _pODate;
        public DateTime PODate
        {
            get 
            { 
                return _pODate;
            }
            set 
            { 
                _pODate = value; 
            }
        }

        private Byte _pOPriority;
        public Byte POPriority
        {
            get 
            { 
                return _pOPriority;
            }
            set 
            { 
                _pOPriority = value; 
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

        private double _exRate;
        public double ExRate
        {
            get 
            { 
                return _exRate;
            }
            set 
            { 
                _exRate = value; 
            }
        }

        private string _userID;
        public string UserID
        {
            get 
            { 
                return _userID;
            }
            set 
            { 
                if (value != null && value.Length > 10)
                    throw new ArgumentOutOfRangeException("Invalid value for UserID", value, value.ToString());
                _userID = value; 
            }
        }

        private DateTime _createDate;
        public DateTime CreateDate
        {
            get 
            { 
                return _createDate;
            }
            set 
            { 
                _createDate = value; 
            }
        }

        private string _refNo;
        public string RefNo
        {
            get 
            { 
                return _refNo;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for RefNo", value, value.ToString());
                _refNo = value; 
            }
        }

        private DateTime? _deliveryDate;
        public DateTime? DeliveryDate
        {
            get 
            { 
                return _deliveryDate;
            }
            set 
            { 
                _deliveryDate = value; 
            }
        }

        private int _warehouseid;
        public int Warehouseid
        {
            get 
            { 
                return _warehouseid;
            }
            set 
            { 
                _warehouseid = value; 
            }
        }

        public string DefaultLookUpText
        {
            get { return this.Currency; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        public BLL.Inventory.PODetail.ListPODetail PODetails { get; set; }
        public BLL.Inventory.POLog.ListPOLog POLogs { get; set; }
        #endregion

        #region parent objects
        #endregion

        #region child collections

        private BLL.Inventory.PODetail.ListPODetail _podetailsPONoSupplierIDMasterLotNo = null;
        public BLL.Inventory.PODetail.ListPODetail PODetailsByPONoSupplierIDMasterLotNo
        {
            get
            {
                if (_podetailsPONoSupplierIDMasterLotNo == null)
                    _podetailsPONoSupplierIDMasterLotNo = BLL.Inventory.PODetail.GetPODetailsPONoSupplierIDMasterLotNo(this.PONo, this.SupplierID, this.MasterLotNo);
                return _podetailsPONoSupplierIDMasterLotNo;
            }
        }

        private BLL.Inventory.POLog.ListPOLog _pologsPONoSupplierIDMasterLotNo = null;
        public BLL.Inventory.POLog.ListPOLog POLogsByPONoSupplierIDMasterLotNo
        {
            get
            {
                if (_pologsPONoSupplierIDMasterLotNo == null)
                    _pologsPONoSupplierIDMasterLotNo = BLL.Inventory.POLog.GetPOLogsPONoSupplierIDMasterLotNo(this.PONo, this.SupplierID, this.MasterLotNo);
                return _pologsPONoSupplierIDMasterLotNo;
            }
        }
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all POHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListPOHeader GetPOHeaders()
        {
            return POHeader.GetPOHeaders("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all POHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListPOHeader GetPOHeaders(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListPOHeader list_POHeader = null;
            string key = "Inventory_POHeader_GetPOHeader_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_POHeader = (ListPOHeader)data;
            }
            else
            {
                list_POHeader = POHeader.GetPOHeaderListFromPOHeaderDetailsList(SiteProvider.Inventory.GetPOHeaders(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_POHeader);
            }
            return list_POHeader;
        }

        /// <summary>
        /// Returns the total number of POHeader
        /// </summary>
        public static int GetPOHeadersCount()
        {
            int POHeaderCount = 0;
            string key = "Inventory_POHeader_GetPOHeadersCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                POHeaderCount = (int)data;
            }
            else
            {
                POHeaderCount = SiteProvider.Inventory.GetPOHeadersCount();
                BaseInventory.CacheData(key, POHeaderCount);
            }
            return POHeaderCount;
        } 
        
        
        #region many to many methods

        /// <summary>
        ///  Returns a collection with all POStatus by PONoSupplierIDMasterLotNo
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static BLL.Inventory.POStatus.ListPOStatus GetPOStatusListFromPOHeader(decimal pONo, string supplierID, int masterLotNo)
        {
            return BLL.Inventory.POHeader.GetPOStatusListFromPOHeader(pONo, supplierID, masterLotNo, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static BLL.Inventory.POStatus.ListPOStatus GetPOStatusListFromPOHeader(decimal pONo, string supplierID, int masterLotNo, string sortExpression, int startRowIndex, int maximumRows)
        {
            BLL.Inventory.POStatus.ListPOStatus list_POStatus = null;

            string key = "Inventory_POStatusGetPOStatusListFromPOHeaderPONo_SupplierID_MasterLotNo_" + pONo.ToString() + "_" + supplierID.ToString() + "_" + masterLotNo.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BLL.Inventory.BaseInventory.Settings.EnableCaching && data != null)
            {
                list_POStatus = (BLL.Inventory.POStatus.ListPOStatus)data;
            }
            else
            {
                list_POStatus = BLL.Inventory.POStatus.GetPOStatusListFromPOStatusDetailsList(SiteProvider.Inventory.GetPOStatusListFromPOHeader(pONo, supplierID, masterLotNo, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BLL.Inventory.BaseInventory.CacheData(key, list_POStatus);
            }
            return list_POStatus;
        }

        /// <summary>
        /// Returns the total number of POStatus
        /// </summary>
        public static int GetPOStatusListFromPOHeaderCount(decimal pONo, string supplierID, int masterLotNo)
        {
            int POStatusCount = 0;
            string key = "Inventory_POStatusGetPOStatusListFromPOHeaderCountPONo_SupplierID_MasterLotNo_" + pONo.ToString() + "_" + supplierID.ToString() + "_" + masterLotNo.ToString() + "_" + "Count"; 

            object data = BizObject.Cache[key];
            if (BLL.Inventory.BaseInventory.Settings.EnableCaching && data != null)
            {
                POStatusCount = (int)data;
            }
            else
            {
                POStatusCount = SiteProvider.Inventory.GetPOStatusListFromPOHeaderCount(pONo, supplierID, masterLotNo);
                BLL.Inventory.BaseInventory.CacheData(key, POStatusCount);
            }
            return POStatusCount;
        }
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of POHeader filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static POHeader GetPOHeaderByID(decimal pONo, string supplierID, int masterLotNo)
        {
            POHeader pOHeaderByID = null;
            string key = "Inventory_POHeader_GetPOHeaderByID_" + pONo.ToString() + "_" + supplierID.ToString() + "_" + masterLotNo.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                pOHeaderByID = (POHeader)data;
            }
            else
            {
                pOHeaderByID = POHeader.GetPOHeaderFromPOHeaderDetails(SiteProvider.Inventory.GetPOHeaderByID(pONo, supplierID, masterLotNo));
                BaseInventory.CacheData(key, pOHeaderByID);
            }
            return pOHeaderByID;
        }
        
        
        /// <summary>
        /// Insert a POHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertPOHeader(decimal pONo, string supplierID, int masterLotNo, DateTime pODate, Byte pOPriority, string currency, double exRate, string userID, DateTime createDate, string refNo, DateTime? deliveryDate, int warehouseid)
        {
            int ret = SiteProvider.Inventory.InsertPOHeader(new POHeaderDetails(
                pONo,
                supplierID,
                masterLotNo,
                pODate,
                pOPriority,
                currency,
                exRate,
                userID,
                createDate,
                refNo,
                deliveryDate,
                warehouseid));

            BizObject.PurgeCacheItems("Inventory_POHeader");
            return ret;
        }
        
        /// <summary>
        /// Update a POHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdatePOHeader(decimal pONo, string supplierID, int masterLotNo, DateTime pODate, Byte pOPriority, string currency, double exRate, string userID, DateTime createDate, string refNo, DateTime? deliveryDate, int warehouseid)
        {
            return POHeader.UpdatePOHeader(new POHeader(
                pONo,
                supplierID,
                masterLotNo,
                pODate,
                pOPriority,
                currency,
                exRate,
                userID,
                createDate,
                refNo,
                deliveryDate,
                warehouseid));
        }

        /// <summary>
        /// Update a POHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdatePOHeader(POHeader pOHeader)
        {
            bool ret = SiteProvider.Inventory.UpdatePOHeader(new POHeaderDetails(
                pOHeader.PONo,
                pOHeader.SupplierID,
                pOHeader.MasterLotNo,
                pOHeader.PODate,
                pOHeader.POPriority,
                pOHeader.Currency,
                pOHeader.ExRate,
                pOHeader.UserID,
                pOHeader.CreateDate,
                pOHeader.RefNo,
                pOHeader.DeliveryDate,
                pOHeader.Warehouseid));

            BizObject.PurgeCacheItems("Inventory_POHeader");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a POHeader
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeletePOHeader(decimal pONo, string supplierID, int masterLotNo)
        {
            bool ret = SiteProvider.Inventory.DeletePOHeader(pONo, supplierID, masterLotNo);

            BizObject.PurgeCacheItems("Inventory_POHeader");
            return ret;
        }

        /// <summary>
        /// Returns a POHeader object filled with the data taken from the input POHeaderDetails
        /// </summary>
        private static POHeader GetPOHeaderFromPOHeaderDetails(POHeaderDetails pOHeader)
        {
            return pOHeader != null ? new POHeader(
                pOHeader.PONo,
                pOHeader.SupplierID,
                pOHeader.MasterLotNo,
                pOHeader.PODate,
                pOHeader.POPriority,
                pOHeader.Currency,
                pOHeader.ExRate,
                pOHeader.UserID,
                pOHeader.CreateDate,
                pOHeader.RefNo,
                pOHeader.DeliveryDate,
                pOHeader.Warehouseid) : null;
        }

        /// <summary>
        /// Returns a list of POHeader objects filled with the data taken from the input list of POHeaderDetails
        /// </summary>
        internal static ListPOHeader GetPOHeaderListFromPOHeaderDetailsList(POHeaderDetails.ListPOHeaderDetails recordset)
        {
            ListPOHeader list_pOHeader = new ListPOHeader();
            recordset.ForEach(delegate(POHeaderDetails record)
            {
                list_pOHeader.Add(POHeader.GetPOHeaderFromPOHeaderDetails(record));
            });
            return list_pOHeader;
        }
        #endregion
    }
}