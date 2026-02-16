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

namespace QI.BLL.Inventory
{
    public  partial class ValidWareHouse : BaseInventory
    {
        #region ValidWareHouse

        /// <summary>
        /// Returns a collection with all ValidWareHouse
        /// </summary>
        ///LOCAL
        public static  ValidWareHouse[] GetValidWareHouses()
        {
            return GetValidWareHouses("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all ValidWareHouse
        /// </summary>
        
        public static  ValidWareHouse[] GetValidWareHouses(string sortExpression, int startRowIndex, int maximumRows)
        {
            return WMSQNDBServiceProxy.GetValidWareHouses(sortExpression, startRowIndex, maximumRows);
        }

        /// <summary>
        /// Returns the total number of ValidWareHouse
        /// </summary>
        
        public static  int GetValidWareHousesCount()
        {
            return WMSQNDBServiceProxy.GetValidWareHousesCount();
        }



        /// <summary>
        /// Returns an object of ValidWareHouse filtered by id
        /// </summary>
        
        public static  ValidWareHouse GetValidWareHouseByID(int wareHouseID)
        {
            return WMSQNDBServiceProxy.GetValidWareHouseByID(wareHouseID);
        }

        #endregion
    }
}