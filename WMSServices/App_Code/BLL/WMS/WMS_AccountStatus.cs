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
    public partial class AccountStatus : BaseWMS
    {
        #region ListAccountStatus custom collection
        public partial class ListAccountStatus : List<AccountStatus>
        {
            public ListAccountStatus () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<AccountStatus> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public AccountStatus() 
        {
            this.Locations = new BLL.WMS.Location.ListLocation();
            this.Users = new BLL.WMS.User.ListUser();
        }

        public AccountStatus(string status, string description)
        {
            this.Status = status;
            this.Description = description;
        }

        public AccountStatus Clone() 
        { 
            AccountStatus newAccountStatus = new AccountStatus(
                this.Status,
                this.Description);
            newAccountStatus.Locations = this.Locations;
            newAccountStatus.Users = this.Users;
            return newAccountStatus;
        }
        #endregion

        #region properties
        private string _status;
        public string Status
        {
            get 
            { 
                return _status;
            }
            set 
            { 
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for Status", value, value.ToString());
                _status = value; 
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
                if (value != null && value.Length > 250)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value; 
            }
        }

        public string DefaultLookUpText
        {
            get { return this.Status; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        public BLL.WMS.Location.ListLocation Locations { get; set; }
        public BLL.WMS.User.ListUser Users { get; set; }
        #endregion

        #region parent objects
        #endregion

        #region child collections

        private BLL.WMS.Location.ListLocation _locationsStatus = null;
        [XmlIgnore]
        public BLL.WMS.Location.ListLocation LocationsByStatus
        {
            get
            {
                if (_locationsStatus == null)
                    _locationsStatus = BLL.WMS.Location.GetLocationsStatus(this.Status);
                return _locationsStatus;
            }
        }

        private BLL.WMS.User.ListUser _usersStatus = null;
        [XmlIgnore]
        public BLL.WMS.User.ListUser UsersByStatus
        {
            get
            {
                if (_usersStatus == null)
                    _usersStatus = BLL.WMS.User.GetUsersStatus(this.Status);
                return _usersStatus;
            }
        }
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all AccountStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListAccountStatus GetAccountStatuses()
        {
            return AccountStatus.GetAccountStatuses("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all AccountStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListAccountStatus GetAccountStatuses(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListAccountStatus list_AccountStatus = null;
            string key = "WMS_AccountStatus_GetAccountStatuss_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_AccountStatus = (ListAccountStatus)data;
            }
            else
            {
                list_AccountStatus = AccountStatus.GetAccountStatusListFromAccountStatusDetailsList(SiteProvider.WMS.GetAccountStatuses(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_AccountStatus);
            }
            return list_AccountStatus;
        }

        /// <summary>
        /// Returns the total number of AccountStatus
        /// </summary>
        public static int GetAccountStatusesCount()
        {
            int AccountStatusCount = 0;
            string key = "WMS_AccountStatus_GetAccountStatussesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                AccountStatusCount = (int)data;
            }
            else
            {
                AccountStatusCount = SiteProvider.WMS.GetAccountStatusesCount();
                BaseWMS.CacheData(key, AccountStatusCount);
            }
            return AccountStatusCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of AccountStatus filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static AccountStatus GetAccountStatusByID(string status)
        {
            AccountStatus wMS_AccountStatusByID = null;
            string key = "WMS_AccountStatus_GetAccountStatusByID_" + status.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_AccountStatusByID = (AccountStatus)data;
            }
            else
            {
                wMS_AccountStatusByID = AccountStatus.GetAccountStatusFromAccountStatusDetails(SiteProvider.WMS.GetAccountStatusByID(status));
                BaseWMS.CacheData(key, wMS_AccountStatusByID);
            }
            return wMS_AccountStatusByID;
        }
        
        
        /// <summary>
        /// Insert a AccountStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertAccountStatus(string status, string description)
        {
            int ret = SiteProvider.WMS.InsertAccountStatus(new AccountStatusDetails(
                status,
                description));

            BizObject.PurgeCacheItems("WMS_AccountStatus");
            return ret;
        }
        
        /// <summary>
        /// Update a AccountStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateAccountStatus(string status, string description)
        {
            return AccountStatus.UpdateAccountStatus(new AccountStatus(
                status,
                description));
        }

        /// <summary>
        /// Update a AccountStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateAccountStatus(AccountStatus wMS_AccountStatus)
        {
            bool ret = SiteProvider.WMS.UpdateAccountStatus(new AccountStatusDetails(
                wMS_AccountStatus.Status,
                wMS_AccountStatus.Description));

            BizObject.PurgeCacheItems("WMS_AccountStatus");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a AccountStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteAccountStatus(string status)
        {
            bool ret = SiteProvider.WMS.DeleteAccountStatus(status);

            BizObject.PurgeCacheItems("WMS_AccountStatus");
            return ret;
        }

        /// <summary>
        /// Returns a AccountStatus object filled with the data taken from the input AccountStatusDetails
        /// </summary>
        private static AccountStatus GetAccountStatusFromAccountStatusDetails(AccountStatusDetails wMS_AccountStatus)
        {
            return wMS_AccountStatus != null ? new AccountStatus(
                wMS_AccountStatus.Status,
                wMS_AccountStatus.Description) : null;
        }

        /// <summary>
        /// Returns a list of AccountStatus objects filled with the data taken from the input list of AccountStatusDetails
        /// </summary>
        internal static ListAccountStatus GetAccountStatusListFromAccountStatusDetailsList(AccountStatusDetails.ListAccountStatusDetails recordset)
        {
            ListAccountStatus list_wMS_AccountStatus = new ListAccountStatus();
            recordset.ForEach(delegate(AccountStatusDetails record)
            {
                list_wMS_AccountStatus.Add(AccountStatus.GetAccountStatusFromAccountStatusDetails(record));
            });
            return list_wMS_AccountStatus;
        }
        #endregion
    }
}