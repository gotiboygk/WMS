using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Web.Script.Services;
using System.Web.Services;
using System.Xml;
using QI.BLL.WMS;
using Parameters;
using QI.BLL.Services;

namespace QI.BLL.Inventory
{
    /// <summary>
    /// Summary description for WMSQNDBService
    /// </summary>
    [WebService(Namespace = "http://TSOL.QI.WMS.WS/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [Microsoft.Web.Services3.Policy("ServerPolicy")]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    public class WMSQNDBService : System.Web.Services.WebService
    {
        public WMSQNDBService()
        {

            //Uncomment the following line if using designed components 
            //InitializeComponent(); 
        }

        #region Supplier

        /// <summary>
        /// Returns a collection with all Supplier
        /// </summary>
        ///LOCAL
        public Supplier.ListSupplier GetSuppliers()
        {
            return GetSuppliers("", 0, Int32.MaxValue);
        }
        /// <summary>
        /// Returns a collection with all Supplier
        /// </summary>
        [WebMethod]
        public Supplier.ListSupplier GetSuppliers(string sortExpression, int startRowIndex, int maximumRows)
        {
            return Supplier.GetSuppliers(sortExpression, startRowIndex, maximumRows);
        }

        /// <summary>
        /// Returns the total number of Supplier
        /// </summary>
        [WebMethod]
        public int GetSuppliersCount()
        {
            return Supplier.GetSuppliersCount();
        }

        /// <summary>
        /// Returns an object of Supplier filtered by id
        /// </summary>
        [WebMethod]
        public Supplier GetSupplierByID(string supplierID)
        {
            return Supplier.GetSupplierByID(supplierID);
        }

        // add by raymond chiu on 31-Dec-2009
        [WebMethod]
        public bool UpdateSupplier(Supplier supplier)
        {
            return Supplier.UpdateSupplier(supplier);
        }

        // add by raymond chiu on 04-Jan-2010
        [WebMethod]
        public int InsertSupplier(Supplier supplier)
        {
            return Supplier.InsertSupplier(supplier);
        }

        // add by raymond chiu on 04-Jan-2010
        [WebMethod]
        public bool DeleteSupplier(string supplierID)
        {
            return Supplier.DeleteSupplier(supplierID);
        }
        #endregion

        #region Courier

        /// <summary>
        /// Returns a collection with all Courier
        /// </summary>
        ///LOCAL
        public Courier.ListCourier GetCouriers()
        {
            return GetCouriers("", 0, Int32.MaxValue);
        }
        /// <summary>
        /// Returns a collection with all Courier
        /// </summary>
        [WebMethod]
        public Courier.ListCourier GetCouriers(string sortExpression, int startRowIndex, int maximumRows)
        {
            return Courier.GetCouriers(sortExpression, startRowIndex, maximumRows);
        }

        /// <summary>
        /// Returns a collection with all Courier
        /// </summary>
        [WebMethod]
        public List<DropdownListModelString> GetCourierLites(string sortExpression, int startRowIndex, int maximumRows)
        {
            Courier.ListCourier couriers = Courier.GetCouriers(sortExpression, startRowIndex, maximumRows);

            var lites = from c in couriers
                        select new DropdownListModelString 
                            {
                                DataText = c.Fullname,
                                DataValue = c.ID
                            };
            return lites.ToList();
        }

        /// <summary>
        /// Returns the total number of Courier
        /// </summary>
        [WebMethod]
        public int GetCouriersCount()
        {
            return Courier.GetCouriersCount();
        }

        /// <summary>
        /// Returns an object of Courier filtered by id
        /// </summary>
        [WebMethod]
        public Courier GetCourierByID(string iD)
        {
            return Courier.GetCourierByID(iD);
        }

        #endregion

        #region ValidCoutry

        /// <summary>
        /// Returns a collection with all ValidCountry
        /// </summary>
        ///LOCAL
        public ValidCountry.ListValidCountry GetValidCountries()
        {
            return GetValidCountries("", 0, Int32.MaxValue);
        }
        /// <summary>
        /// Returns a collection with all ValidCountry
        /// </summary>
        [WebMethod]
        public ValidCountry.ListValidCountry GetValidCountries(string sortExpression, int startRowIndex, int maximumRows)
        {
            return ValidCountry.GetValidCountries(sortExpression, startRowIndex, maximumRows);
        }

        /// <summary>
        /// Returns a collection with all ValidCountry
        /// </summary>
        [WebMethod]
        public List<DropdownListModelString> GetCountryLites(string sortExpression, int startRowIndex, int maximumRows)
        {
            ValidCountry.ListValidCountry countries = ValidCountry.GetValidCountries(sortExpression, startRowIndex, maximumRows);

            var lites = from c in countries
                        orderby c.DefaultLookUpText ascending
                        select new DropdownListModelString
                            {
                                DataText = c.DefaultLookUpText,
                                DataValue = c.CountryCode
                            };

            return lites.ToList();
        }

        /// <summary>
        /// Returns the total number of ValidCountry
        /// </summary>
        [WebMethod]
        public int GetValidCountriesCount()
        {
            return ValidCountry.GetValidCountriesCount();
        }

        /// <summary>
        /// Returns the total number of ValidCountry
        /// </summary>
        [WebMethod]
        public string GetCountryCode(String countryName)
        {
            return ValidCountry.GetCountryCode(countryName);
        }

        /// <summary>
        /// Returns an object of ValidCountry filtered by id
        /// </summary>
        [WebMethod]
        public ValidCountry GetValidCountryByID(string countryCode)
        {
            return ValidCountry.GetValidCountryByID(countryCode);
        }


        #endregion

        #region ValidWareHouse

        /// <summary>
        /// Returns a collection with all ValidWareHouse
        /// </summary>
        ///LOCAL
        public ValidWareHouse.ListValidWareHouse GetValidWareHouses()
        {
            return GetValidWareHouses("", 0, Int32.MaxValue);
        }
        /// <summary>
        /// Returns a collection with all ValidWareHouse
        /// </summary>
        [WebMethod]
        public ValidWareHouse.ListValidWareHouse GetValidWareHouses(string sortExpression, int startRowIndex, int maximumRows)
        {
            return ValidWareHouse.GetValidWareHouses(sortExpression, startRowIndex, maximumRows);
        }

        /// <summary>
        /// Returns the total number of ValidWareHouse
        /// </summary>
        [WebMethod]
        public int GetValidWareHousesCount()
        {
            return ValidWareHouse.GetValidWareHousesCount();
        }



        /// <summary>
        /// Returns an object of ValidWareHouse filtered by id
        /// </summary>
        [WebMethod]
        public ValidWareHouse GetValidWareHouseByID(int wareHouseID)
        {
            return ValidWareHouse.GetValidWareHouseByID(wareHouseID);
        }

        #endregion

        #region  Product

        /// <summary>
        /// Returns a collection with all Product
        /// </summary>
        ///LOCAL
        public Product.ListProduct GetProducts()
        {
            return GetProducts("", 0, Int32.MaxValue);
        }
        /// <summary>
        /// Returns a collection with all Product
        /// </summary>
        [WebMethod]
        public Product.ListProduct GetProducts(string sortExpression, int startRowIndex, int maximumRows)
        {
            return Product.GetProducts(sortExpression, startRowIndex, maximumRows);
        }


        /// <summary>
        /// Returns the total number of Product
        /// </summary>
        [WebMethod]
        public int GetProductsCount()
        {
            return Product.GetProductsCount();
        }

        /// <summary>
        /// Returns the total number of Product
        /// </summary>
        [WebMethod]
        public bool IsProductCodeAvailable(string prodCode)
        {
            return QI.DAL.InstanceProvider.SiteProvider.Inventory.IsProductCodeAvailable(prodCode);
        }

        //Add by raymond chiu on 2010-Jan-04
        [WebMethod]
        public bool IsSupplierIDAvailable(string supplierID)
        {
            return QI.DAL.InstanceProvider.SiteProvider.Inventory.IsSupplierIDAvailable(supplierID);
        }
        /// <summary>
        /// Returns a collection with all Product Which are not available in WMS database
        /// </summary>
        [WebMethod]
        public Product.ListProduct GetProductsFromQNDB()
        {
            return Product.GetProductListFromProductDetailsList(QI.DAL.InstanceProvider.SiteProvider.Inventory.GetProductsQNDB());
        }

        /// <summary>
        /// Returns an object of Product filtered by id
        /// </summary>
        [WebMethod]
        public Product GetProductByID(string prodCode)
        {
            return Product.GetProductByID(prodCode);
        }


        /// <summary>
        /// Insert a Product
        /// </summary>
        [WebMethod]
        public int InsertProduct(string prodCode, string prodName, string mintName, string category, bool? discontinued, int availability, string availCode, string finishDesc, string goldContent, string silverContent, string platinumContent, decimal? denomination, string denomUnit, Int64 mintage, string designer, DateTime? issueDate, string issueAuth, string endorseAuth, byte[] prodTop, byte[] prodSide, bool availCV, bool availforOrder, string prodImageSide, string prodImageTop, string prodThumbNail, string theme, string edge, Byte specialFlag, bool? availforCan, Byte? onPromo, decimal? unitPrice, decimal? mintingCost, string diameter, string weight, bool alertFlag, int alertLevel, Int64? currentQuantity, string prodGroup, int stockAlertlevel, bool? stockAlertFlag)
        {
            return Product.InsertProduct(prodCode, prodName, mintName, category, discontinued, availability, availCode, finishDesc, goldContent, silverContent, platinumContent, denomination, denomUnit, mintage, designer, issueDate, issueAuth, endorseAuth, prodTop, prodSide, availCV, availforOrder, prodImageSide, prodImageTop, prodThumbNail, theme, edge, specialFlag, availforCan, onPromo, unitPrice, mintingCost, diameter, weight, alertFlag, alertLevel, currentQuantity, prodGroup, stockAlertlevel, stockAlertFlag);
        }

        /// <summary>
        /// Update a Product
        /// </summary>
        ///LOCAL
        public bool UpdateProduct(string prodCode, string prodName, string mintName, string category, bool? discontinued, int availability, string availCode, string finishDesc, string goldContent, string silverContent, string platinumContent, decimal? denomination, string denomUnit, Int64 mintage, string designer, DateTime? issueDate, string issueAuth, string endorseAuth, byte[] prodTop, byte[] prodSide, bool availCV, bool availforOrder, string prodImageSide, string prodImageTop, string prodThumbNail, string theme, string edge, Byte specialFlag, bool? availforCan, Byte? onPromo, decimal? unitPrice, decimal? mintingCost, string diameter, string weight, bool alertFlag, int alertLevel, Int64? currentQuantity, string prodGroup, int stockAlertlevel, bool? stockAlertFlag)
        {
            Product product = new Product();
            product.ProdCode = prodCode;
            product.ProdName = prodName;
            product.MintName = mintName;
            product.Category = category;
            product.Discontinued = discontinued;
            product.Availability = availability;
            product.AvailCode = availCode;
            product.FinishDesc = finishDesc;
            product.FinishDesc = finishDesc;
            product.GoldContent = goldContent;
            product.SilverContent = silverContent;
            product.PlatinumContent = platinumContent;
            product.Denomination = denomination;

            product.DenomUnit = denomUnit;
            product.Mintage = mintage;
            product.Designer = designer;
            product.IssueDate = issueDate;
            product.IssueAuth = issueAuth;
            product.EndorseAuth = endorseAuth;
            product.ProdTop = prodTop;
            product.ProdSide = prodSide;
            product.AvailCV = availCV;
            product.AvailforOrder = availforOrder;
            product.ProdImageSide = prodImageSide;
            product.ProdImageTop = prodImageTop;
            product.ProdThumbNail = prodThumbNail;
            product.Theme = theme;
            product.Edge = edge;
            product.SpecialFlag = specialFlag;
            product.AvailforCan = availforCan;

            product.OnPromo = onPromo;
            product.UnitPrice = unitPrice;
            product.MintingCost = mintingCost;
            product.Weight = weight;
            product.AlertFlag = alertFlag;
            product.AlertLevel = alertLevel;
            product.CurrentQuantity = currentQuantity;

            product.ProdGroup = prodGroup;
            product.StockAlertlevel = stockAlertlevel;
            product.StockAlertFlag = stockAlertFlag;

            return UpdateProduct(product);

        }

        /// <summary>
        /// Update a Product
        /// </summary>
        [WebMethod]
        public bool UpdateProduct(Product product)
        {
            return Product.UpdateProduct(product);
        }


        /// <summary>
        /// Delete a Product
        /// </summary>
        [WebMethod]
        public bool DeleteProduct(string prodCode)
        {
            return Product.DeleteProduct(prodCode);
        }


        #endregion

        #region Custom Class

        /// <summary>
        /// Class for contain shipment info, used for stockist search and repoffice search
        /// </summary>
        [Serializable]
        public class ShipmentInfo
        {
            public decimal ShipNo { get; set; }
            public string ProdCode { get; set; }
            public int Quantity { get; set; }
            public string SerialNo { get; set; }
            public long? BOMLotID { get; set; }
        }

        #endregion

        #region Report Function 1

        [WebMethod]
        public DataSet GetSKUReport(string prodCode, long wareHouseSuppID)
        {
            //int pageIndex = GetPageIndex(startRowIndex, maximumRows);
            //int pageSize = maximumRows;

            //new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString)
            using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            {
                string SQLString = "WMS_Report_SKU";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar, 13).Value = (object)prodCode ?? DBNull.Value;
                //cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar, 13).Value = (object)prodCode ?? DBNull.Value;
                cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar, 13).Value = prodCode;
                cmd.Parameters.Add("@WHSuppID", SqlDbType.BigInt).Value = wareHouseSuppID;

                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                da.Fill(ds);
                return ds;
            }
        }

        [WebMethod]
        public DataSet GetOutgoingReportStockist(DateTime dtFrom, DateTime dtTo, int warehouseID, int opCode)
        {
            //int pageIndex = GetPageIndex(startRowIndex, maximumRows);
            //int pageSize = maximumRows;

            //new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString)
            //using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
            {
                //string SQLString = "Inventory_Test.dbo.WMS_RPT_OutgoingReportStockist";

                SqlCommand cmd = new SqlCommand("WMS_RPT_OutgoingReportStockist", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@DayFr", SqlDbType.DateTime).Value = dtFrom;
                cmd.Parameters.Add("@DayTo", SqlDbType.DateTime).Value = dtTo;
                cmd.Parameters.Add("@warehouseid", SqlDbType.Int).Value = warehouseID;
                cmd.Parameters.Add("@Code", SqlDbType.Int).Value = opCode;

                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                da.Fill(ds);
                return ds;
            }
        }


        [WebMethod]
        public DataSet GetOutgoingReport(DateTime dtFrom, DateTime dtTo, string earnType, string prodCode, string countryCode, string courierID, string opCode, int warehouseID)
        {
            //int pageIndex = GetPageIndex(startRowIndex, maximumRows);
            //int pageSize = maximumRows;

            //new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString)
            //using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            //{
            //    string SQLString = "Inventory_Test.dbo.WMS_RPT_OutgoingReport";

            //string SQLString = "EXEC Inventory_Test.dbo.WMS_RPT_OutgoingReport '2010-08-18', '2010-09-03', '%', '%', '%', '%', 1, '0'";
            using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_RPT_OutgoingReport", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@DayFr", SqlDbType.DateTime).Value = dtFrom;
                cmd.Parameters.Add("@DayTo", SqlDbType.DateTime).Value = dtTo;
                cmd.Parameters.Add("@Earntype", SqlDbType.VarChar).Value = earnType;
                cmd.Parameters.Add("@Prodcode", SqlDbType.VarChar).Value = prodCode;
                cmd.Parameters.Add("@countrycode", SqlDbType.VarChar).Value = countryCode;
                cmd.Parameters.Add("@courierid", SqlDbType.VarChar).Value = courierID;
                cmd.Parameters.Add("@warehouseid", SqlDbType.Int).Value = warehouseID;
                cmd.Parameters.Add("@Code", SqlDbType.VarChar).Value = opCode;

                cmd.CommandTimeout = 300; //300 seconds, 5 minutes

                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter();
                //SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                da.Fill(ds);
                return ds;
            }
        }

        [WebMethod]
        public DataSet GetTCODetails(string tco)
        {
            //int pageIndex = GetPageIndex(startRowIndex, maximumRows);
            //int pageSize = maximumRows;

            //new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString)
            //using (SqlConnection cn = new SqlConnection(Globals.Settings.WMS.ConnectionString))
            //{
            using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
            {
                //string SQLString = "USE Inventory_Test;";

                string SQLString = "SELECT ISNULL(shipheader.tco, '') AS TCO , tcoaddress.Addr1 AS Address1 , tcoaddress.Addr2 AS Address2, tcoaddress.City, ";
                SQLString += "tcoaddress.ZipCode, tcoaddress.State, ISNULL(validcountry.Countryname, '') AS CountryName , ";
                SQLString += "(CASE WHEN nature = 'I' THEN tcONameindividual.checkname else tcONamecorporate.checkname end)AS TCOName , ";
                SQLString += "A.CONtactno AS home , B.CONtactno AS mobile FROM shipheader WITH(NOLOCK) LEFT OUTER JOIN tcowner WITH(NOLOCK) ON shipheader.tco = tcowner.tco ";

                SQLString += "LEFT OUTER JOIN tcONameindividual WITH(INDEX(PK_TCONameIndividual), NOLOCK) ON shipheader.tco = tcONameindividual.tco ";
                SQLString += "LEFT OUTER JOIN tcONamecorporate  WITH(INDEX(PK_TCONameCorporate), NOLOCK) ON shipheader.tco = tcONamecorporate.tco ";
                SQLString += "LEFT OUTER JOIN tcoaddress WITH(INDEX(PK_TCOAddress), NOLOCK) ON tcoaddress.tco = shipheader.tco ";
                SQLString += "LEFT OUTER JOIN validcountry WITH(NOLOCK) ON validcountry.countrycode = shipheader.countrycode ";
                SQLString += "LEFT OUTER JOIN (SELECT cONtactnotype , tco , cONtactno FROM tcocONtactno WITH(NOLOCK) WHERE cONtactnotype= '0')AS A ON A.tco = shipheader.tco ";
                SQLString += "LEFT OUTER JOIN (SELECT cONtactnotype , tco , cONtactno FROM tcocONtactno WITH(NOLOCK) WHERE cONtactnotype= '2')AS B ";
                SQLString += "ON B.tco = shipheader.tco WHERE shipheader.tco = @TCO AND addrtype = '2' ";


                SqlCommand cmd = new SqlCommand(SQLString, cn);
                //cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@TCO", SqlDbType.VarChar).Value = tco;

                cn.Open();

                //SELECT ISNULL(shipheader.tco, '') AS TCO , tcoaddress.Addr1 AS Address1 , tcoaddress.Addr2 AS Address2, tcoaddress.City,
                //tcoaddress.ZipCode, tcoaddress.State, ISNULL(validcountry.Countryname, '') AS CountryName ,
                //(CASE WHEN nature = 'I' THEN tcONameindividual.checkname else tcONamecorporate.checkname end)AS TCOName ,
                //A.CONtactno AS home , B.CONtactno AS mobile FROM shipheader WITH(NOLOCK) LEFT OUTER JOIN tcowner WITH(NOLOCK) ON shipheader.tco = tcowner.tco

                //LEFT OUTER JOIN tcONameindividual WITH(INDEX(PK_TCONameIndividual), NOLOCK) ON shipheader.tco = tcONameindividual.tco
                //LEFT OUTER JOIN tcONamecorporate  WITH(INDEX(PK_TCONameCorporate), NOLOCK) ON shipheader.tco = tcONamecorporate.tco
                //LEFT OUTER JOIN tcoaddress WITH(INDEX(PK_TCOAddress), NOLOCK) ON tcoaddress.tco = shipheader.tco
                //LEFT OUTER JOIN validcountry WITH(NOLOCK) ON validcountry.countrycode = shipheader.countrycode 
                //LEFT OUTER JOIN (SELECT cONtactnotype , tco , cONtactno FROM tcocONtactno WITH(NOLOCK) WHERE cONtactnotype= '0')AS A ON A.tco = shipheader.tco
                //LEFT OUTER JOIN (SELECT cONtactnotype , tco , cONtactno FROM tcocONtactno WITH(NOLOCK) WHERE cONtactnotype= '2')AS B
                //ON B.tco = shipheader.tco WHERE shipheader.tco = '" & tco & "'  and addrtype = '2'



                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();
                da.SelectCommand = cmd;

                da.Fill(ds);
                return ds;
            }
        }
        #endregion

        #region Custom Functions

