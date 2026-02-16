//--------------------------------------------------------------------------------
// <Customization> 
//     Created: Tuesday October 21, 2008  
//
//     This file can be used to save custom user code and 
//     won't be over-written in subsequent runs if renamed 
//     from SqlWMSProvider.txt 
//
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//
// </Customization>  
//--------------------------------------------------------------------------------
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using QI.DAL.Entity;
using QI.DAL.Provider;
using System.Linq;
namespace QI.DAL.SqlClient.WMS
{
    internal partial class DataProvider : WMSProvider
    {
        #region user content
        // just rename this file to SqlWMSProvider.cs and you're away
        // this would probably contain the override methods as defined in your custom provider file.
        #endregion

        #region  BOM

        internal override BOMDetails.ListBOMDetails GetBOMbyComponent(long ProductID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLString = "SELECT *,1 as RootQty,0 as [Level], '' as [Path] FROM WMS_BOM WITH(NOLOCK) where productid = @ProductID AND (AssemblyID IS NOT NULL) Order By WMS_BOM.AssemblyID DESC ";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = ProductID;

                cn.Open();
                return this.GetBOMCollectionFromReader(ExecuteReader(cmd));
            }
        }

        #endregion

        #region methods for WarehouseSupplimentDetails

        /// <summary>
        /// Updates the WarehouseSupplimentDetails from QNDB database
        /// </summary>
        internal override int UpdateWarehouseSupplimentFromQNDB()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_WarehouseSuppliment(WarehouseID) (SELECT  WareHouseID FROM  ValidWareHouse EXCEPT SELECT WarehouseID FROM WMS_WarehouseSuppliment)", cn);

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        /// Returns a collection with All WarehouseSupplementDetails assigned to a User
        /// </summary>
        internal override WarehouseSupplimentDetails.ListWarehouseSupplimentDetails GetWarehouseSuppliments(int userID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WarehouseSuppliment.WarehouseSupplID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_WarehouseSuppliment WITH(NOLOCK)) AS AllWarehouseSuppliment "
                + "INNER JOIN inventory.dbo.validwarehouse validwarehouse ON validwarehouse.warehouseid = AllWarehouseSuppliment.WarehouseID "
                + "WHERE (RowNum BETWEEN @Start AND @End) "
                + "AND (WarehouseSupplID IN (SELECT WarehouseID from WMS_WarehouseUsers WHERE  UserID=@UserID)) "
                + "AND validwarehouse.IsActive = 1 "
                + "ORDER BY validwarehouse.description", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                cn.Open();
                return this.GetWarehouseSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WarehouseSuppliment assigned to a User
        /// </summary>
        internal override int GetWarehouseSupplimentsCount(int userID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_WarehouseSuppliment AllWarehouseSuppliment WITH(NOLOCK) "
                    + " inner join inventory.dbo.validwarehouse validwarehouse ON validwarehouse.warehouseid = AllWarehouseSuppliment.WarehouseID "
                    + "WHERE (WarehouseSupplID IN (SELECT WarehouseID from WMS_WarehouseUsers WHERE  UserID=@UserID)) "
                    + "AND validwarehouse.IsActive = 1"
                    , cn);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        #endregion

        #region methods for ProductSupplimentDetails

