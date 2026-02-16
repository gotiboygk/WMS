//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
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
namespace QI.BLL.WMS
{
    public  partial class OrderStatus : BaseWMS
    {
        #region ListOrderStatus custom collection
        public   partial class ListOrderStatus : List<OrderStatus>
        {
            public   ListOrderStatus () { }

        }

        private static ListOrderStatus converter(OrderStatus[] objects)
        {
            ListOrderStatus list = new ListOrderStatus();
            foreach (OrderStatus obj in objects)
            {
                list.Add(obj);
            }
            return list;

        }

        #endregion

        #region Order Status


        /// <summary>
        /// Returns a collection with all OrderStatus
        /// </summary>
        
        public static  OrderStatus.ListOrderStatus GetOrderStatuses(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderStatuses(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderStatus
        /// </summary>
        public static  int GetOrderStatusesCount()
        {
            return WMSServiceProxy.GetOrderStatusesCount();
        }


        #region parent methods

        /// <summary>
        ///  Returns a collection with all OrderStatus by UpdatedBy
        /// </summary>
        
        public static  OrderStatus.ListOrderStatus GetOrderStatussesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderStatussesUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderStatus
        /// </summary>
        public static  int GetOrderStatussesUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetOrderStatussesUpdatedByCount(userID);
        }
        #endregion


        /// <summary>
        /// Returns an object of OrderStatus filtered by id
        /// </summary>
        
        public static  OrderStatus GetOrderStatusByID(Byte statusID)
        {
            return WMSServiceProxy.GetOrderStatusByID(statusID);
        }


        /// <summary>
        /// Insert a OrderStatus
        /// </summary>
        
        public static  int InsertOrderStatus(Byte statusID, string status, string description, bool isActive, DateTime? updatedDate, int? updatedBy)
        {
            return WMSServiceProxy.InsertOrderStatus(statusID, status, description, isActive, updatedDate, updatedBy);
        }


        /// <summary>
        /// Update a OrderStatus
        /// </summary>
        
        public static  bool UpdateOrderStatus(OrderStatus wMS_OrderStatus)
        {
            return WMSServiceProxy.UpdateOrderStatus(wMS_OrderStatus);
        }


        /// <summary>
        /// Delete a OrderStatus
        /// </summary>
        
        public static  bool DeleteOrderStatus(Byte statusID)
        {
            return WMSServiceProxy.DeleteOrderStatus(statusID);
        }


        #endregion
    }
}