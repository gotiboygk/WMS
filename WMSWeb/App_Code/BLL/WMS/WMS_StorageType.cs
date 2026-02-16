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
    public partial class StorageType : BaseWMS
    {
        #region ListStorageType custom collection

        public partial class ListStorageType : List<StorageType>
        {
            public ListStorageType() { }

        }

        private static ListStorageType converter(StorageType[] objects)
        {
            ListStorageType list = new ListStorageType();
            foreach (StorageType obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }


        #endregion

        #region  Storage Type

        /// <summary>
        /// Returns a collection with all StorageType
        /// </summary>
        ///LOCAL
        public static StorageType.ListStorageType GetStorageTypes()
        {
            return GetStorageTypes("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all StorageType
        /// </summary>

        public static StorageType.ListStorageType GetStorageTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStorageTypes(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StorageType
        /// </summary>

        public static int GetStorageTypesCount()
        {
            return WMSServiceProxy.GetStorageTypesCount();
        }


        #region parent methods

        /// <summary>
        ///  Returns a collection with all StorageType by UpdatedBy
        /// </summary>
        ///LOCAL
        public static StorageType.ListStorageType GetStorageTypesUpdatedBy(int userID)
        {
            return GetStorageTypesUpdatedBy(userID, "", 0, MAXROWS);
        }


        public static StorageType.ListStorageType GetStorageTypesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetStorageTypesUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of StorageType
        /// </summary>

        public static int GetStorageTypesUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetStorageTypesUpdatedByCount(userID);
        }
        #endregion

        /// <summary>
        /// Returns an object of StorageType filtered by id
        /// </summary>

        public static StorageType GetStorageTypeByID(int storageTypeID)
        {
            return WMSServiceProxy.GetStorageTypeByID(storageTypeID);
        }


        /// <summary>
        /// Insert a StorageType
        /// </summary>

        public static int InsertStorageType(string storageTypeProperty, int? updatedBy, DateTime? updatedDate)
        {
            return WMSServiceProxy.InsertStorageType(storageTypeProperty, updatedBy, updatedDate);
        }

        /// <summary>
        /// Update a StorageType
        /// </summary>
        //LOCAL
        public static bool UpdateStorageType(int storageTypeID, string storageTypeProperty, int? updatedBy, DateTime? updatedDate)
        {
            StorageType storage = new StorageType();
            storage.StorageTypeID = storageTypeID;
            storage.StorageTypeProperty = storageTypeProperty;
            storage.UpdatedBy = updatedBy;
            storage.UpdatedDate = updatedDate;

            return UpdateStorageType(storage);
        }

        /// <summary>
        /// Update a StorageType
        /// </summary>

        public static bool UpdateStorageType(StorageType wMS_StorageType)
        {
            return WMSServiceProxy.UpdateStorageType(wMS_StorageType);
        }


        /// <summary>
        /// Delete a StorageType
        /// </summary>

        public static bool DeleteStorageType(int storageTypeID)
        {
            return WMSServiceProxy.DeleteStorageType(storageTypeID);
        }


        #endregion
    }
}