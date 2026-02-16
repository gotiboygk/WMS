//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Wednesday October 29, 2008  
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
using System.Web;

namespace QI.BLL.WMS
{
    [Serializable]
    public partial class BOM : BaseWMS
    {
        #region ListBOM custom collection
        public partial class ListBOM : List<BOM>
        {
            public ListBOM () { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<BOM> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion
    
        #region constructors
        public BOM() 
        {
        }

        public BOM(Int64 productID, Int64? assemblyID, int qty, int rootQty, int level, string path, DateTime? updatedDate)
        {
            this.ProductID = productID;
            this.AssemblyID = assemblyID;
            this.Qty = qty;
            this.RootQty = rootQty;
            this.Level = level;
            this.Path = path;
            this.UpdatedDate = updatedDate;
        }

        public BOM Clone() 
        { 
            BOM newBOM = new BOM(
                this.ProductID,
                this.AssemblyID,
                this.Qty,
                this.RootQty,
                this.Level,
                this.Path,
                this.UpdatedDate);
            return newBOM;
        }
        #endregion

        #region properties
        private Int64 _productID;
        public Int64 ProductID
        {
            get 
            { 
                return _productID;
            }
            set 
            { 
                _productID = value; 
            }
        }

        private Int64? _assemblyID;
        public Int64? AssemblyID
        {
            get 
            { 
                return _assemblyID;
            }
            set 
            { 
                _assemblyID = value; 
            }
        }

        private int _qty;
        public int Qty
        {
            get 
            { 
                return _qty;
            }
            set 
            { 
                _qty = value; 
            }
        }

        private int _rootqty;
        public int RootQty
        {
            get { return _rootqty; }
            set { _rootqty = value; }
        }

        private int _level;
        public int Level
        {
            get 
            { 
                return _level;
            }
            set 
            { 
                _level = value; 
            }
        }

        private string _path;
        public string Path
        {
            get 
            { 
                return _path;
            }
            set 
            { 
                if (value != null && value.Length > 2147483647)
                    throw new ArgumentOutOfRangeException("Invalid value for Path", value, value.ToString());
                _path = value; 
            }
        }


        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get { return _updatedDate; }
            set { _updatedDate = value; }
        }


        #region Temp Collection 

        //private BOM.ListBOM _bomlist = null;
        ///// <summary>
        /////  Nothing fetch from Database, ita a temparary Property for Presentation Purpose.
        ///// </summary>
        //public BOM.ListBOM ChildBOM
        //{
        //    get 
        //    {
        //        if (_bomlist == null)
        //            _bomlist = new ListBOM();

        //        return _bomlist;
        //    }
        //    set
        //    {
        //        _bomlist = value;
        //    }
        //}

        #endregion

        public string DefaultLookUpText
        {
            get { return this.ProductSupplimentByProductID.DefaultLookUpText; }
            set {  }
        }
        
        #endregion     
        
        #region child property collections
        #endregion

        #region parent objects

        private ProductSuppliment _productsupplimentAssemblyID = null;       
        public ProductSuppliment ProductSupplimentByAssemblyID
        {
            get {
                if (_productsupplimentAssemblyID == null && this.AssemblyID != null)
                    _productsupplimentAssemblyID = ProductSuppliment.GetProductSupplimentByID((Int64)this.AssemblyID);
                return _productsupplimentAssemblyID;
            }
            set {}
        }

        private ProductSuppliment _productsupplimentProductID = null;        
        public ProductSuppliment ProductSupplimentByProductID
        {
            get {
                if (_productsupplimentProductID == null)
                    _productsupplimentProductID = ProductSuppliment.GetProductSupplimentByID((Int64)this.ProductID);
                return _productsupplimentProductID;
            }
            set { }
        }
        #endregion

        #region child collections
        #endregion

        #region static methods

        /// <summary>
        /// Returns a collection with all BOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListBOM GetBOMs()
        {
            return BOM.GetBOMs("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all BOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListBOM GetBOMs(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListBOM list_BOM = null;
            string key = "WMS_BOM_GetBOM_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_BOM = (ListBOM)data;
            }
            else
            {
                list_BOM = BOM.GetBOMListFromBOMDetailsList(SiteProvider.WMS.GetBOMs(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_BOM);
            }
            return list_BOM;
        }

        /// <summary>
        /// Returns the total number of BOM
        /// </summary>
        public static int GetBOMsCount()
        {
            int BOMCount = 0;
            string key = "WMS_BOM_GetBOMsCount";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                BOMCount = (int)data;
            }
            else
            {
                BOMCount = SiteProvider.WMS.GetBOMsCount();
                BaseWMS.CacheData(key, BOMCount);
            }
            return BOMCount;
        }



