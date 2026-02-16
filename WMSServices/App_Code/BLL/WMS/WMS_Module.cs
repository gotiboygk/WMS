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
    public partial class Module : BaseWMS
    {
        #region ListModule custom collection
        public partial class ListModule : List<Module>
        {
            public ListModule () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<Module> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public Module()
        {
            this.Privileges = new BLL.WMS.Privilege.ListPrivilege();
        }

        public Module(int moduleID, string moduleName, int? updatedBy, DateTime? updatedDate, int groupID, string description)
        {
            this.ModuleID = moduleID;
            this.ModuleName = moduleName;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.GroupID = groupID;
            this.Description = description;
        }

        public Module Clone()
        {
            Module newModule = new Module(
                this.ModuleID,
                this.ModuleName,
                this.UpdatedBy,
                this.UpdatedDate,
                this.GroupID,
                this.Description);
            newModule.Privileges = this.Privileges;
            return newModule;
        }
        #endregion

        #region properties
        private int _moduleID;
        public int ModuleID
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

        private string _moduleName;
        public string ModuleName
        {
            get 
            { 
                return _moduleName;
            }
            set 
            { 
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for ModuleName", value, value.ToString());
                _moduleName = value; 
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

        private int _groupID;
        public int GroupID
        {
            get
            {
                return _groupID;
            }
            set
            {
                _groupID = value;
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
               _description = value;
            }
        }


        public string DefaultLookUpText
        {
            get { return this.ModuleName; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        public BLL.WMS.Privilege.ListPrivilege Privileges { get; set; }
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

        private BLL.WMS.Privilege.ListPrivilege _privilegesModuleID = null;
        [XmlIgnore]
        public BLL.WMS.Privilege.ListPrivilege PrivilegesByModuleID
        {
            get
            {
                if (_privilegesModuleID == null)
                    _privilegesModuleID = BLL.WMS.Privilege.GetPrivilegesModuleID(this.ModuleID);
                return _privilegesModuleID;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all Module
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListModule GetModules()
        {
            return Module.GetModules("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Module
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListModule GetModules(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListModule list_Module = null;
            string key = "WMS_Module_GetModules_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_Module = (ListModule)data;
            }
            else
            {
                list_Module = Module.GetModuleListFromModuleDetailsList(SiteProvider.WMS.GetModules(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_Module);
            }
            return list_Module;
        }

        /// <summary>
        /// Returns the total number of Module
        /// </summary>
        public static int GetModulesCount()
        {
            int ModuleCount = 0;
            string key = "WMS_Module_GetModulesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ModuleCount = (int)data;
            }
            else
            {
                ModuleCount = SiteProvider.WMS.GetModulesCount();
                BaseWMS.CacheData(key, ModuleCount);
            }
            return ModuleCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all Module by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListModule GetModulesUpdatedBy(int userID)
        {
            return Module.GetModulesUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListModule GetModulesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListModule list_WMS_Module = null;

            string key = "WMS_ModuleGetModulesUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Module = (ListModule)data;
            }
            else
            {
                list_WMS_Module = Module.GetModuleListFromModuleDetailsList(SiteProvider.WMS.GetModulesUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Module);
            }
            return list_WMS_Module;
        }

        /// <summary>
        /// Returns the total number of Module
        /// </summary>
        public static int GetModulesUpdatedByCount(int userID)
        {
            int ModuleCount = 0;
            string key = "WMS_ModuleGetModulesUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ModuleCount = (int)data;
            }
            else
            {
                ModuleCount = SiteProvider.WMS.GetModulesUpdatedByCount(userID);
                BaseWMS.CacheData(key, ModuleCount);
            }
            return ModuleCount;
        }



        /// <summary>
        ///  Returns a collection with all Module by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListModule GetModulesGroupID(int groupID)
        {
            return Module.GetModulesGroupID(groupID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListModule GetModulesGroupID(int groupID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListModule list_WMS_Module = null;

            string key = "WMS_GetModulesGroupID_" + groupID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Module = (ListModule)data;
            }
            else
            {
                list_WMS_Module = Module.GetModuleListFromModuleDetailsList(SiteProvider.WMS.GetModulesGroupID(groupID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_Module);
            }
            return list_WMS_Module;
        }

        /// <summary>
        /// Returns the total number of Module
        /// </summary>
        public static int GetModulesGroupIDCount(int groupID)
        {
            int ModuleCount = 0;
            string key = "WMS_GetModulesGroupID_" + groupID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ModuleCount = (int)data;
            }
            else
            {
                ModuleCount = SiteProvider.WMS.GetModulesGroupIDCount(groupID);
                BaseWMS.CacheData(key, ModuleCount);
            }
            return ModuleCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of Module filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static Module GetModuleByID(int moduleID)
        {
            Module wMS_ModuleByID = null;
            string key = "WMS_Module_GetModuleByID_" + moduleID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_ModuleByID = (Module)data;
            }
            else
            {
                wMS_ModuleByID = Module.GetModuleFromModuleDetails(SiteProvider.WMS.GetModuleByID(moduleID));
                BaseWMS.CacheData(key, wMS_ModuleByID);
            }
            return wMS_ModuleByID;
        }


        /// <summary>
        /// Insert a Module
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertModule(int moduleID, string moduleName, int? updatedBy, DateTime? updatedDate, int groupID, string description)
        {
            int ret = SiteProvider.WMS.InsertModule(new ModuleDetails(
                moduleID,
                moduleName,
                updatedBy,
                updatedDate,
                groupID,
                description));

            BizObject.PurgeCacheItems("WMS_Module");
            return ret;
        }

        /// <summary>
        /// Update a Module
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateModule(int moduleID, string moduleName, int? updatedBy, DateTime? updatedDate, int groupID, string description)
        {
            return Module.UpdateModule(new Module(
                moduleID,
                moduleName,
                updatedBy,
                updatedDate,
                groupID,
                description));
        }

        /// <summary>
        /// Update a Module
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateModule(Module wMS_Module)
        {
            bool ret = SiteProvider.WMS.UpdateModule(new ModuleDetails(
                wMS_Module.ModuleID,
                wMS_Module.ModuleName,
                wMS_Module.UpdatedBy,
                wMS_Module.UpdatedDate,
                wMS_Module.GroupID,
                wMS_Module.Description));

            BizObject.PurgeCacheItems("WMS_Module");
            return ret;
        }


        /// <summary>
        /// Delete a Module
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteModule(int moduleID)
        {
            bool ret = SiteProvider.WMS.DeleteModule(moduleID);

            BizObject.PurgeCacheItems("WMS_Module");
            return ret;
        }

        /// <summary>
        /// Returns a Module object filled with the data taken from the input ModuleDetails
        /// </summary>
        private static Module GetModuleFromModuleDetails(ModuleDetails wMS_Module)
        {
            return wMS_Module != null ? new Module(
                wMS_Module.ModuleID,
                wMS_Module.ModuleName,
                wMS_Module.UpdatedBy,
                wMS_Module.UpdatedDate,
                wMS_Module.GroupID,
                wMS_Module.Description) : null;
        }

        /// <summary>
        /// Returns a list of Module objects filled with the data taken from the input list of ModuleDetails
        /// </summary>
        internal static ListModule GetModuleListFromModuleDetailsList(ModuleDetails.ListModuleDetails recordset)
        {
            ListModule list_wMS_Module = new ListModule();
            recordset.ForEach(delegate(ModuleDetails record)
            {
                list_wMS_Module.Add(Module.GetModuleFromModuleDetails(record));
            });
            return list_wMS_Module;
        }
        #endregion
    }
}