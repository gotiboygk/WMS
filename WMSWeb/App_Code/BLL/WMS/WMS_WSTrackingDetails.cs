
using System;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public partial class WSTracking : BaseWMS
    {
        #region ListWSTracking custom collection
        public partial class ListWSTracking : List<WSTracking>
        {
            public ListWSTracking() { }
        }

        private static ListWSTracking converter(WSTracking[] objects)
        {
            ListWSTracking list = new ListWSTracking();
            foreach (WSTracking obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }
        #endregion

        #region WSTracking

        /// <summary>
        /// Returns a collection with all W M S_ W S Tracking
        /// </summary>
        ///LOCAL
        public static WSTracking.ListWSTracking GetWSTrackings()
        {
            return GetWSTrackings("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all W M S_ W S Tracking
        /// </summary>

        public static WSTracking.ListWSTracking GetWSTrackings(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWSTrackings(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of W M S_ W S Tracking
        /// </summary>

        public static int GetWSTrackingsCount()
        {
            return WMSServiceProxy.GetWSTrackingsCount();
        }


        #region parent methods

        /// <summary>
        ///  Returns a collection with all WMS_WSTracking by OrderlineID
        /// </summary>
        ///LOCAL
        public static WSTracking.ListWSTracking GetWSTrackingsOrderlineID(Int64 orderLineID)
        {
            return GetWSTrackingsOrderlineID(orderLineID, "", 0, MAXROWS);
        }

        public static WSTracking.ListWSTracking GetWSTrackingsOrderlineID(Int64 orderLineID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWSTrackingsOrderlineID(orderLineID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of W M S_ W S Tracking
        /// </summary>

        public static int GetWSTrackingsOrderlineIDCount(Int64 orderLineID)
        {
            return WMSServiceProxy.GetWSTrackingsOrderlineIDCount(orderLineID);
        }

        /// <summary>
        ///  Returns a collection with all WMS_WSTracking by UserID
        /// </summary>
        ///LOCAL
        public static WSTracking.ListWSTracking GetWSTrackingsUserID(int userID)
        {
            return GetWSTrackingsUserID(userID, "", 0, MAXROWS);
        }

        public static WSTracking.ListWSTracking GetWSTrackingsUserID(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWSTrackingsUserID(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of W M S_ W S Tracking
        /// </summary>

        public static int GetWSTrackingsUserIDCount(int userID)
        {
            return WMSServiceProxy.GetWSTrackingsUserIDCount(userID);
        }
        #endregion


        /// <summary>
        /// Returns an object of W M S_ W S Tracking filtered by id
        /// </summary>

        public static WSTracking GetWSTrackingByID(Int64 trackID)
        {
            return WMSServiceProxy.GetWSTrackingByID(trackID);
        }


        /// <summary>
        /// Insert a W M S_ W S Tracking
        /// </summary>

        public static int InsertWSTracking(Int64? orderlineID, string shipNo, DateTime? trackingDate, string statusReceived, string description, int? userID, string remarks)
        {
            return WMSServiceProxy.InsertWSTracking(orderlineID, shipNo, trackingDate, statusReceived, description, userID, remarks);
        }

        /// <summary>
        /// Update a W M S_ W S Tracking
        /// </summary>
        ///LOCAL
        public static bool UpdateWSTracking(Int64 trackID, Int64? orderlineID, string shipNo, DateTime? trackingDate, string statusReceived, string description, int? userID, string remarks)
        {
            WSTracking ws = new WSTracking();
            ws.TrackID = trackID;
            ws.OrderlineID = orderlineID;
            ws.ShipNo = shipNo;
            ws.TrackingDate = trackingDate;
            ws.StatusReceived = statusReceived;
            ws.Description = description;
            ws.UserID = userID;
            ws.Remarks = remarks;

            return UpdateWSTracking(ws);
        }

        /// <summary>
        /// Update a W M S_ W S Tracking
        /// </summary>

        public static bool UpdateWSTracking(WSTracking wMS_WSTracking)
        {
            return WMSServiceProxy.UpdateWSTracking(wMS_WSTracking);
        }


        /// <summary>
        /// Delete a W M S_ W S Tracking
        /// </summary>

        public static bool DeleteWSTracking(Int64 trackID)
        {
            return WMSServiceProxy.DeleteWSTracking(trackID);
        }


        #endregion
    }
}