//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Thursday November 13, 2008  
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
    public partial class WarehouseType : BaseWMS
    {
        #region ListWarehouseType custom collection
        public class ListWarehouseType : List<WarehouseType>
        {
            public ListWarehouseType() { }
        }

        private static ListWarehouseType converter(WarehouseType[] objects)
        {
            ListWarehouseType list = new ListWarehouseType();
            foreach (WarehouseType obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }

        #endregion

        #region Warehouse Type

        /// <summary>
        /// Returns a collection with all WarehouseType
        /// </summary>
        ///LOCAL
        public static WarehouseType.ListWarehouseType GetWarehouseTypes()
        {
            return GetWarehouseTypes("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all WarehouseType
        /// </summary>

        public static WarehouseType.ListWarehouseType GetWarehouseTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWarehouseTypes(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of WarehouseType
        /// </summary>

        public static int GetWarehouseTypesCount()
        {
            return WMSServiceProxy.GetWarehouseTypesCount();
        }



        #region parent methods

        /// <summary>
        ///  Returns a collection with all WarehouseType by WarehouseTypeID
        /// </summary>
        ///LOCAL
        public static WarehouseType.ListWarehouseType GetWarehouseTypesWarehouseTypeID(int warehouseTypeID)
        {
            return GetWarehouseTypesWarehouseTypeID(warehouseTypeID, "", 0, MAXROWS);
        }

        public static WarehouseType.ListWarehouseType GetWarehouseTypesWarehouseTypeID(int warehouseTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWarehouseTypesWarehouseTypeID(warehouseTypeID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of WarehouseType
        /// </summary>

        public static int GetWarehouseTypesWarehouseTypeIDCount(int warehouseTypeID)
        {
            return WMSServiceProxy.GetWarehouseTypesWarehouseTypeIDCount(warehouseTypeID);
        }
        #endregion

        /// <summary>
        /// Returns an object of WarehouseType filtered by id
        /// </summary>

        public static WarehouseType GetWarehouseTypeByID(int warehouseTypeID)
        {
            return WMSServiceProxy.GetWarehouseTypeByID(warehouseTypeID);
        }

        /// <summary>
        /// Insert a WarehouseType
        /// </summary>

        public static int InsertWarehouseType(int warehouseTypeID, string warehouseTypeProperty, string description)
        {
            return WMSServiceProxy.InsertWarehouseType(warehouseTypeID, warehouseTypeProperty, description);
        }

        /// <summary>
        /// Update a WarehouseType
        /// </summary>
        ///LOCAL
        public static bool UpdateWarehouseType(int warehouseTypeID, string warehouseTypeProperty, string description)
        {
            WarehouseType warehouse = new WarehouseType();
            warehouse.WarehouseTypeID = warehouseTypeID;
            warehouse.WarehouseTypeProperty = warehouseTypeProperty;
            warehouse.Description = description;

            return UpdateWarehouseType(warehouse);
        }

        /// <summary>
        /// Update a WarehouseType
        /// </summary>

        public static bool UpdateWarehouseType(WarehouseType wMS_WarehouseType)
        {
            return WMSServiceProxy.UpdateWarehouseType(wMS_WarehouseType);
        }


        /// <summary>
        /// Delete a WarehouseType
        /// </summary>

        public static bool DeleteWarehouseType(int warehouseTypeID)
        {
            return WMSServiceProxy.DeleteWarehouseType(warehouseTypeID);
        }


        #endregion

    }
}