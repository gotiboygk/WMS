using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.Collections.Generic;
using QI.DAL.Entity.CKit;

/// <summary>
/// Summary description for WMS_CustomBOMKit
/// </summary>
namespace QI.BLL.WMS.CKitting
{
    [Serializable]
    public partial class CustomBOMKit : BaseWMS
    {
        #region ListCustomBOMKit custom collection
        public partial class ListCustomBOMKit : List<CustomBOMKit>
        {
            public ListCustomBOMKit() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<CustomBOMKit> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public CustomBOMKit()
        {
        }


        public CustomBOMKit(decimal kitLogID, decimal bomLogID, decimal bomLotID, Int64 productID, Int64? assemblyID, int fg_qty, int combo_qty, string status, DateTime? updatedDate, Decimal shipNo)
        {
            this.KitLogID = kitLogID;
            this.BOMLogID = bomLogID;
            this.BOMLotID = bomLotID;
            this.ProductID = productID;
            this.AssemblyID = assemblyID;
            this.FG_Qty = fg_qty;
            this.Combo_Qty = combo_qty;
            this.Status = status;
            this.UpdatedDate = updatedDate;
            this.ShipNo = shipNo;
        }

        public CustomBOMKit Clone()
        {
            CustomBOMKit newCustomBOM = new CustomBOMKit(
                this.KitLogID,
                this.BOMLogID,
                this.BOMLotID,
                this.ProductID,
                this.AssemblyID,
                this.FG_Qty,
                this.Combo_Qty,
                this.Status,
                this.UpdatedDate,
                this.ShipNo);
            return newCustomBOM;
        }
        #endregion

        #region properties
        private Decimal _kitlogID;
        public Decimal KitLogID
        {
            get
            {
                return _kitlogID;
            }
            set
            {
                _kitlogID = value;
            }
        }

        private Decimal _bomlogID;
        public Decimal BOMLogID
        {
            get
            {
                return _bomlogID;
            }
            set
            {
                _bomlogID = value;
            }
        }