        /// <summary>
        /// Returns a collection with all BOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListBOM GetBOMs(Int64 ProductID)
        {
            return BOM.GetBOMs(ProductID, "", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all BOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListBOM GetBOMs(Int64 ProductID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListBOM list_BOM = null;
            string key = "WMS_BOM_GetBOM_" + ProductID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_BOM = (ListBOM)data;
            }
            else
            {
                list_BOM = BOM.GetBOMListFromBOMDetailsList(SiteProvider.WMS.GetBOMs(ProductID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_BOM);
            }
            return list_BOM;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static string[] GetCheckBOMByID(Int64 productID, Int64 AssemblyID)
        {
            string[] wMS_CheckBOMByID = null;
            string key = "WMS_BOM_GetCheckBOMByID_" + productID.ToString() + "_" + AssemblyID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_CheckBOMByID = (string[])data;
            }
            else
            {
                wMS_CheckBOMByID = SiteProvider.WMS.GetCheckBOMByID(productID, AssemblyID);
                BaseWMS.CacheData(key, wMS_CheckBOMByID);
            }
            return wMS_CheckBOMByID;
        }
        /// <summary>
        /// Returns the total number of BOM
        /// </summary>
        public static int GetBOMsCount(Int64 ProductID)
        {
            int BOMCount = 0;
            string key = "WMS_BOM_GetBOMsCount_" + ProductID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                BOMCount = (int)data;
            }
            else
            {
                BOMCount = SiteProvider.WMS.GetBOMsCount(ProductID);
                BaseWMS.CacheData(key, BOMCount);
            }
            return BOMCount;
        }


        #region many to many methods
        #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all BOM by AssemblyID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListBOM GetBOMsAssemblyID(Int64 productSupplimentID)
        {
            return BOM.GetBOMsAssemblyID(productSupplimentID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListBOM GetBOMsAssemblyID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListBOM list_WMS_BOM = null;

            string key = "WMS_BOMGetBOMsAssemblyIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_BOM = (ListBOM)data;
            }
            else
            {
                list_WMS_BOM = BOM.GetBOMListFromBOMDetailsList(SiteProvider.WMS.GetBOMsAssemblyID(productSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_BOM);
            }
            return list_WMS_BOM;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListBOM GetBOMsAssemblyIDLevel1(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListBOM list_WMS_BOM = null;

            string key = "WMS_BOMGetBOMsAssemblyIDLevel1ProductSupplimentID_" + productSupplimentID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_BOM = (ListBOM)data;
            }
            else
            {
                list_WMS_BOM = BOM.GetBOMListFromBOMDetailsList(SiteProvider.WMS.GetBOMsAssemblyIDLevel1(productSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_BOM);
            }
            return list_WMS_BOM;
        }

        /// <summary>
        /// Returns the total number of BOM
        /// </summary>
        public static int GetBOMsAssemblyIDCount(Int64 productSupplimentID)
        {
            int BOMCount = 0;
            string key = "WMS_BOMGetBOMsAssemblyIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                BOMCount = (int)data;
            }
            else
            {
                BOMCount = SiteProvider.WMS.GetBOMsAssemblyIDCount(productSupplimentID);
                BaseWMS.CacheData(key, BOMCount);
            }
            return BOMCount;
        }


        /// <summary>
        /// Returns Max Available Level in BOM
        /// </summary>
        public static int GetMaxBOMLevelByAssemblyID(Int64 productSupplimentID)
        {
            int BOMCount = 0;
            string key = "WMS_BOMGetMaxBOMLevelByAssemblyID_" + productSupplimentID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                BOMCount = (int)data;
            }
            else
            {
                BOMCount = SiteProvider.WMS.GetMaxBOMLevelByAssemblyID(productSupplimentID);
                BaseWMS.CacheData(key, BOMCount);
            }
            return BOMCount;
        }

        /// <summary>
        ///  Returns a collection with all BOM by ProductID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListBOM GetBOMsProductID(Int64 productSupplimentID)
        {
            return BOM.GetBOMsProductID(productSupplimentID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListBOM GetBOMsProductID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListBOM list_WMS_BOM = null;

            string key = "WMS_BOMGetBOMsProductIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_BOM = (ListBOM)data;
            }
            else
            {
                list_WMS_BOM = BOM.GetBOMListFromBOMDetailsList(SiteProvider.WMS.GetBOMsProductID(productSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_BOM);
            }
            return list_WMS_BOM;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListBOM GetBOMsByComponent(Int64 productSupplimentID)
        {
            ListBOM list_WMS_BOM = null;

            string key = "WMS_BOMGetBOMsByComponent_" + productSupplimentID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_BOM = (ListBOM)data;
            }
            else
            {
                list_WMS_BOM = BOM.GetBOMListFromBOMDetailsList(SiteProvider.WMS.GetBOMbyComponent(productSupplimentID));
                BaseWMS.CacheData(key, list_WMS_BOM);
            }
            return list_WMS_BOM;
        }


        /// <summary>
        /// Returns the total number of BOM
        /// </summary>
        public static int GetBOMsProductIDCount(Int64 productSupplimentID)
        {
            int BOMCount = 0;
            string key = "WMS_BOMGetBOMsProductIDProductSupplimentID_" + productSupplimentID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                BOMCount = (int)data;
            }
            else
            {
                BOMCount = SiteProvider.WMS.GetBOMsProductIDCount(productSupplimentID);
                BaseWMS.CacheData(key, BOMCount);
            }
            return BOMCount;
        }
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Returns an object of BOM filtered by id
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static BOM GetBOMByID(Int64 productID, Int64 AssemblyID)
        {
            BOM wMS_BOMByID = null;
            string key = "WMS_BOM_GetBOMByID_" + productID.ToString() + "_" + AssemblyID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_BOMByID = (BOM)data;
            }
            else
            {
                wMS_BOMByID = BOM.GetBOMFromBOMDetails(SiteProvider.WMS.GetBOMByID(productID, AssemblyID));
                BaseWMS.CacheData(key, wMS_BOMByID);
            }
            return wMS_BOMByID;
        }


