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
    public partial class WarehouseUser : BaseWMS
    {
        #region ListWarehouseUser custom collection
        public partial class ListWarehouseUser : List<WarehouseUser>
        {
            public ListWarehouseUser() { }

        }


        private static ListWarehouseUser converter(WarehouseUser[] objects)
        {
            ListWarehouseUser list = new ListWarehouseUser();
            foreach (WarehouseUser obj in objects.OrderBy(t => t.DefaultLookUpText))
            {
                list.Add(obj);
            }
            return list;
        }
        #endregion

        #region Warehouse User

        /// <summary>
        /// Returns a collection with all WarehouseUser
        /// </summary>
        ///LOCAL
        public static WarehouseUser.ListWarehouseUser GetWarehouseUsers()
        {
            return GetWarehouseUsers("", 0, MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all WarehouseUser
        /// </summary>

        public static WarehouseUser.ListWarehouseUser GetWarehouseUsers(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWarehouseUsers(sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of WarehouseUser
        /// </summary>

        public static int GetWarehouseUsersCount()
        {
            return WMSServiceProxy.GetWarehouseUsersCount();
        }


        #region parent methods

        /// <summary>
        ///  Returns a collection with all WarehouseUser by UserID
        /// </summary>
        ///LOCAL
        public static WarehouseUser.ListWarehouseUser GetWarehouseUsersUserID(int userID)
        {
            return GetWarehouseUsersUserID(userID, "", 0, MAXROWS);
        }

        public static WarehouseUser.ListWarehouseUser GetWarehouseUsersUserID(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWarehouseUsersUserID(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of WarehouseUser
        /// </summary>

        public static int GetWarehouseUsersUserIDCount(int userID)
        {
            return WMSServiceProxy.GetWarehouseUsersUserIDCount(userID);
        }

        /// <summary>
        ///  Returns a collection with all WarehouseUser by UpdatedBy
        /// </summary>
        ///LOCAL
        public static WarehouseUser.ListWarehouseUser GetWarehouseUsersUpdatedBy(int userID)
        {
            return GetWarehouseUsersUpdatedBy(userID, "", 0, MAXROWS);
        }

        public static WarehouseUser.ListWarehouseUser GetWarehouseUsersUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWarehouseUsersUpdatedBy(userID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of WarehouseUser
        /// </summary>

        public static int GetWarehouseUsersUpdatedByCount(int userID)
        {
            return WMSServiceProxy.GetWarehouseUsersUpdatedByCount(userID);
        }

        /// <summary>
        ///  Returns a collection with all WarehouseUser by WarehouseID
        /// </summary>
        ///LOCAL
        public static WarehouseUser.ListWarehouseUser GetWarehouseUsersWarehouseID(Int64 warehouseSupplID)
        {
            return GetWarehouseUsersWarehouseID(warehouseSupplID, "", 0, MAXROWS);
        }

        public static WarehouseUser.ListWarehouseUser GetWarehouseUsersWarehouseID(Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWarehouseUsersWarehouseID(warehouseSupplID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of WarehouseUser
        /// </summary>

        public static int GetWarehouseUsersWarehouseIDCount(Int64 warehouseSupplID)
        {
            return WMSServiceProxy.GetWarehouseUsersWarehouseIDCount(warehouseSupplID);
        }

        /// <summary>
        ///  Returns a collection with all WarehouseUser by RoleID
        /// </summary>
        //LOCAL
        public static WarehouseUser.ListWarehouseUser GetWarehouseUsersRoleID(int roleID)
        {
            return GetWarehouseUsersRoleID(roleID, "", 0, MAXROWS);
        }

        public static WarehouseUser.ListWarehouseUser GetWarehouseUsersRoleID(int roleID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetWarehouseUsersRoleID(roleID, sortExpression, startRowIndex, maximumRows));
        }

        /// <summary>
        /// Returns the total number of WarehouseUser
        /// </summary>

        public static int GetWarehouseUsersRoleIDCount(int roleID)
        {
            return WMSServiceProxy.GetWarehouseUsersRoleIDCount(roleID);
        }
        #endregion


        /// <summary>
        /// Returns an object of WarehouseUser filtered by id
        /// </summary>

        public static WarehouseUser GetWarehouseUserByID(Int64 warehouseID, int userID)
        {
            return WMSServiceProxy.GetWarehouseUserByID(warehouseID, userID);
        }


        /// <summary>
        /// Insert a WarehouseUser
        /// </summary>

        public static int InsertWarehouseUser(Int64 warehouseID, int userID, int? roleID, bool isPopMsgAllowed, int? updatedBy, DateTime? updatedDate)
        {
            return WMSServiceProxy.InsertWarehouseUser(warehouseID, userID, roleID, isPopMsgAllowed, updatedBy, updatedDate);
        }

        /// <summary>
        /// Update a WarehouseUser
        /// </summary>
        ///LOCAL
        public static bool UpdateWarehouseUser(Int64 warehouseID, int userID, int? roleID, bool isPopMsgAllowed, int? updatedBy, DateTime? updatedDate)
        {
            WarehouseUser user = new WarehouseUser();
            user.WarehouseID = warehouseID;
            user.UserID = userID;
            user.RoleID = roleID;
            user.IsPopMsgAllowed = isPopMsgAllowed;
            user.UpdatedBy = updatedBy;
            user.UpdatedDate = updatedDate;
            return UpdateWarehouseUser(user);
        }

        /// <summary>
        /// Update a WarehouseUser
        /// </summary>

        public static bool UpdateWarehouseUser(WarehouseUser wMS_WarehouseUser)
        {
            return WMSServiceProxy.UpdateWarehouseUser(wMS_WarehouseUser);
        }


        /// <summary>
        /// Delete a WarehouseUser
        /// </summary>

        public static bool DeleteWarehouseUser(Int64 warehouseID, int userID)
        {
            return WMSServiceProxy.DeleteWarehouseUser(warehouseID, userID);
        }


        #endregion
    }
}