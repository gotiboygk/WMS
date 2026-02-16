
using System;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class WSTracking : BaseWMS
    {
        #region ListWSTracking custom collection
        public partial class ListWSTracking : List<WSTracking>
        {
            public ListWSTracking () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<WSTracking> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public WSTracking() 
        {
        }

        public WSTracking(Int64 trackID, Int64? orderlineID, string shipNo, DateTime? trackingDate, string statusReceived, string description, int? userID, string remarks)
        {
            this.TrackID = trackID;
            this.OrderlineID = orderlineID;
            this.ShipNo = shipNo;
            this.TrackingDate = trackingDate;
            this.StatusReceived = statusReceived;
            this.Description = description;
            this.UserID = userID;
            this.Remarks = remarks;
        }

        public WSTracking Clone() 
        { 
            WSTracking newWSTracking = new WSTracking(
                this.TrackID,
                this.OrderlineID,
                this.ShipNo,
                this.TrackingDate,
                this.StatusReceived,
                this.Description,
                this.UserID,
                this.Remarks);
            return newWSTracking;
        }
        #endregion

        #region properties
        private Int64 _trackID;
        public Int64 TrackID
        {
            get 
            { 
                return _trackID;
            }
            set 
            { 
                _trackID = value; 
            }
        }

        private Int64? _orderlineID;
        public Int64? OrderlineID
        {
            get 
            { 
                return _orderlineID;
            }
            set 
            { 
                _orderlineID = value; 
            }
        }

        private string _shipNo;
        public string ShipNo
        {
            get 
            { 
                return _shipNo;
            }
            set 
            { 
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for ShipNo", value, value.ToString());
                _shipNo = value; 
            }
        }

        private DateTime? _trackingDate;
        public DateTime? TrackingDate
        {
            get 
            { 
                return _trackingDate;
            }
            set 
            { 
                _trackingDate = value; 
            }
        }

        private string _statusReceived;
        public string StatusReceived
        {
            get 
            { 
                return _statusReceived;
            }
            set 
            { 
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for StatusReceived", value, value.ToString());
                _statusReceived = value; 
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
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value; 
            }
        }

        private int? _userID;
        public int? UserID
        {
            get 
            { 
                return _userID;
            }
            set 
            { 
                _userID = value; 
            }
        }

        private string _remarks;
        public string Remarks
        {
            get 
            { 
                return _remarks;
            }
            set 
            { 
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Remarks", value, value.ToString());
                _remarks = value; 
            }
        }

        
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects

        private OrderLine _orderlineOrderlineID = null;
        [XmlIgnore]
        public OrderLine OrderLineByOrderlineID
        {
            get {
                if (_orderlineOrderlineID == null && this.OrderlineID != null)
                    _orderlineOrderlineID = OrderLine.GetOrderLineByID((Int64)this.OrderlineID);
                return _orderlineOrderlineID;
            }
        }

        private User _userUserID = null;
        public User UserByUserID
        {
            get {
                if (_userUserID == null && this.UserID != null)
                    _userUserID = User.GetUserByID((int)this.UserID);
                return _userUserID;
            }
            set { }
        }
        #endregion

        #region child collections
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all W M S_ W S Tracking
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWSTracking GetWSTrackings()
        {
            return WSTracking.GetWSTrackings("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all W M S_ W S Tracking
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWSTracking GetWSTrackings(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWSTracking list_WSTracking = null;
            string key = "WMS_WSTracking_GetWSTracking_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WSTracking = (ListWSTracking)data;
            }
            else
            {
                list_WSTracking = WSTracking.GetWSTrackingListFromWSTrackingDetailsList(SiteProvider.WMS.GetWSTrackings(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WSTracking);
            }
            return list_WSTracking;
        }

        /// <summary>
        /// Returns the total number of W M S_ W S Tracking
        /// </summary>
        public static int GetWSTrackingsCount()
        {
            int WSTrackingCount = 0;
            string key = "WMS_WSTracking_GetWSTrackingsCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WSTrackingCount = (int)data;
            }
            else
            {
                WSTrackingCount = SiteProvider.WMS.GetWSTrackingsCount();
                BaseWMS.CacheData(key, WSTrackingCount);
            }
            return WSTrackingCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all WMS_WSTracking by OrderlineID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWSTracking GetWSTrackingsOrderlineID(Int64 orderLineID)
        {
            return WSTracking.GetWSTrackingsOrderlineID(orderLineID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWSTracking GetWSTrackingsOrderlineID(Int64 orderLineID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWSTracking list_WMS_WSTracking = null;

            string key = "WMS_WSTrackingGetWSTrackingsOrderlineIDOrderLineID_" + orderLineID.ToString() + "_" + sortExpression + "_"+ startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_WSTracking = (ListWSTracking)data;
            }
            else
            {
                list_WMS_WSTracking = WSTracking.GetWSTrackingListFromWSTrackingDetailsList(SiteProvider.WMS.GetWSTrackingsOrderlineID(orderLineID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_WSTracking);
            }
            return list_WMS_WSTracking;
        }

        /// <summary>
        /// Returns the total number of W M S_ W S Tracking
        /// </summary>
        public static int GetWSTrackingsOrderlineIDCount(Int64 orderLineID)
        {
            int WSTrackingCount = 0;
            string key = "WMS_WSTrackingGetWSTrackingsOrderlineIDOrderLineID_" + orderLineID.ToString() + "_" + "Count"; 

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WSTrackingCount = (int)data;
            }
            else
            {
                WSTrackingCount = SiteProvider.WMS.GetWSTrackingsOrderlineIDCount(orderLineID);
                BaseWMS.CacheData(key, WSTrackingCount);
            }
            return WSTrackingCount;
        }

        /// <summary>
        ///  Returns a collection with all WMS_WSTracking by UserID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWSTracking GetWSTrackingsUserID(int userID)
        {
            return WSTracking.GetWSTrackingsUserID(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWSTracking GetWSTrackingsUserID(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWSTracking list_WMS_WSTracking = null;

            string key = "WMS_WSTrackingGetWSTrackingsUserIDUserID_" + userID.ToString() + "_" + sortExpression + "_"+ startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_WSTracking = (ListWSTracking)data;
            }
            else
            {
                list_WMS_WSTracking = WSTracking.GetWSTrackingListFromWSTrackingDetailsList(SiteProvider.WMS.GetWSTrackingsUserID(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_WSTracking);
            }
            return list_WMS_WSTracking;
        }

        /// <summary>
        /// Returns the total number of W M S_ W S Tracking
        /// </summary>
        public static int GetWSTrackingsUserIDCount(int userID)
        {
            int WSTrackingCount = 0;
            string key = "WMS_WSTrackingGetWSTrackingsUserIDUserID_" + userID.ToString() + "_" + "Count"; 

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WSTrackingCount = (int)data;
            }
            else
            {
                WSTrackingCount = SiteProvider.WMS.GetWSTrackingsUserIDCount(userID);
                BaseWMS.CacheData(key, WSTrackingCount);
            }
            return WSTrackingCount;
        }
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of W M S_ W S Tracking filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static WSTracking GetWSTrackingByID(Int64 trackID)
        {
            WSTracking wMS_WSTrackingByID = null;
            string key = "WMS_WSTracking_GetWSTrackingByID_" + trackID.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_WSTrackingByID = (WSTracking)data;
            }
            else
            {
                wMS_WSTrackingByID = WSTracking.GetWSTrackingFromWSTrackingDetails(SiteProvider.WMS.GetWSTrackingByID(trackID));
                BaseWMS.CacheData(key, wMS_WSTrackingByID);
            }
            return wMS_WSTrackingByID;
        }
        
        /// <summary>
        /// Insert a W M S_ W S Tracking and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertWSTracking(WSTracking wstracking)
        {
            int trackid = 0;
           
                trackid = SiteProvider.WMS.InsertWSTracking(new WSTrackingDetails(
                0,
                wstracking.OrderlineID,
                wstracking.ShipNo,
                wstracking.TrackingDate,
                wstracking.StatusReceived,
                wstracking.Description,
                wstracking.UserID,
                wstracking.Remarks));
                
                BizObject.PurgeCacheItems("WMS_WSTracking");
               
            return trackid;
        }
        
        /// <summary>
        /// Insert a W M S_ W S Tracking
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertWSTracking(Int64? orderlineID, string shipNo, DateTime? trackingDate, string statusReceived, string description, int? userID, string remarks)
        {
            int ret = 0;
            try
            {
                ret = SiteProvider.WMS.InsertWSTracking(new WSTrackingDetails(
                    0,
                    orderlineID,
                    shipNo,
                    trackingDate,
                    statusReceived,
                    description,
                    userID,
                    remarks));
            }
            catch
            {
            }

            BizObject.PurgeCacheItems("WMS_WSTracking");
            return ret;
        }
        
        /// <summary>
        /// Update a W M S_ W S Tracking
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateWSTracking(Int64 trackID, Int64? orderlineID, string shipNo, DateTime? trackingDate, string statusReceived, string description, int? userID, string remarks)
        {
            return WSTracking.UpdateWSTracking(new WSTracking(
                trackID,
                orderlineID,
                shipNo,
                trackingDate,
                statusReceived,
                description,
                userID,
                remarks));
        }

        /// <summary>
        /// Update a W M S_ W S Tracking
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateWSTracking(WSTracking wMS_WSTracking)
        {
            bool ret = SiteProvider.WMS.UpdateWSTracking(new WSTrackingDetails(
                wMS_WSTracking.TrackID,
                wMS_WSTracking.OrderlineID,
                wMS_WSTracking.ShipNo,
                wMS_WSTracking.TrackingDate,
                wMS_WSTracking.StatusReceived,
                wMS_WSTracking.Description,
                wMS_WSTracking.UserID,
                wMS_WSTracking.Remarks));

            BizObject.PurgeCacheItems("WMS_WSTracking");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a W M S_ W S Tracking
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteWSTracking(Int64 trackID)
        {
            bool ret = SiteProvider.WMS.DeleteWSTracking(trackID);

            BizObject.PurgeCacheItems("WMS_WSTracking");
            return ret;
        }

        /// <summary>
        /// Returns a WSTracking object filled with the data taken from the input WSTrackingDetails
        /// </summary>
        private static WSTracking GetWSTrackingFromWSTrackingDetails(WSTrackingDetails wMS_WSTracking)
        {
            return wMS_WSTracking != null ? new WSTracking(
                wMS_WSTracking.TrackID,
                wMS_WSTracking.OrderlineID,
                wMS_WSTracking.ShipNo,
                wMS_WSTracking.TrackingDate,
                wMS_WSTracking.StatusReceived,
                wMS_WSTracking.Description,
                wMS_WSTracking.UserID,
                wMS_WSTracking.Remarks) : null;
        }

        /// <summary>
        /// Returns a list of WSTracking objects filled with the data taken from the input list of WSTrackingDetails
        /// </summary>
        internal static ListWSTracking GetWSTrackingListFromWSTrackingDetailsList(WSTrackingDetails.ListWSTrackingDetails recordset)
        {
            ListWSTracking list_wMS_WSTracking = new ListWSTracking();
            recordset.ForEach(delegate(WSTrackingDetails record)
            {
                list_wMS_WSTracking.Add(WSTracking.GetWSTrackingFromWSTrackingDetails(record));
            });
            return list_wMS_WSTracking;
        }
        #endregion
    }
}