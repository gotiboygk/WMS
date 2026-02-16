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
using System.Linq;
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;

namespace QI.BLL.WMS
{
    public partial class OrderType : BaseWMS
    {
        #region ListOrderType custom collection
        public partial class ListOrderType : List<OrderType>
        {
            public ListOrderType() { }
        }

        private static ListOrderType converter(OrderType[] objects)
        {
            ListOrderType list = new ListOrderType();
            foreach (OrderType obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;

        }


        #endregion


        #region  Order Type

        /// <summary>
        /// Returns a collection with all OrderType
        /// </summary>

        public static OrderType.ListOrderType GetOrderTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderTypes(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderType
        /// </summary>

        public static int GetOrderTypesCount()
        {
            return WMSServiceProxy.GetOrderTypesCount();
        }


        #region parent methods

        /// <summary>
        ///  Returns a collection with all OrderType by UpdatedBy
        /// </summary>

        public static OrderType.ListOrderType GetOrderTypesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetOrderTypesUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of OrderType
        /// </summary>

        public static int GetOrderTypesUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetOrderTypesUpdatedByCount(userID);
        }
        #endregion


        /// <summary>
        /// Returns an object of OrderType filtered by id
        /// </summary>

        public static OrderType GetOrderTypeByID(int orderTypeID)
        {
            return WMSServiceProxy.GetOrderTypeByID(orderTypeID);
        }


        /// <summary>
        /// Insert a OrderType
        /// </summary>

        public static int InsertOrderType(int orderTypeID, string orderTypeProperty, int? updatedBy, DateTime? updatedDate)
        {
            return WMSServiceProxy.InsertOrderType(orderTypeID, orderTypeProperty, updatedBy, updatedDate);
        }



        /// <summary>
        /// Update a OrderType
        /// </summary>

        public static bool UpdateOrderType(OrderType wMS_OrderType)
        {
            return WMSServiceProxy.UpdateOrderType(wMS_OrderType);
        }


        /// <summary>
        /// Delete a OrderType
        /// </summary>

        public static bool DeleteOrderType(int orderTypeID)
        {
            return WMSServiceProxy.DeleteOrderType(orderTypeID);
        }


        #endregion

    }
}