        private Decimal _bomLotID;
        public Decimal BOMLotID
        {
            get
            {
                return _bomLotID;
            }
            set
            {
                _bomLotID = value;
            }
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

        private int _fg_qty;
        public int FG_Qty
        {
            get
            {
                return _fg_qty;
            }
            set
            {
                _fg_qty = value;
            }
        }

        private int _combo_qty;
        public int Combo_Qty
        {
            get { return _combo_qty; }
            set { _combo_qty = value; }
        }

        private string _status;
        public string Status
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

        private DateTime? _updatedDate;
        public DateTime? UpdatedDate
        {
            get { return _updatedDate; }
            set { _updatedDate = value; }
        }

        private Decimal _shipNo;
        public Decimal ShipNo
        {
            get { return _shipNo; }
            set { _shipNo = value; }
        }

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

        #region unused old static methods
        /*
        #region parent methods

        /// <summary>
        ///  Returns a collection with all CustomBOMmst
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListCustomBOMKit GetCustomBOMsMstByLotID(decimal bomLotID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListCustomBOMKit list_WMS_CustomBOM = null;

            string key = "DAL_BOMGetCustomBOMsMstBomLotID_" + bomLotID.ToString() + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_CustomBOM = (ListCustomBOMKit)data;
            }
            else
            {
                list_WMS_CustomBOM = CustomBOMKit.GetCustomBOMKitListFromCustomBOMKitDetailsList(SiteProvider.WMS.GetCustomBOMsMstByLotID(bomLotID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_CustomBOM);
            }
            return list_WMS_CustomBOM;
        }

        /// <summary>
        ///  Returns a collection with all BOM by ProductID
        /// </summary>
        //[System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        //public static ListBOM GetBOMsProductID(Int64 productSupplimentID)
        //{
        //    return BOM.GetBOMsProductID(productSupplimentID, "", 0, BizObject.MAXROWS);
        //}
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static ListCustomBOMKit GetCustomBOMDetailsByID(Decimal bomLogID, Decimal bomLotID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListCustomBOMKit list_WMS_CustomBOM = null;

            string key = "WMS_BOMGetCustomBOMsLogID_" + bomLogID.ToString() + "_LotID_" + bomLotID + "_" + sortExpression + "_" + startRowIndex.ToString() + "_" + maximumRows.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_CustomBOM = (ListCustomBOMKit)data;
            }
            else
            {
                list_WMS_CustomBOM = CustomBOMKit.GetCustomBOMKitListFromCustomBOMKitDetailsList(SiteProvider.WMS.GetCustomBOMDetailsByID(bomLogID, bomLotID, sortExpression, GetPageIndex(startRowIndex, maximumRows), maximumRows));
                BaseWMS.CacheData(key, list_WMS_CustomBOM);
            }
            return list_WMS_CustomBOM;
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static ListCustomBOMKit GetCustomBOMDetailsByLotID(Decimal bomLotID, string sortExpression, int startRowIndex, int maximumRows)
        {
            ListCustomBOMKit list_WMS_CustomBOM = null;

            string key = "WMS_BOMGetCustomBOMsByLotID_" + bomLotID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                list_WMS_CustomBOM = (ListCustomBOMKit)data;
            }
            else
            {
                list_WMS_CustomBOM = CustomBOMKit.GetCustomBOMKitListFromCustomBOMKitDetailsList(SiteProvider.WMS.GetCustomBOMDetailsByLotID(bomLotID,sortExpression, startRowIndex, maximumRows));
                BaseWMS.CacheData(key, list_WMS_CustomBOM);
            }
            return list_WMS_CustomBOM;
        }


        /// <summary>
        /// Returns the total number of CustomBOM
        /// </summary>
        /// 
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static int GetCustomBOMsMstAssemblyIDCount(Int64 assemblyID)
        {
            int customBOMCount = 0;
            string key = "WMS_BOMGetCustomBOMsMstAssemblyID_" + assemblyID.ToString() + "_" + "Count";

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                customBOMCount = (int)data;
            }
            else
            {
                customBOMCount = SiteProvider.WMS.GetCustomBOMsMstAssemblyIDCount(assemblyID);
                BaseWMS.CacheData(key, customBOMCount);
            }
            return customBOMCount;
        }
        #endregion


        /// <summary>
        /// Returns an object of CustomBOM filtered by Kit Log ID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static CustomBOMKit GetCustomBOMDetailsByKitLogID(Decimal kitLogID)
        {
            CustomBOMKit wMS_CustomBOMByKitLogID = null;
            string key = "WMS_BOM_GetCustomBOMDetailsByKitLogID_" + kitLogID.ToString();

            object data = BizObject.Cache[key];
            if (BaseWMS.Settings.EnableCaching && data != null)
            {
                wMS_CustomBOMByKitLogID = (CustomBOMKit)data;
            }
            else
            {
                wMS_CustomBOMByKitLogID = CustomBOMKit.GetCustomBOMKitFromCustomBOMKitDetails(SiteProvider.WMS.GetCustomBOMDetailsByKitLogID(kitLogID));
                BaseWMS.CacheData(key, wMS_CustomBOMByKitLogID);
            }
            return wMS_CustomBOMByKitLogID;
        }

        /// <summary>
        /// Returns a result of whether the Custom BOM Master exists or not.
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static bool CheckCustBOMmstExist(Decimal bomLotID)
        {
            bool ret = SiteProvider.WMS.CheckCustBOMmstExist(bomLotID);      
            return ret;
        }


        /// <summary>
        /// Insert a CustomBOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertCustomBOMmst(CustomBOMKit customBOMKitDetails)
        {
            int ret = InsertCustomBOMmst(
                customBOMKitDetails.KitLogID,
                customBOMKitDetails.BOMLogID,
                customBOMKitDetails.BOMLotID,
                customBOMKitDetails.ProductID,
                customBOMKitDetails.AssemblyID,
                customBOMKitDetails.FG_Qty,
                customBOMKitDetails.Combo_Qty,
                customBOMKitDetails.Status,
                customBOMKitDetails.UpdatedDate,
                customBOMKitDetails.ShipNo);

            //if (BaseWMS.Settings.EnableChangelog)
            //{
            //    ChangeLog.InsertChangeLog(Globals.GetDate(),
            //        Convert.ToInt32(Modules.Bill_of_Material),
            //       Globals.LoggedinUserID(), "BOM", Actions.Add.ToString(),
            //        "#" + productID.ToString() + " and #" + assemblyID.ToString() + " with Qty#" + qty.ToString() + " Added.");
            //}

            BizObject.PurgeCacheItems("WMS_CustomBOM");
            return ret;
        }


        /// <summary>
        /// Insert a CustomBOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertCustomBOMmst(decimal kitLogID, decimal bomLogID, decimal bomLotID, Int64 productID, Int64? assemblyID, int fg_qty, int combo_qty, string status, DateTime? updatedDate, Decimal shipNo)
        {
            int ret = SiteProvider.WMS.InsertCustomBOMmst(new CustomBOMKitDetails(
                kitLogID,
                bomLogID,
                bomLotID,
                productID,
                assemblyID,
                fg_qty,
                combo_qty,
                status,
                updatedDate,
                shipNo));

            //if (BaseWMS.Settings.EnableChangelog)
            //{
            //    ChangeLog.InsertChangeLog(Globals.GetDate(),
            //        Convert.ToInt32(Modules.Bill_of_Material),
            //       Globals.LoggedinUserID(), "BOM", Actions.Add.ToString(),
            //        "#" + productID.ToString() + " and #" + assemblyID.ToString() + " with Qty#" + qty.ToString() + " Added.");
            //}

            BizObject.PurgeCacheItems("WMS_CustomBOM");
            return ret;
        }

        /// <summary>
        /// Insert a CustomBOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertCustomKitDetails(CustomBOMKit customBOMKitDetails)
        {
            int ret = InsertCustomKitDetails(
                customBOMKitDetails.KitLogID,
                customBOMKitDetails.BOMLogID,
                customBOMKitDetails.BOMLotID,
                customBOMKitDetails.ProductID,
                customBOMKitDetails.AssemblyID,
                customBOMKitDetails.FG_Qty,
                customBOMKitDetails.Combo_Qty,
                customBOMKitDetails.Status,
                customBOMKitDetails.UpdatedDate,
                customBOMKitDetails.ShipNo);

            //if (BaseWMS.Settings.EnableChangelog)
            //{
            //    ChangeLog.InsertChangeLog(Globals.GetDate(),
            //        Convert.ToInt32(Modules.Bill_of_Material),
            //       Globals.LoggedinUserID(), "BOM", Actions.Add.ToString(),
            //        "#" + productID.ToString() + " and #" + assemblyID.ToString() + " with Qty#" + qty.ToString() + " Added.");
            //}

            BizObject.PurgeCacheItems("WMS_CustomBOM");
            return ret;
        }

        /// <summary>
        /// Insert a CustomBOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertCustomKitDetails(decimal kitLogID, decimal bomLogID, decimal bomLotID, Int64 productID, Int64? assemblyID, int fg_qty, int combo_qty, string status, DateTime? updatedDate, Decimal shipNo)
        {
            int ret = SiteProvider.WMS.InsertCustomKitDetails(new CustomBOMKitDetails(
                kitLogID,
                bomLogID,
                bomLotID,
                productID,
                assemblyID,
                fg_qty,
                combo_qty,
                status,
                updatedDate,
                shipNo));

            //if (BaseWMS.Settings.EnableChangelog)
            //{
            //    ChangeLog.InsertChangeLog(Globals.GetDate(),
            //        Convert.ToInt32(Modules.Bill_of_Material),
            //       Globals.LoggedinUserID(), "BOM", Actions.Add.ToString(),
            //        "#" + productID.ToString() + " and #" + assemblyID.ToString() + " with Qty#" + qty.ToString() + " Added.");
            //}

            BizObject.PurgeCacheItems("WMS_CustomBOM");
            return ret;
        }

        /// <summary>
        /// Update a CustomBOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, false)]
        public static bool UpdateCustomKitDetails(CustomBOMKit wMS_CustomBOM)
        {
            bool ret = UpdateCustomKitDetails(
                wMS_CustomBOM.KitLogID,
                wMS_CustomBOM.BOMLogID,
                wMS_CustomBOM.BOMLotID,
                wMS_CustomBOM.ProductID,
                wMS_CustomBOM.AssemblyID,
                wMS_CustomBOM.FG_Qty,
                wMS_CustomBOM.Combo_Qty,
                wMS_CustomBOM.Status,
                wMS_CustomBOM.UpdatedDate,
                wMS_CustomBOM.ShipNo);

            //if (BaseWMS.Settings.EnableChangelog)
            //{
            //    ChangeLog.InsertChangeLog(Globals.GetDate(),
            //       Convert.ToInt32(Modules.Bill_of_Material),
            //       Globals.LoggedinUserID(), "BOM", Actions.Update.ToString(),
            //       "#" + wMS_CustomBOM.ProductID.ToString() + " and #" + wMS_CustomBOM.AssemblyID.ToString() + " with Qty#" + wMS_CustomBOM.Qty.ToString() + " Updated.");
            //}

            BizObject.PurgeCacheItems("WMS_CustomBOM");
            return ret;
        }

        /// <summary>
        /// Update a CustomBOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateCustomKitDetails(decimal kitLogID, decimal bomLogID, decimal bomLotID, Int64 productID, Int64? assemblyID, int fg_qty, int combo_qty, string status, DateTime? updatedDate, Decimal shipNo)
        {
            bool ret = SiteProvider.WMS.UpdateCustomKitDetails(new CustomBOMKitDetails(
                kitLogID,
                bomLogID,
                bomLotID,
                productID,
                assemblyID,
                fg_qty,
                combo_qty,
                status,
                updatedDate,
                shipNo));

            //if (BaseWMS.Settings.EnableChangelog)
            //{
            //    ChangeLog.InsertChangeLog(Globals.GetDate(),
            //        Convert.ToInt32(Modules.Bill_of_Material),
            //       Globals.LoggedinUserID(), "BOM", Actions.Add.ToString(),
            //        "#" + productID.ToString() + " and #" + assemblyID.ToString() + " with Qty#" + qty.ToString() + " Added.");
            //}

            BizObject.PurgeCacheItems("WMS_CustomBOM");
            return ret;
        }


        /// <summary>
        /// Delete a CustomBOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteCustomBOMmst(Int64 bomLotID)
        {
            bool ret = SiteProvider.WMS.DeleteCustomBOMmst(bomLotID);

            //if (BaseWMS.Settings.EnableChangelog)
            //{
            //    ChangeLog.InsertChangeLog(Globals.GetDate(),
            //        Convert.ToInt32(Modules.Bill_of_Material),
            //        Globals.LoggedinUserID(), "BOM", Actions.Delete.ToString(),
            //        String.Format("ProductID #" + productID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            //}

            BizObject.PurgeCacheItems("WMS_CustomBOM");
            return ret;
        }

        /// <summary>
        /// Delete a CustomBOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteCustomBOMmst(Int64 bomLotID, Int64 productID)
        {
            bool ret = SiteProvider.WMS.DeleteCustomBOMmst(bomLotID, productID);

            //if (BaseWMS.Settings.EnableChangelog)
            //{
            //    ChangeLog.InsertChangeLog(Globals.GetDate(),
            //        Convert.ToInt32(Modules.Bill_of_Material),
            //        Globals.LoggedinUserID(), "CustomBOM", Actions.Delete.ToString(),
            //        String.Format("Sub-product# " + productID.ToString() + " of the Product # " + assemblyID.ToString() + " has been ", ret ? " Deleted." : " tried to delete."));
            //}
            BizObject.PurgeCacheItems("WMS_CustomBOM");
            return ret;
        }

        /// <summary>
        /// Returns a CustomBOM object filled with the data taken from the input CustomBOMDetails
        /// </summary>
        private static CustomBOMKit GetCustomBOMKitFromCustomBOMKitDetails(CustomBOMKitDetails wMS_CustomBOM)
        {
            return wMS_CustomBOM != null ? new CustomBOMKit(
                wMS_CustomBOM.KitLogID,
                wMS_CustomBOM.BOMLogID,
                wMS_CustomBOM.BOMLotID,
                wMS_CustomBOM.ProductID,
                wMS_CustomBOM.AssemblyID,
                wMS_CustomBOM.FG_Qty,
                wMS_CustomBOM.Combo_Qty,
                wMS_CustomBOM.Status,
                wMS_CustomBOM.UpdatedDate,
                wMS_CustomBOM.ShipNo) : null;
        }

        /// <summary>
        /// Returns a list of CustomBOM objects filled with the data taken from the input list of CustomBOMDetails
        /// </summary>
        internal static ListCustomBOMKit GetCustomBOMKitListFromCustomBOMKitDetailsList(CustomBOMKitDetails.ListCustomBOMKitDetails recordset)
        {
            ListCustomBOMKit list_wMS_CustomBOM = new ListCustomBOMKit();
            recordset.ForEach(delegate(CustomBOMKitDetails record)
            {
                list_wMS_CustomBOM.Add(CustomBOMKit.GetCustomBOMKitFromCustomBOMKitDetails(record));
            });
            return list_wMS_CustomBOM;
        }
        
         */
        #endregion

        #region static methods

        #region parent methods

        /// <summary>
        ///  Returns a collection with original BOM
        /// </summary>
        internal static DataSet GetNormalBOMsByAssemblyID(Int64 assemblyid, string sortExpression)
        {
            //int pageIndex = GetPageIndex(startRowIndex, maximumRows);
            //int pageSize = maximumRows;

            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "ProductID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM BOMbyAssembly(@AssemblyID) "
                //string SQLString = "SELECT * FROM BOMbyAssembly(@AssemblyID) WHERE Level = 1 "
                //    + "ORDER BY " + (sortExpression != "" ? sortExpression : "BOMbyAssembly.ProductID ASC");
                string SQLString = "SELECT a.* , b.ProductDesc AS ComboName, c.ProductDesc AS ParentName, b.ProductID AS ComboID, c.ProductID AS ParentID ";
                SQLString += "FROM BOMbyAssembly(@AssemblyID) a ";
                SQLString += "INNER JOIN WMS_ProductSuppliment b WITH(NOLOCK) ON a.ProductID = b.ProductSupplimentID ";
                SQLString += "INNER JOIN WMS_ProductSuppliment c WITH(NOLOCK) ON a.AssemblyID = c.ProductSupplimentID ";
                SQLString += "WHERE Level = 1 ";
                //SQLString += "ORDER BY " + (sortExpression != "" ? sortExpression : "BOMbyAssembly.ProductID ASC");

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                //cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyid;

                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                da.Fill(ds);
                return ds;
            }
        }

