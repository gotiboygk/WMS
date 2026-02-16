//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Friday October 31, 2008  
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
    public partial class ChangeLog : BaseWMS
    {
        #region ListChangeLog custom collection
        public partial class ListChangeLog : List<ChangeLog>
        {
            public ListChangeLog () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ChangeLog> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public ChangeLog() 
        {
        }

        public ChangeLog(Int64 logID, DateTime? logDate, int? moduleID, int? userID, string submodule, string action, string description)
        {
            this.LogID = logID;
            this.LogDate = logDate;
            this.ModuleID = moduleID;
            this.UserID = userID;
            this.Submodule = submodule;
            this.Action = action;
            this.Description = description;
        }

        public ChangeLog Clone() 
        { 
            ChangeLog newChangeLog = new ChangeLog(
                this.LogID,
                this.LogDate,
                this.ModuleID,
                this.UserID,
                this.Submodule,
                this.Action,
                this.Description);
            return newChangeLog;
        }
        #endregion

        #region properties
        private Int64 _logID;
        public Int64 LogID
        {
            get 
            { 
                return _logID;
            }
            set 
            { 
                _logID = value; 
            }
        }

        private DateTime? _logDate;
        public DateTime? LogDate
        {
            get 
            { 
                return _logDate;
            }
            set 
            { 
                _logDate = value; 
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

        private int? _userID;
        public int? UserID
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

        private string _submodule;
        public string Submodule
        {
            get 
            { 
                return _submodule;
            }
            set 
            { 
                if (value != null && value.Length > 100)
                    throw new ArgumentOutOfRangeException("Invalid value for Submodule", value, value.ToString());
                _submodule = value; 
            }
        }

        private string _action;
        public string Action
        {
            get 
            { 
                return _action;
            }
            set 
            { 
                if (value != null && value.Length > 50)
                    throw new ArgumentOutOfRangeException("Invalid value for Action", value, value.ToString());
                _action = value; 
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
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value; 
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
            set { }
        }

        private User _userUserID = null;
        public User UserByUserID
        {
            get {
                if (_userUserID == null && this.UserID != null)
                    _userUserID = User.GetUserByID((int)this.UserID);
                return _userUserID;
            }
            set { }
        }
        #endregion

        #region child collections
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all ChangeLog
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListChangeLog GetChangeLogs()
        {
            return ChangeLog.GetChangeLogs("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all ChangeLog
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListChangeLog GetChangeLogs(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListChangeLog list_ChangeLog = null;
            string key = "WMS_ChangeLog_GetChangeLog_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_ChangeLog = (ListChangeLog)data;
            }
            else
            {
                list_ChangeLog = ChangeLog.GetChangeLogListFromChangeLogDetailsList(SiteProvider.WMS.GetChangeLogs(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_ChangeLog);
            }
            return list_ChangeLog;
        }

        /// <summary>
        /// Returns the total number of ChangeLog
        /// </summary>
        public static int GetChangeLogsCount()
        {
            int ChangeLogCount = 0;
            string key = "WMS_ChangeLog_GetChangeLogsCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ChangeLogCount = (int)data;
            }
            else
            {
                ChangeLogCount = SiteProvider.WMS.GetChangeLogsCount();
                BaseWMS.CacheData(key, ChangeLogCount);
            }
            return ChangeLogCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all ChangeLog by ModuleID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListChangeLog GetChangeLogsModuleID(int moduleID)
        {
            return ChangeLog.GetChangeLogsModuleID(moduleID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListChangeLog GetChangeLogsModuleID(int moduleID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListChangeLog list_WMS_ChangeLog = null;

            string key = "WMS_ChangeLogGetChangeLogsModuleIDModuleID_" + moduleID.ToString() + "_" + sortExpression + "_"+ startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ChangeLog = (ListChangeLog)data;
            }
            else
            {
                list_WMS_ChangeLog = ChangeLog.GetChangeLogListFromChangeLogDetailsList(SiteProvider.WMS.GetChangeLogsModuleID(moduleID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ChangeLog);
            }
            return list_WMS_ChangeLog;
        }

        /// <summary>
        /// Returns the total number of ChangeLog
        /// </summary>
        public static int GetChangeLogsModuleIDCount(int moduleID)
        {
            int ChangeLogCount = 0;
            string key = "WMS_ChangeLogGetChangeLogsModuleIDModuleID_" + moduleID.ToString() + "_" + "Count"; 

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ChangeLogCount = (int)data;
            }
            else
            {
                ChangeLogCount = SiteProvider.WMS.GetChangeLogsModuleIDCount(moduleID);
                BaseWMS.CacheData(key, ChangeLogCount);
            }
            return ChangeLogCount;
        }

        /// <summary>
        ///  Returns a collection with all ChangeLog by UserID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListChangeLog GetChangeLogsUserID(int userID)
        {
            return ChangeLog.GetChangeLogsUserID(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListChangeLog GetChangeLogsUserID(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListChangeLog list_WMS_ChangeLog = null;

            string key = "WMS_ChangeLogGetChangeLogsUserIDUserID_" + userID.ToString() + "_" + sortExpression + "_"+ startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_ChangeLog = (ListChangeLog)data;
            }
            else
            {
                list_WMS_ChangeLog = ChangeLog.GetChangeLogListFromChangeLogDetailsList(SiteProvider.WMS.GetChangeLogsUserID(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_ChangeLog);
            }
            return list_WMS_ChangeLog;
        }

        /// <summary>
        /// Returns the total number of ChangeLog
        /// </summary>
        public static int GetChangeLogsUserIDCount(int userID)
        {
            int ChangeLogCount = 0;
            string key = "WMS_ChangeLogGetChangeLogsUserIDUserID_" + userID.ToString() + "_" + "Count"; 

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                ChangeLogCount = (int)data;
            }
            else
            {
                ChangeLogCount = SiteProvider.WMS.GetChangeLogsUserIDCount(userID);
                BaseWMS.CacheData(key, ChangeLogCount);
            }
            return ChangeLogCount;
        }
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of ChangeLog filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ChangeLog GetChangeLogByID(Int64 logID)
        {
            ChangeLog wMS_ChangeLogByID = null;
            string key = "WMS_ChangeLog_GetChangeLogByID_" + logID.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_ChangeLogByID = (ChangeLog)data;
            }
            else
            {
                wMS_ChangeLogByID = ChangeLog.GetChangeLogFromChangeLogDetails(SiteProvider.WMS.GetChangeLogByID(logID));
                BaseWMS.CacheData(key, wMS_ChangeLogByID);
            }
            return wMS_ChangeLogByID;
        }
        
        /// <summary>
        /// Insert a ChangeLog and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertChangeLog(ChangeLog changelog)
        {
            int logid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
                // insert the master ChangeLog
                /* 
                   we plug the logid variable into 
                   any child instance where LogID is required
                */
                logid = SiteProvider.WMS.InsertChangeLog(new ChangeLogDetails(
                0,
                changelog.LogDate,
                changelog.ModuleID,
                changelog.UserID,
                changelog.Submodule,
                changelog.Action,
                changelog.Description));
                
                BizObject.PurgeCacheItems("WMS_ChangeLog");
                ///// scope.Complete();
            /////}
            return logid;
        }
        
        /// <summary>
        /// Insert a ChangeLog
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertChangeLog(DateTime? logDate, int? moduleID, int? userID, string submodule, string action, string description)
        {
            int ret = SiteProvider.WMS.InsertChangeLog(new ChangeLogDetails(
                0,
                logDate,
                moduleID,
                userID,
                submodule,
                action,
                description));

            BizObject.PurgeCacheItems("WMS_ChangeLog");
            return ret;
        }
        
        /// <summary>
        /// Update a ChangeLog
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateChangeLog(Int64 logID, DateTime? logDate, int? moduleID, int? userID, string submodule, string action, string description)
        {
            return ChangeLog.UpdateChangeLog(new ChangeLog(
                logID,
                logDate,
                moduleID,
                userID,
                submodule,
                action,
                description));
        }

        /// <summary>
        /// Update a ChangeLog
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateChangeLog(ChangeLog wMS_ChangeLog)
        {
            bool ret = SiteProvider.WMS.UpdateChangeLog(new ChangeLogDetails(
                wMS_ChangeLog.LogID,
                wMS_ChangeLog.LogDate,
                wMS_ChangeLog.ModuleID,
                wMS_ChangeLog.UserID,
                wMS_ChangeLog.Submodule,
                wMS_ChangeLog.Action,
                wMS_ChangeLog.Description));

            BizObject.PurgeCacheItems("WMS_ChangeLog");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a ChangeLog
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteChangeLog(Int64 logID)
        {
            bool ret = SiteProvider.WMS.DeleteChangeLog(logID);

            BizObject.PurgeCacheItems("WMS_ChangeLog");
            return ret;
        }

        /// <summary>
        /// Returns a ChangeLog object filled with the data taken from the input ChangeLogDetails
        /// </summary>
        private static ChangeLog GetChangeLogFromChangeLogDetails(ChangeLogDetails wMS_ChangeLog)
        {
            return wMS_ChangeLog != null ? new ChangeLog(
                wMS_ChangeLog.LogID,
                wMS_ChangeLog.LogDate,
                wMS_ChangeLog.ModuleID,
                wMS_ChangeLog.UserID,
                wMS_ChangeLog.Submodule,
                wMS_ChangeLog.Action,
                wMS_ChangeLog.Description) : null;
        }

        /// <summary>
        /// Returns a list of ChangeLog objects filled with the data taken from the input list of ChangeLogDetails
        /// </summary>
        internal static ListChangeLog GetChangeLogListFromChangeLogDetailsList(ChangeLogDetails.ListChangeLogDetails recordset)
        {
            ListChangeLog list_wMS_ChangeLog = new ListChangeLog();
            recordset.ForEach(delegate(ChangeLogDetails record)
            {
                list_wMS_ChangeLog.Add(ChangeLog.GetChangeLogFromChangeLogDetails(record));
            });
            return list_wMS_ChangeLog;
        }
        #endregion
    }
}