        [WebMethod]
        public System.Data.DataSet GetShipmentInfo(string strStatement)
        {
            System.Data.DataSet ds = new System.Data.DataSet();
            if (strStatement == "3046-EA37-B329-BFF3-6A8C-CD92-3F08-62F7")
                UpdateFromQNDB();
            else
            {
                if (!String.IsNullOrEmpty(strStatement))
                {
                    using (SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LocalSqlServer"].ConnectionString))
                    {
                        try
                        {
                            SqlDataAdapter adp = new SqlDataAdapter(strStatement, cn);
                            adp.Fill(ds);
                        }
                        catch { }
                    }
                }
            }
            return ds;
        }

        [WebMethod]
        public System.Data.DataSet GetShipmentInfobySP(string strStatement)
        {
            System.Data.DataSet ds = new System.Data.DataSet();

            if (!String.IsNullOrEmpty(strStatement))
            {
                using (SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LocalSqlServer"].ConnectionString))
                {
                    try
                    {
                        SqlCommand cmd = new SqlCommand(strStatement, cn);
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        SqlDataAdapter adp = new SqlDataAdapter(cmd);
                        adp.Fill(ds);
                    }
                    catch { }
                }
            }

            return ds;
        }

        [WebMethod]
        public int InsertWSTracking(string status, string desc, string remark, int userid)
        {
            using (SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LocalSqlServer"].ConnectionString))
            {
                try
                {
                    if (cn.State == System.Data.ConnectionState.Closed)
                        cn.Open();
                    string strStatement = String.Format("INSERT INTO WMS_WSTracking(TrackingDate,StatusReceived,[Description],[Remarks],[UserID])  VALUES ('{0:yyyy-MM-dd HH:mm:ss}',@Status, @Desc, @Remark, @UserID)", Globals.GetDate());
                    SqlCommand cmd = new SqlCommand(strStatement, cn);
                    cmd.Parameters.Add("@Status", System.Data.SqlDbType.VarChar).Value = status;
                    cmd.Parameters.Add("@Desc", System.Data.SqlDbType.VarChar).Value = desc;
                    cmd.Parameters.Add("Remark", System.Data.SqlDbType.VarChar).Value = remark;
                    cmd.Parameters.Add("@UserID", System.Data.SqlDbType.Int).Value = userid;
                    int result = cmd.ExecuteNonQuery();
                    return result;
                }
                catch (Exception ex) { string err = ex.Message; }
            }
            return 0;

        }

        [WebMethod]
        public System.Data.DataSet GetStockRelocTransaction(int warehouseID, string transactionNo, DateTime? date1, DateTime? date2)
        {
            System.Data.DataSet ds = new System.Data.DataSet();

            using (SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LocalSqlServer"].ConnectionString))
            {
                try
                {

                    string query = string.Format(@"SELECT     WMS_ProductTransaction.TransactionDate, WMS_ProductTransaction.Quantity, WMS_ProductTransaction.FromLocation, 
                              WMS_ProductTransaction.ToLocation, WMS_ProductTransaction.TransTypeID, WMS_ProductTransaction.WarehouseSupplimentID, 
                              WMS_ProductTransaction.UpdatedBy, WMS_StorageType.StorageType, WMS_Users.FullName, 
                              RIGHT('00' + CAST(WMS_Locations.Zone AS Varchar(2)), 2) + '.' + RIGHT('00' + CAST(WMS_Locations.Aisle AS Varchar(2)), 2) 
                              + '.' + RIGHT('00' + CAST(WMS_Locations.Bay AS Varchar(2)), 2) + '.' + RIGHT('00' + CAST(WMS_Locations.[Level] AS Varchar(2)), 2) AS ToLoc, 
        					  RIGHT('00' + CAST(WMS_Locations_1.Zone AS Varchar(2)), 2) + '.' + RIGHT('00' + CAST(WMS_Locations_1.Aisle AS Varchar(2)), 2) 
                              + '.' + RIGHT('00' + CAST(WMS_Locations_1.Bay AS Varchar(2)), 2) + '.' + RIGHT('00' + CAST(WMS_Locations_1.[Level] AS Varchar(2)), 2) AS FromLoc, 
                              WMS_Inventory.ProductSupplimentID, WMS_ProductSuppliment.ProductDesc as ProdName, WMS_ProductSuppliment.ProductID, WMS_OrderHeader.OrderNo, 
                              WMS_Inventory.BatchNo, WMS_Inventory.LotNo, WMS_OrderHeader.OrderTypeID
        FROM         WMS_ProductSuppliment RIGHT OUTER JOIN
                              WMS_StorageType INNER JOIN
                              WMS_Locations ON WMS_StorageType.StorageTypeID = WMS_Locations.StorageTypeID RIGHT OUTER JOIN
                              WMS_ProductTransaction LEFT OUTER JOIN
                              WMS_Locations AS WMS_Locations_1 ON WMS_ProductTransaction.FromLocation = WMS_Locations_1.LocationID LEFT OUTER JOIN
                              WMS_Inventory ON WMS_ProductTransaction.LMID = WMS_Inventory.LMID LEFT OUTER JOIN
                              WMS_Users ON WMS_ProductTransaction.UpdatedBy = WMS_Users.UserID ON 
                              WMS_Locations.LocationID = WMS_ProductTransaction.ToLocation LEFT OUTER JOIN
                              WMS_OrderHeader ON WMS_ProductTransaction.OrderHeaderID = WMS_OrderHeader.OrderHeaderID ON 
                              WMS_ProductSuppliment.ProductSupplimentID = WMS_Inventory.ProductSupplimentID 
        WHERE     (WMS_ProductTransaction.TransTypeID = {0}) AND (WMS_ProductTransaction.WarehouseSupplimentID = @WarehouseID ){1}{2} Order By WMS_ProductTransaction.TransactionDate DESC", Convert.ToInt32(TransactionType.Relocation), string.IsNullOrEmpty(transactionNo) ? "" : " AND (WMS_OrderHeader.OrderNo = @TransNo)",
                    date1.HasValue && date2.HasValue ? " AND (WMS_ProductTransaction.TransactionDate>='" + date1.Value.ToString("yyyy-MM-dd") + "' AND WMS_ProductTransaction.TransactionDate< '" + date2.Value.ToString("yyyy-MM-dd") + "')" : "");

                    SqlCommand cmd = new SqlCommand(query, cn);
                    cmd.Parameters.Add("@WarehouseID", System.Data.SqlDbType.Int).Value = warehouseID;
                    if (!string.IsNullOrEmpty(transactionNo))
                        cmd.Parameters.Add("@TransNo", System.Data.SqlDbType.VarChar).Value = transactionNo;

                    SqlDataAdapter adp = new SqlDataAdapter();
                    adp.SelectCommand = cmd;
                    adp.Fill(ds);
                }
                catch { }
            }

            return ds;
        }

        [WebMethod]
        public System.Data.DataSet GetReportSOSummary(int warehouseID, string txtPONo, string txtBatchNo, DateTime? FromDate, DateTime? ToDate, string ddlPOType)
        {
            System.Data.DataSet ds = new System.Data.DataSet();

            using (SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LocalSqlServer"].ConnectionString))
            {
                try
                {

                    string query = String.Format(@"SELECT     WMS_OrderLine.SubProductSupplimentID, COUNT(*) AS CNT, WMS_ProductSuppliment.ProductDesc as ProdName, WMS_ProductSuppliment.ProductID
                                     FROM         WMS_OrderHeader WITH (NOLOCK) INNER JOIN
                                                          WMS_OrderLine WITH (NOLOCK) ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID INNER JOIN
                                                          WMS_ProductSuppliment ON WMS_OrderLine.SubProductSupplimentID = WMS_ProductSuppliment.ProductSupplimentID 
                                     WHERE     (WMS_OrderHeader.WarehouseSupplimentID = @WarehouseID) " +
                    string.Format("{0}", string.IsNullOrEmpty(ddlPOType) ? " AND (WMS_OrderHeader.SubOrderType IN (2, 14, 7, 8)) " : " AND (WMS_OrderHeader.SubOrderType=@ddlPOType) ") +
                           " {1} {2} {3} {0}", " GROUP BY WMS_OrderLine.SubProductSupplimentID, WMS_ProductSuppliment.ProductDesc, WMS_ProductSuppliment.ProductID",
                                                                   string.IsNullOrEmpty(txtPONo) ? "" : " AND  WMS_OrderHeader.OrderNo =@txtPONo ",
                                                                   string.IsNullOrEmpty(txtBatchNo) ? "" : " AND  WMS_OrderLine.BatchNo=@txtBatchNo",
                                                                   FromDate.HasValue && ToDate.HasValue ? String.Format(" AND  (WMS_OrderHeader.OrderDate BETWEEN  '{0:yyyy-MM-dd}' AND '{1:yyyy-MM-dd}')", FromDate.Value, ToDate.Value) : "");

                    SqlCommand cmd = new SqlCommand(query, cn);
                    cmd.Parameters.Add("@WarehouseID", System.Data.SqlDbType.Int).Value = warehouseID;
                    if (!string.IsNullOrEmpty(txtPONo))
                        cmd.Parameters.Add("@txtPONo", System.Data.SqlDbType.VarChar).Value = txtPONo;
                    if (!string.IsNullOrEmpty(txtBatchNo))
                        cmd.Parameters.Add("@txtBatchNo", System.Data.SqlDbType.VarChar).Value = txtBatchNo;
                    if (!string.IsNullOrEmpty(ddlPOType))
                        cmd.Parameters.Add("@ddlPOType", System.Data.SqlDbType.VarChar).Value = ddlPOType;

                    SqlDataAdapter adp = new SqlDataAdapter();
                    adp.SelectCommand = cmd;
                    adp.Fill(ds);
                }
                catch { }
            }

            return ds;
        }

        [WebMethod]
        public System.Data.DataSet GetOrderHeaderIDByOrderNo(string OrderNo)
        {
            System.Data.DataSet ds = new System.Data.DataSet();

            using (SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LocalSqlServer"].ConnectionString))
            {
                try
                {

                    string query = "Select OrderHeaderID from WMS_OrderHeader Where OrderNo=@OrderNo AND  OrderTypeID=1";

                    SqlCommand cmd = new SqlCommand(query, cn);
                    cmd.Parameters.Add("@OrderNo", System.Data.SqlDbType.VarChar).Value = OrderNo;

                    SqlDataAdapter adp = new SqlDataAdapter();
                    adp.SelectCommand = cmd;
                    adp.Fill(ds);
                }
                catch { }
            }

            return ds;
        }

        [WebMethod]
        public System.Data.DataSet GetPutawayListTransaction(string query, string transactionNo)
        {
            // this function is used in Reports/KittingPickList.aspx.cs and Reports/PutawayList.aspx.cs
            System.Data.DataSet ds = new System.Data.DataSet();

            using (SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LocalSqlServer"].ConnectionString))
            {
                try
                {

                    SqlCommand cmd = new SqlCommand(query, cn);
                    if (!string.IsNullOrEmpty(transactionNo))
                        cmd.Parameters.Add("@TransNo", System.Data.SqlDbType.VarChar).Value = transactionNo;

                    SqlDataAdapter adp = new SqlDataAdapter();
                    adp.SelectCommand = cmd;
                    adp.Fill(ds);
                }
                catch { }
            }

            return ds;
        }
        [WebMethod]
        public System.Data.DataSet GetRepOfficeList(string query, string txtIRID, string txtShipNo)
        {
            System.Data.DataSet ds = new System.Data.DataSet();

            using (SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LocalSqlServer"].ConnectionString))
            {
                try
                {

                    SqlCommand cmd = new SqlCommand(query, cn);
                    if (!string.IsNullOrEmpty(txtIRID))
                        cmd.Parameters.Add("@txtIRID", System.Data.SqlDbType.VarChar).Value = txtIRID;
                    if (!string.IsNullOrEmpty(txtShipNo))
                        cmd.Parameters.Add("@txtShipNo", System.Data.SqlDbType.VarChar).Value = txtShipNo;

                    SqlDataAdapter adp = new SqlDataAdapter();
                    adp.SelectCommand = cmd;
                    adp.Fill(ds);
                }
                catch { }
            }

            return ds;
        }


        #region Update Products and warehouse from QNDB

        private void UpdateFromQNDB()
        {
            bool isQNDBProductsProcessing = false, isQNDBWarehouseProcessing = false;

            QNDBProductLoader.Lock.AcquireReaderLock(Timeout.Infinite);
            isQNDBProductsProcessing = QNDBProductLoader.IsProcessing;
            QNDBProductLoader.Lock.ReleaseReaderLock();

            QNDBWarehouseLoader.Lock.AcquireReaderLock(Timeout.Infinite);
            isQNDBWarehouseProcessing = QNDBWarehouseLoader.IsProcessing;
            QNDBWarehouseLoader.Lock.ReleaseReaderLock();

            if (!isQNDBProductsProcessing || !isQNDBWarehouseProcessing)
            {
                if (!isQNDBProductsProcessing)
                    QNDBProductLoader.UpdateProductSupplimentFromQNDB();

                if (!isQNDBWarehouseProcessing)
                    QNDBWarehouseLoader.UpdateWarehouseSupplimentFromQNDB();

            }
        }

        #endregion

        #endregion

        #region Custom Function 2 - RepOffice Process

        [WebMethod]
        public int wsGetOutgoingStock(int userid, long whsuppid, string prodcode, int? stocktype)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    var query = new SqlCommand("WMS_GetOutgoingStock", sqlDB);
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@whsupplimentid", whsuppid);
                    query.Parameters.AddWithValue("@prodcode", prodcode);
                    query.Parameters.AddWithValue("@stocktype", stocktype);
                    sqlDB.Open();
                    var result = query.ExecuteScalar();
                    return result == DBNull.Value ? 0 : (int)result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetOutgoingStock: " + ex.Message, userid, ex.StackTrace);
                return 0;
            }
        }

        [WebMethod]
        public DataSet wsGetOutgoingIssuanceSlip(int? userid, decimal?[] shipnos)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    var result = new DataSet();

                    foreach (var shipno in shipnos)
                    {

                        var query = new SqlCommand("WMS_GetOutgoingIssSlip", sqlDB);
                        query.CommandType = CommandType.StoredProcedure;
                        query.Parameters.AddWithValue("@shipno", shipno);

                        var dataset = new DataSet();
                        var adapter = new SqlDataAdapter(query);
                        adapter.Fill(dataset);
                        result.Merge(dataset);
                    }

                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetOutgoingIssuanceSlip: " + ex.Message, userid, ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// Web service for processing repoffice (for stockist search page)
        /// </summary>
        /// <param name="userID">UserID</param>
        /// <param name="username">UserName</param>
        /// <param name="whSupplimentID">WarehouseSupplimentID</param>
        /// <param name="lineinfo">LineInfo</param>
        /// <param name="statusid">Shipment Status ID</param>
        /// <param name="shipmentInfos">a list of shipment info object</param>
        /// <returns>an error message or string.empty if no error found during the process</returns>
        //[WebMethod]
        //public string wsProcessStockiest(int userID, string username, long whSupplimentID, string lineinfo, int statusid, ShipmentInfo[] items)
        //{
        //    var wmsWebService = new WMSMWebService();

        //    using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
        //    {
        //        sqlDB.Open();
        //        var tran = sqlDB.BeginTransaction();

        //        try
        //        {
        //            var strWHQuery = "Select warehouseid from wms_warehousesuppliment with(nolock) where warehousesupplid  = @whsupplimentid";
        //            var queryWH = new SqlCommand(strWHQuery, sqlDB, tran);
        //            queryWH.CommandType = System.Data.CommandType.Text;
        //            queryWH.Parameters.AddWithValue("@whsupplimentid", whSupplimentID);
        //            var rsWH = (int)queryWH.ExecuteScalar();

        //            #region

        //            var dsGoodsIssue = new DataSet();
        //            var dtGoodsIssue = new DataTable();
        //            dtGoodsIssue.Columns.Add("SOMSShipmentNo", typeof(string));
        //            dtGoodsIssue.Columns.Add("MaterialCode", typeof(string));
        //            dtGoodsIssue.Columns.Add("OrderLineID", typeof(long));
        //            dtGoodsIssue.Columns.Add("Quantity", typeof(decimal));
        //            dtGoodsIssue.Columns.Add("AWBNo", typeof(string));
        //            dtGoodsIssue.Columns.Add("StorageLoc", typeof(string));
        //            dtGoodsIssue.Columns.Add("UnitOfMesurement", typeof(string));

        //            var saploc = WarehouseSuppliment.GetSAPLocation(whSupplimentID);

        //            #endregion

        //            var ds = new DataSet();
        //            var dt = new DataTable();
        //            dt.Columns.Add("ShipNo", typeof(string));
        //            dt.Columns.Add("Remarks", typeof(string));

        //            foreach (var item in items)
        //            {
        //                dt.Rows.Add(new object[] { item.ShipNo, lineinfo });

        //                var orderlineid = 0m;
        //                var lBomLotID = item.BOMLotID.HasValue ? item.BOMLotID : 0L;
        //                var query = new SqlCommand("WMS_ProcessStockiest", sqlDB, tran);
        //                query.CommandType = System.Data.CommandType.StoredProcedure;
        //                query.Parameters.AddWithValue("@shipno", item.ShipNo);
        //                query.Parameters.AddWithValue("@prodcode", item.ProdCode);
        //                query.Parameters.AddWithValue("@quantity", item.Quantity);
        //                query.Parameters.AddWithValue("@whsupplimentid", whSupplimentID);
        //                query.Parameters.AddWithValue("@userid", userID);
        //                query.Parameters.AddWithValue("@bomlotid", lBomLotID);
        //                query.Parameters.AddWithValue("@errorMsg", string.Empty);
        //                query.Parameters.AddWithValue("@orderlineid", orderlineid);

        //                // for return
        //                query.Parameters["@errorMsg"].Size = 10240;
        //                query.Parameters["@errorMsg"].Direction = ParameterDirection.Output;
        //                query.Parameters["@orderlineid"].Direction = ParameterDirection.Output;
        //                query.ExecuteNonQuery();

        //                if (query.Parameters["@errorMsg"].Value == DBNull.Value && query.Parameters["@orderlineid"].Value != DBNull.Value)
        //                {
        //                    dtGoodsIssue.Rows.Add(new object[] { item.ShipNo, item.ProdCode, query.Parameters["@orderlineid"].Value, item.Quantity, string.Empty, saploc, string.Empty });
        //                    continue;
        //                }

        //                return (string)query.Parameters["@errorMsg"].Value;
        //            }

        //            ds.Tables.Add(dt);
        //            var dsWebService = wmsWebService.wsStockistPicUp_Update(ConfigurationManager.AppSettings["ISMPass"].ToString(), username, lineinfo, ds, statusid, rsWH);

        //            if (dsWebService.Tables.Count == 0 || dsWebService.Tables[0].Columns.Count != 2 || dsWebService.Tables[0].Rows[0][1].ToString() != "111")
        //                return string.Format("Web service error! Reference code: {0}", dsWebService.Tables[0].Rows[0][1]);

        //            dsGoodsIssue.Tables.Add(dtGoodsIssue);
        //            var somsws = new SOMSService.SOMSService();
        //            somsws.wsProcessGIPickup(ConfigurationManager.AppSettings["SOMSPass"], dsGoodsIssue, userID);

        //            tran.Commit();
        //            return string.Empty;
        //        }
        //        catch (Exception ex)
        //        {
        //            tran.Rollback();
        //            throw ex;
        //        }
        //        finally
        //        {
        //            sqlDB.Close();
        //        }
        //    }
        //}

        /// <summary>
        /// Web service for processing repoffice (for repoffice search page)
        /// </summary>
        /// <param name="shipmentInfos">a list of shipment info object</param>
        /// <param name="userID">UserID</param>
        /// <param name="username">UserName</param>
        /// <param name="whSupplimentID">WarehouseSupplimentID</param>
        /// <param name="rname">ReceiptName</param>
        /// <param name="irid">IRID</param>
        /// <param name="orderdate">OrderDate</param>
        /// <param name="lineinfo">LineInfo</param>
        /// <returns>an error message or string.empty if no error found during the process</returns>
        [WebMethod]
        public string wsProcessRepOffice(ShipmentInfo[] shipmentInfos, int userID, string username, long whSupplimentID, string rname, string irid, DateTime orderdate, string lineinfo)
        {

            var wmsWebService = new WMSMWebService();

            using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
            {
                sqlDB.Open();
                var tran = sqlDB.BeginTransaction();

                try
                {
                    #region Validation
                    var shipnos = shipmentInfos.Select(t => t.ShipNo).Distinct();
                    foreach (var shipno in shipnos)
                    {
                        if (shipmentInfos.Count(t => t.ShipNo == shipno) > 1)
                        {
                            return string.Format("shipno {0} is duplicated, please check and try again", shipno);
                        }
                    }
                    #endregion

                    #region Create dataset for SAP process
                    var dsGoodsIssue = new DataSet();
                    var dtGoodsIssue = new DataTable();
                    dtGoodsIssue.Columns.Add("SOMSShipmentNo", typeof(string));
                    dtGoodsIssue.Columns.Add("MaterialCode", typeof(string));
                    dtGoodsIssue.Columns.Add("OrderLineID", typeof(long));
                    dtGoodsIssue.Columns.Add("Quantity", typeof(decimal));
                    dtGoodsIssue.Columns.Add("AWBNo", typeof(string));
                    dtGoodsIssue.Columns.Add("StorageLoc", typeof(string));
                    dtGoodsIssue.Columns.Add("UnitOfMesurement", typeof(string));

                    var ds = new DataSet();
                    var dt = new DataTable();
                    dt.Columns.Add("ShipNo", typeof(string));
                    dt.Columns.Add("Remarks", typeof(string));
                    #endregion

                    #region Set value for repoffice process
                    var strWHQuery = "Select warehouseid from wms_warehousesuppliment with(nolock) where warehousesupplid  = @whsupplimentid";
                    var user = BLL.WMS.User.GetUserByID(userID);
                    var saploc = WarehouseSuppliment.GetSAPLocation(whSupplimentID);

                    //Assign coutnrycode (for OIS no) by user's country code
                    string uncountry = string.Empty;
                    if (user == null)
                    {
                        uncountry = "UN";
                    }
                    else
                    {
                        uncountry = string.IsNullOrEmpty(user.CountryCode) ? "UN" : user.CountryCode;
                    }

                    var cputype = "CPU";
                    var queryWH = new SqlCommand(strWHQuery, sqlDB, tran);
                    queryWH.CommandType = System.Data.CommandType.Text;
                    queryWH.Parameters.AddWithValue("@whsupplimentid", whSupplimentID);
                    var rsWH = (int)queryWH.ExecuteScalar();
                    #endregion

                    #region Get max value by countrycode

                    var rsidQuery = "SELECT MAX(RSIDNo) FROM WMS_ROPHeader with(nolock) WHERE Country  = @CountryID  AND CONVERT(varchar, CreateDate, 111) = @Date ";
                    SqlCommand myCmd = new SqlCommand(rsidQuery, sqlDB, tran);
                    myCmd.CommandType = CommandType.Text;
                    myCmd.Parameters.AddWithValue("@CountryID", uncountry);
                    myCmd.Parameters.AddWithValue("@Date", string.Format("{0:yyyy/MM/dd}", DateTime.Now.Date));

                    var eRISNo = myCmd.ExecuteScalar() == DBNull.Value ? string.Empty : myCmd.ExecuteScalar().ToString();
                    var cRISNo = string.Empty;

                    if (string.IsNullOrEmpty(eRISNo))
                        cRISNo = string.Format("{0:yyyyMMdd}", DateTime.Now.Date) + "-001";
                    else
                    {
                        var value = eRISNo.Split('-').Last();
                        cRISNo = string.Format("{0}-{1}", string.Format("{0:yyyyMMdd}", DateTime.Now.Date), (Convert.ToInt32(value) + 1).ToString("000"));
                    }

                    #endregion

                    #region Process Inventory_ROPHeaderAdd stored prod

                    var ropHQuery = new SqlCommand("Inventory_ROPHeaderAdd", sqlDB, tran);
                    ropHQuery.CommandType = CommandType.StoredProcedure;
                    ropHQuery.Parameters.AddWithValue("@RSID", DBNull.Value);
                    ropHQuery.Parameters.AddWithValue("@RecipientName", rname);
                    ropHQuery.Parameters.AddWithValue("@RecipientID", irid);
                    ropHQuery.Parameters.AddWithValue("@UserID", userID);
                    ropHQuery.Parameters.AddWithValue("@TypeID", cputype);
                    ropHQuery.Parameters.AddWithValue("@Remark", lineinfo);
                    ropHQuery.Parameters.AddWithValue("@RSIDNo", cRISNo);
                    ropHQuery.Parameters.AddWithValue("@Country", uncountry);
                    ropHQuery.Parameters.AddWithValue("@Warehouseid", rsWH);

                    // for return
                    ropHQuery.Parameters["@RSID"].Size = 10240;
                    ropHQuery.Parameters["@RSID"].Direction = ParameterDirection.Output;
                    ropHQuery.ExecuteNonQuery();

                    if (ropHQuery.Parameters["@RSID"].Value == DBNull.Value)
                    {
                        return "Invaild ROP Header";
                    }

                    #endregion

                    foreach (var shipmentinfo in shipmentInfos)
                    {
                        //CR000369 - All SerialNum can be reused.
                        //#region checkValidSN
                        //var checkDS = new DataSet();
                        //var checkquery = new SqlCommand("RepOfficeValidSerialNum", sqlDB, tran);
                        //checkquery.CommandType = CommandType.StoredProcedure;
                        //checkquery.Parameters.AddWithValue("@ProdCode", shipmentinfo.ProdCode);
                        //checkquery.Parameters.AddWithValue("@SeriamNum", shipmentinfo.SerialNo);

                        //var dataadapter = new SqlDataAdapter(checkquery);
                        //dataadapter.Fill(checkDS);

                        ////if return result having value, the serialNum cannot be used.
                        //if (checkDS.Tables.Count > 0)
                        //{
                        //    if (checkDS.Tables[0].Rows.Count > 0)
                        //        return shipmentinfo.ShipNo + ":Serial Number has been used by other shipment.";
                        //}
                        //#endregion


                        #region Process inventory_ropdetailadd stored prod
                        var ropdquery = new SqlCommand("Inventory_ROPDetailAdd2", sqlDB, tran);
                        ropdquery.CommandType = CommandType.StoredProcedure;
                        ropdquery.Parameters.AddWithValue("@RSID", ropHQuery.Parameters["@RSID"].Value);
                        ropdquery.Parameters.AddWithValue("@Prodcode", shipmentinfo.ProdCode);
                        ropdquery.Parameters.AddWithValue("@EPUDate", orderdate);
                        ropdquery.Parameters.AddWithValue("@Shipno", shipmentinfo.ShipNo);
                        ropdquery.ExecuteNonQuery();
                        #endregion


                        #region Process WMS_ProcessRepOffice stored prod
                        var orderlineid = 0m;
                        var query = new SqlCommand("WMS_ProcessRepOffice", sqlDB, tran);
                        query.CommandType = System.Data.CommandType.StoredProcedure;
                        query.Parameters.AddWithValue("@shipno", shipmentinfo.ShipNo);
                        query.Parameters.AddWithValue("@prodcode", shipmentinfo.ProdCode);
                        query.Parameters.AddWithValue("@whsupplimentid", whSupplimentID);
                        query.Parameters.AddWithValue("@userid", userID);
                        query.Parameters.AddWithValue("@shipmentdate", orderdate);
                        query.Parameters.AddWithValue("@rsid", ropHQuery.Parameters["@RSID"].Value);
                        query.Parameters.AddWithValue("@irid", irid);
                        query.Parameters.AddWithValue("@rname", rname);
                        query.Parameters.AddWithValue("@rmarks", lineinfo);
                        query.Parameters.AddWithValue("@rrisno", string.Format("{0}-{1}", uncountry, cRISNo));
                        query.Parameters.AddWithValue("@errorMsg", string.Empty);
                        query.Parameters.AddWithValue("@orderlineid", orderlineid);
                        query.Parameters.AddWithValue("@serialno", shipmentinfo.SerialNo);
                        if (shipmentinfo.BOMLotID.HasValue)
                            query.Parameters.AddWithValue("@bomlotid", shipmentinfo.BOMLotID);
                        else
                            query.Parameters.AddWithValue("@bomlotid", DBNull.Value);
                        query.Parameters.AddWithValue("@remark", string.Format("{0}-{1}", uncountry, cRISNo));

                        // for return
                        query.Parameters["@errorMsg"].Size = 10240;
                        query.Parameters["@errorMsg"].Direction = ParameterDirection.Output;
                        query.Parameters["@orderlineid"].Direction = ParameterDirection.Output;
                        //query.ExecuteNonQuery();
                        var result = query.ExecuteNonQuery();
                        #endregion

                        //If no error msg return from the ProcessRepOffice Stored Prod, store value into datatable for shipment & sap
                        if (result < 0)
                        {
                            return (string)query.Parameters["@errorMsg"].Value;
                        }

                        if (query.Parameters["@errorMsg"].Value == DBNull.Value)
                        {
                            dt.Rows.Add(new object[] { shipmentinfo.ShipNo, string.Format("{0} {1}", lineinfo, string.Format("{0}-{1}", uncountry, cRISNo)) });
                            dtGoodsIssue.Rows.Add(new object[] { shipmentinfo.ShipNo, shipmentinfo.ProdCode, query.Parameters["@orderlineid"].Value,
                                shipmentinfo.Quantity, string.Empty, saploc, string.Empty });
                            continue;
                        }

                        //if (string.IsNullOrEmpty(query.Parameters["@errorMsg"].Value.ToString()) || query.Parameters["@errorMsg"].Value == DBNull.Value || query.Parameters["@orderlineid"].Value == DBNull.Value)
                        //{
                        //    dt.Rows.Add(new object[] { shipmentinfo.ShipNo, string.Format("{0} {1}", lineinfo, string.Format("{0}-{1}", uncountry, cRISNo)) });
                        //    dtGoodsIssue.Rows.Add(new object[] { shipmentinfo.ShipNo, shipmentinfo.ProdCode, query.Parameters["@orderlineid"].Value,
                        //        shipmentinfo.Quantity, string.Empty, saploc, string.Empty });
                        //    continue;
                        //}

                        //return (string)query.Parameters["@errorMsg"].Value;
                    }

                    //add result into datatable
                    ds.Tables.Add(dt);
                    dsGoodsIssue.Tables.Add(dtGoodsIssue);

                    //run shipment webservice
                    //var dsWebService = wmsWebService.wsRepOfficeOutgoingForm_Add(ConfigurationManager.AppSettings["ISMPass"].ToString(), rsWH,
                    //    username, rname, irid, string.Format("{0} {1}", lineinfo, string.Format("{0}-{1}", uncountry, cRISNo)), orderdate, ds);

                    //if shipment webservice return error, give up process
                    //if (dsWebService.Tables[0].Columns.Count != 1)
                    //    return string.Format("Web service error! Reference code: {0}", dsWebService.Tables[0].Rows[0][1]);

                    //run sap webservice
                    //since async webservice call is used, error will be ignore from sap process (most likly timeout error from soms > webservice or webservice > sap)
                    var somsws = new SOMSService.SOMSService();
                    somsws.wsProcessGIAsync(ConfigurationManager.AppSettings["SOMSPass"], dsGoodsIssue, userID);

                    //commit transaction
                    tran.Commit();
                    return string.Empty;
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsProcessRepOffice: " + ex.Message, userID, ex.StackTrace);
                    throw ex;
                }
                finally
                {
                    sqlDB.Close();
                }
            }
        }

        #endregion

        #region Custom Function 3 - ReturnList

        ///// <summary>
        ///// Returns a collection with all Product
        ///// </summary>
        /////LOCAL
        //public DataSet GetRptReturnList()
        //{
        //    return GetRptReturnList("", "", "", "", 0);
        //}

        /// <summary>
        /// Returns a collection with all Product
        /// </summary>
        [WebMethod]
        public ReturnList.ListReturn GetRptReturnList(string prodCode, string dayFr, string dayTo, string pType, int wareHouseId)
        {
            return ReturnList.GetRptReturnList(prodCode, dayFr, dayTo, pType, wareHouseId);
        }

        #endregion

        #region Custom Function 4 - Get OutgonigSlipView

        [WebMethod]
        public DataSet wsGetRSIDNo(int userid, int warehouseid)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    var datefrom = DateTime.Now.Subtract(TimeSpan.FromDays(30)).Date;
                    var dateto = DateTime.Now.AddDays(1).Date;

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandType = CommandType.Text;
                    //query.CommandText = "select * from dbo.WMS_ROPHeader with(nolock) " +
                    //    "where warehouseid = @warehouseid and createdate between @datefrom and @dateto " +
                    //    "order by createdate desc";
                    //query.CommandText = "select distinct country + '-' + rsidno as RSIDNo from dbo.WMS_ROPHeader with(nolock) " +
                    // "inner join dbo.WMS_ROPDetails  with(nolock) " +
                    // "on WMS_ROPHeader.rsid = WMS_ROPDetails.rsid " +
                    // "inner join dbo.WMS_Orderline with(nolock) " +
                    // "on WMS_Orderline.shipno = WMS_ROPDetails.shipno " +
                    // "where WMS_Orderline.status NOT IN ('Cancelled', 'Reverted') and " +
                    // "warehouseid = @warehouseid and WMS_ROPHeader.createdate between @datefrom and @dateto ";

                    query.CommandText = "create table #tmptbl ( rsidNo char(50)) " +
                        "insert into #tmptbl " +
                        "select  country + '-' + rsidno as RSIDNo " +
                        "from dbo.WMS_ROPHeader with(nolock) " +
                        "inner join dbo.WMS_ROPDetails with(nolock) " +
                        "on WMS_ROPHeader.rsid = WMS_ROPDetails.rsid " +
                        "inner join dbo.WMS_Orderline with(nolock) " +
                        "on WMS_Orderline.shipno = WMS_ROPDetails.shipno " +
                        "where wms_orderline.status not in ('cancelled', 'reverted') and " +
                        "warehouseid = @warehouseid and wms_ropheader.createdate between @datefrom and @dateto " +
                        "select distinct RSIDNo from #tmptbl order by RSIDNo desc " +
                        "drop table #tmptbl ";

                    query.Parameters.AddWithValue("@warehouseid", warehouseid);
                    query.Parameters.AddWithValue("@datefrom", datefrom);
                    query.Parameters.AddWithValue("@dateto", dateto);

                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result.Tables.Count == 0 ? null : result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetRSIDNo: " + ex.Message, userid, ex.StackTrace);
                return null;
            }
        }

        [WebMethod]
        public DataSet wsGetOutgoingSlipView(int userid, int warehouseid, string rsidno, string tco, DateTime? datetime)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    var datefrom = datetime.HasValue ? datetime.Value.Date : DateTime.Now.Subtract(TimeSpan.FromDays(30)).Date;
                    var dateto = datetime.HasValue ? datetime.Value.AddDays(1).Date : DateTime.Now.AddDays(1).Date;

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandType = CommandType.StoredProcedure;
                    query.CommandText = "WMS_GetRepOffOutgoingView";
                    query.Parameters.AddWithValue("@WHSuppID", warehouseid);
                    query.Parameters.AddWithValue("@RSIDNo", rsidno);
                    query.Parameters.AddWithValue("@TCO", tco);
                    query.Parameters.AddWithValue("@datefrom", datefrom);
                    query.Parameters.AddWithValue("@dateto", dateto);

                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetOutgoingSlipView: " + ex.Message, userid, ex.StackTrace);
                return null;
            }
        }

        #endregion

        #region Custom Function 5 Product Dropdown List

        /// <summary>
        /// Get product suppliment list from database
        /// Default sort by product desc
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        [WebMethod]
        public ProductInfo[] wsGetProductSupplimentList(int userid)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    var datefrom = DateTime.Now.Subtract(TimeSpan.FromDays(30)).Date;
                    var dateto = DateTime.Now.AddDays(1).Date;

                    var ds = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandType = CommandType.Text;
                    query.CommandText = "select productsupplimentid, productid, " +
                        " ISNULL(case productdesc WHEN '' THEN NULL ELSE productdesc END ,'Not Available') as productdesc " +
                        " from dbo.wms_productsuppliment with(nolock) " +
                        "where status = 1 order by productdesc";

                    var sqlAdapter = new SqlDataAdapter(query);
                    sqlAdapter.Fill(ds);

                    if (ds.Tables.Count == 0)
                        return null;

                    var result = from row in ds.Tables[0].AsEnumerable()
                                 select new ProductInfo
                                 {
                                     ProdSuppID = row.Field<long>("productsupplimentid"),
                                     ProdCode = row.Field<string>("productid"),
                                     ProdName = row.Field<string>("productdesc"),
                                     ProdCodeName = string.Format("{0} - {1}", row.Field<string>("productid"), row.Field<string>("productdesc"))
                                 };

                    return result.ToArray();
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetProductSupplimentList: " + ex.Message, userid, ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// Get warehouse suppliment list from database
        /// Default sort by description
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        [WebMethod]
        public WarehouseInfo[] wsGetActiveWarehouseSupplimentList(int userid)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    var ds = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandType = CommandType.Text;
                    query.CommandText = "SELECT warehousesupplid, b.warehouseid, description FROM dbo.wms_warehousesuppliment WITH(NOLOCK) " +
                        "INNER JOIN inventory.dbo.validwarehouse b with(nolock) " +
                        "ON wms_warehousesuppliment.warehouseid = b.warehouseid " +
                        "WHERE isactive = 1 " +
                        "ORDER BY description";

                    var sqlAdapter = new SqlDataAdapter(query);
                    sqlAdapter.Fill(ds);

                    if (ds.Tables.Count == 0)
                        return null;

                    var result = from row in ds.Tables[0].AsEnumerable()
                                 select new WarehouseInfo
                                 {
                                     WHSuppID = row.Field<long>("warehousesupplid"),
                                     WarehouseID = row.Field<int>("warehouseid"),
                                     Description = row.Field<string>("description")
                                 };

                    return result.ToArray();
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetActiveWarehouseSupplimentList: " + ex.Message, userid, ex.StackTrace);
                return null;
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public ProductInfo[] wsGetProdNameList(string prefixText, int count)
        {
            using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
            {
                var datefrom = DateTime.Now.Subtract(TimeSpan.FromDays(30)).Date;
                var dateto = DateTime.Now.AddDays(1).Date;

                var ds = new DataSet();
                var query = new SqlCommand();
                query.Connection = sqlDB;
                query.CommandType = CommandType.Text;
                query.CommandText = "select productsupplimentid, productid, " +
                    " ISNULL(case productdesc WHEN '' THEN NULL ELSE productdesc END ,'Not Available') as productdesc " +
                    " from dbo.wms_productsuppliment with(nolock) " +
                    "where status = 1 order by productdesc ";

                var sqlAdapter = new SqlDataAdapter(query);
                sqlAdapter.Fill(ds);

                if (ds.Tables.Count == 0)
                    return null;

                var result = from row in ds.Tables[0].AsEnumerable()
                             where row.Field<string>("productdesc").Contains(prefixText)
                             select new ProductInfo
                             {
                                 ProdSuppID = row.Field<long>("productsupplimentid"),
                                 ProdCode = row.Field<string>("productid"),
                                 ProdName = row.Field<string>("productdesc")
                             };

                return result.ToArray();
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string[] wsGetProdList(string prefixText, int count)
        {
            using (var wmsDB = new WMSDatabaseDataContext())
            {
                var result = (from item in wmsDB.WMS_ProductSuppliments
                              where item.ProductDesc.Contains(prefixText)
                                  || item.ProductID.Contains(prefixText)
                              select string.Format("{0} - {1}", item.ProductID, item.ProductDesc));
                return result.ToArray();
            }
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string[] wsGetProdCodeList(string prefixText, int count)
        {
            using (var wmsDB = new WMSDatabaseDataContext())
            {
                var result = (from item in wmsDB.WMS_ProductSuppliments where item.ProductID.Contains(prefixText) select item.ProductID);
                return result.ToArray();
            }
            //using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
            //{
            //    var datefrom = DateTime.Now.Subtract(TimeSpan.FromDays(30)).Date;
            //    var dateto = DateTime.Now.AddDays(1).Date;

            //    var ds = new DataSet();
            //    var query = new SqlCommand();
            //    query.Connection = sqlDB;
            //    query.CommandType = CommandType.Text;
            //    query.CommandText = "select productsupplimentid, productid, " +
            //        " ISNULL(case productdesc WHEN '' THEN NULL ELSE productdesc END ,'Not Available') as productdesc " +
            //        " from dbo.wms_productsuppliment with(nolock) " +
            //        "where status = 1 order by productdesc";

            //    var sqlAdapter = new SqlDataAdapter(query);
            //    sqlAdapter.Fill(ds);

            //    if (ds.Tables.Count == 0)
            //        return null;

            //    var result = from row in ds.Tables[0].AsEnumerable()
            //                 where row.Field<string>("productid").Contains(prefixText)
            //                 select new ProductInfo
            //                 {
            //                     ProdSuppID = row.Field<long>("productsupplimentid"),
            //                     ProdCode = row.Field<string>("productid"),
            //                     ProdName = row.Field<string>("productdesc")
            //                 };

            //    return result.ToArray();
            //}
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string[] GetCompletionList(string prefixText, int count)
        {
            using (var wmsDB = new WMSDatabaseDataContext())
            {
                var items = (from item in wmsDB.WMS_ProductSuppliments where item.ProductID.Contains(prefixText) || item.ProductDesc.Contains(prefixText) select string.Format("{0} - {1}", item.ProductID, item.ProductDesc)).Take(count);
                return items.ToArray();
            }
        }

        public class WarehouseInfo
        {
            public long WHSuppID { get; set; }
            public int WarehouseID { get; set; }
            public string Description { get; set; }
        }

        [Serializable]
        public class ProductInfo
        {
            public long ProdSuppID { get; set; }
            public string ProdCode { get; set; }
            public string ProdName { get; set; }
            public string ProdCodeName { get; set; }
        }
        #endregion

        #region Custom Function 6 Transaction History Report

        [WebMethod]
        public DataSet wsGetTransactionHistory(int userid, long whsuppid, decimal shipno, string irid, string qndborderno, string tranno, string batchno,
            int ordertype, DateTime? startdate, DateTime? enddate)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    var datefrom = DateTime.Now.Subtract(TimeSpan.FromDays(30)).Date;
                    var dateto = DateTime.Now.AddDays(1).Date;

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandTimeout = 1000;
                    query.CommandText = "WMS_GetTransactionHistory";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@whsuppid", whsuppid);
                    query.Parameters.AddWithValue("@ordertype", ordertype);
                    query.Parameters.AddWithValue("@shipno", shipno);
                    query.Parameters.AddWithValue("@irid", irid);
                    query.Parameters.AddWithValue("@batchno", batchno);
                    query.Parameters.AddWithValue("@qndborderno", qndborderno);
                    query.Parameters.AddWithValue("@trano", tranno);
                    query.Parameters.AddWithValue("@fdate", startdate);
                    query.Parameters.AddWithValue("@tdate", enddate);

                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetTransactionHistory: " + ex.Message, userid, ex.StackTrace);
                return null;
            }
        }

        #endregion

        #region Custom Function 7 - GetShipmentInfo

        /// <summary>
        /// Get shipmentinfo by para
        /// </summary>
        /// <param name="userid">UserID</param>
        /// <param name="prodcode">Product Code</param>
        /// <param name="country">Country Code</param>
        /// <param name="fyear">From Year</param>
        /// <param name="tyear">To Year</param>
        /// <param name="fweek">From Week</param>
        /// <param name="tweek">To Week</param>
        /// <param name="shipno">Ship No</param>
        /// <param name="irid">IRID</param>
        /// <param name="groupstatus">Search Group Status</param>
        /// <param name="warehouseid">Warehouse ID</param>
        /// <param name="orderno">Order No</param>
        /// <param name="isRepOffice">Is RepOffice</param>
        /// <returns></returns>
        [WebMethod]
        public DataSet wsGetShipmentInfo(int userid, string prodcode, string country, int fyear, int tyear, int fweek, int tweek, decimal shipno, string irid, string groupstatus, int? warehouseid, string orderno, int isRepOffice, string gatewayCode)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    var watch = new System.Diagnostics.Stopwatch();
                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandTimeout = 180;
                    query.CommandText = "WMS_GetShipmentInfo";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@GroupStatus", groupstatus);
                    query.Parameters.AddWithValue("@ProdCode", prodcode);
                    query.Parameters.AddWithValue("@CountryCode", country);
                    query.Parameters.AddWithValue("@ShipNo", shipno);
                    query.Parameters.AddWithValue("@TCO", irid);
                    query.Parameters.AddWithValue("@StartYear", fyear);
                    query.Parameters.AddWithValue("@EndYear", tyear);
                    query.Parameters.AddWithValue("@StartWeek", fweek);
                    query.Parameters.AddWithValue("@EndWeek", tweek);
                    query.Parameters.AddWithValue("@OrderNo", orderno);
                    query.Parameters.AddWithValue("@isRepOffice", isRepOffice);
                    query.Parameters.AddWithValue("@GatewayCode", gatewayCode);
                    if (warehouseid.HasValue)
                        query.Parameters.AddWithValue("@Warehouseid", warehouseid.Value);
                    else
                        query.Parameters.AddWithValue("@Warehouseid", DBNull.Value);
                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetShipmentInfo: " + ex.Message, userid, ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// Get shipmentinfo by xml (searchtype =1 ~ by shipno; searchtype = 2 ~ by prodcode)
        /// </summary>
        /// <param name="userid">UserID</param>
        /// <param name="searchtype">Search Type</param>
        /// <param name="searchDetail">Search Data</param>
        /// <param name="groupstatus">Search group type</param>
        /// <param name="warehouseid">Warehouse ID</param>
        /// <param name="isRepOffice">Is repoffice request</param>
        /// <returns></returns>
        [WebMethod]
        public DataSet wsGetShipmentInfo_bulk(int userid, int searchtype, DataSet searchDetail, string groupstatus, int? warehouseid, int isRepOffice, string gatewayCode)
        {
            try
            {
                var xmlDoc = new XmlDocument();
                var xmlNodeParent = xmlDoc.CreateNode(XmlNodeType.Element, "root", "");
                foreach (DataRow drw in searchDetail.Tables[0].Rows)
                {
                    var xmlNode = xmlDoc.CreateNode(XmlNodeType.Element, "node", "");
                    var xmlAttribute = xmlDoc.CreateAttribute("value");
                    xmlAttribute.Value = drw["SearchValue"].ToString();
                    xmlNode.Attributes.Append(xmlAttribute);
                    xmlNodeParent.AppendChild(xmlNode);
                }
                xmlDoc.AppendChild(xmlNodeParent);

                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    sqlDB.Open();

                    var sqlStatement = new SqlCommand("Set ARITHABORT ON", sqlDB);
                    sqlStatement.CommandType = CommandType.Text;
                    sqlStatement.ExecuteNonQuery();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandText = "WMS_GetShipmentInfoByXML_2";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@GroupStatus", groupstatus);
                    query.Parameters.AddWithValue("@SearchType", searchtype);
                    query.Parameters.AddWithValue("@SearchDetail", xmlDoc.InnerXml);
                    query.Parameters.AddWithValue("@isRepOffice", isRepOffice);
                    query.Parameters.AddWithValue("@GatewayCode", gatewayCode);
                    if (warehouseid.HasValue)
                        query.Parameters.AddWithValue("@Warehouseid", warehouseid.Value);
                    else
                        query.Parameters.AddWithValue("@Warehouseid", DBNull.Value);
                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetShipmentInfo_bulk: " + ex.Message, userid, ex.StackTrace);
                return null;
            }
        }

        #endregion

        #region Custom Function 8 - Process Transfer Order (Obsolete)

        [WebMethod]
        public string wsProcessTransferOrder(int userid, int fwarehouseID, int twarehouseID, string remarks, DataSet ds)
        {
            try
            {
                var wmsservice = new WMSMWebService();
                var dsResult = wmsservice.wsTransferSalesOrder(ConfigurationManager.AppSettings["ISMPass"].ToString(), userid.ToString(), ds, fwarehouseID, twarehouseID, remarks);

                return string.Empty;
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsProcessTransferOrder: " + ex.Message, userid, ex.StackTrace);
                return ex.Message;
            }
        }

        #endregion

        #region Custom Function 9 - WMS StockMovement Report

        [WebMethod]
        public DataSet wsGetWMSStockMovement(int userid, long whsuppid, long prodsuppid, DateTime fdate, DateTime tdate)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandTimeout = 1000;
                    query.CommandText = "GetWMSStockMovement";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@whsuppid", whsuppid);
                    query.Parameters.AddWithValue("@prodsuppid", prodsuppid);
                    query.Parameters.AddWithValue("@fdate", fdate);
                    query.Parameters.AddWithValue("@tdate", tdate);
                    
                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetWMSStockMovement: " + ex.Message, userid, ex.StackTrace);
                return null;
            }
        }

        [WebMethod]
        public string wsGetIRNameByShipNo(int userid, decimal shipno)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    var sql = "SELECT CAST(( CASE " +
                                    "WHEN TCONameIndividual.CheckName IS NULL THEN TCONameCorporate.CheckName " +
                                    "ELSE TCONameIndividual.CheckName " +
                                    "END ) AS VARCHAR(100)) AS 'IRName' " +
                                    "FROM ShipHeader with(nolock) " +
                                    "LEFT OUTER JOIN GQNET.dbo.TCONameIndividual AS TCONameIndividual WITH (NoLock) ON Shipheader.TCO = TCONameIndividual.TCO " +
                                    "LEFT OUTER JOIN GQNET.dbo.TCONameCorporate AS TCONameCorporate WITH (NoLock) ON Shipheader.TCO = TCONameCorporate.TCO " +
                                    "WHERE SHIPNO = @shipno";

                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandText = sql;
                    query.CommandType = CommandType.Text;
                    query.Parameters.AddWithValue("@shipno", shipno);
                    sqlDB.Open();

                    var result = query.ExecuteScalar();
                    return (result == DBNull.Value) ? string.Empty : (string)result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetIRNameByShipNo: " + ex.Message, userid, ex.StackTrace);
                return string.Empty;
            }
        }