        /// <summary>
        ///  Returns a collection with all CustomBOMmst
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static DataSet GetCustomBOMsMstByLotID(Int64 bomLotID, string sortExpression, int startRowIndex, int maximumRows)
        {
            int pageIndex = GetPageIndex(startRowIndex, maximumRows);
            int pageSize = maximumRows;

            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_CustomBOMmst.BOMLogID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM WMS_CustomBOMmst WITH(NOLOCK) where BOMLotID = @BomLotID)"
                //    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                string SQLString = "SELECT TOP(@End) * FROM WMS_CustomBOMmst WITH(NOLOCK) where BOMLotID = @BomLotID "
                    + " ORDER BY " + (sortExpression != "" ? sortExpression : "WMS_CustomBOMmst.BOMLogID ASC");

                SqlCommand cmd = new SqlCommand(SQLString, cn);

                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);

                cmd.Parameters.Add("@BomLotID", SqlDbType.BigInt).Value = bomLotID;

                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                da.Fill(ds);
                return ds;
            }
        }

        /// <summary>
        ///  Returns a collection with all CustomBOMmst
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static DataSet GetCustomBOMLotIDByAssemblyID(long whsuppid, long assemblyID, string sortExpression)
        {
            //int pageIndex = GetPageIndex(startRowIndex, maximumRows);
            //int pageSize = maximumRows;

            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //string SQLString = "SELECT DISTINCT BOMLotID FROM WMS_CustomBOMmst WITH(NOLOCK) WHERE AssemblyID = @AssemblyID";
                //SQLString += " ORDER BY " + (sortExpression != "" ? sortExpression : "WMS_CustomBOMmst.BOMLotID ASC");

                //var query = "SELECT CONVERT(varchar(8), a.UpdatedDate, 112) + ' - ' + CAST(ROW_NUMBER() OVER (PARTITION BY CONVERT(varchar(8), a.UpdatedDate, 112) " +
                //"ORDER BY a.BomLotID) AS VARCHAR) AS ID, a.BOMLotID " +
                //"FROM dbo.WMS_CustomBOMmst a WITH(NOLOCK) " +
                //"INNER JOIN dbo.WMS_CustomKitDetails b WITH(NOLOCK) ON a.BOMLogID = b.BOMLogID " +
                //"INNER JOIN dbo.WMS_CustomKitFGTrans c WITH(NOLOCK) ON a.BOMLotID = c.BOMLotID " +
                //"INNER JOIN dbo.WMS_Inventory d WITH(NOLOCK) ON c.LMID = d.LMID " +
                //"WHERE d.Quantity > 0 " +
                //"AND d.productsupplimentid = @prodsupplimentid " +
                //"AND d.warehousesupplimentid = @whsupplimentid " +
                //"Order by a.BOMLotID";


                var query = "SELECT CONVERT(varchar(8), a.UpdatedDate, 112) + ' - ' + CAST(ROW_NUMBER() OVER (PARTITION BY CONVERT(varchar(8), a.UpdatedDate, 112) " +
                "ORDER BY a.TransID) AS VARCHAR) AS ID, a.BOMLotID, b.Quantity as fgQty, a.TransID " +
                "FROM dbo.WMS_CustomKitFGTrans a WITH(NOLOCK) " +
                "INNER JOIN dbo.WMS_Inventory b WITH(NOLOCK) ON a.LMID = b.LMID " +
                "WHERE b.Quantity > 0 " +
                "AND b.productsupplimentid = @prodsupplimentid  " +
                "AND b.warehousesupplimentid = @whsupplimentid " +
                "AND not a.statusid = 3 " +
                "Order by a.UpdatedDate";

                SqlCommand cmd = new SqlCommand(query, cn);

                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                //cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.AddWithValue("@whsupplimentid", whsuppid);
                cmd.Parameters.AddWithValue("@prodsupplimentid", assemblyID);

                cn.Open();
                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                da.Fill(ds);
                return ds;
            }
        }

        /// <summary>
        ///  Returns a collection with all BOM by ProductID
        /// </summary>
        //[System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        //public static ListBOM GetBOMsProductID(Int64 productSupplimentID)
        //{
        //    return BOM.GetBOMsProductID(productSupplimentID, "", 0, BizObject.MAXROWS);
        //}
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static DataSet GetCustomBOMDetailsByID(Int64 bomLogID, Int64 bomLotID, string sortExpression, int startRowIndex, int maximumRows)
        {
            int pageIndex = GetPageIndex(startRowIndex, maximumRows);
            int pageSize = maximumRows;

            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_CustomKitDetails.BOMLogID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM WMS_CustomKitDetails WITH(NOLOCK) where BOMLogID = @BomLogID AND BOMLotID = @BomLotID)"
                //    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                string SQLString = "SELECT TOP(@End) * FROM WMS_CustomKitDetails WITH(NOLOCK) where BOMLogID = @BomLogID AND BOMLotID = @BomLotID "
                    + (sortExpression != "" ? sortExpression : "WMS_CustomKitDetails.BOMLogID ASC");

                SqlCommand cmd = new SqlCommand(SQLString, cn);

                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@BomLogID", SqlDbType.BigInt).Value = bomLogID;
                cmd.Parameters.Add("@BomLotID", SqlDbType.BigInt).Value = bomLotID;
                //cmd.

                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                da.Fill(ds);
                return ds;
            }
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static DataSet GetCustomBOMDetailsByLotID(Int64 bomLotID, string sortExpression, int startRowIndex, int maximumRows)
        {
            int pageIndex = GetPageIndex(startRowIndex, maximumRows);
            int pageSize = maximumRows;

            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //string SQLOrderBy = string.Format("SELECT *,ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_CustomKitDetails.BOMLogID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM WMS_CustomKitDetails WITH(NOLOCK) where BOMLotID = @bomLotID)"
                //    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                string SQLString = "SELECT TOP(@End) * FROM WMS_CustomKitDetails WITH(NOLOCK) where BOMLotID = @bomLotID "
                                        + " ORDER BY " + (sortExpression != "" ? sortExpression : "WMS_CustomKitDetails.BOMLogID ASC");

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@BomLotID", SqlDbType.BigInt).Value = bomLotID;

                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                da.Fill(ds);
                return ds;
            }
        }


        /// <summary>
        /// Returns the total number of CustomBOM
        /// </summary>
        /// 
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static int GetCustomBOMsMstAssemblyIDCount(Int64 assemblyID)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_CustomBOMmst WITH(NOLOCK) where assemblyID = @AssemblyID"), cn);
                //SqlCommand cmd = new SqlCommand(string.Format("SELECT ISNULL(MAX(BOMLogID),0) AS BOMLogID FROM WMS_CustomBOMmst WITH(NOLOCK)"), cn);
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyID;

                cn.Open();

                return (int)cmd.ExecuteScalar();
            }
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static long? GetCustomBOMsMstMaxLogID()
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT ISNULL(MAX(BOMLogID),0) AS BOMLogID FROM WMS_CustomBOMmst WITH(NOLOCK)"), cn);
                // SELECT IDENT_CURRENT('WMS_CustomBOMmst') + IDENT_INCR('WMS_CustomBOMmst')

                cn.Open();

                return (long?)cmd.ExecuteScalar();
            }
        }


        /// <summary>
        /// Returns the total number of CustomBOM
        /// </summary>
        /// 
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static long? GetCustomBOMsMstMaxLotID()
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT ISNULL(MAX(BOMLotID),0) AS BOMLotID FROM WMS_CustomBOMmst WITH(NOLOCK)"), cn);

                cn.Open();

                //return (long)cmd.ExecuteScalar();
                return (long?)cmd.ExecuteScalar();
            }
        }

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static Int64 GetCustomBOMDetailsMaxKitID()
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT ISNULL(MAX(KitLogID),0) FROM WMS_CustomKitDetails WITH(NOLOCK)"), cn);
                // SELECT IDENT_CURRENT('WMS_CustomKitDetails') + IDENT_INCR('WMS_CustomKitDetails')

                cn.Open();

                return (Int64)cmd.ExecuteScalar();
            }
        }
        #endregion


        /// <summary>
        /// Returns an object of CustomBOM filtered by Kit Log ID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static DataSet GetCustomBOMDetailsByKitLogID(Int64 kitLogID)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_CustomKitDetails WITH(NOLOCK) WHERE KitLogID = @kitLogID", cn);
                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                cmd.Parameters.Add("@KitLogID", SqlDbType.BigInt).Value = kitLogID;
                cn.Open();

                da.Fill(ds);

                return ds;
            }
        }

        /// <summary>
        /// Returns a result of whether the Custom BOM Master exists or not.
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static bool CheckCustBOMmstExist(Int64 bomLotID)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT ISNULL(COUNT(*),0) FROM WMS_CustomBOMmst WITH(NOLOCK) where BOMLotID = @BOMLotID"), cn);
                cmd.Parameters.Add("@BomLotID", SqlDbType.BigInt).Value = bomLotID;

                cn.Open();

                return ((int)cmd.ExecuteScalar() > 0 ? true : false);
            }
        }


        /// <summary>
        /// Insert a CustomBOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertCustomBOMmst(Int64 bomLotID, Int64 productID, Int64? assemblyID, Decimal ratio, DateTime? updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //SqlCommand cmd = new SqlCommand("INSERT INTO WMS_CustomBOMmst (BOMLogID, BOMLotID, AssemblyID, ProductID, UpdatedDate) VALUES (@BOMLogID, @BOMLotID, @AssemblyID, @ProductID, @UpdatedDate)", cn);
                //cmd.Parameters.Add("@BOMLogID", SqlDbType.BigInt).Value = bomLogID;

                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_CustomBOMmst (BOMLotID, AssemblyID, ProductID, Ratio, UpdatedDate) VALUES (@BOMLotID, @AssemblyID, @ProductID, @Ratio, @UpdatedDate)", cn);

                cmd.Parameters.Add("@BOMLotID", SqlDbType.BigInt).Value = bomLotID;
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = (object)assemblyID ?? DBNull.Value;
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productID;
                cmd.Parameters.Add("@Ratio", SqlDbType.Decimal).Value = ratio;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = updatedDate;
                cn.Open();

                int ret = cmd.ExecuteNonQuery();
                return ret;
            }

        }

        /// <summary>
        /// Insert a CustomBOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertCustomKitDetails(long orderlineid, long bomLogID, long bomLotID, long transID, decimal fg_qty, decimal combo_qty, int status, DateTime? updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //SqlCommand cmd = new SqlCommand("INSERT INTO WMS_CustomKitDetails (KitLogID, BOMLogID, BOMLotID, FGQty, ComboQty, Status, UpdatedDate) VALUES (@KitLogID, @BOMLogID, @BOMLotID, @FGQty, @ComboQty, @Status, @UpdatedDate)", cn);
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_CustomKitDetails (OrderLineID, BOMLogID, BOMLotID, " +
                    "TransID, FGQty, ComboQty, Status, UpdatedDate) VALUES " +
                    "(@OrderLineID, @BOMLogID, @BOMLotID, @TransID, @FGQty, @ComboQty, @Status, @UpdatedDate)", cn);

                //cmd.Parameters.Add("@KitLogID", SqlDbType.BigInt).Value = kitLogID;
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderlineid;
                cmd.Parameters.Add("@BOMLogID", SqlDbType.BigInt).Value = bomLogID;
                cmd.Parameters.Add("@BOMLotID", SqlDbType.BigInt).Value = bomLotID;
                cmd.Parameters.Add("@TransID", SqlDbType.BigInt).Value = transID;
                cmd.Parameters.Add("@FGQty", SqlDbType.Decimal).Value = fg_qty;
                cmd.Parameters.Add("@ComboQty", SqlDbType.Decimal).Value = combo_qty;
                cmd.Parameters.Add("@Status", SqlDbType.Int).Value = status;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = updatedDate;
                cn.Open();

                int ret = cmd.ExecuteNonQuery();
                return ret;
            }
        }

        /// <summary>
        /// Update a CustomBOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateCustomKitDetails(Int64 kitLogID, Int64 bomLogID, Int64 bomLotID, decimal fg_qty, decimal combo_qty, int status, DateTime updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_CustomKitDetails SET FGQty = @fg_Qty, ComboQty = @combo_Qty, Status = @status, UpdatedDate = @UpdatedDate WHERE KitLogID = @kitLogID AND BOMLogID = @bomLogID AND BOMLotID = @bomLotID", cn);
                cmd.Parameters.Add("@fg_Qty", SqlDbType.Decimal).Value = fg_qty;
                cmd.Parameters.Add("@combo_Qty", SqlDbType.Decimal).Value = combo_qty;
                cmd.Parameters.Add("@status", SqlDbType.Int).Value = status;
                //cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)updatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = updatedDate;
                cmd.Parameters.Add("@kitLogID", SqlDbType.BigInt).Value = kitLogID;
                cmd.Parameters.Add("@bomLogID", SqlDbType.BigInt).Value = bomLogID;
                cmd.Parameters.Add("@bomLotID", SqlDbType.BigInt).Value = bomLotID;
                cn.Open();
                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }

        /// <summary>
        /// Update a CustomBOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateCustomKitDetailsStatus(Int64 transID, int status, DateTime updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_CustomKitDetails SET Status = @status, UpdatedDate = @UpdatedDate WHERE TransID = @TransID", cn);
                cmd.Parameters.Add("@TransID", SqlDbType.BigInt).Value = transID;
                cmd.Parameters.Add("@status", SqlDbType.Int).Value = status;
                //cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)updatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = updatedDate;

                cn.Open();
                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a CustomBOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteCustomBOMmst(Int64 bomLotID)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_CustomBOMmst WHERE BOMLotID = @bomLotID", cn);
                cmd.Parameters.Add("@bomLotID", SqlDbType.BigInt).Value = bomLotID;
                //cmd.Parameters.Add("@productID", SqlDbType.BigInt).Value = productID;

                cn.Open();
                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a CustomBOM
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Delete, true)]
        public static bool DeleteCustomBOMmst(Int64 bomLotID, Int64 productID)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_CustomBOMmst WHERE BOMLotID = @bomLotID AND ProductID=@productID", cn);
                cmd.Parameters.Add("@bomLotID", SqlDbType.BigInt).Value = bomLotID;
                cmd.Parameters.Add("@productID", SqlDbType.BigInt).Value = productID;

                cn.Open();
                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }

        /// <summary>
        /// Returns an object of CustomBOM for Reporting
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static DataSet GetCustomKitDetailsReport(long whsuppid, string tranno, int transType, long? transID, DateTime? fromDate, DateTime? toDate)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                var fdatetime = fromDate.HasValue ? fromDate.Value : System.Data.SqlTypes.SqlDateTime.MinValue;
                var tdatetime = toDate.HasValue ? toDate.Value.AddDays(1) : System.Data.SqlTypes.SqlDateTime.MaxValue;

                var query = new SqlCommand("WMS_GetCustomKitDetailsReport", cn);
                query.CommandType = CommandType.StoredProcedure;
                query.Parameters.AddWithValue("@whsuppid", whsuppid);
                query.Parameters.AddWithValue("@transno", tranno);
                query.Parameters.AddWithValue("@fdatetime", fdatetime);
                query.Parameters.AddWithValue("@tdatetime", tdatetime);

                var adapter = new SqlDataAdapter(query);
                var dataset = new DataSet();
                adapter.Fill(dataset);

                return dataset;
                //String cmdStr = string.Empty;

                //// Component Records
                ////cmdStr += "SELECT NULL AS ID, SAPDocNo, a.UpdatedDate, d.ProductDesc, d.ProductID, NULL AS StockIn, b.ComboQty AS StockOut ";
                //cmdStr += "SELECT NULL AS ID, documentno, a.UpdatedDate, d.ProductDesc, d.ProductID, ";
                //cmdStr += "NULL AS " + (transType == 1 ? "StockIn " : "StockOut ") + ", b.ComboQty AS " + (transType == 1 ? "StockOut " : "StockIn ");
                //cmdStr += "FROM WMS_CustomKitFGTrans a WITH(NOLOCK) ";
                //cmdStr += "INNER JOIN WMS_CustomKitDetails b WITH(NOLOCK) ON a.TransID = b.TransID ";
                //cmdStr += "INNER JOIN WMS_CustomBOMmst c WITH(NOLOCK) ON b.BOMLogID = c.BOMLogID AND b.BOMLotID = c.BOMLotID ";
                //cmdStr += "INNER JOIN WMS_ProductSuppliment d WITH(NOLOCK) ON c.ProductID = d.ProductSupplimentID ";
                //cmdStr += "LEFT JOIN dbo.mysap_kitting e WITH(NOLOCK) ON a.OrderLineID = e.OrderLineID ";
                //cmdStr += "INNER JOIN WMS_OrderLine f WITH(NOLOCK) ON a.OrderLineID = f.OrderLineID ";
                //cmdStr += "INNER JOIN WMS_OrderHeader g WITH(NOLOCK) ON g.OrderHeaderID = f.OrderHeaderID ";
                //cmdStr += "WHERE a.TransID = ISNULL(@TransID, a.TransID) AND a.UpdatedDate BETWEEN ISNULL(@FromDate, a.UpdatedDate) AND ISNULL(@ToDate, a.UpdatedDate) ";
                ////cmdStr += "AND b.status = 1 ";
                //cmdStr += "AND b.status = @TransType AND a.IsActive = 1 ";

                //cmdStr += "UNION ";

                //// Parent Records
                ////cmdStr += "SELECT ROW_NUMBER() OVER(ORDER BY BomLotID) AS ID, SAPDocNo, a.UpdatedDate, b.ProductDesc, b.ProductID, Quantity AS StockIn, NULL AS StockOut ";
                //cmdStr += "SELECT ROW_NUMBER() OVER(ORDER BY BomLotID) AS ID, documentno, a.UpdatedDate, b.ProductDesc, b.ProductID, ";
                //cmdStr += "a.Quantity AS " + (transType == 1 ? "StockIn " : "StockOut ") + ", NULL AS " + (transType == 1 ? "StockOut " : "StockIn ");
                //cmdStr += "FROM WMS_CustomKitFGTrans a WITH(NOLOCK) ";
                //cmdStr += "INNER JOIN WMS_ProductSuppliment b WITH(NOLOCK) ON a.AssemblyID = b.ProductSupplimentID ";
                //cmdStr += "LEFT JOIN dbo.mysap_kitting e WITH(NOLOCK) ON a.OrderLineID = e.OrderLineID ";
                //cmdStr += "INNER JOIN WMS_OrderLine f WITH(NOLOCK) ON a.OrderLineID = f.OrderLineID ";
                //cmdStr += "INNER JOIN WMS_OrderHeader g WITH(NOLOCK) ON g.OrderHeaderID = f.OrderHeaderID ";
                //cmdStr += "WHERE a.TransID = ISNULL(@TransID, a.TransID) AND a.UpdatedDate BETWEEN ISNULL(@FromDate, a.UpdatedDate) AND ISNULL(@ToDate, a.UpdatedDate) ";
                ////cmdStr += "AND a.status = 1 ";
                //cmdStr += "AND a.status = @TransType AND a.IsActive = 1 ";

                //cmdStr += "ORDER BY documentno, UpdatedDate, ";
                //cmdStr += (transType == 1 ? "StockIn " : "StockOut ") + "DESC";

                //SqlCommand cmd = new SqlCommand(cmdStr, cn);
                //SqlDataAdapter da = new SqlDataAdapter();
                //DataSet ds = new DataSet();
                //da.SelectCommand = cmd;

                //cmd.Parameters.Add("@TransType", SqlDbType.Int).Value = transType;

                //if (transID != null)
                //    cmd.Parameters.Add("@TransID", SqlDbType.BigInt).Value = transID;
                //else
                //    cmd.Parameters.Add("@TransID", SqlDbType.BigInt).Value = DBNull.Value;

                //if (fromDate != null)
                //    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate;
                //else
                //    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = DBNull.Value;

                //if (toDate != null)
                //    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate;
                //else
                //    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = DBNull.Value;

                //cn.Open();

                //da.Fill(ds);

                //return ds;
            }
        }

        /// <summary>
        /// Returns an object of CustomBOM for Reporting
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static DataSet GetCustomBOMDetailsInfo(long transID)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //////////////////////////
                //String cmdStr = string.Empty;
                //cmdStr += "WITH CustomKit_Qty(BomLogID, BomLotID, fgQty, ComboQty) AS ";
                //cmdStr += "(";
                //cmdStr += "SELECT a.BOMLogID, a.BOMLotID, SUM(CASE WHEN Status IN (1) THEN b.Quantity ELSE -1*b.Quantity END) AS fgQty, ";
                //cmdStr += "SUM(CASE WHEN Status IN (1) THEN b.Quantity * a.Ratio ELSE -1*b.Quantity * a.Ratio END) AS ComboQty ";
                //cmdStr += "FROM WMS_CustomBOMmst a WITH(NOLOCK) ";
                //cmdStr += "INNER JOIN ";
                //cmdStr += "WMS_CustomKitFGTrans b WITH(NOLOCK) ON a.BomLotID = b.BomLotID ";
                //cmdStr += "WHERE a.BomLotID = @BomLotID AND Status NOT IN (0) AND IsActive = 1 ";
                //cmdStr += "GROUP BY BomLogID, a.BomLotID";
                //cmdStr += ")";



                //cmdStr += "SELECT a.BomLogID, a.BomLotID, b.ProductDesc AS ComboName, b.ProductID AS ComboID, a.ProductID AS ComboSuppID, ";
                //cmdStr += "c.ProductDesc AS ParentName, c.ProductID AS ParentID, a.AssemblyID AS ParentSuppID, d.fgQty, d.ComboQty, ";
                //cmdStr += "CAST(d.ComboQty/d.fgQty AS int) AS ComboQtyPerFG ";

                //cmdStr += "FROM WMS_CustomBOMmst a WITH(NOLOCK) ";

                //cmdStr += "INNER JOIN WMS_ProductSuppliment b WITH(NOLOCK) ON a.ProductID = b.ProductSupplimentID ";
                //cmdStr += "INNER JOIN WMS_ProductSuppliment c WITH(NOLOCK) ON a.AssemblyID = c.ProductSupplimentID ";
                //cmdStr += "INNER JOIN CustomKit_Qty d WITH(NOLOCK) ON a.BomLogID = d.BomLogID AND a.BomLotID = d.BomLotID ";

                //cmdStr += "WHERE a.BomLotID = @BomLotID AND d.fgQty > 0 ";

                var cmdStr = "SELECT " +
                                    "c.TransID, " +
                                    "b.BOMLogID, " +
                                    "b.BOMLotID, " +
                                    "d.LMID, " +
                                    "d.Status, " +
                                    "e.ProductID as ComponentID, " +
                                    "f.ProductID as ParentID, " +
                                    "a.Ratio as Ratio, " +
                                    "CONVERT(varchar(18), e.ProductDesc ) + ' (' + e.ProductID + ')' as Component, " +
                                    "CONVERT(varchar(18), f.ProductDesc ) + ' (' + f.ProductID + ')' as Parent, " +
                                    "CONVERT(int, (ratio)) as CQty, " +
                                    "1 as FGQty, " +
                                    "d.quantity as InvQty, " +
                                    "CONVERT(int, (d.quantity * ratio)) as InvQty1 " +
                                    "FROM dbo.WMS_CustomBOMmst a WITH(NOLOCK) " +
                                    "INNER JOIN dbo.WMS_CustomKitDetails b WITH(NOLOCK) ON a.BOMLogID = b.BOMLogID " +
                                    "INNER JOIN dbo.WMS_CustomKitFGTrans c WITH(NOLOCK) ON a.BOMLotID = c.BOMLotID " +
                                    "INNER JOIN dbo.WMS_Inventory d WITH(NOLOCK) ON c.LMID = d.LMID " +
                                    "INNER JOIN WMS_ProductSuppliment e WITH(NOLOCK) ON a.ProductID = e.ProductSupplimentID " +
                                    "INNER JOIN WMS_ProductSuppliment f WITH(NOLOCK) ON a.AssemblyID = f.ProductSupplimentID " +
                                    "WHERE d.Quantity > 0 AND c.TransID = @TransID AND b.status = 1" +
                                    "Order by a.BOMLotID";

                SqlCommand cmd = new SqlCommand(cmdStr, cn);
                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;
                cmd.Parameters.AddWithValue("@TransID", transID);

                //if (assemblyID != null)
                //    cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyID;
                //else
                //    cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = DBNull.Value;

                cn.Open();
                da.Fill(ds);

                return ds;
            }
        }

        /// <summary>  
        /// Returns a CustomBOM object filled with the data taken from the input CustomBOMDetails
        /// </summary>
        private static CustomBOMKit GetCustomBOMKitFromCustomBOMKitDetails(CustomBOMKitDetails wMS_CustomBOM)
        {
            return wMS_CustomBOM != null ? new CustomBOMKit(
                wMS_CustomBOM.KitLogID,
                wMS_CustomBOM.BOMLogID,
                wMS_CustomBOM.BOMLotID,
                wMS_CustomBOM.ProductID,
                wMS_CustomBOM.AssemblyID,
                wMS_CustomBOM.FG_Qty,
                wMS_CustomBOM.Combo_Qty,
                wMS_CustomBOM.Status,
                wMS_CustomBOM.UpdatedDate,
                wMS_CustomBOM.ShipNo) : null;
        }

        /// <summary>
        /// Returns a list of CustomBOM objects filled with the data taken from the input list of CustomBOMDetails
        /// </summary>
        internal static ListCustomBOMKit GetCustomBOMKitListFromCustomBOMKitDetailsList(CustomBOMKitDetails.ListCustomBOMKitDetails recordset)
        {
            ListCustomBOMKit list_wMS_CustomBOM = new ListCustomBOMKit();
            recordset.ForEach(delegate(CustomBOMKitDetails record)
            {
                list_wMS_CustomBOM.Add(CustomBOMKit.GetCustomBOMKitFromCustomBOMKitDetails(record));
            });
            return list_wMS_CustomBOM;
        }
        #endregion
    }
}
