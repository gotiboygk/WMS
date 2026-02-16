//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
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
using System.Web.Services.Protocols;


namespace QI.BLL.WMS
{
    public partial class WarehouseSuppliment : BaseWMS
    {
        #region ListWarehouseSuppliment custom collection
        public partial class ListWarehouseSuppliment : List<WarehouseSuppliment>
        {
            public ListWarehouseSuppliment() { }
        }

        private static ListWarehouseSuppliment converter(WarehouseSuppliment[] objects)
        {
            ListWarehouseSuppliment list = new ListWarehouseSuppliment();
            foreach (WarehouseSuppliment obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }
        #endregion


        #region Warehouse Supplement

        /// <summary>
        /// Returns a collection with All WarehouseSupplement
        /// </summary>
        ///LOCAL
        public static WarehouseSuppliment.ListWarehouseSuppliment GetWarehouseSuppliments()
        {
            return GetWarehouseSuppliments("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with All WarehouseSupplement
        /// </summary>

        public static WarehouseSuppliment.ListWarehouseSuppliment GetWarehouseSuppliments(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWarehouseSuppliments(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of WarehouseSuppliment
        /// </summary>

        public static int GetWarehouseSupplimentsCount()
        {
            return WMSServiceProxy.GetWarehouseSupplimentsCount();
        }


        /// <summary>
        /// Returns a collection with All WarehouseSupplement asigned to user
        /// </summary>
        ///LOCAL
        public static WarehouseSuppliment.ListWarehouseSuppliment GetWarehouseSupplimentsAssigned2User(int userID)
        {
            return GetWarehouseSupplimentsAssigned2User(userID, "", 0, MAXROWS);
        }

        /// <summary>
        /// Returns a collection with All WarehouseSupplement assigned to a User
        /// </summary>

        public static WarehouseSuppliment.ListWarehouseSuppliment GetWarehouseSupplimentsAssigned2User(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWarehouseSupplimentsAssigned2User(userID, sortExpression, startRowIndex, maximumRows));
        }


        /// <summary>
        /// Returns the total number of WarehouseSuppliment assigned to a User
        /// </summary>

        public static int GetWarehouseSupplimentsAssigned2UserCount(int userID)
        {
            return WMSServiceProxy.GetWarehouseSupplimentsAssigned2UserCount(userID);
        }

        #region parent methods

        /// <summary>
        ///  Returns a collection with All WarehouseSupplement by UpdatedBy
        /// </summary>
        ///LOCAL
        public static WarehouseSuppliment.ListWarehouseSuppliment GetWarehouseSupplimentsUpdatedBy(int userID)
        {
            return GetWarehouseSupplimentsUpdatedBy(userID, "", 0, MAXROWS);
        }

        public static WarehouseSuppliment.ListWarehouseSuppliment GetWarehouseSupplimentsUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWarehouseSupplimentsUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of WarehouseSuppliment
        /// </summary>

        public static int GetWarehouseSupplimentsUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetWarehouseSupplimentsUpdatedByCount(userID);
        }

        /// <summary>
        ///  Returns a collection with All WarehouseSupplement by PersonIncharge
        /// </summary>
        /// LOCAL
        public static WarehouseSuppliment.ListWarehouseSuppliment GetWarehouseSupplimentsPersonIncharge(int userID)
        {
            return GetWarehouseSupplimentsPersonIncharge(userID, "", 0, MAXROWS);
        }

        public static WarehouseSuppliment.ListWarehouseSuppliment GetWarehouseSupplimentsPersonIncharge(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWarehouseSupplimentsPersonIncharge(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of WarehouseSuppliment
        /// </summary>

        public static int GetWarehouseSupplimentsPersonInchargeCount(int userID)
        {
            return WMSServiceProxy.GetWarehouseSupplimentsPersonInchargeCount(userID);
        }

        /// <summary>
        ///  Returns a collection with All WarehouseSupplement by WarehouseID
        /// </summary>
        ///LOCAL
        public static WarehouseSuppliment.ListWarehouseSuppliment GetWarehouseSupplimentsWarehouseID(int wareHouseID)
        {
            return GetWarehouseSupplimentsWarehouseID(wareHouseID, "", 0, MAXROWS);
        }

        public static WarehouseSuppliment.ListWarehouseSuppliment GetWarehouseSupplimentsWarehouseID(int wareHouseID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWarehouseSupplimentsWarehouseID(wareHouseID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of WarehouseSuppliment
        /// </summary>

        public static int GetWarehouseSupplimentsWarehouseIDCount(int wareHouseID)
        {
            return WMSServiceProxy.GetWarehouseSupplimentsWarehouseIDCount(wareHouseID);
        }



        /// <summary>
        ///  Returns a collection with All WarehouseSupplement by WarehouseTypeID
        /// </summary>
        ///LOCAL
        public static WarehouseSuppliment.ListWarehouseSuppliment GetWarehouseSupplimentsWarehouseTypeID(int warehouseTypeID)
        {
            return GetWarehouseSupplimentsWarehouseTypeID(warehouseTypeID, "", 0, MAXROWS);
        }

        public static WarehouseSuppliment.ListWarehouseSuppliment GetWarehouseSupplimentsWarehouseTypeID(int warehouseTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWarehouseSupplimentsWarehouseTypeID(warehouseTypeID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of WarehouseSuppliment
        /// </summary>

        public static int GetWarehouseSupplimentsWarehouseTypeIDCount(int warehouseTypeID)
        {
            return WMSServiceProxy.GetWarehouseSupplimentsWarehouseTypeIDCount(warehouseTypeID);
        }

        #endregion


        /// <summary>
        /// Returns an object of WarehouseSuppliment filtered by id
        /// </summary>

        public static WarehouseSuppliment GetWarehouseSupplimentByID(Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetWarehouseSupplimentByID(warehouseSupplID);
        }


        /// <summary>
        /// Insert a WarehouseSuppliment
        /// </summary>

        public static int InsertWarehouseSuppliment(int? warehouseID, string contactNo1, string contactNo2,
            string fax, string email, string address, int? personIncharge, int? updatedBy,
            DateTime? updatedDate, string memo1, string memo2, string memo3, int? warehouseTypeID)
        {
            return WMSServiceProxy.InsertWarehouseSuppliment(warehouseID, contactNo1, contactNo2,
             fax, email, address, personIncharge, updatedBy,
             updatedDate, memo1, memo2, memo3, warehouseTypeID);
        }

        /// <summary>
        /// Update a WarehouseSuppliment
        /// </summary>
        ///LOCAL
        public static bool UpdateWarehouseSuppliment(Int64 warehouseSupplID, int? warehouseID,
            string contactNo1, string contactNo2, string fax, string email, string address,
            int? personIncharge, int? updatedBy, DateTime? updatedDate, string memo1, string memo2, string memo3,
             int? warehouseTypeID)
        {
            WarehouseSuppliment warehouse = new WarehouseSuppliment();
            warehouse.WarehouseSupplID = warehouseSupplID;
            warehouse.WarehouseID = warehouseID;
            warehouse.ContactNo1 = contactNo1;
            warehouse.ContactNo2 = contactNo2;
            warehouse.Fax = fax;
            warehouse.Email = email;
            warehouse.Address = address;
            warehouse.PersonIncharge = personIncharge;
            warehouse.UpdatedBy = updatedBy;
            warehouse.UpdatedDate = updatedDate;
            warehouse.Memo1 = memo1;
            warehouse.Memo2 = memo2;
            warehouse.Memo3 = memo3;
            warehouse.WarehouseTypeID = warehouseTypeID;

            return UpdateWarehouseSuppliment(warehouse);
        }

        /// <summary>
        /// Update a WarehouseSuppliment
        /// </summary>

        public static bool UpdateWarehouseSuppliment(WarehouseSuppliment wMS_WarehouseSuppliment)
        {
            return WMSServiceProxy.UpdateWarehouseSuppliment(wMS_WarehouseSuppliment);
        }

        public static string GetSAPLocation(Int64 WMSLocID)
        {
            return WMSServiceProxy.GetSAPLocation(WMSLocID);
        }
        /// <summary>
        /// Delete a WarehouseSuppliment
        /// </summary>

        public static bool DeleteWarehouseSuppliment(Int64 warehouseSupplID)
        {
            bool ret = false;
            try
            {
                return WMSServiceProxy.DeleteWarehouseSuppliment(warehouseSupplID);
            }
            catch (SoapException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            finally
            {
                ret = false;
            }

            return ret;
        }


        /// <summary>
        /// Updates Warehouse Suppliment from QNDB Warehouse
        /// </summary>

        public static int UpdateWarehouseSupplimentFromQNDB()
        {
            return WMSServiceProxy.UpdateWarehouseSupplimentFromQNDB();
        }

        #endregion
    }
}