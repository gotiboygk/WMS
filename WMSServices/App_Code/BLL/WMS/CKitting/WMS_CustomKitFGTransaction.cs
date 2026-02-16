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
using System.Collections.Generic;
using System.Data.SqlClient;

/// <summary>
/// Summary description for WMS_CustomKitFGTransaction
/// </summary>
namespace QI.BLL.WMS.CKitting
{
    [Serializable]
    public partial class CustomKitFGTransaction : BaseWMS
    {
        #region ListCustomKitFGTransaction custom collection
        public partial class ListCustomKitFGTransaction : List<CustomKitFGTransaction>
        {
            public ListCustomKitFGTransaction() { }

            internal bool Save(string path)
            {
                return SaveAsXml(path, this);
            }

            internal List<CustomKitFGTransaction> Load(string path)
            {
                return LoadFromXml(path, this);
            }
        }
        #endregion

        #region constructors
        public CustomKitFGTransaction()
        {
        }


        public CustomKitFGTransaction(decimal kitFGTransID, decimal shipNo, decimal bomLotID, Int64 assemblyID, int qty, string lmid, decimal sapKitID, decimal sapDocNo, string reference, string status, DateTime? updatedDate, byte isActive)
        {
            this.KitFGTransID = KitFGTransID;
            this.ShipNo = shipNo;
            this.BOMLotID = bomLotID;
            this.AssemblyID = assemblyID;
            this.Quantity = qty;
            this.LMID = lmid;
            this.Status = status;
            this.SAPKitID = sapKitID;
            this.SAPDocNo = sapDocNo;
            this.Reference = reference;
            this.UpdatedDate = updatedDate;
            this.IsActive = isActive;
        }

        public CustomKitFGTransaction Clone()
        {
            CustomKitFGTransaction newCustomBOM = new CustomKitFGTransaction(
                this.KitFGTransID,
                this.ShipNo,
                this.BOMLotID,
                this.AssemblyID,
                this.Quantity,
                this.LMID,
                this.SAPKitID,
                this.SAPDocNo,
                this.Reference,
                this.Status,
                this.UpdatedDate,
                this.IsActive);
            return newCustomBOM;
        }
        #endregion

        #region properties
        private Decimal _kitFGTransID;
        public Decimal KitFGTransID
        {
            get
            {
                return _kitFGTransID;
            }
            set
            {
                _kitFGTransID = value;
            }
        }


        private Decimal _shipNo;
        public Decimal ShipNo
        {
            get { return _shipNo; }
            set { _shipNo = value; }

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


        private Int64 _assemblyID;
        public Int64 AssemblyID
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

        private int _quantity;
        public int Quantity
        {
            get
            {
                return _quantity;
            }
            set
            {
                _quantity = value;
            }
        }

        public string LastLMID { get; set; }

        private string _lmid;
        public string LMID
        {
            get
            {
                return _lmid;
            }
            set
            {
                _lmid = value;
            }
        }

        private string _reference;
        public string Reference
        {
            get
            {
                return _reference;
            }
            set
            {
                _reference = value;
            }
        }

        private Decimal _sapKitID;
        public Decimal SAPKitID
        {
            get
            {
                return _sapKitID;
            }
            set
            {
                _sapKitID = value;
            }
        }

        private Decimal _sapDocNo;
        public Decimal SAPDocNo
        {
            get
            {
                return _sapDocNo;
            }
            set
            {
                _sapDocNo = value;
            }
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

        private Byte _isActive;
        public Byte IsActive
        {
            get { return _isActive; }
            set { _isActive = value; }
        }

        public long OrderLineID { get; set; }
        //public string DefaultLookUpText
        //{
        //    get { return this.ProductSupplimentByProductID.DefaultLookUpText; }
        //    set { }
        //}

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

        //private ProductSuppliment _productsupplimentProductID = null;
        //public ProductSuppliment ProductSupplimentByProductID
        //{
        //    get
        //    {
        //        if (_productsupplimentProductID == null)
        //            _productsupplimentProductID = ProductSuppliment.GetProductSupplimentByID((Int64)this.ProductID);
        //        return _productsupplimentProductID;
        //    }
        //    set { }
        //}

        #endregion

        #region static methods

        /// <summary>
        ///  Returns a collection with all KitFGTrans by Trans Master ID
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static DataSet GetCustomKitFGTransByTransID(Int64 transID, string sortExpression, int startRowIndex, int maximumRows)
        {
            int pageIndex = GetPageIndex(startRowIndex, maximumRows);
            int pageSize = maximumRows;

            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_CustomKitFGTrans.TransID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM WMS_CustomKitFGTrans WITH(NOLOCK) where TransID = @transID)"
                //    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                string SQLString = "SELECT TOP(@End) * FROM WMS_CustomKitFGTrans WITH(NOLOCK) where TransID = @transID "
                    + "ORDER BY " + (sortExpression != "" ? sortExpression : "WMS_CustomKitFGTrans.TransID ASC");

                SqlCommand cmd = new SqlCommand(SQLString, cn);

                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@transID", SqlDbType.BigInt).Value = transID;
                //cmd.Parameters.Add("@BomLotID", SqlDbType.Decimal).Value = bomLotID;

                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                da.Fill(ds);
                return ds;
            }
        }


