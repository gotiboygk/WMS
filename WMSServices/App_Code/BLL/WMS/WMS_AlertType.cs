//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Friday November 28, 2008  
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
    public partial class AlertType : BaseWMS
    {
        #region ListAlertType custom collection
        public partial class ListAlertType : List<AlertType>
        {
            public ListAlertType () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<AlertType> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public AlertType() 
        {
            this.StockLevels = new BLL.WMS.StockLevel.ListStockLevel();
        }

        public AlertType(int alertTypeID, string alertType, string messege, int? updatedBy, DateTime? updatedDate, int? roleID, Byte? flag)
        {
            this.AlertTypeID = alertTypeID;
            this.AlertTypeProperty = alertType;
            this.Messege = messege;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.RoleID = roleID;
            this.Flag = flag;
        }

        public AlertType Clone() 
        { 
            AlertType newAlertType = new AlertType(
                this.AlertTypeID,
                this.AlertTypeProperty,
                this.Messege,
                this.UpdatedBy,
                this.UpdatedDate,
                this.RoleID,
                this.Flag);
            newAlertType.StockLevels = this.StockLevels;
            return newAlertType;
        }
        #endregion

        #region properties
        private int _alertTypeID;
        public int AlertTypeID
        {
            get 
            { 
                return _alertTypeID;
            }
            set 
            { 
                _alertTypeID = value; 
            }
        }

        private string _alertType;
        public string AlertTypeProperty
        {
            get 
            { 
                return _alertType;
            }
            set 
            { 
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for AlertTypeProperty", value, value.ToString());
                _alertType = value; 
            }
        }

        private string _messege;
        public string Messege
        {
            get 
            { 
                return _messege;
            }
            set 
            { 
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Messege", value, value.ToString());
                _messege = value; 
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

        private Byte? _flag;
        public Byte? Flag
        {
            get 
            { 
                return _flag;
            }
            set 
            { 
                _flag = value; 
            }
        }

        public string DefaultLookUpText
        {
            get { return this.AlertTypeProperty; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        public BLL.WMS.StockLevel.ListStockLevel StockLevels { get; set; }    
 
        #endregion

        #region parent objects

        private BLL.WMS.User _userUpdatedBy = null;
        public BLL.WMS.User UserByUpdatedBy
        {
            get {
                if (_userUpdatedBy == null && this.UpdatedBy != null)
                    _userUpdatedBy = User.GetUserByID((int)this.UpdatedBy);
                return _userUpdatedBy;
            }
            set {  }
            //throw new InvalidOperationException("Cannot set read-only property 'UserByUpdatedBy'");
        }

        private BLL.WMS.Role _roleRoleID = null;
        public BLL.WMS.Role RoleByRoleID
        {
            get {
                if (_roleRoleID == null && this.RoleID != null)
                    _roleRoleID = Role.GetRoleByID((int)this.RoleID);
                return _roleRoleID;
            }
            set {  }
        }
        #endregion

        #region child collections

        private BLL.WMS.StockLevel.ListStockLevel _stocklevelsAlertTypeID = null;
        [XmlIgnore]
        public BLL.WMS.StockLevel.ListStockLevel StockLevelsByAlertTypeID
        {
            get
            {
                if (_stocklevelsAlertTypeID == null)
                    _stocklevelsAlertTypeID = BLL.WMS.StockLevel.GetStockLevelsAlertTypeID(this.AlertTypeID);
                return _stocklevelsAlertTypeID;
            }
        }
        #endregion

        #region static methods
        
        /// <summary>
        /// Returns a collection with all AlertType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListAlertType GetAlertTypes()
        {
            return AlertType.GetAlertTypes("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all AlertType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListAlertType GetAlertTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListAlertType list_AlertType = null;
            string key = "WMS_AlertType_GetAlertType_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();
            
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_AlertType = (ListAlertType)data;
            }
            else
            {
                list_AlertType = AlertType.GetAlertTypeListFromAlertTypeDetailsList(SiteProvider.WMS.GetAlertTypes(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_AlertType);
            }
            return list_AlertType;
        }

        /// <summary>
        /// Returns the total number of AlertType
        /// </summary>
        public static int GetAlertTypesCount()
        {
            int AlertTypeCount = 0;
            string key = "WMS_AlertType_GetAlertTypesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                AlertTypeCount = (int)data;
            }
            else
            {
                AlertTypeCount = SiteProvider.WMS.GetAlertTypesCount();
                BaseWMS.CacheData(key, AlertTypeCount);
            }
            return AlertTypeCount;
        } 
        
        
        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all AlertType by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListAlertType GetAlertTypesUpdatedBy(int userID)
        {
            return AlertType.GetAlertTypesUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListAlertType GetAlertTypesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListAlertType list_WMS_AlertType = null;

            string key = "WMS_AlertTypeGetAlertTypesUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_"+ startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_AlertType = (ListAlertType)data;
            }
            else
            {
                list_WMS_AlertType = AlertType.GetAlertTypeListFromAlertTypeDetailsList(SiteProvider.WMS.GetAlertTypesUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_AlertType);
            }
            return list_WMS_AlertType;
        }

        /// <summary>
        /// Returns the total number of AlertType
        /// </summary>
        public static int GetAlertTypesUpdatedByCount(int userID)
        {
            int AlertTypeCount = 0;
            string key = "WMS_AlertTypeGetAlertTypesUpdatedByUserID_" + userID.ToString() + "_" + "Count"; 

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                AlertTypeCount = (int)data;
            }
            else
            {
                AlertTypeCount = SiteProvider.WMS.GetAlertTypesUpdatedByCount(userID);
                BaseWMS.CacheData(key, AlertTypeCount);
            }
            return AlertTypeCount;
        }

        /// <summary>
        ///  Returns a collection with all AlertType by RoleID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListAlertType GetAlertTypesRoleID(int roleID)
        {
            return AlertType.GetAlertTypesRoleID(roleID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListAlertType GetAlertTypesRoleID(int roleID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListAlertType list_WMS_AlertType = null;

            string key = "WMS_AlertTypeGetAlertTypesRoleIDRoleID_" + roleID.ToString() + "_" + sortExpression + "_"+ startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_AlertType = (ListAlertType)data;
            }
            else
            {
                list_WMS_AlertType = AlertType.GetAlertTypeListFromAlertTypeDetailsList(SiteProvider.WMS.GetAlertTypesRoleID(roleID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_AlertType);
            }
            return list_WMS_AlertType;
        }

        /// <summary>
        /// Returns the total number of AlertType
        /// </summary>
        public static int GetAlertTypesRoleIDCount(int roleID)
        {
            int AlertTypeCount = 0;
            string key = "WMS_AlertTypeGetAlertTypesRoleIDRoleID_" + roleID.ToString() + "_" + "Count"; 

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                AlertTypeCount = (int)data;
            }
            else
            {
                AlertTypeCount = SiteProvider.WMS.GetAlertTypesRoleIDCount(roleID);
                BaseWMS.CacheData(key, AlertTypeCount);
            }
            return AlertTypeCount;
        }
        #endregion
        
        #region index methods
        #endregion
        
        /// <summary>
        /// Returns an object of AlertType filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static AlertType GetAlertTypeByID(int alertTypeID)
        {
            AlertType wMS_AlertTypeByID = null;
            string key = "WMS_AlertType_GetAlertTypeByID_" + alertTypeID.ToString();
        
            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_AlertTypeByID = (AlertType)data;
            }
            else
            {
                wMS_AlertTypeByID = AlertType.GetAlertTypeFromAlertTypeDetails(SiteProvider.WMS.GetAlertTypeByID(alertTypeID));
                BaseWMS.CacheData(key, wMS_AlertTypeByID);
            }
            return wMS_AlertTypeByID;
        }
        
        /// <summary>
        /// Insert a AlertType and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertAlertType(AlertType alerttype)
        {
            int alerttypeid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
                // insert the master AlertType
                /* 
                   we plug the alerttypeid variable into 
                   any child instance where AlertTypeID is required
                */
            try
            {
                TransManager.BeginTransaction();
                alerttypeid = SiteProvider.WMS.InsertAlertType(new AlertTypeDetails(
                0,
                alerttype.AlertTypeProperty,
                alerttype.Messege,
                alerttype.UpdatedBy,
                alerttype.UpdatedDate,
                alerttype.RoleID,
                alerttype.Flag));

                // insert the child StockLevel
                foreach (BLL.WMS.StockLevel item in alerttype.StockLevels)
                {
                    StockLevelDetails stocklevel = new StockLevelDetails(
                        item.ProductID,
                        item.WarehouseID,
                        item.QtyLevel,
                        alerttypeid,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertStockLevel(stocklevel);
                }

                TransManager.CommitTransaction();

                BizObject.PurgeCacheItems("WMS_StockLevel");
                BizObject.PurgeCacheItems("WMS_AlertType");

            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
            /////    scope.Complete();
            /////}
            return alerttypeid;
        }
        
        /// <summary>
        /// Insert a AlertType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertAlertType(string alertTypeProperty, string messege, int? updatedBy, DateTime? updatedDate, int? roleID, Byte? flag)
        {
            int ret = SiteProvider.WMS.InsertAlertType(new AlertTypeDetails(
                0,
                alertTypeProperty,
                messege,
                updatedBy,
                updatedDate,
                roleID,
                flag));

            BizObject.PurgeCacheItems("WMS_AlertType");
            return ret;
        }
        
        /// <summary>
        /// Update a AlertType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateAlertType(int alertTypeID, string alertTypeProperty, string messege, int? updatedBy, DateTime? updatedDate, int? roleID, Byte? flag)
        {
            return AlertType.UpdateAlertType(new AlertType(
                alertTypeID,
                alertTypeProperty,
                messege,
                updatedBy,
                updatedDate,
                roleID,
                flag));
        }

        /// <summary>
        /// Update a AlertType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateAlertType(AlertType wMS_AlertType)
        {
            bool ret = SiteProvider.WMS.UpdateAlertType(new AlertTypeDetails(
                wMS_AlertType.AlertTypeID,
                wMS_AlertType.AlertTypeProperty,
                wMS_AlertType.Messege,
                wMS_AlertType.UpdatedBy,
                wMS_AlertType.UpdatedDate,
                wMS_AlertType.RoleID,
                wMS_AlertType.Flag));

            BizObject.PurgeCacheItems("WMS_AlertType");
            return ret;
        }
        
        
        /// <summary>
        /// Delete a AlertType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteAlertType(int alertTypeID)
        {
            bool ret = SiteProvider.WMS.DeleteAlertType(alertTypeID);

            BizObject.PurgeCacheItems("WMS_AlertType");
            return ret;
        }

        /// <summary>
        /// Returns a AlertType object filled with the data taken from the input AlertTypeDetails
        /// </summary>
        private static AlertType GetAlertTypeFromAlertTypeDetails(AlertTypeDetails wMS_AlertType)
        {
            return wMS_AlertType != null ? new AlertType(
                wMS_AlertType.AlertTypeID,
                wMS_AlertType.AlertTypeProperty,
                wMS_AlertType.Messege,
                wMS_AlertType.UpdatedBy,
                wMS_AlertType.UpdatedDate,
                wMS_AlertType.RoleID,
                wMS_AlertType.Flag) : null;
        }

        /// <summary>
        /// Returns a list of AlertType objects filled with the data taken from the input list of AlertTypeDetails
        /// </summary>
        internal static ListAlertType GetAlertTypeListFromAlertTypeDetailsList(AlertTypeDetails.ListAlertTypeDetails recordset)
        {
            ListAlertType list_wMS_AlertType = new ListAlertType();
            recordset.ForEach(delegate(AlertTypeDetails record)
            {
                list_wMS_AlertType.Add(AlertType.GetAlertTypeFromAlertTypeDetails(record));
            });
            return list_wMS_AlertType;
        }
        #endregion
    }
}