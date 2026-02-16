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
    public partial class Privilege : BaseWMS
    {
        #region ListPrivilege custom collection
        public partial class ListPrivilege : List<Privilege>
        {
            public ListPrivilege () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<Privilege> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public Privilege() 
        {
        }

        public Privilege(Int64 privilegeID, int? roleID, int? moduleID, bool readAccess, bool writeAccess, bool deleteAccess, bool updateAccess, int? updatedBy, DateTime? updatedDate)
        {
            this.PrivilegeID = privilegeID;
            this.RoleID = roleID;
            this.ModuleID = moduleID;
            this.ReadAccess = readAccess;
            this.WriteAccess = writeAccess;
            this.DeleteAccess = deleteAccess;
            this.UpdateAccess = updateAccess;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }

        public Privilege Clone() 
        { 
            Privilege newPrivilege = new Privilege(
                this.PrivilegeID,
                this.RoleID,
                this.ModuleID,
                this.ReadAccess,
                this.WriteAccess,
                this.DeleteAccess,
                this.UpdateAccess,
                this.UpdatedBy,
                this.UpdatedDate);
            return newPrivilege;
        }
        #endregion

        #region properties
        private Int64 _privilegeID;
        public Int64 PrivilegeID
        {
            get 
            { 
                return _privilegeID;
            }
            set 
            { 
                _privilegeID = value; 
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

        private int? _moduleID;
        public int? ModuleID
        {
            get 
            { 
                return _moduleID;
            }
            set 
            { 
                _moduleID = value; 
            }
        }

        private bool _readAccess;
        public bool ReadAccess
        {
            get 
            { 
                return _readAccess;
            }
            set 
            { 
                _readAccess = value; 
            }
        }

        private bool _writeAccess;
        public bool WriteAccess
        {
            get 
            { 
                return _writeAccess;
            }
            set 
            { 
                _writeAccess = value; 
            }
        }

        private bool _deleteAccess;
        public bool DeleteAccess
        {
            get 
            { 
                return _deleteAccess;
            }
            set 
            { 
                _deleteAccess = value; 
            }
        }

        private bool _updateAccess;
        public bool UpdateAccess
        {
            get 
            { 
                return _updateAccess;
            }
            set 
            { 
                _updateAccess = value; 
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

        
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects

        private Module _moduleModuleID = null;
        public Module ModuleByModuleID
        {
            get {
                if (_moduleModuleID == null && this.ModuleID != null)
                    _moduleModuleID = Module.GetModuleByID((int)this.ModuleID);
                return _moduleModuleID;
            }
            set {}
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
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all Privilege
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListPrivilege GetPrivileges()
        {
            return Privilege.GetPrivileges("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Privilege
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListPrivilege GetPrivileges(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListPrivilege list_Privilege = null;
            string key = "WMS_Privilege_GetPrivileges_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_Privilege = (ListPrivilege)data;
            }
            else
            {
                list_Privilege = Privilege.GetPrivilegeListFromPrivilegeDetailsList(SiteProvider.WMS.GetPrivileges(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_Privilege);
            }
            return list_Privilege;
        }

        /// <summary>
        /// Returns the total number of Privilege
        /// </summary>
        public static int GetPrivilegesCount()
        {
            int PrivilegeCount = 0;
            string key = "WMS_Privilege_GetPrivilegesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                PrivilegeCount = (int)data;
            }
            else
            {
                PrivilegeCount = SiteProvider.WMS.GetPrivilegesCount();
                BaseWMS.CacheData(key, PrivilegeCount);
            }
            return PrivilegeCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all Privilege by ModuleID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListPrivilege GetPrivilegesModuleID(int moduleID)
        {
            return Privilege.GetPrivilegesModuleID(moduleID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListPrivilege GetPrivilegesModuleID(int moduleID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListPrivilege list_WMS_Privilege = null;

            string key = "WMS_PrivilegeGetPrivilegesModuleIDModuleID_" + moduleID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Privilege = (ListPrivilege)data;
            }
            else
            {
                list_WMS_Privilege = Privilege.GetPrivilegeListFromPrivilegeDetailsList(SiteProvider.WMS.GetPrivilegesModuleID(moduleID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Privilege);
            }
            return list_WMS_Privilege;
        }

        /// <summary>
        /// Returns the total number of Privilege
        /// </summary>
        public static int GetPrivilegesModuleIDCount(int moduleID)
        {
            int PrivilegeCount = 0;
            string key = "WMS_PrivilegeGetPrivilegesModuleIDModuleID_" + moduleID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                PrivilegeCount = (int)data;
            }
            else
            {
                PrivilegeCount = SiteProvider.WMS.GetPrivilegesModuleIDCount(moduleID);
                BaseWMS.CacheData(key, PrivilegeCount);
            }
            return PrivilegeCount;
        }

        /// <summary>
        ///  Returns a collection with all Privilege by RoleID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListPrivilege GetPrivilegesRoleID(int roleID)
        {
            return Privilege.GetPrivilegesRoleID(roleID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListPrivilege GetPrivilegesRoleID(int roleID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListPrivilege list_WMS_Privilege = null;

            string key = "WMS_PrivilegeGetPrivilegesRoleIDRoleID_" + roleID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Privilege = (ListPrivilege)data;
            }
            else
            {
                list_WMS_Privilege = Privilege.GetPrivilegeListFromPrivilegeDetailsList(SiteProvider.WMS.GetPrivilegesRoleID(roleID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
               // BaseWMS.CacheData(key, list_WMS_Privilege);
            }
            return list_WMS_Privilege;
        }

        /// <summary>
        /// Returns the total number of Privilege
        /// </summary>
        public static int GetPrivilegesRoleIDCount(int roleID)
        {
            int PrivilegeCount = 0;
            string key = "WMS_PrivilegeGetPrivilegesRoleIDRoleID_" + roleID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                PrivilegeCount = (int)data;
            }
            else
            {
                PrivilegeCount = SiteProvider.WMS.GetPrivilegesRoleIDCount(roleID);
                BaseWMS.CacheData(key, PrivilegeCount);
            }
            return PrivilegeCount;
        }

        /// <summary>
        ///  Returns a collection with all Privilege by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListPrivilege GetPrivilegesUpdatedBy(int userID)
        {
            return Privilege.GetPrivilegesUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListPrivilege GetPrivilegesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListPrivilege list_WMS_Privilege = null;

            string key = "WMS_PrivilegeGetPrivilegesUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Privilege = (ListPrivilege)data;
            }
            else
            {
                list_WMS_Privilege = Privilege.GetPrivilegeListFromPrivilegeDetailsList(SiteProvider.WMS.GetPrivilegesUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Privilege);
            }
            return list_WMS_Privilege;
        }

        /// <summary>
        /// Returns the total number of Privilege
        /// </summary>
        public static int GetPrivilegesUpdatedByCount(int userID)
        {
            int PrivilegeCount = 0;
            string key = "WMS_PrivilegeGetPrivilegesUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                PrivilegeCount = (int)data;
            }
            else
            {
                PrivilegeCount = SiteProvider.WMS.GetPrivilegesUpdatedByCount(userID);
                BaseWMS.CacheData(key, PrivilegeCount);
            }
            return PrivilegeCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of Privilege filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static Privilege GetPrivilegeByID(Int64 privilegeID)
        {
            Privilege wMS_PrivilegeByID = null;
            string key = "WMS_Privilege_GetPrivilegeByID_" + privilegeID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_PrivilegeByID = (Privilege)data;
            }
            else
            {
                wMS_PrivilegeByID = Privilege.GetPrivilegeFromPrivilegeDetails(SiteProvider.WMS.GetPrivilegeByID(privilegeID));
                BaseWMS.CacheData(key, wMS_PrivilegeByID);
            }
            return wMS_PrivilegeByID;
        }

        /// <summary>
        /// Insert a Privilege and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertPrivilege(Privilege privilege)
        {
            int privilegeid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            ///// {
            // insert the master Privilege
            /* 
               we plug the privilegeid variable into 
               any child instance where PrivilegeID is required
            */
            privilegeid = SiteProvider.WMS.InsertPrivilege(new PrivilegeDetails(
            0,
            privilege.RoleID,
            privilege.ModuleID,
            privilege.ReadAccess,
            privilege.WriteAccess,
            privilege.DeleteAccess,
            privilege.UpdateAccess,
            privilege.UpdatedBy,
            privilege.UpdatedDate));

            BizObject.PurgeCacheItems("WMS_Privilege");
            /////scope.Complete();
            ///// }
            return privilegeid;
        }

        /// <summary>
        /// Insert a Privilege
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertPrivilege(int? roleID, int? moduleID, bool readAccess, bool writeAccess, bool deleteAccess, bool updateAccess, int? updatedBy, DateTime? updatedDate)
        {
            int ret = SiteProvider.WMS.InsertPrivilege(new PrivilegeDetails(
                0,
                roleID,
                moduleID,
                readAccess,
                writeAccess,
                deleteAccess,
                updateAccess,
                updatedBy,
                updatedDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                Convert.ToInt32(Modules.Privileges),
                updatedBy,
                "Privileges", Actions.Add.ToString(),
                string.Format("Role# {0} And Module# {1} has been Added to the previlages list.", roleID.HasValue ? roleID.ToString() : "", moduleID.HasValue ? moduleID.ToString() : ""));
            }

            BizObject.PurgeCacheItems("WMS_Privilege");
            return ret;
        }

        /// <summary>
        /// Update a Privilege
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdatePrivilege(Int64 privilegeID, int? roleID, int? moduleID, bool readAccess, bool writeAccess, bool deleteAccess, bool updateAccess, int? updatedBy, DateTime? updatedDate)
        {
            return Privilege.UpdatePrivilege(new Privilege(
                privilegeID,
                roleID,
                moduleID,
                readAccess,
                writeAccess,
                deleteAccess,
                updateAccess,
                updatedBy,
                updatedDate));
        }

        /// <summary>
        /// Update a Privilege
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdatePrivilege(Privilege wMS_Privilege)
        {
            bool ret = SiteProvider.WMS.UpdatePrivilege(new PrivilegeDetails(
                wMS_Privilege.PrivilegeID,
                wMS_Privilege.RoleID,
                wMS_Privilege.ModuleID,
                wMS_Privilege.ReadAccess,
                wMS_Privilege.WriteAccess,
                wMS_Privilege.DeleteAccess,
                wMS_Privilege.UpdateAccess,
                wMS_Privilege.UpdatedBy,
                wMS_Privilege.UpdatedDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Privileges),
                    wMS_Privilege.UpdatedBy, "Privileges", Actions.Update.ToString(),
                    String.Format("Role# {0}  And Module# {1} has been updated to the previlages list.", wMS_Privilege.RoleID.HasValue ? wMS_Privilege.RoleID.ToString() : "", wMS_Privilege.ModuleID.HasValue ? wMS_Privilege.ModuleID.ToString() : ""));
            }

            BizObject.PurgeCacheItems("WMS_Privilege");
            return ret;
        }


        /// <summary>
        /// Delete a Privilege
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeletePrivilege(Int64 privilegeID)
        {
            bool ret = SiteProvider.WMS.DeletePrivilege(privilegeID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Privileges),
                    Globals.LoggedinUserID(), "Privileges", Actions.Delete.ToString(),
                   String.Format("Privilege #" + privilegeID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            }


            BizObject.PurgeCacheItems("WMS_Privilege");
            return ret;
        }


        /// <summary>
        /// Delete a Privilege
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, false)]
        public static bool DeletePrivilegeByRole(int roleID)
        {
            bool ret = SiteProvider.WMS.DeletePrivilegeByRole(roleID);

            BizObject.PurgeCacheItems("WMS_Privilege");
            return ret;
        }


        /// <summary>
        /// Delete a Privilege
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, false)]
        public static bool DeletePrivilegeByRole(int roleID, int groupID)
        {
            bool ret = SiteProvider.WMS.DeletePrivilegeByRole(roleID, groupID);

            BizObject.PurgeCacheItems("WMS_Privilege");
            return ret;
        }



        /// <summary>
        /// Returns a Privilege object filled with the data taken from the input PrivilegeDetails
        /// </summary>
        private static Privilege GetPrivilegeFromPrivilegeDetails(PrivilegeDetails wMS_Privilege)
        {
            return wMS_Privilege != null ? new Privilege(
                wMS_Privilege.PrivilegeID,
                wMS_Privilege.RoleID,
                wMS_Privilege.ModuleID,
                wMS_Privilege.ReadAccess,
                wMS_Privilege.WriteAccess,
                wMS_Privilege.DeleteAccess,
                wMS_Privilege.UpdateAccess,
                wMS_Privilege.UpdatedBy,
                wMS_Privilege.UpdatedDate) : null;
        }

        /// <summary>
        /// Returns a list of Privilege objects filled with the data taken from the input list of PrivilegeDetails
        /// </summary>
        internal static ListPrivilege GetPrivilegeListFromPrivilegeDetailsList(PrivilegeDetails.ListPrivilegeDetails recordset)
        {
            ListPrivilege list_wMS_Privilege = new ListPrivilege();
            recordset.ForEach(delegate(PrivilegeDetails record)
            {
                list_wMS_Privilege.Add(Privilege.GetPrivilegeFromPrivilegeDetails(record));
            });
            return list_wMS_Privilege;
        }
        #endregion
    }
}