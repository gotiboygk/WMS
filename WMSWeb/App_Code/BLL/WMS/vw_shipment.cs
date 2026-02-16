//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Thursday March 12, 2009  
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
    public  partial class Shipment : BaseWMS
    {
        #region ListShipment custom collection
        public   partial class ListShipment : List<Shipment>
        {
            public   ListShipment () { }
        }

        private static ListShipment converter(Shipment[] objects)
        {
            ListShipment list = new ListShipment();
            foreach (Shipment obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion  
 
        #region  Shipment

        /// <summary>
        /// Returns a collection with all Shipment
        /// </summary>
        ///LOCAL
        public static  Shipment.ListShipment GetShipments()
        {
            return GetShipments("", 0, Int32.MaxValue);
        }

        /// <summary>
        /// Returns a collection with all Shipment
        /// </summary>
        
        public static  Shipment.ListShipment GetShipmentsSearch(decimal? ShipNo, string OrderNum, string ReceiptNum, DateTime? OrderDate1, DateTime? OrderDate2)
        {
            return converter(WMSServiceProxy.GetShipmentsSearch(ShipNo, OrderNum, ReceiptNum, OrderDate1, OrderDate2));
        }

        /// <summary>
        /// Returns a Shipment Statistics.. like Total Ship to TCO Yeaterday, Last week, Last Month and Last Year
        /// </summary>
        
        public static  Shipment.ListShipment GetShipmentStats(DateTime date, string Description)
        {
            return converter(WMSServiceProxy.GetShipmentStats(date, Description));
        }



        /// <summary>
        /// Returns a collection with all Shipment
        /// </summary>
        
        public static  Shipment.ListShipment GetShipments(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetShipments(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Shipment
        /// </summary>
        
        public static  int GetShipmentsCount()
        {
            return WMSServiceProxy.GetShipmentsCount();
        }


        /// <summary>
        /// Returns an object of Shipment filtered by id
        /// </summary>
        
        public static  Shipment.ListShipment GetShipmentByID(decimal shipNo)
        {
            return converter(WMSServiceProxy.GetShipmentByID(shipNo));
        }




        /// <summary>
        /// Delete a Shipment
        /// </summary>
        
        public static  bool DeleteShipment(decimal shipNo)
        {
            return DeleteShipment(shipNo);
        }


        #endregion
      
    }
}