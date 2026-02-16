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
    public partial class OrderStatus : BaseWMS
    {
        #region ListOrderStatus custom collection
        public partial class ListOrderStatus : List<OrderStatus>
        {
            public ListOrderStatus () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<OrderStatus> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public OrderStatus() 
        {
            this.OrderHeaders = new BLL.WMS.OrderHeader.ListOrderHeader();
        }

        public OrderStatus(Byte statusID, string status, string description, bool isActive, DateTime? updatedDate, int? updatedBy)
        {
            this.StatusID = statusID;
            this.Status = status;
            this.Description = description;
            this.IsActive = isActive;
            this.UpdatedDate = updatedDate;
            this.UpdatedBy = updatedBy;
        }

        public OrderStatus Clone() 
        { 
            OrderStatus newOrderStatus = new OrderStatus(
                this.StatusID,
                this.Status,
                this.Description,
                this.IsActive,
                this.UpdatedDate,
                this.UpdatedBy);
            newOrderStatus.OrderHeaders = this.OrderHeaders;
            return newOrderStatus;
        }
        #endregion

        #region properties
        private Byte _statusID;
        public Byte StatusID
        {
            get 
            { 
                return _statusID;
            }
            set 
            { 
                _statusID = value; 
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
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for Status", value, value.ToString());
                _status = value; 
            }
        }

        private string _description;
        public string Description
        {
            get 
            { 
                return _description;
            }
            set 
            { 
                if (value != null && value.Length > 250)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value; 
            }
        }

        private bool _isActive;
        public bool IsActive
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

        public string DefaultLookUpText
        {
            get { return this.Status; }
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

        private BLL.WMS.OrderHeader.ListOrderHeader _orderheadersStatus = null;
        [XmlIgnore]
        public BLL.WMS.OrderHeader.ListOrderHeader OrderHeadersByStatus
        {
            get
            {
                if (_orderheadersStatus == null)
                    _orderheadersStatus = BLL.WMS.OrderHeader.GetOrderHeadersStatus(this.StatusID);
                return _orderheadersStatus;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all OrderStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderStatus GetOrderStatuses()
        {
            return OrderStatus.GetOrderStatuses("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all OrderStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderStatus GetOrderStatuses(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderStatus list_OrderStatus = null;
            string key = "WMS_OrderStatus_GetOrderStatuss_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_OrderStatus = (ListOrderStatus)data;
            }
            else
            {
                list_OrderStatus = OrderStatus.GetOrderStatusListFromOrderStatusDetailsList(SiteProvider.WMS.GetOrderStatuses(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_OrderStatus);
            }
            return list_OrderStatus;
        }

        /// <summary>
        /// Returns the total number of OrderStatus
        /// </summary>
        public static int GetOrderStatusesCount()
        {
            int OrderStatusCount = 0;
            string key = "WMS_OrderStatus_GetOrderStatussesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderStatusCount = (int)data;
            }
            else
            {
                OrderStatusCount = SiteProvider.WMS.GetOrderStatusesCount();
                BaseWMS.CacheData(key, OrderStatusCount);
            }
            return OrderStatusCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all OrderStatus by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListOrderStatus GetOrderStatussesUpdatedBy(int userID)
        {
            return OrderStatus.GetOrderStatussesUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListOrderStatus GetOrderStatussesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListOrderStatus list_WMS_OrderStatus = null;

            string key = "WMS_OrderStatusGetOrderStatussesUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_OrderStatus = (ListOrderStatus)data;
            }
            else
            {
                list_WMS_OrderStatus = OrderStatus.GetOrderStatusListFromOrderStatusDetailsList(SiteProvider.WMS.GetOrderStatussesUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_OrderStatus);
            }
            return list_WMS_OrderStatus;
        }

        /// <summary>
        /// Returns the total number of OrderStatus
        /// </summary>
        public static int GetOrderStatussesUpdatedByCount(int userID)
        {
            int OrderStatusCount = 0;
            string key = "WMS_OrderStatusGetOrderStatussesUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                OrderStatusCount = (int)data;
            }
            else
            {
                OrderStatusCount = SiteProvider.WMS.GetOrderStatussesUpdatedByCount(userID);
                BaseWMS.CacheData(key, OrderStatusCount);
            }
            return OrderStatusCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of OrderStatus filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static OrderStatus GetOrderStatusByID(Byte statusID)
        {
            OrderStatus wMS_OrderStatusByID = null;
            string key = "WMS_OrderStatus_GetOrderStatusByID_" + statusID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_OrderStatusByID = (OrderStatus)data;
            }
            else
            {
                wMS_OrderStatusByID = OrderStatus.GetOrderStatusFromOrderStatusDetails(SiteProvider.WMS.GetOrderStatusByID(statusID));
                BaseWMS.CacheData(key, wMS_OrderStatusByID);
            }
            return wMS_OrderStatusByID;
        }


        /// <summary>
        /// Insert a OrderStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertOrderStatus(Byte statusID, string status, string description, bool isActive, DateTime? updatedDate, int? updatedBy)
        {
            int ret = SiteProvider.WMS.InsertOrderStatus(new OrderStatusDetails(
                statusID,
                status,
                description,
                isActive,
                updatedDate,
                updatedBy));

            BizObject.PurgeCacheItems("WMS_OrderStatus");
            return ret;
        }

        /// <summary>
        /// Update a OrderStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateOrderStatus(Byte statusID, string status, string description, bool isActive, DateTime? updatedDate, int? updatedBy)
        {
            return OrderStatus.UpdateOrderStatus(new OrderStatus(
                statusID,
                status,
                description,
                isActive,
                updatedDate,
                updatedBy));
        }

        /// <summary>
        /// Update a OrderStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateOrderStatus(OrderStatus wMS_OrderStatus)
        {
            bool ret = SiteProvider.WMS.UpdateOrderStatus(new OrderStatusDetails(
                wMS_OrderStatus.StatusID,
                wMS_OrderStatus.Status,
                wMS_OrderStatus.Description,
                wMS_OrderStatus.IsActive,
                wMS_OrderStatus.UpdatedDate,
                wMS_OrderStatus.UpdatedBy));

            BizObject.PurgeCacheItems("WMS_OrderStatus");
            return ret;
        }


        /// <summary>
        /// Delete a OrderStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteOrderStatus(Byte statusID)
        {
            bool ret = SiteProvider.WMS.DeleteOrderStatus(statusID);

            BizObject.PurgeCacheItems("WMS_OrderStatus");
            return ret;
        }

        /// <summary>
        /// Returns a OrderStatus object filled with the data taken from the input OrderStatusDetails
        /// </summary>
        private static OrderStatus GetOrderStatusFromOrderStatusDetails(OrderStatusDetails wMS_OrderStatus)
        {
            return wMS_OrderStatus != null ? new OrderStatus(
                wMS_OrderStatus.StatusID,
                wMS_OrderStatus.Status,
                wMS_OrderStatus.Description,
                wMS_OrderStatus.IsActive,
                wMS_OrderStatus.UpdatedDate,
                wMS_OrderStatus.UpdatedBy) : null;
        }

        /// <summary>
        /// Returns a list of OrderStatus objects filled with the data taken from the input list of OrderStatusDetails
        /// </summary>
        internal static ListOrderStatus GetOrderStatusListFromOrderStatusDetailsList(OrderStatusDetails.ListOrderStatusDetails recordset)
        {
            ListOrderStatus list_wMS_OrderStatus = new ListOrderStatus();
            recordset.ForEach(delegate(OrderStatusDetails record)
            {
                list_wMS_OrderStatus.Add(OrderStatus.GetOrderStatusFromOrderStatusDetails(record));
            });
            return list_wMS_OrderStatus;
        }
        #endregion
    }
}