//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Thursday November 13, 2008  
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
    public partial class WarehouseType : BaseWMS
    {
        #region ListWarehouseType custom collection
        public partial class ListWarehouseType : List<WarehouseType>
        {
            public ListWarehouseType () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<WarehouseType> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public WarehouseType() 
        {
            this.WarehouseSuppliments = new BLL.WMS.WarehouseSuppliment.ListWarehouseSuppliment();
        }

        public WarehouseType(int warehouseTypeID, string warehouseType, string description)
        {
            this.WarehouseTypeID = warehouseTypeID;
            this.WarehouseTypeProperty = warehouseType;
            this.Description = description;
        }

        public WarehouseType Clone() 
        { 
            WarehouseType newWarehouseType = new WarehouseType(
                this.WarehouseTypeID,
                this.WarehouseTypeProperty,
                this.Description);
            newWarehouseType.WarehouseSuppliments = this.WarehouseSuppliments;
            return newWarehouseType;
        }
        #endregion

        #region properties
        private int _warehouseTypeID;
        public int WarehouseTypeID
        {
            get 
            { 
                return _warehouseTypeID;
            }
            set 
            { 
                _warehouseTypeID = value; 
            }
        }

        private string _warehouseType;
        public string WarehouseTypeProperty
        {
            get 
            { 
                return _warehouseType;
            }
            set 
            { 
                if (value != null && value.Length > 60)
                    throw new ArgumentOutOfRangeException("Invalid value for WarehouseTypeProperty", value, value.ToString());
                _warehouseType = value; 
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

        public string DefaultLookUpText
        {
            get { return this.WarehouseTypeProperty; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        public BLL.WMS.WarehouseSuppliment.ListWarehouseSuppliment WarehouseSuppliments { get; set; }
        #endregion

        #region parent objects

        private WarehouseType _warehousetypeWarehouseTypeID = null;
        [XmlIgnore]
        public WarehouseType WarehouseTypeByWarehouseTypeID
        {
            get {
                if (_warehousetypeWarehouseTypeID == null )
                    _warehousetypeWarehouseTypeID = WarehouseType.GetWarehouseTypeByID((int)this.WarehouseTypeID);
                return _warehousetypeWarehouseTypeID;
            }
        }

        private BLL.WMS.WarehouseType.ListWarehouseType _warehousetypesWarehouseTypeID = null;
        [XmlIgnore]
        public BLL.WMS.WarehouseType.ListWarehouseType WarehouseTypesByWarehouseTypeID
        {
            get
            {
                if (_warehousetypesWarehouseTypeID == null)
                    _warehousetypesWarehouseTypeID = BLL.WMS.WarehouseType.GetWarehouseTypesWarehouseTypeID((int)this.WarehouseTypeID);
                return _warehousetypesWarehouseTypeID;
            }
        }
        #endregion

        #region child collections

        private BLL.WMS.WarehouseSuppliment.ListWarehouseSuppliment _warehousesupplimentsWarehouseTypeID = null;
        [XmlIgnore]
        public BLL.WMS.WarehouseSuppliment.ListWarehouseSuppliment WarehouseSupplimentsByWarehouseTypeID
        {
            get
            {
                if (_warehousesupplimentsWarehouseTypeID == null)
                    _warehousesupplimentsWarehouseTypeID = BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentsWarehouseTypeID(this.WarehouseTypeID);
                return _warehousesupplimentsWarehouseTypeID;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all WarehouseType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWarehouseType GetWarehouseTypes()
        {
            return WarehouseType.GetWarehouseTypes("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all WarehouseType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWarehouseType GetWarehouseTypes(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWarehouseType list_WarehouseType = null;
            string key = "WMS_WarehouseType_GetWarehouseType_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WarehouseType = (ListWarehouseType)data;
            }
            else
            {
                list_WarehouseType = WarehouseType.GetWarehouseTypeListFromWarehouseTypeDetailsList(SiteProvider.WMS.GetWarehouseTypes(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WarehouseType);
            }
            return list_WarehouseType;
        }

        /// <summary>
        /// Returns the total number of WarehouseType
        /// </summary>
        public static int GetWarehouseTypesCount()
        {
            int WarehouseTypeCount = 0;
            string key = "WMS_WarehouseType_GetWarehouseTypesCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WarehouseTypeCount = (int)data;
            }
            else
            {
                WarehouseTypeCount = SiteProvider.WMS.GetWarehouseTypesCount();
                BaseWMS.CacheData(key, WarehouseTypeCount);
            }
            return WarehouseTypeCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all WarehouseType by WarehouseTypeID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListWarehouseType GetWarehouseTypesWarehouseTypeID(int warehouseTypeID)
        {
            return WarehouseType.GetWarehouseTypesWarehouseTypeID(warehouseTypeID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListWarehouseType GetWarehouseTypesWarehouseTypeID(int warehouseTypeID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListWarehouseType list_WMS_WarehouseType = null;

            string key = "WMS_WarehouseTypeGetWarehouseTypesWarehouseTypeIDWarehouseTypeID_" + warehouseTypeID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_WarehouseType = (ListWarehouseType)data;
            }
            else
            {
                list_WMS_WarehouseType = WarehouseType.GetWarehouseTypeListFromWarehouseTypeDetailsList(SiteProvider.WMS.GetWarehouseTypesWarehouseTypeID(warehouseTypeID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_WarehouseType);
            }
            return list_WMS_WarehouseType;
        }

        /// <summary>
        /// Returns the total number of WarehouseType
        /// </summary>
        public static int GetWarehouseTypesWarehouseTypeIDCount(int warehouseTypeID)
        {
            int WarehouseTypeCount = 0;
            string key = "WMS_WarehouseTypeGetWarehouseTypesWarehouseTypeIDWarehouseTypeID_" + warehouseTypeID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                WarehouseTypeCount = (int)data;
            }
            else
            {
                WarehouseTypeCount = SiteProvider.WMS.GetWarehouseTypesWarehouseTypeIDCount(warehouseTypeID);
                BaseWMS.CacheData(key, WarehouseTypeCount);
            }
            return WarehouseTypeCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of WarehouseType filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static WarehouseType GetWarehouseTypeByID(int warehouseTypeID)
        {
            WarehouseType wMS_WarehouseTypeByID = null;
            string key = "WMS_WarehouseType_GetWarehouseTypeByID_" + warehouseTypeID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_WarehouseTypeByID = (WarehouseType)data;
            }
            else
            {
                wMS_WarehouseTypeByID = WarehouseType.GetWarehouseTypeFromWarehouseTypeDetails(SiteProvider.WMS.GetWarehouseTypeByID(warehouseTypeID));
                BaseWMS.CacheData(key, wMS_WarehouseTypeByID);
            }
            return wMS_WarehouseTypeByID;
        }

        /// <summary>
        /// Insert a WarehouseType and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertWarehouseType(WarehouseType warehousetype)
        {
            int warehousetypeid = 0;
            ///// using (TransactionScope scope = new TransactionScope())
            ///// {
            // insert the master WarehouseType
            /* 
               we plug the warehousetypeid variable into 
               any child instance where WarehouseTypeID is required
            */
            try
            {
                TransManager.BeginTransaction();

                warehousetypeid = SiteProvider.WMS.InsertWarehouseType(new WarehouseTypeDetails(
                0,
                warehousetype.WarehouseTypeProperty,
                warehousetype.Description));

                // insert the child WarehouseSuppliment
                foreach (BLL.WMS.WarehouseSuppliment item in warehousetype.WarehouseSuppliments)
                {
                    WarehouseSupplimentDetails warehousesuppliment = new WarehouseSupplimentDetails(
                        item.WarehouseSupplID,
                        item.WarehouseID,
                        item.ContactNo1,
                        item.ContactNo2,
                        item.Fax,
                        item.Email,
                        item.Address,
                        item.PersonIncharge,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.Memo1,
                        item.Memo2,
                        item.Memo3,
                        warehousetypeid);
                    SiteProvider.WMS.InsertWarehouseSuppliment(warehousesuppliment);
                }

                TransManager.CommitTransaction();

                BizObject.PurgeCacheItems("WMS_WarehouseSuppliment");
                BizObject.PurgeCacheItems("WMS_WarehouseType");
            }
            catch
            {
                TransManager.RoleBackTransaction();
            }
            /////   scope.Complete();
            /////}
            return warehousetypeid;
        }

        /// <summary>
        /// Insert a WarehouseType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertWarehouseType(int warehouseTypeID, string warehouseTypeProperty, string description)
        {
            int ret = SiteProvider.WMS.InsertWarehouseType(new WarehouseTypeDetails(
                warehouseTypeID,
                warehouseTypeProperty,
                description));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Warehouse_Type),
                    Globals.LoggedinUserID(), "Warehouse Type", Actions.Add.ToString(),
                    "Warehouse type# " + ret.ToString() + " has been Added.");
            }

            BizObject.PurgeCacheItems("WMS_WarehouseType");
            return ret;
        }

        /// <summary>
        /// Update a WarehouseType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateWarehouseType(int warehouseTypeID, string warehouseTypeProperty, string description)
        {
            return WarehouseType.UpdateWarehouseType(new WarehouseType(
                warehouseTypeID,
                warehouseTypeProperty,
                description));
        }

        /// <summary>
        /// Update a WarehouseType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateWarehouseType(WarehouseType wMS_WarehouseType)
        {
            bool ret = SiteProvider.WMS.UpdateWarehouseType(new WarehouseTypeDetails(
                wMS_WarehouseType.WarehouseTypeID,
                wMS_WarehouseType.WarehouseTypeProperty,
                wMS_WarehouseType.Description));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Warehouse_Type),
                    Globals.LoggedinUserID(), "Warehouse Type", Actions.Update.ToString(),
                    "Warehouse type# " + wMS_WarehouseType.WarehouseTypeID.ToString() + " has been Updated.");
            }

            BizObject.PurgeCacheItems("WMS_WarehouseType");
            return ret;
        }


        /// <summary>
        /// Delete a WarehouseType
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteWarehouseType(int warehouseTypeID)
        {
            bool ret = SiteProvider.WMS.DeleteWarehouseType(warehouseTypeID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Warehouse_Type),
                    Globals.LoggedinUserID(), "Warehouse Type", Actions.Delete.ToString(),
                    "Warehouse type# " + warehouseTypeID.ToString() + " has been Deleted.");
            }

            BizObject.PurgeCacheItems("WMS_WarehouseType");
            return ret;
        }

        /// <summary>
        /// Returns a WarehouseType object filled with the data taken from the input WarehouseTypeDetails
        /// </summary>
        private static WarehouseType GetWarehouseTypeFromWarehouseTypeDetails(WarehouseTypeDetails wMS_WarehouseType)
        {
            return wMS_WarehouseType != null ? new WarehouseType(
                wMS_WarehouseType.WarehouseTypeID,
                wMS_WarehouseType.WarehouseTypeProperty,
                wMS_WarehouseType.Description) : null;
        }

        /// <summary>
        /// Returns a list of WarehouseType objects filled with the data taken from the input list of WarehouseTypeDetails
        /// </summary>
        internal static ListWarehouseType GetWarehouseTypeListFromWarehouseTypeDetailsList(WarehouseTypeDetails.ListWarehouseTypeDetails recordset)
        {
            ListWarehouseType list_wMS_WarehouseType = new ListWarehouseType();
            recordset.ForEach(delegate(WarehouseTypeDetails record)
            {
                list_wMS_WarehouseType.Add(WarehouseType.GetWarehouseTypeFromWarehouseTypeDetails(record));
            });
            return list_wMS_WarehouseType;
        }
        #endregion
    }
}