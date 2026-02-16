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
    public partial class SubContract : BaseWMS
    {
        #region ListSubContract custom collection
        public partial class ListSubContract : List<SubContract>
        {
            public ListSubContract() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<SubContract> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public SubContract()
        {
        }

        public SubContract(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? ProductID,decimal? ProdReqQty, decimal? ProdRecQty, string OutProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive)
        {
            this.OrderLineID = orderLineID;
            this.OrderHeaderID = orderHeaderID;
            this.ProductID = ProductID;
            this.PONo = PONo;
            this.ItemNoOfPO = ItemNoOfPO;
            this.ProdRecQty = ProdRecQty;
            this.ProdReqQty = ProdReqQty;
            this.OutProdDesc = OutProdDesc;
            this.UpdateUser = updatedBy;
            this.UpdateDate = updatedDate;
            this.CreateUser = createdBy;
            this.CreateDate = createDate;
            this.IsActive = IsActive;
        }

        public SubContract Clone()
        {
            SubContract newSubContract = new SubContract(
                this.OrderLineID,
                this.OrderHeaderID
                , this.PONo, this.ItemNoOfPO,
                this.ProductID,
            this.ProdReqQty,
            this.ProdRecQty,
            this.OutProdDesc,
             this.CreateUser,
            this.CreateDate,
            this.UpdateUser,
            this.UpdateDate,
            this.IsActive);
            return newSubContract;
        }
        #endregion

        #region properties
        private Int64 _ID;
        public Int64 ID
        {
            get { return _ID; }
            set { _ID = value; }
        }

        private Int64? _orderLineID;
        public Int64? OrderLineID
        {
            get
            {
                return _orderLineID;
            }
            set
            {
                _orderLineID = value;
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

        private Int64? _productID;
        public Int64? ProductID
        {
            get
            {
                return _productID;
            }
            set
            {
                _productID = value;
            }
        }

        private decimal? _prodReqQty;
        public decimal? ProdReqQty
        {
            get
            {
                return _prodReqQty;
            }
            set
            {
                _prodReqQty = value;
            }
        }

        private decimal? _prodRecQty;
        public decimal? ProdRecQty
        {
            get { return _prodRecQty; }
            set { _prodRecQty = value; }
        }

        public decimal? ProdRecIssueQty
        {
            get { return _prodRecQty; }
            set { _prodRecQty = value; }
        }



         private string _outProdDesc;
        public string OutProdDesc
        {
            get { return _outProdDesc; }
            set { _outProdDesc = value; }
        }

        private string _poNo;
        public string PONo
        {
            get
            {
                return _poNo;
            }
            set { _poNo = value; }
        }
        private decimal? _itemNoOfPO;
        public decimal? ItemNoOfPO
        {
            get { return _itemNoOfPO; }
            set { _itemNoOfPO = value; }
        }


        private int? _isActive;
        public int? IsActive
        {
            get { return _isActive; }
            set {_isActive=value;}
        }
        private Int64? _createUser;
        public Int64? CreateUser
        {
            get { return _createUser; }
            set { _createUser = value; }
        }
        private DateTime? _createDate;
        public DateTime? CreateDate
        {
            get { return _createDate; }
            set { _createDate = value; }
        }
        private Int64? _updateUser;
        public Int64? UpdateUser
        {
            get { return _updateUser; }
            set { _updateUser = value; }
        }
        private DateTime? _updateDate;
        public DateTime? UpdateDate
        {
            get { return _updateDate; }
            set { _updateDate = value; }
        }

        #endregion

        #region Custom properties
         #endregion

        #region child property collections
        #endregion

        #region parent objects

        
        private ProductSuppliment _productsupplimentProductSupplimentID = null;
        public ProductSuppliment ProductSupplimentByProductSupplimentID
        {
            get
            {
                if (_productsupplimentProductSupplimentID == null && this.ProductID != null)
                    _productsupplimentProductSupplimentID = ProductSuppliment.GetProductSupplimentByID((Int64)this.ProductID);
                return _productsupplimentProductSupplimentID;
            }
            set { }
        }

        
#endregion

        #region child collections
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListSubContract GetSubContractOrderLines()
        {
            return SubContract.GetSubContractOrderLines("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListSubContract GetSubContractOrderLines(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListSubContract list_SubContract = null;
            string key = "WMS_SubContract_GetOrderLine_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_SubContract = (ListSubContract)data;
            }
            else
            {
                list_SubContract = SubContract.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetSubContractOrderLines(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_SubContract);
            }
            return list_SubContract;
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetSubContractOrderLinesCount()
        {
            int OrderLineCount = 0;
            string key = "WMS_SubContract_GetOrderLinesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetSubContractOrderLinesCount();
                BaseWMS.CacheData(key, OrderLineCount);
            }
            return OrderLineCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all OrderLine by OrderHeaderID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListSubContract GetOrderLinesOrderHeaderID(Int64 orderHeaderID)
        {
            return SubContract.GetOrderLinesOrderHeaderID(orderHeaderID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListSubContract GetOrderLinesOrderHeaderID(Int64 orderHeaderID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListSubContract list_WMS_OrderLine = null;

            string key = "WMS_SubContractGetOrderLinesOrderHeaderIDOrderHeaderID_" + orderHeaderID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderLine = (ListSubContract)data;
            }
            else
            {
                list_WMS_OrderLine = SubContract.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetSubContractOrderLinesOrderHeaderID(orderHeaderID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderLine);
            }
            return list_WMS_OrderLine;
        }


        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static BOM.ListBOM GetBOMsPOLevel1(long orderlineid)
        {
            BOM.ListBOM list_BOM = null;

            list_BOM = BOM.GetBOMListFromBOMDetailsList(SiteProvider.WMS.GetBOMsPOLevel1(orderlineid));
            return list_BOM;
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetOrderLinesOrderHeaderIDCount(Int64 orderHeaderID)
        {
            int OrderLineCount = 0;
            string key = "WMS_SubContractGetOrderLinesOrderHeaderIDOrderHeaderID_" + orderHeaderID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetSubContractOrderLinesOrderHeaderIDCount(orderHeaderID);
                BaseWMS.CacheData(key, OrderLineCount);
            }
            return OrderLineCount;
        }

        
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of OrderLine filtered by id
        /// </summary>
        /// 
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static SubContract GetSubContractOrderLineByID(Int64 orderLineID)
        {
            SubContract wMS_OrderLineByID = null;
            string key = "WMS_SubContract_GetOrderLineByID_" + orderLineID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_OrderLineByID = (SubContract)data;
            }
            else
            {
                wMS_OrderLineByID = SubContract.GetSubContractOrderLineFromOrderLineDetails(SiteProvider.WMS.GetSubContractOrderLineByID(orderLineID));
                BaseWMS.CacheData(key, wMS_OrderLineByID);
            }
            return wMS_OrderLineByID;
        }


        /// <summary>
        /// Insert a OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSubContractOrderLine(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? ProductID, decimal? ProdReqQty, decimal? ProdRecQty, string OutProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive)
        {
            int ret = SiteProvider.WMS.InsertSubContractOrderLine(new SubContractDetails(
                orderLineID,
                orderHeaderID
                , PONo, ItemNoOfPO,
                ProductID,
            ProdReqQty,
            ProdRecQty,
            OutProdDesc,
            createdBy,
            createDate,
            updatedBy,
            updatedDate,
            IsActive));

            BizObject.PurgeCacheItems("WMS_SubContractOrderLine");
            return ret;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteSubContractOrderHeaderID(long orderheaderid)
        {
            return SiteProvider.WMS.DeleteSubContractOrderHeaderID(orderheaderid);
        }
        /// <summary>
        /// Update a OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateSubContractOrderLine1(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? ProductID, decimal? ProdReqQty, decimal? ProdRecQty, string OutProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive)
        {
            return SubContract.UpdateSubContractOrderLine(new SubContract(
                orderLineID,
                orderHeaderID
                , PONo, ItemNoOfPO,
                ProductID,
            ProdReqQty,
            ProdRecQty,
            OutProdDesc,
            createdBy,
            createDate,
            updatedBy,
            updatedDate,
            IsActive));
        }

        /// <summary>
        /// Update a OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateSubContractOrderLine(SubContract wMS_OrderLine)
        {
            bool ret = SiteProvider.WMS.UpdateSubContractOrderLine(new SubContractDetails(
                wMS_OrderLine.OrderLineID,
                wMS_OrderLine.OrderHeaderID,
                wMS_OrderLine.PONo,
                wMS_OrderLine.ItemNoOfPO,
                wMS_OrderLine.ProductID,
            wMS_OrderLine.ProdReqQty,
            wMS_OrderLine.ProdRecQty,
            wMS_OrderLine.OutProdDesc,
            wMS_OrderLine.CreateUser,
            wMS_OrderLine.CreateDate,
            wMS_OrderLine.UpdateUser,
            wMS_OrderLine.UpdateDate,
            wMS_OrderLine.IsActive));

            BizObject.PurgeCacheItems("WMS_SubContractOrderLine");
            return ret;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSubContractOrderLine(SubContract wMS_OrderLine)
        {
            int ret = SiteProvider.WMS.InsertSubContractOrderLine(new SubContractDetails(
                wMS_OrderLine.OrderLineID,
                wMS_OrderLine.OrderHeaderID,
                wMS_OrderLine.PONo,
                wMS_OrderLine.ItemNoOfPO,
                wMS_OrderLine.ProductID,
            wMS_OrderLine.ProdReqQty,
            wMS_OrderLine.ProdRecQty,
            wMS_OrderLine.OutProdDesc,
            wMS_OrderLine.CreateUser,
            wMS_OrderLine.CreateDate,
            wMS_OrderLine.UpdateUser,
            wMS_OrderLine.UpdateDate,
            wMS_OrderLine.IsActive));

            BizObject.PurgeCacheItems("WMS_SubContractOrderLine");
            return ret;
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSubContractOrderLine1(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? ProductID, decimal? ProdReqQty, decimal? ProdRecQty, string OutProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive)
        {
            int ret = SiteProvider.WMS.InsertSubContractOrderLine(new SubContractDetails(orderLineID,orderHeaderID,PONo,ItemNoOfPO,
            ProductID,ProdReqQty,ProdRecQty,OutProdDesc,createdBy,createDate,updatedBy,updatedDate,IsActive));

            BizObject.PurgeCacheItems("WMS_SubContractOrderLine");
            return ret;
        }

        #endregion

        private static SubContract GetSubContractOrderLineFromOrderLineDetails(SubContractDetails wMS_OrderLine)
        {
            return wMS_OrderLine != null ? new SubContract(
                wMS_OrderLine.OrderLineID,
                wMS_OrderLine.OrderHeaderID,
                wMS_OrderLine.PONo,
                wMS_OrderLine.ItemNoOfPO,
                wMS_OrderLine.ProductID,
            wMS_OrderLine.ProdReqQty,
            wMS_OrderLine.ProdRecQty,
            wMS_OrderLine.OutProdDesc,
            wMS_OrderLine.CreateUser,
            wMS_OrderLine.CreateDate,
            wMS_OrderLine.UpdateUser,
            wMS_OrderLine.UpdateDate,
            wMS_OrderLine.IsActive) : null;
        }

        /// <summary>
        /// Returns a list of OrderLine objects filled with the data taken from the input list of OrderLineDetails
        /// </summary>
        internal static SubContract.ListSubContract GetOrderLineListFromOrderLineDetailsList(SubContractDetails.ListSubContractDetails recordset)
        {
            SubContract.ListSubContract list_wMS_OrderLine = new SubContract.ListSubContract();
            recordset.ForEach(delegate(SubContractDetails record)
            {
                list_wMS_OrderLine.Add(SubContract.GetSubContractOrderLineFromOrderLineDetails(record));
            });
            return list_wMS_OrderLine;
        }
    }
}