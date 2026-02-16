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
using System.Xml.Serialization;
using System.Collections;
using System.Collections.Generic;
using System.Transactions; // 'Distributed Transaction Coordinator' must be running
using QI;
using QI.DAL.Entity;
using QI.DAL.InstanceProvider;

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class WarehouseUser : BaseWMS
    {
        #region ListWarehouseUser custom collection
        public partial class ListWarehouseUser : List<WarehouseUser>
        {
            public ListWarehouseUser () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<WarehouseUser> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public WarehouseUser() 
        {
        }

        public WarehouseUser(Int64 warehouseID, int userID, int? roleID, bool isPopMsgAllowed, int? updatedBy, DateTime? updatedDate)
        {
            this.WarehouseID = warehouseID;
            this.UserID = userID;
            this.RoleID = roleID;
            this.IsPopMsgAllowed = isPopMsgAllowed;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }

        public WarehouseUser Clone()
        {
            WarehouseUser newWarehouseUser = new WarehouseUser(
                this.WarehouseID,
                this.UserID,
                this.RoleID,
                this.IsPopMsgAllowed,
                this.UpdatedBy,
                this.UpdatedDate);
            return newWarehouseUser;
        }
        #endregion

        #region properties
        private Int64 _warehouseID;
        public Int64 WarehouseID
        {
            get 
            { 
                return _warehouseID;
            }
            set 
            { 
                _warehouseID = value; 
            }
        }

        private int _userID;
        public int UserID
        {
            get 
            { 
                return _userID;
            }
            set 
            { 
                _userID = value; 
            }
        }

        private int? _roleID;
        public int? RoleID
        {
            get 
            { 
                return _roleID;
            }
            set 
            { 
                _roleID = value; 
            }
        }

        private int? _updatedBy;
        public int? UpdatedBy
        {
            get 
            { 
                return _updatedBy;
            }
            set 
            { 
                _updatedBy = value; 
            }
        }

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get 
            { 
                return _updatedDate;
            }
            set 
            { 
                _updatedDate = value; 
            }
        }


        private bool _isPopMsgAllowed;
        public bool IsPopMsgAllowed
        {
            get { return _isPopMsgAllowed; }
            set { _isPopMsgAllowed = value; }
        }

        public string DefaultLookUpText
        {
            get 
            {
                return UserByUserID.DefaultLookUpText;
            }
            set { }
        }

        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects

        private User _userUserID = null;
        public User UserByUserID
        {
            get {
                if (_userUserID == null )
                    _userUserID = User.GetUserByID((int)this.UserID);
                return _userUserID;
            }
            set { }

        }

        private User _userUpdatedBy = null;
        public User UserByUpdatedBy
        {
            get {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
            set { }
        }

        private WarehouseSuppliment _warehousesupplimentWarehouseID = null;
        public WarehouseSuppliment WarehouseSupplimentByWarehouseID
        {
            get {
                if (_warehousesupplimentWarehouseID == null )
                    _warehousesupplimentWarehouseID = WarehouseSuppliment.GetWarehouseSupplimentByID((Int64)this.WarehouseID);
                return _warehousesupplimentWarehouseID;
            }
            set { }
        }

        private Role _roleRoleID = null;
        public Role RoleByRoleID
        {
            get {
                if (_roleRoleID == null && this.RoleID != null)
                    _roleRoleID = Role.GetRoleByID((int)this.RoleID);
                return _roleRoleID;
            }
            set { }
        }
        #endregion

        #region child collections
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all WarehouseUser
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWarehouseUser GetWarehouseUsers()
        {
            return WarehouseUser.GetWarehouseUsers("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all WarehouseUser
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWarehouseUser GetWarehouseUsers(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWarehouseUser list_WarehouseUser = null;
            string key = "WMS_WarehouseUser_GetWarehouseUsers_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WarehouseUser = (ListWarehouseUser)data;
            }
            else
            {
                list_WarehouseUser = WarehouseUser.GetWarehouseUserListFromWarehouseUserDetailsList(SiteProvider.WMS.GetWarehouseUsers(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WarehouseUser);
            }
            return list_WarehouseUser;
        }

        /// <summary>
        /// Returns the total number of WarehouseUser
        /// </summary>
        public static int GetWarehouseUsersCount()
        {
            int WarehouseUserCount = 0;
            string key = "WMS_WarehouseUser_GetWarehouseUsersCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WarehouseUserCount = (int)data;
            }
            else
            {
                WarehouseUserCount = SiteProvider.WMS.GetWarehouseUsersCount();
                BaseWMS.CacheData(key, WarehouseUserCount);
            }
            return WarehouseUserCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all WarehouseUser by UserID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWarehouseUser GetWarehouseUsersUserID(int userID)
        {
            return WarehouseUser.GetWarehouseUsersUserID(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWarehouseUser GetWarehouseUsersUserID(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWarehouseUser list_WMS_WarehouseUser = null;

            string key = "WMS_WarehouseUserGetWarehouseUsersUserIDUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_WarehouseUser = (ListWarehouseUser)data;
            }
            else
            {
                list_WMS_WarehouseUser = WarehouseUser.GetWarehouseUserListFromWarehouseUserDetailsList(SiteProvider.WMS.GetWarehouseUsersUserID(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_WarehouseUser);
            }
            return list_WMS_WarehouseUser;
        }

        /// <summary>
        /// Returns the total number of WarehouseUser
        /// </summary>
        public static int GetWarehouseUsersUserIDCount(int userID)
        {
            int WarehouseUserCount = 0;
            string key = "WMS_WarehouseUserGetWarehouseUsersUserIDUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WarehouseUserCount = (int)data;
            }
            else
            {
                WarehouseUserCount = SiteProvider.WMS.GetWarehouseUsersUserIDCount(userID);
                BaseWMS.CacheData(key, WarehouseUserCount);
            }
            return WarehouseUserCount;
        }

        /// <summary>
        ///  Returns a collection with all WarehouseUser by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWarehouseUser GetWarehouseUsersUpdatedBy(int userID)
        {
            return WarehouseUser.GetWarehouseUsersUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWarehouseUser GetWarehouseUsersUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWarehouseUser list_WMS_WarehouseUser = null;

            string key = "WMS_WarehouseUserGetWarehouseUsersUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_WarehouseUser = (ListWarehouseUser)data;
            }
            else
            {
                list_WMS_WarehouseUser = WarehouseUser.GetWarehouseUserListFromWarehouseUserDetailsList(SiteProvider.WMS.GetWarehouseUsersUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_WarehouseUser);
            }
            return list_WMS_WarehouseUser;
        }

        /// <summary>
        /// Returns the total number of WarehouseUser
        /// </summary>
        public static int GetWarehouseUsersUpdatedByCount(int userID)
        {
            int WarehouseUserCount = 0;
            string key = "WMS_WarehouseUserGetWarehouseUsersUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WarehouseUserCount = (int)data;
            }
            else
            {
                WarehouseUserCount = SiteProvider.WMS.GetWarehouseUsersUpdatedByCount(userID);
                BaseWMS.CacheData(key, WarehouseUserCount);
            }
            return WarehouseUserCount;
        }

        /// <summary>
        ///  Returns a collection with all WarehouseUser by WarehouseID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWarehouseUser GetWarehouseUsersWarehouseID(Int64 warehouseSupplID)
        {
            return WarehouseUser.GetWarehouseUsersWarehouseID(warehouseSupplID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWarehouseUser GetWarehouseUsersWarehouseID(Int64 warehouseSupplID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWarehouseUser list_WMS_WarehouseUser = null;

            string key = "WMS_WarehouseUserGetWarehouseUsersWarehouseIDWarehouseSupplID_" + warehouseSupplID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_WarehouseUser = (ListWarehouseUser)data;
            }
            else
            {
                list_WMS_WarehouseUser = WarehouseUser.GetWarehouseUserListFromWarehouseUserDetailsList(SiteProvider.WMS.GetWarehouseUsersWarehouseID(warehouseSupplID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_WarehouseUser);
            }
            return list_WMS_WarehouseUser;
        }

        /// <summary>
        /// Returns the total number of WarehouseUser
        /// </summary>
        public static int GetWarehouseUsersWarehouseIDCount(Int64 warehouseSupplID)
        {
            int WarehouseUserCount = 0;
            string key = "WMS_WarehouseUserGetWarehouseUsersWarehouseIDWarehouseSupplID_" + warehouseSupplID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WarehouseUserCount = (int)data;
            }
            else
            {
                WarehouseUserCount = SiteProvider.WMS.GetWarehouseUsersWarehouseIDCount(warehouseSupplID);
                BaseWMS.CacheData(key, WarehouseUserCount);
            }
            return WarehouseUserCount;
        }

        /// <summary>
        ///  Returns a collection with all WarehouseUser by RoleID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWarehouseUser GetWarehouseUsersRoleID(int roleID)
        {
            return WarehouseUser.GetWarehouseUsersRoleID(roleID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWarehouseUser GetWarehouseUsersRoleID(int roleID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWarehouseUser list_WMS_WarehouseUser = null;

            string key = "WMS_WarehouseUserGetWarehouseUsersRoleIDRoleID_" + roleID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_WarehouseUser = (ListWarehouseUser)data;
            }
            else
            {
                list_WMS_WarehouseUser = WarehouseUser.GetWarehouseUserListFromWarehouseUserDetailsList(SiteProvider.WMS.GetWarehouseUsersRoleID(roleID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_WarehouseUser);
            }
            return list_WMS_WarehouseUser;
        }

        /// <summary>
        /// Returns the total number of WarehouseUser
        /// </summary>
        public static int GetWarehouseUsersRoleIDCount(int roleID)
        {
            int WarehouseUserCount = 0;
            string key = "WMS_WarehouseUserGetWarehouseUsersRoleIDRoleID_" + roleID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WarehouseUserCount = (int)data;
            }
            else
            {
                WarehouseUserCount = SiteProvider.WMS.GetWarehouseUsersRoleIDCount(roleID);
                BaseWMS.CacheData(key, WarehouseUserCount);
            }
            return WarehouseUserCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of WarehouseUser filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static WarehouseUser GetWarehouseUserByID(Int64 warehouseID, int userID)
        {
            WarehouseUser wMS_WarehouseUserByID = null;
            string key = "WMS_WarehouseUser_GetWarehouseUserByID_" + warehouseID.ToString() + "_" + userID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_WarehouseUserByID = (WarehouseUser)data;
            }
            else
            {
                wMS_WarehouseUserByID = WarehouseUser.GetWarehouseUserFromWarehouseUserDetails(SiteProvider.WMS.GetWarehouseUserByID(warehouseID, userID));
                BaseWMS.CacheData(key, wMS_WarehouseUserByID);
            }
            return wMS_WarehouseUserByID;
        }


        /// <summary>
        /// Insert a WarehouseUser
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertWarehouseUser(Int64 warehouseID, int userID, int? roleID, bool isPopMsgAllowed, int? updatedBy, DateTime? updatedDate)
        {
            int ret = SiteProvider.WMS.InsertWarehouseUser(new WarehouseUserDetails(
                warehouseID,
                userID,
                roleID,
                isPopMsgAllowed,
                updatedBy,
                updatedDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Users),
                    updatedBy, "Warehouse and User mapping", Actions.Add.ToString(),
                    "Warehouse# " + warehouseID.ToString() + " and User#" + userID.ToString() + " has been Mapped with Role#" + roleID.ToString());
            }

            BizObject.PurgeCacheItems("WMS_WarehouseUser");
            BizObject.PurgeCacheItems("WMS_WarehouseSuppliment");
            return ret;
        }

        /// <summary>
        /// Update a WarehouseUser
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateWarehouseUser(Int64 warehouseID, int userID, int? roleID, bool isPopMsgAllowed, int? updatedBy, DateTime? updatedDate)
        {
            return WarehouseUser.UpdateWarehouseUser(new WarehouseUser(
                warehouseID,
                userID,
                roleID,
                isPopMsgAllowed,
                updatedBy,
                updatedDate));
        }

        /// <summary>
        /// Update a WarehouseUser
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateWarehouseUser(WarehouseUser wMS_WarehouseUser)
        {
            bool ret = SiteProvider.WMS.UpdateWarehouseUser(new WarehouseUserDetails(
                wMS_WarehouseUser.WarehouseID,
                wMS_WarehouseUser.UserID,
                wMS_WarehouseUser.RoleID,
                wMS_WarehouseUser.IsPopMsgAllowed,
                wMS_WarehouseUser.UpdatedBy,
                wMS_WarehouseUser.UpdatedDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Users),
                    wMS_WarehouseUser.UpdatedBy, "Warehouse and User mapping", Actions.Add.ToString(),
                    "Warehouse# " + wMS_WarehouseUser.WarehouseID.ToString() + " and User#" + wMS_WarehouseUser.UserID.ToString() + " has been Updated with RoleID#" + wMS_WarehouseUser.RoleID.ToString());
            }

            BizObject.PurgeCacheItems("WMS_WarehouseUser");
            BizObject.PurgeCacheItems("WMS_WarehouseSuppliment");
            return ret;
        }


        /// <summary>
        /// Delete a WarehouseUser
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteWarehouseUser(Int64 warehouseID, int userID)
        {
            bool ret = SiteProvider.WMS.DeleteWarehouseUser(warehouseID, userID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Users),
                    Globals.LoggedinUserID(), "Warehouse and User mapping", Actions.Delete.ToString(),
                    String.Format("User# " + userID.ToString() + " from the warehouse# " + warehouseID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            }
            BizObject.PurgeCacheItems("WMS_WarehouseUser");
            BizObject.PurgeCacheItems("WMS_WarehouseSuppliment");
            return ret;
        }

        /// <summary>
        /// Returns a WarehouseUser object filled with the data taken from the input WarehouseUserDetails
        /// </summary>
        private static WarehouseUser GetWarehouseUserFromWarehouseUserDetails(WarehouseUserDetails wMS_WarehouseUser)
        {
            return wMS_WarehouseUser != null ? new WarehouseUser(
                wMS_WarehouseUser.WarehouseID,
                wMS_WarehouseUser.UserID,
                wMS_WarehouseUser.RoleID,
                wMS_WarehouseUser.IsPopMsgAllowed,
                wMS_WarehouseUser.UpdatedBy,
                wMS_WarehouseUser.UpdatedDate) : null;
        }

        /// <summary>
        /// Returns a list of WarehouseUser objects filled with the data taken from the input list of WarehouseUserDetails
        /// </summary>
        internal static ListWarehouseUser GetWarehouseUserListFromWarehouseUserDetailsList(WarehouseUserDetails.ListWarehouseUserDetails recordset)
        {
            ListWarehouseUser list_wMS_WarehouseUser = new ListWarehouseUser();
            recordset.ForEach(delegate(WarehouseUserDetails record)
            {
                list_wMS_WarehouseUser.Add(WarehouseUser.GetWarehouseUserFromWarehouseUserDetails(record));
            });
            return list_wMS_WarehouseUser;
        }
        #endregion
    }
}