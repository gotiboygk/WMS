//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday December 23, 2008  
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
    public   partial class WareHouse : BaseWMS
    {
        #region ListWareHouse custom collection
        public   partial class ListWareHouse : List<WareHouse>
        {
            public  ListWareHouse () { }
        }

        private static ListWareHouse converter(WareHouse[] objects)
        {
            ListWareHouse list = new ListWareHouse();
            foreach (WareHouse obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }


        #endregion

        #region WMS WareHouse

        /// <summary>
        /// Returns a collection with all WareHouse
        /// </summary>
        ///LOCAL
        public static  WareHouse.ListWareHouse GetWareHouses()
        {
            return GetWareHouses("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all WareHouse
        /// </summary>
        
        public static  WareHouse.ListWareHouse GetWareHouses(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWareHouses(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of WareHouse
        /// </summary>
        
        public static  int GetWareHousesCount()
        {
            return WMSServiceProxy.GetWareHousesCount();
        }


        #region parent methods

        /// <summary>
        ///  Returns a collection with all WareHouse by UpdatedBy
        /// </summary>
        ///LOCAL
        public static  WareHouse.ListWareHouse GetWareHousesUpdatedBy(int userID)
        {
            return GetWareHousesUpdatedBy(userID, "", 0, MAXROWS);
        }
        
        public static  WareHouse.ListWareHouse GetWareHousesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWareHousesUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of WareHouse
        /// </summary>
        
        public static  int GetWareHousesUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetWareHousesUpdatedByCount(userID);
        }
        #endregion


        /// <summary>
        /// Returns an object of WareHouse filtered by id
        /// </summary>
        
        public static  WareHouse GetWareHouseByID(int wareHouseID)
        {
            return WMSServiceProxy.GetWareHouseByID(wareHouseID);
        }


        /// <summary>
        /// Insert a WareHouse
        /// </summary>
        
        public static  int InsertWareHouse(int wareHouseID, string description, int? isActive, string countryId, int? isRepPickup, int? isAllowShip, int? updatedBy, DateTime? updatedDate)
        {
            return WMSServiceProxy.InsertWareHouse(wareHouseID, description, isActive, countryId, isRepPickup, isAllowShip, updatedBy, updatedDate);
        }

        /// <summary>
        /// Update a WareHouse
        /// </summary>
        ///LOCAL
        public static  bool UpdateWareHouse(int wareHouseID, string description, int? isActive, string countryId, int? isRepPickup, int? isAllowShip, int? updatedBy, DateTime? updatedDate)
        {
            WareHouse warehouse = new WareHouse();
                warehouse.WareHouseID =  wareHouseID;
                warehouse.Description = description;
                warehouse.IsActive =isActive;
                warehouse.CountryId = countryId;
                warehouse.IsRepPickup = isRepPickup;
                warehouse.IsAllowShip = isAllowShip;
                warehouse.UpdatedBy = updatedBy;
                warehouse.UpdatedDate = updatedDate;
                return  UpdateWareHouse(warehouse);
        }

        /// <summary>
        /// Update a WareHouse
        /// </summary>
        
        public static  bool UpdateWareHouse(WareHouse wMS_WareHouse)
        {
            return WMSServiceProxy.UpdateWareHouse(wMS_WareHouse);
        }


        /// <summary>
        /// Delete a WareHouse
        /// </summary>
        
        public static  bool DeleteWareHouse(int wareHouseID)
        {
            return WMSServiceProxy.DeleteWareHouse(wareHouseID);
        }


        #endregion
    
    }
}