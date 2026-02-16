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
    public partial class Role : BaseWMS
    {
        #region ListRole custom collection
        public partial class ListRole : List<Role>
        {
            public ListRole () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<Role> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public Role() 
        {
            this.Privileges = new BLL.WMS.Privilege.ListPrivilege();
            this.WarehouseUsers = new BLL.WMS.WarehouseUser.ListWarehouseUser();
        }

        public Role(int roleID, string name, string description, int? updatedBy, DateTime? updatedDate)
        {
            this.RoleID = roleID;
            this.Name = name;
            this.Description = description;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }

        public Role Clone() 
        { 
            Role newRole = new Role(
                this.RoleID,
                this.Name,
                this.Description,
                this.UpdatedBy,
                this.UpdatedDate);
            newRole.Privileges = this.Privileges;
            newRole.WarehouseUsers = this.WarehouseUsers;
            return newRole;
        }
        #endregion

        #region properties
        private int _roleID;
        public int RoleID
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

        private string _name;
        public string Name
        {
            get 
            { 
                return _name;
            }
            set 
            { 
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for Name", value, value.ToString());
                _name = value; 
            }
        }

        private string _description;
        public string Description
        {
            get 
            { 
                return _description;
            }
            set 
            { 
                if (value != null && value.Length > 255)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value; 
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

        public string DefaultLookUpText
        {
            get { return this.Name; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        public BLL.WMS.Privilege.ListPrivilege Privileges { get; set; }
        public BLL.WMS.WarehouseUser.ListWarehouseUser WarehouseUsers { get; set; }
        #endregion

        #region parent objects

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
        #endregion

        #region child collections

        private BLL.WMS.Privilege.ListPrivilege _privilegesRoleID = null;
        [XmlIgnore]
        public BLL.WMS.Privilege.ListPrivilege PrivilegesByRoleID
        {
            get
            {
                if (_privilegesRoleID == null)
                    _privilegesRoleID = BLL.WMS.Privilege.GetPrivilegesRoleID(this.RoleID);
                return _privilegesRoleID;
            }
        }

        private BLL.WMS.WarehouseUser.ListWarehouseUser _warehouseusersRoleID = null;
        [XmlIgnore]
        public BLL.WMS.WarehouseUser.ListWarehouseUser WarehouseUsersByRoleID
        {
            get
            {
                if (_warehouseusersRoleID == null)
                    _warehouseusersRoleID = BLL.WMS.WarehouseUser.GetWarehouseUsersRoleID(this.RoleID);
                return _warehouseusersRoleID;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all Role
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListRole GetRoles()
        {
            return Role.GetRoles("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Role
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListRole GetRoles(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListRole list_Role = null;
            string key = "WMS_Role_GetRoles_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_Role = (ListRole)data;
            }
            else
            {
                list_Role = Role.GetRoleListFromRoleDetailsList(SiteProvider.WMS.GetRoles(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_Role);
            }
            return list_Role;
        }

        /// <summary>
        /// Returns the total number of Role
        /// </summary>
        public static int GetRolesCount()
        {
            int RoleCount = 0;
            string key = "WMS_Role_GetRolesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                RoleCount = (int)data;
            }
            else
            {
                RoleCount = SiteProvider.WMS.GetRolesCount();
                BaseWMS.CacheData(key, RoleCount);
            }
            return RoleCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all Role by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListRole GetRolesUpdatedBy(int userID)
        {
            return Role.GetRolesUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListRole GetRolesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListRole list_WMS_Role = null;

            string key = "WMS_RoleGetRolesUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Role = (ListRole)data;
            }
            else
            {
                list_WMS_Role = Role.GetRoleListFromRoleDetailsList(SiteProvider.WMS.GetRolesUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Role);
            }
            return list_WMS_Role;
        }

        /// <summary>
        /// Returns the total number of Role
        /// </summary>
        public static int GetRolesUpdatedByCount(int userID)
        {
            int RoleCount = 0;
            string key = "WMS_RoleGetRolesUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                RoleCount = (int)data;
            }
            else
            {
                RoleCount = SiteProvider.WMS.GetRolesUpdatedByCount(userID);
                BaseWMS.CacheData(key, RoleCount);
            }
            return RoleCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of Role filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static Role GetRoleByID(int roleID)
        {
            Role wMS_RoleByID = null;
            string key = "WMS_Role_GetRoleByID_" + roleID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_RoleByID = (Role)data;
            }
            else
            {
                wMS_RoleByID = Role.GetRoleFromRoleDetails(SiteProvider.WMS.GetRoleByID(roleID));
                BaseWMS.CacheData(key, wMS_RoleByID);
            }
            return wMS_RoleByID;
        }

        /// <summary>
        /// Insert a Role and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertRole(Role role)
        {
            int roleid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            // insert the master Role
            /* 
               we plug the roleid variable into 
               any child instance where RoleID is required
            */
            try
            {
                TransManager.BeginTransaction();

                roleid = SiteProvider.WMS.InsertRole(new RoleDetails(
                0,
                role.Name,
                role.Description,
                role.UpdatedBy,
                role.UpdatedDate));

                // insert the child Privilege
                foreach (BLL.WMS.Privilege item in role.Privileges)
                {
                    PrivilegeDetails privilege = new PrivilegeDetails(
                        item.PrivilegeID,
                        roleid,
                        item.ModuleID,
                        item.ReadAccess,
                        item.WriteAccess,
                        item.DeleteAccess,
                        item.UpdateAccess,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertPrivilege(privilege);
                }

                // insert the child WarehouseUser
                foreach (BLL.WMS.WarehouseUser item in role.WarehouseUsers)
                {
                    WarehouseUserDetails warehouseuser = new WarehouseUserDetails(
                        item.WarehouseID,
                        item.UserID,
                        roleid,
                        item.IsPopMsgAllowed,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertWarehouseUser(warehouseuser);
                }

                TransManager.CommitTransaction();

                BizObject.PurgeCacheItems("WMS_Privilege");
                BizObject.PurgeCacheItems("WMS_WarehouseUser");
                BizObject.PurgeCacheItems("WMS_Role");
            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
            /////    scope.Complete();
            ///// }
            return roleid;
        }

        /// <summary>
        /// Insert a Role
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertRole(string name, string description, int? updatedBy, DateTime? updatedDate)
        {
            int ret = SiteProvider.WMS.InsertRole(new RoleDetails(
                0,
                name,
                description,
                updatedBy,
                updatedDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Roles),
                    updatedBy, "Roles", Actions.Add.ToString(),
                    "Role: " + name + " has been Added.");
            }

            BizObject.PurgeCacheItems("WMS_Role");
            return ret;
        }

        /// <summary>
        /// Update a Role
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateRole(int roleID, string name, string description, int? updatedBy, DateTime? updatedDate)
        {
            return Role.UpdateRole(new Role(
                roleID,
                name,
                description,
                updatedBy,
                updatedDate));
        }

        /// <summary>
        /// Update a Role
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateRole(Role wMS_Role)
        {
            bool ret = SiteProvider.WMS.UpdateRole(new RoleDetails(
                wMS_Role.RoleID,
                wMS_Role.Name,
                wMS_Role.Description,
                wMS_Role.UpdatedBy,
                wMS_Role.UpdatedDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Roles),
                    wMS_Role.UpdatedBy, "Roles", Actions.Update.ToString(),
                    "Role: " + wMS_Role.Name + " has been Updated.");
            }


            BizObject.PurgeCacheItems("WMS_Role");
            return ret;
        }


        /// <summary>
        /// Delete a Role
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteRole(int roleID)
        {
            bool ret = SiteProvider.WMS.DeleteRole(roleID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Roles),
                    Globals.LoggedinUserID(), "Roles", Actions.Delete.ToString(),
                    String.Format("Role# " + roleID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            }


            BizObject.PurgeCacheItems("WMS_Role");
            return ret;
        }

        /// <summary>
        /// Returns a Role object filled with the data taken from the input RoleDetails
        /// </summary>
        private static Role GetRoleFromRoleDetails(RoleDetails wMS_Role)
        {
            return wMS_Role != null ? new Role(
                wMS_Role.RoleID,
                wMS_Role.Name,
                wMS_Role.Description,
                wMS_Role.UpdatedBy,
                wMS_Role.UpdatedDate) : null;
        }

        /// <summary>
        /// Returns a list of Role objects filled with the data taken from the input list of RoleDetails
        /// </summary>
        internal static ListRole GetRoleListFromRoleDetailsList(RoleDetails.ListRoleDetails recordset)
        {
            ListRole list_wMS_Role = new ListRole();
            recordset.ForEach(delegate(RoleDetails record)
            {
                list_wMS_Role.Add(Role.GetRoleFromRoleDetails(record));
            });
            return list_wMS_Role;
        }
        #endregion
    }
}