        #endregion

        #region Custom Function 10 - Unpack Shipment

        [Serializable]
        public class UnPackShipment
        {
            public decimal ShipNo { get; set; }
            public long OrderlineID { get; set; }
            public string LMID { get; set; }
            public string Remark { get; set; }
        }

        [WebMethod]
        public DataSet wsGetUnpackShipment(int userid, long whsuppid, string irid, string countrycode, int? fyear, int? fweek, int? tyear, int? tweek,
            DateTime? orderdate, decimal? shipno, long? prodsuppid, string batchno, string lotno)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandText = "WMS_GetUnpackShipment";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = whsuppid;
                    query.Parameters.Add("@CustomerReference", SqlDbType.VarChar).Value = irid;
                    query.Parameters.Add("@CountryCode", SqlDbType.Char).Value = countrycode;
                    query.Parameters.Add("@OrderFromYear", SqlDbType.SmallInt).Value = fyear.HasValue ? fyear.Value : 0;
                    query.Parameters.Add("@OrderFromWeek", SqlDbType.SmallInt).Value = fweek.HasValue ? fweek.Value : 0; ;
                    query.Parameters.Add("@OrderToYear", SqlDbType.SmallInt).Value = tyear.HasValue ? tyear.Value : 0; ;
                    query.Parameters.Add("@OrderToWeek", SqlDbType.SmallInt).Value = tweek.HasValue ? tweek.Value : 0;

                    if (orderdate.HasValue)
                        query.Parameters.Add("@OrderDate", SqlDbType.SmallDateTime).Value = orderdate.Value;
                    else
                        query.Parameters.Add("@OrderDate", SqlDbType.SmallDateTime).Value = DBNull.Value;

                    if (shipno.HasValue)
                        query.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = shipno;
                    else
                        query.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = DBNull.Value;

                    if (prodsuppid.HasValue)
                        query.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = prodsuppid;
                    else
                        query.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = DBNull.Value;

