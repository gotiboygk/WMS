//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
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
namespace QI.BLL.WMS
{
    public partial class ChangeLog : BaseWMS
    {
        #region ListChangeLog custom collection
        public partial class ListChangeLog : List<ChangeLog>
        {
            public ListChangeLog() { }

        }

        private static ListChangeLog converter(ChangeLog[] objects)
        {
            ListChangeLog list = new ListChangeLog();
            foreach (ChangeLog obj in objects)
            {
                list.Add(obj);
            }
            return list;
        }



        #endregion

        #region  ChangeLog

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

        public static ChangeLog.ListChangeLog GetChangeLogs(string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetChangeLogs(sortExpression, startRowIndex, maximumRows));
        }


        public static int GetChangeLogsCount()
        {
            return WMSServiceProxy.GetChangeLogsCount();
        }


        public static ChangeLog.ListChangeLog GetChangeLogsModuleID(int moduleID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetChangeLogsModuleID(moduleID, sortExpression, startRowIndex, maximumRows));
        }


        public static int GetChangeLogsModuleIDCount(int moduleID)
        {
            return WMSServiceProxy.GetChangeLogsModuleIDCount(moduleID);
        }


        public static ChangeLog.ListChangeLog GetChangeLogsUserID(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            return converter(WMSServiceProxy.GetChangeLogsUserID(userID, sortExpression, startRowIndex, maximumRows));
        }


        public static int GetChangeLogsUserIDCount(int userID)
        {
            return WMSServiceProxy.GetChangeLogsUserIDCount(userID);
        }


        public static ChangeLog GetChangeLogByID(Int64 logID)
        {
            return WMSServiceProxy.GetChangeLogByID(logID);
        }

        /// <summary>
        /// Insert a ChangeLog
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertChangeLog(DateTime? logDate, int? moduleID, int? userID, string submodule, string action, string description)
        {
            return ChangeLog.InsertChangeLog(new ChangeLog(
                  0,
                  logDate,
                  moduleID,
                  userID,
                  submodule,
                  action,
                  description));
        }

        public static int InsertChangeLog(ChangeLog changelog)
        {
            return WMSServiceProxy.InsertChangeLog(changelog);
        }


        public static bool UpdateChangeLog(ChangeLog changelog)
        {
            return WMSServiceProxy.UpdateChangeLog(changelog);
        }



        public static bool DeleteChangeLog(Int64 logID)
        {
            return WMSServiceProxy.DeleteChangeLog(logID);
        }

        #endregion
    }
}