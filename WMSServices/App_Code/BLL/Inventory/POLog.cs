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
    public partial class POLog : BaseInventory
    {
        #region ListPOLog custom collection
        public partial class ListPOLog : List<POLog>
        {
            public ListPOLog () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<POLog> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public POLog() 
        {
        }

        public POLog(decimal pONo, string supplierID, int masterLotNo, DateTime dateCreated, string userID, decimal refPONo, int refMasterLotNo, Int64 dNID, Byte status, string remark)
        {
            this.PONo = pONo;
            this.SupplierID = supplierID;
            this.MasterLotNo = masterLotNo;
            this.DateCreated = dateCreated;
            this.UserID = userID;
            this.RefPONo = refPONo;
            this.RefMasterLotNo = refMasterLotNo;
            this.DNID = dNID;
            this.Status = status;
            this.Remark = remark;
        }

        public POLog Clone() 
        { 
            POLog newPOLog = new POLog(
                this.PONo,
                this.SupplierID,
                this.MasterLotNo,
                this.DateCreated,
                this.UserID,
                this.RefPONo,
                this.RefMasterLotNo,
                this.DNID,
                this.Status,
                this.Remark);
            return newPOLog;
        }
        #endregion

        #region properties
        private decimal _pONo;
        public decimal PONo
        {
            get 
            { 
                return _pONo;
            }
            set 
            { 
                _pONo = value; 
            }
        }

        private string _supplierID;
        public string SupplierID
        {
            get 
            { 
                return _supplierID;
            }
            set 
            { 
                if (value != null && value.Length > 5)
                    throw new ArgumentOutOfRangeException("Invalid value for SupplierID", value, value.ToString());
                _supplierID = value; 
            }
        }

        private int _masterLotNo;
        public int MasterLotNo
        {
            get 
            { 
                return _masterLotNo;
            }
            set 
            { 
                _masterLotNo = value; 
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

        private string _userID;
        public string UserID
        {
            get 
            { 
                return _userID;
            }
            set 
            { 
                if (value != null && value.Length > 10)
                    throw new ArgumentOutOfRangeException("Invalid value for UserID", value, value.ToString());
                _userID = value; 
            }
        }

        private decimal _refPONo;
        public decimal RefPONo
        {
            get 
            { 
                return _refPONo;
            }
            set 
            { 
                _refPONo = value; 
            }
        }

        private int _refMasterLotNo;
        public int RefMasterLotNo
        {
            get 
            { 
                return _refMasterLotNo;
            }
            set 
            { 
                _refMasterLotNo = value; 
            }
        }

        private Int64 _dNID;
        public Int64 DNID
        {
            get 
            { 
                return _dNID;
            }
            set 
            { 
                _dNID = value; 
            }
        }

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

        private string _remark;
        public string Remark
        {
            get 
            { 
                return _remark;
            }
            set 
            { 
                if (value != null && value.Length > 8000)
                    throw new ArgumentOutOfRangeException("Invalid value for Remark", value, value.ToString());
                _remark = value; 
            }
        }

        
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects

        private POHeader _poheaderPONoSupplierIDMasterLotNo = null;
        [XmlIgnore]
        public POHeader POHeaderByPONoSupplierIDMasterLotNo
        {
            get {
                if (_poheaderPONoSupplierIDMasterLotNo == null && this.SupplierID != null)
                    _poheaderPONoSupplierIDMasterLotNo = POHeader.GetPOHeaderByID((decimal)this.PONo, (string)this.SupplierID, (int)this.MasterLotNo);
                return _poheaderPONoSupplierIDMasterLotNo;
            }
        }

        private POStatus _postatusStatus = null;
        [XmlIgnore]
        public POStatus POStatusByStatus
        {
            get {
                if (_postatusStatus == null )
                    _postatusStatus = POStatus.GetPOStatusByID((Byte)this.Status);
                return _postatusStatus;
            }
        }
        #endregion

        #region child collections
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all POLog
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListPOLog GetPOLogs()
        {
            return POLog.GetPOLogs("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all POLog
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListPOLog GetPOLogs(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListPOLog list_POLog = null;
            string key = "Inventory_POLog_GetPOLog_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_POLog = (ListPOLog)data;
            }
            else
            {
                list_POLog = POLog.GetPOLogListFromPOLogDetailsList(SiteProvider.Inventory.GetPOLogs(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_POLog);
            }
            return list_POLog;
        }

        /// <summary>
        /// Returns the total number of POLog
        /// </summary>
        public static int GetPOLogsCount()
        {
            int POLogCount = 0;
            string key = "Inventory_POLog_GetPOLogsCount";

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                POLogCount = (int)data;
            }
            else
            {
                POLogCount = SiteProvider.Inventory.GetPOLogsCount();
                BaseInventory.CacheData(key, POLogCount);
            }
            return POLogCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all POLog by PONoSupplierIDMasterLotNo
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListPOLog GetPOLogsPONoSupplierIDMasterLotNo(decimal pONo, string supplierID, int masterLotNo)
        {
            return POLog.GetPOLogsPONoSupplierIDMasterLotNo(pONo, supplierID, masterLotNo, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListPOLog GetPOLogsPONoSupplierIDMasterLotNo(decimal pONo, string supplierID, int masterLotNo, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListPOLog list_POLog = null;

            string key = "Inventory_POLogGetPOLogsPONoSupplierIDMasterLotNoPONo_SupplierID_MasterLotNo_" + pONo.ToString() + "_" + supplierID.ToString() + "_" + masterLotNo.ToString() + "_" + sortExpression + "_"+ startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_POLog = (ListPOLog)data;
            }
            else
            {
                list_POLog = POLog.GetPOLogListFromPOLogDetailsList(SiteProvider.Inventory.GetPOLogsPONoSupplierIDMasterLotNo(pONo, supplierID, masterLotNo, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_POLog);
            }
            return list_POLog;
        }

        /// <summary>
        /// Returns the total number of POLog
        /// </summary>
        public static int GetPOLogsPONoSupplierIDMasterLotNoCount(decimal pONo, string supplierID, int masterLotNo)
        {
            int POLogCount = 0;
            string key = "Inventory_POLogGetPOLogsPONoSupplierIDMasterLotNoPONo_SupplierID_MasterLotNo_" + pONo.ToString() + "_" + supplierID.ToString() + "_" + masterLotNo.ToString() + "_" + "Count"; 

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                POLogCount = (int)data;
            }
            else
            {
                POLogCount = SiteProvider.Inventory.GetPOLogsPONoSupplierIDMasterLotNoCount(pONo, supplierID, masterLotNo);
                BaseInventory.CacheData(key, POLogCount);
            }
            return POLogCount;
        }

        /// <summary>
        ///  Returns a collection with all POLog by Status
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListPOLog GetPOLogsStatus(Byte status)
        {
            return POLog.GetPOLogsStatus(status, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListPOLog GetPOLogsStatus(Byte status, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListPOLog list_POLog = null;

            string key = "Inventory_POLogGetPOLogsStatusStatus_" + status.ToString() + "_" + sortExpression + "_"+ startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                list_POLog = (ListPOLog)data;
            }
            else
            {
                list_POLog = POLog.GetPOLogListFromPOLogDetailsList(SiteProvider.Inventory.GetPOLogsStatus(status, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseInventory.CacheData(key, list_POLog);
            }
            return list_POLog;
        }

        /// <summary>
        /// Returns the total number of POLog
        /// </summary>
        public static int GetPOLogsStatusCount(Byte status)
        {
            int POLogCount = 0;
            string key = "Inventory_POLogGetPOLogsStatusStatus_" + status.ToString() + "_" + "Count"; 

            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                POLogCount = (int)data;
            }
            else
            {
                POLogCount = SiteProvider.Inventory.GetPOLogsStatusCount(status);
                BaseInventory.CacheData(key, POLogCount);
            }
            return POLogCount;
        }
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of POLog filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static POLog GetPOLogByID(decimal pONo, string supplierID, int masterLotNo, DateTime dateCreated)
        {
            POLog pOLogByID = null;
            string key = "Inventory_POLog_GetPOLogByID_" + pONo.ToString() + "_" + supplierID.ToString() + "_" + masterLotNo.ToString() + "_" + dateCreated.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseInventory.Settings.EnableCaching && data != null)
            {
                pOLogByID = (POLog)data;
            }
            else
            {
                pOLogByID = POLog.GetPOLogFromPOLogDetails(SiteProvider.Inventory.GetPOLogByID(pONo, supplierID, masterLotNo, dateCreated));
                BaseInventory.CacheData(key, pOLogByID);
            }
            return pOLogByID;
        }
        
        
        /// <summary>
        /// Insert a POLog
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertPOLog(decimal pONo, string supplierID, int masterLotNo, DateTime dateCreated, string userID, decimal refPONo, int refMasterLotNo, Int64 dNID, Byte status, string remark)
        {
            int ret = SiteProvider.Inventory.InsertPOLog(new POLogDetails(
                pONo,
                supplierID,
                masterLotNo,
                dateCreated,
                userID,
                refPONo,
                refMasterLotNo,
                dNID,
                status,
                remark));

            BizObject.PurgeCacheItems("Inventory_POLog");
            return ret;
        }
        
        /// <summary>
        /// Update a POLog
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdatePOLog(decimal pONo, string supplierID, int masterLotNo, DateTime dateCreated, string userID, decimal refPONo, int refMasterLotNo, Int64 dNID, Byte status, string remark)
        {
            return POLog.UpdatePOLog(new POLog(
                pONo,
                supplierID,
                masterLotNo,
                dateCreated,
                userID,
                refPONo,
                refMasterLotNo,
                dNID,
                status,
                remark));
        }

        /// <summary>
        /// Update a POLog
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdatePOLog(POLog pOLog)
        {
            bool ret = SiteProvider.Inventory.UpdatePOLog(new POLogDetails(
                pOLog.PONo,
                pOLog.SupplierID,
                pOLog.MasterLotNo,
                pOLog.DateCreated,
                pOLog.UserID,
                pOLog.RefPONo,
                pOLog.RefMasterLotNo,
                pOLog.DNID,
                pOLog.Status,
                pOLog.Remark));

            BizObject.PurgeCacheItems("Inventory_POLog");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a POLog
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeletePOLog(decimal pONo, string supplierID, int masterLotNo, DateTime dateCreated)
        {
            bool ret = SiteProvider.Inventory.DeletePOLog(pONo, supplierID, masterLotNo, dateCreated);

            BizObject.PurgeCacheItems("Inventory_POLog");
            return ret;
        }

        /// <summary>
        /// Returns a POLog object filled with the data taken from the input POLogDetails
        /// </summary>
        private static POLog GetPOLogFromPOLogDetails(POLogDetails pOLog)
        {
            return pOLog != null ? new POLog(
                pOLog.PONo,
                pOLog.SupplierID,
                pOLog.MasterLotNo,
                pOLog.DateCreated,
                pOLog.UserID,
                pOLog.RefPONo,
                pOLog.RefMasterLotNo,
                pOLog.DNID,
                pOLog.Status,
                pOLog.Remark) : null;
        }

        /// <summary>
        /// Returns a list of POLog objects filled with the data taken from the input list of POLogDetails
        /// </summary>
        internal static ListPOLog GetPOLogListFromPOLogDetailsList(POLogDetails.ListPOLogDetails recordset)
        {
            ListPOLog list_pOLog = new ListPOLog();
            recordset.ForEach(delegate(POLogDetails record)
            {
                list_pOLog.Add(POLog.GetPOLogFromPOLogDetails(record));
            });
            return list_pOLog;
        }
        #endregion
    }
}