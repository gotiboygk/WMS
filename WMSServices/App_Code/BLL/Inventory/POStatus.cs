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

namespace QI.BLL.Inventory
{
    public partial class POStatus : BaseInventory
    {
        #region ListPOStatus custom collection
        public partial class ListPOStatus : List<POStatus>
        {
            public ListPOStatus () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<POStatus> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public POStatus() 
        {
            this.POLogs = new BLL.Inventory.POLog.ListPOLog();
        }

        public POStatus(Byte status, string description, DateTime dateCreated, Byte isActive)
        {
            this.Status = status;
            this.Description = description;
            this.DateCreated = dateCreated;
            this.IsActive = isActive;
        }

        public POStatus Clone() 
        { 
            POStatus newPOStatus = new POStatus(
                this.Status,
                this.Description,
                this.DateCreated,
                this.IsActive);
            newPOStatus.POLogs = this.POLogs;
            return newPOStatus;
        }
        #endregion

        #region properties
        private Byte _status;
        public Byte Status
        {
            get 
            { 
                return _status;
            }
            set 
            { 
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
                if (value != null && value.Length > 150)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value; 
            }
        }

        private DateTime _dateCreated;
        public DateTime DateCreated
        {
            get 
            { 
                return _dateCreated;
            }
            set 
            { 
                _dateCreated = value; 
            }
        }

        private Byte _isActive;
        public Byte IsActive
        {
            get 
            { 
                return _isActive;
            }
            set 
            { 
                _isActive = value; 
            }
        }

        public string DefaultLookUpText
        {
            get { return this.Description; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        public BLL.Inventory.POLog.ListPOLog POLogs { get; set; }
        #endregion

        #region parent objects
        #endregion

        #region child collections

        private BLL.Inventory.POLog.ListPOLog _pologsStatus = null;
        public BLL.Inventory.POLog.ListPOLog POLogsByStatus
        {
            get
            {
                if (_pologsStatus == null)
                    _pologsStatus = BLL.Inventory.POLog.GetPOLogsStatus(this.Status);
                return _pologsStatus;
            }
        }
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all POStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListPOStatus GetPOStatuses()
        {
            return POStatus.GetPOStatuses("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all POStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListPOStatus GetPOStatuses(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListPOStatus list_POStatus = null;
            string key = "Inventory_POStatus_GetPOStatuss_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_POStatus = (ListPOStatus)data;
            }
            else
            {
                list_POStatus = POStatus.GetPOStatusListFromPOStatusDetailsList(SiteProvider.Inventory.GetPOStatuses(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_POStatus);
            }
            return list_POStatus;
        }

        /// <summary>
        /// Returns the total number of POStatus
        /// </summary>
        public static int GetPOStatusesCount()
        {
            int POStatusCount = 0;
            string key = "Inventory_POStatus_GetPOStatussesCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                POStatusCount = (int)data;
            }
            else
            {
                POStatusCount = SiteProvider.Inventory.GetPOStatusesCount();
                BaseInventory.CacheData(key, POStatusCount);
            }
            return POStatusCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of POStatus filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static POStatus GetPOStatusByID(Byte status)
        {
            POStatus pOStatusByID = null;
            string key = "Inventory_POStatus_GetPOStatusByID_" + status.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                pOStatusByID = (POStatus)data;
            }
            else
            {
                pOStatusByID = POStatus.GetPOStatusFromPOStatusDetails(SiteProvider.Inventory.GetPOStatusByID(status));
                BaseInventory.CacheData(key, pOStatusByID);
            }
            return pOStatusByID;
        }
        
        
        /// <summary>
        /// Insert a POStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertPOStatus(Byte status, string description, DateTime dateCreated, Byte isActive)
        {
            int ret = SiteProvider.Inventory.InsertPOStatus(new POStatusDetails(
                status,
                description,
                dateCreated,
                isActive));

            BizObject.PurgeCacheItems("Inventory_POStatus");
            return ret;
        }
        
        /// <summary>
        /// Update a POStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdatePOStatus(Byte status, string description, DateTime dateCreated, Byte isActive)
        {
            return POStatus.UpdatePOStatus(new POStatus(
                status,
                description,
                dateCreated,
                isActive));
        }

        /// <summary>
        /// Update a POStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdatePOStatus(POStatus pOStatus)
        {
            bool ret = SiteProvider.Inventory.UpdatePOStatus(new POStatusDetails(
                pOStatus.Status,
                pOStatus.Description,
                pOStatus.DateCreated,
                pOStatus.IsActive));

            BizObject.PurgeCacheItems("Inventory_POStatus");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a POStatus
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeletePOStatus(Byte status)
        {
            bool ret = SiteProvider.Inventory.DeletePOStatus(status);

            BizObject.PurgeCacheItems("Inventory_POStatus");
            return ret;
        }

        /// <summary>
        /// Returns a POStatus object filled with the data taken from the input POStatusDetails
        /// </summary>
        private static POStatus GetPOStatusFromPOStatusDetails(POStatusDetails pOStatus)
        {
            return pOStatus != null ? new POStatus(
                pOStatus.Status,
                pOStatus.Description,
                pOStatus.DateCreated,
                pOStatus.IsActive) : null;
        }

        /// <summary>
        /// Returns a list of POStatus objects filled with the data taken from the input list of POStatusDetails
        /// </summary>
        internal static ListPOStatus GetPOStatusListFromPOStatusDetailsList(POStatusDetails.ListPOStatusDetails recordset)
        {
            ListPOStatus list_pOStatus = new ListPOStatus();
            recordset.ForEach(delegate(POStatusDetails record)
            {
                list_pOStatus.Add(POStatus.GetPOStatusFromPOStatusDetails(record));
            });
            return list_pOStatus;
        }
        #endregion
    }
}