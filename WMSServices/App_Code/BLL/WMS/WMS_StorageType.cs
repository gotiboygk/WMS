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
    public partial class StorageType : BaseWMS
    {
        #region ListStorageType custom collection
        public partial class ListStorageType : List<StorageType>
        {
            public ListStorageType () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<StorageType> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public StorageType() 
        {
            this.Locations = new BLL.WMS.Location.ListLocation();
        }

        public StorageType(int storageTypeID, string storageType, int? updatedBy, DateTime? updatedDate)
        {
            this.StorageTypeID = storageTypeID;
            this.StorageTypeProperty = storageType;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
        }

        public StorageType Clone() 
        { 
            StorageType newStorageType = new StorageType(
                this.StorageTypeID,
                this.StorageTypeProperty,
                this.UpdatedBy,
                this.UpdatedDate);
            newStorageType.Locations = this.Locations;
            return newStorageType;
        }
        #endregion

        #region properties
        private int _storageTypeID;
        public int StorageTypeID
        {
            get 
            { 
                return _storageTypeID;
            }
            set 
            { 
                _storageTypeID = value; 
            }
        }

        private string _storageType;
        public string StorageTypeProperty
        {
            get 
            { 
                return _storageType;
            }
            set 
            { 
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for StorageTypeProperty", value, value.ToString());
                _storageType = value; 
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
            get { return this.StorageTypeProperty; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        [XmlIgnore]
        public BLL.WMS.Location.ListLocation Locations { get; set; }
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

        private BLL.WMS.Location.ListLocation _locationsStorageTypeID = null;
        [XmlIgnore]
        public BLL.WMS.Location.ListLocation LocationsByStorageTypeID
        {
            get
            {
                if (_locationsStorageTypeID == null)
                    _locationsStorageTypeID = BLL.WMS.Location.GetLocationsStorageTypeID(this.StorageTypeID);
                return _locationsStorageTypeID;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all StorageType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStorageType GetStorageTypes()
        {
            return StorageType.GetStorageTypes("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all StorageType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStorageType GetStorageTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStorageType list_StorageType = null;
            string key = "WMS_StorageType_GetStorageType_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_StorageType = (ListStorageType)data;
            }
            else
            {
                list_StorageType = StorageType.GetStorageTypeListFromStorageTypeDetailsList(SiteProvider.WMS.GetStorageTypes(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_StorageType);
            }
            return list_StorageType;
        }

        /// <summary>
        /// Returns the total number of StorageType
        /// </summary>
        public static int GetStorageTypesCount()
        {
            int StorageTypeCount = 0;
            string key = "WMS_StorageType_GetStorageTypesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StorageTypeCount = (int)data;
            }
            else
            {
                StorageTypeCount = SiteProvider.WMS.GetStorageTypesCount();
                BaseWMS.CacheData(key, StorageTypeCount);
            }
            return StorageTypeCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all StorageType by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListStorageType GetStorageTypesUpdatedBy(int userID)
        {
            return StorageType.GetStorageTypesUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListStorageType GetStorageTypesUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListStorageType list_WMS_StorageType = null;

            string key = "WMS_StorageTypeGetStorageTypesUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_StorageType = (ListStorageType)data;
            }
            else
            {
                list_WMS_StorageType = StorageType.GetStorageTypeListFromStorageTypeDetailsList(SiteProvider.WMS.GetStorageTypesUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_StorageType);
            }
            return list_WMS_StorageType;
        }

        /// <summary>
        /// Returns the total number of StorageType
        /// </summary>
        public static int GetStorageTypesUpdatedByCount(int userID)
        {
            int StorageTypeCount = 0;
            string key = "WMS_StorageTypeGetStorageTypesUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                StorageTypeCount = (int)data;
            }
            else
            {
                StorageTypeCount = SiteProvider.WMS.GetStorageTypesUpdatedByCount(userID);
                BaseWMS.CacheData(key, StorageTypeCount);
            }
            return StorageTypeCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of StorageType filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static StorageType GetStorageTypeByID(int storageTypeID)
        {
            StorageType wMS_StorageTypeByID = null;
            string key = "WMS_StorageType_GetStorageTypeByID_" + storageTypeID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_StorageTypeByID = (StorageType)data;
            }
            else
            {
                wMS_StorageTypeByID = StorageType.GetStorageTypeFromStorageTypeDetails(SiteProvider.WMS.GetStorageTypeByID(storageTypeID));
                BaseWMS.CacheData(key, wMS_StorageTypeByID);
            }
            return wMS_StorageTypeByID;
        }

        /// <summary>
        /// Insert a StorageType and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertStorageType(StorageType storagetype)
        {
            int storagetypeid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            // insert the master StorageType
            /* 
               we plug the storagetypeid variable into 
               any child instance where StorageTypeID is required
            */
            try
            {
                TransManager.BeginTransaction();

                storagetypeid = SiteProvider.WMS.InsertStorageType(new StorageTypeDetails(
                0,
                storagetype.StorageTypeProperty,
                storagetype.UpdatedBy,
                storagetype.UpdatedDate));

                // insert the child Location
                foreach (BLL.WMS.Location item in storagetype.Locations)
                {
                    LocationDetails location = new LocationDetails(
                        item.LocationID,
                        item.WarehouseID,
                        item.Zone,
                        item.Aisle,
                        item.Bay,
                        item.Level,
                        item.Capacity,
                        item.Units,
                        item.Height,
                        item.Length,
                        item.Width,
                        item.LabelWidth,
                        item.LabelHeight,
                        item.LabelLength,
                        item.BayType,
                        item.Barcode,
                        item.Status,
                        storagetypeid,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertLocation(location);
                }

                TransManager.CommitTransaction();

                BizObject.PurgeCacheItems("WMS_Location");
                BizObject.PurgeCacheItems("WMS_StorageType");
            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
            /////    scope.Complete();
            /////}
            return storagetypeid;
        }

        /// <summary>
        /// Insert a StorageType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertStorageType(string storageTypeProperty, int? updatedBy, DateTime? updatedDate)
        {
            int ret = SiteProvider.WMS.InsertStorageType(new StorageTypeDetails(
                0,
                storageTypeProperty,
                updatedBy,
                updatedDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Storage_Type),
                    updatedBy, "Storage Type", Actions.Add.ToString(),
                    "Storage Type: " + storageTypeProperty + " has been Added.");
            }

            BizObject.PurgeCacheItems("WMS_StorageType");
            return ret;
        }

        /// <summary>
        /// Update a StorageType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateStorageType(int storageTypeID, string storageTypeProperty, int? updatedBy, DateTime? updatedDate)
        {
            return StorageType.UpdateStorageType(new StorageType(
                storageTypeID,
                storageTypeProperty,
                updatedBy,
                updatedDate));
        }

        /// <summary>
        /// Update a StorageType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateStorageType(StorageType wMS_StorageType)
        {
            bool ret = SiteProvider.WMS.UpdateStorageType(new StorageTypeDetails(
                wMS_StorageType.StorageTypeID,
                wMS_StorageType.StorageTypeProperty,
                wMS_StorageType.UpdatedBy,
                wMS_StorageType.UpdatedDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Storage_Type),
                    wMS_StorageType.UpdatedBy, "Storage Type", Actions.Update.ToString(),
                    "Storage Type: " + wMS_StorageType.StorageTypeProperty + " has been Updated.");
            }

            BizObject.PurgeCacheItems("WMS_StorageType");
            return ret;
        }


        /// <summary>
        /// Delete a StorageType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteStorageType(int storageTypeID)
        {
            bool ret = SiteProvider.WMS.DeleteStorageType(storageTypeID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Storage_Type),
                    Globals.LoggedinUserID(), "Storage Type", Actions.Delete.ToString(),
                    String.Format("StorageType # " + storageTypeID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            }
            BizObject.PurgeCacheItems("WMS_StorageType");
            return ret;
        }

        /// <summary>
        /// Returns a StorageType object filled with the data taken from the input StorageTypeDetails
        /// </summary>
        private static StorageType GetStorageTypeFromStorageTypeDetails(StorageTypeDetails wMS_StorageType)
        {
            return wMS_StorageType != null ? new StorageType(
                wMS_StorageType.StorageTypeID,
                wMS_StorageType.StorageTypeProperty,
                wMS_StorageType.UpdatedBy,
                wMS_StorageType.UpdatedDate) : null;
        }

        /// <summary>
        /// Returns a list of StorageType objects filled with the data taken from the input list of StorageTypeDetails
        /// </summary>
        internal static ListStorageType GetStorageTypeListFromStorageTypeDetailsList(StorageTypeDetails.ListStorageTypeDetails recordset)
        {
            ListStorageType list_wMS_StorageType = new ListStorageType();
            recordset.ForEach(delegate(StorageTypeDetails record)
            {
                list_wMS_StorageType.Add(StorageType.GetStorageTypeFromStorageTypeDetails(record));
            });
            return list_wMS_StorageType;
        }
        #endregion
    }
}