        /// <summary>
        /// Insert a BOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertBOM(Int64 productID, Int64? assemblyID, int qty, DateTime? updatedDate)
        {
            int ret = SiteProvider.WMS.InsertBOM(new BOMDetails(
                productID,
                assemblyID,
                qty,
                0,
                0,
                "",
                updatedDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Bill_of_Material),
                   Globals.LoggedinUserID(), "BOM", Actions.Add.ToString(),
                    "#" + productID.ToString() + " and #" + assemblyID.ToString() + " with Qty#" + qty.ToString() + " Added.");
            }

            BizObject.PurgeCacheItems("WMS_BOM");
            return ret;
        }

        /// <summary>
        /// Update a BOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateBOM(Int64 productID, Int64? assemblyID, int qty, DateTime? updatedDate)
        {
            return BOM.UpdateBOM(new BOM(
                productID,
                assemblyID,
                qty,
                0,
                0,
                "",
                updatedDate));
        }

        /// <summary>
        /// Update a BOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateBOM(BOM wMS_BOM)
        {
            bool ret = SiteProvider.WMS.UpdateBOM(new BOMDetails(
                wMS_BOM.ProductID,
                wMS_BOM.AssemblyID,
                wMS_BOM.Qty,
                wMS_BOM.RootQty,
                wMS_BOM.Level,
                wMS_BOM.Path,
                wMS_BOM.UpdatedDate));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                   Convert.ToInt32(Modules.Bill_of_Material),
                   Globals.LoggedinUserID(), "BOM", Actions.Update.ToString(),
                   "#" + wMS_BOM.ProductID.ToString() + " and #" + wMS_BOM.AssemblyID.ToString() + " with Qty#" + wMS_BOM.Qty.ToString() + " Updated.");
            }

            BizObject.PurgeCacheItems("WMS_BOM");
            return ret;
        }


        /// <summary>
        /// Delete a BOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteBOM(Int64 productID)
        {
            bool ret = SiteProvider.WMS.DeleteBOM(productID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Bill_of_Material),
                    Globals.LoggedinUserID(), "BOM", Actions.Delete.ToString(),
                    String.Format("ProductID #" + productID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            }

            BizObject.PurgeCacheItems("WMS_BOM");
            return ret;
        }

        /// <summary>
        /// Delete a BOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteBOM(Int64 productID, Int64 assemblyID)
        {
            bool ret = SiteProvider.WMS.DeleteBOM(productID, assemblyID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Bill_of_Material),
                    Globals.LoggedinUserID(), "BOM", Actions.Delete.ToString(),
                    String.Format("Sub-product# " + productID.ToString() + " of the Product # " + assemblyID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            }
            BizObject.PurgeCacheItems("WMS_BOM");
            return ret;
        }

        /// <summary>
        /// Returns a BOM object filled with the data taken from the input BOMDetails
        /// </summary>
        private static BOM GetBOMFromBOMDetails(BOMDetails wMS_BOM)
        {
            return wMS_BOM != null ? new BOM(
                wMS_BOM.ProductID,
                wMS_BOM.AssemblyID,
                wMS_BOM.Qty,
                wMS_BOM.RootQty,
                wMS_BOM.Level,
                wMS_BOM.Path,
                wMS_BOM.UpdatedDate) : null;
        }

        /// <summary>
        /// Returns a list of BOM objects filled with the data taken from the input list of BOMDetails
        /// </summary>
        internal static ListBOM GetBOMListFromBOMDetailsList(BOMDetails.ListBOMDetails recordset)
        {
            ListBOM list_wMS_BOM = new ListBOM();
            recordset.ForEach(delegate(BOMDetails record)
            {
                list_wMS_BOM.Add(BOM.GetBOMFromBOMDetails(record));
            });
            return list_wMS_BOM;
        }
        #endregion
    }
}