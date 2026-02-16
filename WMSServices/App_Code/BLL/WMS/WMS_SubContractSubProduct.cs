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
    public partial class SubContractSubProduct : BaseWMS
    {
        #region ListSubContract custom collection
        public partial class ListSubContractSubProduct : List<SubContractSubProduct>
        {
            public ListSubContractSubProduct() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<SubContractSubProduct> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public SubContractSubProduct()
        {
        }

        public SubContractSubProduct(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? SubProductID, decimal? SubProdReqQty, decimal? SubProdRecQty, string OutSubProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive, long? AltProductID, int AltQty)
        {
            this.OrderLineID = orderLineID;
            this.OrderHeaderID = orderHeaderID;
            this.SubProductID = SubProductID;
            this.PONo = PONo;
            this.ItemNoOfPO = ItemNoOfPO;
            this.SubProdRecQty = SubProdRecQty;
            this.SubProdReqQty = SubProdReqQty;
            this.OutSubProdDesc = OutSubProdDesc;
            this.UpdateUser = updatedBy;
            this.UpdateDate = updatedDate;
            this.CreateUser = createdBy;
            this.CreateDate = createDate;
            this.IsActive = IsActive;
            this.AltProductID = AltProductID;
            this.AltQty = AltQty;
        }

        public SubContractSubProduct Clone()
        {
            SubContractSubProduct newSubContract = new SubContractSubProduct(
                this.OrderLineID,
                this.OrderHeaderID
                , this.PONo, this.ItemNoOfPO,
                this.SubProductID,
            this.SubProdReqQty,
            this.SubProdRecQty,
            this.OutSubProdDesc,
            this.CreateUser,
            this.CreateDate,
            this.UpdateUser,
            this.UpdateDate,
            this.IsActive,
            this.AltProductID,
            this.AltQty);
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

        private decimal? _itemNoOfPO;
        public decimal? ItemNoOfPO
        {
            get { return _itemNoOfPO; }
            set { _itemNoOfPO = value; }
        }
        private Int64? _subProductID;
        public Int64? SubProductID
        {
            get
            {
                return _subProductID;
            }
            set
            {
                _subProductID = value;
            }
        }

        private decimal? _subProdReqQty;
        public decimal? SubProdReqQty
        {
            get
            {
                return _subProdReqQty;
            }
            set
            {
                _subProdReqQty = value;
            }
        }

        private decimal? _subProdRecQty;
        public decimal? SubProdRecQty
        {
            get { return _subProdRecQty; }
            set { _subProdRecQty = value; }
        }

        public decimal? SubProdRecIssueQty
        {
            get { return _subProdRecQty; }
            set { _subProdRecQty = value; }
        }

         private string _outSubProdDesc;
        public string OutSubProdDesc
        {
            get { return _outSubProdDesc; }
            set { _outSubProdDesc = value; }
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

        private int? _isActive;
        public int? IsActive
        {
            get { return _isActive; }
            set { _isActive = value; }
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
        private long? _altProductID;
        public long? AltProductID
        {
            get { return _altProductID; }
            set { _altProductID = value; }
        }
        private int _altQty;
        public int AltQty
        {
            get { return _altQty; }
            set { _altQty = value; }
        }
        #endregion

        #region Custom properties
        #endregion

        #region child property collections
        #endregion

        #region parent objects


         private ProductSuppliment _productsupplimentSubProductSupplimentID = null;
        public ProductSuppliment ProductSupplimentBySubProductSupplimentID
        {
            get
            {
                if (_productsupplimentSubProductSupplimentID == null && this.SubProductID != null)
                    _productsupplimentSubProductSupplimentID = ProductSuppliment.GetProductSupplimentByID((Int64)this.SubProductID);
                return _productsupplimentSubProductSupplimentID;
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
        public static ListSubContractSubProduct GetSubContractSubProductOrderLines()
        {
            return SubContractSubProduct.GetSubContractSubProductOrderLines("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all OrderLine
        /// </summary>

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListSubContractSubProduct GetSubContractSubProductOrderLinesOrderLineID(Int64 orderlineid, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListSubContractSubProduct list_SubContract = null;
            list_SubContract = SubContractSubProduct.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetSubContractSubProductOrderLinesOrderLineID(orderlineid, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
            return list_SubContract;
        }
       
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListSubContractSubProduct GetSubContractSubProductOrderLines(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListSubContractSubProduct list_SubContract = null;
            string key = "WMS_SubContractSubProduct_GetOrderLine_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_SubContract = (ListSubContractSubProduct)data;
            }
            else
            {
                list_SubContract = SubContractSubProduct.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetSubContractSubProductOrderLines(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_SubContract);
            }
            return list_SubContract;
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetSubContractSubProductOrderLinesCount()
        {
            int OrderLineCount = 0;
            string key = "WMS_SubContractSubProduct_GetOrderLinesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetSubContractSubProductOrderLinesCount();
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
        public static ListSubContractSubProduct GetOrderLinesSubProductOrderHeaderID(Int64 orderHeaderID)
        {
            return SubContractSubProduct.GetOrderLinesSubProductOrderHeaderID(orderHeaderID, "", 0, BizObject.MAXROWS);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static int GetAltProductIDCount(Int64 altProductID)
        {
            return SiteProvider.WMS.GetAltProductIDCount(altProductID);
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListSubContractSubProduct GetOrderLinesSubProductOrderHeaderID(Int64 orderHeaderID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListSubContractSubProduct list_WMS_OrderLine = null;

            string key = "WMS_SubContractSubProductGetOrderLinesOrderHeaderIDOrderHeaderID_" + orderHeaderID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderLine = (ListSubContractSubProduct)data;
            }
            else
            {
                list_WMS_OrderLine = SubContractSubProduct.GetOrderLineListFromOrderLineDetailsList(SiteProvider.WMS.GetSubContractSubProductOrderLinesOrderHeaderID(orderHeaderID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderLine);
            }
            return list_WMS_OrderLine;
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        public static int GetOrderLinesSubProductOrderHeaderIDCount(Int64 orderHeaderID)
        {
            int OrderLineCount = 0;
            string key = "WMS_SubContractSubProductGetOrderLinesOrderHeaderIDOrderHeaderID_" + orderHeaderID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderLineCount = (int)data;
            }
            else
            {
                OrderLineCount = SiteProvider.WMS.GetSubContractSubProductOrderLinesOrderHeaderIDCount(orderHeaderID);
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
        public static SubContractSubProduct GetSubContractSubProductOrderLineByID(Int64 orderLineID, Int64 subProductID)
        {
            SubContractSubProduct wMS_OrderLineByID = null;
            string key = "WMS_SubContractSubProduct_GetOrderLineByID_" + orderLineID.ToString() + "_" + subProductID.ToString();

            object data = BizObject.Cache[key];
            //if (BaseWMS.Settings.EnableCaching && data != null)
            //{
            //    wMS_OrderLineByID = (SubContractSubProduct)data;
            //}
            //else
            //{
            wMS_OrderLineByID = SubContractSubProduct.GetSubContractOrderLineFromOrderLineDetails(SiteProvider.WMS.GetSubContractSubProductOrderLineByID(orderLineID, subProductID));
                BaseWMS.CacheData(key, wMS_OrderLineByID);
            //}
            return wMS_OrderLineByID;
        }


        /// <summary>
        /// Insert a OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSubContractSubProductOrderLine(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? SubProductID, decimal? SubProdReqQty, decimal? SubProdRecQty, string OutSubProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive, long? AltProductID, int AltQty)
        {
            int ret = SiteProvider.WMS.InsertSubContractSubProductOrderLine(new SubContractSubProductDetails(
                orderLineID,
                orderHeaderID
                , PONo, ItemNoOfPO,
                SubProductID,
            SubProdReqQty,
            SubProdRecQty,
            OutSubProdDesc,
            createdBy,
            createDate,
            updatedBy,
            updatedDate,
            IsActive, AltProductID, AltQty));

            BizObject.PurgeCacheItems("WMS_SubContractOrderLine");
            return ret;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteSubContractSubProductOrderHeaderID(long orderheaderid)
        {
            return SiteProvider.WMS.DeleteSubContractSubProductOrderHeaderID(orderheaderid);
        }
        /// <summary>
        /// Update a OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateSubContractSubProductOrderLine1(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? SubProductID, decimal? SubProdReqQty, decimal? SubProdRecQty, string OutSubProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive, long? AltProductID, int AltQty)
        {
            return SubContractSubProduct.UpdateSubContractSubProductOrderLine(new SubContractSubProduct(
                orderLineID,
                orderHeaderID
                , PONo, ItemNoOfPO,
                SubProductID,
            SubProdReqQty,
            SubProdRecQty,
            OutSubProdDesc,
            createdBy,
            createDate,
            updatedBy,
            updatedDate,
            IsActive, AltProductID, AltQty));
        }

        /// <summary>
        /// Update a OrderLine
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateSubContractSubProductOrderLine(SubContractSubProduct wMS_SubContractOrderLine)
        {
            bool ret = SiteProvider.WMS.UpdateSubContractSubProductOrderLine(new SubContractSubProductDetails(
                wMS_SubContractOrderLine.OrderLineID,
                wMS_SubContractOrderLine.OrderHeaderID,
                wMS_SubContractOrderLine.PONo, wMS_SubContractOrderLine.ItemNoOfPO,
                wMS_SubContractOrderLine.SubProductID,
             wMS_SubContractOrderLine.SubProdReqQty,
            wMS_SubContractOrderLine.SubProdRecQty,
            wMS_SubContractOrderLine.OutSubProdDesc,
            wMS_SubContractOrderLine.CreateUser,
            wMS_SubContractOrderLine.CreateDate,
            wMS_SubContractOrderLine.UpdateUser,
            wMS_SubContractOrderLine.UpdateDate,
            wMS_SubContractOrderLine.IsActive,
            wMS_SubContractOrderLine.AltProductID,
            wMS_SubContractOrderLine.AltQty));

            BizObject.PurgeCacheItems("WMS_SubContractSubProductOrderLine");
            return ret;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSubContractSubProductOrderLine(SubContractSubProduct wMS_OrderLine)
        {
            int ret = SiteProvider.WMS.InsertSubContractSubProductOrderLine(new SubContractSubProductDetails(
                wMS_OrderLine.OrderLineID,
                wMS_OrderLine.OrderHeaderID,
                wMS_OrderLine.PONo, wMS_OrderLine.ItemNoOfPO,
                wMS_OrderLine.SubProductID,
             wMS_OrderLine.SubProdReqQty,
            wMS_OrderLine.SubProdRecQty,
            wMS_OrderLine.OutSubProdDesc,
            wMS_OrderLine.CreateUser,
            wMS_OrderLine.CreateDate,
            wMS_OrderLine.UpdateUser,
            wMS_OrderLine.UpdateDate,
            wMS_OrderLine.IsActive,
            wMS_OrderLine.AltProductID,
            wMS_OrderLine.AltQty));

            BizObject.PurgeCacheItems("WMS_SubContractOrderLine");
            return ret;
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertSubContractSubProductOrderLine1(Int64? orderLineID, Int64? orderHeaderID, string PONo, decimal? ItemNoOfPO, Int64? SubProductID,decimal? SubProdReqQty, decimal? SubProdRecQty, string OutSubProdDesc, long? createdBy, DateTime? createDate, long? updatedBy, DateTime? updatedDate, int? IsActive, long? AltProductID, int AltQty)
        {
            int ret = SiteProvider.WMS.InsertSubContractSubProductOrderLine(new SubContractSubProductDetails(orderLineID, orderHeaderID, PONo, ItemNoOfPO,
            SubProductID, SubProdReqQty, SubProdRecQty, OutSubProdDesc, createdBy, createDate, updatedBy, updatedDate, IsActive, AltProductID, AltQty));

            BizObject.PurgeCacheItems("WMS_SubContractOrderLine");
            return ret;
        }



        #endregion

        private static SubContractSubProduct GetSubContractOrderLineFromOrderLineDetails(SubContractSubProductDetails wMS_OrderLine)
        {
            return wMS_OrderLine != null ? new SubContractSubProduct(
                wMS_OrderLine.OrderLineID,
                wMS_OrderLine.OrderHeaderID,
                wMS_OrderLine.PONo,
                wMS_OrderLine.ItemNoOfPO,
                wMS_OrderLine.SubProductID,
             wMS_OrderLine.SubProdReqQty,
            wMS_OrderLine.SubProdRecQty,
            wMS_OrderLine.OutSubProdDesc,
            wMS_OrderLine.CreateUser,
            wMS_OrderLine.CreateDate,
            wMS_OrderLine.UpdateUser,
            wMS_OrderLine.UpdateDate,
            wMS_OrderLine.IsActive,
            wMS_OrderLine.AltProductID,
            wMS_OrderLine.AltQty) : null;
        }

        /// <summary>
        /// Returns a list of OrderLine objects filled with the data taken from the input list of OrderLineDetails
        /// </summary>
        internal static SubContractSubProduct.ListSubContractSubProduct GetOrderLineListFromOrderLineDetailsList(SubContractSubProductDetails.ListSubContractSubProductDetails recordset)
        {
            SubContractSubProduct.ListSubContractSubProduct list_wMS_OrderLine = new SubContractSubProduct.ListSubContractSubProduct();
            recordset.ForEach(delegate(SubContractSubProductDetails record)
            {
                list_wMS_OrderLine.Add(SubContractSubProduct.GetSubContractOrderLineFromOrderLineDetails(record));
            });
            return list_wMS_OrderLine;
        }
    }
}