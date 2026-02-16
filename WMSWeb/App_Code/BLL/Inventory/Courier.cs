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
     public partial class Courier : BaseInventory
    {

         #region ListCourier custom collection
         public partial class ListCourier : List<Courier>
         {
             public ListCourier() { }
         }

         private static ListCourier converter(Courier[] objects)
         {
             ListCourier list = new ListCourier();
             foreach (Courier obj in objects)
             {
                 list.Add(obj);
             }
             return list;
         }
         #endregion


        #region Courier

        /// <summary>
        /// Returns a collection with all Courier
        /// </summary>
        ///LOCAL
        public static  ListCourier  GetCouriers()
        {
            return GetCouriers("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Courier
        /// </summary>

         public static ListCourier GetCouriers(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSQNDBServiceProxy.GetCouriers(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of Courier
        /// </summary>
        
        public static  int GetCouriersCount()
        {
            return WMSQNDBServiceProxy.GetCouriersCount();
        }

        /// <summary>
        /// Returns an object of Courier filtered by id
        /// </summary>
        
        public static  Courier GetCourierByID(string iD)
        {
            return WMSQNDBServiceProxy.GetCourierByID(iD);
        }

        #endregion
    }
}