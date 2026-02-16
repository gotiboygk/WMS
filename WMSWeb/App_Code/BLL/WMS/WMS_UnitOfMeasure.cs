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
    public partial class UnitOfMeasure : BaseWMS
    {
        #region ListUnitOfMeasure custom collection
        public partial class ListUnitOfMeasure : List<UnitOfMeasure>
        {
            public ListUnitOfMeasure() { }
        }

        private static ListUnitOfMeasure converter(UnitOfMeasure[] objects)
        {
            ListUnitOfMeasure list = new ListUnitOfMeasure();
            foreach (UnitOfMeasure obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion

        #region UnitOfMeasure

        /// <summary>
        /// Returns a collection with all UnitOfMeasure
        /// </summary>
        ///LOCAL
        public static UnitOfMeasure.ListUnitOfMeasure GetUnitOfMeasures()
        {
            return GetUnitOfMeasures("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all UnitOfMeasure
        /// </summary>

        public static UnitOfMeasure.ListUnitOfMeasure GetUnitOfMeasures(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetUnitOfMeasures(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of UnitOfMeasure
        /// </summary>

        public static int GetUnitOfMeasuresCount()
        {
            return WMSServiceProxy.GetUnitOfMeasuresCount();
        }

        #region parent methods

        /// <summary>
        ///  Returns a collection with all UnitOfMeasure by UpdatedBy
        /// </summary>
        ///LOCAL
        public static UnitOfMeasure.ListUnitOfMeasure GetUnitOfMeasuresUpdatedBy(int userID)
        {
            return GetUnitOfMeasuresUpdatedBy(userID, "", 0, MAXROWS);
        }

        public static UnitOfMeasure.ListUnitOfMeasure GetUnitOfMeasuresUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetUnitOfMeasuresUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of UnitOfMeasure
        /// </summary>
        public static int GetUnitOfMeasuresUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetUnitOfMeasuresUpdatedByCount(userID);
        }
        #endregion


        /// <summary>
        /// Returns an object of UnitOfMeasure filtered by id
        /// </summary>

        public static UnitOfMeasure GetUnitOfMeasureByID(int uOMID)
        {
            return WMSServiceProxy.GetUnitOfMeasureByID(uOMID);
        }

        public static string GetSAPUOMByID(int uOMID)
        {
            return WMSServiceProxy.GetSAPUOMByID(uOMID);
        }

        /// <summary>
        /// Insert a UnitOfMeasure
        /// </summary>

        public static int InsertUnitOfMeasure(string uOM, int? updatedBy, DateTime? updatedDate, string description)
        {
            return WMSServiceProxy.InsertUnitOfMeasure(uOM, updatedBy, updatedDate, description);
        }

        /// <summary>
        /// Update a UnitOfMeasure
        /// </summary>
        ///LOCAL
        public static bool UpdateUnitOfMeasure(int uOMID, string uOM, int? updatedBy, DateTime? updatedDate, string description)
        {
            UnitOfMeasure uom = new UnitOfMeasure();
            uom.UOMID = uOMID;
            uom.UOM = uOM;
            uom.UpdatedBy = updatedBy;
            uom.UpdatedDate = updatedDate;
            uom.Description = description;
            return UpdateUnitOfMeasure(uom);
        }

        /// <summary>
        /// Update a UnitOfMeasure
        /// </summary>

        public static bool UpdateUnitOfMeasure(UnitOfMeasure wMS_UnitOfMeasure)
        {
            return WMSServiceProxy.UpdateUnitOfMeasure(wMS_UnitOfMeasure);
        }


        /// <summary>
        /// Delete a UnitOfMeasure
        /// </summary>

        public static bool DeleteUnitOfMeasure(int uOMID)
        {
            return WMSServiceProxy.DeleteUnitOfMeasure(uOMID);
        }


        #endregion
    }
}