        /// <summary>
        ///  Returns a collection with all KitFGTrans by related IDs
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static DataSet GetCustomKitFGTransByTransLotID(Decimal shipNo, Int64 bomLotID, Int64 assemblyID, string sortExpression, int startRowIndex, int maximumRows)
        {
            int pageIndex = GetPageIndex(startRowIndex, maximumRows);
            int pageSize = maximumRows;

            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_CustomKitFGTrans.TransID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM WMS_CustomKitFGTrans WITH(NOLOCK) where ShipNo = @shipNo AND BOMLotID = @bomLotID AND AssemblyID = ISNULL(@assemblyID, AssemblyID) )"
                //    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                string SQLString = "SELECT TOP(@End) * FROM WMS_CustomKitFGTrans WITH(NOLOCK) where ShipNo = @shipNo AND BOMLotID = @bomLotID AND AssemblyID = ISNULL(@assemblyID, AssemblyID) "
                                    + " ORDER BY " + (sortExpression != "" ? sortExpression : "WMS_CustomKitFGTrans.TransID ASC");

                SqlCommand cmd = new SqlCommand(SQLString, cn);

                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@shipNo", SqlDbType.BigInt).Value = shipNo;
                cmd.Parameters.Add("@bomLotID", SqlDbType.BigInt).Value = bomLotID;
                cmd.Parameters.Add("@assemblyID", SqlDbType.BigInt).Value = assemblyID;
                //cmd.Parameters.Add("@BomLotID", SqlDbType.Decimal).Value = bomLotID;

                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                da.Fill(ds);
                return ds;
            }
        }


        /// <summary>
        ///  Returns a collection with all CustomKitFGTrans by related IDs
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static DataSet GetCustomKitFGTransByLotID(Int64 bomLotID, Int64 assemblyID, string sortExpression, int startRowIndex, int maximumRows)
        {
            int pageIndex = GetPageIndex(startRowIndex, maximumRows);
            int pageSize = maximumRows;

            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_CustomKitFGTrans.TransID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM WMS_CustomKitFGTrans WITH(NOLOCK) where BOMLotID = @bomLotID AND AssemblyID = ISNULL(@assemblyID, AsssemblyID) )"
                //    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_CustomKitFGTrans.TransID ASC");
                string SQLString = "SELECT TOP(@End) * FROM WMS_CustomKitFGTrans WITH(NOLOCK) where BOMLotID = @bomLotID AND AssemblyID = ISNULL(@assemblyID, AsssemblyID) "
                    + " ORDER BY " + (sortExpression != "" ? sortExpression : "WMS_CustomKitFGTrans.TransID ASC");

                SqlCommand cmd = new SqlCommand(SQLString, cn);

                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@bomLotID", SqlDbType.BigInt).Value = bomLotID;
                cmd.Parameters.Add("@assemblyID", SqlDbType.BigInt).Value = assemblyID;
                //cmd.Parameters.Add("@BomLotID", SqlDbType.Decimal).Value = bomLotID;

                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                da.Fill(ds);
                return ds;
            }
        }

        /// <summary>
        ///  Returns a collection with all CustomKitFGTrans by related IDs
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static DataSet GetCustomKitFGTransDailySeqID(long whsuppid, long? assemblyID)
        {
            //int pageIndex = GetPageIndex(startRowIndex, maximumRows);
            //int pageSize = maximumRows;

            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_CustomKitFGTrans.TransID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM WMS_CustomKitFGTrans WITH(NOLOCK) where BOMLotID = @bomLotID AND AssemblyID = ISNULL(@assemblyID, AsssemblyID) )"
                //    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_CustomKitFGTrans.TransID ASC");
                //string SQLString = "SELECT ROW_NUMBER() OVER (ORDER BY BomLotID) AS ID, BomLotID, AssemblyID "; // (PARTITION BY BomLotID ORDER BY UpdatedDate)
                //SQLString += "FROM WMS_CustomKitFGTrans WITH(NOLOCK) WHERE (UpdatedDate BETWEEN @UpdatedDateBegin AND @UpdatedDateEnd) AND ";
                //SQLString += "AssemblyID = ISNULL(@AssemblyID, AssemblyID) AND ";
                //SQLString += "Status = 1 AND IsActive = 1";
                //    + " ORDER BY " + (sortExpression != "" ? sortExpression : "WMS_CustomKitFGTrans.TransID ASC");

                //string SQLString = "SELECT CONVERT(varchar(8), UpdatedDate, 112) + ' - ' + ";
                //SQLString += "CAST(ROW_NUMBER() OVER (PARTITION BY CONVERT(varchar(8), UpdatedDate, 112) ORDER BY BomLotID) AS VARCHAR) AS ID ";
                //SQLString += ", BomLotID, AssemblyID ";
                //SQLString += "FROM WMS_CustomKitFGTrans WITH(NOLOCK) WHERE ";
                //SQLString += "AssemblyID = ISNULL(@AssemblyID, AssemblyID) AND ";
                //SQLString += "Status = 1 AND IsActive = 1";

                //CONVERT(DATETIME, FLOOR(CONVERT(FLOAT, GETDATE())))

                SqlCommand cmd = new SqlCommand("WMS_GetCustomKitFGTransDailySeqID", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                // cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                //cmd.Parameters.Add("@bomLotID", SqlDbType.BigInt).Value = bomLotID;                
                //cmd.Parameters.Add("@BomLotID", SqlDbType.Decimal).Value = bomLotID;

                //cmd.Parameters.Add("@UpdatedDateBegin", SqlDbType.DateTime).Value = updatedDate;
                //cmd.Parameters.Add("@UpdatedDateEnd", SqlDbType.DateTime).Value = updatedDate.AddDays(1);
                cmd.Parameters.AddWithValue("@whsuppid", whsuppid);
                cmd.Parameters.AddWithValue("@assemblyID", assemblyID);

                cn.Open();

                //SELECT ROW_NUMBER() OVER(ORDER BY BomLotID) AS ID, BomLotID 
                //FROM WMS_CustomKitFGTrans WITH(NOLOCK)
                //WHERE UpdatedDate BETWEEN '' AND '' AND
                //Status = 1 AND IsActive = 1

                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                da.Fill(ds);
                return ds;
            }
        }


        /// <summary>
        ///  Returns a collection with all CustomKitFGTrans by related IDs
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static string GetCustomKitFGTransLMID(Int64 bomLotID)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_CustomKitFGTrans.TransID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM WMS_CustomKitFGTrans WITH(NOLOCK) where BOMLotID = @bomLotID AND AssemblyID = ISNULL(@assemblyID, AsssemblyID) )"
                //    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_CustomKitFGTrans.TransID ASC");
                string SQLString = "SELECT TOP 1 LMID FROM WMS_CustomKitFGTrans WITH(NOLOCK) where BOMLotID = @bomLotID AND StatusID = 1 ";
                SQLString += " ORDER BY UpdatedDate DESC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);

                cmd.Parameters.Add("@bomLotID", SqlDbType.BigInt).Value = bomLotID;
                //cmd.Parameters.Add("@assemblyID", SqlDbType.BigInt).Value = assemblyID;
                //cmd.Parameters.Add("@BomLotID", SqlDbType.Decimal).Value = bomLotID;

                cn.Open();

                return cmd.ExecuteScalar().ToString();
            }
        }

        /// <summary>
        ///  Returns a collection with all CustomKitFGTrans by related IDs
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static string[] GetCustomKitFGTransLMIDArray(Int64 bomLotID)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_CustomKitFGTrans.TransID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM WMS_CustomKitFGTrans WITH(NOLOCK) where BOMLotID = @bomLotID AND AssemblyID = ISNULL(@assemblyID, AsssemblyID) )"
                //    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_CustomKitFGTrans.TransID ASC");
                string SQLString = "SELECT LMID FROM WMS_CustomKitFGTrans WITH(NOLOCK) where BOMLotID = @bomLotID AND StatusID = 1 ";

                SqlCommand cmd = new SqlCommand(SQLString, cn);

                cmd.Parameters.Add("@bomLotID", SqlDbType.BigInt).Value = bomLotID;
                //cmd.Parameters.Add("@assemblyID", SqlDbType.BigInt).Value = assemblyID;
                //cmd.Parameters.Add("@BomLotID", SqlDbType.Decimal).Value = bomLotID;

                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                da.Fill(ds);
                //return cmd.ExecuteScalar().ToString();

                DataTable dt;
                dt = ds.Tables[0];
                return dt.AsEnumerable().Select(a => a["LMID"].ToString()).ToArray();


                //string[] returnArray = new string[ds.Tables[0].Rows.Count];

                //for (int i = 0; i < returnArray.Length; i++)                
                //    returnArray[i] = ds.Tables[0].Rows[i][0].ToString();

                //return returnArray;

            }
        }

        //SELECT b.* FROM WMS_ProductTransaction a WITH(NOLOCK)
        //INNER JOIN
        //WMS_ProductTransaction b WITH(NOLOCK)
        //ON a.UpdatedDate = b.UpdatedDate AND
        //a.TransTypeID = b.TransTypeID
        //WHERE a.TransTypeID = 2
        //AND a.LMID = 'kpsBOiPjzYRpJebxF7Tj'
        //AND NOT b.LMID = 'kpsBOiPjzYRpJebxF7Tj'

        /// <summary>
        ///  Returns a collection with all CustomKitFGTrans by related IDs
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static string[] GetCustomKitFGTransStockInLMIDArray(Int64 bomLotID, Boolean srcLMIDInclude)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                String SQLString = string.Empty;

                //SQLString += "SELECT LMID FROM WMS_CustomKitFGTrans WITH(NOLOCK) where BOMLotID = @bomLotID AND Status = 1 ";

                SQLString += "WITH KitStockIn_LMID(LMID) AS ";
                SQLString += "(";
                SQLString += "SELECT LMID FROM WMS_CustomKitFGTrans WITH(NOLOCK) where BOMLotID = @bomLotID AND StatusID = 1 ";
                SQLString += ")";

                SQLString += "SELECT b.LMID FROM WMS_ProductTransaction a WITH(NOLOCK) ";
                SQLString += "INNER JOIN ";
                SQLString += "WMS_ProductTransaction b WITH(NOLOCK) ";
                SQLString += "ON a.UpdatedDate = b.UpdatedDate AND ";
                SQLString += "a.TransTypeID = b.TransTypeID ";
                SQLString += "INNER JOIN KitStockIn_LMID c ";
                SQLString += "ON a.LMID = c.LMID ";

                if (!srcLMIDInclude)
                    SQLString += "AND NOT b.LMID = c.LMID ";

                SQLString += "WHERE a.TransTypeID = 2";

                SqlCommand cmd = new SqlCommand(SQLString, cn);

                cmd.Parameters.Add("@bomLotID", SqlDbType.BigInt).Value = bomLotID;
                //cmd.Parameters.Add("@assemblyID", SqlDbType.BigInt).Value = assemblyID;
                //cmd.Parameters.Add("@BomLotID", SqlDbType.Decimal).Value = bomLotID;

                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                da.Fill(ds);
                //return cmd.ExecuteScalar().ToString();

                DataTable dt;
                dt = ds.Tables[0];
                return dt.AsEnumerable().Select(a => a["LMID"].ToString()).ToArray();


                //string[] returnArray = new string[ds.Tables[0].Rows.Count];

                //for (int i = 0; i < returnArray.Length; i++)                
                //    returnArray[i] = ds.Tables[0].Rows[i][0].ToString();

                //return returnArray;

            }
        }

        /// <summary>
        ///  Returns a collection with all CustomKitFGTrans by related IDs
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, true)]
        public static Inventory.ListInventory GetCustomKitLMIDInventories(Int64 bomLotID, Boolean srcLMIDInclude)
        {
            Inventory.ListInventory invList = new Inventory.ListInventory();

            string[] lmidArray = GetCustomKitFGTransStockInLMIDArray(bomLotID, srcLMIDInclude);

            foreach (string lmid in lmidArray)
            {
                Inventory inv = Inventory.GetInventoryByID(lmid);

                if (inv.Status == "StockIn" && StockType.GetStockTypeByID(inv.StockTypeID ?? 0).IsAllowPicking) // need to double-check by Paul Tam on 20101223
                    invList.Add(inv);
            }

            return invList;
        }

        //Inventory inventory = Inventory.GetInventoryByID(kitLMID);

        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static long? GetCustomKitFGMaxTransID()
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT ISNULL(MAX(TransID),0) AS TransID FROM WMS_CustomKitFGTrans WITH(NOLOCK)"), cn);
                // SELECT IDENT_CURRENT('WMS_CustomKitFGTrans') + IDENT_INCR('WMS_CustomKitFGTrans')

                cn.Open();

                //return (long)cmd.ExecuteScalar();
                return (long?)cmd.ExecuteScalar();
            }
        }

        /// <summary>
        /// Insert a CustomKitFGTrans
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Insert, true)]
        public static int InsertCustomKitFGTrans(long orderlineid, decimal shipNo, long bomLotID, long assemblyID, decimal qty, string lmid, int status, string sapKitID, string sapDocNo, string reference, DateTime? updatedDate, Boolean isActive, int UpdatedBy)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                #region Commented by chris ay - changed to stored prod
                //SqlCommand cmd = new SqlCommand("INSERT INTO WMS_CustomKitFGTrans (TransID, ShipNo, BOMLotID, AssemblyID, Quantity, Description, SAPKitID, SAPDocNo, Ref, Status, IsActive, UpdatedDate) VALUES (@TransID, @ShipNo, @BOMLotID, @AssemblyID, @Quantity, @Description, @SAPKitID, @SAPDocNo, @Ref, @Status, @IsActive, @UpdatedDate)", cn);

                //cmd.Parameters.Add("@TransID", SqlDbType.BigInt).Value = transID;

                //SqlCommand cmd = new SqlCommand("INSERT INTO WMS_CustomKitFGTrans (OrderLineID, ShipNo, BOMLotID, " +
                //"AssemblyID, Quantity, LMID, SAPKitID, SAPDocNo, Ref, StatusID, IsActive, UpdatedDate, UpdatedBy) VALUES ( " +
                //"@OrderLineID, @ShipNo, @BOMLotID, @AssemblyID, @Quantity, @LMID, @SAPKitID, @SAPDocNo, @Ref, @StatusID, @IsActive, @UpdatedDate, @UpdatedBy)", cn);

                //cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderlineid;
                //cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = shipNo;
                //cmd.Parameters.Add("@BOMLotID", SqlDbType.BigInt).Value = bomLotID;
                //cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyID;
                //cmd.Parameters.Add("@Quantity", SqlDbType.Decimal).Value = qty;
                //cmd.Parameters.Add("@LMID", SqlDbType.NChar).Value = lmid;
                ////cmd.Parameters.Add("@Status", SqlDbType.NChar).Value = status;
                //cmd.Parameters.Add("@Status", SqlDbType.Int).Value = status; //20101129, Paul, wait for change
                //cmd.Parameters.Add("@SAPKitID", SqlDbType.NChar).Value = sapKitID;
                //cmd.Parameters.Add("@SAPDocNo", SqlDbType.NChar).Value = sapDocNo;
                //cmd.Parameters.Add("@Ref", SqlDbType.NChar).Value = reference;
                //cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
                //cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)updatedDate ?? DBNull.Value;
                //cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = UpdatedBy; 
                #endregion

                cn.Open();
                var trans = cn.BeginTransaction();

                try
                {
                    var cmd = new SqlCommand("WMS_InsertCustomKitFGTrans", cn, trans);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@shipno", shipNo);
                    cmd.Parameters.AddWithValue("@bomlotid", bomLotID);
                    cmd.Parameters.AddWithValue("@assemblyid", assemblyID);
                    cmd.Parameters.AddWithValue("@quantity", qty);
                    cmd.Parameters.AddWithValue("@lmid", lmid);
                    cmd.Parameters.AddWithValue("@sapkitID", sapKitID);
                    cmd.Parameters.AddWithValue("@sapdocno", sapDocNo);
                    cmd.Parameters.AddWithValue("@ref", reference);
                    cmd.Parameters.AddWithValue("@statusid", status);
                    cmd.Parameters.AddWithValue("@isactive", isActive);
                    cmd.Parameters.AddWithValue("@updatedby", UpdatedBy);
                    cmd.Parameters.AddWithValue("@orderlineid", orderlineid);
                    cmd.Parameters.AddWithValue("@remarks", "");
                    int ret = cmd.ExecuteNonQuery();

                    if (ret == 0)
                        throw new Exception(string.Format("No record is updated. ShipNo: {0}, BOMLot: {1}, OrderLineID: {2}", shipNo, bomLotID, orderlineid));

                    trans.Commit();
                    return ret;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    throw ex;
                }
            }
        }


        /// <summary>
        /// Update a CustomKitFGTrans
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateCustomKitFGTrans(Int64 transID, Decimal shipNo, Int64 bomLotID, Int64 assemblyID, Decimal qty, string lmid, int status, string sapKitID, string sapDocNo, string reference, DateTime? updatedDate, bool isActive)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_CustomKitFGTrans SET Quantity = @Quantity, LMID = @LMID, SAPKitID = @SAPKitID, SAPDocNo = @SAPDocNo, Ref = @Ref, StatusID = @StatusID, IsActive = @IsActive, UpdatedDate = @UpdatedDate " +
                    "WHERE TransID = @TransID AND ShipNo = ISNULL(@ShipNo, ShipNo) AND BOMLotID = ISNULL(@BOMLotID, BOMLotID) AND AssemblyID = ISNULL(@AssemblyID, AssemblyID) ", cn);

                cmd.Parameters.Add("@TransID", SqlDbType.BigInt).Value = transID;
                cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = shipNo;
                cmd.Parameters.Add("@BOMLotID", SqlDbType.BigInt).Value = bomLotID;
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyID;
                cmd.Parameters.Add("@Quantity", SqlDbType.Decimal).Value = qty;
                cmd.Parameters.Add("@LMID", SqlDbType.NChar).Value = lmid;
                cmd.Parameters.Add("@SAPKitID", SqlDbType.NChar).Value = sapKitID;
                cmd.Parameters.Add("@SAPDocNo", SqlDbType.NChar).Value = sapDocNo;
                cmd.Parameters.Add("@Ref", SqlDbType.NChar).Value = reference;
                cmd.Parameters.Add("@StatusID", SqlDbType.Int).Value = status;
                cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)updatedDate ?? DBNull.Value;

                cn.Open();

                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }

        /// <summary>
        /// Update a CustomKitFGTrans
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Update, true)]
        public static bool UpdateCustomKitFGTransStatus(Int64 transID, int status, DateTime updatedDate, bool isActive)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_CustomKitFGTrans SET StatusID = @StatusID, IsActive = @IsActive, UpdatedDate = @UpdatedDate " +
                    "WHERE TransID = @TransID ", cn);

                cmd.Parameters.Add("@TransID", SqlDbType.BigInt).Value = transID;
                cmd.Parameters.Add("@StatusID", SqlDbType.Int).Value = status;
                cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = updatedDate;

                cn.Open();

                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }


        /// <summary>
        /// Returns an object of CustomBOM for Reporting
        /// </summary>
        [System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, false)]
        public static DataSet GetCustomBOMFGTransReport(long whsuppid, long? transID, decimal? shipNo, DateTime? fromDate, DateTime? toDate)
        {
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                //String cmdStr = string.Empty;

                //cmdStr += "SELECT UpdatedDate, ShipNo, SAPDocNo, NULL AS OrderNo, Quantity FROM WMS_CustomKitFGTrans WITH(NOLOCK) ";
                //cmdStr += "WHERE TransID = ISNULL(@TransID, TransID) ";
                //cmdStr += "AND ShipNo = ISNULL(@ShipNo, ShipNo) AND NOT ShipNo = 0 ";
                //cmdStr += "AND UpdatedDate BETWEEN ISNULL(@FromDate, UpdatedDate) AND ISNULL(@ToDate, UpdatedDate)";
                fromDate = fromDate.HasValue ? fromDate.Value : System.Data.SqlTypes.SqlDateTime.MinValue.Value;
                toDate = toDate.HasValue ? toDate.Value.AddDays(1) : System.Data.SqlTypes.SqlDateTime.MaxValue.Value;

                String cmdStr =
"SELECT CONVERT(varchar(8), a.UpdatedDate, 112) + ' - ' + CAST(ROW_NUMBER() OVER (PARTITION BY CONVERT(varchar(8), a.UpdatedDate, 112) " +
"ORDER BY a.TransID) AS VARCHAR) AS ID, " +
"a.UpdatedDate, " +
"a.ShipNo, " +
"c.saprefno as SAPDocNo, " +
"c.dono, " +
"b.ProductDesc, " +
"b.ProductID, " +
"a.Quantity " +
"FROM WMS_CustomKitFGTrans a WITH(NOLOCK) " +
"INNER JOIN dbo.WMS_ProductSuppliment b WITH(NOLOCK) ON a.AssemblyID = b.ProductSupplimentID " +
"LEFT JOIN dbo.mySAP_GoodsIssue c WITH(NOLOCK) ON c.movementtype = 601 AND a.shipno = c.somsshipmentno " +
"INNER JOIN dbo.WMS_OrderLine d WITH(NOLOCK) ON a.orderlineid = d.orderlineid " +
"INNER JOIN dbo.WMS_OrderHeader e WITH(NOLOCK) ON d.orderheaderid = e.orderheaderid " +
"WHERE a.TransID = ISNULL(@TransID, a.TransID) " +
"AND e.WareHouseSupplimentID = @warehousesupplimentid " +
"AND a.ShipNo = ISNULL(@ShipNo, a.ShipNo) AND NOT a.ShipNo = 0 " +
"AND a.StatusID = 3 AND a.IsActive = 1 " +
"AND a.UpdatedDate BETWEEN @FromDate AND @ToDate ";


                SqlCommand cmd = new SqlCommand(cmdStr, cn);
                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                cmd.Parameters.Add("@warehousesupplimentid", SqlDbType.BigInt).Value = whsuppid;

                if (transID != null)
                    cmd.Parameters.Add("@TransID", SqlDbType.BigInt).Value = transID;
                else
                    cmd.Parameters.Add("@TransID", SqlDbType.BigInt).Value = DBNull.Value;

                if (shipNo != null)
                    cmd.Parameters.Add("@ShipNo", SqlDbType.BigInt).Value = shipNo;
                else
                    cmd.Parameters.Add("@ShipNo", SqlDbType.BigInt).Value = DBNull.Value;

                if (fromDate != null)
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate;
                else
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = DBNull.Value;

                if (toDate != null)
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate;
                else
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = DBNull.Value;

                cn.Open();

                da.Fill(ds);

                return ds;
            }
        }


        #endregion

    }
}