        /// <summary>
        /// Updates the ProducteSupplimentDetails from QNDB database
        /// </summary>
        internal override int UpdateProductSupplimentFromQNDB()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_ProductSuppliment(ProductID,Barcode, status) (SELECT T.ProdCode,  dbo.QIBarcode(12), '1' FROM (SELECT ProdCode FROM Product EXCEPT SELECT ProductID FROM WMS_ProductSuppliment) T)", cn);
                cmd.CommandTimeout = 100;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        internal override string GetProductNameByProductCode(string productCode)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                //SqlCommand cmd = new SqlCommand("SELECT ProdName from vw_ProductNames WITH(NOLOCK) WHERE ProdCode=@ProdCode", cn);
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetProductNameByProductCode", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = productCode;
                cn.Open();
                object ret = this.ExecuteScalar(cmd);
                return ret.ToString();
            }
        }


        /// <summary>
        ///  Returns a collection with All ProductSupplementDetails by CountryOfOrigin
        /// </summary>
        internal override ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsCountryOfOrigin(string countryoforigin, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT  [ProductSupplimentID],[ProductID],ProductDesc, [CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3]  ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductSuppliment.ProductSupplimentID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductSuppliment WITH(NOLOCK) where countryoforigin = @CountryOfOrigin)"
                    + " AS AllProductSuppliment WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@CountryOfOrigin", SqlDbType.Char).Value = countryoforigin;


                cn.Open();
                return this.GetProductSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductSupplimentDetails by CountryOfOrigin
        /// </summary>
        internal override int GetProductSupplimentsCountryOfOriginCount(string countryoforigin)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductSuppliment WITH(NOLOCK) where countryoforigin = @countryoforigin"), cn);
                cmd.Parameters.Add("@CountryOfOrigin", SqlDbType.Char).Value = countryoforigin;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override bool UploadProductImage(long productSupplimentID, byte[] productImage)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("Update WMS_ProductSuppliment SET ProductImage=@ProductImage where ProductSupplimentID = @ProductID"), cn);
                cmd.Parameters.Add("@ProductImage", SqlDbType.Image).Value = (object)productImage ?? DBNull.Value;
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productSupplimentID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        internal override byte[] GetProductImage(long productSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT ProductImage FROM WMS_ProductSuppliment WITH(NOLOCK) where ProductSupplimentID = @ProductID"), cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productSupplimentID;

                cn.Open();
                return DataAccess.CastTo<byte[]>(ExecuteScalar(cmd));
            }
        }

        internal override bool UpdateProductLastCountDate(long productSupplimentID, DateTime lastCountDate)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("Update WMS_ProductSuppliment SET LastCountDate=@LastCountDate where ProductSupplimentID = @ProductSupplimentID"), cn);
                cmd.Parameters.Add("@LastCountDate", SqlDbType.DateTime).Value = (object)lastCountDate ?? DBNull.Value;
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }

        }

        internal override ProductSupplimentDetails GetProductSupplimentByCode(string productCode)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT  [ProductSupplimentID],[ProductID],[ProductDesc], [CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3] ,[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3] ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],BufferLevel,ChelanNo,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate] FROM WMS_ProductSuppliment WITH(NOLOCK) WHERE ProductID = @ProductID", cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.VarChar).Value = productCode;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetProductSupplimentFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        internal override int GetProductCurrentStock(long ProductSupplimentID, bool IsReservedStockIncluded, long WarehouseSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Connection = cn;
                cn.Open();

                if (IsReservedStockIncluded)
                    cmd.CommandText = "WMS_SP_SELECT_GetCurrentAvailableProductQtyAndIsReservedQtyIncluded";
                else
                    cmd.CommandText = "WMS_SP_SELECT_GetCurrentAvailableProductQtyAndNoReservedQtyIncluded";

                //string sqlQuery = "";

                //if (IsReservedStockIncluded)
                //    sqlQuery = "SELECT  ISNULL(Qty + Reserved,0)  AS TOTALQTY FROM vw_Product_Inventory WITH(NOLOCK) WHERE WarehouseSupplimentID= @WarehouseSupplimentID  AND ProductSupplimentID=@ProductSupplimentID ";
                //else
                //    sqlQuery = "SELECT  ISNULL(Qty,0) AS TOTALQTY   FROM vw_Product_Inventory WITH(NOLOCK) WHERE WarehouseSupplimentID= @WarehouseSupplimentID  AND ProductSupplimentID=@ProductSupplimentID ";

                //SqlCommand cmd = new SqlCommand(sqlQuery, cn);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = ProductSupplimentID;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = WarehouseSupplimentID;

                //cn.Open();
                object ret = this.ExecuteScalar(cmd);
                int _result = 0;
                if (ret != DBNull.Value && ret != null)
                    _result = (int)ret;

                return _result;
            }
        }

        internal override int GetProductCurrentReservedStock(long ProductSupplimentID, long WarehouseSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetCurrentAvailableProductQtyAndIsReservedQtyIncluded");
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = ProductSupplimentID;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = WarehouseSupplimentID;
                cn.Open();
                //string sqlQuery = "";
                //sqlQuery = "SELECT  ISNULL(Reserved,0) AS TOTALQTY   FROM vw_Product_Inventory WITH(NOLOCK) WHERE WarehouseSupplimentID= @WarehouseSupplimentID  AND ProductSupplimentID=@ProductSupplimentID ";

                //SqlCommand cmd = new SqlCommand(sqlQuery, cn);
                //cn.Open();

                object ret = this.ExecuteScalar(cmd);
                int _result = 0;
                if (ret != DBNull.Value && ret != null)
                    _result = (int)ret;

                return _result;
            }
        }
        #endregion

        #region methods for Warehouse User

        /// <summary>
        /// Returns a UserDetails filtered by Username and password
        /// </summary>
        internal override UserDetails GetUserByUsernameAndPassword(string Username, string Password)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_Users WITH(NOLOCK) WHERE UserName = @UserName AND [Password] =@Password", cn);
                cmd.Parameters.Add("@UserName", SqlDbType.VarChar).Value = Username;
                cmd.Parameters.Add("@Password", SqlDbType.VarChar).Value = Password;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetUserFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        ///  Method returns true, if user name is available for new user
        /// </summary>
        internal override bool GetIsUserNameAvailable(string Username)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT Count(*) FROM WMS_Users WITH(NOLOCK) WHERE UserName = @UserName", cn);
                cmd.Parameters.Add("@UserName", SqlDbType.VarChar).Value = Username;
                cn.Open();

                object ret = cmd.ExecuteScalar();

                return (Convert.ToInt32(ret) == 0);
            }
        }

        #endregion

        #region Methods for Locations

        /// <summary>
        ///  Returns a collection with all LocationDetails by WarehouseID
        /// </summary>
        internal override LocationDetails.ListLocationDetails GetLocationsWarehouseID(Int64 warehouseid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Locations.Zone,WMS_Locations.Aisle,WMS_Locations.Bay,WMS_Locations.Level ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Locations WITH(NOLOCK) where warehouseid = @WarehouseID)"
                    + " AS AllLocation WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseid;

                cn.Open();
                return this.GetLocationCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of LocationDetails by WarehouseID
        /// </summary>
        internal override int GetLocationsWarehouseIDCount(Int64 warehouseid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Locations WITH(NOLOCK) where warehouseid = @warehouseid"), cn);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        /// <summary>
        ///  Returns Available Space of the Specific Location
        /// </summary>
        internal override decimal GetLocationsAvailableSpace(long locationID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetLocationsAvailableSpace", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@LocationID", SqlDbType.BigInt).Value = locationID;
                cn.Open();

                //SqlCommand cmd = new SqlCommand(string.Format("SELECT (ActualSpace - UsedSpace) as AvailSpace FROM vw_Location_Space_Stats WITH(NOLOCK) where LocationID = @LocationID"), cn);
                //cmd.Parameters.Add("@LocationID", SqlDbType.BigInt).Value = locationID;

                //cn.Open();
                return (decimal)this.ExecuteScalar(cmd);
            }
        }


        internal override int GetLocationsCountWithSpecifiedSpace(decimal RequiredSpace, long warehouseID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                //SqlCommand cmd = new SqlCommand(string.Format("SELECT  COUNT(*) FROM vw_Location_Space_Stats WITH(NOLOCK) where warehouseid = @warehouseid AND ((ActualSpace - UsedSpace) >= @RequiredSpace)"), cn);
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetLocationsCountWithSpecifiedSpace", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@RequiredSpace", SqlDbType.Decimal).Value = RequiredSpace;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseID;
                cn.Open();
                //cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override long GetLocationWithSpecifiedSpace(decimal RequiredSpace, long warehouseID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                //WMS_SP_SELECT_GetLocationWithSpecifiedSpace

                //SqlCommand cmd = new SqlCommand(string.Format("SELECT TOP 1 LocationID  FROM( SELECT LocationID,  (ActualSpace - UsedSpace) AS AvilableSpace FROM vw_Location_Space_Stats WITH(NOLOCK) where warehouseid = @warehouseid AND ((ActualSpace - UsedSpace) >= @RequiredSpace)) AS T  Order By AvilableSpace ASC "), cn);
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetLocationWithSpecifiedSpace", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@RequiredSpace", SqlDbType.Decimal).Value = RequiredSpace;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseID;
                cn.Open();
                //cn.Open();
                object ret = this.ExecuteScalar(cmd);
                long result = -1;
                if (ret == DBNull.Value)
                    result = -1;
                else if (ret == null)
                    result = -1;
                else
                    result = (long)ret;

                return result;
            }
        }

        internal override long GetLocationWithSpecifiedSpace(int Quantity, decimal ProductHeight, decimal ProductWidth, decimal ProductLength, long warehouseID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                //SqlCommand cmd = new SqlCommand(string.Format("SELECT TOP 1 LocationID  FROM ( SELECT LocationID,  (ActualSpace - UsedSpace) AS AvilableSpace FROM vw_Location_Space_Stats WITH(NOLOCK) where height>=@height and width>=@width and length>=@length and warehouseid = @warehouseid AND ((ActualSpace - UsedSpace) >= (@height * @width * @length * @Qty))) AS T "
                //    + " Order By AvilableSpace ASC "), cn);
                //cmd.Parameters.Add("@height", SqlDbType.Decimal).Value = ProductHeight;
                //cmd.Parameters.Add("@width", SqlDbType.Decimal).Value = ProductWidth;
                //cmd.Parameters.Add("@length", SqlDbType.Decimal).Value = ProductLength;
                //cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = Quantity;
                //cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseID;

                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetLocationWithSpecifiedSpace", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.Add("@height", SqlDbType.Decimal).Value = ProductHeight;
                cmd.Parameters.Add("@RequiredSpace", SqlDbType.Decimal).Value = ProductHeight * ProductWidth * ProductLength * Quantity;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseID;
                cn.Open();
                //cn.Open();
                object ret = this.ExecuteScalar(cmd);
                long result = -1;
                if (ret == DBNull.Value)
                    result = -1;
                else if (ret == null)
                    result = -1;
                else
                    result = (long)ret;

                return result;
            }
        }

        /// <summary>
        ///  Inserts Locations with a supplied range and return that no of locations created
        /// </summary>       
        internal override int InsertLocationWithRange(LocationDetails wMS_Location, string Aisle1, string Bay1, string Level1, string Aisle2, string Bay2, string Level2)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_LOCATION_INSERT", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = (object)wMS_Location.WarehouseID ?? DBNull.Value;
                cmd.Parameters.Add("@Zone", SqlDbType.VarChar).Value = (object)wMS_Location.Zone ?? DBNull.Value;
                cmd.Parameters.Add("@Aisle1", SqlDbType.Char).Value = (object)Aisle1 ?? DBNull.Value;
                cmd.Parameters.Add("@Bay1", SqlDbType.Char).Value = (object)Bay1 ?? DBNull.Value;
                cmd.Parameters.Add("@Level1", SqlDbType.Char).Value = (object)Level1 ?? DBNull.Value;
                cmd.Parameters.Add("@Aisle2", SqlDbType.Char).Value = (object)Aisle2 ?? DBNull.Value;
                cmd.Parameters.Add("@Bay2", SqlDbType.Char).Value = (object)Bay2 ?? DBNull.Value;
                cmd.Parameters.Add("@Level2", SqlDbType.Char).Value = (object)Level2 ?? DBNull.Value;
                cmd.Parameters.Add("@Capacity", SqlDbType.Int).Value = (object)wMS_Location.Capacity ?? DBNull.Value;
                cmd.Parameters.Add("@Units", SqlDbType.Int).Value = (object)wMS_Location.Units ?? DBNull.Value;
                cmd.Parameters.Add("@Height", SqlDbType.Decimal).Value = (object)wMS_Location.Height ?? DBNull.Value;
                cmd.Parameters.Add("@Length", SqlDbType.Decimal).Value = (object)wMS_Location.Length ?? DBNull.Value;
                cmd.Parameters.Add("@Width", SqlDbType.Decimal).Value = (object)wMS_Location.Width ?? DBNull.Value;
                cmd.Parameters.Add("@LabelWidth", SqlDbType.Decimal).Value = (object)wMS_Location.LabelWidth ?? DBNull.Value;
                cmd.Parameters.Add("@LabelHeight", SqlDbType.Decimal).Value = (object)wMS_Location.LabelHeight ?? DBNull.Value;
                cmd.Parameters.Add("@LabelLength", SqlDbType.Decimal).Value = (object)wMS_Location.LabelLength ?? DBNull.Value;
                cmd.Parameters.Add("@BayType", SqlDbType.VarChar).Value = (object)wMS_Location.BayType ?? DBNull.Value;
                cmd.Parameters.Add("@Barcode", SqlDbType.VarChar).Value = (object)wMS_Location.Barcode ?? DBNull.Value;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = (object)wMS_Location.Status ?? DBNull.Value;
                cmd.Parameters.Add("@StorageTypeID", SqlDbType.Int).Value = (object)wMS_Location.StorageTypeID ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_Location.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_Location.UpdatedDate ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        ///  Returns a collection with all LocationDetails by Status
        /// </summary>
        internal override LocationDetails.ListLocationDetails GetLocationsStatus(string status, long warehouseSupplID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Locations.Zone,WMS_Locations.Aisle,WMS_Locations.Bay,WMS_Locations.Level ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Locations WITH(NOLOCK) where status = @Status AND WarehouseID=@WarehouseID)"
                    + " AS AllLocation WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                return this.GetLocationCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of LocationDetails by Status
        /// </summary>
        internal override int GetLocationsStatusCount(string status, long warehouseSupplID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Locations WITH(NOLOCK) where status = @status  AND WarehouseID=@WarehouseID"), cn);
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all LocationDetails by Status
        /// </summary>
        internal override LocationDetails.ListLocationDetails GetLocationsStatusWithSpace(string status, long warehouseSupplID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetLocationsStatusWithSpace", cn);
                cmd.CommandTimeout = 180;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;
                cmd.Parameters.Add("@SortExpression", SqlDbType.Text).Value = sortExpression;
                cn.Open();
                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "vw_Locations.LocationID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM vw_Locations WITH(NOLOCK) where status = @Status AND WarehouseID=@WarehouseID AND (ActualSpace-UsedSpace>0))"
                //    + " AS AllLocation WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                //SqlCommand cmd = new SqlCommand(SQLString, cn);
                //cn.Open();
                return this.GetLocationCollectionFromReader1(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of LocationDetails by Status
        /// </summary>
        internal override int GetLocationsStatusWithSpaceCount(string status, long warehouseSupplID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetLocationsStatusWithSpaceCount", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;
                cn.Open();
                //SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM vw_Locations WITH(NOLOCK) where status = @status  AND WarehouseID=@WarehouseID  AND (ActualSpace-UsedSpace>0)"), cn);
                //cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                //cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;

                //cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        /// <summary>
        ///  Returns a collection with all LocationDetails by StorageTypeID
        /// </summary>
        internal override LocationDetails.ListLocationDetails GetLocationsStorageTypeID(int storagetypeid, long warehouseSupplID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetLocationsStorageTypeID", cn);
                cmd.CommandTimeout = 180;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@StorageTypeID", SqlDbType.Int).Value = storagetypeid;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;
                cmd.Parameters.Add("@SortExpression", SqlDbType.Text).Value = sortExpression;
                cn.Open();
                return this.GetLocationCollectionFromReader1(ExecuteReader(cmd));

                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "vw_Locations.LocationID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM vw_Locations WITH(NOLOCK) where storagetypeid = @StorageTypeID  AND WarehouseID=@WarehouseID AND (ActualSpace-UsedSpace>0))"
                //    + " AS AllLocation WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                //SqlCommand cmd = new SqlCommand(SQLString, cn);
                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                //cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                //cmd.Parameters.Add("@StorageTypeID", SqlDbType.Int).Value = storagetypeid;
                //cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;
                //cn.Open();                
            }
        }

        /// <summary>
        /// Returns the total number of LocationDetails by StorageTypeID
        /// </summary>
        internal override int GetLocationsStorageTypeIDCount(int storagetypeid, long warehouseSupplID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Locations WITH(NOLOCK) where storagetypeid = @storagetypeid  AND WarehouseID=@WarehouseID"), cn);
                cmd.Parameters.Add("@StorageTypeID", SqlDbType.Int).Value = storagetypeid;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        /// <summary>
        /// Returns a collection with all LocationDetails
        /// </summary>
        internal override LocationDetails.ListLocationDetails GetLocations(long FromlocationID, long TolocationID, long warehouseSupplID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Locations.Zone,WMS_Locations.Aisle,WMS_Locations.Bay,WMS_Locations.Level ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_Locations WITH(NOLOCK) WHERE (WarehouseID=@WarehouseID)  AND (locationID  BETWEEN  @FromLocationID AND @ToLocationID)) AS AllLocation WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@FromLocationID", SqlDbType.BigInt).Value = FromlocationID;
                cmd.Parameters.Add("@ToLocationID", SqlDbType.BigInt).Value = TolocationID;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;
                cn.Open();
                return this.GetLocationCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>
        internal override int GetLocationsCount(long FromlocationID, long TolocationID, long warehouseSupplID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_Locations WITH(NOLOCK) WHERE (WarehouseID=@WarehouseID)  AND (locationID  BETWEEN  @FromLocationID AND @ToLocationID)", cn);
                cmd.Parameters.Add("@FromLocationID", SqlDbType.BigInt).Value = FromlocationID;
                cmd.Parameters.Add("@ToLocationID", SqlDbType.BigInt).Value = TolocationID;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #endregion

        #region methods for Inventory

        internal override InventoryDetails.ListInventoryDetails GetInventoriesProductSupplimentID(Int64 productsupplimentid, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.PutawayDate ASC");
                string SQLString = "";
                if (CheckOnlyAvailableInventory)
                    SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                        + " AS RowNum FROM WMS_Inventory WHERE "
                        + " Status NOT IN ('Cancelled') AND (LocationID IS NOT NULL) AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4)"
                        + " AND ProductsupplimentID = @ProductSupplimentID AND WarehouseSupplimentID=@WarehouseSupplimentID "
                        + " AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0))"
                        + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";
                else
                    SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                      + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) WHERE "
                      + " Status NOT IN ('Cancelled') AND (LocationID IS NOT NULL) AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4)"
                      + " AND ProductsupplimentID = @ProductSupplimentID AND WarehouseSupplimentID=@WarehouseSupplimentID "
                      + " AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0))"
                      + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";


                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productsupplimentid;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Get Inventories By ProductsupplimentID
        /// </summary>
        internal override InventoryDetails.ListInventoryDetails GetInventoriesProductSupplimentIDNew(Int64 productsupplimentid, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.PutawayDate ASC");
                string SQLString = "";
                if (CheckOnlyAvailableInventory)
                    SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                        + " AS RowNum FROM WMS_Inventory WHERE "
                        //+ " Status NOT IN ('Cancelled') "
                        + " (LocationID IS NOT NULL) "
                        //+ " AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4)"
                        + " AND ProductsupplimentID = @ProductSupplimentID AND WarehouseSupplimentID=@WarehouseSupplimentID "
                        + " AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0))"
                        + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";
                else
                    SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                      + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) WHERE "
                      //+ " Status NOT IN ('Cancelled') "
                      + " (LocationID IS NOT NULL) "
                      //+ " AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4)"
                      + " AND ProductsupplimentID = @ProductSupplimentID AND WarehouseSupplimentID=@WarehouseSupplimentID "
                      + " AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0))"
                      + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";


                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 1) * pageSize);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productsupplimentid;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override InventoryDetails.ListInventoryDetails GetInventoriesProductSupplimentID(long productSupplimentID, long warehouseSupplID, int Qty, bool isReservedQtyIncluded, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                bool isRepOffice = false;
                if (productSupplimentID < 0)
                {
                    isRepOffice = true;
                    productSupplimentID = productSupplimentID * -1;
                }

                string WhrQty = "";
                if (isReservedQtyIncluded)
                    WhrQty = " AND (isnull(WMS_Inventory.Quantity,0) + isnull(WMS_Inventory.ReservedQuantity,0) >= @Quantity)";
                else
                    WhrQty = " AND (isnull(WMS_Inventory.Quantity,0)>= @Quantity)";

                string joinCnd = "";
                string joinWhereCnd = "";

                if (sortExpression.Equals("SOPICKUPINVENTORY_SPECIALQUERY"))
                {
                    sortExpression = "WMS_Inventory.ExpiryDate ASC";
                    joinCnd = " LEFT OUTER JOIN  WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId ";
                    //joinWhereCnd = string.Format(@" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer') ) AND {0}", isRepOffice ? " WMS_StockType.StockType='RepOffice Pickup' AND " : " WMS_StockType.StockType<>'RepOffice Pickup' AND ");
                    joinWhereCnd = @" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer') ) AND ";
                }

                if (sortExpression.Equals("SOPICKUPINVENTORY_SPECIALQUERY_StockType"))
                {
                    sortExpression = "WMS_Inventory.ExpiryDate ASC";
                    joinCnd = " LEFT OUTER JOIN  WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId ";
                    //joinWhereCnd = string.Format(@" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer')  AND (WMS_Inventory.StockTypeID =" + pageSize.ToString() + ")) AND {0}", isRepOffice ? " WMS_StockType.StockType='RepOffice Pickup' AND " : " WMS_StockType.StockType<>'RepOffice Pickup' AND ");
                    joinWhereCnd = @" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer')  AND (WMS_Inventory.StockTypeID =" + pageSize.ToString() + ")) AND ";
                    pageSize = System.Int32.MaxValue / 2;
                }

                if (sortExpression.Equals("SOPICKUPINVENTORY_SPECIALQUERY_Location"))
                {
                    sortExpression = "WMS_Inventory.ExpiryDate ASC";
                    joinCnd = " LEFT OUTER JOIN  WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId ";
                    //joinWhereCnd = string.Format(@" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer')  AND (WMS_Inventory.LocationID =" + pageSize.ToString() + ")) AND {0}", isRepOffice ? " WMS_StockType.StockType='RepOffice Pickup' AND " : " WMS_StockType.StockType<>'RepOffice Pickup' AND ");
                    joinWhereCnd = @" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer')  AND (WMS_Inventory.LocationID =" + pageSize.ToString() + ")) AND ";
                    pageSize = System.Int32.MaxValue / 2;
                }


                if (sortExpression != "")
                {
                    if (!sortExpression.Contains("WMS_Inventory"))
                    {
                        sortExpression = "WMS_Inventory." + sortExpression;
                    }
                }

                string SQLOrderBy = string.Format("SELECT WMS_Inventory.*, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.LMID DESC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                     + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) " + joinCnd + " where " + joinWhereCnd
                     + "(WMS_Inventory.LocationID IS NOT NULL) "
                     + " AND WMS_Inventory.Status NOT IN ('Cancelled') AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4)"
                     + " AND WMS_Inventory.productsupplimentid = @ProductSupplimentID AND WMS_Inventory.WarehouseSupplimentID=@WarehouseSupplimentID "
                     + WhrQty + " )"
                     + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = Qty;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        //   Revisions   ------------------------------------------------------------------------------------------------------------
        //   Add by Cathy on 15-Jun-2012
        //   Remove Custom Kit logic out from Stock Transfer / New Shipment page
        #region New function for Stock Transfer / New Page to get GetInventoriesProductSupplimentIDForStockTransfer
        internal override InventoryDetails.ListInventoryDetails GetInventoriesProductSupplimentIDForStockTransfer(long productSupplimentID, long warehouseSupplID, int Qty, bool isReservedQtyIncluded, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                bool isRepOffice = false;
                if (productSupplimentID < 0)
                {
                    isRepOffice = true;
                    productSupplimentID = productSupplimentID * -1;
                }

                string WhrQty = "";
                if (isReservedQtyIncluded)
                    WhrQty = " AND (isnull(WMS_Inventory.Quantity,0) + isnull(WMS_Inventory.ReservedQuantity,0) >= @Quantity)";
                else
                    WhrQty = " AND (isnull(WMS_Inventory.Quantity,0)>= @Quantity)";

                string joinCnd = "";
                string joinWhereCnd = "";

                if (sortExpression.Equals("SOPICKUPINVENTORY_SPECIALQUERY"))
                {
                    sortExpression = "WMS_Inventory.ExpiryDate ASC";
                    joinCnd = " LEFT OUTER JOIN  WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId ";
                    //joinWhereCnd = string.Format(@" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer') ) AND {0}", isRepOffice ? " WMS_StockType.StockType='RepOffice Pickup' AND " : " WMS_StockType.StockType<>'RepOffice Pickup' AND ");
                    joinWhereCnd = @" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer') ) AND ";
                }

                if (sortExpression.Equals("SOPICKUPINVENTORY_SPECIALQUERY_StockType"))
                {
                    sortExpression = "WMS_Inventory.ExpiryDate ASC";
                    joinCnd = " LEFT OUTER JOIN  WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId ";
                    //joinWhereCnd = string.Format(@" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer')  AND (WMS_Inventory.StockTypeID =" + pageSize.ToString() + ")) AND {0}", isRepOffice ? " WMS_StockType.StockType='RepOffice Pickup' AND " : " WMS_StockType.StockType<>'RepOffice Pickup' AND ");
                    joinWhereCnd = @" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer')  AND (WMS_Inventory.StockTypeID =" + pageSize.ToString() + ")) AND ";
                    pageSize = System.Int32.MaxValue / 2;
                }

                if (sortExpression.Equals("SOPICKUPINVENTORY_SPECIALQUERY_Location"))
                {
                    sortExpression = "WMS_Inventory.ExpiryDate ASC";
                    joinCnd = " LEFT OUTER JOIN  WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId ";
                    //joinWhereCnd = string.Format(@" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer')  AND (WMS_Inventory.LocationID =" + pageSize.ToString() + ")) AND {0}", isRepOffice ? " WMS_StockType.StockType='RepOffice Pickup' AND " : " WMS_StockType.StockType<>'RepOffice Pickup' AND ");
                    joinWhereCnd = @" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer')  AND (WMS_Inventory.LocationID =" + pageSize.ToString() + ")) AND ";
                    pageSize = System.Int32.MaxValue / 2;
                }


                if (sortExpression != "")
                {
                    if (!sortExpression.Contains("WMS_Inventory"))
                    {
                        sortExpression = "WMS_Inventory." + sortExpression;
                    }
                }

                string SQLOrderBy = string.Format("SELECT WMS_Inventory.*, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.LMID DESC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                     + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) " + joinCnd + " where " + joinWhereCnd
                     + "(WMS_Inventory.LocationID IS NOT NULL) "
                     + " AND WMS_Inventory.Status NOT IN ('Cancelled')"
                     + " AND WMS_Inventory.productsupplimentid = @ProductSupplimentID AND WMS_Inventory.WarehouseSupplimentID=@WarehouseSupplimentID "
                     + WhrQty + " )"
                     + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = Qty;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }
        #endregion


        //   Revisions   ------------------------------------------------------------------------------------------------------------
        //   Add by Jason on Jan-18-2012
        #region New function for New Shipment page to get InventoriesProductSupplimentID , add by Jason on Jan-18-2012
        /// <summary>
        /// Get InventoriesProductSupplimentID for New Shipment
        /// </summary>
        /// <param name="productSupplimentID"></param>
        /// <param name="warehouseSupplID"></param>
        /// <param name="Qty"></param>
        /// <param name="isReservedQtyIncluded"></param>
        /// <param name="sortExpression"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        internal override InventoryDetails.ListInventoryDetails GetInventoriesProductSupplimentIDForNewShipment(long productSupplimentID, long warehouseSupplID, int Qty, bool isReservedQtyIncluded, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                bool isRepOffice = false;
                if (productSupplimentID < 0)
                {
                    isRepOffice = true;
                    productSupplimentID = productSupplimentID * -1;
                }

                string WhrQty = "";
                if (isReservedQtyIncluded)
                    WhrQty = " AND (isnull(WMS_Inventory.Quantity,0) + isnull(WMS_Inventory.ReservedQuantity,0) >= @Quantity)";
                else
                    WhrQty = " AND (isnull(WMS_Inventory.Quantity,0)>= @Quantity)";

                string joinCnd = "";
                string joinWhereCnd = "";

                if (sortExpression.Equals("SOPICKUPINVENTORY_SPECIALQUERY"))
                {
                    sortExpression = "WMS_Inventory.ExpiryDate ASC";
                    joinCnd = " LEFT OUTER JOIN  WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId ";
                    //joinWhereCnd = string.Format(@" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer') ) AND {0}", isRepOffice ? " WMS_StockType.StockType='RepOffice Pickup' AND " : " WMS_StockType.StockType<>'RepOffice Pickup' AND ");
                    joinWhereCnd = @" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer') ) AND ";
                }

                if (sortExpression.Equals("SOPICKUPINVENTORY_SPECIALQUERY_StockType"))
                {
                    sortExpression = "WMS_Inventory.ExpiryDate ASC";
                    joinCnd = " LEFT OUTER JOIN  WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId ";
                    //joinWhereCnd = string.Format(@" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer')  AND (WMS_Inventory.StockTypeID =" + pageSize.ToString() + ")) AND {0}", isRepOffice ? " WMS_StockType.StockType='RepOffice Pickup' AND " : " WMS_StockType.StockType<>'RepOffice Pickup' AND ");
                    joinWhereCnd = @" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer')  AND (WMS_Inventory.StockTypeID =" + pageSize.ToString() + ")) AND ";
                    pageSize = System.Int32.MaxValue / 2;
                }

                if (sortExpression.Equals("SOPICKUPINVENTORY_SPECIALQUERY_Location"))
                {
                    sortExpression = "WMS_Inventory.ExpiryDate ASC";
                    joinCnd = " LEFT OUTER JOIN  WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId ";
                    //joinWhereCnd = string.Format(@" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer')  AND (WMS_Inventory.LocationID =" + pageSize.ToString() + ")) AND {0}", isRepOffice ? " WMS_StockType.StockType='RepOffice Pickup' AND " : " WMS_StockType.StockType<>'RepOffice Pickup' AND ");
                    joinWhereCnd = @" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer')  AND (WMS_Inventory.LocationID =" + pageSize.ToString() + ")) AND ";
                    pageSize = System.Int32.MaxValue / 2;
                }


                if (sortExpression != "")
                {
                    if (!sortExpression.Contains("WMS_Inventory"))
                    {
                        sortExpression = "WMS_Inventory." + sortExpression;
                    }
                }

                string SQLOrderBy = string.Format("SELECT WMS_Inventory.*, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.LMID DESC");

                StringBuilder SQLString = new StringBuilder();
                SQLString.Append("SELECT TOP(@End) * FROM (").Append(SQLOrderBy).Append(")");
                SQLString.Append(" AS RowNum FROM WMS_Inventory WITH(NOLOCK) ").Append(joinCnd).Append(" where ").Append(joinWhereCnd);
                SQLString.Append("(WMS_Inventory.LocationID IS NOT NULL) ");
                SQLString.Append(" AND WMS_Inventory.Status NOT IN ('Cancelled')");
                SQLString.Append(" AND WMS_Inventory.productsupplimentid = @ProductSupplimentID AND WMS_Inventory.WarehouseSupplimentID=@WarehouseSupplimentID ");
                SQLString.Append(WhrQty).Append(" )").Append(" AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC");

                SqlCommand cmd = new SqlCommand(SQLString.ToString(), cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = Qty;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }
        #endregion
        //   End Revisions ---------------------------------------------------------------------------------------------------------

        internal override InventoryDetails.ListInventoryDetails GetInventories(long locationFrom, long locationTo, long warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int pageIndex, int pageSize)
        {
            using (var WMSDC = new WMSDatabaseDataContext())
            {
                var list = from x in WMSDC.WMS_Locations.Where(loc => loc.LocationID == locationFrom | loc.LocationID == locationTo)
                           select new
                           {
                               LocationID = x.LocationID,
                               Zone = x.Zone,
                               Aisle = x.Aisle,
                               Bay = x.Bay,
                               Level = x.Level
                           };
                var dict = list.ToDictionary(x => x.LocationID, x => x);
                var lowerBound = dict[locationFrom].Aisle * 100000 + dict[locationFrom].Bay + dict[locationFrom].Level * 0.00001;
                var upperBound = dict[locationTo].Aisle * 100000 + dict[locationTo].Bay + dict[locationTo].Level * 0.00001;
                //var LocationCondition = string.Format("( CONVERT( DECIMAL,Loc.Zone ) BETWEEN {0} AND {1} AND (Loc.Aisle * 100000 + Loc.Bay + Loc.Level * 0.00001) BETWEEN {2} AND {3})", dict[locationFrom].Zone, dict[locationTo].Zone, lowerBound, upperBound);
                var LocationCondition = "(locationid between @LocationID1 AND @LocationID2)";

                var Query = new StringBuilder();

                using (SqlConnection cn = new SqlConnection(this.ConnectionString))
                {
                    string SQLOrderBy = string.Format("SELECT Inv.*, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "Inv.PutawayDate ASC");
                   
                    Query.Append("SELECT TOP(@End) * FROM (").Append(SQLOrderBy).Append(") ")
                            .Append(@" AS RowNum FROM WMS_Inventory AS Inv WITH(NOLOCK)
                             WHERE (Inv.LocationID IS NOT NULL) AND Inv.WarehouseSupplimentID=@WarehouseSupplimentID  AND ")
                            .Append(LocationCondition);

                    if (CheckOnlyAvailableInventory)
                        Query.Append(" AND (isnull(Inv.Quantity,0) + isnull(Inv.ReservedQuantity,0) >0)");

                    Query.Append(") AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC");

                    SqlCommand cmd = new SqlCommand(Query.ToString(), cn);
                    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 1) * pageSize);
                    cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                    cmd.Parameters.Add("@LocationID1", SqlDbType.BigInt).Value = locationFrom;
                    cmd.Parameters.Add("@LocationID2", SqlDbType.BigInt).Value = locationTo;

                    cn.Open();
                    return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
                }
            }
        }

        internal override InventoryDetails.ListInventoryDetails GetInventories(long warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.PutawayDate ASC");
                string SQLString = "";
                if (!CheckOnlyAvailableInventory)
                    SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                      + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) "
                      + " WHERE (LocationID IS NOT NULL)"
                      //+ " AND Status NOT IN ('Cancelled')"
                      //+ " AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                      + " AND WarehouseSupplimentID=@WarehouseSupplimentID)"
                      + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";
                else
                    SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                     + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) "
                     + " WHERE (LocationID IS NOT NULL)"
                     //+ " AND Status NOT IN ('Cancelled')"
                     //+ " AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                     + " AND WarehouseSupplimentID=@WarehouseSupplimentID"
                     + " AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0))"
                     + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 1) * pageSize);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override InventoryDetails.ListInventoryDetails GetInventoriesStockTypeID(int stockTypeId, long warehouseSupplID, bool CheckOnlyAvailableInventory, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.PutawayDate ASC");
                string SQLString = "";
                if (!CheckOnlyAvailableInventory)
                    SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                      + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) "
                      + " WHERE Status NOT IN ('Cancelled') AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                      + " AND stocktypeid = @stocktypeid AND WarehouseSupplimentID=@WarehouseSupplimentID)"
                      + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";
                else
                    SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                     + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) "
                     + " WHERE Status NOT IN ('Cancelled') AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                     + " AND stocktypeid = @stocktypeid AND WarehouseSupplimentID=@WarehouseSupplimentID AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0))"
                     + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                if (stockTypeId != 9999)
                {
                    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                    cmd.Parameters.Add("@StockTypeID", SqlDbType.Int).Value = stockTypeId;
                }
                else
                {
                    cmd.CommandText = "SELECT WMS_Inventory.* FROM WMS_Inventory WITH (NOLOCK) "
                    + " LEFT OUTER JOIN  WMS_Locations  WITH (NOLOCK) ON WMS_Inventory.LocationID = WMS_Locations.LocationID "
                    + " WHERE  WMS_Inventory.WarehouseSupplimentID=@WarehouseSupplimentID AND WMS_Locations.Zone='"
                    + " AND Status NOT IN ('Cancelled') AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                    + " AND (isnull(WMS_Inventory.Quantity,0) + isnull(WMS_Inventory.ReservedQuantity,0) >0)";
                }

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override InventoryDetails.ListInventoryDetails GetInventoriesOrderlineID(Int64 orderlineID, bool CheckOnlyAvailableInventory, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.PutawayDate ASC");
                string SQLString = "";

                if (CheckOnlyAvailableInventory)
                    SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) where OrderlineID = @OrderlineID "
                    + " AND Status NOT IN ('Cancelled') AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                    + " AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0))"
                    + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";
                else
                    SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) where OrderlineID = @OrderlineID "
                    + " AND Status NOT IN ('Cancelled') AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                    + " ) AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";


                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@OrderlineID", SqlDbType.BigInt).Value = orderlineID;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override InventoryDetails.ListInventoryDetails GetInventoriesAuditID(long auditID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.LMID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) "
                    + " WHERE (LocationID IS NOT NULL) "
                    + " AND Status NOT IN ('Cancelled') AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                    + " AND AuditID = @AuditID)"
                    + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@AuditID", SqlDbType.BigInt).Value = auditID;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     2-June-2011   James               Add custom kit function
        internal override InventoryDetails.ListInventoryDetails GetInventoriesProductSupplimentIDWithCustomKit(long productSupplimentID, long warehouseSupplID, int Qty, bool isReservedQtyIncluded, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                if (productSupplimentID < 0)
                {
                    productSupplimentID = productSupplimentID * -1;
                }

                string WhrQty = "";
                if (isReservedQtyIncluded)
                    WhrQty = " AND (isnull(WMS_Inventory.Quantity,0) + isnull(WMS_Inventory.ReservedQuantity,0) >= @Quantity)";
                else
                    WhrQty = " AND (isnull(WMS_Inventory.Quantity,0)>= @Quantity)";

                string joinCnd = "";
                string joinWhereCnd = "";

                if (sortExpression.Equals("SOPICKUPINVENTORY_SPECIALQUERY"))
                {
                    sortExpression = "WMS_Inventory.ExpiryDate ASC";
                    joinCnd = " LEFT OUTER JOIN  WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId ";
                    joinWhereCnd = @" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND "
                        + "WMS_Inventory.Status NOT IN ('Kitted', 'Unkitted', 'Unpacked', 'Reverted_StockTransfer') AND ";
                }

                if (sortExpression.Equals("SOPICKUPINVENTORY_SPECIALQUERY_StockType"))
                {
                    sortExpression = "WMS_Inventory.ExpiryDate ASC";
                    joinCnd = " LEFT OUTER JOIN  WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId ";
                    joinWhereCnd = @" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND "
                        + "WMS_Inventory.Status NOT IN ('Kitted', 'Unkitted', 'Unpacked', 'Reverted_StockTransfer') AND "
                        + " AND (WMS_Inventory.StockTypeID =" + pageSize.ToString() + ")) ";

                    pageSize = System.Int32.MaxValue / 2;
                }

                if (sortExpression.Equals("SOPICKUPINVENTORY_SPECIALQUERY_Location"))
                {
                    sortExpression = "WMS_Inventory.ExpiryDate ASC";
                    joinCnd = " LEFT OUTER JOIN  WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId ";
                    joinWhereCnd = @" ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND "
                        + "WMS_Inventory.Status NOT IN ('Kitted', 'Unkitted', 'Unpacked', 'Reverted_StockTransfer') AND "
                        + " AND (WMS_Inventory.LocationID =" + pageSize.ToString() + ")) ";

                    pageSize = System.Int32.MaxValue / 2;
                }


                if (sortExpression != "")
                {
                    if (!sortExpression.Contains("WMS_Inventory"))
                    {
                        sortExpression = "WMS_Inventory." + sortExpression;
                    }
                }

                string SQLOrderBy = string.Format("SELECT WMS_Inventory.*, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.LMID DESC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                     + " AS RowNum FROM dbo.WMS_Inventory WITH(NOLOCK) " + joinCnd + " WHERE " + joinWhereCnd + "(WMS_Inventory.LocationID IS NOT NULL) "
                     + " AND LMID IN ( SELECT DISTINCT LMID FROM dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE dbo.WMS_CustomKitFGTrans.IsActive = @IsActive) "
                     + " AND WMS_Inventory.Status!='Cancelled' AND WMS_Inventory.productsupplimentid = @ProductSupplimentID AND WMS_Inventory.WarehouseSupplimentID=@WarehouseSupplimentID AND WMS_Inventory.Quantity >0 " + WhrQty + " )"
                     + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = 1;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = Qty;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }
        //     End Revisions -------------------------------------------------------------


        /// <summary>
        /// Returns the total number of InventoryDetails by ProductSupplimentID
        /// </summary>
        internal override int GetInventoriesProductSupplimentIDCount(Int64 productsupplimentid, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string sql = "";

                if (!CheckOnlyAvailableInventory)
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where  (LocationID IS NOT NULL) AND  productsupplimentid = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID";
                else
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where  (LocationID IS NOT NULL) AND productsupplimentid = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0)";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productsupplimentid;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        /// Returns the total number of InventoryDetails by ProductSupplimentID
        /// </summary>
        internal override int GetInventoriesProductSupplimentIDNewCount(Int64 productsupplimentid, Int64 warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string sql = "";

                if (!CheckOnlyAvailableInventory)
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where  (LocationID IS NOT NULL) AND  productsupplimentid = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID";
                else
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where  (LocationID IS NOT NULL) AND productsupplimentid = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0)";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productsupplimentid;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override int GetInventoriesProductSupplimentIDCount(long productSupplimentID, long warehouseSupplID, int Qty, bool isReservedQtyIncluded, bool isSpecialCase)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {

                string sql = "";
                if (!isSpecialCase)
                {
                    if (!isReservedQtyIncluded)
                        sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where  (LocationID IS NOT NULL) AND productsupplimentid = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID  AND (isnull(Quantity,0)>= @Quantity)";
                    else
                        sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where  (LocationID IS NOT NULL) AND productsupplimentid = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) > @Quantity)";
                }
                else
                {
                    bool isRepOffice = false;
                    if (productSupplimentID < 0)
                    {
                        isRepOffice = true;
                        productSupplimentID = productSupplimentID * -1;
                    }

                    if (!isReservedQtyIncluded)
                    {
                        //                        sql = string.Format(@"SELECT COUNT(*) AS cnt FROM  WMS_Inventory WITH (NOLOCK) LEFT OUTER JOIN   WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId
                        //                        WHERE  (WMS_Inventory.LocationID IS NOT NULL) AND (WMS_Inventory.ProductSupplimentID = 1) AND (WMS_Inventory.WarehouseSupplimentID = 1) AND 
                        //                        ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer') )  AND (isnull(WMS_Inventory.Quantity,0)>= @Quantity) {0}", isRepOffice ? "  AND  WMS_StockType.StockType='RepOffice Pickup'" : "  AND  WMS_StockType.StockType<>'RepOffice Pickup'"); ;

                        sql = @"SELECT COUNT(*) AS cnt FROM  WMS_Inventory WITH (NOLOCK) LEFT OUTER JOIN   WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId " +
                        " WHERE  (WMS_Inventory.LocationID IS NOT NULL) AND (WMS_Inventory.ProductSupplimentID = 1) AND (WMS_Inventory.WarehouseSupplimentID = 1) AND " +
                        " ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') " +
                        " AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer') )  AND (isnull(WMS_Inventory.Quantity,0)>= @Quantity) ";
                    }
                    else
                    {
                        //                        sql = string.Format(@"SELECT COUNT(*) AS cnt FROM  WMS_Inventory WITH (NOLOCK) LEFT OUTER JOIN   WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId
                        //                        WHERE  (WMS_Inventory.LocationID IS NOT NULL) AND (WMS_Inventory.ProductSupplimentID = 1) AND (WMS_Inventory.WarehouseSupplimentID = 1) AND 
                        //                        ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer'))
                        //                        AND (isnull(WMS_Inventory.Quantity,0) + isnull(WMS_Inventory.ReservedQuantity,0) > @Quantity) {0}", isRepOffice ? "  AND WMS_StockType.StockType='RepOffice Pickup' " : "  AND  WMS_StockType.StockType<>'RepOffice Pickup' "); ;

                        sql = @"SELECT COUNT(*) AS cnt FROM  WMS_Inventory WITH (NOLOCK) LEFT OUTER JOIN   WMS_StockType ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId " +
                            " WHERE  (WMS_Inventory.LocationID IS NOT NULL) AND (WMS_Inventory.ProductSupplimentID = 1) AND (WMS_Inventory.WarehouseSupplimentID = 1) AND " +
                            " ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') " +
                            " AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer')) " +
                            " AND (isnull(WMS_Inventory.Quantity,0) + isnull(WMS_Inventory.ReservedQuantity,0) > @Quantity) ";
                    }
                }

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = Qty;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override int GetCurrentAvailableProductQty(long productSupplimentID, long warehouseSupplID, bool isReservedQtyIncluded, bool isSOPickup)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string sql = "";

                // to pick the stock for RepOffice We receive the ProductID as Negative Value, So multiply with -1 to get Actual ProductID
                bool isRepOffice = false;
                if (productSupplimentID < 0)
                {
                    isRepOffice = true;
                    productSupplimentID = productSupplimentID * -1;
                }

                int result = 0;

                if (isSOPickup || isRepOffice)
                {
                    //cmd.CommandText = "SELECT ISNULL(SUM(Quantity),0) FROM WMS_Inventory WITH(NOLOCK) where ProductSupplimentID = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID AND (Status = 'Unkitted' OR Status='Kitted') ";
                    //ret = this.ExecuteScalar(cmd);
                    //if (ret != DBNull.Value)
                    //    if (ret != null)
                    //        result -= Convert.ToInt32(ret);

                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = cn;
                    //                    cmd.CommandText = String.Format(@"SELECT ISNULL(SUM(WMS_Inventory.Quantity), 0) AS QTY FROM  WMS_Inventory WITH (NOLOCK) LEFT OUTER JOIN  WMS_StockType 
                    //                                        ON WMS_Inventory.StockTypeID = WMS_StockType.StockTypeId WHERE ((WMS_StockType.isAllowPicking = 1) OR (WMS_Inventory.StockTypeID  IS NULL)) AND ((WMS_Inventory.Status <> 'Cancelled') AND (WMS_Inventory.Status <> 'Unkitted') AND (WMS_Inventory.Status<>'Kitted') AND (WMS_Inventory.Status<>'Unpacked') AND (WMS_Inventory.Status<>'Reverted_StockTransfer') ) 
                    //                                        AND WMS_Inventory.ProductSupplimentID = @productsupplimentid AND WMS_Inventory.WarehouseSupplimentID=@WarehouseSupplimentID {0}", isRepOffice ? " AND WMS_StockType.StockType='RepOffice Pickup'" : "  AND WMS_StockType.StockType<>'RepOffice Pickup'");

                    cmd.CommandText = @"select isnull(sum(wms_inventory.quantity), 0) as qty from  wms_inventory with (nolock) left outer join  wms_stocktype " +
                        "on wms_inventory.stocktypeid = wms_stocktype.stocktypeid where ((wms_stocktype.isallowpicking = 1) or (wms_inventory.stocktypeid  is null)) " +
                        " and ((wms_inventory.status <> 'cancelled') and (wms_inventory.status <> 'unkitted') and (wms_inventory.status<>'kitted') and (wms_inventory.status<>'unpacked') " +
                        " and (wms_inventory.status<>'reverted_stocktransfer') ) " +
                        " and wms_inventory.productsupplimentid = @productsupplimentid and wms_inventory.warehousesupplimentid=@warehousesupplimentid ";

                    cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;
                    cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;

                    cn.Open();
                    result = Convert.ToInt32(this.ExecuteScalar(cmd));
                }
                else
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = cn;

                    if (isReservedQtyIncluded)
                        cmd.CommandText = "WMS_SP_SELECT_GetCurrentAvailableProductQtyAndIsReservedQtyIncluded";
                    else
                        cmd.CommandText = "WMS_SP_SELECT_GetCurrentAvailableProductQtyAndNoReservedQtyIncluded";

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;
                    cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                    cn.Open();
                    result = Convert.ToInt32(this.ExecuteScalar(cmd));

                    //if (!isReservedQtyIncluded)
                    //    sql = "SELECT ISNULL(Qty,0) FROM vw_Product_Inventory WITH(NOLOCK) where ProductSupplimentID = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID  ";
                    //else
                    //    sql = "SELECT ISNULL(Qty + Reserved,0) FROM vw_Product_Inventory WITH(NOLOCK) where ProductSupplimentID = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID ";


                    //SqlCommand cmd = new SqlCommand(sql, cn);
                    //cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;
                    //cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                    //cn.Open();
                    //result = Convert.ToInt32(this.ExecuteScalar(cmd));
                }

                return result;
            }
        }

        internal override int GetCurrentAvailableReserveProductQty(long productSupplimentID, long warehouseSupplID, string status)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string statusSQL = "";
                if (!String.IsNullOrEmpty(status))
                    statusSQL = " AND Status=@Status ";

                string sql = "SELECT ISNULL(SUM(ReservedQuantity),0) FROM WMS_Inventory WITH(NOLOCK) inner join wms_stocktype with(nolock) on wms_inventory.stocktypeid=wms_stocktype.stocktypeid where wms_inventory.status !='Cancelled' and wms_stocktype.stocktype!='SubContract Issue' and  ProductSupplimentID = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID " + statusSQL;


                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                if (!String.IsNullOrEmpty(status))
                    cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;

                cn.Open();
                object ret = this.ExecuteScalar(cmd);

                int result = 0;
                if (ret != DBNull.Value)
                    if (ret != null)
                        result = (int)this.ExecuteScalar(cmd);

                return result;
            }
        }

        internal override int GetCurrentAvailableReserveProductSubContractQty(long productSupplimentID, long warehouseSupplID, string status, string stocktype)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string statusSQL = "";
                if (!String.IsNullOrEmpty(status))
                    statusSQL = " AND Status=@Status ";

                string sql = "SELECT ISNULL(SUM(ReservedQuantity),0) FROM WMS_Inventory WITH(NOLOCK) inner join wms_stocktype on wms_inventory.stocktypeid=wms_stocktype.stocktypeid where wms_inventory.status!='Cancelled' and wms_stocktype.stocktype=@StockType and ProductSupplimentID = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID " + statusSQL;


                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                cmd.Parameters.Add("@StockType", SqlDbType.VarChar).Value = stocktype;
                if (!String.IsNullOrEmpty(status))
                    cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;

                cn.Open();
                object ret = this.ExecuteScalar(cmd);

                int result = 0;
                if (ret != DBNull.Value)
                    if (ret != null)
                        result = (int)this.ExecuteScalar(cmd);

                return result;
            }
        }

        internal override int GetInventory4Report(long productSupplimentID, long warehouseSupplID, bool? isReservedQtyIncluded, string lotNo, string batchNo, string status)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {


                string sql = "";
                if (!isReservedQtyIncluded.HasValue)
                    sql = "SELECT ISNULL(SUM(ReservedQuantity + Quantity),0) FROM WMS_Inventory WITH(NOLOCK) inner join wms_stocktype  WITH(NOLOCK) on wms_inventory.stocktypeid=wms_stocktype.stocktypeid where wms_inventory.status !='Cancelled' and wms_stocktype.stocktype!=@StockType and ProductSupplimentID = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID ";
                else if (isReservedQtyIncluded.Value)
                    sql = "SELECT ISNULL(SUM(ReservedQuantity),0) FROM WMS_Inventory WITH(NOLOCK) inner join wms_stocktype  WITH(NOLOCK) on wms_inventory.stocktypeid=wms_stocktype.stocktypeid where  wms_inventory.status !='Cancelled' and wms_stocktype.stocktype!=@StockType and ProductSupplimentID = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID ";
                else if (!isReservedQtyIncluded.Value)
                    sql = "SELECT ISNULL(SUM(Quantity),0) FROM WMS_Inventory WITH(NOLOCK) inner join wms_stocktype WITH(NOLOCK) on wms_inventory.stocktypeid=wms_stocktype.stocktypeid where  wms_inventory.status !='Cancelled' and wms_stocktype.stocktype!=@StockType and ProductSupplimentID = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID ";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;

                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                cmd.Parameters.Add("@StockType", SqlDbType.VarChar).Value = "SubContract Issue";
                if (!String.IsNullOrEmpty(status))
                {
                    cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                    sql += " AND Status=@Status ";
                }

                if (!String.IsNullOrEmpty(batchNo))
                {
                    cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = batchNo;
                    sql += " AND BatchNo=@BatchNo ";
                }

                if (!String.IsNullOrEmpty(lotNo))
                {
                    cmd.Parameters.Add("@LotNo", SqlDbType.VarChar).Value = lotNo;
                    sql += " AND LotNo=@LotNo ";
                }

                cmd.CommandText = sql;

                cn.Open();
                object ret = this.ExecuteScalar(cmd);

                int result = 0;
                if (ret != DBNull.Value)
                    if (ret != null)
                        result = Convert.ToInt32(ret);

                return result;
            }
        }

        internal override int GetInventory4ReportSubContract(long productSupplimentID, long warehouseSupplID, bool? isReservedQtyIncluded, string lotNo, string batchNo, string status, string stocktype)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {


                string sql = "";
                if (!isReservedQtyIncluded.HasValue)
                    sql = "SELECT ISNULL(SUM(ReservedQuantity + Quantity),0) FROM WMS_Inventory WITH(NOLOCK) inner join wms_stocktype with(nolock) on wms_inventory.stocktypeid=wms_stocktype.stocktypeid where ProductSupplimentID = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID And wms_stocktype.stocktype=@stocktype";
                else if (isReservedQtyIncluded.Value)
                    sql = "SELECT ISNULL(SUM(ReservedQuantity),0) FROM WMS_Inventory WITH(NOLOCK) inner join wms_stocktype with(nolock) on wms_inventory.stocktypeid=wms_stocktype.stocktypeid where ProductSupplimentID = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID And wms_stocktype.stocktype=@stocktype";
                else if (!isReservedQtyIncluded.Value)
                    sql = "SELECT ISNULL(SUM(Quantity),0) FROM WMS_Inventory WITH(NOLOCK) inner join wms_stocktype with(nolock) on wms_inventory.stocktypeid=wms_stocktype.stocktypeid where ProductSupplimentID = @productsupplimentid AND WarehouseSupplimentID=@WarehouseSupplimentID And wms_stocktype.stocktype=@stocktype";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;

                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                cmd.Parameters.Add("@stocktype", SqlDbType.VarChar).Value = stocktype;
                if (!String.IsNullOrEmpty(status))
                {
                    cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                    sql += " AND Status=@Status ";
                }

                if (!String.IsNullOrEmpty(batchNo))
                {
                    cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = batchNo;
                    sql += " AND BatchNo=@BatchNo ";
                }

                if (!String.IsNullOrEmpty(lotNo))
                {
                    cmd.Parameters.Add("@LotNo", SqlDbType.VarChar).Value = lotNo;
                    sql += " AND LotNo=@LotNo ";
                }

                cmd.CommandText = sql;

                cn.Open();
                object ret = this.ExecuteScalar(cmd);

                int result = 0;
                if (ret != DBNull.Value)
                    if (ret != null)
                        result = Convert.ToInt32(ret);

                return result;
            }
        }

        internal override ProductSupplimentDetails.ListProductSupplimentDetails GetProductInventory4Report(long? productSupplimentID, long warehouseSupplID, string lotNo, string batchNo, string status)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string sql = "SELECT DISTINCT(ProductSupplimentID) FROM WMS_Inventory WITH(NOLOCK) where WarehouseSupplimentID=@WarehouseSupplimentID ";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;

                if (productSupplimentID.HasValue)
                {
                    cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;
                    sql += " AND  ProductSupplimentID = @productsupplimentid ";
                }

                if (!String.IsNullOrEmpty(status))
                {
                    cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                    sql += " AND Status=@Status ";
                }

                if (!String.IsNullOrEmpty(batchNo))
                {
                    cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = batchNo;
                    sql += " AND BatchNo=@BatchNo ";
                }

                if (!String.IsNullOrEmpty(lotNo))
                {
                    cmd.Parameters.Add("@LotNo", SqlDbType.VarChar).Value = lotNo;
                    sql += " AND LotNo=@LotNo ";
                }

                cmd.CommandText = "SELECT  [ProductSupplimentID],[ProductID],[ProductDesc],[CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3]  ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate] FROM WMS_ProductSuppliment WITH(NOLOCK) WHERE ProductSupplimentID IN (" + sql + ")";


                cn.Open();
                return this.GetProductSupplimentCollectionFromReader(ExecuteReader(cmd));

            }
        }

        internal override int GetInventoriesCount(long locationFrom, long locationTo, long warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string sql = "";

                if (!CheckOnlyAvailableInventory)
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where  (LocationID IS NOT NULL) AND WarehouseSupplimentID=@WarehouseSupplimentID AND (locationid between @LocationID1 AND @LocationID2) ";
                else
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where (LocationID IS NOT NULL) AND  WarehouseSupplimentID=@WarehouseSupplimentID  AND (locationid between @LocationID1 AND @LocationID2) AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0)";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                cmd.Parameters.Add("@LocationID1", SqlDbType.BigInt).Value = locationFrom;
                cmd.Parameters.Add("@LocationID2", SqlDbType.BigInt).Value = locationTo;


                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override int GetInventoriesCount(long warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string sql = "";

                if (!CheckOnlyAvailableInventory)
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where (LocationID IS NOT NULL) AND WarehouseSupplimentID=@WarehouseSupplimentID";
                else
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where (LocationID IS NOT NULL) AND WarehouseSupplimentID=@WarehouseSupplimentID AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0)";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override int GetInventoriesStockTypeIDCount(int stockTypeId, long warehouseSupplID, bool CheckOnlyAvailableInventory)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string sql = "";

                if (!CheckOnlyAvailableInventory)
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where  stocktypeid = @stocktypeid AND WarehouseSupplimentID=@WarehouseSupplimentID";
                else
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where  stocktypeid = @stocktypeid AND WarehouseSupplimentID=@WarehouseSupplimentID AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0)";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplID;
                cmd.Parameters.Add("@StockTypeID", SqlDbType.Int).Value = stockTypeId;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override int GetInventoriesOrderlineIDCount(Int64 orderlineID, bool CheckOnlyAvailableInventory)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string sql = "";
                if (CheckOnlyAvailableInventory)
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where OrderlineID = @OrderlineID  AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0)";
                else
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where OrderlineID = @OrderlineID";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.Add("@OrderlineID", SqlDbType.BigInt).Value = orderlineID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        /// Returns the total number of InventoryDetails by AuditID
        /// </summary>
        internal override int GetInventoriesAuditIDCount(Int64 auditID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where AuditID = @AuditID"), cn);
                cmd.Parameters.Add("@AuditID", SqlDbType.BigInt).Value = auditID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override bool UpdateInventory(int updatableQty, int updatableReservdQty, string LMID, int UserID, DateTime UpdateTime)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_Inventory SET Quantity = Quantity + @Quantity, ReservedQuantity = ReservedQuantity + @ReservedQuantity, UpdatedBy = @UpdatedBy, Updatedate = @Updatedate WHERE lMID = @LMID", cn);
                cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = LMID;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = updatableQty;
                cmd.Parameters.Add("@ReservedQuantity", SqlDbType.Int).Value = updatableReservdQty;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = UserID;
                cmd.Parameters.Add("@Updatedate", SqlDbType.DateTime).Value = UpdateTime;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }


        #endregion

        #region methods for OrderHeader


        internal override int GetWMSShipmentCount(DateTime ShipmentFrom, DateTime ShipmentTo, Int64? warehouseID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK)  WHERE (ShipmentDate BETWEEN @ShipmentDate1 AND @ShipmentDate2) AND OrderTypeID=2 AND SubOrderType=2  AND Status=6 ", cn);
                cmd.Parameters.Add("@ShipmentDate1", SqlDbType.DateTime).Value = ShipmentFrom;
                cmd.Parameters.Add("@ShipmentDate2", SqlDbType.DateTime).Value = ShipmentTo;
                if (warehouseID.HasValue)
                {
                    cmd.CommandText += "  AND WarehouseSupplimentID=@WarehouseSupplimentID";
                    cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseID;
                }
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override int GetOrderHeadersSubOrderType(long OrderHeaderID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT SubOrderType FROM WMS_OrderHeader WITH(NOLOCK)  WHERE (OrderHeaderID=@OrderHeaderID) ", cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = OrderHeaderID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        /// Returns a collection with all OrderHeaderDetails
        /// </summary>
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeaders4Putaway(Int64 WarehouseSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_OrderHeader WITH(NOLOCK) WHERE WMS_OrderHeader.OrderHeaderID IN (SELECT WMS_OrderHeader.OrderHeaderID  " +
                    " FROM WMS_OrderHeader INNER JOIN  WMS_OrderLine ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID	WHERE ISNULL(WMS_OrderLine.PutAwayQuantity,0) < ISNULL(WMS_OrderLine.QCQty,0) AND (WMS_OrderHeader.OrderTypeID=1) AND (WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID) Group By WMS_OrderHeader.OrderHeaderID)", cn);

                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = WarehouseSupplimentID;
                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));

            }
        }

        /// <summary>
        /// Returns a collection with all OrderHeaderDetails
        /// </summary>
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeaders(string qNDBOrderNo, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderHeader.OrderHeaderID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_OrderHeader WITH(NOLOCK) WHERE QNDBOrderNo=@QNDBOrderNo) AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@QNDBOrderNo", SqlDbType.VarChar).Value = qNDBOrderNo;
                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        internal override int GetOrderHeadersCount(string qNDBOrderNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK)  WHERE QNDBOrderNo=@QNDBOrderNo", cn);
                cmd.Parameters.Add("@QNDBOrderNo", SqlDbType.VarChar).Value = qNDBOrderNo;
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeaders(string qNDBOrderNo, long? warehouseSupplimentID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderHeader.OrderHeaderID ASC");
                string Sql = "";

                if (warehouseSupplimentID.HasValue)
                    Sql = "SELECT * FROM (" + SQLOrderBy + ") "
                        + "AS RowNum FROM WMS_OrderHeader WITH(NOLOCK)  WHERE QNDBOrderNo=@QNDBOrderNo AND WarehouseSupplimentID=@WarehouseSupplimentID) AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";
                else
                    Sql = "SELECT * FROM (" + SQLOrderBy + ") "
                       + "AS RowNum FROM WMS_OrderHeader WITH(NOLOCK) WHERE QNDBOrderNo=@QNDBOrderNo AND (WarehouseSupplimentID IS NULL)) AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";


                SqlCommand cmd = new SqlCommand(Sql, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@QNDBOrderNo", SqlDbType.VarChar).Value = qNDBOrderNo;
                if (warehouseSupplimentID.HasValue)
                    cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override int GetOrderHeadersCount(string qNDBOrderNo, long? warehouseSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string Sql = "";

                if (warehouseSupplimentID.HasValue)
                    Sql = "SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK)  WHERE QNDBOrderNo=@QNDBOrderNo AND WarehouseSupplimentID=@WarehouseSupplimentID";
                else
                    Sql = "SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK)  WHERE QNDBOrderNo=@QNDBOrderNo AND (WarehouseSupplimentID IS NULL)";

                SqlCommand cmd = new SqlCommand(Sql, cn);
                cmd.Parameters.Add("@QNDBOrderNo", SqlDbType.VarChar).Value = qNDBOrderNo;
                if (warehouseSupplimentID.HasValue)
                    cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override string GetComboShipNoList(decimal ShipNo, long warehouseSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("GetComboShipNoList", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = ShipNo;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;

                cn.Open();
                return this.ExecuteScalar(cmd).ToString();
            }
        }

        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeaders(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string whereOrdertype = "";
                if (orderTypeID.HasValue)
                    whereOrdertype = " AND (WMS_OrderHeader.OrderTypeID=@OrderTypeID)";

                string WhrQNDBOrderNo = "";
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    WhrQNDBOrderNo = " AND (WMS_OrderHeader.QNDBOrderNo=@QNDBOrderNo)";

                string whereOrderNo = "";
                if (!String.IsNullOrEmpty(OrderNo))
                    whereOrderNo = " AND (WMS_OrderHeader.OrderNo=@OrderNo)";

                string whereSubOrdertype = "";
                if (subOrderTypeID.HasValue)
                    whereSubOrdertype = " AND (WMS_OrderHeader.SubOrderType=@SubOrderTypeID)";

                string statusCond = "";
                string batchlotcond = "";

                if (statusID.HasValue)
                {
                    if (statusID.Value == 111)
                    {
                        batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                        statusCond = " AND WMS_OrderLine.Status='Received'";
                    }
                    else if (statusID.Value == 112)
                    {
                        batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                        statusCond = " AND WMS_OrderLine.Status='QCCompleted'";
                    }
                    else
                        statusCond = " AND WMS_OrderHeader.status = @Status ";
                }
                else
                    statusCond = " AND WMS_OrderHeader.status <> 10 ";

                string CustomerReferenceCond = "";
                if (!String.IsNullOrEmpty(CustomerReference))
                    CustomerReferenceCond = " AND WMS_OrderHeader.CustomerReference=@CustomerReference ";

                string DocumentReferenceCond = "";
                if (!String.IsNullOrEmpty(DocumentReference))
                    DocumentReferenceCond = " AND WMS_OrderHeader.DocumentReference=@DocumentReference ";

                string ExternalReferenceCond = "";
                if (!String.IsNullOrEmpty(ExternalReference))
                    ExternalReferenceCond = " AND WMS_OrderHeader.ExternalReference=@ExternalReference ";

                string ForwardOrderRefCond = "";
                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    ForwardOrderRefCond = " AND WMS_OrderHeader.ForwardOrderRef=@ForwardOrderRef ";

                string fromDates = "";
                if (fromDate.HasValue && toDate.HasValue)
                    fromDates = " AND (WMS_OrderHeader.OrderDate Between @FromDate AND @ToDate) ";


                string batchcond = "";
                if (!String.IsNullOrEmpty(BatchNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    batchcond = " AND WMS_OrderLine.BatchNo='" + BatchNo + "' ";
                }

                string lotcond = "";
                if (!String.IsNullOrEmpty(LotNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    lotcond = " AND WMS_OrderLine.LotNo='" + LotNo + "' ";
                }



                string SQLString = "SELECT WMS_OrderHeader.* FROM WMS_OrderHeader WITH(NOLOCK) " + batchlotcond + " where (WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID)  " + statusCond + whereOrdertype + whereSubOrdertype + WhrQNDBOrderNo + whereOrderNo + fromDates + CustomerReferenceCond + ExternalReferenceCond + ForwardOrderRefCond + DocumentReferenceCond + batchcond + lotcond;

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;

                if (statusID.HasValue)
                    if (statusID.Value != 111 && statusID.Value != 112)
                        cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;

                if (orderTypeID.HasValue)
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;
                if (subOrderTypeID.HasValue)
                    cmd.Parameters.Add("@SubOrderTypeID", SqlDbType.Int).Value = subOrderTypeID;
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    cmd.Parameters.Add("QNDBOrderNo", SqlDbType.VarChar).Value = QNDBOrderNo;

                if (!String.IsNullOrEmpty(OrderNo))
                    cmd.Parameters.Add("OrderNo", SqlDbType.VarChar).Value = OrderNo;

                if (fromDate.HasValue && toDate.HasValue)
                {
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate;
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate;
                }

                if (!String.IsNullOrEmpty(CustomerReference))
                    cmd.Parameters.Add("@CustomerReference", SqlDbType.VarChar).Value = CustomerReference;

                if (!String.IsNullOrEmpty(DocumentReference))
                    cmd.Parameters.Add("@DocumentReference", SqlDbType.VarChar).Value = DocumentReference;

                if (!String.IsNullOrEmpty(ExternalReference))
                    cmd.Parameters.Add("@ExternalReference", SqlDbType.VarChar).Value = ExternalReference;

                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = ForwardOrderRef;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersPO(byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string whereOrdertype = "";
                if (orderTypeID.HasValue)
                    whereOrdertype = " AND (WMS_OrderHeader.OrderTypeID=@OrderTypeID)";

                string WhrQNDBOrderNo = "";
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    WhrQNDBOrderNo = " AND (WMS_OrderHeader.QNDBOrderNo=@QNDBOrderNo)";

                string whereOrderNo = "";
                if (!String.IsNullOrEmpty(OrderNo))
                    whereOrderNo = " AND (WMS_OrderHeader.OrderNo=@OrderNo)";

                string whereSubOrdertype = "";
                if (subOrderTypeID.HasValue)
                    whereSubOrdertype = " AND (WMS_OrderHeader.SubOrderType=@SubOrderTypeID)";

                string statusCond = "";
                string batchlotcond = "";

                if (statusID.HasValue)
                {
                    if (statusID.Value == 111)
                    {
                        batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                        statusCond = " AND WMS_OrderLine.Status='Received'";
                    }
                    else
                        statusCond = " AND WMS_OrderHeader.status = @Status ";
                }
                else
                    statusCond = " AND WMS_OrderHeader.status <> 10 ";

                string CustomerReferenceCond = "";
                if (!String.IsNullOrEmpty(CustomerReference))
                    CustomerReferenceCond = " AND WMS_OrderHeader.CustomerReference=@CustomerReference ";

                string DocumentReferenceCond = "";
                if (!String.IsNullOrEmpty(DocumentReference))
                    DocumentReferenceCond = " AND WMS_OrderHeader.DocumentReference=@DocumentReference ";

                string ExternalReferenceCond = "";
                if (!String.IsNullOrEmpty(ExternalReference))
                    ExternalReferenceCond = " AND WMS_OrderHeader.ExternalReference=@ExternalReference ";

                string ForwardOrderRefCond = "";
                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    ForwardOrderRefCond = " AND WMS_OrderHeader.ForwardOrderRef=@ForwardOrderRef ";

                string fromDates = "";
                if (fromDate.HasValue && toDate.HasValue)
                    fromDates = " AND (WMS_OrderHeader.OrderDate Between @FromDate AND @ToDate) ";


                string batchcond = "";
                if (!String.IsNullOrEmpty(BatchNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    batchcond = " AND WMS_OrderLine.BatchNo='" + BatchNo + "' ";
                }

                string lotcond = "";
                if (!String.IsNullOrEmpty(LotNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    lotcond = " AND WMS_OrderLine.LotNo='" + LotNo + "' ";
                }



                string SQLString = "SELECT WMS_OrderHeader.* FROM WMS_OrderHeader WITH(NOLOCK) " + batchlotcond + " where (WMS_OrderHeader.WarehouseSupplimentID=WMS_OrderHeader.WarehouseSupplimentID)  " + statusCond + whereOrdertype + whereSubOrdertype + WhrQNDBOrderNo + whereOrderNo + fromDates + CustomerReferenceCond + ExternalReferenceCond + ForwardOrderRefCond + DocumentReferenceCond + batchcond + lotcond;

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                //cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;

                if (statusID.HasValue)
                    if (statusID.Value != 111)
                        cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;

                if (orderTypeID.HasValue)
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;
                if (subOrderTypeID.HasValue)
                    cmd.Parameters.Add("@SubOrderTypeID", SqlDbType.Int).Value = subOrderTypeID;
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    cmd.Parameters.Add("QNDBOrderNo", SqlDbType.VarChar).Value = QNDBOrderNo;

                if (!String.IsNullOrEmpty(OrderNo))
                    cmd.Parameters.Add("OrderNo", SqlDbType.VarChar).Value = OrderNo;

                if (fromDate.HasValue && toDate.HasValue)
                {
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate;
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate;
                }

                if (!String.IsNullOrEmpty(CustomerReference))
                    cmd.Parameters.Add("@CustomerReference", SqlDbType.VarChar).Value = CustomerReference;

                if (!String.IsNullOrEmpty(DocumentReference))
                    cmd.Parameters.Add("@DocumentReference", SqlDbType.VarChar).Value = DocumentReference;

                if (!String.IsNullOrEmpty(ExternalReference))
                    cmd.Parameters.Add("@ExternalReference", SqlDbType.VarChar).Value = ExternalReference;

                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = ForwardOrderRef;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeaders1(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string whereOrdertype = "";
                if (orderTypeID.HasValue)
                    whereOrdertype = " AND (WMS_OrderHeader.OrderTypeID=@OrderTypeID)";

                string WhrQNDBOrderNo = "";
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    WhrQNDBOrderNo = " AND (WMS_OrderHeader.QNDBOrderNo=@QNDBOrderNo)";

                string whereOrderNo = "";
                if (!String.IsNullOrEmpty(OrderNo))
                    whereOrderNo = " AND (WMS_OrderHeader.OrderNo=@OrderNo)";

                string whereSubOrdertype = "";
                if (subOrderTypeID.HasValue)
                    whereSubOrdertype = " AND (WMS_OrderHeader.SubOrderType=@SubOrderTypeID)";

                string statusCond = "";
                string batchlotcond = "";

                if (statusID.HasValue)
                {
                    if (statusID.Value == 111)
                    {
                        batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                        statusCond = " AND WMS_OrderLine.Status='Received'";
                    }
                    else
                        statusCond = " AND WMS_OrderHeader.status = @Status ";
                }
                else
                    statusCond = " AND WMS_OrderHeader.status <> 10 ";

                string CustomerReferenceCond = "";
                if (!String.IsNullOrEmpty(CustomerReference))
                    CustomerReferenceCond = " AND WMS_OrderHeader.CustomerReference=@CustomerReference ";

                string DocumentReferenceCond = "";
                if (!String.IsNullOrEmpty(DocumentReference))
                    DocumentReferenceCond = " AND WMS_OrderHeader.DocumentReference=@DocumentReference ";

                string ExternalReferenceCond = "";
                if (!String.IsNullOrEmpty(ExternalReference))
                    ExternalReferenceCond = " AND WMS_OrderHeader.ExternalReference=@ExternalReference ";

                string ForwardOrderRefCond = "";
                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    ForwardOrderRefCond = " AND WMS_OrderHeader.ForwardOrderRef=@ForwardOrderRef ";

                string fromDates = "";
                if (fromDate.HasValue && toDate.HasValue)
                    fromDates = " AND (WMS_OrderHeader.OrderDate Between @FromDate AND @ToDate) ";


                string batchcond = "";
                if (!String.IsNullOrEmpty(BatchNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    batchcond = " AND WMS_OrderLine.BatchNo='" + BatchNo + "' ";
                }

                string lotcond = "";
                if (!String.IsNullOrEmpty(LotNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    lotcond = " AND WMS_OrderLine.LotNo='" + LotNo + "' ";
                }



                string SQLString = "SELECT WMS_OrderHeader.* FROM WMS_OrderHeader WITH(NOLOCK) " + batchlotcond + " where (WMS_OrderHeader.SubOrderType != 17) and (WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID)  " + statusCond + whereOrdertype + whereSubOrdertype + WhrQNDBOrderNo + whereOrderNo + fromDates + CustomerReferenceCond + ExternalReferenceCond + ForwardOrderRefCond + DocumentReferenceCond + batchcond + lotcond;

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;

                if (statusID.HasValue)
                    if (statusID.Value != 111)
                        cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;

                if (orderTypeID.HasValue)
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;
                if (subOrderTypeID.HasValue)
                    cmd.Parameters.Add("@SubOrderTypeID", SqlDbType.Int).Value = subOrderTypeID;
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    cmd.Parameters.Add("QNDBOrderNo", SqlDbType.VarChar).Value = QNDBOrderNo;

                if (!String.IsNullOrEmpty(OrderNo))
                    cmd.Parameters.Add("OrderNo", SqlDbType.VarChar).Value = OrderNo;

                if (fromDate.HasValue && toDate.HasValue)
                {
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate;
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate;
                }

                if (!String.IsNullOrEmpty(CustomerReference))
                    cmd.Parameters.Add("@CustomerReference", SqlDbType.VarChar).Value = CustomerReference;

                if (!String.IsNullOrEmpty(DocumentReference))
                    cmd.Parameters.Add("@DocumentReference", SqlDbType.VarChar).Value = DocumentReference;

                if (!String.IsNullOrEmpty(ExternalReference))
                    cmd.Parameters.Add("@ExternalReference", SqlDbType.VarChar).Value = ExternalReference;

                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = ForwardOrderRef;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersSubContract4Reports(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string whereOrdertype = "";
                if (orderTypeID.HasValue)
                    whereOrdertype = " AND (WMS_OrderHeader.OrderTypeID=@OrderTypeID)";

                string WhrQNDBOrderNo = "";
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    WhrQNDBOrderNo = " AND (WMS_OrderHeader.QNDBOrderNo=@QNDBOrderNo)";

                string whereOrderNo = "";
                if (!String.IsNullOrEmpty(OrderNo))
                    whereOrderNo = " AND (WMS_OrderHeader.OrderNo=@OrderNo)";

                string whereSubOrdertype = "";
                if (subOrderTypeID.HasValue)
                    whereSubOrdertype = " AND (WMS_OrderHeader.SubOrderType=@SubOrderTypeID)";

                string statusCond = "";
                string batchlotcond = "";

                if (statusID.HasValue)
                {
                    if (statusID.Value == 111)
                    {
                        batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                        statusCond = " AND WMS_OrderLine.Status='Received'";
                    }
                    else
                        statusCond = " AND WMS_OrderHeader.status = @Status ";
                }
                else
                    statusCond = " AND WMS_OrderHeader.status <> 10 ";

                string CustomerReferenceCond = "";
                if (!String.IsNullOrEmpty(CustomerReference))
                    CustomerReferenceCond = " AND WMS_OrderHeader.CustomerReference=@CustomerReference ";

                string DocumentReferenceCond = "";
                if (!String.IsNullOrEmpty(DocumentReference))
                    DocumentReferenceCond = " AND WMS_OrderHeader.DocumentReference=@DocumentReference ";

                string ExternalReferenceCond = "";
                if (!String.IsNullOrEmpty(ExternalReference))
                    ExternalReferenceCond = " AND WMS_OrderHeader.ExternalReference=@ExternalReference ";

                string ForwardOrderRefCond = "";
                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    ForwardOrderRefCond = " AND WMS_OrderHeader.ForwardOrderRef=@ForwardOrderRef ";

                string fromDates = "";
                if (fromDate.HasValue && toDate.HasValue)
                    fromDates = " AND (WMS_OrderHeader.OrderDate Between @FromDate AND @ToDate) ";


                string batchcond = "";
                if (!String.IsNullOrEmpty(BatchNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    batchcond = " AND WMS_OrderLine.BatchNo='" + BatchNo + "' ";
                }

                string lotcond = "";
                if (!String.IsNullOrEmpty(LotNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    lotcond = " AND WMS_OrderLine.LotNo='" + LotNo + "' ";
                }



                string SQLString = "SELECT WMS_OrderHeader.* FROM WMS_OrderHeader WITH(NOLOCK) " + batchlotcond + " where (WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID)  " + statusCond + whereOrdertype + whereSubOrdertype + WhrQNDBOrderNo + whereOrderNo + fromDates + CustomerReferenceCond + ExternalReferenceCond + ForwardOrderRefCond + DocumentReferenceCond + batchcond + lotcond;

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;

                if (statusID.HasValue)
                    if (statusID.Value != 111)
                        cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;

                if (orderTypeID.HasValue)
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;
                if (subOrderTypeID.HasValue)
                    cmd.Parameters.Add("@SubOrderTypeID", SqlDbType.Int).Value = subOrderTypeID;
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    cmd.Parameters.Add("QNDBOrderNo", SqlDbType.VarChar).Value = QNDBOrderNo;

                if (!String.IsNullOrEmpty(OrderNo))
                    cmd.Parameters.Add("OrderNo", SqlDbType.VarChar).Value = OrderNo;

                if (fromDate.HasValue && toDate.HasValue)
                {
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate;
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate;
                }

                if (!String.IsNullOrEmpty(CustomerReference))
                    cmd.Parameters.Add("@CustomerReference", SqlDbType.VarChar).Value = CustomerReference;

                if (!String.IsNullOrEmpty(DocumentReference))
                    cmd.Parameters.Add("@DocumentReference", SqlDbType.VarChar).Value = DocumentReference;

                if (!String.IsNullOrEmpty(ExternalReference))
                    cmd.Parameters.Add("@ExternalReference", SqlDbType.VarChar).Value = ExternalReference;

                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = ForwardOrderRef;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersPOSubContract4Reports(byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string whereOrdertype = "";
                if (orderTypeID.HasValue)
                    whereOrdertype = " AND (WMS_OrderHeader.OrderTypeID=@OrderTypeID)";

                string WhrQNDBOrderNo = "";
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    WhrQNDBOrderNo = " AND (WMS_OrderHeader.QNDBOrderNo=@QNDBOrderNo)";

                string whereOrderNo = "";
                if (!String.IsNullOrEmpty(OrderNo))
                    whereOrderNo = " AND (WMS_OrderHeader.OrderNo=@OrderNo)";

                string whereSubOrdertype = "";
                if (subOrderTypeID.HasValue)
                    whereSubOrdertype = " AND (WMS_OrderHeader.SubOrderType=@SubOrderTypeID)";

                string statusCond = "";
                string batchlotcond = "";

                if (statusID.HasValue)
                {
                    if (statusID.Value == 111)
                    {
                        batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                        statusCond = " AND WMS_OrderLine.Status='Received'";
                    }
                    else
                        statusCond = " AND WMS_OrderHeader.status = @Status ";
                }
                else
                    statusCond = " AND WMS_OrderHeader.status <> 10 ";

                string CustomerReferenceCond = "";
                if (!String.IsNullOrEmpty(CustomerReference))
                    CustomerReferenceCond = " AND WMS_OrderHeader.CustomerReference=@CustomerReference ";

                string DocumentReferenceCond = "";
                if (!String.IsNullOrEmpty(DocumentReference))
                    DocumentReferenceCond = " AND WMS_OrderHeader.DocumentReference=@DocumentReference ";

                string ExternalReferenceCond = "";
                if (!String.IsNullOrEmpty(ExternalReference))
                    ExternalReferenceCond = " AND WMS_OrderHeader.ExternalReference=@ExternalReference ";

                string ForwardOrderRefCond = "";
                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    ForwardOrderRefCond = " AND WMS_OrderHeader.ForwardOrderRef=@ForwardOrderRef ";

                string fromDates = "";
                if (fromDate.HasValue && toDate.HasValue)
                    fromDates = " AND (WMS_OrderHeader.OrderDate Between @FromDate AND @ToDate) ";


                string batchcond = "";
                if (!String.IsNullOrEmpty(BatchNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    batchcond = " AND WMS_OrderLine.BatchNo='" + BatchNo + "' ";
                }

                string lotcond = "";
                if (!String.IsNullOrEmpty(LotNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    lotcond = " AND WMS_OrderLine.LotNo='" + LotNo + "' ";
                }



                string SQLString = "SELECT WMS_OrderHeader.* FROM WMS_OrderHeader WITH(NOLOCK) " + batchlotcond + " where (WMS_OrderHeader.WarehouseSupplimentID=WMS_OrderHeader.WarehouseSupplimentID)  " + statusCond + whereOrdertype + whereSubOrdertype + WhrQNDBOrderNo + whereOrderNo + fromDates + CustomerReferenceCond + ExternalReferenceCond + ForwardOrderRefCond + DocumentReferenceCond + batchcond + lotcond;

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                //cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;

                if (statusID.HasValue)
                    if (statusID.Value != 111)
                        cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;

                if (orderTypeID.HasValue)
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;
                if (subOrderTypeID.HasValue)
                    cmd.Parameters.Add("@SubOrderTypeID", SqlDbType.Int).Value = subOrderTypeID;
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    cmd.Parameters.Add("QNDBOrderNo", SqlDbType.VarChar).Value = QNDBOrderNo;

                if (!String.IsNullOrEmpty(OrderNo))
                    cmd.Parameters.Add("OrderNo", SqlDbType.VarChar).Value = OrderNo;

                if (fromDate.HasValue && toDate.HasValue)
                {
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate;
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate;
                }

                if (!String.IsNullOrEmpty(CustomerReference))
                    cmd.Parameters.Add("@CustomerReference", SqlDbType.VarChar).Value = CustomerReference;

                if (!String.IsNullOrEmpty(DocumentReference))
                    cmd.Parameters.Add("@DocumentReference", SqlDbType.VarChar).Value = DocumentReference;

                if (!String.IsNullOrEmpty(ExternalReference))
                    cmd.Parameters.Add("@ExternalReference", SqlDbType.VarChar).Value = ExternalReference;

                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = ForwardOrderRef;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOutStandingOrderHeaders4Reports(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string whereOrdertype = "";
                if (orderTypeID.HasValue)
                    whereOrdertype = " AND (WMS_OrderHeader.OrderTypeID=@OrderTypeID)";

                string WhrQNDBOrderNo = "";
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    WhrQNDBOrderNo = " AND (WMS_OrderHeader.QNDBOrderNo=@QNDBOrderNo)";

                string whereOrderNo = "";
                if (!String.IsNullOrEmpty(OrderNo))
                    whereOrderNo = " AND (WMS_OrderHeader.OrderNo=@OrderNo)";

                string whereSubOrdertype = "";
                if (subOrderTypeID.HasValue)
                    whereSubOrdertype = " AND (WMS_OrderHeader.SubOrderType=@SubOrderTypeID)";

                string statusCond = "";
                string batchlotcond = "";

                if (statusID.HasValue)
                {
                    if (statusID.Value == 111)
                    {
                        batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                        statusCond = " AND WMS_OrderLine.Status='Received'";
                    }
                    else
                        statusCond = " AND WMS_OrderHeader.status = @Status ";
                }
                else
                    statusCond = " AND WMS_OrderHeader.status <> 10 ";

                string CustomerReferenceCond = "";
                if (!String.IsNullOrEmpty(CustomerReference))
                    CustomerReferenceCond = " AND WMS_OrderHeader.CustomerReference=@CustomerReference ";

                string DocumentReferenceCond = "";
                if (!String.IsNullOrEmpty(DocumentReference))
                    DocumentReferenceCond = " AND WMS_OrderHeader.DocumentReference=@DocumentReference ";

                string ExternalReferenceCond = "";
                if (!String.IsNullOrEmpty(ExternalReference))
                    ExternalReferenceCond = " AND WMS_OrderHeader.ExternalReference=@ExternalReference ";

                string ForwardOrderRefCond = "";
                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    ForwardOrderRefCond = " AND WMS_OrderHeader.ForwardOrderRef=@ForwardOrderRef ";

                string fromDates = "";
                if (fromDate.HasValue && toDate.HasValue)
                    fromDates = " AND (WMS_OrderHeader.OrderDate Between @FromDate AND @ToDate) ";


                string batchcond = "";
                if (!String.IsNullOrEmpty(BatchNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    batchcond = " AND WMS_OrderLine.BatchNo='" + BatchNo + "' ";
                }

                string lotcond = "";
                if (!String.IsNullOrEmpty(LotNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    lotcond = " AND WMS_OrderLine.LotNo='" + LotNo + "' ";
                }



                string SQLString = "SELECT WMS_OrderHeader.* FROM WMS_OrderHeader WITH(NOLOCK) " + batchlotcond + " where (WMS_OrderHeader.orderheaderid not in (select parentid from WMS_OrderHeader with(nolock) where parentid is not null) ) and (WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID)  " + statusCond + whereOrdertype + whereSubOrdertype + WhrQNDBOrderNo + whereOrderNo + fromDates + CustomerReferenceCond + ExternalReferenceCond + ForwardOrderRefCond + DocumentReferenceCond + batchcond + lotcond;

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;

                if (statusID.HasValue)
                    if (statusID.Value != 111)
                        cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;

                if (orderTypeID.HasValue)
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;
                if (subOrderTypeID.HasValue)
                    cmd.Parameters.Add("@SubOrderTypeID", SqlDbType.Int).Value = subOrderTypeID;
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    cmd.Parameters.Add("QNDBOrderNo", SqlDbType.VarChar).Value = QNDBOrderNo;

                if (!String.IsNullOrEmpty(OrderNo))
                    cmd.Parameters.Add("OrderNo", SqlDbType.VarChar).Value = OrderNo;

                if (fromDate.HasValue && toDate.HasValue)
                {
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate;
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate;
                }

                if (!String.IsNullOrEmpty(CustomerReference))
                    cmd.Parameters.Add("@CustomerReference", SqlDbType.VarChar).Value = CustomerReference;

                if (!String.IsNullOrEmpty(DocumentReference))
                    cmd.Parameters.Add("@DocumentReference", SqlDbType.VarChar).Value = DocumentReference;

                if (!String.IsNullOrEmpty(ExternalReference))
                    cmd.Parameters.Add("@ExternalReference", SqlDbType.VarChar).Value = ExternalReference;

                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = ForwardOrderRef;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOutStandingOrderHeadersPO4Reports(byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string whereOrdertype = "";
                if (orderTypeID.HasValue)
                    whereOrdertype = " AND (WMS_OrderHeader.OrderTypeID=@OrderTypeID)";

                string WhrQNDBOrderNo = "";
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    WhrQNDBOrderNo = " AND (WMS_OrderHeader.QNDBOrderNo=@QNDBOrderNo)";

                string whereOrderNo = "";
                if (!String.IsNullOrEmpty(OrderNo))
                    whereOrderNo = " AND (WMS_OrderHeader.OrderNo=@OrderNo)";

                string whereSubOrdertype = "";
                if (subOrderTypeID.HasValue)
                    whereSubOrdertype = " AND (WMS_OrderHeader.SubOrderType=@SubOrderTypeID)";

                string statusCond = "";
                string batchlotcond = "";

                if (statusID.HasValue)
                {
                    if (statusID.Value == 111)
                    {
                        batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                        statusCond = " AND WMS_OrderLine.Status='Received'";
                    }
                    else
                        statusCond = " AND WMS_OrderHeader.status = @Status ";
                }
                else
                    statusCond = " AND WMS_OrderHeader.status <> 10 ";

                string CustomerReferenceCond = "";
                if (!String.IsNullOrEmpty(CustomerReference))
                    CustomerReferenceCond = " AND WMS_OrderHeader.CustomerReference=@CustomerReference ";

                string DocumentReferenceCond = "";
                if (!String.IsNullOrEmpty(DocumentReference))
                    DocumentReferenceCond = " AND WMS_OrderHeader.DocumentReference=@DocumentReference ";

                string ExternalReferenceCond = "";
                if (!String.IsNullOrEmpty(ExternalReference))
                    ExternalReferenceCond = " AND WMS_OrderHeader.ExternalReference=@ExternalReference ";

                string ForwardOrderRefCond = "";
                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    ForwardOrderRefCond = " AND WMS_OrderHeader.ForwardOrderRef=@ForwardOrderRef ";

                string fromDates = "";
                if (fromDate.HasValue && toDate.HasValue)
                    fromDates = " AND (WMS_OrderHeader.OrderDate Between @FromDate AND @ToDate) ";


                string batchcond = "";
                if (!String.IsNullOrEmpty(BatchNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    batchcond = " AND WMS_OrderLine.BatchNo='" + BatchNo + "' ";
                }

                string lotcond = "";
                if (!String.IsNullOrEmpty(LotNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    lotcond = " AND WMS_OrderLine.LotNo='" + LotNo + "' ";
                }



                string SQLString = "SELECT WMS_OrderHeader.* FROM WMS_OrderHeader WITH(NOLOCK) " + batchlotcond + " where (WMS_OrderHeader.orderheaderid not in (select parentid from WMS_OrderHeader with(nolock) where parentid is not null) ) and (WMS_OrderHeader.WarehouseSupplimentID=WMS_OrderHeader.WarehouseSupplimentID)  " + statusCond + whereOrdertype + whereSubOrdertype + WhrQNDBOrderNo + whereOrderNo + fromDates + CustomerReferenceCond + ExternalReferenceCond + ForwardOrderRefCond + DocumentReferenceCond + batchcond + lotcond;

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                //cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;

                if (statusID.HasValue)
                    if (statusID.Value != 111)
                        cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;

                if (orderTypeID.HasValue)
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;
                if (subOrderTypeID.HasValue)
                    cmd.Parameters.Add("@SubOrderTypeID", SqlDbType.Int).Value = subOrderTypeID;
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    cmd.Parameters.Add("QNDBOrderNo", SqlDbType.VarChar).Value = QNDBOrderNo;

                if (!String.IsNullOrEmpty(OrderNo))
                    cmd.Parameters.Add("OrderNo", SqlDbType.VarChar).Value = OrderNo;

                if (fromDate.HasValue && toDate.HasValue)
                {
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate;
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate;
                }

                if (!String.IsNullOrEmpty(CustomerReference))
                    cmd.Parameters.Add("@CustomerReference", SqlDbType.VarChar).Value = CustomerReference;

                if (!String.IsNullOrEmpty(DocumentReference))
                    cmd.Parameters.Add("@DocumentReference", SqlDbType.VarChar).Value = DocumentReference;

                if (!String.IsNullOrEmpty(ExternalReference))
                    cmd.Parameters.Add("@ExternalReference", SqlDbType.VarChar).Value = ExternalReference;

                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = ForwardOrderRef;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOutStandingSubContractOrderHeaders4Reports(long warehouseSupplimentID, byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string whereOrdertype = "";
                if (orderTypeID.HasValue)
                    whereOrdertype = " AND (WMS_OrderHeader.OrderTypeID=@OrderTypeID)";

                string WhrQNDBOrderNo = "";
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    WhrQNDBOrderNo = " AND (WMS_OrderHeader.QNDBOrderNo=@QNDBOrderNo)";

                string whereOrderNo = "";
                if (!String.IsNullOrEmpty(OrderNo))
                    whereOrderNo = " AND (WMS_OrderHeader.OrderNo=@OrderNo)";

                string whereSubOrdertype = "";
                if (subOrderTypeID.HasValue)
                    whereSubOrdertype = " AND (WMS_OrderHeader.SubOrderType=@SubOrderTypeID)";

                string statusCond = "";
                string batchlotcond = "";

                if (statusID.HasValue)
                {
                    if (statusID.Value == 111)
                    {
                        batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                        statusCond = " AND WMS_OrderLine.Status='Received'";
                    }
                    else
                        statusCond = " AND WMS_OrderHeader.status = @Status ";
                }
                else
                    statusCond = " AND WMS_OrderHeader.status <> 10 ";

                string CustomerReferenceCond = "";
                if (!String.IsNullOrEmpty(CustomerReference))
                    CustomerReferenceCond = " AND WMS_OrderHeader.CustomerReference=@CustomerReference ";

                string DocumentReferenceCond = "";
                if (!String.IsNullOrEmpty(DocumentReference))
                    DocumentReferenceCond = " AND WMS_OrderHeader.DocumentReference=@DocumentReference ";

                string ExternalReferenceCond = "";
                if (!String.IsNullOrEmpty(ExternalReference))
                    ExternalReferenceCond = " AND WMS_OrderHeader.ExternalReference=@ExternalReference ";

                string ForwardOrderRefCond = "";
                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    ForwardOrderRefCond = " AND WMS_OrderHeader.ForwardOrderRef=@ForwardOrderRef ";

                string fromDates = "";
                if (fromDate.HasValue && toDate.HasValue)
                    fromDates = " AND (WMS_OrderHeader.OrderDate Between @FromDate AND @ToDate) ";


                string batchcond = "";
                if (!String.IsNullOrEmpty(BatchNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    batchcond = " AND WMS_OrderLine.BatchNo='" + BatchNo + "' ";
                }

                string lotcond = "";
                if (!String.IsNullOrEmpty(LotNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    lotcond = " AND WMS_OrderLine.LotNo='" + LotNo + "' ";
                }



                string SQLString = "SELECT WMS_OrderHeader.* FROM WMS_OrderHeader WITH(NOLOCK) " + batchlotcond + " where (WMS_OrderHeader.orderheaderid not in (select parentid from WMS_OrderHeader with(nolock) where parentid is not null) ) and (WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID)  " + statusCond + whereOrdertype + whereSubOrdertype + WhrQNDBOrderNo + whereOrderNo + fromDates + CustomerReferenceCond + ExternalReferenceCond + ForwardOrderRefCond + DocumentReferenceCond + batchcond + lotcond;

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;

                if (statusID.HasValue)
                    if (statusID.Value != 111)
                        cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;

                if (orderTypeID.HasValue)
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;
                if (subOrderTypeID.HasValue)
                    cmd.Parameters.Add("@SubOrderTypeID", SqlDbType.Int).Value = subOrderTypeID;
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    cmd.Parameters.Add("QNDBOrderNo", SqlDbType.VarChar).Value = QNDBOrderNo;

                if (!String.IsNullOrEmpty(OrderNo))
                    cmd.Parameters.Add("OrderNo", SqlDbType.VarChar).Value = OrderNo;

                if (fromDate.HasValue && toDate.HasValue)
                {
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate;
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate;
                }

                if (!String.IsNullOrEmpty(CustomerReference))
                    cmd.Parameters.Add("@CustomerReference", SqlDbType.VarChar).Value = CustomerReference;

                if (!String.IsNullOrEmpty(DocumentReference))
                    cmd.Parameters.Add("@DocumentReference", SqlDbType.VarChar).Value = DocumentReference;

                if (!String.IsNullOrEmpty(ExternalReference))
                    cmd.Parameters.Add("@ExternalReference", SqlDbType.VarChar).Value = ExternalReference;

                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = ForwardOrderRef;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOutStandingPOSubContractOrderHeaders4Reports(byte? statusID, int? orderTypeID, int? subOrderTypeID, DateTime? fromDate, DateTime? toDate, string QNDBOrderNo, string OrderNo, string CustomerReference, string DocumentReference, string ExternalReference, string ForwardOrderRef, string BatchNo, string LotNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string whereOrdertype = "";
                if (orderTypeID.HasValue)
                    whereOrdertype = " AND (WMS_OrderHeader.OrderTypeID=@OrderTypeID)";

                string WhrQNDBOrderNo = "";
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    WhrQNDBOrderNo = " AND (WMS_OrderHeader.QNDBOrderNo=@QNDBOrderNo)";

                string whereOrderNo = "";
                if (!String.IsNullOrEmpty(OrderNo))
                    whereOrderNo = " AND (WMS_OrderHeader.OrderNo=@OrderNo)";

                string whereSubOrdertype = "";
                if (subOrderTypeID.HasValue)
                    whereSubOrdertype = " AND (WMS_OrderHeader.SubOrderType=@SubOrderTypeID)";

                string statusCond = "";
                string batchlotcond = "";

                if (statusID.HasValue)
                {
                    if (statusID.Value == 111)
                    {
                        batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                        statusCond = " AND WMS_OrderLine.Status='Received'";
                    }
                    else
                        statusCond = " AND WMS_OrderHeader.status = @Status ";
                }
                else
                    statusCond = " AND WMS_OrderHeader.status <> 10 ";

                string CustomerReferenceCond = "";
                if (!String.IsNullOrEmpty(CustomerReference))
                    CustomerReferenceCond = " AND WMS_OrderHeader.CustomerReference=@CustomerReference ";

                string DocumentReferenceCond = "";
                if (!String.IsNullOrEmpty(DocumentReference))
                    DocumentReferenceCond = " AND WMS_OrderHeader.DocumentReference=@DocumentReference ";

                string ExternalReferenceCond = "";
                if (!String.IsNullOrEmpty(ExternalReference))
                    ExternalReferenceCond = " AND WMS_OrderHeader.ExternalReference=@ExternalReference ";

                string ForwardOrderRefCond = "";
                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    ForwardOrderRefCond = " AND WMS_OrderHeader.ForwardOrderRef=@ForwardOrderRef ";

                string fromDates = "";
                if (fromDate.HasValue && toDate.HasValue)
                    fromDates = " AND (WMS_OrderHeader.OrderDate Between @FromDate AND @ToDate) ";


                string batchcond = "";
                if (!String.IsNullOrEmpty(BatchNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    batchcond = " AND WMS_OrderLine.BatchNo='" + BatchNo + "' ";
                }

                string lotcond = "";
                if (!String.IsNullOrEmpty(LotNo))
                {
                    batchlotcond = " INNER JOIN WMS_OrderLine  WITH(NOLOCK)  ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                    lotcond = " AND WMS_OrderLine.LotNo='" + LotNo + "' ";
                }



                string SQLString = "SELECT WMS_OrderHeader.* FROM WMS_OrderHeader WITH(NOLOCK) " + batchlotcond + " where (WMS_OrderHeader.orderheaderid not in (select parentid from WMS_OrderHeader with(nolock) where parentid is not null) ) and (WMS_OrderHeader.WarehouseSupplimentID=WMS_OrderHeader.WarehouseSupplimentID)  " + statusCond + whereOrdertype + whereSubOrdertype + WhrQNDBOrderNo + whereOrderNo + fromDates + CustomerReferenceCond + ExternalReferenceCond + ForwardOrderRefCond + DocumentReferenceCond + batchcond + lotcond;

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                //cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;

                if (statusID.HasValue)
                    if (statusID.Value != 111)
                        cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;

                if (orderTypeID.HasValue)
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;
                if (subOrderTypeID.HasValue)
                    cmd.Parameters.Add("@SubOrderTypeID", SqlDbType.Int).Value = subOrderTypeID;
                if (!String.IsNullOrEmpty(QNDBOrderNo))
                    cmd.Parameters.Add("QNDBOrderNo", SqlDbType.VarChar).Value = QNDBOrderNo;

                if (!String.IsNullOrEmpty(OrderNo))
                    cmd.Parameters.Add("OrderNo", SqlDbType.VarChar).Value = OrderNo;

                if (fromDate.HasValue && toDate.HasValue)
                {
                    cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = fromDate;
                    cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = toDate;
                }

                if (!String.IsNullOrEmpty(CustomerReference))
                    cmd.Parameters.Add("@CustomerReference", SqlDbType.VarChar).Value = CustomerReference;

                if (!String.IsNullOrEmpty(DocumentReference))
                    cmd.Parameters.Add("@DocumentReference", SqlDbType.VarChar).Value = DocumentReference;

                if (!String.IsNullOrEmpty(ExternalReference))
                    cmd.Parameters.Add("@ExternalReference", SqlDbType.VarChar).Value = ExternalReference;

                if (!String.IsNullOrEmpty(ForwardOrderRef))
                    cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = ForwardOrderRef;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersStatus(byte statusID, long? warehouseSupplimentID, int? orderTypeID, int? subOrderTypeID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string whereClause = "";
                if (warehouseSupplimentID.HasValue)
                    whereClause = " AND (WarehouseSupplimentID=@WarehouseSupplimentID)";
                else
                    whereClause = " AND (WarehouseSupplimentID IS NULL)";

                string whereOrdertype = "";
                if (orderTypeID.HasValue)
                    whereOrdertype = " AND (OrderTypeID=@OrderTypeID)";

                string whereSubOrdertype = "";
                if (subOrderTypeID.HasValue)
                    whereSubOrdertype = " AND (SubOrderType=@SubOrderTypeID)";

                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderHeader.OrderHeaderID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderHeader WITH(NOLOCK) where  status = @Status  " + whereClause + whereOrdertype + whereSubOrdertype + " )"
                    + " AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;
                if (warehouseSupplimentID.HasValue)
                    cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                if (orderTypeID.HasValue)
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;
                if (subOrderTypeID.HasValue)
                    cmd.Parameters.Add("@SubOrderTypeID", SqlDbType.Int).Value = subOrderTypeID;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override int GetOrderHeadersStatusCount(byte statusID, long? warehouseSupplimentID, int? orderTypeID, int? subOrderTypeID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string whereClause = "";
                if (warehouseSupplimentID.HasValue)
                    whereClause = " AND (WarehouseSupplimentID=@WarehouseSupplimentID)";
                else
                    whereClause = " AND (WarehouseSupplimentID IS NULL)";

                string whereOrdertype = "";
                if (orderTypeID.HasValue)
                    whereOrdertype = " AND (OrderTypeID=@OrderTypeID)";

                string whereSubOrdertype = "";
                if (subOrderTypeID.HasValue)
                    whereSubOrdertype = " AND (SubOrderType=@SubOrderTypeID)";


                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK) where  status = @Status " + whereClause + whereOrdertype + whereSubOrdertype + ""), cn);
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;
                if (warehouseSupplimentID.HasValue)
                    cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;

                if (orderTypeID.HasValue)
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;

                if (subOrderTypeID.HasValue)
                    cmd.Parameters.Add("@SubOrderTypeID", SqlDbType.Int).Value = subOrderTypeID;


                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        /// <summary>
        /// Returns Orders with specified status and above 24 hrs
        /// </summary>
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersByWaitingTime(long WarehouseSupplimentID, byte status, DateTime compareDate)
        {

            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
                        Update  WMS_OrderHeader SET  Status=6 WHERE OrderHeaderID in (
                        SELECT  WMS_OrderHeader.OrderHeaderID FROM    WMS_OrderHeader INNER JOIN
                              WMS_OrderLine ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID
                        WHERE     (WMS_OrderHeader.Status =2) AND (WMS_OrderHeader.WarehouseSupplimentID = @WarehouseSupplimentID) AND (WMS_OrderLine.Status='Delivered'));

                        SELECT  WMS_OrderHeader.OrderHeaderID, WMS_OrderHeader.OrderNo, WMS_OrderHeader.QNDBOrderNo, WMS_OrderHeader.OrderDate, 
                              WMS_OrderHeader.ShipmentDate, WMS_OrderHeader.OrderTypeID, WMS_OrderHeader.CourierID, WMS_OrderHeader.CustomerReference, 
                              WMS_OrderHeader.DocumentReference, WMS_OrderHeader.ForwardOrderRef, WMS_OrderHeader.IsBOM, WMS_OrderHeader.WarehouseSupplimentID, 
                              WMS_OrderHeader.ParentID, WMS_OrderHeader.Status, WMS_OrderHeader.UpdatedBy, WMS_OrderHeader.UpatedDate, WMS_OrderHeader.ToWarehouseID, 
                              WMS_OrderHeader.ISMCounter, WMS_OrderHeader.CountryCode, WMS_OrderHeader.Remarks, WMS_OrderHeader.SubOrderType, WMS_OrderHeader.OrderYear, 
                              WMS_OrderHeader.OrderWeek, cast(WMS_OrderLine.ShipNo AS Varchar(30)) AS ExternalReference, WMS_OrderHeader.PONo, WMS_OrderHeader.PODocType
                        FROM         WMS_OrderHeader INNER JOIN
                              WMS_OrderLine ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID
                        WHERE     (WMS_OrderHeader.Status = @Status) AND (WMS_OrderHeader.WarehouseSupplimentID = @WarehouseSupplimentID) AND (DATEDIFF(HH,WMS_OrderHeader.UpatedDate, @CompareDate) >= 24)
                ", cn);
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = status;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = WarehouseSupplimentID;
                cmd.Parameters.Add("@CompareDate", SqlDbType.DateTime).Value = compareDate;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersByOrderlineStatus(string OrderLineStatus, long? warehouseSupplimentID, int? orderTypeID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string whereClause = "";
                if (warehouseSupplimentID.HasValue)
                    whereClause = " AND (WarehouseSupplimentID=@WarehouseSupplimentID)";
                else
                    whereClause = " AND (WarehouseSupplimentID IS NULL)";

                string whereOrdertype = "";
                if (orderTypeID.HasValue)
                    whereOrdertype = " AND (OrderTypeID=@OrderTypeID)";

                string SQLString = "SELECT * FROM (SELECT  WMS_OrderHeader.*,(SELECT COUNT(*) FROM WMS_OrderLine WHERE WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID) AS NoOfRec,"
                             + " (SELECT COUNT(*) FROM WMS_OrderLine WHERE WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID AND WMS_OrderLine.Status=@Status) AS NoOfStatusRec "
                             + " FROM  WMS_OrderHeader) AS T WHERE NoOfRec = NoOfStatusRec  " + whereClause + whereOrdertype;

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = OrderLineStatus;
                if (warehouseSupplimentID.HasValue)
                    cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                if (orderTypeID.HasValue)
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }


        internal override int GetOrderHeadersByOrderlineStatusCount(Int64 OrderHeaderID, string OrderLineStatus)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {

                string SQLString = "SELECT COUNT(*) FROM (SELECT  WMS_OrderHeader.*,(SELECT COUNT(*) FROM WMS_OrderLine WHERE WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID) AS NoOfRec,"
                             + " (SELECT COUNT(*) FROM WMS_OrderLine WHERE WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID AND WMS_OrderLine.Status=@Status) AS NoOfStatusRec "
                             + " FROM  WMS_OrderHeader) AS T WHERE NoOfRec = NoOfStatusRec  AND OrderHeaderID=@OrderHeaderID ";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = OrderLineStatus;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = OrderHeaderID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        internal override bool IsOrderCompleted(long orderHeaderID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_ORDERHEADER_ISCOMPLETED", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;
                cn.Open();
                return (long.Parse(this.ExecuteScalar(cmd).ToString()) == 0);
            }
        }

        internal override bool IsPutAwayCompleted(long orderHeaderID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_ORDERHEADER_ISPUTAWAYCOMPLETED", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;
                cn.Open();
                return ((int)this.ExecuteScalar(cmd)) == 0;
            }
        }

        internal override bool UpdateOrderHeader(long orderHeaderID, byte statusID, int updatedBy, DateTime updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderHeader SET Status = @Status, UpdatedBy = @UpdatedBy, UpatedDate = @UpatedDate WHERE orderHeaderID = @OrderHeaderID", cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = updatedDate;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        internal override bool UpdateOrderHeader(long orderHeaderID, DateTime? ShipmentDate, byte statusID, int updatedBy, DateTime updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderHeader SET ShipmentDate=@ShipmentDate, Status = @Status, UpdatedBy = @UpdatedBy, UpatedDate = @UpatedDate WHERE orderHeaderID = @OrderHeaderID", cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;
                cmd.Parameters.Add("@ShipmentDate", SqlDbType.SmallDateTime).Value = (object)ShipmentDate ?? DBNull.Value;
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = updatedDate;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        internal override bool UpdateOrderHeader(long orderHeaderID, string CourierID, string AWBillNo, byte statusID, int updatedBy, DateTime updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderHeader SET Status = @Status, CourierID = @CourierID, ForwardOrderRef =@ForwardOrderRef, UpdatedBy = @UpdatedBy, UpatedDate = @UpatedDate WHERE orderHeaderID = @OrderHeaderID", cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = updatedDate;
                cmd.Parameters.Add("@CourierID", SqlDbType.Char).Value = CourierID;
                cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = AWBillNo;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        internal override bool UpdateOrderHeader(long orderHeaderID, string AWBillNo, byte statusID, int updatedBy, DateTime updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderHeader SET Status = @Status, ForwardOrderRef =@ForwardOrderRef, UpdatedBy = @UpdatedBy, UpatedDate = @UpatedDate WHERE orderHeaderID = @OrderHeaderID", cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = updatedDate;
                cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = AWBillNo;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        //Added by Steven on 4.27 with transaction
        internal override bool UpdateOrderHeader(long orderHeaderID, string CourierID, string AWBillNo, byte statusID, int updatedBy, DateTime updatedDate, SqlConnection cn, SqlTransaction tran)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderHeader SET Status = @Status, CourierID = @CourierID, ForwardOrderRef =@ForwardOrderRef, UpdatedBy = @UpdatedBy, UpatedDate = @UpatedDate WHERE orderHeaderID = @OrderHeaderID", cn))
            {
                cmd.Transaction = tran;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = updatedDate;
                cmd.Parameters.Add("@CourierID", SqlDbType.Char).Value = CourierID;
                cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = AWBillNo;

                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }



        internal override bool UpdateOrderHeaderISMCounter(long orderHeaderID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderHeader SET ISMCounter = ISNULL(ISMCounter,0) +1 WHERE orderHeaderID = @OrderHeaderID", cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        internal override bool UpdateAWB(decimal ShipNo, string AWBNo, int updatedBy, DateTime updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_UPDATE_AWBNo", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = ShipNo;
                cmd.Parameters.Add("@AWBNo", SqlDbType.VarChar).Value = AWBNo;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = updatedDate;

                SqlParameter parameter = new SqlParameter();
                parameter.Direction = ParameterDirection.ReturnValue;
                parameter.DbType = DbType.Int32;
                cmd.Parameters.Add(parameter);

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                int retVal = Convert.ToInt32(parameter.Value);
                return retVal > 0;
            }
        }


        #endregion

        #region methods for Orderlines

        internal override DataSet GetOrderLinesForQCPicking(string status, long warehouseSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                //string SQLString = "SELECT * FROM WMS_OrderLine WITH(NOLOCK) LEFT OUTER JOIN WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID" +
                //    " WHERE  WMS_OrderLine.Status = @Status" +
                //    " AND WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID" +
                //    " AND (WMS_OrderLine.isdelete!='Y' or WMS_OrderLine.isdelete is null)";

                cn.Open();

                string sqlStrirng = "SELECT '' as subQString, WMS_OrderLine.OrderLineID, WMS_OrderLine.OrderHeaderID, OrderNo, WMS_OrderLine.productsupplimentid, WMS_OrderLine.subproductsupplimentid," +
                                            " product.productdesc as ProductSupplimentByProductSupplimentIDDefaultLookUpText," +
                                            " subproduct.productdesc as ProductSupplimentBySubProductSupplimentIDDefaultLookUpText," +
                                            " productuom.uom as productuom, subproductuom.uom as subproductuom," +
                                            " Quantity,SubQuantity,BatchNo,LotNo,QCQty,LineInfo" +
                                            " FROM WMS_OrderLine WITH(NOLOCK) LEFT OUTER JOIN  WMS_OrderHeader WITH(NOLOCK)" +
                                            " ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID" +
                                            " inner join wms_productsuppliment as product on product.productsupplimentid =   WMS_OrderLine.productsupplimentid" +
                                            " inner join wms_productsuppliment as subproduct on subproduct.productsupplimentid =   WMS_OrderLine.subproductsupplimentid" +
                                            " inner join WMS_UnitOfMeasure as productuom on productuom.uomid =   product.uom" +
                                            " inner join WMS_UnitOfMeasure as subproductuom on subproductuom.uomid =   subproduct.uom" +
                                            " WHERE  WMS_OrderLine.Status = @Status" +
                                            " AND WMS_OrderHeader.WarehouseSupplimentID= @WarehouseSupplimentID" +
                                            " AND (WMS_OrderLine.isdelete!='Y' or WMS_OrderLine.isdelete is null)";

                SqlCommand cmd = new SqlCommand(sqlStrirng, cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;

                var adapter = new SqlDataAdapter(cmd);
                var result = new DataSet();

                adapter.Fill(result);

                return result;
            }
        }

        internal override int GetReceivedOrderLinesQty(long orderLineID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT ISNULL(SUM(SubQuantity),0) FROM WMS_OrderLine WITH(NOLOCK) where status NOT IN ('Cancelled', 'Reverted') and parentid = @parentid"), cn);
                cmd.Parameters.Add("@ParentID", SqlDbType.BigInt).Value = orderLineID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        internal override int GetReceivedSubContractOrderLinesQty(long orderLineID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT ISNULL(SUM(SubQuantity),0) FROM WMS_OrderLine WITH(NOLOCK) where status NOT IN ('Cancelled', 'Reverted') and parentid = @parentid"), cn);
                cmd.Parameters.Add("@ParentID", SqlDbType.BigInt).Value = orderLineID;

                cn.Open();
                int ParentQty = (int)this.ExecuteScalar(cmd);
                //try
                //{
                //    if (ParentQty > 0)
                //    {
                //        OrderLineDetails tmporderline = GetOrderLineByID(orderLineID);
                //        if (tmporderline.SubProductSupplimentID != null && tmporderline.ProductSupplimentID != null)
                //        {
                //            BOMDetails tmpBom = GetBOMByID(long.Parse(tmporderline.SubProductSupplimentID.ToString()), long.Parse(tmporderline.ProductSupplimentID.ToString()));
                //            OrderLineDetails.ListOrderLineDetails tmplinelist = GetOrderLinesParentID(orderLineID, sortExpression, pageIndex, pageSize);
                //            int RecQty = 0; int subQty = 0;
                //            foreach (OrderLineDetails temp in tmplinelist)
                //            {
                //                if (temp.SubQuantity == null)
                //                    subQty = 0;
                //                else
                //                    subQty = (int)temp.SubQuantity;

                //                if (tmpBom == null)
                //                    RecQty += subQty;
                //                else
                //                {
                //                    if (temp.SubProductSupplimentID != temp.ProductSupplimentID)
                //                        RecQty += subQty;
                //                    else
                //                        RecQty += subQty * tmpBom.Qty;
                //                }
                //            }
                //            return RecQty;
                //        }
                //    }

                //}
                //catch (Exception ex)
                //{
                //    return ParentQty;
                //}
                return ParentQty;
            }
        }

        internal override bool UpdateOrderLine(long orderLineID, string status, int updatedBy, DateTime updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET Status = @Status, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE orderLineID = @OrderLineID", cn);
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = updatedDate;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }

        }

        internal override bool UpdateOrderLine(long orderLineID, string lineInfo, string status, int updatedBy, DateTime updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET  LineInfo = @LineInfo, Status = @Status, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE orderLineID = @OrderLineID", cn);
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;
                cmd.Parameters.Add("@LineInfo", SqlDbType.Text).Value = (object)lineInfo ?? DBNull.Value;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = updatedDate;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        internal override bool UpdateOrderLine(long orderLineID, int putAwayQty, int updatedBy, DateTime updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET PutAwayQuantity = ISNULL(PutAwayQuantity,0) + @PutAwayQuantity, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE orderLineID = @OrderLineID", cn);
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;
                cmd.Parameters.Add("@PutAwayQuantity", SqlDbType.Int).Value = putAwayQty;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = updatedDate;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        internal override bool UpdateOrderLineLMID(Int64 orderLineID, string LMID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET LMID1=@LMID, UpdatedDate = getdate() WHERE orderLineID = @OrderLineID", cn);
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;
                cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = LMID;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        internal override bool UpdateOrderLine(string lineInfo, long orderLineID, int updatedBy, DateTime updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET LineInfo = @LineInfo, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE orderLineID = @OrderLineID", cn);
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;
                cmd.Parameters.Add("@LineInfo", SqlDbType.Text).Value = (object)lineInfo ?? DBNull.Value; ;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = updatedDate;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Returns a collection with all OrderLineDetails
        /// </summary>
        internal override OrderLineDetails.ListOrderLineDetails GetOrderLines(string status, long warehouseSupplimentID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT WMS_OrderLine.*, ROW_NUMBER() OVER (ORDER BY WMS_OrderLine.{0}", sortExpression != "" ? sortExpression : "OrderHeaderID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum, WMS_Users.Username FROM WMS_OrderLine WITH(NOLOCK) LEFT OUTER JOIN  WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID "
                    + " INNER JOIN WMS_Users WITH(NOLOCK) ON WMS_Users.UserId = WMS_OrderLine.UpdatedBy "
                    + " WHERE  WMS_OrderLine.Status = @Status AND WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID AND (WMS_OrderLine.isdelete!='Y' or WMS_OrderLine.isdelete is null))"
                    + " AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));

                //string SQLOrderBy = string.Format("SELECT WMS_OrderLine.*, ROW_NUMBER() OVER (ORDER BY WMS_OrderLine.{0}", sortExpression != "" ? sortExpression : "OrderHeaderID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM WMS_OrderLine WITH(NOLOCK) LEFT OUTER JOIN  WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID WHERE  WMS_OrderLine.Status = @Status AND WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID AND (WMS_OrderLine.isdelete!='Y' or WMS_OrderLine.isdelete is null))"
                //    + " AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                //SqlCommand cmd = new SqlCommand(SQLString, cn);
                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                //cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                //cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                //cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;


                //cn.Open();                
            }
        }

        internal override OrderLineDetails.ListOrderLineDetails GetOrderLineByOrderNo(string OrderNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLString = string.Format("SELECT WMS_OrderLine.* from WMS_OrderLine WITH(NOLOCK) inner JOIN  WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID WHERE  WMS_OrderHeader.OrderNo=@OrderNo");


                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@OrderNo", SqlDbType.VarChar).Value = OrderNo;


                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }
        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        internal override int GetOrderLinesCount(string status, long warehouseSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*)  FROM WMS_OrderLine WITH(NOLOCK) LEFT OUTER JOIN  WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID WHERE  WMS_OrderLine.Status = @Status AND WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID", cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        internal override OrderLineDetails.ListOrderLineDetails GetOrderLines(long orderHeaderID, string status, long warehouseSupplimentID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT WMS_OrderLine.*, ROW_NUMBER() OVER (ORDER BY WMS_OrderLine.{0}", sortExpression != "" ? sortExpression : "OrderHeaderID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderLine WITH(NOLOCK) LEFT OUTER JOIN  WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID WHERE  WMS_OrderLine.OrderHeaderID= @OrderHeaderID AND WMS_OrderLine.Status = @Status AND WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID)"
                    + " AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;


                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override int GetOrderLinesCount(long orderHeaderID, string status, long warehouseSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*)  FROM WMS_OrderLine WITH(NOLOCK) LEFT OUTER JOIN  WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID WHERE  WMS_OrderLine.OrderHeaderID= @OrderHeaderID AND  WMS_OrderLine.Status = @Status AND WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID", cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override int GetOrderLinesUnloadedProductCount(long ProductSupplimentID, string status, long warehouseSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(SubQuantity),0)  FROM WMS_OrderLine WITH(NOLOCK) LEFT OUTER JOIN  WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID WHERE  WMS_OrderLine.SubProductSupplimentID= @SubProductSupplimentID AND  WMS_OrderLine.Status = @Status AND WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID", cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cmd.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = ProductSupplimentID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        internal override bool InsertQNDBSO2WMS(string OrderNo, DateTime OrderDate, long? ProductSupplID, long? SubProductSupplID, int? Quantity, int? SubQuantity, int? PutAwayQty, int? SUOM, string OrderlineStatus, decimal? ShipNo, long? WarehouseID, short? OrderYear, short? OrderWeek, int? SubOrderType, string CountryCode, string IRID, string Remarks, string LMID, byte? statusID, string batchNo, string lotNo, string courierID, string serialnum)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_QNDBSO_TO_WMSSO", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OrderNo", SqlDbType.VarChar).Value = (object)OrderNo ?? DBNull.Value;
                cmd.Parameters.Add("@OrderDate", SqlDbType.DateTime).Value = OrderDate;
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = (object)ProductSupplID ?? DBNull.Value;
                cmd.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = (object)SubProductSupplID ?? DBNull.Value;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = (object)Quantity ?? DBNull.Value;
                cmd.Parameters.Add("@SubQuantity", SqlDbType.Int).Value = (object)SubQuantity ?? DBNull.Value;
                cmd.Parameters.Add("@PutAwayQuantity", SqlDbType.Int).Value = (object)PutAwayQty ?? DBNull.Value;
                cmd.Parameters.Add("@SUOM", SqlDbType.Int).Value = (object)SUOM ?? DBNull.Value;
                cmd.Parameters.Add("@OrderlineStatus", SqlDbType.VarChar).Value = (object)OrderlineStatus ?? DBNull.Value;
                cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = (object)ShipNo ?? DBNull.Value;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = (object)WarehouseID ?? DBNull.Value;
                cmd.Parameters.Add("@OrderYear", SqlDbType.SmallInt).Value = (object)OrderYear ?? DBNull.Value;
                cmd.Parameters.Add("@OrderWeek", SqlDbType.SmallInt).Value = (object)OrderWeek ?? DBNull.Value;
                cmd.Parameters.Add("@SubOrderType", SqlDbType.Int).Value = (object)SubOrderType ?? DBNull.Value;
                cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = (object)CountryCode ?? DBNull.Value;
                cmd.Parameters.Add("@IRID", SqlDbType.VarChar).Value = (object)IRID ?? DBNull.Value;
                cmd.Parameters.Add("@Remarks", SqlDbType.Text).Value = (object)Remarks ?? DBNull.Value;
                cmd.Parameters.Add("@LMID", SqlDbType.Text).Value = (object)LMID ?? DBNull.Value;
                cmd.Parameters.Add("@OrderHeaderStatus", SqlDbType.TinyInt).Value = (object)statusID ?? DBNull.Value;
                cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = (object)batchNo ?? DBNull.Value;
                cmd.Parameters.Add("@LotNo", SqlDbType.VarChar).Value = (object)lotNo ?? DBNull.Value;
                cmd.Parameters.Add("@CourierID", SqlDbType.Char).Value = (object)courierID ?? DBNull.Value;
                cmd.Parameters.Add("@serialnum", SqlDbType.VarChar).Value = (object)serialnum ?? DBNull.Value;



                SqlParameter parameter = new SqlParameter();
                parameter.Direction = ParameterDirection.ReturnValue;
                parameter.DbType = DbType.Int32;
                cmd.Parameters.Add(parameter);

                //cmd.Parameters.Add("@SubOrderType", SqlDbType.Int).Value = (object)SubOrderType ?? DBNull.Value;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                int retVal = Convert.ToInt32(parameter.Value);
                return retVal > 0;
            }
        }

        //Steven 2011-04-26 InsertQNDBSO2WMS with transaction Start
        internal override bool InsertQNDBSO2WMS(string OrderNo, DateTime OrderDate, long? ProductSupplID, long? SubProductSupplID, int? Quantity, int? SubQuantity, int? PutAwayQty, int? SUOM, string OrderlineStatus, decimal? ShipNo, long? WarehouseID, short? OrderYear, short? OrderWeek, int? SubOrderType, string CountryCode, string IRID, string Remarks, string LMID, byte? statusID, string batchNo, string lotNo, string courierID, string serialnum, SqlConnection cn, SqlTransaction tran)
        {
            using (SqlCommand cmd = new SqlCommand("WMS_SP_QNDBSO_TO_WMSSO", cn))
            {
                cmd.Transaction = tran;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OrderNo", SqlDbType.VarChar).Value = (object)OrderNo ?? DBNull.Value;
                cmd.Parameters.Add("@OrderDate", SqlDbType.DateTime).Value = OrderDate;
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = (object)ProductSupplID ?? DBNull.Value;
                cmd.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = (object)SubProductSupplID ?? DBNull.Value;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = (object)Quantity ?? DBNull.Value;
                cmd.Parameters.Add("@SubQuantity", SqlDbType.Int).Value = (object)SubQuantity ?? DBNull.Value;
                cmd.Parameters.Add("@PutAwayQuantity", SqlDbType.Int).Value = (object)PutAwayQty ?? DBNull.Value;
                cmd.Parameters.Add("@SUOM", SqlDbType.Int).Value = (object)SUOM ?? DBNull.Value;
                cmd.Parameters.Add("@OrderlineStatus", SqlDbType.VarChar).Value = (object)OrderlineStatus ?? DBNull.Value;
                cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = (object)ShipNo ?? DBNull.Value;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = (object)WarehouseID ?? DBNull.Value;
                cmd.Parameters.Add("@OrderYear", SqlDbType.SmallInt).Value = (object)OrderYear ?? DBNull.Value;
                cmd.Parameters.Add("@OrderWeek", SqlDbType.SmallInt).Value = (object)OrderWeek ?? DBNull.Value;
                cmd.Parameters.Add("@SubOrderType", SqlDbType.Int).Value = (object)SubOrderType ?? DBNull.Value;
                cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = (object)CountryCode ?? DBNull.Value;
                cmd.Parameters.Add("@IRID", SqlDbType.VarChar).Value = (object)IRID ?? DBNull.Value;
                cmd.Parameters.Add("@Remarks", SqlDbType.Text).Value = (object)Remarks ?? DBNull.Value;
                cmd.Parameters.Add("@LMID", SqlDbType.Text).Value = (object)LMID ?? DBNull.Value;
                cmd.Parameters.Add("@OrderHeaderStatus", SqlDbType.TinyInt).Value = (object)statusID ?? DBNull.Value;
                cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = (object)batchNo ?? DBNull.Value;
                cmd.Parameters.Add("@LotNo", SqlDbType.VarChar).Value = (object)lotNo ?? DBNull.Value;
                cmd.Parameters.Add("@CourierID", SqlDbType.Char).Value = (object)courierID ?? DBNull.Value;
                cmd.Parameters.Add("@serialnum", SqlDbType.VarChar).Value = (object)serialnum ?? DBNull.Value;



                SqlParameter parameter = new SqlParameter();
                parameter.Direction = ParameterDirection.ReturnValue;
                parameter.DbType = DbType.Int32;
                cmd.Parameters.Add(parameter);

                //cmd.Parameters.Add("@SubOrderType", SqlDbType.Int).Value = (object)SubOrderType ?? DBNull.Value;

                int ret = this.ExecuteNonQuery(cmd);
                int retVal = Convert.ToInt32(parameter.Value);
                return retVal > 0;

            }
        }
        //Steven 2011-04-26 InsertQNDBSO2WMS with transaction end

        internal override OrderLineDetails.ListOrderLineDetails GetSOList(long? ProductSupplID, int? OrderType, int? SubOrderType,
            string Country, int YearFrom, int YearTo, int WeekFrom, int WeekTo, decimal ShipNo,
            string IRID, OrderlineStatus orderlineStatus, long WarehouseID, Byte? statusID, string courierID, string batchNo, string lotNo, bool? OnlyStockPicked, int? userID, DateTime? updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQl = "SELECT  WMS_OrderLine.* FROM WMS_OrderHeader WITH(NOLOCK) INNER JOIN WMS_OrderLine WITH(NOLOCK) ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                StringBuilder WhereCondition = new StringBuilder();
                SqlCommand cmd = new SqlCommand();

                WhereCondition.Append(" WHERE (WMS_OrderHeader.WarehouseSupplimentID = @WarehouseSupplimentID) AND (WMS_OrderLine.Status =@Status)");
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = WarehouseID;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = orderlineStatus.ToString();

                // condition 1.
                if (ProductSupplID.HasValue)
                {
                    WhereCondition.Append(" AND (WMS_OrderLine.SubProductSupplimentID=@SubProductSupplimentID) ");
                    cmd.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = ProductSupplID;
                }

                if (ShipNo != 0)
                {
                    WhereCondition.Append(" AND (WMS_OrderLine.ShipNo=@ShipNo) ");
                    cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = ShipNo;
                }

                if (OrderType.HasValue)
                {
                    //WhereCondition.Append(" AND (WMS_OrderHeader.OrderTypeID =@OrderTypeID) ");
                    //cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = OrderType;

                    if (OrderType.Value == 2)
                    {
                        WhereCondition.Append(" AND (WMS_OrderHeader.OrderTypeID in (2, 21, 22, 23, 24, 25, 36, 38)) ");
                    }
                    else
                    {
                        WhereCondition.Append(" AND (WMS_OrderHeader.OrderTypeID =@OrderTypeID) ");
                        cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = OrderType;
                    }

                }


                if (SubOrderType.HasValue)
                {
                    WhereCondition.Append(" AND (WMS_OrderHeader.SubOrderType =@SubOrderType) ");
                    cmd.Parameters.Add("@SubOrderType", SqlDbType.Int).Value = SubOrderType;
                }

                if (!String.IsNullOrEmpty(IRID))
                {
                    WhereCondition.Append(" AND (WMS_OrderHeader.CustomerReference=@CustomerReference) ");
                    cmd.Parameters.Add("@CustomerReference", SqlDbType.VarChar).Value = IRID;
                }

                if (!String.IsNullOrEmpty(Country))
                {
                    WhereCondition.Append(" AND (WMS_OrderHeader.CountryCode=@CountryCode) ");
                    cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = Country;
                }

                if (YearFrom != 0 && WeekFrom != 0 && YearTo != 0 && WeekTo != 0)
                {
                    WhereCondition.Append(" AND (WMS_OrderHeader.OrderYear >= @OrderFromYear AND WMS_OrderHeader.OrderWeek >=@OrderFromWeek) AND (WMS_OrderHeader.OrderYear <= @OrderToYear AND WMS_OrderHeader.OrderWeek <= @OrderToWeek) ");
                    cmd.Parameters.Add("@OrderFromYear", SqlDbType.Int).Value = YearFrom;
                    cmd.Parameters.Add("@OrderFromWeek", SqlDbType.Int).Value = WeekFrom;
                    cmd.Parameters.Add("@OrderToYear", SqlDbType.Int).Value = YearTo;
                    cmd.Parameters.Add("@OrderToWeek", SqlDbType.Int).Value = WeekTo;
                }
                else if (YearFrom != 0 && WeekFrom != 0)
                {
                    WhereCondition.Append(" AND (WMS_OrderHeader.OrderYear = @OrderYear AND WMS_OrderHeader.OrderWeek = @OrderWeek) ");
                    cmd.Parameters.Add("@OrderYear", SqlDbType.Int).Value = YearFrom;
                    cmd.Parameters.Add("@OrderWeek", SqlDbType.Int).Value = WeekFrom;
                }
                else if (YearTo != 0 && WeekTo != 0)
                {
                    WhereCondition.Append(" AND (WMS_OrderHeader.OrderYear = @OrderYear AND WMS_OrderHeader.OrderWeek = @OrderWeek) ");
                    cmd.Parameters.Add("@OrderYear", SqlDbType.Int).Value = YearTo;
                    cmd.Parameters.Add("@OrderWeek", SqlDbType.Int).Value = WeekTo;
                }

                if (statusID.HasValue)
                {
                    WhereCondition.Append(" AND (WMS_OrderHeader.Status =@OrderHeaderStatus) ");
                    cmd.Parameters.Add("@OrderHeaderStatus", SqlDbType.TinyInt).Value = statusID;
                }

                if (!String.IsNullOrEmpty(courierID))
                {
                    WhereCondition.Append(" AND (WMS_OrderHeader.CourierID =@CourierID) ");
                    cmd.Parameters.Add("@CourierID", SqlDbType.Char).Value = courierID;
                }


                if (!String.IsNullOrEmpty(batchNo))
                {
                    WhereCondition.Append(" AND (WMS_OrderLine.BatchNo =@BatchNo) ");
                    cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = batchNo;
                }

                if (!String.IsNullOrEmpty(lotNo))
                {
                    WhereCondition.Append(" AND (WMS_OrderLine.LotNo =@LotNo) ");
                    cmd.Parameters.Add("@LotNo", SqlDbType.VarChar).Value = lotNo;
                }

                if (OnlyStockPicked.HasValue)
                {
                    if (OnlyStockPicked.Value)
                        WhereCondition.Append(" AND (WMS_OrderLine.Description IS NOT NULL) ");
                    else
                        WhereCondition.Append(" AND (WMS_OrderLine.Description IS NULL ) ");
                }

                if (userID.HasValue)
                {
                    WhereCondition.Append(" AND (WMS_OrderHeader.UpdatedBy =@UpdatedBy) ");
                    cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = userID;
                }

                if (updatedDate.HasValue)
                {
                    WhereCondition.Append(" AND (DATEADD(D, 0, DATEDIFF(D, 0, WMS_OrderHeader.OrderDate )) =@OrderDate) ");
                    cmd.Parameters.Add("@OrderDate", SqlDbType.SmallDateTime).Value = updatedDate;
                }


                cmd.CommandText = SQl + WhereCondition.ToString();
                cmd.Connection = cn;

                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));
            }


        }

        internal override OrderLineDetails.ListOrderLineDetails GetSOList(int SearchType, int? OrderType, int? SubOrderType, string CommaSeperatedSearchList, OrderlineStatus orderlineStatus, long WarehouseID, Byte? statusID, bool? OnlyStockPicked, int? userID, DateTime? updatedDate)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQl = "SELECT  WMS_OrderLine.* FROM WMS_OrderHeader WITH(NOLOCK) INNER JOIN WMS_OrderLine WITH(NOLOCK) ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID ";
                StringBuilder WhereCondition = new StringBuilder();
                SqlCommand cmd = new SqlCommand();

                WhereCondition.Append(" WHERE (WMS_OrderHeader.WarehouseSupplimentID = @WarehouseSupplimentID) AND (WMS_OrderLine.Status =@Status)");
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = WarehouseID;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = orderlineStatus.ToString();


                if (SearchType == 2)
                {
                    WhereCondition.Append(" AND (WMS_OrderLine.SubProductSupplimentID IN (" + CommaSeperatedSearchList + ")) ");
                    cmd.Parameters.Add("@ProductList", SqlDbType.VarChar).Value = CommaSeperatedSearchList;
                }
                else
                {
                    WhereCondition.Append(" AND (WMS_OrderLine.ShipNo IN (" + CommaSeperatedSearchList + ")) ");
                }

                if (OrderType.HasValue)
                {
                    WhereCondition.Append(" AND (WMS_OrderHeader.OrderTypeID =@OrderTypeID) ");
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = OrderType;
                }


                if (SubOrderType.HasValue)
                {
                    WhereCondition.Append(" AND (WMS_OrderHeader.SubOrderType =@SubOrderType) ");
                    cmd.Parameters.Add("@SubOrderType", SqlDbType.Int).Value = SubOrderType;
                }

                if (statusID.HasValue)
                {
                    WhereCondition.Append(" AND (WMS_OrderHeader.Status =@OrderHeaderStatus) ");
                    cmd.Parameters.Add("@OrderHeaderStatus", SqlDbType.TinyInt).Value = statusID;
                }

                if (OnlyStockPicked.HasValue)
                {
                    if (OnlyStockPicked.Value)
                        WhereCondition.Append(" AND (WMS_OrderLine.Description IS NOT NULL) ");
                    else
                        WhereCondition.Append(" AND (WMS_OrderLine.Description IS NULL ) ");
                }

                if (userID.HasValue)
                {
                    WhereCondition.Append(" AND (WMS_OrderHeader.UpdatedBy =@UpdatedBy) ");
                    cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = userID;
                }

                if (updatedDate.HasValue)
                {
                    WhereCondition.Append(" AND (WMS_OrderHeader.OrderDate =@OrderDate) ");
                    cmd.Parameters.Add("@OrderDate", SqlDbType.SmallDateTime).Value = updatedDate;
                }



                cmd.CommandText = SQl + WhereCondition.ToString();
                cmd.Connection = cn;

                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override OrderLineDetails GetOrderline(decimal ShipNo, long? ProductSupplementID, int orderTypeID, Byte? statusID, long warehouseSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;
                string sql = "SELECT WMS_OrderLine.*  FROM WMS_OrderLine WITH(NOLOCK) INNER JOIN WMS_OrderHeader WITH(NOLOCK) " +
                    " ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID WHERE ShipNo = @ShipNo " +
                    " AND WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID AND WMS_OrderHeader.OrderTypeID=@OrderTypeID AND WMS_OrderLine.Status NOT IN ('Cancelled', 'Reverted') ";

                if (ProductSupplementID.HasValue)
                {
                    sql = sql + " AND WMS_OrderLine.SubProductSupplimentID = @ProductSupplimentID ";
                    cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = ProductSupplementID;
                }

                if (statusID.HasValue)
                {
                    sql = sql + " AND WMS_OrderHeader.Status=@StatusID  ";
                    cmd.Parameters.Add("@StatusID", SqlDbType.TinyInt).Value = statusID;
                }

                cmd.CommandText = sql;
                cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = ShipNo;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetOrderLineFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        internal override OrderLineDetails GetOrderline(decimal ShipNo, long? ProductSupplementID, int orderTypeID, Byte? statusID, long warehouseSupplimentID, string type)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;
                string sql = "";
                if (type == "IgnoreCancel")
                    sql = "SELECT WMS_OrderLine.*  FROM WMS_OrderLine WITH(NOLOCK) INNER JOIN WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID WHERE ShipNo = @ShipNo AND WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID AND WMS_OrderHeader.Status != 10 ";
                else
                    sql = "SELECT WMS_OrderLine.*  FROM WMS_OrderLine WITH(NOLOCK) INNER JOIN WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID WHERE ShipNo = @ShipNo AND WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID ";

                if (ProductSupplementID.HasValue)
                {
                    sql = sql + " AND WMS_OrderLine.SubProductSupplimentID = @ProductSupplimentID ";
                    cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = ProductSupplementID;
                }

                if (statusID.HasValue)
                {
                    sql = sql + " AND WMS_OrderHeader.Status=@StatusID  ";
                    cmd.Parameters.Add("@StatusID", SqlDbType.TinyInt).Value = statusID;
                }

                if (orderTypeID != 0)
                {
                    if (orderTypeID == Convert.ToByte(OrderType.Y105))
                    {
                        sql = sql + " AND WMS_OrderHeader.OrderTypeID in ( select ordertypeid from WMS_Ordertype with(nolock) where isAllow=1 ) ";
                    }
                    else
                    {
                        sql = sql + " AND WMS_OrderHeader.OrderTypeID=@OrderTypeID ";
                        cmd.Parameters.Add("@OrderTypeID", SqlDbType.TinyInt).Value = orderTypeID;
                    }
                }

                cmd.CommandText = sql;
                cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = ShipNo;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                //cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetOrderLineFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        //Added by Greg Reyes to accomodate IRID in Searching Ship Nos in Incoming>Return Shipment
        internal override OrderLineDetails GetOrderline(decimal ShipNo, long? ProductSupplementID, int orderTypeID, Byte? statusID, string iRID, long warehouseSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = cn;
                StringBuilder sql = new StringBuilder();

                sql.Append("SELECT wms_orderheader.customerreference, WMS_OrderLine.*  FROM WMS_OrderLine WITH(NOLOCK) INNER JOIN WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID WHERE ShipNo = @ShipNo AND WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID AND WMS_OrderHeader.OrderTypeID=@OrderTypeID ");

                if (ProductSupplementID.HasValue)
                {
                    sql.Append(" AND WMS_OrderLine.SubProductSupplimentID = @ProductSupplimentID ");
                    cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = ProductSupplementID;
                }

                if (statusID.HasValue)
                {
                    sql.Append(" AND WMS_OrderHeader.Status=@StatusID  ");
                    cmd.Parameters.Add("@StatusID", SqlDbType.TinyInt).Value = statusID;
                }

                if (iRID != "")
                {
                    sql.Append(" AND WMS_OrderHeader.CustomerReference=@iRID  ");
                    cmd.Parameters.Add("@CustomerReference", SqlDbType.VarChar).Value = iRID;
                }

                cmd.CommandText = sql.ToString();
                cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = ShipNo;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;
                cmd.Parameters.Add("@iRID", SqlDbType.VarChar).Value = iRID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetOrderLineFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        internal override DataSet GetOrderlineBasedOniRID(int orderTypeID, Byte statusID, string iRID, long warehouseSupplimentID)
        {
            DataSet ds = new DataSet();
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                cn.Open();
                string sp_query = "usp_GetOrderInfoBasedOnTCO";
                using (SqlCommand cmd = new SqlCommand(sp_query, cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.BigInt).Value = orderTypeID;
                    cmd.Parameters.Add("@StatusID", SqlDbType.Int).Value = statusID;
                    cmd.Parameters.Add("@iRID", SqlDbType.VarChar).Value = iRID;
                    cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(ds);
                }
            }

            return ds;

        }


        internal override OrderLineDetails.ListOrderLineDetails GetPutawayList(long warehouseSupplimentID, long OrderHeaderID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLString = "SELECT WMS_OrderLine.* FROM WMS_OrderLine WITH(NOLOCK) INNER JOIN WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID" +
                    " WHERE ((ISNULL(WMS_OrderLine.PutAwayQuantity,0)<ISNULL(WMS_OrderLine.QCQty,0)) OR (WMS_OrderLine.Status ='QCCompleted')) " +
                    " AND (WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID) AND (WMS_OrderHeader.OrderHeaderID = @OrderHeaderID) ";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = OrderHeaderID;


                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override int GetQtyInOrderlines(long ProductSupplimentID, string status, long warehouseSupplimentID, int? OrderType, int? SubOrderType, byte? statusID, string lotNo, string batchNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {

                SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(SubQuantity),0)  FROM WMS_OrderLine WITH(NOLOCK) LEFT OUTER JOIN  WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID WHERE WMS_OrderLine.Status NOT IN ('Cancelled', 'Reverted') AND WMS_OrderLine.SubProductSupplimentID= @SubProductSupplimentID AND WMS_OrderHeader.WarehouseSupplimentID=@WarehouseSupplimentID", cn);
                string whrcnd = "";

                if (statusID.HasValue)
                {
                    whrcnd += " AND WMS_OrderHeader.Status =@OrderStatus  ";
                    cmd.Parameters.Add("@OrderStatus", SqlDbType.TinyInt).Value = statusID;
                }

                if (!String.IsNullOrEmpty(status))
                {
                    whrcnd += " AND  WMS_OrderLine.Status = @Status ";
                    cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                }

                if (!String.IsNullOrEmpty(batchNo))
                {
                    whrcnd += " AND WMS_OrderLine.BatchNo =@BatchNo  ";
                    cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = batchNo;
                }

                if (!String.IsNullOrEmpty(lotNo))
                {
                    if (lotNo == "NO_PICKED_PACKED_SHIPMENT")
                    {
                        whrcnd += " AND (WMS_OrderLine.Description IS NOT NULL ) ";
                    }
                    else if (lotNo == "CURRENT_STOCK_SHIPMENTS")
                    {
                        whrcnd = @"SELECT  ISNULL(SUM(WMS_OrderLine.SubQuantity), 0) AS Qty FROM  WMS_OrderLine WITH (NOLOCK) LEFT OUTER JOIN WMS_OrderHeader WITH (NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID 
                                        WHERE  (WMS_OrderLine.SubProductSupplimentID = @SubProductSupplimentID) AND
                                        (WMS_OrderHeader.WarehouseSupplimentID = @WarehouseSupplimentID) AND  (WMS_OrderLine.Description IS NOT NULL )  AND 
                                        (WMS_OrderLine.Status in ('Packing', 'Packed')) AND (WMS_OrderHeader.Status in (1,2,5))  ";

                        cmd.CommandText = "";
                    }
                    else
                    {
                        whrcnd += " AND WMS_OrderLine.LotNo =@LotNo  ";
                        cmd.Parameters.Add("@LotNo", SqlDbType.VarChar).Value = lotNo;
                    }
                }

                if (OrderType.HasValue)
                {
                    whrcnd += " AND WMS_OrderHeader.OrderTypeID=@OrderTypeID ";
                    cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = OrderType;
                }

                if (SubOrderType.HasValue)
                {
                    whrcnd += " AND WMS_OrderHeader.SubOrderType=@SubOrderType ";
                    cmd.Parameters.Add("@SubOrderType", SqlDbType.Int).Value = SubOrderType;
                }

                cmd.CommandText = cmd.CommandText + whrcnd;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                cmd.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = ProductSupplimentID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        #endregion

        #region methods for stockcounr

        internal override StockCountDetails.ListStockCountDetails GetStockCounts(long warehouseSupplID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockCount.CountDate ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StockCount WITH(NOLOCK) where WarehouseID = @WarehouseID)"
                    + " AS AllStockCount WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                return this.GetStockCountCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override int GetStockCountsCount(long warehouseSupplID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StockCount WITH(NOLOCK) where WarehouseID = @WarehouseID"), cn);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override StockCountDetails.ListStockCountDetails GetStockCounts(DateTime fromDate, DateTime toDate, long warehouseSupplID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockCount.CountDate ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StockCount WITH(NOLOCK) where WarehouseID = @WarehouseID AND (CountDate BETWEEN @FromCountDate AND @ToCountDate))"
                    + " AS AllStockCount WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;
                cmd.Parameters.Add("@FromCountDate", SqlDbType.DateTime).Value = fromDate;
                cmd.Parameters.Add("@ToCountDate", SqlDbType.DateTime).Value = toDate;

                cn.Open();
                return this.GetStockCountCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override int GetStockCountsCount(DateTime fromDate, DateTime toDate, long warehouseSupplID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StockCount WITH(NOLOCK) where WarehouseID = @WarehouseID  AND (CountDate BETWEEN @FromCountDate AND @ToCountDate)"), cn);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;
                cmd.Parameters.Add("@FromCountDate", SqlDbType.DateTime).Value = fromDate;
                cmd.Parameters.Add("@ToCountDate", SqlDbType.DateTime).Value = toDate;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        internal override StockCountDetails.ListStockCountDetails GetStockCountsProductID(long productSupplimentID, long warehouseSupplID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockCount.StockCountID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StockCount WITH(NOLOCK) where WarehouseID = @WarehouseID  AND  productid = @ProductID)"
                    + " AS AllStockCount WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productSupplimentID;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                return this.GetStockCountCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override int GetStockCountsProductIDCount(long productSupplimentID, long warehouseSupplID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StockCount WITH(NOLOCK) where WarehouseID = @WarehouseID  AND  productid = @productid"), cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productSupplimentID;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        #endregion
    }
}
