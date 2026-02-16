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
    public partial class Audit : BaseWMS
    {
        #region ListAudit custom collection
        public partial class ListAudit : List<Audit>
        {
            public ListAudit () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<Audit> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public Audit() 
        {
        }

        public Audit(Int64 auditID, int? userID, DateTime? loginTime, DateTime? logoutTime, string iP)
        {
            this.AuditID = auditID;
            this.UserID = userID;
            this.LoginTime = loginTime;
            this.LogoutTime = logoutTime;
            this.IP = iP;
        }

        public Audit Clone() 
        { 
            Audit newAudit = new Audit(
                this.AuditID,
                this.UserID,
                this.LoginTime,
                this.LogoutTime,
                this.IP);
            return newAudit;
        }
        #endregion

        #region properties
        private Int64 _auditID;
        public Int64 AuditID
        {
            get 
            { 
                return _auditID;
            }
            set 
            { 
                _auditID = value; 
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

        private DateTime? _loginTime;
        public DateTime? LoginTime
        {
            get 
            { 
                return _loginTime;
            }
            set 
            { 
                _loginTime = value; 
            }
        }

        private DateTime? _logoutTime;
        public DateTime? LogoutTime
        {
            get 
            { 
                return _logoutTime;
            }
            set 
            { 
                _logoutTime = value; 
            }
        }

        private string _iP;
        public string IP
        {
            get 
            { 
                return _iP;
            }
            set 
            { 
                if (value != null && value.Length > 200)
                    throw new ArgumentOutOfRangeException("Invalid value for IP", value, value.ToString());
                _iP = value; 
            }
        }


        public string DefaultLookUpText
        {
            get
            {
                string _tempstring = "";
                if(this.LoginTime.HasValue)
                    _tempstring = "login: " + this.LoginTime.ToString();
                if (this.LogoutTime.HasValue)
                    _tempstring = _tempstring + " Logout: " + this.LogoutTime.ToString();

                return _tempstring;
            }
            set {  }
        }
        
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects

        private User _userUserID = null;
        public User UserByUserID
        {
            get {
                if (_userUserID == null && this.UserID != null)
                    _userUserID = User.GetUserByID((int)this.UserID);
                return _userUserID;
            }
            set
            {
            }
        }
        #endregion

        #region child collections
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all Audit
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListAudit GetAudits()
        {
            return Audit.GetAudits("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all Audit
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListAudit GetAudits(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListAudit list_Audit = null;
            string key = "WMS_Audit_GetAudit_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_Audit = (ListAudit)data;
            }
            else
            {
                list_Audit = Audit.GetAuditListFromAuditDetailsList(SiteProvider.WMS.GetAudits(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_Audit);
            }
            return list_Audit;
        }

        /// <summary>
        /// Returns the total number of Audit
        /// </summary>
        public static int GetAuditsCount()
        {
            int AuditCount = 0;
            string key = "WMS_Audit_GetAuditsCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                AuditCount = (int)data;
            }
            else
            {
                AuditCount = SiteProvider.WMS.GetAuditsCount();
                BaseWMS.CacheData(key, AuditCount);
            }
            return AuditCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all Audit by UserID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListAudit GetAuditsUserID(int userID)
        {
            return Audit.GetAuditsUserID(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListAudit GetAuditsUserID(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListAudit list_WMS_Audit = null;

            string key = "WMS_AuditGetAuditsUserIDUserID_" + userID.ToString() + "_" + sortExpression + "_"+ startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_Audit = (ListAudit)data;
            }
            else
            {
                list_WMS_Audit = Audit.GetAuditListFromAuditDetailsList(SiteProvider.WMS.GetAuditsUserID(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                //BaseWMS.CacheData(key, list_WMS_Audit);
            }
            return list_WMS_Audit;
        }

        /// <summary>
        /// Returns the total number of Audit
        /// </summary>
        public static int GetAuditsUserIDCount(int userID)
        {
            int AuditCount = 0;
            string key = "WMS_AuditGetAuditsUserIDUserID_" + userID.ToString() + "_" + "Count"; 

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                AuditCount = (int)data;
            }
            else
            {
                AuditCount = SiteProvider.WMS.GetAuditsUserIDCount(userID);
                BaseWMS.CacheData(key, AuditCount);
            }
            return AuditCount;
        }
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of Audit filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static Audit GetAuditByID(Int64 auditID)
        {
            Audit wMS_AuditByID = null;
            string key = "WMS_Audit_GetAuditByID_" + auditID.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_AuditByID = (Audit)data;
            }
            else
            {
                wMS_AuditByID = Audit.GetAuditFromAuditDetails(SiteProvider.WMS.GetAuditByID(auditID));
                BaseWMS.CacheData(key, wMS_AuditByID);
            }
            return wMS_AuditByID;
        }
        
        /// <summary>
        /// Insert a Audit and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static Int64 InsertAudit(Audit audit)
        {
            Int64 auditID = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
                // insert the master Audit
                /* 
                   we plug the auditid variable into 
                   any child instance where AuditID is required
                */
               auditID = SiteProvider.WMS.InsertAudit(new AuditDetails(
                0,
                audit.UserID,
                audit.LoginTime,
                audit.LogoutTime,
                audit.IP));
                
                BizObject.PurgeCacheItems("WMS_Audit");
                /////scope.Complete();
           ///// }
            return auditID;
        }
        
        /// <summary>
        /// Insert a Audit
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static Int64 InsertAudit(int? userID, DateTime? loginTime, DateTime? logoutTime, string iP)
        {
            Int64 ret = SiteProvider.WMS.InsertAudit(new AuditDetails(
                0,
                userID,
                loginTime,
                logoutTime,
                iP));           

            BizObject.PurgeCacheItems("WMS_Audit");
            return ret;
        }
        
        /// <summary>
        /// Update a Audit
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateAudit(Int64 auditID, int? userID, DateTime? loginTime, DateTime? logoutTime, string iP)
        {
            return Audit.UpdateAudit(new Audit(
                auditID,
                userID,
                loginTime,
                logoutTime,
                iP));
        }

        /// <summary>
        /// Update a Audit
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateAudit(Int64 auditID, DateTime logoutTime)
        {
            return SiteProvider.WMS.UpdateAudit(auditID, logoutTime);
        }

        /// <summary>
        /// Update a Audit
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateAudit(Audit wMS_Audit)
        {
            bool ret = SiteProvider.WMS.UpdateAudit(new AuditDetails(
                wMS_Audit.AuditID,
                wMS_Audit.UserID,
                wMS_Audit.LoginTime,
                wMS_Audit.LogoutTime,
                wMS_Audit.IP));

            BizObject.PurgeCacheItems("WMS_Audit");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a Audit
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteAudit(Int64 auditID)
        {
            bool ret = SiteProvider.WMS.DeleteAudit(auditID);

            BizObject.PurgeCacheItems("WMS_Audit");
            return ret;
        }

        /// <summary>
        /// Returns a Audit object filled with the data taken from the input AuditDetails
        /// </summary>
        private static Audit GetAuditFromAuditDetails(AuditDetails wMS_Audit)
        {
            return wMS_Audit != null ? new Audit(
                wMS_Audit.AuditID,
                wMS_Audit.UserID,
                wMS_Audit.LoginTime,
                wMS_Audit.LogoutTime,
                wMS_Audit.IP) : null;
        }

        /// <summary>
        /// Returns a list of Audit objects filled with the data taken from the input list of AuditDetails
        /// </summary>
        internal static ListAudit GetAuditListFromAuditDetailsList(AuditDetails.ListAuditDetails recordset)
        {
            ListAudit list_wMS_Audit = new ListAudit();
            recordset.ForEach(delegate(AuditDetails record)
            {
                list_wMS_Audit.Add(Audit.GetAuditFromAuditDetails(record));
            });
            return list_wMS_Audit;
        }
        #endregion
    }
}