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
    public partial class OrderType : BaseWMS
    {
        #region ListOrderType custom collection
        public partial class ListOrderType : List<OrderType>
        {
            public ListOrderType () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<OrderType> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public OrderType() 
        {
            this.OrderHeaders = new BLL.WMS.OrderHeader.ListOrderHeader();
        }

        public OrderType(int orderTypeID, string orderType, int? updatedBy, DateTime? updatedDate)
        {
            this.OrderTypeID = orderTypeID;
            this.OrderTypeProperty = orderType;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }

        public OrderType Clone() 
        { 
            OrderType newOrderType = new OrderType(
                this.OrderTypeID,
                this.OrderTypeProperty,
                this.UpdatedBy,
                this.UpdatedDate);
            newOrderType.OrderHeaders = this.OrderHeaders;
            return newOrderType;
        }
        #endregion

        #region properties
        private int _orderTypeID;
        public int OrderTypeID
        {
            get 
            { 
                return _orderTypeID;
            }
            set 
            { 
                _orderTypeID = value; 
            }
        }

        private string _orderType;
        public string OrderTypeProperty
        {
            get 
            { 
                return _orderType;
            }
            set 
            { 
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for OrderTypeProperty", value, value.ToString());
                _orderType = value; 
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

        public string DefaultLookUpText
        {
            get { return this.OrderTypeProperty; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        [XmlIgnore]
        public BLL.WMS.OrderHeader.ListOrderHeader OrderHeaders { get; set; }
        #endregion

        #region parent objects

        private User _userUpdatedBy = null;
        [XmlIgnore]
        public User UserByUpdatedBy
        {
            get {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
        }
        #endregion

        #region child collections

        private BLL.WMS.OrderHeader.ListOrderHeader _orderheadersOrderTypeID = null;
        [XmlIgnore]
        public BLL.WMS.OrderHeader.ListOrderHeader OrderHeadersByOrderTypeID
        {
            get
            {
                if (_orderheadersOrderTypeID == null)
                    _orderheadersOrderTypeID = BLL.WMS.OrderHeader.GetOrderHeadersOrderTypeID(this.OrderTypeID);
                return _orderheadersOrderTypeID;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all OrderType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderType GetOrderTypes()
        {
            return OrderType.GetOrderTypes("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all OrderType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderType GetOrderTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderType list_OrderType = null;
            string key = "WMS_OrderType_GetOrderType_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_OrderType = (ListOrderType)data;
            }
            else
            {
                list_OrderType = OrderType.GetOrderTypeListFromOrderTypeDetailsList(SiteProvider.WMS.GetOrderTypes(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_OrderType);
            }
            return list_OrderType;
        }

        /// <summary>
        /// Returns the total number of OrderType
        /// </summary>
        public static int GetOrderTypesCount()
        {
            int OrderTypeCount = 0;
            string key = "WMS_OrderType_GetOrderTypesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderTypeCount = (int)data;
            }
            else
            {
                OrderTypeCount = SiteProvider.WMS.GetOrderTypesCount();
                BaseWMS.CacheData(key, OrderTypeCount);
            }
            return OrderTypeCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all OrderType by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderType GetOrderTypesUpdatedBy(int userID)
        {
            return OrderType.GetOrderTypesUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderType GetOrderTypesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderType list_WMS_OrderType = null;

            string key = "WMS_OrderTypeGetOrderTypesUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderType = (ListOrderType)data;
            }
            else
            {
                list_WMS_OrderType = OrderType.GetOrderTypeListFromOrderTypeDetailsList(SiteProvider.WMS.GetOrderTypesUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderType);
            }
            return list_WMS_OrderType;
        }

        /// <summary>
        /// Returns the total number of OrderType
        /// </summary>
        public static int GetOrderTypesUpdatedByCount(int userID)
        {
            int OrderTypeCount = 0;
            string key = "WMS_OrderTypeGetOrderTypesUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderTypeCount = (int)data;
            }
            else
            {
                OrderTypeCount = SiteProvider.WMS.GetOrderTypesUpdatedByCount(userID);
                BaseWMS.CacheData(key, OrderTypeCount);
            }
            return OrderTypeCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of OrderType filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static OrderType GetOrderTypeByID(int orderTypeID)
        {
            OrderType wMS_OrderTypeByID = null;
            string key = "WMS_OrderType_GetOrderTypeByID_" + orderTypeID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_OrderTypeByID = (OrderType)data;
            }
            else
            {
                wMS_OrderTypeByID = OrderType.GetOrderTypeFromOrderTypeDetails(SiteProvider.WMS.GetOrderTypeByID(orderTypeID));
                BaseWMS.CacheData(key, wMS_OrderTypeByID);
            }
            return wMS_OrderTypeByID;
        }


        /// <summary>
        /// Insert a OrderType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertOrderType(int orderTypeID, string orderTypeProperty, int? updatedBy, DateTime? updatedDate)
        {
            int ret = SiteProvider.WMS.InsertOrderType(new OrderTypeDetails(
                orderTypeID,
                orderTypeProperty,
                updatedBy,
                updatedDate));

            BizObject.PurgeCacheItems("WMS_OrderType");
            return ret;
        }

        /// <summary>
        /// Update a OrderType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateOrderType(int orderTypeID, string orderTypeProperty, int? updatedBy, DateTime? updatedDate)
        {
            return OrderType.UpdateOrderType(new OrderType(
                orderTypeID,
                orderTypeProperty,
                updatedBy,
                updatedDate));
        }

        /// <summary>
        /// Update a OrderType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateOrderType(OrderType wMS_OrderType)
        {
            bool ret = SiteProvider.WMS.UpdateOrderType(new OrderTypeDetails(
                wMS_OrderType.OrderTypeID,
                wMS_OrderType.OrderTypeProperty,
                wMS_OrderType.UpdatedBy,
                wMS_OrderType.UpdatedDate));

            BizObject.PurgeCacheItems("WMS_OrderType");
            return ret;
        }


        /// <summary>
        /// Delete a OrderType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteOrderType(int orderTypeID)
        {
            bool ret = SiteProvider.WMS.DeleteOrderType(orderTypeID);

            BizObject.PurgeCacheItems("WMS_OrderType");
            return ret;
        }

        /// <summary>
        /// Returns a OrderType object filled with the data taken from the input OrderTypeDetails
        /// </summary>
        private static OrderType GetOrderTypeFromOrderTypeDetails(OrderTypeDetails wMS_OrderType)
        {
            return wMS_OrderType != null ? new OrderType(
                wMS_OrderType.OrderTypeID,
                wMS_OrderType.OrderTypeProperty,
                wMS_OrderType.UpdatedBy,
                wMS_OrderType.UpdatedDate) : null;
        }

        /// <summary>
        /// Returns a list of OrderType objects filled with the data taken from the input list of OrderTypeDetails
        /// </summary>
        internal static ListOrderType GetOrderTypeListFromOrderTypeDetailsList(OrderTypeDetails.ListOrderTypeDetails recordset)
        {
            ListOrderType list_wMS_OrderType = new ListOrderType();
            recordset.ForEach(delegate(OrderTypeDetails record)
            {
                list_wMS_OrderType.Add(OrderType.GetOrderTypeFromOrderTypeDetails(record));
            });
            return list_wMS_OrderType;
        }
        #endregion
    }
}