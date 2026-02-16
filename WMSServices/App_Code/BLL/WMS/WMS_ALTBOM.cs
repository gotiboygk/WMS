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
    public partial class ALTBOM : BaseWMS
    {
        #region ListBOM custom collection
        public partial class ListALTBOM : List<ALTBOM>
        {
            public ListALTBOM() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<ALTBOM> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public ALTBOM()
        {
        }

        public ALTBOM(Int64 productID, Int64? assemblyID, int qty, int rootQty, int level, string path, DateTime? updatedDate, int userid)
        {
            this.ProductID = productID;
            this.AssemblyID = assemblyID;
            this.Qty = qty;
            this.RootQty = rootQty;
            this.Level = level;
            this.Path = path;
            this.UpdatedDate = updatedDate;
            this.UserID = userid;
        }

        public ALTBOM Clone()
        {
            ALTBOM newBOM = new ALTBOM(
                this.ProductID,
                this.AssemblyID,
                this.Qty,
                this.RootQty,
                this.Level,
                this.Path,
                this.UpdatedDate,
                this.UserID);
            return newBOM;
        }
        #endregion

        #region properties

        private int _userID;
        public int UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }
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
            set { }
        }

        #endregion

        #region child property collections
        #endregion

        #region parent objects

        private ProductSuppliment _productsupplimentAssemblyID = null;
        public ProductSuppliment ProductSupplimentByAssemblyID
        {
            get
            {
                if (_productsupplimentAssemblyID == null && this.AssemblyID != null)
                    _productsupplimentAssemblyID = ProductSuppliment.GetProductSupplimentByID((Int64)this.AssemblyID);
                return _productsupplimentAssemblyID;
            }
            set { }
        }

        private ProductSuppliment _productsupplimentProductID = null;
        public ProductSuppliment ProductSupplimentByProductID
        {
            get
            {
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
        public static ListALTBOM GetALTBOMs()
        {
            return ALTBOM.GetALTBOMs("", 0, BizObject.MAXROWS);
        }
        /// <summary>
        /// Returns a collection with all BOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListALTBOM GetALTBOMs(string sortExpression, int startRowIndex, int maximumRows)
        {
            ListALTBOM list_BOM = null;
            list_BOM = ALTBOM.GetBOMListFromBOMDetailsList(SiteProvider.WMS.GetALTBOMs(sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
            return list_BOM;
        }

        /// <summary>
        /// Returns the total number of BOM
        /// </summary>
        public static int GetALTBOMsCount()
        {
            int BOMCount = 0;
            
            BOMCount = SiteProvider.WMS.GetALTBOMsCount();
            return BOMCount;
        }



       #endregion

        #region parent methods

        /// <summary>
        ///  Returns a collection with all BOM by AssemblyID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListALTBOM GetALTBOMsAssemblyID(Int64 productSupplimentID)
        {
            return ALTBOM.GetALTBOMsAssemblyID(productSupplimentID, "", 0, BizObject.MAXROWS);
        }
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListALTBOM GetALTBOMsAssemblyID(Int64 productSupplimentID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListALTBOM list_WMS_BOM = null;

            list_WMS_BOM = ALTBOM.GetBOMListFromBOMDetailsList(SiteProvider.WMS.GetALTBOMsAssemblyID(productSupplimentID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
            
            return list_WMS_BOM;
        }

        
        /// <summary>
        /// Returns the total number of BOM
        /// </summary>
        public static int GetALTBOMsAssemblyIDCount(Int64 productSupplimentID)
        {
            int BOMCount = 0;
            
                BOMCount = SiteProvider.WMS.GetALTBOMsAssemblyIDCount(productSupplimentID);
            
            return BOMCount;
        }


        
        #endregion

        #region index methods
        #endregion

        /// <summary>
        /// Insert a BOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertALTBOM(Int64 productID, Int64? assemblyID, int qty, DateTime? updatedDate, int userid)
        {
            int ret = SiteProvider.WMS.InsertALTBOM(new ALTBOMDetails(
                productID,
                assemblyID,
                qty,
                0,
                0,
                "",
                updatedDate, userid));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Bill_of_Material),
                   Globals.LoggedinUserID(), "ALTBOM", Actions.Add.ToString(),
                    "#" + productID.ToString() + " and #" + assemblyID.ToString() + " with Qty#" + qty.ToString() + " Added.");
            }

            BizObject.PurgeCacheItems("WMS_ALTBOM");
            return ret;
        }

        /// <summary>
        /// Update a BOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateALTBOM(Int64 productID, Int64? assemblyID, int qty, DateTime? updatedDate,int userid)
        {
            return ALTBOM.UpdateALTBOM(new ALTBOM(
                productID,
                assemblyID,
                qty,
                0,
                0,
                "",
                updatedDate, userid));
        }

        /// <summary>
        /// Update a BOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateALTBOM(ALTBOM wMS_BOM)
        {
            bool ret = SiteProvider.WMS.UpdateALTBOM(new ALTBOMDetails(
                wMS_BOM.ProductID,
                wMS_BOM.AssemblyID,
                wMS_BOM.Qty,
                wMS_BOM.RootQty,
                wMS_BOM.Level,
                wMS_BOM.Path,
                wMS_BOM.UpdatedDate,
                wMS_BOM.UserID
                ));

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                   Convert.ToInt32(Modules.Bill_of_Material),
                   Globals.LoggedinUserID(), "ALTBOM", Actions.Update.ToString(),
                   "#" + wMS_BOM.ProductID.ToString() + " and #" + wMS_BOM.AssemblyID.ToString() + " with Qty#" + wMS_BOM.Qty.ToString() + " Updated.");
            }

            BizObject.PurgeCacheItems("WMS_ALTBOM");
            return ret;
        }


       /// <summary>
        /// Delete a BOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteALTBOM(Int64 productID, Int64 assemblyID)
        {
            bool ret = SiteProvider.WMS.DeleteALTBOM(productID, assemblyID);

            if (BaseWMS.Settings.EnableChangelog)
            {
                ChangeLog.InsertChangeLog(Globals.GetDate(),
                    Convert.ToInt32(Modules.Bill_of_Material),
                    Globals.LoggedinUserID(), "ALTBOM", Actions.Delete.ToString(),
                    String.Format("Sub-product# " + productID.ToString() + " of the Product # " + assemblyID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            }
            BizObject.PurgeCacheItems("WMS_ALTBOM");
            return ret;
        }

        /// <summary>
        /// Returns a BOM object filled with the data taken from the input BOMDetails
        /// </summary>
        private static ALTBOM GetBOMFromBOMDetails(ALTBOMDetails wMS_BOM)
        {
            return wMS_BOM != null ? new ALTBOM(
                wMS_BOM.ProductID,
                wMS_BOM.AssemblyID,
                wMS_BOM.Qty,
                wMS_BOM.RootQty,
                wMS_BOM.Level,
                wMS_BOM.Path,
                wMS_BOM.UpdatedDate, wMS_BOM.UserID) : null;
        }

        /// <summary>
        /// Returns a list of BOM objects filled with the data taken from the input list of BOMDetails
        /// </summary>
        internal static ListALTBOM GetBOMListFromBOMDetailsList(ALTBOMDetails.ListALTBOMDetails recordset)
        {
            if (recordset == null) return null;

            ListALTBOM list_wMS_BOM = new ListALTBOM();
            recordset.ForEach(delegate(ALTBOMDetails record)
            {
                list_wMS_BOM.Add(ALTBOM.GetBOMFromBOMDetails(record));
            });
            return list_wMS_BOM;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ALTBOM GetALTBOMByID(Int64 productID, Int64 AssemblyID)
        {
            return ALTBOM.GetBOMFromBOMDetails(SiteProvider.WMS.GetALTBOMByID(productID, AssemblyID));
            
            
        }
    }
}