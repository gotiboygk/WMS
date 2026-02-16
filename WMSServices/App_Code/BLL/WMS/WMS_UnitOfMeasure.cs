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
    public partial class UnitOfMeasure : BaseWMS
    {
        #region ListUnitOfMeasure custom collection
        public partial class ListUnitOfMeasure : List<UnitOfMeasure>
        {
            public ListUnitOfMeasure () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<UnitOfMeasure> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public UnitOfMeasure() 
        {
            this.BOMs = new BLL.WMS.BOM.ListBOM();
            this.Inventories = new BLL.WMS.Inventory.ListInventory();
            this.Locations = new BLL.WMS.Location.ListLocation();
            this.OrderLines = new BLL.WMS.OrderLine.ListOrderLine();
            this.ProductSuppliments = new BLL.WMS.ProductSuppliment.ListProductSuppliment();
        }

        public UnitOfMeasure(int uOMID, string uOM, int? updatedBy, DateTime? updatedDate, string description)
        {
            this.UOMID = uOMID;
            this.UOM = uOM;
            this.UpdatedBy = updatedBy;
            this.UpdatedDate = updatedDate;
            this.Description = description;
        }

        public UnitOfMeasure Clone() 
        { 
            UnitOfMeasure newUnitOfMeasure = new UnitOfMeasure(
                this.UOMID,
                this.UOM,
                this.UpdatedBy,
                this.UpdatedDate,
                this.Description);
            newUnitOfMeasure.BOMs = this.BOMs;
            newUnitOfMeasure.Inventories = this.Inventories;
            newUnitOfMeasure.Locations = this.Locations;
            newUnitOfMeasure.OrderLines = this.OrderLines;
            newUnitOfMeasure.ProductSuppliments = this.ProductSuppliments;
            return newUnitOfMeasure;
        }
        #endregion

        #region properties
        private int _uOMID;
        public int UOMID
        {
            get 
            { 
                return _uOMID;
            }
            set 
            { 
                _uOMID = value; 
            }
        }

        private string _uOM;
        public string UOM
        {
            get 
            { 
                return _uOM;
            }
            set 
            { 
                if (value != null && value.Length > 30)
                    throw new ArgumentOutOfRangeException("Invalid value for UOM", value, value.ToString());
                _uOM = value; 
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


        private string _description;
        public string Description
        {
            get { return _description; }
            set
            {
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Description", value, value.ToString());
                _description = value;
            }
        }

        public string DefaultLookUpText
        {
            get { return this.UOM; }
            set {  }
        }
        #endregion     
        
        #region child property collections
        [XmlIgnore]
        public BLL.WMS.BOM.ListBOM BOMs { get; set; }
        [XmlIgnore]
        public BLL.WMS.Inventory.ListInventory Inventories { get; set; }
        [XmlIgnore]
        public BLL.WMS.Location.ListLocation Locations { get; set; }
        [XmlIgnore]
        public BLL.WMS.OrderLine.ListOrderLine OrderLines { get; set; }
        [XmlIgnore]
        public BLL.WMS.ProductSuppliment.ListProductSuppliment ProductSuppliments { get; set; }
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

        //private BLL.WMS.BOM.ListBOM _bomsUOM = null;
        //public BLL.WMS.BOM.ListBOM BOMsByUOM
        //{
        //    get
        //    {
        //        if (_bomsUOM == null)
        //            _bomsUOM = BLL.WMS.BOM.GetBOMsUOM(this.UOMID);
        //        return _bomsUOM;
        //    }
        //}

        private BLL.WMS.Inventory.ListInventory _inventoriesUOM = null;
        [XmlIgnore]
        public BLL.WMS.Inventory.ListInventory InventoriesByUOM
        {
            get
            {
                if (_inventoriesUOM == null)
                    _inventoriesUOM = BLL.WMS.Inventory.GetInventoriesUOM(this.UOMID);
                return _inventoriesUOM;
            }
        }

        private BLL.WMS.Location.ListLocation _locationsUnits = null;
        [XmlIgnore]
        public BLL.WMS.Location.ListLocation LocationsByUnits
        {
            get
            {
                if (_locationsUnits == null)
                    _locationsUnits = BLL.WMS.Location.GetLocationsUnits(this.UOMID);
                return _locationsUnits;
            }
        }

        private BLL.WMS.OrderLine.ListOrderLine _orderlinesSUOM = null;
        [XmlIgnore]
        public BLL.WMS.OrderLine.ListOrderLine OrderLinesBySUOM
        {
            get
            {
                if (_orderlinesSUOM == null)
                    _orderlinesSUOM = BLL.WMS.OrderLine.GetOrderLinesSUOM(this.UOMID);
                return _orderlinesSUOM;
            }
        }

        private BLL.WMS.ProductSuppliment.ListProductSuppliment _productsupplimentsSUOM1 = null;
        [XmlIgnore]
        public BLL.WMS.ProductSuppliment.ListProductSuppliment ProductSupplimentsBySUOM1
        {
            get
            {
                if (_productsupplimentsSUOM1 == null)
                    _productsupplimentsSUOM1 = BLL.WMS.ProductSuppliment.GetProductSupplimentsSUOM1(this.UOMID);
                return _productsupplimentsSUOM1;
            }
        }

        private BLL.WMS.ProductSuppliment.ListProductSuppliment _productsupplimentsSUOM2 = null;
        [XmlIgnore]
        public BLL.WMS.ProductSuppliment.ListProductSuppliment ProductSupplimentsBySUOM2
        {
            get
            {
                if (_productsupplimentsSUOM2 == null)
                    _productsupplimentsSUOM2 = BLL.WMS.ProductSuppliment.GetProductSupplimentsSUOM2(this.UOMID);
                return _productsupplimentsSUOM2;
            }
        }

        private BLL.WMS.ProductSuppliment.ListProductSuppliment _productsupplimentsSUOM3 = null;
        [XmlIgnore]
        public BLL.WMS.ProductSuppliment.ListProductSuppliment ProductSupplimentsBySUOM3
        {
            get
            {
                if (_productsupplimentsSUOM3 == null)
                    _productsupplimentsSUOM3 = BLL.WMS.ProductSuppliment.GetProductSupplimentsSUOM3(this.UOMID);
                return _productsupplimentsSUOM3;
            }
        }

        private BLL.WMS.ProductSuppliment.ListProductSuppliment _productsupplimentsUOM = null;
        [XmlIgnore]
        public BLL.WMS.ProductSuppliment.ListProductSuppliment ProductSupplimentsByUOM
        {
            get
            {
                if (_productsupplimentsUOM == null)
                    _productsupplimentsUOM = BLL.WMS.ProductSuppliment.GetProductSupplimentsUOM(this.UOMID);
                return _productsupplimentsUOM;
            }
        }
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all UnitOfMeasure
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListUnitOfMeasure GetUnitOfMeasures()
        {
            return UnitOfMeasure.GetUnitOfMeasures("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all UnitOfMeasure
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListUnitOfMeasure GetUnitOfMeasures(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListUnitOfMeasure list_UnitOfMeasure = null;
            string key = "WMS_UnitOfMeasure_GetUnitOfMeasure_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_UnitOfMeasure = (ListUnitOfMeasure)data;
            }
            else
            {
                list_UnitOfMeasure = UnitOfMeasure.GetUnitOfMeasureListFromUnitOfMeasureDetailsList(SiteProvider.WMS.GetUnitOfMeasures(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_UnitOfMeasure);
            }
            return list_UnitOfMeasure;
        }


        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static string GetSAPUOMByID(int uOMID)
        {

            return SiteProvider.WMS.GetSAPUOMByID(uOMID);
        }
        /// <summary>
        /// Returns the total number of UnitOfMeasure
        /// </summary>
        public static int GetUnitOfMeasuresCount()
        {
            int UnitOfMeasureCount = 0;
            string key = "WMS_UnitOfMeasure_GetUnitOfMeasuresCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                UnitOfMeasureCount = (int)data;
            }
            else
            {
                UnitOfMeasureCount = SiteProvider.WMS.GetUnitOfMeasuresCount();
                BaseWMS.CacheData(key, UnitOfMeasureCount);
            }
            return UnitOfMeasureCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all UnitOfMeasure by UpdatedBy
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListUnitOfMeasure GetUnitOfMeasuresUpdatedBy(int userID)
        {
            return UnitOfMeasure.GetUnitOfMeasuresUpdatedBy(userID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListUnitOfMeasure GetUnitOfMeasuresUpdatedBy(int userID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListUnitOfMeasure list_WMS_UnitOfMeasure = null;

            string key = "WMS_UnitOfMeasureGetUnitOfMeasuresUpdatedByUserID_" + userID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_UnitOfMeasure = (ListUnitOfMeasure)data;
            }
            else
            {
                list_WMS_UnitOfMeasure = UnitOfMeasure.GetUnitOfMeasureListFromUnitOfMeasureDetailsList(SiteProvider.WMS.GetUnitOfMeasuresUpdatedBy(userID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_UnitOfMeasure);
            }
            return list_WMS_UnitOfMeasure;
        }

        /// <summary>
        /// Returns the total number of UnitOfMeasure
        /// </summary>
        public static int GetUnitOfMeasuresUpdatedByCount(int userID)
        {
            int UnitOfMeasureCount = 0;
            string key = "WMS_UnitOfMeasureGetUnitOfMeasuresUpdatedByUserID_" + userID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                UnitOfMeasureCount = (int)data;
            }
            else
            {
                UnitOfMeasureCount = SiteProvider.WMS.GetUnitOfMeasuresUpdatedByCount(userID);
                BaseWMS.CacheData(key, UnitOfMeasureCount);
            }
            return UnitOfMeasureCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of UnitOfMeasure filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static UnitOfMeasure GetUnitOfMeasureByID(int uOMID)
        {
            UnitOfMeasure wMS_UnitOfMeasureByID = null;
            string key = "WMS_UnitOfMeasure_GetUnitOfMeasureByID_" + uOMID.ToString();

            object data = BizObject.Cache[key];
            if (data != null)
            {
                wMS_UnitOfMeasureByID = (UnitOfMeasure)data;
            }
            else
            {
                wMS_UnitOfMeasureByID = UnitOfMeasure.GetUnitOfMeasureFromUnitOfMeasureDetails(SiteProvider.WMS.GetUnitOfMeasureByID(uOMID));
                BaseWMS.CacheData(key, wMS_UnitOfMeasureByID);
            }
            return wMS_UnitOfMeasureByID;
        }

        /// <summary>
        /// Insert a UnitOfMeasure and all child objects 
        /// (this can be considered a prototype as it's use will be fairly minimal for most objects)
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, false)]
        public static int InsertUnitOfMeasure(UnitOfMeasure unitofmeasure)
        {
            int uomid = 0;
            /////using (TransactionScope scope = new TransactionScope())
            /////{
            // insert the master UnitOfMeasure
            /* 
               we plug the uomid variable into 
               any child instance where UOMID is required
            */
            try
            {
                TransManager.BeginTransaction();

                uomid = SiteProvider.WMS.InsertUnitOfMeasure(new UnitOfMeasureDetails(
                0,
                unitofmeasure.UOM,
                unitofmeasure.UpdatedBy,
                unitofmeasure.UpdatedDate,
                unitofmeasure.Description));



                // insert the child Inventory
                foreach (BLL.WMS.Inventory item in unitofmeasure.Inventories)
                {
                    InventoryDetails inventory = new InventoryDetails(
                        item.LMID,
                        item.ProductSupplimentID,
                        item.Quantity,
                        item.ReservedQuantity,
                        item.UOM,
                        item.BatchNo,
                        item.LocationID,
                        item.StockTypeID,
                        item.SubStockTypeID,
                        item.PutawayDate,
                        item.Status,
                        item.WarehouseSupplimentID,
                        item.UpdatedBy,
                        item.Updatedate,
                        item.OrderLineID,
                        item.AuditID,
                        item.LotNo,
                        item.ExpiryDate);
                    SiteProvider.WMS.InsertInventory(inventory);
                }

                // insert the child Location
                foreach (BLL.WMS.Location item in unitofmeasure.Locations)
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
                        item.StorageTypeID,
                        item.UpdatedBy,
                        item.UpdatedDate);
                    SiteProvider.WMS.InsertLocation(location);
                }

                // insert the child OrderLine
                foreach (BLL.WMS.OrderLine item in unitofmeasure.OrderLines)
                {
                    OrderLineDetails orderline = new OrderLineDetails(
                        item.OrderLineID,
                        item.OrderHeaderID,
                        item.ProductSupplimentID,
                        item.SubProductSupplimentID,
                        item.Quantity,
                        item.SubQuantity,
                        item.PutAwayQuantity,
                        item.SUOM,
                        item.BatchNo,
                        item.LineInfo,
                        item.Status,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.ParentID,
                        item.Remarks,
                        item.ShipNo,
                        item.QCQty,
                        item.LotNo,
                        item.Description,
                        item.LMID,
                        item.LMID1, item.PONo, item.ItemNoOfPO, item.IsDelete, item.ItemCat, item.AccCategory, item.StorageLoc, item.SerialNum,
                        item.IsChgProd,
                        item.IsCusKit);
                    SiteProvider.WMS.InsertOrderLine(orderline);
                }

                // insert the child ProductSuppliment
                foreach (BLL.WMS.ProductSuppliment item in unitofmeasure.ProductSuppliments)
                {
                    ProductSupplimentDetails productsuppliment = new ProductSupplimentDetails(
                        item.ProductSupplimentID,
                        item.ProductID,
                        item.ProductDesc,
                        item.CategoryID,
                        item.ProductTypeID,
                        item.ClassID,
                        item.ProductImage,
                        item.UOM,
                        item.Height,
                        item.Width,
                        item.Length,
                        item.Height1,
                        item.Width1,
                        item.Length1,
                        item.Height2,
                        item.Width2,
                        item.Length2,
                        item.Height3,
                        item.Width3,
                        item.Length3,
                        item.SUOM1,
                        item.SUOM2,
                        item.SUOM3,
                        item.Factor1,
                        item.Factor2,
                        item.Factor3,
                        item.GrossWeight,
                        item.GrossWeight1,
                        item.GrossWeight2,
                        item.GrossWeight3,
                        item.Price,
                        item.MovementType,
                        item.Attachment1,
                        item.Attachment2,
                        item.CountryOfOrigin,
                        item.Barcode,
                        item.Tariff,
                        item.Price1,
                        item.Price2,
                        item.Price3,
                        item.Price4,
                        item.Price5,
                        item.BufferLevel,
                        item.ChelanNo,
                        item.Status,
                        item.UpdatedBy,
                        item.UpdatedDate,
                        item.CycleCountDays,
                        item.LastCountDate);
                    SiteProvider.WMS.InsertProductSuppliment(productsuppliment);
                }

                TransManager.CommitTransaction();

                BizObject.PurgeCacheItems("WMS_BOM");
                BizObject.PurgeCacheItems("WMS_Inventory");
                BizObject.PurgeCacheItems("WMS_Location");
                BizObject.PurgeCacheItems("WMS_OrderLine");
                BizObject.PurgeCacheItems("WMS_ProductSuppliment");
                BizObject.PurgeCacheItems("WMS_ProductSuppliment");
                BizObject.PurgeCacheItems("WMS_ProductSuppliment");
                BizObject.PurgeCacheItems("WMS_ProductSuppliment");

                BizObject.PurgeCacheItems("WMS_UnitOfMeasure");

            }
            catch
            {
                TransManager.RoleBackTransaction();
            }

            /////  scope.Complete();
            ///// }
            return uomid;
        }

        /// <summary>
        /// Insert a UnitOfMeasure
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertUnitOfMeasure(string uOM, int? updatedBy, DateTime? updatedDate, string description)
        {
            int ret = SiteProvider.WMS.InsertUnitOfMeasure(new UnitOfMeasureDetails(
                0,
                uOM,
                updatedBy,
                updatedDate,
                description));

            BizObject.PurgeCacheItems("WMS_UnitOfMeasure");
            return ret;
        }

        /// <summary>
        /// Update a UnitOfMeasure
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateUnitOfMeasure(int uOMID, string uOM, int? updatedBy, DateTime? updatedDate, string description)
        {
            bool ret = UnitOfMeasure.UpdateUnitOfMeasure(new UnitOfMeasure(
                uOMID,
                uOM,
                updatedBy,
                updatedDate,
                description));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Units_of_Measurements),
                    updatedBy, "Unit Of Measure", Actions.Add.ToString(),
                    "Unit Of Measure: " + uOM + " has been Added.");
            }

            return ret;
        }

        /// <summary>
        /// Update a UnitOfMeasure
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateUnitOfMeasure(UnitOfMeasure wMS_UnitOfMeasure)
        {
            bool ret = SiteProvider.WMS.UpdateUnitOfMeasure(new UnitOfMeasureDetails(
                wMS_UnitOfMeasure.UOMID,
                wMS_UnitOfMeasure.UOM,
                wMS_UnitOfMeasure.UpdatedBy,
                wMS_UnitOfMeasure.UpdatedDate,
                wMS_UnitOfMeasure.Description));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Units_of_Measurements),
                    wMS_UnitOfMeasure.UpdatedBy, "Unit Of Measure", Actions.Update.ToString(),
                    "Unit Of Measure: " + wMS_UnitOfMeasure.UOM + " has been Updated.");
            }

            BizObject.PurgeCacheItems("WMS_UnitOfMeasure");
            return ret;
        }


        /// <summary>
        /// Delete a UnitOfMeasure
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteUnitOfMeasure(int uOMID)
        {
            bool ret = SiteProvider.WMS.DeleteUnitOfMeasure(uOMID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Units_of_Measurements),
                    Globals.LoggedinUserID(), "Unit Of Measure", Actions.Delete.ToString(),
                   String.Format("UOM# " + uOMID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            }

            BizObject.PurgeCacheItems("WMS_UnitOfMeasure");
            return ret;
        }

        /// <summary>
        /// Returns a UnitOfMeasure object filled with the data taken from the input UnitOfMeasureDetails
        /// </summary>
        private static UnitOfMeasure GetUnitOfMeasureFromUnitOfMeasureDetails(UnitOfMeasureDetails wMS_UnitOfMeasure)
        {
            return wMS_UnitOfMeasure != null ? new UnitOfMeasure(
                wMS_UnitOfMeasure.UOMID,
                wMS_UnitOfMeasure.UOM,
                wMS_UnitOfMeasure.UpdatedBy,
                wMS_UnitOfMeasure.UpdatedDate,
                wMS_UnitOfMeasure.Description) : null;
        }

        /// <summary>
        /// Returns a list of UnitOfMeasure objects filled with the data taken from the input list of UnitOfMeasureDetails
        /// </summary>
        internal static ListUnitOfMeasure GetUnitOfMeasureListFromUnitOfMeasureDetailsList(UnitOfMeasureDetails.ListUnitOfMeasureDetails recordset)
        {
            ListUnitOfMeasure list_wMS_UnitOfMeasure = new ListUnitOfMeasure();
            recordset.ForEach(delegate(UnitOfMeasureDetails record)
            {
                list_wMS_UnitOfMeasure.Add(UnitOfMeasure.GetUnitOfMeasureFromUnitOfMeasureDetails(record));
            });
            return list_wMS_UnitOfMeasure;
        }
        #endregion
    }
}