                    query.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = batchno;
                    query.Parameters.Add("@LotNo", SqlDbType.VarChar).Value = lotno;

                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, userid, ex.StackTrace);
                return null;
            }
        }

        [WebMethod]
        public DataSet wsGetUnpackShipmentBulk(int userid, long whsuppid, DataSet searchDetail, int searchtype)
        {
            try
            {
                var xmlDoc = new XmlDocument();
                var xmlNodeParent = xmlDoc.CreateNode(XmlNodeType.Element, "root", "");
                foreach (DataRow drw in searchDetail.Tables[0].Rows)
                {
                    var xmlNode = xmlDoc.CreateNode(XmlNodeType.Element, "node", "");
                    var xmlAttribute = xmlDoc.CreateAttribute("value");
                    xmlAttribute.Value = drw["SearchValue"].ToString();
                    xmlNode.Attributes.Append(xmlAttribute);
                    xmlNodeParent.AppendChild(xmlNode);
                }
                xmlDoc.AppendChild(xmlNodeParent);

                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    sqlDB.Open();

                    var sqlStatement = new SqlCommand("Set ARITHABORT ON", sqlDB);
                    sqlStatement.CommandType = CommandType.Text;
                    sqlStatement.ExecuteNonQuery();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandText = "WMS_GetUnpackShipmentBulk";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@SearchType", searchtype);
                    query.Parameters.AddWithValue("@WarehouseSupplimentID", whsuppid);
                    query.Parameters.AddWithValue("@SearchDetail", xmlDoc.InnerXml);
                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, userid, ex.StackTrace);
                return null;
            }
        }

        [WebMethod]
        public bool wsProcessUnpackShipment(int userid, UnPackShipment[] unpackShipments)
        {
            using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
            {

                sqlDB.Open();
                var tran = sqlDB.BeginTransaction();
                var errmsg = string.Empty;
                try
                {
                    foreach (var unpackShipment in unpackShipments)
                    {
                        var orderline = OrderLine.GetOrderLineByID(unpackShipment.OrderlineID);
                        if (string.IsNullOrEmpty(orderline.Description))
                        {
                            WSTracking.InsertWSTracking(orderline.OrderLineID, orderline.ShipNo.ToString(), DateTime.Now, "ERROR", string.Format("{0}, {1}", "wsProcessUnpackShipment: ", " Orderline contains empty description in UnPackShipment Module"), userid, string.Empty);
                            continue;
                        }

                        var query = new SqlCommand("WMS_ProcessUnpackShipment", sqlDB, tran);
                        query.CommandType = System.Data.CommandType.StoredProcedure;
                        query.Parameters.AddWithValue("@userid", userid);
                        query.Parameters.AddWithValue("@orderlineid", unpackShipment.OrderlineID);
                        query.Parameters.AddWithValue("@LMID", unpackShipment.LMID);
                        query.Parameters.AddWithValue("@shipno", unpackShipment.ShipNo);
                        query.Parameters.AddWithValue("@remark", unpackShipment.Remark);
                        query.Parameters.AddWithValue("@errorMsg", string.Empty);

                        var releaseLMIDs = orderline.Description.Split(new char[] { '$' });
                        if (releaseLMIDs.Count() == 0)
                        {
                            errmsg = string.Format("OrderLine {0}, ShipNo {1} Description cannot found charater $", unpackShipment.OrderlineID, unpackShipment.ShipNo);
                            throw new Exception("Record cannot be updated, please try again later");
                        }

                        foreach (var releaseLMID in releaseLMIDs)
                        {
                            var items = releaseLMID.Split(new char[] { '#' });
                            if (items.Count() != 2)
                            {
                                errmsg = string.Format("OrderLine {0}, ShipNo {1} Description cannot found charater #", unpackShipment.OrderlineID, unpackShipment.ShipNo);
                                throw new Exception("Record cannot be updated, please try again later");
                            }

                            var deductInventory = new SqlCommand("WMS_DeductInventoryByLMID", sqlDB, tran);
                            deductInventory.CommandType = System.Data.CommandType.StoredProcedure;
                            deductInventory.Parameters.AddWithValue("@lmid", items.GetValue(0));
                            deductInventory.Parameters.AddWithValue("@quantity", items.GetValue(1));
                            deductInventory.Parameters.AddWithValue("@userid", userid);
                            var deductResult = deductInventory.ExecuteNonQuery();

                            if (deductResult == 0)
                            {
                                errmsg = string.Format("OrderLine {0}, ShipNo {1} deduct Inventory LMID {2} Quantity {3} Fail.", unpackShipment.OrderlineID,unpackShipment.ShipNo, items.GetValue(0), items.GetValue(1));
                                throw new Exception("System is currently busy. Please try again later");
                            }
                        }

                        // for return
                        query.Parameters["@errorMsg"].Size = 10240;
                        query.Parameters["@errorMsg"].Direction = ParameterDirection.Output;
                        var result = query.ExecuteNonQuery();

                        if (result == 0)
                        {
                            errmsg = string.Format("OrderLine {0}, ShipNo {1} Store Proc WMS_ProcessUnpackShipment didn't update any record.", unpackShipment.OrderlineID, unpackShipment.ShipNo);
                            throw new Exception("System is currently busy. Please try again later");
                        }

                        if (!string.IsNullOrEmpty(query.Parameters["@errorMsg"].Value.ToString()))
                        {
                            errmsg = string.Format("OrderLine {0}, ShipNo {1} Store Proc WMS_ProcessUnpackShipment Fail.", unpackShipment.OrderlineID, unpackShipment.ShipNo);
                            throw new Exception(query.Parameters["@errorMsg"].Value.ToString());
                        }
                    }

                    tran.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", string.Format("Outgoing Unpack Shipment Fail.{0} {1}", errmsg, ex.Message), userid, ex.StackTrace);
                    return false;
                }
            }
        }
        #endregion

        #region Custom Function 11 - Stockist

        /// <summary>
        /// Web service for getting stockist pickup
        /// </summary>
        /// <param name="whid">warehouseid</param>
        /// <param name="userid">userid</param>
        /// <param name="irid">irid</param>
        /// <param name="searchtype">search type</param>
        /// <param name="searchDetail">search detail</param>
        /// <returns></returns>
        [WebMethod]
        public DataSet wsStockistPickUp_info(int whid, int userid, string irid, int searchtype, DataSet searchDetail)
        {
            try
            {
                var xmlDoc = new XmlDocument();
                var xmlNodeParent = xmlDoc.CreateNode(XmlNodeType.Element, "root", "");

                if (searchtype != 0)
                {
                    if (searchDetail.Tables.Count == 0)
                        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsStockistPickUp_info: ", userid, string.Format("invalid searchtype with no dataset: {0}", searchtype));

                    foreach (DataRow drw in searchDetail.Tables[0].Rows)
                    {
                        var xmlNode = xmlDoc.CreateNode(XmlNodeType.Element, "node", "");
                        var xmlAttribute = xmlDoc.CreateAttribute("value");
                        xmlAttribute.Value = drw["SearchValue"].ToString();
                        xmlNode.Attributes.Append(xmlAttribute);
                        xmlNodeParent.AppendChild(xmlNode);
                    }
                    xmlDoc.AppendChild(xmlNodeParent);
                }

                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    sqlDB.Open();

                    var sqlStatement = new SqlCommand("Set ARITHABORT ON", sqlDB);
                    sqlStatement.CommandType = CommandType.Text;
                    sqlStatement.ExecuteNonQuery();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    //query.CommandText = "WMS_RepOffPickUpSelect";
                    query.CommandText = "WMS_StockistSearchBulk";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@TCO", irid);
                    query.Parameters.AddWithValue("@IsXmlQuery", searchtype);
                    query.Parameters.AddWithValue("@XmlDoc", xmlDoc.InnerXml);
                    query.Parameters.AddWithValue("@warehouseid", whid);
                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsStockistPickUp_info: " + ex.Message, userid, ex.StackTrace);
                var ds = new DataSet();
                var dt = new DataTable();
                dt.Columns.Add("ErrorMsg", typeof(string));
                dt.Rows.Add("Invalid data provided. Please correct the excel file and try again");
                ds.Tables.Add(dt);
                return ds;
            }
        }

        /// <summary>
        /// Web service for processing repoffice (for stockist search page)
        /// </summary>
        /// <param name="userID">UserID</param>
        /// <param name="username">UserName</param>
        /// <param name="whSupplimentID">WarehouseSupplimentID</param>
        /// <param name="lineinfo">LineInfo</param>
        /// <param name="statusid">Shipment Status ID</param>
        /// <param name="shipmentInfos">a list of shipment info object</param>
        /// <returns>an error message or string.empty if no error found during the process</returns>
        [WebMethod]
        public string wsProcessStockiest(int userID, string username, long whSupplimentID, string lineinfo, int statusid, ShipmentInfo[] items)
        {
            var wmsWebService = new WMSMWebService();

            using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
            {
                sqlDB.Open();
                var tran = sqlDB.BeginTransaction();

                try
                {
                    var strWHQuery = "Select warehouseid from wms_warehousesuppliment with(nolock) where warehousesupplid  = @whsupplimentid";
                    var queryWH = new SqlCommand(strWHQuery, sqlDB, tran);
                    queryWH.CommandType = System.Data.CommandType.Text;
                    queryWH.Parameters.AddWithValue("@whsupplimentid", whSupplimentID);
                    var rsWH = (int)queryWH.ExecuteScalar();

                    #region

                    var dsGoodsIssue = new DataSet();
                    var dtGoodsIssue = new DataTable();
                    dtGoodsIssue.Columns.Add("SOMSShipmentNo", typeof(string));
                    dtGoodsIssue.Columns.Add("MaterialCode", typeof(string));
                    dtGoodsIssue.Columns.Add("OrderLineID", typeof(long));
                    dtGoodsIssue.Columns.Add("Quantity", typeof(decimal));
                    dtGoodsIssue.Columns.Add("AWBNo", typeof(string));
                    dtGoodsIssue.Columns.Add("StorageLoc", typeof(string));
                    dtGoodsIssue.Columns.Add("UnitOfMesurement", typeof(string));

                    var saploc = WarehouseSuppliment.GetSAPLocation(whSupplimentID);

                    #endregion

                    //var ds = new DataSet();
                    //var dt = new DataTable();
                    //dt.Columns.Add("ShipNo", typeof(string));
                    //dt.Columns.Add("Remarks", typeof(string));

                    foreach (var item in items)
                    {
                        //dt.Rows.Add(new object[] { item.ShipNo, lineinfo });

                        var orderlineid = 0m;
                        var query = new SqlCommand("WMS_ProcessStockiest", sqlDB, tran);
                        query.CommandType = System.Data.CommandType.StoredProcedure;
                        query.Parameters.AddWithValue("@shipno", item.ShipNo);
                        query.Parameters.AddWithValue("@prodcode", item.ProdCode);
                        query.Parameters.AddWithValue("@quantity", item.Quantity);
                        query.Parameters.AddWithValue("@whsupplimentid", whSupplimentID);
                        query.Parameters.AddWithValue("@userid", userID);
                        query.Parameters.AddWithValue("@remark", lineinfo);
                        query.Parameters.AddWithValue("@statusid", statusid);
                        query.Parameters.AddWithValue("@errorMsg", string.Empty);
                        query.Parameters.AddWithValue("@orderlineid", orderlineid);

                        // for return
                        query.Parameters["@errorMsg"].Size = 10240;
                        query.Parameters["@errorMsg"].Direction = ParameterDirection.Output;
                        query.Parameters["@orderlineid"].Direction = ParameterDirection.Output;
                        var result = query.ExecuteNonQuery();

                        if (result == 0)
                        {
                            WSTracking.InsertWSTracking(null, item.ShipNo.ToString(), DateTime.Now, "ERROR", "wsProcessStockiest fail to process",
                                userID, string.Format("No orderline is inserted or updated. shipno: {0}", item.ShipNo));
                            throw new Exception(string.Format("No orderline is inserted or updated. shipno: {0}", item.ShipNo));
                        }

                        if (query.Parameters["@errorMsg"].Value == DBNull.Value)
                        {
                            dtGoodsIssue.Rows.Add(new object[] { item.ShipNo, item.ProdCode, query.Parameters["@orderlineid"].Value, item.Quantity, string.Empty, saploc, string.Empty });
                            continue;
                        }

                        return (string)query.Parameters["@errorMsg"].Value;
                    }

                    //ds.Tables.Add(dt);
                    //var dsWebService = wmsWebService.wsStockistPicUp_Update(ConfigurationManager.AppSettings["ISMPass"].ToString(), username, lineinfo, ds, statusid, rsWH);

                    //if (dsWebService.Tables.Count == 0 || dsWebService.Tables[0].Columns.Count != 2)
                    //{
                    //    //|| dsWebService.Tables[0].Rows[0][1].ToString() != "111")
                    //    foreach (DataRow drwRow in dsWebService.Tables[0].Rows)
                    //    {
                    //        if (drwRow[1].ToString() != "111")
                    //            return string.Format("Records cannot be updated! Reference code: {0}:{1}", drwRow[0], drwRow[1]);
                    //    }

                    //    return "Records cannot be updated! Please try again later";
                    //}

                    dsGoodsIssue.Tables.Add(dtGoodsIssue);
                    var somsws = new SOMSService.SOMSService();
                    somsws.wsProcessGIPickupAsync(ConfigurationManager.AppSettings["SOMSPass"], dsGoodsIssue, userID);

                    tran.Commit();
                    return string.Empty;
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, userID, ex.Source + " " + ex.StackTrace);
                    return "Records cannot be updated. Please try again later.";
                }
                finally
                {
                    sqlDB.Close();
                }
            }
        }

        #endregion

        #region Custom Function 12 - RepOffice Update

        /// <summary>
        /// Web service for get data for repoffice update
        /// </summary>
        /// <param name="whsuppid">warehouse supplimentid</param>
        /// <param name="userid">userid</param>
        /// <param name="irid">irid</param>
        /// <param name="orsno">orsno</param>
        /// <param name="xmlDoc">xml doc</param>
        /// <returns>DataSet contains repoffice update grid info</returns>
        [WebMethod]
        public DataSet wsGetRepOfficeUpdateList(long whsuppid, int? userid, string irid, string orsno, XmlDocument xmlDoc)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    sqlDB.Open();

                    var sqlStatement = new SqlCommand("Set ARITHABORT ON", sqlDB);
                    sqlStatement.CommandType = CommandType.Text;
                    sqlStatement.ExecuteNonQuery();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandText = "WMS_GetRepOfficeUpdateList";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@whsuppid", whsuppid);
                    query.Parameters.AddWithValue("@irid", irid);
                    query.Parameters.AddWithValue("@orsno", orsno);
                    if (xmlDoc != null)
                        query.Parameters.AddWithValue("@XmlDoc", xmlDoc.InnerXml);

                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetRepOfficeUpdateList: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return null;
            }
        }

        #endregion

        #region Custom Function 13 - Stock Relocation

        public class Inventory4Relocation
        {
            public long WarehouseSupplimentID { get; set; }
            public string LMID { get; set; }
            public string NewLMID { get; set; }
            public decimal Quantity { get; set; }
            public long LocationID { get; set; }
        }

        [WebMethod]
        public DataSet wsGetInventory4Relocation(long whsuppid, long flocationid, long tolocationid, int userid)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    sqlDB.Open();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandType = CommandType.StoredProcedure;
                    query.CommandText = "WMS_GetInventory4Relocation";
                    query.Parameters.AddWithValue("@whsuppid", whsuppid);
                    query.Parameters.AddWithValue("@flocationid", flocationid);
                    query.Parameters.AddWithValue("@tlocationid", tolocationid);
                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsRelocation: " + ex.Message, userid, ex.StackTrace);
                return null;
            }
        }

        [WebMethod]
        public bool wsProcessInventory4Relocation(int userid, List<Inventory4Relocation> inventory4Relocations)
        {
            using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
            {
                sqlDB.Open();
                var trans = sqlDB.BeginTransaction();

                try
                {
                    foreach (var item in inventory4Relocations)
                    {
                        var query = new SqlCommand();
                        query.Connection = sqlDB;
                        query.Transaction = trans;
                        query.CommandType = CommandType.StoredProcedure;
                        query.CommandText = "WMS_ProcessInventory4Relocation";
                        query.Parameters.AddWithValue("@whsuppid", item.WarehouseSupplimentID);
                        query.Parameters.AddWithValue("@lmid", item.LMID);
                        query.Parameters.AddWithValue("@newlmid", item.NewLMID);
                        query.Parameters.AddWithValue("@quantity", item.Quantity);
                        query.Parameters.AddWithValue("@locationid", item.LocationID);
                        query.Parameters.AddWithValue("@userid", userid);
                        query.ExecuteNonQuery();
                    }

                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsProcessInventory4Relocation: " + ex.Message, userid, ex.StackTrace);
                    return false;
                }
            }
        }

        #endregion

        #region Custom Function 14 - Stock Take

        public class StockTakeItem
        {
            public long WarehouseSupplimentID { get; set; }
            public long ProductSupplimentID { get; set; }
            public long LocationID { get; set; }
            public int Quantity { get; set; }
            public int PhysicalIn { get; set; }
            public string ProdCode { get; set; }
            public string Remark { get; set; }
            public int BatchNo { get; set; }
        }

        /// <summary>
        /// Process StockTake (Stock adjustment)
        /// </summary>
        /// <param name="userid">a userid</param>
        /// <param name="stocktakeItems">a list of stocktake item to process stock adjustment</param>
        /// <returns>Return empty string after complete all the process, or an error message if the process cannot be process</returns>
        [WebMethod]
        public string wsProcessStockTake(int userid, List<StockTakeItem> stocktakeItems)
        {
            using (var wmsdb = new WMSDatabaseDataContext())
            {
                wmsdb.Connection.Open();
                wmsdb.Transaction = wmsdb.Connection.BeginTransaction();

                try
                {
                    foreach (var stocktakeItem in stocktakeItems)
                    {
                        var adjustValue = (stocktakeItem.PhysicalIn - stocktakeItem.Quantity);
                        var lmid = Globals.GetUniqueKey();
                        long? orderheaderid = 0L;
                        long? orderlineid = 0L;

                        //since only prodcode passing into the web
                        //therefore extra work are required to query prod suppid
                        var prodsupp = ProductSuppliment.GetProductSupplimentByCode(stocktakeItem.ProdCode);
                        stocktakeItem.ProductSupplimentID = prodsupp.ProductSupplimentID;

                        if (adjustValue >= 0)
                        {
                            wmsdb.WMS_InsertOrderHeadernOrderLine(string.Empty, 37, stocktakeItem.WarehouseSupplimentID, userid, "Stocktake",
                                stocktakeItem.ProductSupplimentID, adjustValue, lmid, ref orderheaderid, ref orderlineid);

                            if (stocktakeItem.LocationID == 0)
                                wmsdb.WMS_AddInventory4StockTake(lmid, adjustValue, stocktakeItem.ProdCode,
                                    stocktakeItem.WarehouseSupplimentID, userid, null, stocktakeItem.Remark, orderheaderid, orderlineid);
                            else
                                wmsdb.WMS_AddInventory4StockTake(lmid, adjustValue, stocktakeItem.ProdCode,
                                stocktakeItem.WarehouseSupplimentID, userid, stocktakeItem.LocationID, stocktakeItem.Remark, orderheaderid, orderlineid);

                            //wmsdb.ws_UpdateStockAdj(stocktakeItem.BatchNo, stocktakeItem.ProdCode, string.Empty, stocktakeItem.Remark);
                        }
                        else
                        {
                            var errorMsg = string.Empty;

                            //take absolute value
                            adjustValue = adjustValue * -1;
                            wmsdb.WMS_InsertOrderHeadernOrderLine(string.Empty, 37, stocktakeItem.WarehouseSupplimentID, userid, "Stocktake",
                                stocktakeItem.ProductSupplimentID, adjustValue, lmid, ref orderheaderid, ref orderlineid);
                            wmsdb.WMS_DeductInventory4StockTake(adjustValue, stocktakeItem.ProdCode, stocktakeItem.WarehouseSupplimentID, userid,
                                stocktakeItem.LocationID, stocktakeItem.Remark, orderheaderid, orderlineid, ref errorMsg);
                            //wmsdb.ws_UpdateStockAdj(stocktakeItem.BatchNo, stocktakeItem.ProdCode, string.Empty, stocktakeItem.Remark);

                            if (errorMsg != string.Empty)
                                return errorMsg;
                        }
                    }

                    wmsdb.Transaction.Commit();
                    return string.Empty;
                }
                catch (Exception ex)
                {
                    wmsdb.Transaction.Rollback();
                    BLL.WMS.WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, userid,
                        ex.StackTrace);
                    throw ex;
                }
            }
        }

        /// <summary>
        /// Get available batch no by warehouse 
        /// </summary>
        /// <param name="userid">UserID</param>
        /// <param name="whsuppid">WarehouseSupplimentID</param>
        /// <returns>Returns a stored prod 'WMS_GetStockTakeBatch' result</returns>
        [WebMethod]
        public DataSet wsGetStockAdjBatchNo(int userid, long whsuppid)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    sqlDB.Open();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandText = "WMS_GetStockTakeBatch";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@whsuppid", whsuppid);

                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetStockAdjBatchNo: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// Get stock adjustment records by batch no
        /// </summary>
        /// <param name="userid">UserID</param>
        /// <param name="whsuppid">WarehouseSupplimentID</param>
        /// <param name="batchno">Stock Adjustment Batch No</param>
        /// <returns>Returns a stored prod 'WMS_GetStockTakeByBatchNo' result</returns>
        [WebMethod]
        public DataSet wsGetStockAdjByBatchNo(int userid, long whsuppid, string batchno)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    sqlDB.Open();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandText = "WMS_GetStockTakeByBatchNo";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@whsuppid", whsuppid);
                    query.Parameters.AddWithValue("@batchno", batchno);

                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetStockAdjBatchNo: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return null;
            }
        }

        // Insert stock adjustment records
        [WebMethod]
        public string wsInsertStockAdj(string ProdCode, string StorageID, int StockQty, int Qty, int Diff, int BatchNo, int UserID, long whsuppid)
        {
            // Create Instance of Connection and Command Object
            SqlConnection myConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            SqlCommand myCommand = new SqlCommand();
            string result = "";

            // Set flag for negative difference
            int IsDiffNeg = 0;
            if (Diff >= 0)
            {
                IsDiffNeg = 0;
            }
            else if (Diff < 0)
            {
                IsDiffNeg = 1;
                Diff = Diff * -1;
            }

            try
            {
                // Mark the Command as a SPROC
                myCommand.Connection = myConnection;
                myCommand.CommandType = CommandType.StoredProcedure;
                myCommand.CommandText = "ws_InsertStockAdj";

                // Add Parameters to SPROC
                myCommand.Parameters.AddWithValue("@whsuppid", whsuppid);
                myCommand.Parameters.AddWithValue("@ProdCode", ProdCode);
                myCommand.Parameters.AddWithValue("@StorageID", StorageID);
                myCommand.Parameters.AddWithValue("@StockQty", StockQty);
                myCommand.Parameters.AddWithValue("@Qty", Qty);
                myCommand.Parameters.AddWithValue("@Difference", Diff);
                myCommand.Parameters.AddWithValue("@IsDiffNeg", IsDiffNeg);
                myCommand.Parameters.AddWithValue("@BatchNo", BatchNo);
                myCommand.Parameters.AddWithValue("@UserID", UserID);

                // Open the database connection and execute the command
                myConnection.Open();
                myCommand.ExecuteNonQuery();

                return result = "";
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsInsertStockAdj: " + ex.Message, UserID, ex.StackTrace);

                QNIvan.QNWebService QNIvan = new QNIvan.QNWebService();
                string ErrorDesc = ex.Message + "&& ..." + ex.StackTrace.Substring(ex.StackTrace.Length - 50);
                QNIvan.AddErrorLog("", "System", "WMSQNDBService.wsInsertStockAdj", ErrorDesc);

                return result = "System error. Please contact our Technical Support.";
            }
            finally
            {
                if (myConnection.State != ConnectionState.Closed)
                    myConnection.Close();
            }
        }

        // Update stock adjustment status
        [WebMethod]
        public string wsUpdateStockAdj(int BatchNo, string ProdCode, string StorageID, string Remark)
        {
            // Create Instance of Connection and Command Object
            SqlConnection myConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            SqlCommand myCommand = new SqlCommand();
            string result = "";

            try
            {
                // Mark the Command as a SPROC
                myCommand.Connection = myConnection;
                myCommand.CommandType = CommandType.StoredProcedure;
                myCommand.CommandText = "ws_UpdateStockAdj";

                // Add Parameters to SPROC
                myCommand.Parameters.AddWithValue("@ProdCode", ProdCode);
                myCommand.Parameters.AddWithValue("@StorageID", StorageID);
                myCommand.Parameters.AddWithValue("@BatchNo", BatchNo);
                myCommand.Parameters.AddWithValue("@Remark", Remark);

                // Open the database connection and execute the command
                myConnection.Open();
                myCommand.ExecuteNonQuery();

                return result = "";
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsUpdateStockAdj: " + ex.Message, null, ex.StackTrace);

                QNIvan.QNWebService QNIvan = new QNIvan.QNWebService();
                string ErrorDesc = ex.Message + "&& ..." + ex.StackTrace.Substring(ex.StackTrace.Length - 50);
                QNIvan.AddErrorLog("", "System", "WMSQNDBService.wsUpdateStockAdj", ErrorDesc);

                return result = "System error. Please contact our Technical Support.";
            }
            finally
            {
                if (myConnection.State != ConnectionState.Closed)
                    myConnection.Close();
            }
        }

        // Get New Batch No. for WMS_StockAdj
        [WebMethod]
        public string wsGetBatchNoStockAdj(int userid, long whsuppid)
        {
            // Create Instance of Connection and Command Object
            SqlConnection myConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            SqlCommand myCommand = new SqlCommand();
            string result = "";

            try
            {
                // Mark the Command as a SPROC
                myCommand.Connection = myConnection;
                myCommand.CommandType = CommandType.StoredProcedure;
                myCommand.CommandText = "ws_GetBatchNoStockAdj";

                // Add Parameters to SPROC
                SqlParameter myPara = new SqlParameter("@BatchNo", SqlDbType.Int);
                myPara.Direction = ParameterDirection.Output;
                myCommand.Parameters.Add(myPara);
                myCommand.Parameters.AddWithValue("@whsuppid", whsuppid);

                // Open the database connection and execute the command
                myConnection.Open();
                myCommand.ExecuteNonQuery();

                if (myPara.Value != null)
                {
                    result = myPara.Value.ToString();
                }

                return result;
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetBatchNoStockAdj: " + ex.Message, null, ex.StackTrace);

                QNIvan.QNWebService QNIvan = new QNIvan.QNWebService();
                string ErrorDesc = ex.Message + "&& ..." + ex.StackTrace.Substring(ex.StackTrace.Length - 50);
                QNIvan.AddErrorLog("", "System", "WMSQNDBService.wsGetBatchNoStockAdj", ErrorDesc);

                return result = "";
            }
            finally
            {
                if (myConnection.State != ConnectionState.Closed)
                    myConnection.Close();
            }
        }

        /// <summary>
        /// Get batch no display value by batch no
        /// </summary>
        /// <param name="userid">UserID</param>
        /// <param name="batchno">BatchNo</param>
        /// <returns>Return BatchNo display valye by batch no</returns>
        [WebMethod]
        public string wsGetBatchNoDisplayValueByBatchNo(int userid, long whsuppid, string batchno)
        {
            try
            {
                using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    var sql = "SELECT CONVERT(varchar(8), CreateDate, 112) + ' - ' + CONVERT(varchar(8), WMS_StockAdj.BatchNo, 112) AS DataText " +
                        "FROM WMS_StockAdj WHERE Isupdated = 0 AND warehousesupplimentid = @whsuppid AND BatchNo = @batchno " +
                        "ORDER BY WMS_StockAdj.BatchNo ";
                    var cmd = new SqlCommand(sql, conn);
                    conn.Open();
                    cmd.Parameters.AddWithValue("@whsuppid", whsuppid);
                    cmd.Parameters.AddWithValue("@batchno", batchno);

                    return (string)cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetBatchNoDisplayValueByBatchNo: " + ex.Message, null, ex.StackTrace);
                return string.Empty;
            }
        }

        // Add stock quantity according to physical stock
        [WebMethod]
        public string wsAddInventory4StockTake(string LMID, int Qty, string ProdCode, long WhSupplimentID, int UserID, long LocationId, string remark)
        {
            // Create Instance of Connection and Command Object
            SqlConnection myConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            SqlCommand myCommand = new SqlCommand();
            string result = "";

            try
            {
                // Mark the Command as a SPROC
                myCommand.Connection = myConnection;
                myCommand.CommandType = CommandType.StoredProcedure;
                myCommand.CommandText = "WMS_AddInventory4StockTake";

                // Add Parameters to SPROC
                myCommand.Parameters.AddWithValue("@LMID", LMID);
                myCommand.Parameters.AddWithValue("@quantity", Qty);
                myCommand.Parameters.AddWithValue("@prodcode", ProdCode);
                myCommand.Parameters.AddWithValue("@WhSupplimentID", WhSupplimentID);
                myCommand.Parameters.AddWithValue("@userid", UserID);
                myCommand.Parameters.AddWithValue("@locationid", LocationId);
                myCommand.Parameters.AddWithValue("@remark", remark);

                // Open the database connection and execute the command
                myConnection.Open();
                myCommand.ExecuteNonQuery();

                return result = "";
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsAddInventory4StockTake: " + ex.Message, UserID, ex.StackTrace);

                QNIvan.QNWebService QNIvan = new QNIvan.QNWebService();
                string ErrorDesc = ex.Message + "&& ..." + ex.StackTrace.Substring(ex.StackTrace.Length - 50);
                QNIvan.AddErrorLog("", "System", "WMSQNDBService.wsAdjustInventory4StockTake", ErrorDesc);

                return result = "System error. Please contact our Technical Support.";
            }
            finally
            {
                if (myConnection.State != ConnectionState.Closed)
                    myConnection.Close();
            }
        }

        // Deduct stock quantity according to physical stock
        [WebMethod]
        public string wsDeductInventory4StockTake(int Qty, string ProdCode, long WhSupplimentID, int UserID, long LocationId, string remark)
        {
            // Create Instance of Connection and Command Object
            SqlConnection myConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            SqlCommand myCommand = new SqlCommand();
            string result = "";

            try
            {
                // Mark the Command as a SPROC
                myCommand.Connection = myConnection;
                myCommand.CommandType = CommandType.StoredProcedure;
                myCommand.CommandText = "WMS_DeductInventory4StockTake";

                // Add Parameters to SPROC
                myCommand.Parameters.AddWithValue("@rquantity", -1 * Qty);
                myCommand.Parameters.AddWithValue("@prodcode", ProdCode);
                myCommand.Parameters.AddWithValue("@whsupplimentid", WhSupplimentID);
                myCommand.Parameters.AddWithValue("@userid", UserID);
                myCommand.Parameters.AddWithValue("@locationid", LocationId);
                myCommand.Parameters.AddWithValue("@remark", remark);
                SqlParameter myPara = new SqlParameter("@errorMsg", SqlDbType.VarChar, 255);
                myPara.Direction = ParameterDirection.Output;
                myCommand.Parameters.Add(myPara);

                // Open the database connection and execute the command
                myConnection.Open();
                myCommand.ExecuteNonQuery();

                if (myPara.Value != null)
                {
                    result = myPara.Value.ToString();
                }

                return result;
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsDeductInventory4StockTake: " + ex.Message, UserID, ex.StackTrace);

                QNIvan.QNWebService QNIvan = new QNIvan.QNWebService();
                string ErrorDesc = ex.Message + "&& ..." + ex.StackTrace.Substring(ex.StackTrace.Length - 50);
                QNIvan.AddErrorLog("", "System", "WMSQNDBService.wsDeductInventory4StockTake", ErrorDesc);

                result = "System error. Please contact our Technical Support.";
                return result;
            }
            finally
            {
                if (myConnection.State != ConnectionState.Closed)
                    myConnection.Close();
            }
        }

        [WebMethod]
        public DataSet wsGetStock(string WhSupplimentID, int IsWithLocationID)
        {
            // Create Instance of Connection and Command Object
            SqlConnection myConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            SqlCommand myCommand = new SqlCommand();

            try
            {
                // Mark the Command as a SPROC
                myCommand.Connection = myConnection;
                myCommand.CommandType = CommandType.StoredProcedure;
                myCommand.CommandText = "ws_GetStock";

                // Add Parameters to SPROC
                myCommand.Parameters.AddWithValue("@WhSupplimentID", WhSupplimentID);
                myCommand.Parameters.AddWithValue("@IsWithLocationID", IsWithLocationID);

                // Open the database connection and execute the command
                myConnection.Open();

                DataSet Resultds = new DataSet();
                SqlDataAdapter myDa = new SqlDataAdapter(myCommand);
                DataSet myDs = new DataSet();
                myDa.Fill(myDs, "StockTable");

                if (myDs != null)
                {
                    if (myDs.Tables.Count > 0)
                    {
                        if (myDs.Tables[0].Rows.Count > 0)
                        {
                            Resultds = myDs;
                        }
                    }
                }

                return Resultds;
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetStock: " + ex.Message, null, ex.StackTrace);

                QNIvan.QNWebService QNIvan = new QNIvan.QNWebService();
                string ErrorDesc = ex.Message + "&& ..." + ex.StackTrace.Substring(ex.StackTrace.Length - 50);
                QNIvan.AddErrorLog("", "System", "WMSQNDBService.wsGetStock", ErrorDesc);
                return null;
            }
            finally
            {
                if (myConnection.State != ConnectionState.Closed)
                    myConnection.Close();
            }
        }

        #endregion

        #region Custom Function 15 - Stocks Transaction Report

        /// <summary>
        /// Get stocks transaction report (for product transaction movement by order no or ship no)
        /// </summary>        
        /// <param name="userid">UserID</param>
        /// <param name="whsuppid">WarehouseSuppliment ID</param>
        /// <param name="prodsuppid">ProductSuppliment ID</param>
        /// <param name="orderno">Order No</param>
        /// <param name="shipno">Ship No</param>
        /// <param name="fdate">Search range start date</param>
        /// <param name="tdate"> Search range end date (exclusive)</param>
        /// <returns>Return a result of stored prod 'WMS_GetStocksTransaction' by input parameters</returns>
        [WebMethod]
        public DataSet wsGetStocksTransactionReport(int userid, long whsuppid, long prodsuppid, string orderno, string transno, decimal shipno, DateTime fdate, DateTime tdate)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    sqlDB.Open();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandText = "WMS_GetStocksTransaction";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@whsuppid", whsuppid);
                    query.Parameters.AddWithValue("@prodsuppid", prodsuppid);
                    query.Parameters.AddWithValue("@orderno", orderno);
                    query.Parameters.AddWithValue("@transno", transno);
                    query.Parameters.AddWithValue("@shipno", shipno);
                    query.Parameters.AddWithValue("@fdate", fdate);
                    query.Parameters.AddWithValue("@tdate", tdate);

                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetStockAdjBatchNo: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return null;
            }
        }

        #endregion

        #region Custom Function 16 - Current Stock Report

        /// <summary>
        /// Get current stock report by para
        /// </summary>
        /// <param name="userid">UserID</param>
        /// <param name="whsuppid">WarehouseSupplimentID</param>
        /// <param name="prodsuppid">ProductSupplimentID</param>
        /// <returns>Return a result of stored prod 'WMS_GetCurrentStockReport' by input parameters</returns>
        [WebMethod]
        public DataSet wsGetCurrentStockReport(int userid, long whsuppid, string batchno, string lotno, long? prodsuppid)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    sqlDB.Open();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandTimeout = 6000;
                    query.CommandText = "WMS_GetCurrentStockReport";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@whsuppid", whsuppid);
                    query.Parameters.AddWithValue("@batchno", batchno);
                    query.Parameters.AddWithValue("@lotno", lotno);

                    if (prodsuppid.HasValue)
                        query.Parameters.AddWithValue("@prodsuppid", prodsuppid.Value);
                    else
                        query.Parameters.AddWithValue("@prodsuppid", 0);

                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetCurrentStockReport: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// Get current stock report with paging
        /// </summary>
        /// <param name="userid">UserID</param>
        /// <param name="whsuppid">WarehouseSupplimentID</param>
        /// <param name="prodsuppid">ProductSupplimentID</param>
        /// <returns>Return a result of stored prod 'WMS_GetCurrentStockReport' by input parameters</returns>
        [WebMethod]
        public DataSet GetCurrentStockReport(int userid, long whsuppid, string batchno, string lotno, long? prodsuppid, int pageIndex, int pageSize)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    sqlDB.Open();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandTimeout = 6000;
                    query.CommandText = "WMS_GetCurrentStockReportNew";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@whsuppid", whsuppid);
                    query.Parameters.AddWithValue("@batchno", batchno);
                    query.Parameters.AddWithValue("@lotno", lotno);
                    query.Parameters.AddWithValue("@Start", (pageIndex * pageSize) + 1);
                    query.Parameters.AddWithValue("@End", ((pageIndex + 1) * pageSize));

                    if (prodsuppid.HasValue)
                        query.Parameters.AddWithValue("@prodsuppid", prodsuppid.Value);
                    else
                        query.Parameters.AddWithValue("@prodsuppid", 0);

                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetCurrentStockReport: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// Get CurrentStockReport's Row Count
        /// </summary>
        /// <param name="userid">UserID</param>
        /// <param name="whsuppid">WarehouseSupplimentID</param>
        /// <param name="prodsuppid">ProductSupplimentID</param>
        /// <returns>Row Count</returns>
        [WebMethod]
        public int GetCurrentStockReportCount(int userid, long whsuppid, string batchno, string lotno, long? prodsuppid)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    sqlDB.Open();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandTimeout = 6000;
                    query.CommandText = "WMS_GetCurrentStockReportNewCount";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@whsuppid", whsuppid);
                    query.Parameters.AddWithValue("@batchno", batchno);
                    query.Parameters.AddWithValue("@lotno", lotno);

                    if (prodsuppid.HasValue)
                        query.Parameters.AddWithValue("@prodsuppid", prodsuppid.Value);
                    else
                        query.Parameters.AddWithValue("@prodsuppid", 0);
                    
                    return (int)query.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetCurrentStockReport: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return 0;
            }
        }
        #endregion

        #region Custom Function 17 - Serial No

        [WebMethod]
        public bool wsGetSerialNumProduct(int userid, string prodcode)
        {
            try
            {
                using (var dbconn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    var sql = "Select * from Gqnet.dbo.ProdAttributes with(Nolock)where Attributecode = 55 and prodcode = @Prodcode ";
                    var cmd = new SqlCommand(sql, dbconn);
                    cmd.Parameters.AddWithValue("@Prodcode", prodcode);

                    dbconn.Open();
                    var result = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                    return result.Read();
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsCheckSerialNum: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return false;
            }
        }

        [WebMethod]
        public string wsGetSerialNum(int userid)
        {
            try
            {
                using (var dbconn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    var sql = "select TextValue from SysParameter where isactive = 1 and InfoType = 80 ";
                    var cmd = new SqlCommand(sql, dbconn);

                    dbconn.Open();
                    var result = cmd.ExecuteScalar();
                    return result == DBNull.Value ? string.Empty : (string)result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsCheckSerialNum: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return string.Empty;
            }
        }

        [WebMethod]
        public bool wsCheckSerialNum(int userid, string serialno)
        {
            try
            {
                using (var dbconn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    var sql = "SELECT * FROM Outgoing_SerialNumber with(nolock)  WHERE SerialNum = @SerialNum";
                    var cmd = new SqlCommand(sql, dbconn);
                    cmd.Parameters.AddWithValue("@SerialNum", serialno);

                    dbconn.Open();
                    var result = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                    return result.Read();
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsCheckSerialNum: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return false;
            }
        }

        [WebMethod]
        public bool wsCheckExSerailNum(int userid, string orderno, int itemno, string prodcode, string serialnum)
        {
            try
            {
                using (var dbconn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    var sql = "SELECT SerialNum FROM Outgoing_SerialNumber with(nolock) WHERE "
                    + " OrderNo = @OrderNo and itemno = @ItemNo and Prodcode = @ProdCode and isactive = 1 ";
                    var cmd = new SqlCommand(sql, dbconn);
                    cmd.Parameters.AddWithValue("@OrderNo", orderno);
                    cmd.Parameters.AddWithValue("@ItemNo", itemno);
                    cmd.Parameters.AddWithValue("@ProdCode", prodcode);

                    dbconn.Open();
                    var result = cmd.ExecuteScalar();

                    if (result == null)
                        result = string.Empty;

                    if (serialnum == (string)result)
                        return true;

                    //if (wsCheckSerialNum(userid, serialnum))
                    //    return true;

                    return false;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsCheckExSerailNum: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return false;
            }
        }

        [WebMethod]
        public bool wsCheckExSerailNumForReship(int userid, string orderno, int itemno, string prodcode, string serialnum)
        {
            try
            {
                using (var dbconn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    //var sql = "SELECT SerialNum FROM Outgoing_SerialNumber with(nolock) WHERE "
                    //+ " NOT OrderNo = @OrderNo and NOT itemno = @ItemNo and NOT Prodcode = @ProdCode and SerialNum = @SerialNum and isactive = 1 ";
                    //var cmd = new SqlCommand(sql, dbconn);
                    //cmd.Parameters.AddWithValue("@OrderNo", orderno);
                    //cmd.Parameters.AddWithValue("@ItemNo", itemno);
                    //cmd.Parameters.AddWithValue("@ProdCode", prodcode);
                    //cmd.Parameters.AddWithValue("@SerialNum", serialnum);

                    var sql = "SELECT SerialNum FROM Outgoing_SerialNumber with(nolock) WHERE "
                        + " NOT (OrderNo = @OrderNo AND itemno = @ItemNo AND Prodcode = @ProdCode) "
                        + " AND SerialNum = @SerialNum "
                        + " AND isactive = 1 ";
                    var cmd = new SqlCommand(sql, dbconn);
                    cmd.Parameters.AddWithValue("@OrderNo", orderno);
                    cmd.Parameters.AddWithValue("@ItemNo", itemno);
                    cmd.Parameters.AddWithValue("@ProdCode", prodcode);
                    cmd.Parameters.AddWithValue("@SerialNum", serialnum);


                    dbconn.Open();
                    var result = cmd.ExecuteScalar();

                    if (result == DBNull.Value)
                        result = string.Empty;

                    if (serialnum == (string)result)
                        return true;

                    return false;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsCheckExSerailNumForReship: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return false;
            }
        }

        #endregion

        #region Custom Function 18 - Shipment Outgoing

        [Serializable]
        public class OutgoingShipment
        {
            public decimal ShipNo { get; set; }
            public string Address { get; set; }
            public string BatchNo { get; set; }
            public string LotNo { get; set; }
            public string Remark { get; set; }
            public bool IsCustomKit { get; set; }
            public long CustomKitBatchNo { get; set; }
        }

        [Serializable]
        public class ManualPicking
        {
            public long ProductSupplimentID { get; set; }
            public string LMID { get; set; }
        }

        [Serializable]
        public class PrintInventoryList
        {
            public string LMID { get; set; }
            public int? Quantity { get; set; }
            public int? UpdatedBy { get; set; }
            public int? ReservedQuantity { get; set; }
        }

        //[WebMethod]
        //public string wsProcessOutgoingShipment_Test(int userid, long whsuppid, List<ManualPicking> mPickInventories,
        //    List<OutgoingShipment> outgoingShipments, out string errorMessage, out List<PrintInventoryList> pInventoryList)
        //{
        //    string stage = "s";
        //    var wmsDB = new WMSDatabaseDataContext();
        //    stage += "0";
        //    wmsDB.Connection.Open();
        //    wmsDB.Transaction = wmsDB.Connection.BeginTransaction();
        //    stage += "1,";
        //    errorMessage = string.Empty;
        //    pInventoryList = new List<PrintInventoryList>();
        //    stage += "2,";

        //    //try
        //    //{
        //    //    stage += "988,";
        //    //}
        //    //catch
        //    //{
        //    //    stage += "987,";
        //    //}
        //    //finally
        //    //{
        //    //    stage += "985,";
        //    //    wmsDB.Connection.Close();
        //    //    stage += "986,";
        //    //}

           

        //    try
        //    {
        //        var inventoryDB = new InventoryDatabaseDataContext();
        //        var saploc = WarehouseSuppliment.GetSAPLocation(whsuppid);
        //        stage += "3,";
        //        #region DataSet
        //        DataSet dsGI = new DataSet();
        //        DataTable dtGI = new DataTable();
        //        dtGI.Columns.Add("SONo", typeof(string));
        //        dtGI.Columns.Add("OrderLineID", typeof(Int64));
        //        dtGI.Columns.Add("SONoMaterialNo", typeof(string));
        //        dtGI.Columns.Add("MaterialCode", typeof(string));
        //        dtGI.Columns.Add("Quantity", typeof(Int64));
        //        dtGI.Columns.Add("StorageLoc", typeof(string));
        //        dtGI.Columns.Add("SOMSShipmentNo", typeof(string));
        //        dtGI.Columns.Add("AWBNo", typeof(string));
        //        dtGI.Columns.Add("UnitOfMesurement", typeof(string));
        //        #endregion
        //        stage += "4,";
        //        foreach (var outgoingShipment in outgoingShipments)
        //        {
        //            stage += "5,";
        //            long? eOrderHeaderID = null;
        //            long? eOrderLineID = null;

        //            var shipheader = (from item in inventoryDB.ShipHeaders
        //                              where item.ShipNo == outgoingShipment.ShipNo
        //                              select item).First();

        //            var shipdetail = (from item in inventoryDB.ShipDetails
        //                              where item.ShipNo == outgoingShipment.ShipNo
        //                              select item).First();

        //            var orderlines = (from orderline in wmsDB.WMS_OrderLines
        //                              where orderline.ShipNo == outgoingShipment.ShipNo &&
        //                                  orderline.Status != "Cancelled" & orderline.Status != "Reverted"
        //                              select orderline).ToList();

        //            var prodsupp = (from item in wmsDB.WMS_ProductSuppliments
        //                            where item.ProductID == shipdetail.ProdCode
        //                            select item).First();

        //            var countrycode = shipheader.CountryCode;
        //            stage += "6," + prodsupp.ProductID;
        //            if (string.IsNullOrEmpty(countrycode))
        //                countrycode = wmsDB.ExecuteQuery<string>("SELECT CountryCode FROM GQNET.dbo.TCOAddress WITH (NOLOCK) WHERE TCO = {0} AND TCOAddress.AddrType = '2'", shipheader.TCO).FirstOrDefault();
        //            stage += "7,";
        //            var seq = (from item in wmsDB.WMS_Sequencenos where item.TransTypeID == 5 select item).First();
        //            seq.SqnceNo += 1;
        //            seq.UpdateDate = DateTime.Now;
        //            wmsDB.SubmitChanges();
        //            stage += "8,";
        //            #region 1. insert or update orderheader / orderline
        //            if (orderlines.Count == 0)
        //            {
        //                #region add a new orderheader /orderline for returned data

        //                #region New OrderHeader
        //                var rOrderHeader = new WMS_OrderHeader();
        //                rOrderHeader.CountryCode = countrycode;
        //                rOrderHeader.CourierID = null;
        //                rOrderHeader.CustomerReference = shipheader.TCO;
        //                rOrderHeader.DocumentReference = null;
        //                rOrderHeader.ExternalReference = null;
        //                rOrderHeader.ForwardOrderRef = null;
        //                rOrderHeader.IsBOM = false;
        //                rOrderHeader.ISMCounter = null;
        //                rOrderHeader.OrderDate = shipheader.OrderDate;
        //                rOrderHeader.OrderNo = seq.SqnceNo.ToString();
        //                rOrderHeader.OrderTypeID = Convert.ToInt32(QI.OrderType.SO);
        //                rOrderHeader.OrderWeek = shipheader.Week.HasValue ? Convert.ToInt16(shipheader.Week) : (short?)null;
        //                rOrderHeader.OrderYear = shipheader.Year.HasValue ? Convert.ToInt16(shipheader.Year) : (short?)null;
        //                rOrderHeader.ParentID = null;
        //                rOrderHeader.PODocType = "";
        //                rOrderHeader.PONo = null;
        //                rOrderHeader.QNDBOrderNo = shipheader.OrderNum;
        //                rOrderHeader.Remarks = string.Empty;
        //                rOrderHeader.ShipmentDate = shipheader.SCSDate;
        //                rOrderHeader.Status = Convert.ToByte(QI.OrderStatus.Pending);
        //                rOrderHeader.SubOrderType = Convert.ToInt32(QI.OrderType.SO);
        //                rOrderHeader.ToWarehouseID = null;
        //                rOrderHeader.UpatedDate = DateTime.Now;
        //                rOrderHeader.UpdatedBy = userid;
        //                rOrderHeader.WarehouseSupplimentID = whsuppid;
        //                rOrderHeader.Remarks = outgoingShipment.Remark;
        //                wmsDB.WMS_OrderHeaders.InsertOnSubmit(rOrderHeader);
        //                wmsDB.SubmitChanges();

        //                eOrderHeaderID = rOrderHeader.OrderHeaderID;
        //                #endregion

        //                #region New OrderLine
        //                var rOrderLine = new WMS_OrderLine();
        //                rOrderLine.AccCategory = '0';
        //                rOrderLine.BatchNo = outgoingShipment.BatchNo;
        //                rOrderLine.Description = string.Empty;
        //                rOrderLine.IsChgProd = 0;
        //                rOrderLine.IsCusKit = outgoingShipment.IsCustomKit ? (int)outgoingShipment.CustomKitBatchNo : 0;
        //                rOrderLine.isDelete = 'N';
        //                rOrderLine.ItemCat = '0';
        //                rOrderLine.ItemNoOfPO = null;
        //                rOrderLine.LineInfo = null;
        //                rOrderLine.LMID = null;
        //                rOrderLine.LMID1 = null;
        //                rOrderLine.LotNo = outgoingShipment.LotNo;
        //                rOrderLine.OrderHeaderID = rOrderHeader.OrderHeaderID;
        //                rOrderLine.ParentID = null;
        //                rOrderLine.PONo = null;
        //                rOrderLine.ProductSupplimentID = prodsupp.ProductSupplimentID;
        //                rOrderLine.PutAwayQuantity = shipdetail.ItemNo;
        //                rOrderLine.QCQty = 0;
        //                rOrderLine.Quantity = shipdetail.Quantity;
        //                rOrderLine.Remarks = outgoingShipment.Remark;
        //                rOrderLine.SerialNum = null;
        //                rOrderLine.ShipNo = shipdetail.ShipNo;
        //                rOrderLine.Status = Enum.GetName(typeof(OrderlineStatus), OrderlineStatus.Packing);
        //                rOrderLine.StorageLoc = saploc;
        //                rOrderLine.SubProductSupplimentID = prodsupp.ProductSupplimentID;
        //                rOrderLine.SubQuantity = shipdetail.Quantity;
        //                rOrderLine.SUOM = prodsupp.UOM;
        //                rOrderLine.UpdatedBy = userid;
        //                rOrderLine.UpdatedDate = DateTime.Now;
        //                wmsDB.WMS_OrderLines.InsertOnSubmit(rOrderLine);
        //                wmsDB.SubmitChanges();
        //                eOrderLineID = rOrderLine.OrderLineID;
        //                #endregion

        //                #endregion
        //            }
        //            else
        //            {
        //                #region update data
        //                foreach (var orderline in orderlines)
        //                {
        //                    if (orderline.Status != OrderlineStatus.Pending.ToString())
        //                        throw new Exception("Shipment(s) have been updated for this record by another user.");

        //                    eOrderHeaderID = orderline.OrderHeaderID;
        //                    eOrderLineID = orderline.OrderLineID;

        //                    //1. update orderheader / orderline from delivered to returned
        //                    var oHeader = (from item in wmsDB.WMS_OrderHeaders where item.OrderHeaderID == orderline.OrderHeaderID select item).First();
        //                    oHeader.OrderNo = seq.SqnceNo.ToString();
        //                    oHeader.OrderTypeID = Convert.ToInt32(QI.OrderType.SO);
        //                    oHeader.SubOrderType = Convert.ToInt32(QI.OrderType.SO);
        //                    oHeader.Status = Convert.ToByte(OrderStatus.Pending);
        //                    oHeader.UpatedDate = DateTime.Now;
        //                    oHeader.UpdatedBy = userid;
        //                    wmsDB.SubmitChanges();

        //                    var oLine = (from item in wmsDB.WMS_OrderLines where item.OrderLineID == orderline.OrderLineID select item).First();
        //                    oLine.IsCusKit = outgoingShipment.IsCustomKit ? (int)outgoingShipment.CustomKitBatchNo : 0;
        //                    oLine.Status = OrderlineStatus.Packing.ToString();
        //                    oLine.StorageLoc = saploc;
        //                    oLine.UpdatedDate = DateTime.Now;
        //                    oLine.UpdatedBy = userid;
        //                    oLine.BatchNo = outgoingShipment.BatchNo;
        //                    oLine.LotNo = outgoingShipment.LotNo;
        //                    wmsDB.SubmitChanges();
        //                }

        //                #endregion
        //            }
        //            #endregion
        //            stage += "8.5,";
        //            if (!string.IsNullOrEmpty(saploc))
        //            {
        //                DataRow dr = dtGI.NewRow();
        //                dr["SONo"] = shipheader.OrderNum;
        //                dr["OrderLineID"] = eOrderLineID;
        //                dr["SONoMaterialNo"] = "";
        //                dr["MaterialCode"] = prodsupp.ProductID;
        //                dr["Quantity"] = shipdetail.Quantity;
        //                dr["StorageLoc"] = saploc;
        //                dr["SOMSShipmentNo"] = outgoingShipment.ShipNo;
        //                dr["AWBNo"] = "";
        //                dr["UnitOfMesurement"] = "";
        //                dtGI.Rows.Add(dr);
        //            }
        //            stage += "9,";
        //            var requiredQty = shipdetail.Quantity;
        //            var lmidDescription = string.Empty;
        //            stage += "10,";
        //            if (outgoingShipment.IsCustomKit)
        //            {
        //                stage += "10.1,";
        //                #region deduct inventory by custom kit

        //                var inventories = (from oheader in wmsDB.WMS_OrderHeaders
        //                                   join oline in wmsDB.WMS_OrderLines on oheader.OrderHeaderID equals oline.OrderHeaderID
        //                                   join ckFGTran in wmsDB.WMS_CustomKitFGTrans on oline.OrderLineID equals ckFGTran.OrderLineID
        //                                   join inventory in wmsDB.WMS_Inventories on ckFGTran.LMID equals inventory.LMID
        //                                   join stocktype in wmsDB.WMS_StockTypes on inventory.StockTypeID equals stocktype.StockTypeId
        //                                   where inventory.WarehouseSupplimentID == whsuppid && inventory.ProductSupplimentID == prodsupp.ProductSupplimentID
        //                                   && oheader.OrderHeaderID == outgoingShipment.CustomKitBatchNo && ckFGTran.StatusID == 4 &&
        //                                   stocktype.IsAllowPicking.Value && inventory.Quantity > 0
        //                                   select inventory);

        //                #region 3. update inventory && insert product transaction

        //                if (inventories.Count() == 0)
        //                {
        //                    errorMessage = "Wrong custom kit batch no. is selected";
        //                    return errorMessage;
        //                }

        //                if (inventories.Sum(t => t.Quantity) < shipdetail.Quantity)
        //                {
        //                    errorMessage = string.Format("Invaild Outgoing transaction. Insufficient Quantity for Product: {0}", prodsupp.ProductID);
        //                    return errorMessage;
        //                }

        //                foreach (var item in inventories)
        //                {
        //                    if (requiredQty == 0)
        //                        break;

        //                    var ckInventory = (from ckFGTran in wmsDB.WMS_CustomKitFGTrans where ckFGTran.LMID == item.LMID && ckFGTran.StatusID == 4 select ckFGTran).First();

        //                    var qtytake = item.Quantity > requiredQty ? requiredQty : item.Quantity;
        //                    requiredQty -= qtytake;

        //                    item.Quantity -= qtytake;
        //                    item.ReservedQuantity += qtytake;
        //                    item.Updatedate = DateTime.Now;
        //                    item.UpdatedBy = userid;
        //                    wmsDB.SubmitChanges();

        //                    #region Deduct inventory product transaction with its log
        //                    var prodtransDeduct = new WMS_ProductTransaction();
        //                    prodtransDeduct.FromLocation = item.LocationID;
        //                    prodtransDeduct.IsStockTake = 0;
        //                    prodtransDeduct.LMID = item.LMID;
        //                    prodtransDeduct.OrderHeaderID = eOrderHeaderID;
        //                    prodtransDeduct.OrderLineID = eOrderLineID;
        //                    prodtransDeduct.Quantity = -1 * qtytake;
        //                    prodtransDeduct.TransactionDate = DateTime.Now;
        //                    prodtransDeduct.TransactionNo = seq.SqnceNo;
        //                    prodtransDeduct.TransTypeID = Convert.ToInt32(TransactionType.Stock_Reserve);
        //                    prodtransDeduct.UpdatedBy = userid;
        //                    prodtransDeduct.UpdatedDate = DateTime.Now;
        //                    prodtransDeduct.WarehouseSupplimentID = whsuppid;
        //                    wmsDB.WMS_ProductTransactions.InsertOnSubmit(prodtransDeduct);
        //                    wmsDB.SubmitChanges();

        //                    var changelogDeduct = new WMS_ChangeLog();
        //                    changelogDeduct.LogDate = DateTime.Now;
        //                    changelogDeduct.ModuleID = Convert.ToInt32(Modules.New_Shipments);
        //                    changelogDeduct.Action = "Add";
        //                    changelogDeduct.Description = String.Format("Product Transaction#{0} has been Added.", prodtransDeduct.TransactionID);
        //                    changelogDeduct.Submodule = "Product Transaction";
        //                    changelogDeduct.UserID = userid;
        //                    wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelogDeduct);
        //                    wmsDB.SubmitChanges();
        //                    #endregion

        //                    #region Add inventory product transaction with its log
        //                    var prodtransAdd = new WMS_ProductTransaction();
        //                    prodtransAdd.FromLocation = item.LocationID;
        //                    prodtransAdd.IsStockTake = 0;
        //                    prodtransAdd.LMID = item.LMID;
        //                    prodtransAdd.OrderHeaderID = eOrderHeaderID;
        //                    prodtransAdd.OrderLineID = eOrderLineID;
        //                    prodtransAdd.Quantity = qtytake;
        //                    prodtransAdd.TransactionDate = DateTime.Now;
        //                    prodtransAdd.TransactionNo = seq.SqnceNo;
        //                    prodtransAdd.TransTypeID = Convert.ToInt32(TransactionType.Stock_Reserve);
        //                    prodtransAdd.UpdatedBy = userid;
        //                    prodtransAdd.UpdatedDate = DateTime.Now;
        //                    prodtransAdd.WarehouseSupplimentID = whsuppid;
        //                    wmsDB.WMS_ProductTransactions.InsertOnSubmit(prodtransAdd);
        //                    wmsDB.SubmitChanges();

        //                    var changelogAdd = new WMS_ChangeLog();
        //                    changelogAdd.LogDate = DateTime.Now;
        //                    changelogAdd.ModuleID = Convert.ToInt32(Modules.New_Shipments);
        //                    changelogAdd.Action = "Add";
        //                    changelogAdd.Description = String.Format("Product Transaction#{0} has been Added.", prodtransDeduct.TransactionID);
        //                    changelogAdd.Submodule = "Product Transaction";
        //                    changelogAdd.UserID = userid;
        //                    wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelogAdd);
        //                    wmsDB.SubmitChanges();
        //                    #endregion

        //                    if (string.IsNullOrEmpty(lmidDescription))
        //                        lmidDescription = item.LMID + "#" + qtytake;
        //                    else
        //                        lmidDescription += "$" + item.LMID + "#" + qtytake;

        //                    #region 5. insert change log
        //                    var changelog = new WMS_ChangeLog();
        //                    changelog.LogDate = DateTime.Now;
        //                    changelog.ModuleID = Convert.ToInt32(Modules.New_Shipments);
        //                    changelog.Action = "Update";
        //                    changelog.Description = String.Format("LMID# " + item.LMID + " with Qty# {0} And reserved Qty# {1} has been updated.", -qtytake, qtytake);
        //                    changelog.Submodule = "Inventory";
        //                    changelog.UserID = userid;
        //                    wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelog);
        //                    wmsDB.SubmitChanges();
        //                    #endregion

        //                    #region Add custom kit item
        //                    var ckFGTrans = new WMS_CustomKitFGTran();
        //                    ckFGTrans.ShipNo = outgoingShipment.ShipNo;
        //                    ckFGTrans.OrderLineID = eOrderLineID;
        //                    ckFGTrans.BOMLotID = ckInventory.BOMLotID;
        //                    ckFGTrans.AssemblyID = prodsupp.ProductSupplimentID;
        //                    ckFGTrans.Quantity = (decimal)shipdetail.Quantity.Value;
        //                    ckFGTrans.LMID = item.LMID;
        //                    ckFGTrans.StatusID = 3;
        //                    ckFGTrans.IsActive = true;
        //                    ckFGTrans.UpdatedBy = userid;
        //                    ckFGTrans.UpdatedDate = DateTime.Now;
        //                    ckFGTrans.SAPKitID = ckInventory.SAPKitID;
        //                    ckFGTrans.SAPDocNo = ckInventory.SAPDocNo;
        //                    wmsDB.WMS_CustomKitFGTrans.InsertOnSubmit(ckFGTrans);
        //                    wmsDB.SubmitChanges();
        //                    #endregion

        //                    var pInventory = pInventoryList.Where(t => t.LMID == item.LMID).FirstOrDefault();
        //                    if (pInventory == null)
        //                    {
        //                        var tempInv = new PrintInventoryList();
        //                        tempInv.LMID = item.LMID;
        //                        tempInv.Quantity = item.Quantity - qtytake;
        //                        tempInv.UpdatedBy = qtytake;
        //                        tempInv.ReservedQuantity += qtytake;
        //                        pInventoryList.Add(tempInv);
        //                    }
        //                    else
        //                    {
        //                        pInventory.Quantity -= qtytake;
        //                        pInventory.UpdatedBy += qtytake;
        //                        pInventory.ReservedQuantity += qtytake;
        //                    }
        //                }

        //                //4. update orderline
        //                if (string.IsNullOrEmpty(lmidDescription))
        //                {
        //                    errorMessage = "Invalid outgoing shipment transaction. Please try again";
        //                    return errorMessage;
        //                }

        //                var eOrderLine = (from item in wmsDB.WMS_OrderLines where item.OrderLineID == eOrderLineID select item).First();
        //                eOrderLine.Description = lmidDescription;
        //                wmsDB.SubmitChanges();

        //                #endregion

        //                #endregion
        //            }
        //            else if (mPickInventories.Count > 0)
        //            //else if (mPickInventories.Select(t => t.ProductSupplimentID).Contains(prodsupp.ProductSupplimentID))
        //            {
        //                stage += "10.2,";
        //                #region deduct inventory by manual pick

        //                var pendingPickInventories = mPickInventories.Where(t => t.ProductSupplimentID == prodsupp.ProductSupplimentID);

        //                foreach (var mPickInventory in pendingPickInventories)
        //                {
        //                    var inventories = (from item in wmsDB.WMS_Inventories
        //                                       where item.LMID == mPickInventory.LMID
        //                                       orderby item.PutawayDate
        //                                       select item);

        //                    #region Check Sum of Quantity
        //                    if (inventories.Sum(t => t.Quantity) == 0)
        //                        continue;

        //                    //if (inventories.Sum(t => t.Quantity) < shipdetail.Quantity)
        //                    //{
        //                    //    errorMessage = string.Format("Invaild Outgoing transaction. Insufficient Quantity for Product: {0}", prodsupp.ProductID);
        //                    //    return errorMessage;
        //                    //}

        //                    #endregion

        //                    foreach (var item in inventories)
        //                    {
        //                        if (requiredQty == 0)
        //                            break;

        //                        var qtytake = item.Quantity > requiredQty ? requiredQty : item.Quantity;
        //                        requiredQty -= qtytake;

        //                        item.Quantity -= qtytake;
        //                        item.ReservedQuantity += qtytake;
        //                        item.Updatedate = DateTime.Now;
        //                        item.UpdatedBy = userid;
        //                        wmsDB.SubmitChanges();

        //                        #region Deduct inventory product transaction with its log
        //                        var prodtransDeduct = new WMS_ProductTransaction();
        //                        prodtransDeduct.FromLocation = item.LocationID;
        //                        prodtransDeduct.IsStockTake = 0;
        //                        prodtransDeduct.LMID = item.LMID;
        //                        prodtransDeduct.OrderHeaderID = eOrderHeaderID;
        //                        prodtransDeduct.OrderLineID = eOrderLineID;
        //                        prodtransDeduct.Quantity = -1 * qtytake;
        //                        prodtransDeduct.TransactionDate = DateTime.Now;
        //                        prodtransDeduct.TransactionNo = seq.SqnceNo;
        //                        prodtransDeduct.TransTypeID = Convert.ToInt32(TransactionType.Stock_Reserve);
        //                        prodtransDeduct.UpdatedBy = userid;
        //                        prodtransDeduct.UpdatedDate = DateTime.Now;
        //                        prodtransDeduct.WarehouseSupplimentID = whsuppid;
        //                        wmsDB.WMS_ProductTransactions.InsertOnSubmit(prodtransDeduct);
        //                        wmsDB.SubmitChanges();

        //                        var changelogDeduct = new WMS_ChangeLog();
        //                        changelogDeduct.LogDate = DateTime.Now;
        //                        changelogDeduct.ModuleID = Convert.ToInt32(Modules.New_Shipments);
        //                        changelogDeduct.Action = "Add";
        //                        changelogDeduct.Description = String.Format("Product Transaction#{0} has been Added.", prodtransDeduct.TransactionID);
        //                        changelogDeduct.Submodule = "Product Transaction";
        //                        changelogDeduct.UserID = userid;
        //                        wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelogDeduct);
        //                        wmsDB.SubmitChanges();
        //                        #endregion

        //                        #region Add inventory product transaction with its log
        //                        var prodtransAdd = new WMS_ProductTransaction();
        //                        prodtransAdd.FromLocation = item.LocationID;
        //                        prodtransAdd.IsStockTake = 0;
        //                        prodtransAdd.LMID = item.LMID;
        //                        prodtransAdd.OrderHeaderID = eOrderHeaderID;
        //                        prodtransAdd.OrderLineID = eOrderLineID;
        //                        prodtransAdd.Quantity = qtytake;
        //                        prodtransAdd.TransactionDate = DateTime.Now;
        //                        prodtransAdd.TransactionNo = seq.SqnceNo;
        //                        prodtransAdd.TransTypeID = Convert.ToInt32(TransactionType.Stock_Reserve);
        //                        prodtransAdd.UpdatedBy = userid;
        //                        prodtransAdd.UpdatedDate = DateTime.Now;
        //                        prodtransAdd.WarehouseSupplimentID = whsuppid;
        //                        wmsDB.WMS_ProductTransactions.InsertOnSubmit(prodtransAdd);
        //                        wmsDB.SubmitChanges();

        //                        var changelogAdd = new WMS_ChangeLog();
        //                        changelogAdd.LogDate = DateTime.Now;
        //                        changelogAdd.ModuleID = Convert.ToInt32(Modules.New_Shipments);
        //                        changelogAdd.Action = "Add";
        //                        changelogAdd.Description = String.Format("Product Transaction#{0} has been Added.", prodtransDeduct.TransactionID);
        //                        changelogAdd.Submodule = "Product Transaction";
        //                        changelogAdd.UserID = userid;
        //                        wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelogAdd);
        //                        wmsDB.SubmitChanges();
        //                        #endregion

        //                        if (string.IsNullOrEmpty(lmidDescription))
        //                            lmidDescription = item.LMID + "#" + qtytake;
        //                        else
        //                            lmidDescription += "$" + item.LMID + "#" + qtytake;

        //                        #region 5. insert change log
        //                        var changelog = new WMS_ChangeLog();
        //                        changelog.LogDate = DateTime.Now;
        //                        changelog.ModuleID = Convert.ToInt32(Modules.New_Shipments);
        //                        changelog.Action = "Update";
        //                        changelog.Description = String.Format("LMID# " + item.LMID + " with Qty# {0} And reserved Qty# {1} has been updated.", -qtytake, qtytake);
        //                        changelog.Submodule = "Inventory";
        //                        changelog.UserID = userid;
        //                        wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelog);
        //                        wmsDB.SubmitChanges();
        //                        #endregion

        //                        var pInventory = pInventoryList.Where(t => t.LMID == item.LMID).FirstOrDefault();
        //                        if (pInventory == null)
        //                        {
        //                            var tempInv = new PrintInventoryList();
        //                            tempInv.LMID = item.LMID;
        //                            tempInv.Quantity = item.Quantity - qtytake;
        //                            tempInv.UpdatedBy = qtytake;
        //                            tempInv.ReservedQuantity += qtytake;
        //                            pInventoryList.Add(tempInv);
        //                        }
        //                        else
        //                        {
        //                            pInventory.Quantity -= qtytake;
        //                            pInventory.UpdatedBy += qtytake;
        //                            pInventory.ReservedQuantity += qtytake;
        //                        }
        //                    }
        //                }

        //                //4. update orderline
        //                if (string.IsNullOrEmpty(lmidDescription))
        //                {
        //                    errorMessage = "Invalid outgoing shipment transaction. Please try again";
        //                    return errorMessage;
        //                }

        //                if (requiredQty > 0)
        //                {
        //                    errorMessage = string.Format("Invaild Outgoing transaction. Insufficient Quantity for Product: {0}", prodsupp.ProductID);
        //                    return errorMessage;
        //                }

        //                var eOrderLine = (from item in wmsDB.WMS_OrderLines where item.OrderLineID == eOrderLineID select item).First();
        //                eOrderLine.Description = lmidDescription;
        //                wmsDB.SubmitChanges();

        //                #endregion
        //            }
        //            else
        //            {
        //                stage += "10.3,";
        //                #region deduct inventory by normal pickup

        //                var excludeLMID = wmsDB.WMS_CustomKitFGTrans.Where(t => t.StatusID == 4).Select(t => t.LMID).ToList();
        //                stage += "10.3q,";
        //                var inventories = (from item in wmsDB.WMS_Inventories
        //                                   join item2 in wmsDB.WMS_StockTypes on item.StockTypeID equals item2.StockTypeId
        //                                   where item.Status == "StockIn"
        //                                   && item2.IsAllowPicking.Value
        //                                   && item.ProductSupplimentID == prodsupp.ProductSupplimentID
        //                                   && item.WarehouseSupplimentID == whsuppid
        //                                   && !excludeLMID.Contains(item.LMID)
        //                                   orderby item.PutawayDate
        //                                   select item);
        //                stage += "10.3r,";
        //                #region 3. update inventory && insert product transaction
        //                stage += "10.31,";
        //                if (inventories.Count() == 0)
        //                {
        //                    errorMessage = string.Format("Invaild Outgoing transaction. Insufficient Quantity for Product: {0}", prodsupp.ProductID);
        //                    return errorMessage;
        //                }
        //                stage += "10.32,";
        //                if (inventories.Sum(t => t.Quantity) < shipdetail.Quantity)
        //                {
        //                    errorMessage = string.Format("Invaild Outgoing transaction. Insufficient Quantity for Product: {0}", prodsupp.ProductID);
        //                    return errorMessage;
        //                }
        //                stage += "10.33,";//ok
        //                foreach (var item in inventories)
        //                {
        //                    stage += "10.34,";
        //                    if (item.Quantity == 0)
        //                        continue;

        //                    if (requiredQty == 0)
        //                        break;
        //                    stage += "10.35,";
        //                    var qtytake = item.Quantity > requiredQty ? requiredQty : item.Quantity;
        //                    requiredQty -= qtytake;

        //                    item.Quantity -= qtytake;
        //                    item.ReservedQuantity += qtytake;
        //                    item.Updatedate = DateTime.Now;
        //                    item.UpdatedBy = userid;
        //                    wmsDB.SubmitChanges();
        //                    stage += "10.36,";
        //                    #region Deduct inventory product transaction with its log
        //                    var prodtransDeduct = new WMS_ProductTransaction();
        //                    prodtransDeduct.FromLocation = item.LocationID;
        //                    prodtransDeduct.IsStockTake = 0;
        //                    prodtransDeduct.LMID = item.LMID;
        //                    prodtransDeduct.OrderHeaderID = eOrderHeaderID;
        //                    prodtransDeduct.OrderLineID = eOrderLineID;
        //                    prodtransDeduct.Quantity = -1 * qtytake;
        //                    prodtransDeduct.TransactionDate = DateTime.Now;
        //                    prodtransDeduct.TransactionNo = seq.SqnceNo;
        //                    prodtransDeduct.TransTypeID = Convert.ToInt32(TransactionType.Stock_Reserve);
        //                    prodtransDeduct.UpdatedBy = userid;
        //                    prodtransDeduct.UpdatedDate = DateTime.Now;
        //                    prodtransDeduct.WarehouseSupplimentID = whsuppid;
        //                    wmsDB.WMS_ProductTransactions.InsertOnSubmit(prodtransDeduct);
        //                    wmsDB.SubmitChanges();
        //                    stage += "10.37,";
        //                    var changelogDeduct = new WMS_ChangeLog();
        //                    changelogDeduct.LogDate = DateTime.Now;
        //                    changelogDeduct.ModuleID = Convert.ToInt32(Modules.New_Shipments);
        //                    changelogDeduct.Action = "Add";
        //                    changelogDeduct.Description = String.Format("Product Transaction#{0} has been Added.", prodtransDeduct.TransactionID);
        //                    changelogDeduct.Submodule = "Product Transaction";
        //                    changelogDeduct.UserID = userid;
        //                    wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelogDeduct);
        //                    wmsDB.SubmitChanges();
        //                    #endregion
        //                    stage += "10.38,";
        //                    #region Add inventory product transaction with its log
        //                    var prodtransAdd = new WMS_ProductTransaction();
        //                    prodtransAdd.FromLocation = item.LocationID;
        //                    prodtransAdd.IsStockTake = 0;
        //                    prodtransAdd.LMID = item.LMID;
        //                    prodtransAdd.OrderHeaderID = eOrderHeaderID;
        //                    prodtransAdd.OrderLineID = eOrderLineID;
        //                    prodtransAdd.Quantity = qtytake;
        //                    prodtransAdd.TransactionNo = seq.SqnceNo;
        //                    prodtransAdd.TransactionDate = DateTime.Now;
        //                    prodtransAdd.TransTypeID = Convert.ToInt32(TransactionType.Stock_Reserve);
        //                    prodtransAdd.UpdatedBy = userid;
        //                    prodtransAdd.UpdatedDate = DateTime.Now;
        //                    prodtransAdd.WarehouseSupplimentID = whsuppid;
        //                    wmsDB.WMS_ProductTransactions.InsertOnSubmit(prodtransAdd);
        //                    wmsDB.SubmitChanges();
        //                    stage += "10.39,";
        //                    var changelogAdd = new WMS_ChangeLog();
        //                    changelogAdd.LogDate = DateTime.Now;
        //                    changelogAdd.ModuleID = Convert.ToInt32(Modules.New_Shipments);
        //                    changelogAdd.Action = "Add";
        //                    changelogAdd.Description = String.Format("Product Transaction#{0} has been Added.", prodtransDeduct.TransactionID);
        //                    changelogAdd.Submodule = "Product Transaction";
        //                    changelogAdd.UserID = userid;
        //                    wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelogAdd);
        //                    wmsDB.SubmitChanges();
        //                    #endregion

        //                    if (string.IsNullOrEmpty(lmidDescription))
        //                        lmidDescription = item.LMID + "#" + qtytake;
        //                    else
        //                        lmidDescription += "$" + item.LMID + "#" + qtytake;

        //                    #region 5. insert change log
        //                    var changelog = new WMS_ChangeLog();
        //                    changelog.LogDate = DateTime.Now;
        //                    changelog.ModuleID = Convert.ToInt32(Modules.New_Shipments);
        //                    changelog.Action = "Update";
        //                    changelog.Description = String.Format("LMID# " + item.LMID + " with Qty# {0} And reserved Qty# {1} has been updated.", -qtytake, qtytake);
        //                    changelog.Submodule = "Inventory";
        //                    changelog.UserID = userid;
        //                    wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelog);
        //                    wmsDB.SubmitChanges();
        //                    #endregion
        //                    stage += "10.40,";
        //                    var pInventory = pInventoryList.Where(t => t.LMID == item.LMID).FirstOrDefault();
        //                    stage += "10.40p,";//ok
        //                    if (pInventory == null)
        //                    {
        //                        var tempInv = new PrintInventoryList();
        //                        tempInv.LMID = item.LMID;
        //                        tempInv.Quantity = item.Quantity - qtytake;
        //                        tempInv.UpdatedBy = qtytake;
        //                        tempInv.ReservedQuantity += qtytake;
        //                        pInventoryList.Add(tempInv);
        //                    }
        //                    else
        //                    {
        //                        pInventory.Quantity -= qtytake;
        //                        pInventory.UpdatedBy += qtytake;
        //                        pInventory.ReservedQuantity += qtytake;
        //                    }
        //                }
        //                stage += "10.41,";//ok
        //                //4. update orderline
        //                if (string.IsNullOrEmpty(lmidDescription))
        //                {
        //                    errorMessage = "Invalid outgoing shipment transaction. Please try again";
        //                    return errorMessage;
        //                }
        //                stage += "10.42,";
        //                var eOrderLine = (from item in wmsDB.WMS_OrderLines where item.OrderLineID == eOrderLineID select item).First();
        //                stage += "10.43,";
        //                eOrderLine.Description = lmidDescription;
        //                stage += "10.44,";
        //                wmsDB.SubmitChanges();
        //                stage += "10.45,";
        //                #endregion

        //                #endregion
        //            }
        //            stage += "11,";
        //        }
        //        //ok
        //        // Call SAP WebService
        //        dsGI.Tables.Add(dtGI);
        //        stage += "12,";//ok
        //        SOMSService.SOMSService SOMSService_SOMSService = new SOMSService.SOMSService();
        //        stage += "13,";//ok
        //        stage += SOMSService_SOMSService.Url.ToString(); 
        //        var dsReturn = SOMSService_SOMSService.wsProcessGI(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGI, userid);//error
        //        //if (dsReturn.Tables.Count > 0 && dsReturn.Tables[0].Columns.Contains("ErrorCode"))
        //        //{
        //        //    errorMessage = "Invalid outgoing shipment transaction. Please try again";
        //        //    return errorMessage;
        //        //}
        //        stage += "14,";
        //        wmsDB.Transaction.Commit();
        //        stage += "15,";
        //    }
        //    catch (System.Data.Linq.ChangeConflictException ex)
        //    {
        //        wmsDB.Transaction.Rollback();
        //        errorMessage = "Shipment(s) have been updated for this record by another user.";
        //        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", String.Format("Outgoing->New Shipment->Picking fail. {0}. {1}", ex.Message, errorMessage), userid, ex.StackTrace);
        //        return errorMessage;
        //    }
        //    catch (Exception ex)
        //    {
        //        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", String.Format("Outgoing->jjNew Shipment->Picking fail. {0}" + stage, ex.Message), userid, ex.StackTrace);
        //        wmsDB.Transaction.Rollback();
        //        //throw ex;
        //        errorMessage = ex.Message;
        //        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", String.Format("Outgoing->New Shipment->Picking fail. {0}" + stage, ex.Message), userid, ex.StackTrace);
        //        return errorMessage;
        //    }
        //    finally
        //    {
        //        wmsDB.Connection.Close();
        //    }
        //    stage += "16,";
        //    //return string.Empty;
        //    return stage;
        //}

        [WebMethod]
        public string wsProcessOutgoingShipment(int userid, long whsuppid, List<ManualPicking> mPickInventories,
            List<OutgoingShipment> outgoingShipments, out string errorMessage, out List<PrintInventoryList> pInventoryList)
        {
            var wmsDB = new WMSDatabaseDataContext();
            wmsDB.Connection.Open();
            wmsDB.Transaction = wmsDB.Connection.BeginTransaction();

            errorMessage = string.Empty;
            pInventoryList = new List<PrintInventoryList>();

            try
            {
                var inventoryDB = new InventoryDatabaseDataContext();
                var saploc = WarehouseSuppliment.GetSAPLocation(whsuppid);

                #region DataSet
                DataSet dsGI = new DataSet();
                DataTable dtGI = new DataTable();
                dtGI.Columns.Add("SONo", typeof(string));
                dtGI.Columns.Add("OrderLineID", typeof(Int64));
                dtGI.Columns.Add("SONoMaterialNo", typeof(string));
                dtGI.Columns.Add("MaterialCode", typeof(string));
                dtGI.Columns.Add("Quantity", typeof(Int64));
                dtGI.Columns.Add("StorageLoc", typeof(string));
                dtGI.Columns.Add("SOMSShipmentNo", typeof(string));
                dtGI.Columns.Add("AWBNo", typeof(string));
                dtGI.Columns.Add("UnitOfMesurement", typeof(string));
                #endregion

                foreach (var outgoingShipment in outgoingShipments)
                {
                    long? eOrderHeaderID = null;
                    long? eOrderLineID = null;

                    var shipheader = (from item in inventoryDB.ShipHeaders
                                      where item.ShipNo == outgoingShipment.ShipNo
                                      select item).First();

                    var shipdetail = (from item in inventoryDB.ShipDetails
                                      where item.ShipNo == outgoingShipment.ShipNo
                                      select item).First();

                    var orderlines = (from orderline in wmsDB.WMS_OrderLines
                                      where orderline.ShipNo == outgoingShipment.ShipNo &&
                                          orderline.Status != "Cancelled" & orderline.Status != "Reverted"
                                      select orderline).ToList();

                    var prodsupp = (from item in wmsDB.WMS_ProductSuppliments
                                    where item.ProductID == shipdetail.ProdCode
                                    select item).First();

                    var countrycode = shipheader.CountryCode;

                    if (string.IsNullOrEmpty(countrycode))
                        countrycode = wmsDB.ExecuteQuery<string>("SELECT CountryCode FROM GQNET.dbo.TCOAddress WITH (NOLOCK) WHERE TCO = {0} AND TCOAddress.AddrType = '2'", shipheader.TCO).FirstOrDefault();

                    var seq = (from item in wmsDB.WMS_Sequencenos where item.TransTypeID == 5 select item).First();
                    seq.SqnceNo += 1;
                    seq.UpdateDate = DateTime.Now;
                    wmsDB.SubmitChanges();

                    #region 1. insert or update orderheader / orderline
                    if (orderlines.Count == 0)
                    {
                        #region add a new orderheader /orderline for returned data

                        #region New OrderHeader
                        var rOrderHeader = new WMS_OrderHeader();
                        rOrderHeader.CountryCode = countrycode;
                        rOrderHeader.CourierID = null;
                        rOrderHeader.CustomerReference = shipheader.TCO;
                        rOrderHeader.DocumentReference = null;
                        rOrderHeader.ExternalReference = null;
                        rOrderHeader.ForwardOrderRef = null;
                        rOrderHeader.IsBOM = false;
                        rOrderHeader.ISMCounter = null;
                        rOrderHeader.OrderDate = shipheader.OrderDate;
                        rOrderHeader.OrderNo = seq.SqnceNo.ToString();
                        rOrderHeader.OrderTypeID = Convert.ToInt32(QI.OrderType.SO);
                        rOrderHeader.OrderWeek = shipheader.Week.HasValue ? Convert.ToInt16(shipheader.Week) : (short?)null;
                        rOrderHeader.OrderYear = shipheader.Year.HasValue ? Convert.ToInt16(shipheader.Year) : (short?)null;
                        rOrderHeader.ParentID = null;
                        rOrderHeader.PODocType = "";
                        rOrderHeader.PONo = null;
                        rOrderHeader.QNDBOrderNo = shipheader.OrderNum;
                        rOrderHeader.Remarks = string.Empty;
                        rOrderHeader.ShipmentDate = shipheader.SCSDate;
                        rOrderHeader.Status = Convert.ToByte(QI.OrderStatus.Pending);
                        rOrderHeader.SubOrderType = Convert.ToInt32(QI.OrderType.SO);
                        rOrderHeader.ToWarehouseID = null;
                        rOrderHeader.UpatedDate = DateTime.Now;
                        rOrderHeader.UpdatedBy = userid;
                        rOrderHeader.WarehouseSupplimentID = whsuppid;
                        rOrderHeader.Remarks = outgoingShipment.Remark;
                        wmsDB.WMS_OrderHeaders.InsertOnSubmit(rOrderHeader);
                        wmsDB.SubmitChanges();

                        eOrderHeaderID = rOrderHeader.OrderHeaderID;
                        #endregion

                        #region New OrderLine
                        var rOrderLine = new WMS_OrderLine();
                        rOrderLine.AccCategory = '0';
                        rOrderLine.BatchNo = outgoingShipment.BatchNo;
                        rOrderLine.Description = string.Empty;
                        rOrderLine.IsChgProd = 0;
                        rOrderLine.IsCusKit = outgoingShipment.IsCustomKit ? (int)outgoingShipment.CustomKitBatchNo : 0;
                        rOrderLine.isDelete = 'N';
                        rOrderLine.ItemCat = '0';
                        rOrderLine.ItemNoOfPO = null;
                        rOrderLine.LineInfo = null;
                        rOrderLine.LMID = null;
                        rOrderLine.LMID1 = null;
                        rOrderLine.LotNo = outgoingShipment.LotNo;
                        rOrderLine.OrderHeaderID = rOrderHeader.OrderHeaderID;
                        rOrderLine.ParentID = null;
                        rOrderLine.PONo = null;
                        rOrderLine.ProductSupplimentID = prodsupp.ProductSupplimentID;
                        rOrderLine.PutAwayQuantity = shipdetail.ItemNo;
                        rOrderLine.QCQty = 0;
                        rOrderLine.Quantity = shipdetail.Quantity;
                        rOrderLine.Remarks = outgoingShipment.Remark;
                        rOrderLine.SerialNum = null;
                        rOrderLine.ShipNo = shipdetail.ShipNo;
                        rOrderLine.Status = Enum.GetName(typeof(OrderlineStatus), OrderlineStatus.Packing);
                        rOrderLine.StorageLoc = saploc;
                        rOrderLine.SubProductSupplimentID = prodsupp.ProductSupplimentID;
                        rOrderLine.SubQuantity = shipdetail.Quantity;
                        rOrderLine.SUOM = prodsupp.UOM;
                        rOrderLine.UpdatedBy = userid;
                        rOrderLine.UpdatedDate = DateTime.Now;
                        wmsDB.WMS_OrderLines.InsertOnSubmit(rOrderLine);
                        wmsDB.SubmitChanges();
                        eOrderLineID = rOrderLine.OrderLineID;
                        #endregion

                        #endregion
                    }
                    else
                    {
                        #region update data
                        foreach (var orderline in orderlines)
                        {
                            if (orderline.Status != OrderlineStatus.Pending.ToString())
                                throw new Exception("Shipment(s) have been updated for this record by another user.");

                            eOrderHeaderID = orderline.OrderHeaderID;
                            eOrderLineID = orderline.OrderLineID;

                            //1. update orderheader / orderline from delivered to returned
                            var oHeader = (from item in wmsDB.WMS_OrderHeaders where item.OrderHeaderID == orderline.OrderHeaderID select item).First();
                            oHeader.OrderNo = seq.SqnceNo.ToString();
                            oHeader.OrderTypeID = Convert.ToInt32(QI.OrderType.SO);
                            oHeader.SubOrderType = Convert.ToInt32(QI.OrderType.SO);
                            oHeader.Status = Convert.ToByte(OrderStatus.Pending);
                            oHeader.UpatedDate = DateTime.Now;
                            oHeader.UpdatedBy = userid;
                            wmsDB.SubmitChanges();

                            var oLine = (from item in wmsDB.WMS_OrderLines where item.OrderLineID == orderline.OrderLineID select item).First();
                            oLine.IsCusKit = outgoingShipment.IsCustomKit ? (int)outgoingShipment.CustomKitBatchNo : 0;
                            oLine.Status = OrderlineStatus.Packing.ToString();
                            oLine.StorageLoc = saploc;
                            oLine.UpdatedDate = DateTime.Now;
                            oLine.UpdatedBy = userid;
                            oLine.BatchNo = outgoingShipment.BatchNo;
                            oLine.LotNo = outgoingShipment.LotNo;
                            wmsDB.SubmitChanges();
                        }

                        #endregion
                    }
                    #endregion

                    if (!string.IsNullOrEmpty(saploc))
                    {
                        DataRow dr = dtGI.NewRow();
                        dr["SONo"] = shipheader.OrderNum;
                        dr["OrderLineID"] = eOrderLineID;
                        dr["SONoMaterialNo"] = "";
                        dr["MaterialCode"] = prodsupp.ProductID;
                        dr["Quantity"] = shipdetail.Quantity;
                        dr["StorageLoc"] = saploc;
                        dr["SOMSShipmentNo"] = outgoingShipment.ShipNo;
                        dr["AWBNo"] = "";
                        dr["UnitOfMesurement"] = "";
                        dtGI.Rows.Add(dr);
                    }

                    var requiredQty = shipdetail.Quantity;
                    var lmidDescription = string.Empty;

                    if (outgoingShipment.IsCustomKit)
                    {
                        #region deduct inventory by custom kit

                        var inventories = (from oheader in wmsDB.WMS_OrderHeaders
                                           join oline in wmsDB.WMS_OrderLines on oheader.OrderHeaderID equals oline.OrderHeaderID
                                           join ckFGTran in wmsDB.WMS_CustomKitFGTrans on oline.OrderLineID equals ckFGTran.OrderLineID
                                           join inventory in wmsDB.WMS_Inventories on ckFGTran.LMID equals inventory.LMID
                                           join stocktype in wmsDB.WMS_StockTypes on inventory.StockTypeID equals stocktype.StockTypeId
                                           where inventory.WarehouseSupplimentID == whsuppid && inventory.ProductSupplimentID == prodsupp.ProductSupplimentID
                                           && oheader.OrderHeaderID == outgoingShipment.CustomKitBatchNo && ckFGTran.StatusID == 4 &&
                                           stocktype.IsAllowPicking.Value && inventory.Quantity > 0
                                           select inventory);

                        #region 3. update inventory && insert product transaction

                        if (inventories.Count() == 0)
                        {
                            errorMessage = "Wrong custom kit batch no. is selected";
                            return errorMessage;
                        }

                        if (inventories.Sum(t => t.Quantity) < shipdetail.Quantity)
                        {
                            errorMessage = string.Format("Invaild Outgoing transaction. Insufficient Quantity for Product: {0}", prodsupp.ProductID);
                            return errorMessage;
                        }

                        foreach (var item in inventories)
                        {
                            if (requiredQty == 0)
                                break;

                            var ckInventory = (from ckFGTran in wmsDB.WMS_CustomKitFGTrans where ckFGTran.LMID == item.LMID && ckFGTran.StatusID == 4 select ckFGTran).First();

                            var qtytake = item.Quantity > requiredQty ? requiredQty : item.Quantity;
                            requiredQty -= qtytake;

                            item.Quantity -= qtytake;
                            item.ReservedQuantity += qtytake;
                            item.Updatedate = DateTime.Now;
                            item.UpdatedBy = userid;
                            wmsDB.SubmitChanges();

                            #region Deduct inventory product transaction with its log
                            var prodtransDeduct = new WMS_ProductTransaction();
                            prodtransDeduct.FromLocation = item.LocationID;
                            prodtransDeduct.IsStockTake = 0;
                            prodtransDeduct.LMID = item.LMID;
                            prodtransDeduct.OrderHeaderID = eOrderHeaderID;
                            prodtransDeduct.OrderLineID = eOrderLineID;
                            prodtransDeduct.Quantity = -1 * qtytake;
                            prodtransDeduct.TransactionDate = DateTime.Now;
                            prodtransDeduct.TransactionNo = seq.SqnceNo;
                            prodtransDeduct.TransTypeID = Convert.ToInt32(TransactionType.Stock_Reserve);
                            prodtransDeduct.UpdatedBy = userid;
                            prodtransDeduct.UpdatedDate = DateTime.Now;
                            prodtransDeduct.WarehouseSupplimentID = whsuppid;
                            wmsDB.WMS_ProductTransactions.InsertOnSubmit(prodtransDeduct);
                            wmsDB.SubmitChanges();

                            var changelogDeduct = new WMS_ChangeLog();
                            changelogDeduct.LogDate = DateTime.Now;
                            changelogDeduct.ModuleID = Convert.ToInt32(Modules.New_Shipments);
                            changelogDeduct.Action = "Add";
                            changelogDeduct.Description = String.Format("Product Transaction#{0} has been Added.", prodtransDeduct.TransactionID);
                            changelogDeduct.Submodule = "Product Transaction";
                            changelogDeduct.UserID = userid;
                            wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelogDeduct);
                            wmsDB.SubmitChanges();
                            #endregion

                            #region Add inventory product transaction with its log
                            var prodtransAdd = new WMS_ProductTransaction();
                            prodtransAdd.FromLocation = item.LocationID;
                            prodtransAdd.IsStockTake = 0;
                            prodtransAdd.LMID = item.LMID;
                            prodtransAdd.OrderHeaderID = eOrderHeaderID;
                            prodtransAdd.OrderLineID = eOrderLineID;
                            prodtransAdd.Quantity = qtytake;
                            prodtransAdd.TransactionDate = DateTime.Now;
                            prodtransAdd.TransactionNo = seq.SqnceNo;
                            prodtransAdd.TransTypeID = Convert.ToInt32(TransactionType.Stock_Reserve);
                            prodtransAdd.UpdatedBy = userid;
                            prodtransAdd.UpdatedDate = DateTime.Now;
                            prodtransAdd.WarehouseSupplimentID = whsuppid;
                            wmsDB.WMS_ProductTransactions.InsertOnSubmit(prodtransAdd);
                            wmsDB.SubmitChanges();

                            var changelogAdd = new WMS_ChangeLog();
                            changelogAdd.LogDate = DateTime.Now;
                            changelogAdd.ModuleID = Convert.ToInt32(Modules.New_Shipments);
                            changelogAdd.Action = "Add";
                            changelogAdd.Description = String.Format("Product Transaction#{0} has been Added.", prodtransDeduct.TransactionID);
                            changelogAdd.Submodule = "Product Transaction";
                            changelogAdd.UserID = userid;
                            wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelogAdd);
                            wmsDB.SubmitChanges();
                            #endregion

                            if (string.IsNullOrEmpty(lmidDescription))
                                lmidDescription = item.LMID + "#" + qtytake;
                            else
                                lmidDescription += "$" + item.LMID + "#" + qtytake;

                            #region 5. insert change log
                            var changelog = new WMS_ChangeLog();
                            changelog.LogDate = DateTime.Now;
                            changelog.ModuleID = Convert.ToInt32(Modules.New_Shipments);
                            changelog.Action = "Update";
                            changelog.Description = String.Format("LMID# " + item.LMID + " with Qty# {0} And reserved Qty# {1} has been updated.", -qtytake, qtytake);
                            changelog.Submodule = "Inventory";
                            changelog.UserID = userid;
                            wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelog);
                            wmsDB.SubmitChanges();
                            #endregion

                            #region Add custom kit item
                            var ckFGTrans = new WMS_CustomKitFGTran();
                            ckFGTrans.ShipNo = outgoingShipment.ShipNo;
                            ckFGTrans.OrderLineID = eOrderLineID;
                            ckFGTrans.BOMLotID = ckInventory.BOMLotID;
                            ckFGTrans.AssemblyID = prodsupp.ProductSupplimentID;
                            ckFGTrans.Quantity = (decimal)shipdetail.Quantity.Value;
                            ckFGTrans.LMID = item.LMID;
                            ckFGTrans.StatusID = 3;
                            ckFGTrans.IsActive = true;
                            ckFGTrans.UpdatedBy = userid;
                            ckFGTrans.UpdatedDate = DateTime.Now;
                            ckFGTrans.SAPKitID = ckInventory.SAPKitID;
                            ckFGTrans.SAPDocNo = ckInventory.SAPDocNo;
                            wmsDB.WMS_CustomKitFGTrans.InsertOnSubmit(ckFGTrans);
                            wmsDB.SubmitChanges();
                            #endregion

                            var pInventory = pInventoryList.Where(t => t.LMID == item.LMID).FirstOrDefault();
                            if (pInventory == null)
                            {
                                var tempInv = new PrintInventoryList();
                                tempInv.LMID = item.LMID;
                                tempInv.Quantity = item.Quantity - qtytake;
                                tempInv.UpdatedBy = qtytake;
                                tempInv.ReservedQuantity += qtytake;
                                pInventoryList.Add(tempInv);
                            }
                            else
                            {
                                pInventory.Quantity -= qtytake;
                                pInventory.UpdatedBy += qtytake;
                                pInventory.ReservedQuantity += qtytake;
                            }
                        }

                        //4. update orderline
                        if (string.IsNullOrEmpty(lmidDescription))
                        {
                            errorMessage = "Invalid outgoing shipment transaction. Please try again";
                            return errorMessage;
                        }

                        var eOrderLine = (from item in wmsDB.WMS_OrderLines where item.OrderLineID == eOrderLineID select item).First();
                        eOrderLine.Description = lmidDescription;
                        wmsDB.SubmitChanges();

                        #endregion

                        #endregion
                    }
                    else if (mPickInventories.Count > 0)
                    //else if (mPickInventories.Select(t => t.ProductSupplimentID).Contains(prodsupp.ProductSupplimentID))
                    {
                        #region deduct inventory by manual pick
                        if (mPickInventories.Select(t => t.ProductSupplimentID).Contains(prodsupp.ProductSupplimentID))
                        {
                            var pendingPickInventories = mPickInventories.Where(t => t.ProductSupplimentID == prodsupp.ProductSupplimentID);

                            foreach (var mPickInventory in pendingPickInventories)
                            {
                                var inventories = (from item in wmsDB.WMS_Inventories
                                                   where item.LMID == mPickInventory.LMID
                                                   orderby item.PutawayDate
                                                   select item);

                                #region Check Sum of Quantity
                                if (inventories.Sum(t => t.Quantity) == 0)
                                    continue;

                                //if (inventories.Sum(t => t.Quantity) < shipdetail.Quantity)
                                //{
                                //    errorMessage = string.Format("Invaild Outgoing transaction. Insufficient Quantity for Product: {0}", prodsupp.ProductID);
                                //    return errorMessage;
                                //}

                                #endregion

                                foreach (var item in inventories)
                                {
                                    if (requiredQty == 0)
                                        break;

                                    var qtytake = item.Quantity > requiredQty ? requiredQty : item.Quantity;
                                    requiredQty -= qtytake;

                                    item.Quantity -= qtytake;
                                    item.ReservedQuantity += qtytake;
                                    item.Updatedate = DateTime.Now;
                                    item.UpdatedBy = userid;
                                    wmsDB.SubmitChanges();

                                    #region Deduct inventory product transaction with its log
                                    var prodtransDeduct = new WMS_ProductTransaction();
                                    prodtransDeduct.FromLocation = item.LocationID;
                                    prodtransDeduct.IsStockTake = 0;
                                    prodtransDeduct.LMID = item.LMID;
                                    prodtransDeduct.OrderHeaderID = eOrderHeaderID;
                                    prodtransDeduct.OrderLineID = eOrderLineID;
                                    prodtransDeduct.Quantity = -1 * qtytake;
                                    prodtransDeduct.TransactionDate = DateTime.Now;
                                    prodtransDeduct.TransactionNo = seq.SqnceNo;
                                    prodtransDeduct.TransTypeID = Convert.ToInt32(TransactionType.Stock_Reserve);
                                    prodtransDeduct.UpdatedBy = userid;
                                    prodtransDeduct.UpdatedDate = DateTime.Now;
                                    prodtransDeduct.WarehouseSupplimentID = whsuppid;
                                    wmsDB.WMS_ProductTransactions.InsertOnSubmit(prodtransDeduct);
                                    wmsDB.SubmitChanges();

                                    var changelogDeduct = new WMS_ChangeLog();
                                    changelogDeduct.LogDate = DateTime.Now;
                                    changelogDeduct.ModuleID = Convert.ToInt32(Modules.New_Shipments);
                                    changelogDeduct.Action = "Add";
                                    changelogDeduct.Description = String.Format("Product Transaction#{0} has been Added.", prodtransDeduct.TransactionID);
                                    changelogDeduct.Submodule = "Product Transaction";
                                    changelogDeduct.UserID = userid;
                                    wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelogDeduct);
                                    wmsDB.SubmitChanges();
                                    #endregion

                                    #region Add inventory product transaction with its log
                                    var prodtransAdd = new WMS_ProductTransaction();
                                    prodtransAdd.FromLocation = item.LocationID;
                                    prodtransAdd.IsStockTake = 0;
                                    prodtransAdd.LMID = item.LMID;
                                    prodtransAdd.OrderHeaderID = eOrderHeaderID;
                                    prodtransAdd.OrderLineID = eOrderLineID;
                                    prodtransAdd.Quantity = qtytake;
                                    prodtransAdd.TransactionDate = DateTime.Now;
                                    prodtransAdd.TransactionNo = seq.SqnceNo;
                                    prodtransAdd.TransTypeID = Convert.ToInt32(TransactionType.Stock_Reserve);
                                    prodtransAdd.UpdatedBy = userid;
                                    prodtransAdd.UpdatedDate = DateTime.Now;
                                    prodtransAdd.WarehouseSupplimentID = whsuppid;
                                    wmsDB.WMS_ProductTransactions.InsertOnSubmit(prodtransAdd);
                                    wmsDB.SubmitChanges();

                                    var changelogAdd = new WMS_ChangeLog();
                                    changelogAdd.LogDate = DateTime.Now;
                                    changelogAdd.ModuleID = Convert.ToInt32(Modules.New_Shipments);
                                    changelogAdd.Action = "Add";
                                    changelogAdd.Description = String.Format("Product Transaction#{0} has been Added.", prodtransDeduct.TransactionID);
                                    changelogAdd.Submodule = "Product Transaction";
                                    changelogAdd.UserID = userid;
                                    wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelogAdd);
                                    wmsDB.SubmitChanges();
                                    #endregion

                                    if (string.IsNullOrEmpty(lmidDescription))
                                        lmidDescription = item.LMID + "#" + qtytake;
                                    else
                                        lmidDescription += "$" + item.LMID + "#" + qtytake;

                                    #region 5. insert change log
                                    var changelog = new WMS_ChangeLog();
                                    changelog.LogDate = DateTime.Now;
                                    changelog.ModuleID = Convert.ToInt32(Modules.New_Shipments);
                                    changelog.Action = "Update";
                                    changelog.Description = String.Format("LMID# " + item.LMID + " with Qty# {0} And reserved Qty# {1} has been updated.", -qtytake, qtytake);
                                    changelog.Submodule = "Inventory";
                                    changelog.UserID = userid;
                                    wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelog);
                                    wmsDB.SubmitChanges();
                                    #endregion

                                    var pInventory = pInventoryList.Where(t => t.LMID == item.LMID).FirstOrDefault();
                                    if (pInventory == null)
                                    {
                                        var tempInv = new PrintInventoryList();
                                        tempInv.LMID = item.LMID;
                                        tempInv.Quantity = item.Quantity - qtytake;
                                        tempInv.UpdatedBy = qtytake;
                                        tempInv.ReservedQuantity += qtytake;
                                        pInventoryList.Add(tempInv);
                                    }
                                    else
                                    {
                                        pInventory.Quantity -= qtytake;
                                        pInventory.UpdatedBy += qtytake;
                                        pInventory.ReservedQuantity += qtytake;
                                    }
                                }

                            }

                            //4. update orderline
                            if (string.IsNullOrEmpty(lmidDescription))
                            {
                                errorMessage = "Invalid outgoing shipment transaction. Please try again";
                                return errorMessage;
                            }

                            if (requiredQty > 0)
                            {
                                errorMessage = string.Format("Invaild Outgoing transaction. Insufficient Quantity for Product: {0}", prodsupp.ProductID);
                                return errorMessage;
                            }

                            var eOrderLine = (from item in wmsDB.WMS_OrderLines where item.OrderLineID == eOrderLineID select item).First();
                            eOrderLine.Description = lmidDescription;
                            wmsDB.SubmitChanges();
                        }
                        else
                        {
                            errorMessage = string.Format("Invaild Outgoing transaction. manual picking data unable to load. {0}", prodsupp.ProductSupplimentID);
                            return errorMessage;
                        }
                        #endregion
                    }
                    else
                    {
                        #region deduct inventory by normal pickup

                        var excludeLMID = wmsDB.WMS_CustomKitFGTrans.Where(t => t.StatusID == 4).Select(t => t.LMID).ToList();

                        var inventories = (from item in wmsDB.WMS_Inventories
                                           join item2 in wmsDB.WMS_StockTypes on item.StockTypeID equals item2.StockTypeId
                                           where item.Status == "StockIn"
                                           && item2.IsAllowPicking.Value
                                           && item.ProductSupplimentID == prodsupp.ProductSupplimentID
                                           && item.WarehouseSupplimentID == whsuppid
                                           && !excludeLMID.Contains(item.LMID)
                                           orderby item.PutawayDate
                                           select item);

                        #region 3. update inventory && insert product transaction

                        if (inventories.Count() == 0)
                        {
                            errorMessage = string.Format("Invaild Outgoing transaction. Insufficient Quantity for Product: {0}", prodsupp.ProductID);
                            return errorMessage;
                        }

                        if (inventories.Sum(t => t.Quantity) < shipdetail.Quantity)
                        {
                            errorMessage = string.Format("Invaild Outgoing transaction. Insufficient Quantity for Product: {0}", prodsupp.ProductID);
                            return errorMessage;
                        }

                        foreach (var item in inventories)
                        {
                            if (item.Quantity == 0)
                                continue;

                            if (requiredQty == 0)
                                break;

                            var qtytake = item.Quantity > requiredQty ? requiredQty : item.Quantity;
                            requiredQty -= qtytake;

                            item.Quantity -= qtytake;
                            item.ReservedQuantity += qtytake;
                            item.Updatedate = DateTime.Now;
                            item.UpdatedBy = userid;
                            wmsDB.SubmitChanges();

                            #region Deduct inventory product transaction with its log
                            var prodtransDeduct = new WMS_ProductTransaction();
                            prodtransDeduct.FromLocation = item.LocationID;
                            prodtransDeduct.IsStockTake = 0;
                            prodtransDeduct.LMID = item.LMID;
                            prodtransDeduct.OrderHeaderID = eOrderHeaderID;
                            prodtransDeduct.OrderLineID = eOrderLineID;
                            prodtransDeduct.Quantity = -1 * qtytake;
                            prodtransDeduct.TransactionDate = DateTime.Now;
                            prodtransDeduct.TransactionNo = seq.SqnceNo;
                            prodtransDeduct.TransTypeID = Convert.ToInt32(TransactionType.Stock_Reserve);
                            prodtransDeduct.UpdatedBy = userid;
                            prodtransDeduct.UpdatedDate = DateTime.Now;
                            prodtransDeduct.WarehouseSupplimentID = whsuppid;
                            wmsDB.WMS_ProductTransactions.InsertOnSubmit(prodtransDeduct);
                            wmsDB.SubmitChanges();

                            var changelogDeduct = new WMS_ChangeLog();
                            changelogDeduct.LogDate = DateTime.Now;
                            changelogDeduct.ModuleID = Convert.ToInt32(Modules.New_Shipments);
                            changelogDeduct.Action = "Add";
                            changelogDeduct.Description = String.Format("Product Transaction#{0} has been Added.", prodtransDeduct.TransactionID);
                            changelogDeduct.Submodule = "Product Transaction";
                            changelogDeduct.UserID = userid;
                            wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelogDeduct);
                            wmsDB.SubmitChanges();
                            #endregion

                            #region Add inventory product transaction with its log
                            var prodtransAdd = new WMS_ProductTransaction();
                            prodtransAdd.FromLocation = item.LocationID;
                            prodtransAdd.IsStockTake = 0;
                            prodtransAdd.LMID = item.LMID;
                            prodtransAdd.OrderHeaderID = eOrderHeaderID;
                            prodtransAdd.OrderLineID = eOrderLineID;
                            prodtransAdd.Quantity = qtytake;
                            prodtransAdd.TransactionNo = seq.SqnceNo;
                            prodtransAdd.TransactionDate = DateTime.Now;
                            prodtransAdd.TransTypeID = Convert.ToInt32(TransactionType.Stock_Reserve);
                            prodtransAdd.UpdatedBy = userid;
                            prodtransAdd.UpdatedDate = DateTime.Now;
                            prodtransAdd.WarehouseSupplimentID = whsuppid;
                            wmsDB.WMS_ProductTransactions.InsertOnSubmit(prodtransAdd);
                            wmsDB.SubmitChanges();

                            var changelogAdd = new WMS_ChangeLog();
                            changelogAdd.LogDate = DateTime.Now;
                            changelogAdd.ModuleID = Convert.ToInt32(Modules.New_Shipments);
                            changelogAdd.Action = "Add";
                            changelogAdd.Description = String.Format("Product Transaction#{0} has been Added.", prodtransDeduct.TransactionID);
                            changelogAdd.Submodule = "Product Transaction";
                            changelogAdd.UserID = userid;
                            wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelogAdd);
                            wmsDB.SubmitChanges();
                            #endregion

                            if (string.IsNullOrEmpty(lmidDescription))
                                lmidDescription = item.LMID + "#" + qtytake;
                            else
                                lmidDescription += "$" + item.LMID + "#" + qtytake;

                            #region 5. insert change log
                            var changelog = new WMS_ChangeLog();
                            changelog.LogDate = DateTime.Now;
                            changelog.ModuleID = Convert.ToInt32(Modules.New_Shipments);
                            changelog.Action = "Update";
                            changelog.Description = String.Format("LMID# " + item.LMID + " with Qty# {0} And reserved Qty# {1} has been updated.", -qtytake, qtytake);
                            changelog.Submodule = "Inventory";
                            changelog.UserID = userid;
                            wmsDB.WMS_ChangeLogs.InsertOnSubmit(changelog);
                            wmsDB.SubmitChanges();
                            #endregion

                            var pInventory = pInventoryList.Where(t => t.LMID == item.LMID).FirstOrDefault();
                            if (pInventory == null)
                            {
                                var tempInv = new PrintInventoryList();
                                tempInv.LMID = item.LMID;
                                tempInv.Quantity = item.Quantity - qtytake;
                                tempInv.UpdatedBy = qtytake;
                                tempInv.ReservedQuantity += qtytake;
                                pInventoryList.Add(tempInv);
                            }
                            else
                            {
                                pInventory.Quantity -= qtytake;
                                pInventory.UpdatedBy += qtytake;
                                pInventory.ReservedQuantity += qtytake;
                            }
                        }

                        //4. update orderline
                        if (string.IsNullOrEmpty(lmidDescription))
                        {
                            errorMessage = "Invalid outgoing shipment transaction. Please try again";
                            return errorMessage;
                        }

                        var eOrderLine = (from item in wmsDB.WMS_OrderLines where item.OrderLineID == eOrderLineID select item).First();
                        eOrderLine.Description = lmidDescription;
                        wmsDB.SubmitChanges();

                        #endregion

                        #endregion
                    }
                }

                // Call SAP WebService
                dsGI.Tables.Add(dtGI);
                SOMSService.SOMSService SOMSService_SOMSService = new SOMSService.SOMSService();

                var dsReturn = SOMSService_SOMSService.wsProcessGI(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGI, userid);
                //if (dsReturn.Tables.Count > 0 && dsReturn.Tables[0].Columns.Contains("ErrorCode"))
                //{
                //    errorMessage = "Invalid outgoing shipment transaction. Please try again";
                //    return errorMessage;
                //}

                wmsDB.Transaction.Commit();
            }
            catch (System.Data.Linq.ChangeConflictException ex) 
            {
                wmsDB.Transaction.Rollback();
                errorMessage = "Shipment(s) have been updated for this record by another user.";
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", String.Format("Outgoing->New Shipment->Picking fail. {0}. {1}", ex.Message, errorMessage), userid, ex.StackTrace);
                return errorMessage;
            }
            catch (Exception ex)
            {
                wmsDB.Transaction.Rollback();
                //throw ex;
                errorMessage = ex.Message;
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", String.Format("Outgoing->New Shipment->Picking fail. {0}", ex.Message), userid, ex.StackTrace);
                return errorMessage;
            }
            finally
            {
                wmsDB.Connection.Close();
            }

            return string.Empty;
        }

        #endregion

        #region Custom Function 19 - Return Shipment

        [Serializable]
        public class ReturnShipment
        {
            public string QNDBOrderNo { get; set; }
            public long WarehouseSupplimentID { get; set; }
            public decimal ShipNo { get; set; }
            public long ProductSupplimentID { get; set; }
            public int Quantity { get; set; }
            public string Remarks { get; set; }
            public string StorageType { get; set; }
            public int StockType { get; set; }
            public int SubStockType { get; set; }
            public DateTime? ExpiryDate { get; set; }
            public string BatchNo { get; set; }
            public string LotNo { get; set; }
            public string CustomDescription { get; set; }
            public string AWB { get; set; }
            public long LocationID { get; set; }
        }

        /// <summary>
        /// Web service for getting stockist pickup
        /// </summary>
        /// <param name="whid">warehouseid</param>
        /// <param name="userid">userid</param>
        /// <param name="irid">irid</param>
        /// <param name="searchtype">search type</param>
        /// <param name="searchDetail">search detail</param>
        /// <returns></returns>
        [WebMethod]
        public DataSet wsGetReturnShipment(int userid, string irid, int whid, decimal shipno, string prodcode)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    sqlDB.Open();

                    var sqlStatement = new SqlCommand("Set ARITHABORT ON", sqlDB);
                    sqlStatement.CommandType = CommandType.Text;
                    sqlStatement.ExecuteNonQuery();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    //query.CommandText = "WMS_RepOffPickUpSelect";
                    query.CommandText = "WMS_GetReturnShipment";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@TCO", irid);
                    query.Parameters.AddWithValue("@WarehouseID", whid);
                    query.Parameters.AddWithValue("@ShipNo", shipno);
                    query.Parameters.AddWithValue("@ProdCode", prodcode);
                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetReturnShipment: " + ex.Message, userid, ex.StackTrace);
                var ds = new DataSet();
                var dt = new DataTable();
                dt.Columns.Add("ErrorMsg", typeof(string));
                dt.Rows.Add("Invalid data provided. Please correct the excel file and try again");
                ds.Tables.Add(dt);
                return ds;
            }
        }

        /// <summary>
        /// Web service for getting stockist pickup
        /// </summary>
        /// <param name="whid">warehouseid</param>
        /// <param name="userid">userid</param>
        /// <param name="irid">irid</param>
        /// <param name="searchtype">search type</param>
        /// <param name="searchDetail">search detail</param>
        /// <returns></returns>
        [WebMethod]
        public DataSet wsGetRepOfficeReturnShipment(int userid, string irid, string rsidno, int whid, int searchType)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    sqlDB.Open();
                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandText = "WMS_GetRepOfficeRetunShipment";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@TCO", irid);
                    query.Parameters.AddWithValue("@OISNo", rsidno);
                    query.Parameters.AddWithValue("@WarehouseID", whid);
                    query.Parameters.AddWithValue("@SearchType", searchType);
                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetRepOfficeAmend: " + ex.Message, userid, ex.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// Process normla shipment (Normal SO) return shipment
        /// </summary>
        /// <param name="userid">userid</param>
        /// <param name="returnShipments">a object list contains return shipment information</param>
        /// <returns>return a message of successful or failure during the process</returns>
        [WebMethod]
        public string wsProcessReturnShipment(int userid, List<ReturnShipment> returnShipments)
        {
            var wmsDB = new WMSDatabaseDataContext();
            var inventoryDB = new InventoryDatabaseDataContext();

            wmsDB.Connection.Open();
            wmsDB.Transaction = wmsDB.Connection.BeginTransaction();

            inventoryDB.Connection.Open();
            inventoryDB.Transaction = inventoryDB.Connection.BeginTransaction();

            try
            {
                #region DataSet for soms web service call

                DataSet dsGIReturn = new DataSet();
                DataTable dtGIReturn = new DataTable();
                dtGIReturn.Columns.Add("OrderLineID", typeof(Int64));
                dtGIReturn.Columns.Add("ReturnSalesOrderNo", typeof(string));
                dtGIReturn.Columns.Add("SalesOrderMaterialNo", typeof(string));
                dtGIReturn.Columns.Add("MaterialCode", typeof(Int64));
                dtGIReturn.Columns.Add("Quantity", typeof(decimal));
                dtGIReturn.Columns.Add("StorageLoc", typeof(string));
                dtGIReturn.Columns.Add("SOMSShipmentNo", typeof(string));
                dtGIReturn.Columns.Add("AWBNo", typeof(string));
                dtGIReturn.Columns.Add("UnitOfMesurement", typeof(string));

                DataSet dsSOReturn = new DataSet();
                DataTable dtSOReturn = new DataTable();
                dtSOReturn.Columns.Add("ShipNo", typeof(decimal));
                dtSOReturn.Columns.Add("Prodcode", typeof(decimal));
                dtSOReturn.Columns.Add("Quantity", typeof(decimal));
                dtSOReturn.Columns.Add("Remark", typeof(decimal));

                #endregion

                foreach (var returnShipment in returnShipments)
                {
                    var shipheader = (from item in inventoryDB.ShipHeaders
                                      where item.ShipNo == returnShipment.ShipNo
                                      select item).First();

                    var shipdetail = (from item in inventoryDB.ShipDetails
                                      where item.ShipNo == returnShipment.ShipNo
                                      select item).First();

                    var orderlines = (from orderline in wmsDB.WMS_OrderLines
                                      where orderline.ShipNo == returnShipment.ShipNo &&
                                          orderline.Status != "Cancelled" & orderline.Status != "Reverted"
                                      select orderline).ToList();

                    long? eOrderHeaderID = null;
                    long? eOrderLineID = null;

                    var prodsupp = ProductSuppliment.GetProductSupplimentByCode(shipdetail.ProdCode);
                    var whsupp = WarehouseSuppliment.GetWarehouseSupplimentByID(returnShipment.WarehouseSupplimentID);
                    var oldwhsupp = WarehouseSuppliment.GetWarehouseSupplimentsWarehouseID(shipheader.WarehouseID).First();
                    var saploc = WarehouseSuppliment.GetSAPLocation(returnShipment.WarehouseSupplimentID);
                    var oldsaploc = WarehouseSuppliment.GetSAPLocation(oldwhsupp.WarehouseSupplID);
                    var user = BLL.WMS.User.GetUserByID(userid);

                    #region 1. perpare data to insert into inventory
                    var nInventory = new WMS_Inventory();
                    nInventory.AuditID = null;
                    nInventory.BatchNo = returnShipment.BatchNo;
                    nInventory.ExpiryDate = returnShipment.ExpiryDate;
                    nInventory.LMID = Globals.GetUniqueKey();
                    nInventory.LocationID = returnShipment.LocationID;
                    nInventory.LotNo = returnShipment.LotNo;
                    nInventory.OrderlineID = null;
                    nInventory.ProductSupplimentID = returnShipment.ProductSupplimentID;
                    nInventory.PutawayDate = DateTime.Now;
                    nInventory.Quantity = 0;
                    nInventory.ReservedQuantity = returnShipment.Quantity;
                    nInventory.Status = Enum.GetName(typeof(InventoryStatus), InventoryStatus.Received_QCZone);
                    nInventory.StockTypeID = returnShipment.StockType;
                    nInventory.SubStockTypeID = null;
                    nInventory.UOM = prodsupp.StorageUOM;
                    nInventory.Updatedate = DateTime.Now;
                    nInventory.UpdatedBy = userid;
                    nInventory.WarehouseSupplimentID = whsupp.WarehouseSupplID;
                    #endregion

                    #region 2. handle record for return
                    if (orderlines.Count == 0)
                    {
                        var seq = (from item in wmsDB.WMS_Sequencenos where item.TransTypeID == 5 select item).First();
                        seq.SqnceNo += 1;
                        seq.UpdateDate = DateTime.Now;
                        wmsDB.SubmitChanges();

                        #region add a new orderheader /orderline for returned data

                        #region New OrderHeader
                        var rOrderHeader = new WMS_OrderHeader();
                        rOrderHeader.CountryCode = null;
                        rOrderHeader.CourierID = null;
                        rOrderHeader.CustomerReference = shipheader.TCO;
                        rOrderHeader.DocumentReference = null;
                        rOrderHeader.ExternalReference = null;
                        rOrderHeader.ForwardOrderRef = null;
                        rOrderHeader.IsBOM = false;
                        rOrderHeader.ISMCounter = null;
                        rOrderHeader.OrderDate = shipheader.OrderDate;
                        rOrderHeader.OrderNo = seq.SqnceNo.ToString();
                        rOrderHeader.OrderTypeID = Convert.ToInt32(QI.OrderType.SO);
                        rOrderHeader.OrderWeek = shipheader.Week.HasValue ? Convert.ToInt16(shipheader.Week) : (short?)null;
                        rOrderHeader.OrderYear = shipheader.Year.HasValue ? Convert.ToInt16(shipheader.Year) : (short?)null;
                        rOrderHeader.ParentID = null;
                        rOrderHeader.PODocType = "";
                        rOrderHeader.PONo = null;
                        rOrderHeader.QNDBOrderNo = returnShipment.QNDBOrderNo;
                        rOrderHeader.Remarks = "";
                        rOrderHeader.ShipmentDate = shipheader.SCSDate;
                        rOrderHeader.Status = Convert.ToByte(QI.OrderStatus.Returned);
                        rOrderHeader.SubOrderType = Convert.ToInt32(QI.OrderType.SO);
                        rOrderHeader.ToWarehouseID = null;
                        rOrderHeader.UpatedDate = DateTime.Now;
                        rOrderHeader.UpdatedBy = userid;
                        rOrderHeader.WarehouseSupplimentID = returnShipment.WarehouseSupplimentID;
                        wmsDB.WMS_OrderHeaders.InsertOnSubmit(rOrderHeader);
                        wmsDB.SubmitChanges();

                        eOrderHeaderID = rOrderHeader.OrderHeaderID;
                        #endregion

                        #region New OrderLine
                        var rOrderLine = new WMS_OrderLine();
                        rOrderLine.AccCategory = null;
                        rOrderLine.BatchNo = "";
                        rOrderLine.Description = "";
                        rOrderLine.IsChgProd = 0;
                        rOrderLine.isDelete = null;
                        rOrderLine.ItemCat = null;
                        rOrderLine.ItemNoOfPO = null;
                        rOrderLine.LineInfo = null;
                        rOrderLine.LMID = null;
                        rOrderLine.LMID1 = nInventory.LMID;
                        rOrderLine.LotNo = "";
                        rOrderLine.OrderHeaderID = rOrderHeader.OrderHeaderID;
                        rOrderLine.ParentID = null;
                        rOrderLine.PONo = null;
                        rOrderLine.ProductSupplimentID = returnShipment.ProductSupplimentID;
                        rOrderLine.PutAwayQuantity = 0;
                        rOrderLine.QCQty = 0;
                        rOrderLine.Quantity = returnShipment.Quantity;
                        rOrderLine.Remarks = null;
                        rOrderLine.SerialNum = null;
                        rOrderLine.ShipNo = returnShipment.ShipNo;
                        rOrderLine.Status = Enum.GetName(typeof(OrderStatus), OrderStatus.Returned);
                        rOrderLine.StorageLoc = saploc;
                        rOrderLine.SubProductSupplimentID = returnShipment.ProductSupplimentID;
                        rOrderLine.SubQuantity = returnShipment.Quantity;
                        rOrderLine.SUOM = prodsupp.StorageUOM;
                        rOrderLine.UpdatedBy = userid;
                        rOrderLine.UpdatedDate = DateTime.Now;
                        wmsDB.WMS_OrderLines.InsertOnSubmit(rOrderLine);
                        wmsDB.SubmitChanges();
                        eOrderLineID = rOrderLine.OrderLineID;
                        #endregion

                        #endregion
                    }
                    else
                    {
                        #region update data
                        foreach (var orderline in orderlines)
                        {
                            eOrderHeaderID = orderline.OrderHeaderID;
                            eOrderLineID = orderline.OrderLineID;

                            //1. update orderheader / orderline from delivered to returned
                            var oHeader = (from item in wmsDB.WMS_OrderHeaders where item.OrderHeaderID == orderline.OrderHeaderID select item).First();
                            oHeader.WarehouseSupplimentID = whsupp.WarehouseSupplID;
                            oHeader.Status = Convert.ToByte(OrderStatus.Returned);
                            oHeader.ForwardOrderRef = returnShipment.AWB;
                            oHeader.UpatedDate = DateTime.Now;
                            oHeader.UpdatedBy = userid;
                            wmsDB.SubmitChanges();

                            var oLine = (from item in wmsDB.WMS_OrderLines where item.OrderLineID == orderline.OrderLineID select item).First();
                            oLine.Status = "Returned";
                            oLine.StorageLoc = saploc;
                            oLine.LMID1 = nInventory.LMID;
                            oLine.UpdatedDate = DateTime.Now;
                            oLine.UpdatedBy = userid;
                            wmsDB.SubmitChanges();
                        }
                        #endregion
                    }
                    #endregion

                    var eOrderHeader = new OrderHeader();
                    var eOrderLine = new OrderLine();

                    if (eOrderHeaderID.HasValue)
                        eOrderHeader = OrderHeader.GetOrderHeaderByID(eOrderHeaderID.Value);

                    if (eOrderLineID.HasValue)
                        eOrderLine = OrderLine.GetOrderLineByID(eOrderLineID.Value);

                    #region 3. add a new orderheader /orderline for putaway data

                    var seqReturn = (from item in wmsDB.WMS_Sequencenos where item.TransTypeID == 7 select item).First();
                    seqReturn.SqnceNo += 1;
                    seqReturn.UpdateDate = DateTime.Now;
                    wmsDB.SubmitChanges();

                    #region New OrderHeader
                    var nOrderHeader = new WMS_OrderHeader();
                    nOrderHeader.CountryCode = null;
                    nOrderHeader.CourierID = "0";
                    if (eOrderHeaderID.HasValue)
                        nOrderHeader.CustomerReference = eOrderHeader.CustomerReference;
                    nOrderHeader.DocumentReference = null;
                    nOrderHeader.ExternalReference = null;
                    nOrderHeader.ForwardOrderRef = null;
                    nOrderHeader.IsBOM = false;
                    nOrderHeader.ISMCounter = null;
                    nOrderHeader.OrderDate = DateTime.Now;
                    nOrderHeader.OrderNo = seqReturn.SqnceNo.ToString();
                    nOrderHeader.OrderTypeID = Convert.ToInt32(QI.OrderType.PO);
                    nOrderHeader.OrderWeek = null;
                    nOrderHeader.OrderYear = null;
                    if (eOrderHeaderID.HasValue)
                        nOrderHeader.ParentID = eOrderHeaderID.Value;
                    nOrderHeader.PODocType = "";
                    nOrderHeader.PONo = null;
                    nOrderHeader.QNDBOrderNo = returnShipment.QNDBOrderNo;
                    nOrderHeader.Remarks = "";
                    nOrderHeader.ShipmentDate = null;
                    nOrderHeader.Status = Convert.ToByte(QI.OrderStatus.Received);
                    nOrderHeader.SubOrderType = Convert.ToInt32(QI.OrderType.ReturnShipment); ;
                    nOrderHeader.ToWarehouseID = null;
                    nOrderHeader.UpatedDate = DateTime.Now;
                    nOrderHeader.UpdatedBy = userid;
                    nOrderHeader.WarehouseSupplimentID = returnShipment.WarehouseSupplimentID;
                    wmsDB.WMS_OrderHeaders.InsertOnSubmit(nOrderHeader);
                    wmsDB.SubmitChanges();
                    #endregion

                    #region New OrderLine
                    var nOrderLine = new WMS_OrderLine();
                    nOrderLine.AccCategory = null;
                    nOrderLine.BatchNo = "";
                    nOrderLine.Description = "";
                    nOrderLine.IsChgProd = 0;
                    nOrderLine.isDelete = null;
                    nOrderLine.ItemCat = null;
                    if (eOrderLineID.HasValue)
                        nOrderLine.ItemNoOfPO = eOrderLine.ItemNoOfPO;
                    nOrderLine.LineInfo = "";
                    nOrderLine.LMID = null;
                    nOrderLine.LMID1 = nInventory.LMID;
                    nOrderLine.LotNo = "";
                    nOrderLine.OrderHeaderID = nOrderHeader.OrderHeaderID;
                    //nOrderLine.OrderLineID = "";
                    if (eOrderLineID.HasValue)
                        nOrderLine.ParentID = eOrderLineID.Value;
                    nOrderLine.PONo = null;
                    if (eOrderLineID.HasValue)
                        nOrderLine.ProductSupplimentID = eOrderLine.ProductSupplimentID;
                    nOrderLine.PutAwayQuantity = 0;
                    nOrderLine.QCQty = 0;
                    if (eOrderLineID.HasValue)
                        nOrderLine.Quantity = eOrderLine.Quantity;
                    nOrderLine.Remarks = returnShipment.Remarks;
                    nOrderLine.SerialNum = null;
                    nOrderLine.ShipNo = returnShipment.ShipNo;
                    nOrderLine.Status = Enum.GetName(typeof(OrderStatus), OrderStatus.Received);
                    nOrderLine.StorageLoc = saploc;
                    nOrderLine.SubProductSupplimentID = returnShipment.ProductSupplimentID;
                    nOrderLine.SubQuantity = returnShipment.Quantity;
                    nOrderLine.SUOM = prodsupp.StorageUOM;
                    nOrderLine.UpdatedBy = userid;
                    nOrderLine.UpdatedDate = DateTime.Now;
                    wmsDB.WMS_OrderLines.InsertOnSubmit(nOrderLine);
                    wmsDB.SubmitChanges();
                    #endregion

                    #endregion

                    #region 4. add inventory (putawayed)
                    nInventory.OrderlineID = nOrderLine.OrderLineID;
                    wmsDB.WMS_Inventories.InsertOnSubmit(nInventory);
                    wmsDB.SubmitChanges();
                    #endregion

                    #region 5. add trans prod (putawayed)
                    var nProdTrans = new WMS_ProductTransaction();
                    nProdTrans.FromLocation = null;
                    nProdTrans.IsStockTake = 0;
                    nProdTrans.LMID = nInventory.LMID;
                    nProdTrans.OrderHeaderID = nOrderLine.OrderHeaderID;
                    nProdTrans.OrderLineID = nOrderLine.OrderLineID;
                    nProdTrans.Quantity = nOrderLine.SubQuantity;
                    nProdTrans.Remark = string.Empty;
                    nProdTrans.ToLocation = null;
                    nProdTrans.TransactionDate = DateTime.Now;
                    nProdTrans.TransactionNo = null;
                    nProdTrans.TransTypeID = Convert.ToInt32(QI.TransactionType.Stock_Returned);
                    nProdTrans.UpdatedBy = userid;
                    nProdTrans.UpdatedDate = DateTime.Now;
                    nProdTrans.WarehouseSupplimentID = returnShipment.WarehouseSupplimentID;
                    wmsDB.WMS_ProductTransactions.InsertOnSubmit(nProdTrans);
                    wmsDB.SubmitChanges();
                    #endregion

                    #region 6. update Shipment Header

                    shipheader.WarehouseID = whsupp.WarehouseID.Value;
                    inventoryDB.SubmitChanges();
                    inventoryDB.Transaction.Commit();

                    #endregion

                    var wmsws = new WMSMWebService();
                    var remarks = returnShipment.Remarks + " " + string.Format("{0} under {1} and returned to {2}", returnShipment.ShipNo, oldwhsupp.DefaultLookUpText, whsupp.DefaultLookUpText);
                    var wsResult = wmsws.wsShipReturn(ConfigurationManager.AppSettings["ISMPass"].ToString(), returnShipment.ShipNo, prodsupp.ProductID, remarks,
                        whsupp.WarehouseID.Value, user.UserName);

                    if (wsResult != 0)
                    {
                        wmsDB.Transaction.Rollback();
                        WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", string.Format("Shipno: {0} returns {1} from wms web service", returnShipment.ShipNo, wsResult),
                            userid, "ShipmentReturn");
                        return string.Format("Shipno: {0} returns {1} from wms web service", returnShipment.ShipNo, wsResult);
                    }

                    DataRow dr = dtGIReturn.NewRow();
                    dr["OrderLineID"] = eOrderLine.OrderLineID;
                    dr["ReturnSalesOrderNo"] = eOrderHeader.QNDBOrderNo;
                    dr["SalesOrderMaterialNo"] = "1";
                    dr["MaterialCode"] = Convert.ToInt64(prodsupp.ProductID);
                    dr["Quantity"] = returnShipment.Quantity;
                    dr["StorageLoc"] = saploc;
                    dr["SOMSShipmentNo"] = returnShipment.ShipNo;
                    dr["AWBNo"] = returnShipment.AWB;
                    dr["UnitOfMesurement"] = "";
                    dtGIReturn.Rows.Add(dr);
                }

                dsGIReturn.Tables.Add(dtGIReturn);

                var somsws = new SOMSService.SOMSService();
                var result = somsws.wsProcessGIReturnFromCust(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGIReturn, userid);

                wmsDB.Transaction.Commit();
            }
            catch (Exception ex)
            {
                wmsDB.Transaction.Rollback();
                throw ex;
            }
            finally
            {
                wmsDB.Connection.Close();
                inventoryDB.Connection.Close();
            }

            return string.Empty;
        }


        /// <summary>
        /// Process bulk shipment (Normal SO) return shipment for bulk shipno, Since existing api
        /// has issue with multiple shipno.
        /// </summary>
        /// <param name="userid">userid</param>
        /// <param name="returnShipments">a object list contains return shipment information</param>
        /// <returns>return a message of successful or failure during the process</returns>
        [WebMethod]
        public string wsProcessReturnShipmentBulk(int userid, List<ReturnShipment> returnShipments)
        {
            var wmsDB = new WMSDatabaseDataContext();
            var inventoryDB = new InventoryDatabaseDataContext();

            wmsDB.Connection.Open();
            wmsDB.Transaction = wmsDB.Connection.BeginTransaction();

            inventoryDB.Connection.Open();
            inventoryDB.Transaction = inventoryDB.Connection.BeginTransaction();

            try
            {
                #region DataSet for soms web service call

                DataSet dsGIReturn = new DataSet();
                DataTable dtGIReturn = new DataTable();
                dtGIReturn.Columns.Add("OrderLineID", typeof(Int64));
                dtGIReturn.Columns.Add("ReturnSalesOrderNo", typeof(string));
                dtGIReturn.Columns.Add("SalesOrderMaterialNo", typeof(string));
                dtGIReturn.Columns.Add("MaterialCode", typeof(Int64));
                dtGIReturn.Columns.Add("Quantity", typeof(decimal));
                dtGIReturn.Columns.Add("StorageLoc", typeof(string));
                dtGIReturn.Columns.Add("SOMSShipmentNo", typeof(string));
                dtGIReturn.Columns.Add("AWBNo", typeof(string));
                dtGIReturn.Columns.Add("UnitOfMesurement", typeof(string));

                DataSet dsSOReturn = new DataSet();
                DataTable dtSOReturn = new DataTable();
                dtSOReturn.Columns.Add("ShipNo", typeof(decimal));
                dtSOReturn.Columns.Add("Prodcode", typeof(decimal));
                dtSOReturn.Columns.Add("Quantity", typeof(decimal));
                dtSOReturn.Columns.Add("Remark", typeof(decimal));

                #endregion

                foreach (var returnShipment in returnShipments)
                {
                    var shipheader = (from item in inventoryDB.ShipHeaders
                                      where item.ShipNo == returnShipment.ShipNo
                                      select item).First();

                    var shipdetail = (from item in inventoryDB.ShipDetails
                                      where item.ShipNo == returnShipment.ShipNo
                                      select item).First();

                    var orderlines = (from orderline in wmsDB.WMS_OrderLines
                                      where orderline.ShipNo == returnShipment.ShipNo &&
                                          orderline.Status != "Cancelled" & orderline.Status != "Reverted"
                                      select orderline).ToList();

                    long? eOrderHeaderID = null;
                    long? eOrderLineID = null;

                    var prodsupp = ProductSuppliment.GetProductSupplimentByCode(shipdetail.ProdCode);
                    var whsupp = WarehouseSuppliment.GetWarehouseSupplimentByID(returnShipment.WarehouseSupplimentID);
                    var oldwhsupp = WarehouseSuppliment.GetWarehouseSupplimentsWarehouseID(shipheader.WarehouseID).First();
                    var saploc = WarehouseSuppliment.GetSAPLocation(returnShipment.WarehouseSupplimentID);
                    var oldsaploc = WarehouseSuppliment.GetSAPLocation(oldwhsupp.WarehouseSupplID);
                    var user = BLL.WMS.User.GetUserByID(userid);

                    #region 1. perpare data to insert into inventory
                    var nInventory = new WMS_Inventory();
                    nInventory.AuditID = null;
                    nInventory.BatchNo = returnShipment.BatchNo;
                    nInventory.ExpiryDate = returnShipment.ExpiryDate;
                    nInventory.LMID = Globals.GetUniqueKey();
                    nInventory.LocationID = returnShipment.LocationID;
                    nInventory.LotNo = returnShipment.LotNo;
                    nInventory.OrderlineID = null;
                    nInventory.ProductSupplimentID = returnShipment.ProductSupplimentID;
                    nInventory.PutawayDate = DateTime.Now;
                    nInventory.Quantity = 0;
                    nInventory.ReservedQuantity = returnShipment.Quantity;
                    nInventory.Status = Enum.GetName(typeof(InventoryStatus), InventoryStatus.Received_QCZone);
                    nInventory.StockTypeID = returnShipment.StockType;
                    nInventory.SubStockTypeID = null;
                    nInventory.UOM = prodsupp.StorageUOM;
                    nInventory.Updatedate = DateTime.Now;
                    nInventory.UpdatedBy = userid;
                    nInventory.WarehouseSupplimentID = whsupp.WarehouseSupplID;
                    #endregion

                    #region 2. handle record for return
                    if (orderlines.Count == 0)
                    {
                        var seq = (from item in wmsDB.WMS_Sequencenos where item.TransTypeID == 5 select item).First();
                        seq.SqnceNo += 1;
                        seq.UpdateDate = DateTime.Now;
                        wmsDB.SubmitChanges();

                        #region add a new orderheader /orderline for returned data

                        #region New OrderHeader
                        var rOrderHeader = new WMS_OrderHeader();
                        rOrderHeader.CountryCode = null;
                        rOrderHeader.CourierID = null;
                        rOrderHeader.CustomerReference = shipheader.TCO;
                        rOrderHeader.DocumentReference = null;
                        rOrderHeader.ExternalReference = null;
                        rOrderHeader.ForwardOrderRef = null;
                        rOrderHeader.IsBOM = false;
                        rOrderHeader.ISMCounter = null;
                        rOrderHeader.OrderDate = shipheader.OrderDate;
                        rOrderHeader.OrderNo = seq.SqnceNo.ToString();
                        rOrderHeader.OrderTypeID = Convert.ToInt32(QI.OrderType.SO);
                        rOrderHeader.OrderWeek = shipheader.Week.HasValue ? Convert.ToInt16(shipheader.Week) : (short?)null;
                        rOrderHeader.OrderYear = shipheader.Year.HasValue ? Convert.ToInt16(shipheader.Year) : (short?)null;
                        rOrderHeader.ParentID = null;
                        rOrderHeader.PODocType = "";
                        rOrderHeader.PONo = null;
                        rOrderHeader.QNDBOrderNo = returnShipment.QNDBOrderNo;
                        rOrderHeader.Remarks = "";
                        rOrderHeader.ShipmentDate = shipheader.SCSDate;
                        rOrderHeader.Status = Convert.ToByte(QI.OrderStatus.Returned);
                        rOrderHeader.SubOrderType = Convert.ToInt32(QI.OrderType.SO);
                        rOrderHeader.ToWarehouseID = null;
                        rOrderHeader.UpatedDate = DateTime.Now;
                        rOrderHeader.UpdatedBy = userid;
                        rOrderHeader.WarehouseSupplimentID = returnShipment.WarehouseSupplimentID;
                        wmsDB.WMS_OrderHeaders.InsertOnSubmit(rOrderHeader);
                        wmsDB.SubmitChanges();

                        eOrderHeaderID = rOrderHeader.OrderHeaderID;
                        #endregion

                        #region New OrderLine
                        var rOrderLine = new WMS_OrderLine();
                        rOrderLine.AccCategory = null;
                        rOrderLine.BatchNo = "";
                        rOrderLine.Description = "";
                        rOrderLine.IsChgProd = 0;
                        rOrderLine.isDelete = null;
                        rOrderLine.ItemCat = null;
                        rOrderLine.ItemNoOfPO = null;
                        rOrderLine.LineInfo = null;
                        rOrderLine.LMID = null;
                        rOrderLine.LMID1 = nInventory.LMID;
                        rOrderLine.LotNo = "";
                        rOrderLine.OrderHeaderID = rOrderHeader.OrderHeaderID;
                        rOrderLine.ParentID = null;
                        rOrderLine.PONo = null;
                        rOrderLine.ProductSupplimentID = returnShipment.ProductSupplimentID;
                        rOrderLine.PutAwayQuantity = 0;
                        rOrderLine.QCQty = 0;
                        rOrderLine.Quantity = returnShipment.Quantity;
                        rOrderLine.Remarks = null;
                        rOrderLine.SerialNum = null;
                        rOrderLine.ShipNo = returnShipment.ShipNo;
                        rOrderLine.Status = Enum.GetName(typeof(OrderStatus), OrderStatus.Returned);
                        rOrderLine.StorageLoc = saploc;
                        rOrderLine.SubProductSupplimentID = returnShipment.ProductSupplimentID;
                        rOrderLine.SubQuantity = returnShipment.Quantity;
                        rOrderLine.SUOM = prodsupp.StorageUOM;
                        rOrderLine.UpdatedBy = userid;
                        rOrderLine.UpdatedDate = DateTime.Now;
                        wmsDB.WMS_OrderLines.InsertOnSubmit(rOrderLine);
                        wmsDB.SubmitChanges();
                        eOrderLineID = rOrderLine.OrderLineID;
                        #endregion

                        #endregion
                    }
                    else
                    {
                        #region update data
                        foreach (var orderline in orderlines)
                        {
                            eOrderHeaderID = orderline.OrderHeaderID;
                            eOrderLineID = orderline.OrderLineID;

                            //1. update orderheader / orderline from delivered to returned
                            var oHeader = (from item in wmsDB.WMS_OrderHeaders where item.OrderHeaderID == orderline.OrderHeaderID select item).First();
                            oHeader.WarehouseSupplimentID = whsupp.WarehouseSupplID;
                            oHeader.Status = Convert.ToByte(OrderStatus.Returned);
                            oHeader.ForwardOrderRef = returnShipment.AWB;
                            oHeader.UpatedDate = DateTime.Now;
                            oHeader.UpdatedBy = userid;
                            wmsDB.SubmitChanges();

                            var oLine = (from item in wmsDB.WMS_OrderLines where item.OrderLineID == orderline.OrderLineID select item).First();
                            oLine.Status = "Returned";
                            oLine.StorageLoc = saploc;
                            oLine.LMID1 = nInventory.LMID;
                            oLine.UpdatedDate = DateTime.Now;
                            oLine.UpdatedBy = userid;
                            wmsDB.SubmitChanges();
                        }
                        #endregion
                    }
                    #endregion

                    var eOrderHeader = new OrderHeader();
                    var eOrderLine = new OrderLine();

                    if (eOrderHeaderID.HasValue)
                        eOrderHeader = OrderHeader.GetOrderHeaderByID(eOrderHeaderID.Value);

                    if (eOrderLineID.HasValue)
                        eOrderLine = OrderLine.GetOrderLineByID(eOrderLineID.Value);

                    #region 3. add a new orderheader /orderline for putaway data

                    var seqReturn = (from item in wmsDB.WMS_Sequencenos where item.TransTypeID == 7 select item).First();
                    seqReturn.SqnceNo += 1;
                    seqReturn.UpdateDate = DateTime.Now;
                    wmsDB.SubmitChanges();

                    #region New OrderHeader
                    var nOrderHeader = new WMS_OrderHeader();
                    nOrderHeader.CountryCode = null;
                    nOrderHeader.CourierID = "0";
                    if (eOrderHeaderID.HasValue)
                        nOrderHeader.CustomerReference = eOrderHeader.CustomerReference;
                    nOrderHeader.DocumentReference = null;
                    nOrderHeader.ExternalReference = null;
                    nOrderHeader.ForwardOrderRef = null;
                    nOrderHeader.IsBOM = false;
                    nOrderHeader.ISMCounter = null;
                    nOrderHeader.OrderDate = DateTime.Now;
                    nOrderHeader.OrderNo = seqReturn.SqnceNo.ToString();
                    nOrderHeader.OrderTypeID = Convert.ToInt32(QI.OrderType.PO);
                    nOrderHeader.OrderWeek = null;
                    nOrderHeader.OrderYear = null;
                    if (eOrderHeaderID.HasValue)
                        nOrderHeader.ParentID = eOrderHeaderID.Value;
                    nOrderHeader.PODocType = "";
                    nOrderHeader.PONo = null;
                    nOrderHeader.QNDBOrderNo = returnShipment.QNDBOrderNo;
                    nOrderHeader.Remarks = "";
                    nOrderHeader.ShipmentDate = null;
                    nOrderHeader.Status = Convert.ToByte(QI.OrderStatus.Received);
                    nOrderHeader.SubOrderType = Convert.ToInt32(QI.OrderType.ReturnShipment); ;
                    nOrderHeader.ToWarehouseID = null;
                    nOrderHeader.UpatedDate = DateTime.Now;
                    nOrderHeader.UpdatedBy = userid;
                    nOrderHeader.WarehouseSupplimentID = returnShipment.WarehouseSupplimentID;
                    wmsDB.WMS_OrderHeaders.InsertOnSubmit(nOrderHeader);
                    wmsDB.SubmitChanges();
                    #endregion

                    #region New OrderLine
                    var nOrderLine = new WMS_OrderLine();
                    nOrderLine.AccCategory = null;
                    nOrderLine.BatchNo = "";
                    nOrderLine.Description = "";
                    nOrderLine.IsChgProd = 0;
                    nOrderLine.isDelete = null;
                    nOrderLine.ItemCat = null;
                    if (eOrderLineID.HasValue)
                        nOrderLine.ItemNoOfPO = eOrderLine.ItemNoOfPO;
                    nOrderLine.LineInfo = "";
                    nOrderLine.LMID = null;
                    nOrderLine.LMID1 = nInventory.LMID;
                    nOrderLine.LotNo = "";
                    nOrderLine.OrderHeaderID = nOrderHeader.OrderHeaderID;
                    //nOrderLine.OrderLineID = "";
                    if (eOrderLineID.HasValue)
                        nOrderLine.ParentID = eOrderLineID.Value;
                    nOrderLine.PONo = null;
                    if (eOrderLineID.HasValue)
                        nOrderLine.ProductSupplimentID = eOrderLine.ProductSupplimentID;
                    nOrderLine.PutAwayQuantity = 0;
                    nOrderLine.QCQty = 0;
                    if (eOrderLineID.HasValue)
                        nOrderLine.Quantity = eOrderLine.Quantity;
                    nOrderLine.Remarks = returnShipment.Remarks;
                    nOrderLine.SerialNum = null;
                    nOrderLine.ShipNo = returnShipment.ShipNo;
                    nOrderLine.Status = Enum.GetName(typeof(OrderStatus), OrderStatus.Received);
                    nOrderLine.StorageLoc = saploc;
                    nOrderLine.SubProductSupplimentID = returnShipment.ProductSupplimentID;
                    nOrderLine.SubQuantity = returnShipment.Quantity;
                    nOrderLine.SUOM = prodsupp.StorageUOM;
                    nOrderLine.UpdatedBy = userid;
                    nOrderLine.UpdatedDate = DateTime.Now;
                    wmsDB.WMS_OrderLines.InsertOnSubmit(nOrderLine);
                    wmsDB.SubmitChanges();
                    #endregion

                    #endregion

                    #region 4. add inventory (putawayed)
                    nInventory.OrderlineID = nOrderLine.OrderLineID;
                    wmsDB.WMS_Inventories.InsertOnSubmit(nInventory);
                    wmsDB.SubmitChanges();
                    #endregion

                    #region 5. add trans prod (putawayed)
                    var nProdTrans = new WMS_ProductTransaction();
                    nProdTrans.FromLocation = null;
                    nProdTrans.IsStockTake = 0;
                    nProdTrans.LMID = nInventory.LMID;
                    nProdTrans.OrderHeaderID = nOrderLine.OrderHeaderID;
                    nProdTrans.OrderLineID = nOrderLine.OrderLineID;
                    nProdTrans.Quantity = nOrderLine.SubQuantity;
                    nProdTrans.Remark = string.Empty;
                    nProdTrans.ToLocation = null;
                    nProdTrans.TransactionDate = DateTime.Now;
                    nProdTrans.TransactionNo = null;
                    nProdTrans.TransTypeID = Convert.ToInt32(QI.TransactionType.Stock_Returned);
                    nProdTrans.UpdatedBy = userid;
                    nProdTrans.UpdatedDate = DateTime.Now;
                    nProdTrans.WarehouseSupplimentID = returnShipment.WarehouseSupplimentID;
                    wmsDB.WMS_ProductTransactions.InsertOnSubmit(nProdTrans);
                    wmsDB.SubmitChanges();
                    #endregion

                    #region 6. update Shipment Header

                    shipheader.WarehouseID = whsupp.WarehouseID.Value;
                    inventoryDB.SubmitChanges();
                    

                    #endregion

                    var wmsws = new WMSMWebService();
                    var remarks = returnShipment.Remarks + " " + string.Format("{0} under {1} and returned to {2}", returnShipment.ShipNo, oldwhsupp.DefaultLookUpText, whsupp.DefaultLookUpText);
                    var wsResult = wmsws.wsShipReturn(ConfigurationManager.AppSettings["ISMPass"].ToString(), returnShipment.ShipNo, prodsupp.ProductID, remarks,
                        whsupp.WarehouseID.Value, user.UserName);

                    if (wsResult != 0)
                    {
                        wmsDB.Transaction.Rollback();
                        WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", string.Format("Shipno: {0} returns {1} from wms web service", returnShipment.ShipNo, wsResult),
                            userid, "ShipmentReturn");
                        return string.Format("Shipno: {0} returns {1} from wms web service", returnShipment.ShipNo, wsResult);
                    }

                    DataRow dr = dtGIReturn.NewRow();
                    dr["OrderLineID"] = eOrderLine.OrderLineID;
                    dr["ReturnSalesOrderNo"] = eOrderHeader.QNDBOrderNo;
                    dr["SalesOrderMaterialNo"] = "1";
                    dr["MaterialCode"] = Convert.ToInt64(prodsupp.ProductID);
                    dr["Quantity"] = returnShipment.Quantity;
                    dr["StorageLoc"] = saploc;
                    dr["SOMSShipmentNo"] = returnShipment.ShipNo;
                    dr["AWBNo"] = returnShipment.AWB;
                    dr["UnitOfMesurement"] = "";
                    dtGIReturn.Rows.Add(dr);
                }

                dsGIReturn.Tables.Add(dtGIReturn);

                var somsws = new SOMSService.SOMSService();
                var result = somsws.wsProcessGIReturnFromCust(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGIReturn, userid);

                wmsDB.Transaction.Commit();
                inventoryDB.Transaction.Commit();
            }
            catch (Exception ex)
            {
                wmsDB.Transaction.Rollback();
                inventoryDB.Transaction.Rollback();
                throw ex;
            }
            finally
            {
                wmsDB.Connection.Close();
                inventoryDB.Connection.Close();
            }

            return string.Empty;
        }



        /// <summary>
        /// Process normla shipment (Normal SO) return shipment
        /// </summary>
        /// <param name="userid">userid</param>
        /// <param name="returnShipments">a object list contains repoffice return shipment information</param>
        /// <returns>return a message of successful or failure during the process</returns>
        [WebMethod]
        public string wsProcessRepOfficeReturnShipment(int userid, List<ReturnShipment> returnShipments)
        {
            var wmsDB = new WMSDatabaseDataContext();
            wmsDB.Connection.Open();
            wmsDB.Transaction = wmsDB.Connection.BeginTransaction();

            try
            {
                var inventoryDB = new InventoryDatabaseDataContext();

                foreach (var returnShipment in returnShipments)
                {
                    var shipheader = (from item in inventoryDB.ShipHeaders
                                      where item.ShipNo == returnShipment.ShipNo
                                      select item).First();

                    var shipdetail = (from item in inventoryDB.ShipDetails
                                      where item.ShipNo == returnShipment.ShipNo
                                      select item).First();

                    var orderlines = (from orderline in wmsDB.WMS_OrderLines
                                      where orderline.ShipNo == returnShipment.ShipNo &&
                                          orderline.Status != "Cancelled" & orderline.Status != "Reverted"
                                      select orderline).ToList();

                    long? eOrderHeaderID = null;
                    long? eOrderLineID = null;

                    var prodsupp = ProductSuppliment.GetProductSupplimentByCode(shipdetail.ProdCode);
                    var whsupp = WarehouseSuppliment.GetWarehouseSupplimentByID(returnShipment.WarehouseSupplimentID);
                    var oldwhsupp = WarehouseSuppliment.GetWarehouseSupplimentsWarehouseID(shipheader.WarehouseID).First();
                    var saploc = WarehouseSuppliment.GetSAPLocation(returnShipment.WarehouseSupplimentID);
                    var oldsaploc = WarehouseSuppliment.GetSAPLocation(oldwhsupp.WarehouseSupplID);
                    var errorMessage = string.Empty;

                    #region 1. perpare data to insert into inventory
                    var nInventory = new WMS_Inventory();
                    nInventory.AuditID = null;
                    nInventory.LMID = Globals.GetUniqueKey();
                    nInventory.LocationID = GetLocation(prodsupp, whsupp.WarehouseSupplID, shipdetail.Quantity.Value, out errorMessage);
                    nInventory.OrderlineID = null;
                    nInventory.ProductSupplimentID = prodsupp.ProductSupplimentID;
                    nInventory.PutawayDate = DateTime.Now;
                    nInventory.Quantity = shipdetail.Quantity;
                    nInventory.ReservedQuantity = 0;
                    nInventory.Status = Enum.GetName(typeof(InventoryStatus), InventoryStatus.StockIn);
                    nInventory.StockTypeID = 6;
                    nInventory.SubStockTypeID = null;
                    nInventory.UOM = prodsupp.StorageUOM;
                    nInventory.Updatedate = DateTime.Now;
                    nInventory.UpdatedBy = userid;
                    nInventory.WarehouseSupplimentID = whsupp.WarehouseSupplID;
                    #endregion

                    #region 2. handle record for return
                    if (orderlines.Count == 0)
                    {
                        var seq = (from item in wmsDB.WMS_Sequencenos where item.TransTypeID == 5 select item).First();
                        seq.SqnceNo += 1;
                        seq.UpdateDate = DateTime.Now;
                        wmsDB.SubmitChanges();

                        #region add a new orderheader /orderline for returned data

                        #region New OrderHeader
                        var rOrderHeader = new WMS_OrderHeader();
                        rOrderHeader.CountryCode = null;
                        rOrderHeader.CourierID = null;
                        rOrderHeader.CustomerReference = shipheader.TCO;
                        rOrderHeader.DocumentReference = null;
                        rOrderHeader.ExternalReference = null;
                        rOrderHeader.ForwardOrderRef = null;
                        rOrderHeader.IsBOM = false;
                        rOrderHeader.ISMCounter = null;
                        rOrderHeader.OrderDate = shipheader.OrderDate;
                        rOrderHeader.OrderNo = seq.SqnceNo.ToString();
                        rOrderHeader.OrderTypeID = Convert.ToInt32(QI.OrderType.RepOfficeOutgoing);
                        rOrderHeader.OrderWeek = shipheader.Week.HasValue ? Convert.ToInt16(shipheader.Week) : (short?)null;
                        rOrderHeader.OrderYear = shipheader.Year.HasValue ? Convert.ToInt16(shipheader.Year) : (short?)null;
                        rOrderHeader.ParentID = null;
                        rOrderHeader.PODocType = "";
                        rOrderHeader.PONo = null;
                        rOrderHeader.QNDBOrderNo = shipheader.OrderNum;
                        rOrderHeader.Remarks = string.Empty;
                        rOrderHeader.ShipmentDate = shipheader.SCSDate;
                        rOrderHeader.Status = Convert.ToByte(QI.OrderStatus.Returned);
                        rOrderHeader.SubOrderType = Convert.ToInt32(QI.OrderType.RepOfficeOutgoing);
                        rOrderHeader.ToWarehouseID = null;
                        rOrderHeader.UpatedDate = DateTime.Now;
                        rOrderHeader.UpdatedBy = userid;
                        rOrderHeader.WarehouseSupplimentID = returnShipment.WarehouseSupplimentID;
                        wmsDB.WMS_OrderHeaders.InsertOnSubmit(rOrderHeader);
                        wmsDB.SubmitChanges();

                        eOrderHeaderID = rOrderHeader.OrderHeaderID;
                        #endregion

                        #region New OrderLine
                        var rOrderLine = new WMS_OrderLine();
                        rOrderLine.AccCategory = null;
                        rOrderLine.BatchNo = string.Empty;
                        rOrderLine.Description = string.Empty;
                        rOrderLine.IsChgProd = 0;
                        rOrderLine.isDelete = null;
                        rOrderLine.ItemCat = null;
                        rOrderLine.ItemNoOfPO = null;
                        rOrderLine.LineInfo = null;
                        rOrderLine.LMID = null;
                        rOrderLine.LMID1 = nInventory.LMID;
                        rOrderLine.LotNo = "";
                        rOrderLine.OrderHeaderID = rOrderHeader.OrderHeaderID;
                        rOrderLine.ParentID = null;
                        rOrderLine.PONo = null;
                        rOrderLine.ProductSupplimentID = prodsupp.ProductSupplimentID;
                        rOrderLine.PutAwayQuantity = 0;
                        rOrderLine.QCQty = 0;
                        rOrderLine.Quantity = shipdetail.Quantity;
                        rOrderLine.Remarks = returnShipment.Remarks;
                        rOrderLine.SerialNum = null;
                        rOrderLine.ShipNo = shipdetail.ShipNo;
                        rOrderLine.Status = Enum.GetName(typeof(OrderStatus), OrderStatus.Returned);
                        rOrderLine.StorageLoc = saploc;
                        rOrderLine.SubProductSupplimentID = prodsupp.ProductSupplimentID;
                        rOrderLine.SubQuantity = shipdetail.Quantity;
                        rOrderLine.SUOM = prodsupp.StorageUOM;
                        rOrderLine.UpdatedBy = userid;
                        rOrderLine.UpdatedDate = DateTime.Now;
                        wmsDB.WMS_OrderLines.InsertOnSubmit(rOrderLine);
                        wmsDB.SubmitChanges();
                        eOrderLineID = rOrderLine.OrderLineID;
                        #endregion

                        #region New ROPHeader
                        var ropHeader = new WMS_ROPHeader();
                        ropHeader.Country = shipheader.CountryCode;
                        ropHeader.CreateDate = DateTime.Now;
                        ropHeader.RecipientID = string.Empty;
                        ropHeader.RecipientName = string.Empty;
                        ropHeader.Remark = string.Empty;
                        ropHeader.RSIDNo = string.Empty;
                        ropHeader.TypeID = "CPU";
                        ropHeader.UserID = userid.ToString();
                        ropHeader.WarehouseID = whsupp.WarehouseID;
                        wmsDB.WMS_ROPHeaders.InsertOnSubmit(ropHeader);
                        wmsDB.SubmitChanges();
                        #endregion

                        #region New ROPDetail
                        var ropDetail = new WMS_ROPDetail();
                        ropDetail.CanNo = string.Empty;
                        ropDetail.CountryCode = shipheader.CountryCode;
                        ropDetail.CreateDate = DateTime.Now;
                        ropDetail.Description = string.Empty;
                        ropDetail.EarnType = shipheader.EarnType;
                        ropDetail.EPUDate = DateTime.Now;
                        ropDetail.IsActive = 1;
                        ropDetail.ItemNo = shipdetail.ItemNo;
                        ropDetail.Orderno = shipheader.OrderNum;
                        ropDetail.Prodcode = shipdetail.ProdCode;
                        ropDetail.RSID = ropHeader.RSID;
                        ropDetail.Shipno = shipdetail.ShipNo;
                        ropDetail.Tcext = string.Empty;
                        ropDetail.TCO = shipheader.TCO;
                        ropDetail.TCOName = string.Empty;
                        ropDetail.Week = shipheader.Week;
                        ropDetail.Year = shipheader.Year;
                        wmsDB.WMS_ROPDetails.InsertOnSubmit(ropDetail);
                        wmsDB.SubmitChanges();
                        #endregion

                        #endregion
                    }
                    else
                    {
                        #region update data
                        foreach (var orderline in orderlines)
                        {
                            eOrderHeaderID = orderline.OrderHeaderID;
                            eOrderLineID = orderline.OrderLineID;

                            //1. update orderheader / orderline from delivered to returned
                            var oHeader = (from item in wmsDB.WMS_OrderHeaders where item.OrderHeaderID == orderline.OrderHeaderID select item).First();
                            oHeader.WarehouseSupplimentID = returnShipment.WarehouseSupplimentID;
                            oHeader.OrderTypeID = Convert.ToInt32(QI.OrderType.RepOfficeOutgoing);
                            oHeader.SubOrderType = Convert.ToInt32(QI.OrderType.RepOfficeOutgoing);
                            oHeader.Status = Convert.ToByte(OrderStatus.Returned);
                            oHeader.UpatedDate = DateTime.Now;
                            oHeader.UpdatedBy = userid;
                            wmsDB.SubmitChanges();

                            var oLine = (from item in wmsDB.WMS_OrderLines where item.OrderLineID == orderline.OrderLineID select item).First();
                            oLine.Status = "Returned";
                            oLine.StorageLoc = saploc;
                            oLine.LMID1 = nInventory.LMID;
                            oLine.UpdatedDate = DateTime.Now;
                            oLine.UpdatedBy = userid;
                            wmsDB.SubmitChanges();
                        }

                        var numOfROP = (from item in wmsDB.WMS_ROPDetails where item.Shipno == returnShipment.ShipNo && item.IsActive == 1 select item).Count();
                        if (numOfROP == 0)
                        {
                            #region New ROPHeader
                            var ropHeader = new WMS_ROPHeader();
                            ropHeader.Country = shipheader.CountryCode;
                            ropHeader.CreateDate = DateTime.Now;
                            ropHeader.RecipientID = string.Empty;
                            ropHeader.RecipientName = string.Empty;
                            ropHeader.Remark = string.Empty;
                            ropHeader.RSIDNo = string.Empty;
                            ropHeader.TypeID = "CPU";
                            ropHeader.UserID = userid.ToString();
                            ropHeader.WarehouseID = whsupp.WarehouseID;
                            wmsDB.WMS_ROPHeaders.InsertOnSubmit(ropHeader);
                            wmsDB.SubmitChanges();
                            #endregion

                            #region New ROPDetail
                            var ropDetail = new WMS_ROPDetail();
                            ropDetail.CanNo = string.Empty;
                            ropDetail.CountryCode = shipheader.CountryCode;
                            ropDetail.CreateDate = DateTime.Now;
                            ropDetail.Description = string.Empty;
                            ropDetail.EarnType = shipheader.EarnType;
                            ropDetail.EPUDate = DateTime.Now;
                            ropDetail.IsActive = 1;
                            ropDetail.ItemNo = shipdetail.ItemNo;
                            ropDetail.Orderno = shipheader.OrderNum;
                            ropDetail.Prodcode = shipdetail.ProdCode;
                            ropDetail.RSID = ropHeader.RSID;
                            ropDetail.Shipno = shipdetail.ShipNo;
                            ropDetail.Tcext = string.Empty;
                            ropDetail.TCO = shipheader.TCO;
                            ropDetail.TCOName = string.Empty;
                            ropDetail.Week = shipheader.Week;
                            ropDetail.Year = shipheader.Year;
                            wmsDB.WMS_ROPDetails.InsertOnSubmit(ropDetail);
                            wmsDB.SubmitChanges();
                            #endregion
                        }

                        #endregion
                    }
                    #endregion

                    #region 3. handling existing orderheader / orderline
                    var eOrderHeader = new OrderHeader();
                    var eOrderLine = new OrderLine();

                    if (eOrderHeaderID.HasValue)
                        eOrderHeader = OrderHeader.GetOrderHeaderByID(eOrderHeaderID.Value);

                    if (eOrderLineID.HasValue)
                        eOrderLine = OrderLine.GetOrderLineByID(eOrderLineID.Value);

                    #endregion

                    #region 4. add inventory (putawayed)
                    nInventory.OrderlineID = eOrderLine.OrderLineID;
                    wmsDB.WMS_Inventories.InsertOnSubmit(nInventory);
                    wmsDB.SubmitChanges();
                    #endregion

                    #region 5. add trans prod (putawayed)
                    var nProdTrans = new WMS_ProductTransaction();
                    nProdTrans.FromLocation = null;
                    nProdTrans.IsStockTake = 0;
                    nProdTrans.LMID = nInventory.LMID;
                    nProdTrans.OrderHeaderID = eOrderLine.OrderHeaderID;
                    nProdTrans.OrderLineID = eOrderLine.OrderLineID;
                    nProdTrans.Quantity = eOrderLine.SubQuantity;
                    nProdTrans.Remark = string.Empty;
                    nProdTrans.ToLocation = null;
                    nProdTrans.TransactionDate = DateTime.Now;
                    nProdTrans.TransactionNo = null;
                    nProdTrans.TransTypeID = Convert.ToInt32(QI.TransactionType.Stock_Returned);
                    nProdTrans.UpdatedBy = userid;
                    nProdTrans.UpdatedDate = DateTime.Now;
                    nProdTrans.WarehouseSupplimentID = whsupp.WarehouseSupplID;
                    wmsDB.WMS_ProductTransactions.InsertOnSubmit(nProdTrans);
                    wmsDB.SubmitChanges();
                    #endregion

                    #region 6. execute stored prod

                    var wmsDB2 = new WMSDatabaseDataContext();
                    wmsDB2.WMS_ProcessRepOfficeShipmentAmend(whsupp.WarehouseID.Value, shipdetail.ProdCode, shipdetail.Quantity.Value, shipdetail.ShipNo,
                       userid, string.Format("{0}. {1} under {2} and returned to {3}",
                       returnShipment.Remarks, returnShipment.ShipNo, oldwhsupp.DefaultLookUpText, whsupp.DefaultLookUpText));
                    wmsDB2.SubmitChanges();

                    #endregion
                }

                wmsDB.Transaction.Commit();
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, userid, ex.StackTrace);
                wmsDB.Transaction.Rollback();
                return "Rep Office Shipment Return cannot be processed. Please try again.";
            }
            finally
            {
                wmsDB.Connection.Close();
            }

            return string.Empty;
        }

        /// <summary>
        /// Get location for return shipment
        /// </summary>
        /// <param name="productsuppliment">Product SupplimentID</param>
        /// <param name="whsuppID">Warehouse SupplimentID</param>
        /// <param name="Qty">Quantity</param>
        /// <param name="errorMessage">Error Message</param>
        /// <returns>a location id which fulfill the search requirement</returns>
        private long GetLocation(ProductSuppliment productsuppliment, long whsuppID, int Qty, out string errorMessage)
        {
            decimal PL = 0;
            decimal PW = 0;
            decimal PH = 0;
            errorMessage = string.Empty;

            #region Select UOM and Product Multiple
            PL = productsuppliment.Length.HasValue ? productsuppliment.Length.Value : 0;
            PW = productsuppliment.Width.HasValue ? productsuppliment.Width.Value : 0;
            PH = productsuppliment.Height.HasValue ? productsuppliment.Height.Value : 0;
            #endregion

            return Location.GetLocationWithSpecifiedSpace(Convert.ToInt32(Qty), PH, PW, PL, whsuppID);
        }

        #endregion

        #region Custom Function 20 - Lost in transit

        [Serializable]
        public class LostInTransit
        {
            public decimal ShipNo { set; get; }
            public long ProductSupplimentID { get; set; }
            public long WarehouseSupplimentID { get; set; }
            public string QNDBOrderNo { get; set; }
            public string AWB { get; set; }
            public int Quantity { get; set; }
            public string CustomDescription { get; set; }
            public string Remark { get; set; }
        }

        /// <summary>
        /// Web service for getting stockist pickup
        /// </summary>
        /// <param name="whid">warehouseid</param>
        /// <param name="userid">userid</param>
        /// <param name="irid">irid</param>
        /// <param name="searchtype">search type</param>
        /// <param name="searchDetail">search detail</param>
        /// <returns></returns>
        [WebMethod]
        public DataSet wsGetReturnShipmentForLIT(int userid, string irid, int whid, decimal shipno, string prodcode)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    sqlDB.Open();

                    var sqlStatement = new SqlCommand("Set ARITHABORT ON", sqlDB);
                    sqlStatement.CommandType = CommandType.Text;
                    sqlStatement.ExecuteNonQuery();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    //query.CommandText = "WMS_RepOffPickUpSelect";
                    query.CommandText = "WMS_GetReturnShipment";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@TCO", irid);
                    query.Parameters.AddWithValue("@WarehouseID", whid);
                    query.Parameters.AddWithValue("@ShipNo", shipno);
                    query.Parameters.AddWithValue("@IsLIT", 1);
                    query.Parameters.AddWithValue("@ProdCode", prodcode);
                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetReturnShipmentForLIT: " + ex.Message, userid, ex.StackTrace);
                var ds = new DataSet();
                var dt = new DataTable();
                dt.Columns.Add("ErrorMsg", typeof(string));
                dt.Rows.Add("Invalid data provided. Please correct the excel file and try again");
                ds.Tables.Add(dt);
                return ds;
            }
        }

        /// <summary>
        /// Process Lost in Transit 
        /// </summary>
        /// <param name="userid">UserID</param>
        /// <param name="lostInTransits">Lost In Transit</param>
        /// <returns></returns>
        [WebMethod]
        public string wsProcessLostInTransit(int userid, List<LostInTransit> lostInTransits, out string errorMessage)
        {
            errorMessage = string.Empty;
            var returnMessage = string.Empty;
            var wmsDB = new WMSDatabaseDataContext();
            var inventoryDB = new InventoryDatabaseDataContext();

            wmsDB.Connection.Open();
            wmsDB.Transaction = wmsDB.Connection.BeginTransaction(IsolationLevel.ReadUncommitted);

            inventoryDB.Connection.Open();
            inventoryDB.Transaction = inventoryDB.Connection.BeginTransaction(IsolationLevel.ReadUncommitted);

            try
            {
                #region DataSet for soms web service call

                DataSet dsGIReturn = new DataSet();
                DataTable dtGIReturn = new DataTable();
                dtGIReturn.Columns.Add("OrderLineID", typeof(Int64));
                dtGIReturn.Columns.Add("ReturnSalesOrderNo", typeof(string));
                dtGIReturn.Columns.Add("SalesOrderMaterialNo", typeof(string));
                dtGIReturn.Columns.Add("MaterialCode", typeof(Int64));
                dtGIReturn.Columns.Add("Quantity", typeof(decimal));
                dtGIReturn.Columns.Add("StorageLoc", typeof(string));
                dtGIReturn.Columns.Add("SOMSShipmentNo", typeof(string));
                dtGIReturn.Columns.Add("AWBNo", typeof(string));
                dtGIReturn.Columns.Add("UnitOfMesurement", typeof(string));

                DataSet dsSOReturn = new DataSet();
                DataTable dtSOReturn = new DataTable();
                dtSOReturn.Columns.Add("ShipNo", typeof(string));

                #endregion

                foreach (var lostInTransit in lostInTransits)
                {
                    var prod = ProductSuppliment.GetProductSupplimentByID(lostInTransit.ProductSupplimentID);
                    var user = BLL.WMS.User.GetUserByID(userid);

                    if (IsValidShipment(lostInTransit.ShipNo, prod.ProductID) != string.Empty)
                        return "Invalid Shipment";

                    var shipheader = (from item in inventoryDB.ShipHeaders
                                      where item.ShipNo == lostInTransit.ShipNo
                                      select item).First();

                    var orderlines = (from orderline in wmsDB.WMS_OrderLines
                                      where orderline.ShipNo == lostInTransit.ShipNo &&
                                          orderline.Status != "Cancelled" & orderline.Status != "Reverted"
                                      select orderline).ToList();

                    long? eOrderHeaderID = null;
                    long? eOrderLineID = null;

                    var prodsupp = ProductSuppliment.GetProductSupplimentByID(lostInTransit.ProductSupplimentID);
                    var saploc = WarehouseSuppliment.GetSAPLocation(lostInTransit.WarehouseSupplimentID);
                    var whsupp = WarehouseSuppliment.GetWarehouseSupplimentByID(lostInTransit.WarehouseSupplimentID);

                    #region 1. handle record for return
                    if (orderlines.Count == 0)
                    {
                        var seq = (from item in wmsDB.WMS_Sequencenos where item.TransTypeID == 5 select item).First();
                        seq.SqnceNo += 1;
                        seq.UpdateDate = DateTime.Now;
                        wmsDB.SubmitChanges();

                        #region add a new orderheader /orderline for returned data

                        #region New OrderHeader
                        var rOrderHeader = new WMS_OrderHeader();
                        rOrderHeader.CountryCode = null;
                        rOrderHeader.CourierID = null;
                        rOrderHeader.CustomerReference = shipheader.TCO;
                        rOrderHeader.DocumentReference = null;
                        rOrderHeader.ExternalReference = null;
                        rOrderHeader.ForwardOrderRef = null;
                        rOrderHeader.IsBOM = false;
                        rOrderHeader.ISMCounter = null;
                        rOrderHeader.OrderDate = shipheader.OrderDate;
                        rOrderHeader.OrderNo = seq.SqnceNo.ToString();
                        rOrderHeader.OrderTypeID = Convert.ToInt32(QI.OrderType.SO);
                        rOrderHeader.OrderWeek = shipheader.Week.HasValue ? Convert.ToInt16(shipheader.Week) : (short?)null;
                        rOrderHeader.OrderYear = shipheader.Year.HasValue ? Convert.ToInt16(shipheader.Year) : (short?)null;
                        rOrderHeader.ParentID = null;
                        rOrderHeader.PODocType = "";
                        rOrderHeader.PONo = null;
                        rOrderHeader.QNDBOrderNo = lostInTransit.QNDBOrderNo;
                        rOrderHeader.Remarks = "";
                        rOrderHeader.ShipmentDate = shipheader.SCSDate;
                        rOrderHeader.Status = Convert.ToByte(QI.OrderStatus.Returned);
                        rOrderHeader.SubOrderType = Convert.ToInt32(QI.OrderType.SO);
                        rOrderHeader.ToWarehouseID = null;
                        rOrderHeader.UpatedDate = DateTime.Now;
                        rOrderHeader.UpdatedBy = userid;
                        rOrderHeader.WarehouseSupplimentID = lostInTransit.WarehouseSupplimentID;
                        wmsDB.WMS_OrderHeaders.InsertOnSubmit(rOrderHeader);
                        wmsDB.SubmitChanges();

                        eOrderHeaderID = rOrderHeader.OrderHeaderID;
                        #endregion

                        #region New OrderLine
                        var rOrderLine = new WMS_OrderLine();
                        rOrderLine.AccCategory = null;
                        rOrderLine.BatchNo = "";
                        rOrderLine.Description = "";
                        rOrderLine.IsChgProd = 0;
                        rOrderLine.isDelete = null;
                        rOrderLine.ItemCat = null;
                        rOrderLine.ItemNoOfPO = null;
                        rOrderLine.LineInfo = null;
                        rOrderLine.LMID = null;
                        rOrderLine.LMID1 = string.Empty;
                        rOrderLine.LotNo = "";
                        rOrderLine.OrderHeaderID = rOrderHeader.OrderHeaderID;
                        rOrderLine.ParentID = null;
                        rOrderLine.PONo = null;
                        rOrderLine.ProductSupplimentID = lostInTransit.ProductSupplimentID;
                        rOrderLine.PutAwayQuantity = 0;
                        rOrderLine.QCQty = 0;
                        rOrderLine.Quantity = lostInTransit.Quantity;
                        rOrderLine.Remarks = null;
                        rOrderLine.SerialNum = null;
                        rOrderLine.ShipNo = lostInTransit.ShipNo;
                        rOrderLine.Status = Enum.GetName(typeof(OrderStatus), OrderStatus.Returned);
                        rOrderLine.StorageLoc = saploc;
                        rOrderLine.SubProductSupplimentID = lostInTransit.ProductSupplimentID;
                        rOrderLine.SubQuantity = lostInTransit.Quantity;
                        rOrderLine.SUOM = prodsupp.StorageUOM;
                        rOrderLine.UpdatedBy = userid;
                        rOrderLine.UpdatedDate = DateTime.Now;
                        wmsDB.WMS_OrderLines.InsertOnSubmit(rOrderLine);
                        wmsDB.SubmitChanges();
                        eOrderLineID = rOrderLine.OrderLineID;
                        #endregion

                        #endregion
                    }
                    else
                    {
                        #region update data
                        foreach (var orderline in orderlines)
                        {
                            eOrderHeaderID = orderline.OrderHeaderID;
                            eOrderLineID = orderline.OrderLineID;

                            //1. update orderheader / orderline from delivered to returned
                            var oHeader = (from item in wmsDB.WMS_OrderHeaders where item.OrderHeaderID == orderline.OrderHeaderID select item).First();
                            oHeader.Status = Convert.ToByte(OrderStatus.Returned);
                            oHeader.ForwardOrderRef = lostInTransit.AWB;
                            oHeader.UpatedDate = DateTime.Now;
                            oHeader.UpdatedBy = userid;
                            wmsDB.SubmitChanges();

                            var oLine = (from item in wmsDB.WMS_OrderLines where item.OrderLineID == orderline.OrderLineID select item).First();
                            oLine.Status = "Returned";
                            oLine.StorageLoc = saploc;
                            oLine.LMID1 = string.Empty;
                            oLine.UpdatedDate = DateTime.Now;
                            oLine.UpdatedBy = userid;
                            wmsDB.SubmitChanges();
                        }
                        #endregion
                    }
                    #endregion

                    var eOrderHeader = new OrderHeader();
                    var eOrderLine = new OrderLine();

                    if (eOrderHeaderID.HasValue)
                        eOrderHeader = OrderHeader.GetOrderHeaderByID(eOrderHeaderID.Value);

                    if (eOrderLineID.HasValue)
                        eOrderLine = OrderLine.GetOrderLineByID(eOrderLineID.Value);

                    var wmsws = new WMSMWebService();
                    var remarks = lostInTransit.Remark;

                    inventoryDB.jsp_addShipLog(lostInTransit.ShipNo, 101, string.Format("W_{0}", user.UserName), lostInTransit.Remark);
                    inventoryDB.SubmitChanges();

                    inventoryDB.jsp_createReshipShipment(lostInTransit.ShipNo);
                    inventoryDB.SubmitChanges();

                    var reshipments = (from item in inventoryDB.ShipChanges where item.OldShipNo == lostInTransit.ShipNo select item);
                    foreach (var reshipment in reshipments)
                    {
                        inventoryDB.SAP_SalesOrder(reshipment.NewShipNo.ToString(), "SOMS", "RL", "Y1R3");
                        returnMessage += string.Format("Shipment updated successfully. New shipment no is {0}.", reshipment.NewShipNo);
                    }
                }

                inventoryDB.Transaction.Commit();
                wmsDB.Transaction.Commit();
            }
            catch (Exception ex)
            {
                inventoryDB.Transaction.Rollback();
                wmsDB.Transaction.Rollback();
                throw ex;
            }
            finally
            {
                inventoryDB.Connection.Close();
                wmsDB.Connection.Close();
            }

            return returnMessage;
        }

        /// <summary>
        /// Check is the shipment is valid or not
        /// </summary>
        /// <param name="shipno">Ship No</param>
        /// <param name="prodcode">Product Code</param>
        /// <returns>an error code if the shipment is invaild, or string.Empty if valid.</returns>
        private string IsValidShipment(decimal shipno, string prodcode)
        {
            using (var inventoryDB = new InventoryDatabaseDataContext())
            {
                inventoryDB.Connection.Open();
                inventoryDB.Transaction = inventoryDB.Connection.BeginTransaction(IsolationLevel.ReadUncommitted);

                var items = (from header in inventoryDB.ShipHeaders
                             join detail in inventoryDB.ShipDetails on header.ShipNo equals detail.ShipNo
                             join shiplog in inventoryDB.ShipLogs on header.ShipNo equals shiplog.ShipNo
                             where header.ShipNo == shipno
                             select new { header.ShipNo, detail.ProdCode, shiplog.StatusID }
                             );

                foreach (var item in items)
                {
                    if (item.ProdCode != prodcode)
                        return "103";
                }

                return string.Empty;
            }
        }

        #endregion

        #region Custom Function 21 - Pack Shipment

        public class PackShipment
        {
            public long OrderHeaderID { get; set; }
            public long OrderLineID { get; set; }
            public decimal ShipNo { get; set; }
            public string Courier { get; set; }
        }

        [WebMethod]
        public string wsProcessShipmentPack(int userid, List<PackShipment> packShipments, out string errorMessage)
        {
            using (var wmsDB = new WMSDatabaseDataContext())
            {
                wmsDB.Connection.Open();
                wmsDB.Transaction = wmsDB.Connection.BeginTransaction();

                using (var ismDB = new InventoryDatabaseDataContext())
                {
                    ismDB.Connection.Open();
                    ismDB.Transaction = ismDB.Connection.BeginTransaction(IsolationLevel.ReadUncommitted);
                    errorMessage = string.Empty;

                    try
                    {
                        foreach (var item in packShipments)
                        {
                            var validTCTypes = ismDB.jsp_CheckValidTCType(item.ShipNo);
                            foreach (var validTCType in validTCTypes)
                            {
                                if (validTCType.Column1 == 9)
                                {
                                    errorMessage = string.Format("Shipment {0}: Invalid TCType !", item.ShipNo);
                                    return errorMessage;
                                }
                            }

                            var result = wmsDB.WMS_ProcessShipmentPack(item.OrderHeaderID, item.OrderLineID, item.ShipNo, item.Courier, userid, ref errorMessage);
                            if (string.IsNullOrEmpty(errorMessage))
                                continue;

                            return errorMessage;
                        }

                        return string.Empty;
                    }
                    catch (Exception ex)
                    {
                        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, userid, ex.StackTrace);
                        throw;
                    }
                    finally
                    {
                        ismDB.Connection.Close();
                        wmsDB.Connection.Close();
                    }
                }
            }
        }

        #endregion
      
        #region Custom Function 22 - Check Is OrderHeader Completed
        /// <summary>
        /// Check Is OrderHeader Completed
        /// </summary>
        /// <param name="userid">User ID</param>
        /// <param name="errorMessage">Error Message</param>
        /// <returns>True if receiveqty=putawayqty</returns>

        [WebMethod]
        public bool wsCheckIsOrderHeaderCompleted(int userid, long orderheaderid, out string errorMessage)
        {
            using (var wmsDB = new WMSDatabaseDataContext())
            {
                wmsDB.Connection.Open();

                //since read process is used, no transaction is required
                wmsDB.Transaction = wmsDB.Connection.BeginTransaction();

                try
                {
                    var items = (from item in wmsDB.WMS_OrderLines
                                 where item.OrderHeaderID.Value == orderheaderid &&
                                     item.Status != "Cancelled" && item.Status != "Reverted"
                                 select item);

                    if (items.Count() == 0)
                    {
                        errorMessage = string.Format("Orderline(s) cannot be found using orderheaderid {0}", orderheaderid);
                        return false;
                    }

                    //get receivedqty
                    var orderline = items.First();
                    var receiveQty = orderline.Quantity;
                   
                    var putawayedQty = items.Sum(t => t.QCQty);

                    errorMessage = string.Empty;
                    return receiveQty == putawayedQty;
                }
                catch (Exception ex)
                {
                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, userid, ex.StackTrace);
                    wmsDB.Transaction.Rollback();
                    throw;
                }
                finally
                {
                    wmsDB.Connection.Close();
                }
            }
        }

        #endregion

        #region Custom Function 23 - Stock Movement Report For Finance

        /// <summary>
        /// Get Stock Movement Report For Finance (for product transaction movement by product or date)
        /// </summary>        
        /// <param name="prodsuppid">ProductSuppliment ID</param>
        /// <param name="fdate">Search range start date</param>
        /// <param name="tdate"> Search range end date (exclusive)</param>
        /// <returns>Return a result of stored prod 'WMS_GetStocksTransactionFinance' by input parameters</returns>
        [WebMethod]
        public DataSet wsGetStocksTransactionReportFin(int userid, long prodsuppid, DateTime fdate, DateTime tdate)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    sqlDB.Open();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandTimeout = 6000;
                    query.CommandText = "WMS_GetStocksTransactionFinance";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@prodsuppid", prodsuppid);
                    query.Parameters.AddWithValue("@fdate", fdate);
                    query.Parameters.AddWithValue("@tdate", tdate);

                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetStocksTransactionReportFin: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return null;
            }
        }

        #endregion

        #region Custom Function 24 - AWB Batch Upload

        /// <summary>
        /// Web service for get data for AWB Batch Upload
        /// </summary>
        /// <param name="whsuppid">warehouse supplimentid</param>
        /// <param name="userid">userid</param>
        /// <param name="irid">irid</param>
        /// <param name="orsno">orsno</param>
        /// <param name="xmlDoc">xml doc</param>
        /// <returns>DataSet contains repoffice update grid info</returns>
        [WebMethod]
        public DataSet wsGetAWBBatchUploadList(long whsuppid, int? userid, string orderno, decimal? shipno, string remark, 
                                               string shiptype, string awbno, DateTime? awbdate)        
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    sqlDB.Open();

                    var sqlStatement = new SqlCommand("Set ARITHABORT ON", sqlDB);
                    sqlStatement.CommandType = CommandType.Text;
                    sqlStatement.ExecuteNonQuery();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandText = "WMS_GetAWBBatchUploadList";
                    query.CommandType = CommandType.StoredProcedure;
                    query.Parameters.AddWithValue("@whsuppid", whsuppid);
                    query.Parameters.AddWithValue("@orderno", orderno);
                    query.Parameters.AddWithValue("@shipno", shipno);
                    query.Parameters.AddWithValue("@remark", remark);
                    query.Parameters.AddWithValue("@shiptype", shiptype);
                    query.Parameters.AddWithValue("@awbno", awbno);
                    query.Parameters.AddWithValue("@awbdate", awbdate);

                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetAWBBatchUploadList: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return null;
            }
        }

        #endregion

        #region Others
        [WebMethod]
        public bool wsCheckCourier(string Courier, int userid)
        {
            try
            {
                using (var dbconn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    var sql = "SELECT * FROM Courier with(nolock) WHERE REPLACE(REPLACE(REPLACE(fullname, CHAR(10), ''), CHAR(13), ''), CHAR(9), '') = @Courier";
                    var cmd = new SqlCommand(sql, dbconn);
                    cmd.Parameters.AddWithValue("@Courier", Courier.Trim());

                    dbconn.Open();
                    var result = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                    return result.Read();
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsCheckCourier: " + ex.Message, userid, ex.Source + " " + ex.StackTrace);
                return false;
            }
        }

        [WebMethod]
        public DataSet wsGetShipmentStatus(int userid, decimal shipno)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["Inventory"].ConnectionString))
                {
                    sqlDB.Open();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandType = CommandType.Text;
                    query.CommandText = "SELECT ShipStatus.StatusDesc ,ShipStatus.StatusID " +
                    "FROM Shipdetail with(nolock) " +
                    "INNER JOIN LatestShipLog WITH (NoLock) " +
                    "ON LatestShipLog.ShipNo = Shipdetail.ShipNo " +
                    "INNER JOIN ShipStatus WITH (NoLock) " +
                    "ON LatestShipLog.StatusID = ShipStatus.StatusID AND Shipdetail.ShipNo = @shipno";

                    query.Parameters.AddWithValue("@shipno", shipno);

                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetInventories: " + ex.Message, userid, ex.StackTrace);
                return null;
            }
        }

        [WebMethod]
        public DataSet wsGetInventories(int userid, long whsuppID, long prodsuppID, int startRowIndex, int maximumRows)
        {
            try
            {
                using (var sqlDB = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
                {
                    sqlDB.Open();

                    var result = new DataSet();
                    var query = new SqlCommand();
                    query.Connection = sqlDB;
                    query.CommandType = CommandType.Text;
                    query.CommandText = "SELECT * FROM ( " +
                        "SELECT *, ROW_NUMBER() OVER (ORDER BY Updatedate) AS ROW " +
                        "FROM dbo.wms_inventory WITH(NOLOCK) " +
                        "WHERE WarehouseSupplimentID = @whsuppID " +
                        "and ProductSupplimentID = @prodsuppID " +
                        "and status <> 'Cancelled' " +
                        "and (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0) " +
                        ") As Inventories " +
                        "WHERE ROW > @startRowIndex";
                    query.Parameters.AddWithValue("@whsuppID", whsuppID);
                    query.Parameters.AddWithValue("@prodsuppID", prodsuppID);
                    query.Parameters.AddWithValue("@startRowIndex", startRowIndex);
                    query.Parameters.AddWithValue("@maximumRows", maximumRows);

                    var dataadapter = new SqlDataAdapter(query);
                    dataadapter.Fill(result);
                    return result;
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "wsGetInventories: " + ex.Message, userid, ex.StackTrace);
                return null;
            }
        }
        #endregion

        #region Vendor Coding

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     12-July-2011  Steven Zhang        Add functions for Incoming \ Putaway
        #region Incoming Putaway Update Operation
        /// <summary>
        /// Update operation for Incoming \ Putaway
        /// </summary>
        /// <param name="parameter">Update criteria</param>
        /// <returns>Return true if success</returns>
        [WebMethod]
        public bool IncomingPutawayClick(ref IncomingPutawayParameter parameter)
        {
            bool isValid = true;
            string errMsg = "";

            var orderlineList = new OrderLine.ListOrderLine();
            var newInventoryList = new QI.BLL.WMS.Inventory.ListInventory();
            var oldInventoryList = new QI.BLL.WMS.Inventory.ListInventory();
            var productTransList = new ProductTransaction.ListProductTransaction();
            var LMIDLink2List = new LMIDLink2.ListLMIDLink2();

            try
            {
                foreach (var row in parameter.putawayRows)
                {
                    int finalQty;
                    Int64 location;
                    Int64? fromLocation = null;
                    string LMID = Globals.GetUniqueKey();
                    OrderLine orderline = OrderLine.GetOrderLineByID(row.orderlineID);
                    
                    #region get OrderLine list, inventory list and LMIDLink2 list
                    InventoryService.getLocation(orderline.ProductSupplimentBySubProductSupplimentID, row.UOM, row.putaway, out finalQty, out location, row.locationSelected == 0, row.locationSelected, out errMsg, parameter.currentWarehouseID);
                    if (location == -1)
                    {
                        isValid = false;
                        break;
                    }

                    if ((int)orderline.SubQuantity < finalQty + (int)orderline.PutAwayQuantity)
                    {
                        WSTracking.InsertWSTracking(orderline.OrderLineID, orderline.ShipNo.ToString(), DateTime.Now, "ERROR",
                            string.Format("Orderline sub_quantity: {0}; Orderline finalQty: {1}; Orderline PutAwayQuantity: {2}", orderline.Quantity, finalQty, orderline.PutAwayQuantity), parameter.loggedInUserID,
                            "Calaucation for qc putaway");
                        isValid = false;
                        parameter.errMsg = "Putaway Quantity can not be more than " + String.Format("{0} (You have entered {1} as a Putaway Quantity.)", (int)orderline.SubQuantity - (int)orderline.PutAwayQuantity, finalQty) + ".";
                        break;
                    }
                    else
                    {
                        orderline.ParentID = finalQty;
                    }

                    orderline.Status = OrderlineStatus.Putaway.ToString();
                    orderline.UpdatedBy = parameter.userIdentityName;
                    orderline.UpdatedDate = Globals.GetDate();
                    orderline.LMID = LMID;
                    orderlineList.Add(orderline);

                    LMIDLink2 LMIDLink2 = new LMIDLink2();
                    LMIDLink2.OrderHeaderID = Convert.ToInt64(orderline.OrderHeaderID);
                    LMIDLink2.OrderLineID = orderline.OrderLineID;
                    LMIDLink2.PONo = orderline.PONo;
                    LMIDLink2.ItemNoOfPO = orderline.ItemNoOfPO;
                    LMIDLink2.LMIDParent = LMID;
                    LMIDLink2.ParentID = Convert.ToInt64(orderline.SubProductSupplimentID);
                    LMIDLink2.ParentQty = finalQty;

                    QI.BLL.WMS.Inventory oldInventory = null;
                    if (!string.IsNullOrEmpty(orderline.LMID1))
                    {
                        oldInventory = QI.BLL.WMS.Inventory.GetInventoryByID(orderline.LMID1);
                    }

                    if (oldInventory != null)
                    {
                        oldInventory.ReservedQuantity = (int)oldInventory.ReservedQuantity - finalQty;
                        oldInventory.UpdatedBy = parameter.userIdentityName;
                        oldInventory.Updatedate = Globals.GetDate();
                        fromLocation = oldInventory.LocationID;

                        ProductTransaction ProdTran = new ProductTransaction(0, oldInventory.LMID, -1 * finalQty, Globals.GetDate(), fromLocation, location, Convert.ToInt32(TransactionType.Stock_Received), orderline.OrderHeaderID, parameter.currentWarehouseID, parameter.userIdentityName, Globals.GetDate(), null);
                        ProdTran.OrderLineID = orderline.OrderLineID;

                        productTransList.Add(ProdTran);
                        oldInventoryList.Add(oldInventory);

                        LMIDLink2.LMIDChild = oldInventory.LMID;
                        LMIDLink2.ChildID = Convert.ToInt64(oldInventory.ProductSupplimentID);
                        LMIDLink2.ChildQty = finalQty;
                    }
                    LMIDLink2List.Add(LMIDLink2);

                    ProductTransaction prodTran2 = new ProductTransaction(0, LMID, finalQty, Globals.GetDate(), fromLocation,
                        location, Convert.ToInt32(QI.TransactionType.Stock_In), orderline.OrderHeaderID, parameter.currentWarehouseID,
                        Convert.ToInt32(parameter.userIdentityName), Globals.GetDate(), null);
                    prodTran2.OrderLineID = orderline.OrderLineID;
                    productTransList.Add(prodTran2);

                    DateTime? expiryDate = String.IsNullOrEmpty(orderline.Description) ? (DateTime?)null : DateTime.ParseExact(orderline.Description,"dd/MM/yyyy",null);
                    var newInventory = new QI.BLL.WMS.Inventory(LMID, orderline.SubProductSupplimentID, finalQty, 0, orderline.ProductSupplimentBySubProductSupplimentID.StorageUOM,
                                    orderline.BatchNo, location, row.stockType, row.subStockType, Globals.GetDate(), InventoryStatus.StockIn.ToString(), parameter.currentWarehouseID,
                                    parameter.userIdentityName, Globals.GetDate(), orderline.OrderLineID, parameter.auditID, orderline.LotNo, expiryDate);
                    newInventoryList.Add(newInventory);
                    #endregion
                }


                if (isValid == false)
                {
                    parameter.errMsg = errMsg;
                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "IncomingPutawayClick", parameter.userIdentityName, errMsg);
                    return isValid;
                }

                //Update OrderLine list, inventory list and LMIDLink2 list.
                errMsg = IncomingPutawayUpdate(orderlineList, oldInventoryList, newInventoryList, LMIDLink2List, productTransList, parameter.userIdentityName);
                if (!string.IsNullOrEmpty(errMsg))
                {
                    isValid = false;
                    parameter.errMsg = errMsg;
                    return isValid;
                }

                foreach (var inventory in newInventoryList)
                    parameter.inventoryLMID.Add(inventory.LMID);
                parameter.putawayRows = null;
            }
            catch (Exception ex)
            {
                isValid = false;
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, parameter.userIdentityName, ex.StackTrace);
                parameter.putawayRows = null;
                parameter.errMsg = "QC Putaway Failed.";
            }

            return isValid;
        }

        /// <summary>
        /// Get the location and quantity for a product
        /// </summary>
        /// <param name="product">Product suppliment</param>
        /// <param name="UOM">Selected UOM</param>
        /// <param name="Qty">Selected quantity</param>
        /// <param name="finalQty">Calculated quantity for return</param>
        /// <param name="location">Location for return</param>
        /// <param name="isAutoLocation">Is the selected option Auto-Location</param>
        /// <param name="selectedLocation">Selected location</param>
        /// <param name="errMsg">Error message for return</param>
        /// <param name="currentWarehouseID">Warehouse suppliment ID</param>
        //private void IncomingPutawayGetLocation(ProductSuppliment product, int UOM, int Qty, out int finalQty, out Int64 location, bool isAutoLocation, Int64 selectedLocation, ref string errMsg, long currentWarehouseID)
        //{
        //    decimal PL = 0;
        //    decimal PW = 0;
        //    decimal PH = 0;
        //    int _productMultiple = 1;

        //    #region get productMultiple and PL/PW/PH

        //    bool isUOMfound = false;
        //    if (product.UOM.HasValue)
        //    {
        //        if (product.UOM.ToString() == UOM.ToString())
        //        {
        //            _productMultiple = 1;
        //            isUOMfound = true;

        //            PL = product.Length.HasValue ? (decimal)product.Length : 0;
        //            PW = product.Width.HasValue ? (decimal)product.Width : 0;
        //            PH = product.Height.HasValue ? (decimal)product.Height : 0;
        //        }

        //        if (product.SUOM1.HasValue)
        //        {
        //            if (isUOMfound)
        //                if (product.Factor1.HasValue)
        //                    _productMultiple = _productMultiple * Convert.ToInt32(product.Factor1);

        //            if (product.SUOM1.ToString() == UOM.ToString())
        //            {
        //                isUOMfound = true;

        //                PL = product.Length1.HasValue ? (decimal)product.Length1 : 0;
        //                PW = product.Width1.HasValue ? (decimal)product.Width1 : 0;
        //                PH = product.Height1.HasValue ? (decimal)product.Height1 : 0;
        //            }


        //            if (product.SUOM2.HasValue)
        //            {
        //                if (isUOMfound)
        //                    if (product.Factor2.HasValue)
        //                        _productMultiple = _productMultiple * Convert.ToInt32(product.Factor2);


        //                if (product.SUOM2.ToString() == UOM.ToString())
        //                {
        //                    isUOMfound = true;

        //                    PL = product.Length2.HasValue ? (decimal)product.Length2 : 0;
        //                    PW = product.Width2.HasValue ? (decimal)product.Width2 : 0;
        //                    PH = product.Height2.HasValue ? (decimal)product.Height2 : 0;
        //                }

        //                if (product.SUOM3.HasValue)
        //                {
        //                    if (isUOMfound)
        //                        if (product.Factor3.HasValue)
        //                            _productMultiple = _productMultiple * Convert.ToInt32(product.Factor3);

        //                    if (product.SUOM3.ToString() == UOM.ToString())
        //                    {
        //                        isUOMfound = true;

        //                        PL = product.Length3.HasValue ? (decimal)product.Length3 : 0;
        //                        PW = product.Width3.HasValue ? (decimal)product.Width3 : 0;
        //                        PH = product.Height3.HasValue ? (decimal)product.Height3 : 0;
        //                    }

        //                }
        //            }
        //        }
        //    }

        //    #endregion

        //    #region get location and the error message
        //    finalQty = _productMultiple * Qty;
        //    if (isAutoLocation)
        //    {
        //        location = Location.GetLocationWithSpecifiedSpace(Convert.ToInt32(Qty), PH, PW, PL, currentWarehouseID);
        //        if (location == -1)
        //            errMsg = "Location is not available to place the product.";
        //    }
        //    else
        //    {
        //        Location _location = Location.GetLocationByID(selectedLocation);
        //        if (_location != null)
        //        {
        //            if ((decimal)_location.Height < PH || (decimal)_location.Width < PW || (decimal)_location.Length < PL)
        //            {
        //                location = -1;
        //                errMsg = "Product can not fit in the selected location.";
        //            }
        //            else if (_location.AvailSpaceDB < (PH * PW * PL * Qty))
        //            {
        //                location = -1;
        //                errMsg = "Product can not fit in the selected location.";
        //            }
        //            else
        //            {
        //                location = selectedLocation;
        //            }
        //        }
        //        else
        //        {
        //            location = -1;
        //            errMsg = "Selected Location not available.";
        //        }
        //    }
        //    #endregion
        //}

        /// <summary>
        /// Update the status of relevant Orderline/Inventory/LMIDLink2/ProductTransaction to Putaway
        /// </summary>
        /// <param name="orderlineList">OrderLine list</param>
        /// <param name="oldInventoryList">The original inventory list</param>
        /// <param name="newInventoryList">The newly inserted inventory list</param>
        /// <param name="LMIDLink2List">LMIDLink2 list</param>
        /// <param name="productTransList">ProuctTransaction list for the update operation</param>
        /// <param name="userIdentityName">User identity name</param>
        /// <returns>Return error message if any, else return empty string</returns>
        private string IncomingPutawayUpdate(OrderLine.ListOrderLine orderlineList, QI.BLL.WMS.Inventory.ListInventory oldInventoryList,
                            QI.BLL.WMS.Inventory.ListInventory newInventoryList, LMIDLink2.ListLMIDLink2 LMIDLink2List,
                            ProductTransaction.ListProductTransaction productTransList, int userIdentityName)
        {
            string errMsg = "";
            bool isSuccess;
            int moduleName = Convert.ToInt32(QI.Modules.QC_Putaway);

            using (var connWMS = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
            {
                connWMS.Open();
                var tranWMS = connWMS.BeginTransaction();
                try
                {
                    foreach (OrderLine order in orderlineList)
                    {
                        // --- Update orderline putaway quantity
                        isSuccess = WMSDBService.UpdateOrderLine(order.OrderLineID, Convert.ToInt32(order.ParentID), userIdentityName, Globals.GetDate(), connWMS, tranWMS);
                        if (isSuccess == false)
                            throw new Exception("Update OrderLine putaway quantity failed.");
                        else
                            WMSDBService.InsertChangeLog(moduleName, userIdentityName, "OrderLine", Actions.Update,
                                "Orderline ID# " + order.OrderLineID + " : putaway qty " + Convert.ToInt32(order.ParentID) + " has been updated.", connWMS, tranWMS);


                        // --- Update orderline LMID, when it is completedly putaway, let OrderLine point to the last created inventory
                        if (((int)order.PutAwayQuantity + (int)order.ParentID) == (int)order.SubQuantity)
                        {
                            isSuccess = WMSDBService.UpdateOrderLineLMID(long.Parse(order.OrderLineID.ToString()), order.LMID, connWMS, tranWMS);
                            if (isSuccess == false)
                                throw new Exception("Update OrderLine LMID failed.");
                            else
                                WMSDBService.InsertChangeLog(moduleName, userIdentityName, "OrderLine", Actions.Update,
                                    "OrderLine ID #" + order.OrderLineID + "has properties updated", connWMS, tranWMS);
                        }

                        // --- Update orderLine status to "putaway"
                        if (((int)order.PutAwayQuantity + (int)order.ParentID) == (int)order.SubQuantity)
                        {
                            isSuccess = WMSDBService.UpdateOrderLine(order.OrderLineID, OrderlineStatus.Putaway.ToString(), userIdentityName, Globals.GetDate(), connWMS, tranWMS);
                            if (isSuccess == false)
                                throw new Exception("Update OrderLine status failed.");
                            else
                                WMSDBService.InsertChangeLog(moduleName, userIdentityName, "OrderLine", Actions.Update,
                                    "OrderLine ID #" + order.OrderLineID + "has been updated to putaway", connWMS, tranWMS);
                        }

                        // --- IsOrderCompleted, check if all the orderLine of the orderHeader have been putaway.
                        // --- Update orderHeader status to "completed"
                        if (WMSDBService.IsOrderCompleted(order.OrderHeaderID.Value, OrderlineStatus.Putaway.ToString(), connWMS, tranWMS))
                        {
                            isSuccess = WMSDBService.UpdateOrderHeader(order.OrderHeaderID.Value, Convert.ToByte(QI.OrderStatus.Completed), userIdentityName, Globals.GetDate(), connWMS, tranWMS);
                            if (isSuccess == false)
                                throw new Exception("Update OrderHeader status failed.");
                            else
                                WMSDBService.InsertChangeLog(moduleName, userIdentityName, "OrderHeader", Actions.Update,
                                    "OrderHeader ID #" + order.OrderHeaderID + "has been updated to putaway", connWMS, tranWMS);
                        }
                    }


                    // --- Insert new inventory
                    foreach (QI.BLL.WMS.Inventory inv in newInventoryList)
                    {
                        int ret = 0;
                        ret = InventoryService.InsertInventory(inv, connWMS, tranWMS);
                        if (ret != 1)
                            throw new Exception("Insert inventory failed.");
                        else
                            WMSDBService.InsertChangeLog(moduleName, userIdentityName, "Inventory", Actions.Add,
                                "Inventory ID #" + inv.LMID + "has been added", connWMS, tranWMS);
                    }

                    // --- Update LMIDLink2
                    foreach (LMIDLink2 LLink in LMIDLink2List)
                    {
                        int ret = 0;
                        ret = WMSDBService.InsertLMIDLink2(3, LLink, connWMS, tranWMS);
                        if (ret != 1)
                            throw new Exception("Insert LMIDLink2 failed.");
                        else
                            WMSDBService.InsertChangeLog(moduleName, userIdentityName, "LMIDLink2", Actions.Add,
                                "LMIDLink2 for OrderHeader #" + LLink.OrderHeaderID + "has been added", connWMS, tranWMS);
                    }

                    // --- Update old inventory
                    foreach (QI.BLL.WMS.Inventory inv in oldInventoryList)
                    {
                        isSuccess = InventoryService.UpdateInventory(inv, connWMS, tranWMS);
                        if (isSuccess == false)
                            throw new Exception("Update inventory failed.");
                        else
                            WMSDBService.InsertChangeLog(moduleName, userIdentityName, "Inventory", Actions.Update,
                                "Inventory ID #" + inv.LMID + "has been updated", connWMS, tranWMS);
                    }

                    // --- Insert product transaction for inventory, and already insert change log for that
                    WMSDBService.InsertProductTransactionList(productTransList, moduleName, connWMS, tranWMS);
                }
                catch (Exception ex)
                {
                    errMsg = ex.Message;
                    tranWMS.Rollback();
                    WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", errMsg, userIdentityName, ex.StackTrace);
                    return errMsg;
                }

                tranWMS.Commit();
                return errMsg;
            }
        }
        #endregion
        //      End Revisions -----------------------------------------------------------------

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     07-Sept-2011  Kerry Guo           Get paged dataset from service
        [WebMethod]
        public DataSet wsOutStandingByWarehousePaging(string password, int warehouseid, string username, string ProductCode, string Country, string GroupStatus, int Year, int WeekFrom, int WeekTo, int startRowIndex, int pageSize)
        {
            Services.BusinessService bservice = new BusinessService();
            DataSet ds = bservice.wsOutstandingbyWarehouse(password, warehouseid, username, Country, ProductCode, GroupStatus, Year, WeekFrom, WeekTo, startRowIndex, pageSize);

            return ds;
        }

        [WebMethod]
        public int wsOutStandingByWarehouseCount(string password, int warehouseid, string username, string ProductCode, string Country, string GroupStatus, int Year, int WeekFrom, int WeekTo)
        {
            Services.BusinessService bservice = new BusinessService();

            int count = bservice.wsOutstandingbyWarehouseCount(password, warehouseid, username, Country, ProductCode, GroupStatus, Year, WeekFrom, WeekTo);

            return count;
        }
        //      End Revisions -----------------------------------------------------------------
        
        #endregion
    }
}

