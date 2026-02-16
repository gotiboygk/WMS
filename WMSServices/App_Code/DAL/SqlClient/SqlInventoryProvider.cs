//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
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
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QI.DAL.Entity;
using QI.DAL.Provider;
using System.Transactions;

namespace QI.DAL.SqlClient.Inventory
{
    internal partial class DataProvider : InventoryProvider
    {
        // awb - expcetion
        // courier - completed
        // dnheader - exception
        // podetails - exception
        // poheader - exception
        // polog - exception
        // postatus - exception
        // prodcombination - exception
        // prodcut - complete
        // subprodinventory - exception
        // suppliers - complete
        // transactions - exceptiob

        #region methods for awb
        // ************************************************************
        //  Methods that deal with AWB
        // ************************************************************


        /// <summary>
        /// Returns a collection with all AWBDetails
        /// </summary>
        internal override AWBDetails.ListAWBDetails GetAWBs(string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "AWB.ShipID, AWB.ShipNo, AWB.AWB, AWB.CourierID ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM AWB  WITH(NOLOCK)) AS AllAWB WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cn.Open();
            //    return this.GetAWBCollectionFromReader(ExecuteReader(cmd));
            //}

            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of AWB
        /// </summary>
        internal override int GetAWBsCount()
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM AWB WITH(NOLOCK)", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            throw new Exception("The method or operation is not implemented.");
        }


        #region parent based
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all AWBDetails filtered by id
        /// </summary>
        internal override AWBDetails GetAWBByID(Int64 shipID, decimal shipNo, string aWB, string courierID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM AWB WITH(NOLOCK) WHERE shipID = @ShipID AND shipNo = @ShipNo AND aWB = @AWB AND courierID = @CourierID", cn);
            //    cmd.Parameters.Add("@ShipID", SqlDbType.BigInt).Value = shipID;
            //    cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = shipNo;
            //    cmd.Parameters.Add("@AWB", SqlDbType.VarChar).Value = aWB;
            //    cmd.Parameters.Add("@CourierID", SqlDbType.Char).Value = courierID;

            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
            //    if (reader.Read())
            //    {
            //        return this.GetAWBFromReader(reader);
            //    }
            //    else
            //    {
            //       return null;
            //    }
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Insert a AWBDetails
        /// </summary>
        internal override int InsertAWB(AWBDetails aWB)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO AWB (ShipID, ShipNo, AWB, CourierID, Amount, courier) VALUES (@ShipID, @ShipNo, @AWB, @CourierID, @Amount, @courier);SELECT SCOPE_IDENTITY()", cn);        
            //    cmd.Parameters.Add("@ShipID", SqlDbType.BigInt).Value = aWB.ShipID;
            //    cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = aWB.ShipNo;
            //    cmd.Parameters.Add("@AWB", SqlDbType.VarChar).Value = aWB.AWBProperty;
            //    cmd.Parameters.Add("@CourierID", SqlDbType.Char).Value = aWB.CourierID;
            //    cmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = (object)aWB.Amount ?? DBNull.Value;
            //    cmd.Parameters.Add("@courier", SqlDbType.VarChar).Value = (object)aWB.Courier ?? DBNull.Value;
            //    cn.Open();

            //    int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
            //    return ret;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a AWBDetails
        /// </summary>
        internal override bool UpdateAWB(AWBDetails aWB)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE AWB SET ShipID = @ShipID, ShipNo = @ShipNo, AWB = @AWB, CourierID = @CourierID, Amount = @Amount, courier = @courier WHERE shipID = @ShipID AND shipNo = @ShipNo AND aWB = @AWB AND courierID = @CourierID", cn);
            //    cmd.Parameters.Add("@ShipID", SqlDbType.BigInt).Value = aWB.ShipID;
            //    cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = aWB.ShipNo;
            //    cmd.Parameters.Add("@AWB", SqlDbType.VarChar).Value = aWB.AWBProperty;
            //    cmd.Parameters.Add("@CourierID", SqlDbType.Char).Value = aWB.CourierID;
            //    cmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = (object)aWB.Amount ?? DBNull.Value;
            //    cmd.Parameters.Add("@courier", SqlDbType.VarChar).Value = (object)aWB.Courier ?? DBNull.Value;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a AWB
        /// </summary>
        internal override bool DeleteAWB(Int64 shipID, decimal shipNo, string aWB, string courierID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM AWB WHERE shipID = @ShipID AND shipNo = @ShipNo AND aWB = @AWB AND courierID = @CourierID", cn);
            //    cmd.Parameters.Add("@ShipID", SqlDbType.BigInt).Value = shipID;
            //    cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = shipNo;
            //    cmd.Parameters.Add("@AWB", SqlDbType.VarChar).Value = aWB;
            //    cmd.Parameters.Add("@CourierID", SqlDbType.Char).Value = courierID;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region methods for courier
        // ************************************************************
        //  Methods that deal with Courier
        // ************************************************************

        /// <summary>
        /// Returns a collection with all CourierDetails
        /// </summary>
        internal override CourierDetails.ListCourierDetails GetCouriers(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetCouriers", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@SortExpression", SqlDbType.Text).Value = sortExpression;
                cn.Open();

                return this.GetCourierCollectionFromReader(cmd.ExecuteReader());
            }

            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "Courier.ID ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM Courier WITH(NOLOCK)) AS AllCourier WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);

            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cn.Open();
            //    return this.GetCourierCollectionFromReader(ExecuteReader(cmd));
            //}
        }

        /// <summary>
        /// Returns the total number of Courier
        /// </summary>
        internal override int GetCouriersCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetCouriersCount", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                return (int)this.ExecuteScalar(cmd);
            }

            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Courier WITH(NOLOCK)", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
        }

        #region parent based
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all CourierDetails filtered by id
        /// </summary>
        internal override CourierDetails GetCourierByID(string iD)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetCourierByID", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ID", SqlDbType.Text).Value = iD;
                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                return reader.Read() ? this.GetCourierFromReader(reader) : null;
            }

            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM Courier WITH(NOLOCK) WHERE iD = @ID", cn);
            //    cmd.Parameters.Add("@ID", SqlDbType.Char).Value = iD;

            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
            //    if (reader.Read())
            //    {
            //        return this.GetCourierFromReader(reader);
            //    }
            //    else
            //    {
            //        return null;
            //    }
            //}
        }

        /// <summary>
        /// Insert a CourierDetails
        /// </summary>
        internal override int InsertCourier(CourierDetails courier)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO Courier (ID, IsValid, Fullname, TrackURL, AutoAWB, NeedAWB, SubCharge, MarkUp, ShowCountryCode) VALUES (@ID, @IsValid, @Fullname, @TrackURL, @AutoAWB, @NeedAWB, @SubCharge, @MarkUp, @ShowCountryCode)", cn);        
            //    cmd.Parameters.Add("@ID", SqlDbType.Char).Value = courier.ID;
            //    cmd.Parameters.Add("@IsValid", SqlDbType.Char).Value = (object)courier.IsValid ?? DBNull.Value;
            //    cmd.Parameters.Add("@Fullname", SqlDbType.VarChar).Value = courier.Fullname;
            //    cmd.Parameters.Add("@TrackURL", SqlDbType.VarChar).Value = (object)courier.TrackURL ?? DBNull.Value;
            //    cmd.Parameters.Add("@AutoAWB", SqlDbType.Bit).Value = (object)courier.AutoAWB ?? DBNull.Value;
            //    cmd.Parameters.Add("@NeedAWB", SqlDbType.Bit).Value = courier.NeedAWB;
            //    cmd.Parameters.Add("@SubCharge", SqlDbType.Decimal).Value = (object)courier.SubCharge ?? DBNull.Value;
            //    cmd.Parameters.Add("@MarkUp", SqlDbType.Decimal).Value = (object)courier.MarkUp ?? DBNull.Value;
            //    cmd.Parameters.Add("@ShowCountryCode", SqlDbType.TinyInt).Value = courier.ShowCountryCode;
            //    cn.Open();

            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a CourierDetails
        /// </summary>
        internal override bool UpdateCourier(CourierDetails courier)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE Courier SET IsValid = @IsValid, Fullname = @Fullname, TrackURL = @TrackURL, AutoAWB = @AutoAWB, NeedAWB = @NeedAWB, SubCharge = @SubCharge, MarkUp = @MarkUp, ShowCountryCode = @ShowCountryCode WHERE iD = @ID", cn);
            //    cmd.Parameters.Add("@ID", SqlDbType.Char).Value = courier.ID;
            //    cmd.Parameters.Add("@IsValid", SqlDbType.Char).Value = (object)courier.IsValid ?? DBNull.Value;
            //    cmd.Parameters.Add("@Fullname", SqlDbType.VarChar).Value = courier.Fullname;
            //    cmd.Parameters.Add("@TrackURL", SqlDbType.VarChar).Value = (object)courier.TrackURL ?? DBNull.Value;
            //    cmd.Parameters.Add("@AutoAWB", SqlDbType.Bit).Value = (object)courier.AutoAWB ?? DBNull.Value;
            //    cmd.Parameters.Add("@NeedAWB", SqlDbType.Bit).Value = courier.NeedAWB;
            //    cmd.Parameters.Add("@SubCharge", SqlDbType.Decimal).Value = (object)courier.SubCharge ?? DBNull.Value;
            //    cmd.Parameters.Add("@MarkUp", SqlDbType.Decimal).Value = (object)courier.MarkUp ?? DBNull.Value;
            //    cmd.Parameters.Add("@ShowCountryCode", SqlDbType.TinyInt).Value = courier.ShowCountryCode;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a Courier
        /// </summary>
        internal override bool DeleteCourier(string iD)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM Courier WHERE iD = @ID", cn);
            //    cmd.Parameters.Add("@ID", SqlDbType.Char).Value = iD;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region methods for dndetails
        // ************************************************************
        //  Methods that deal with DNDetail
        // ************************************************************

        /// <summary>
        /// Returns a collection with all DNDetailDetails
        /// </summary>
        internal override DNDetailDetails.ListDNDetailDetails GetDNDetails(string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "DNDetails.DNDetailID ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM DNDetails) AS AllDNDetail WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cn.Open();
            //    return this.GetDNDetailCollectionFromReader(ExecuteReader(cmd));
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of DNDetail
        /// </summary>
        internal override int GetDNDetailsCount()
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM DNDetails", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        #region parent based
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all DNDetailDetails filtered by id
        /// </summary>
        internal override DNDetailDetails GetDNDetailByID(Int64 dNDetailID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM DNDetails WHERE dNDetailID = @DNDetailID", cn);
            //    cmd.Parameters.Add("@DNDetailID", SqlDbType.BigInt).Value = dNDetailID;

            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
            //    if (reader.Read())
            //    {
            //        return this.GetDNDetailFromReader(reader);
            //    }
            //    else
            //    {
            //       return null;
            //    }
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Insert a DNDetailDetails
        /// </summary>
        internal override int InsertDNDetail(DNDetailDetails dNDetail)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO DNDetails (DNID, DNNo, SupplierID, MasterLotNo, PONo, ProdCode, SubProdCode, ProdQuantity, SubProdQuantity, UserID, CreateDate) VALUES (@DNID, @DNNo, @SupplierID, @MasterLotNo, @PONo, @ProdCode, @SubProdCode, @ProdQuantity, @SubProdQuantity, @UserID, @CreateDate);SELECT SCOPE_IDENTITY()", cn);        
            //    cmd.Parameters.Add("@DNID", SqlDbType.BigInt).Value = dNDetail.DNID;
            //    cmd.Parameters.Add("@DNNo", SqlDbType.VarChar).Value = dNDetail.DNNo;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = dNDetail.SupplierID;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = dNDetail.MasterLotNo;
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = dNDetail.PONo;
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = dNDetail.ProdCode;
            //    cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = dNDetail.SubProdCode;
            //    cmd.Parameters.Add("@ProdQuantity", SqlDbType.BigInt).Value = dNDetail.ProdQuantity;
            //    cmd.Parameters.Add("@SubProdQuantity", SqlDbType.BigInt).Value = dNDetail.SubProdQuantity;
            //    cmd.Parameters.Add("@UserID", SqlDbType.Char).Value = dNDetail.UserID;
            //    cmd.Parameters.Add("@CreateDate", SqlDbType.DateTime).Value = dNDetail.CreateDate;
            //    cn.Open();

            //    int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
            //    return ret;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a DNDetailDetails
        /// </summary>
        internal override bool UpdateDNDetail(DNDetailDetails dNDetail)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE DNDetails SET DNID = @DNID, DNNo = @DNNo, SupplierID = @SupplierID, MasterLotNo = @MasterLotNo, PONo = @PONo, ProdCode = @ProdCode, SubProdCode = @SubProdCode, ProdQuantity = @ProdQuantity, SubProdQuantity = @SubProdQuantity, UserID = @UserID, CreateDate = @CreateDate WHERE dNDetailID = @DNDetailID", cn);
            //    cmd.Parameters.Add("@DNDetailID", SqlDbType.BigInt).Value = dNDetail.DNDetailID;
            //    cmd.Parameters.Add("@DNID", SqlDbType.BigInt).Value = dNDetail.DNID;
            //    cmd.Parameters.Add("@DNNo", SqlDbType.VarChar).Value = dNDetail.DNNo;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = dNDetail.SupplierID;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = dNDetail.MasterLotNo;
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = dNDetail.PONo;
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = dNDetail.ProdCode;
            //    cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = dNDetail.SubProdCode;
            //    cmd.Parameters.Add("@ProdQuantity", SqlDbType.BigInt).Value = dNDetail.ProdQuantity;
            //    cmd.Parameters.Add("@SubProdQuantity", SqlDbType.BigInt).Value = dNDetail.SubProdQuantity;
            //    cmd.Parameters.Add("@UserID", SqlDbType.Char).Value = dNDetail.UserID;
            //    cmd.Parameters.Add("@CreateDate", SqlDbType.DateTime).Value = dNDetail.CreateDate;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a DNDetail
        /// </summary>
        internal override bool DeleteDNDetail(Int64 dNDetailID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM DNDetails WHERE dNDetailID = @DNDetailID", cn);
            //    cmd.Parameters.Add("@DNDetailID", SqlDbType.BigInt).Value = dNDetailID;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region methods for dnheader
        // ************************************************************
        //  Methods that deal with DNHeader
        // ************************************************************


        /// <summary>
        /// Returns a collection with all DNHeaderDetails
        /// </summary>
        internal override DNHeaderDetails.ListDNHeaderDetails GetDNHeaders(string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "DNHeader.DNID ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM DNHeader) AS AllDNHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cn.Open();
            //    return this.GetDNHeaderCollectionFromReader(ExecuteReader(cmd));
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of DNHeader
        /// </summary>
        internal override int GetDNHeadersCount()
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM DNHeader", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        #region parent based
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all DNHeaderDetails filtered by id
        /// </summary>
        internal override DNHeaderDetails GetDNHeaderByID(Int64 dNID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM DNHeader WHERE dNID = @DNID", cn);
            //    cmd.Parameters.Add("@DNID", SqlDbType.BigInt).Value = dNID;

            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
            //    if (reader.Read())
            //    {
            //        return this.GetDNHeaderFromReader(reader);
            //    }
            //    else
            //    {
            //       return null;
            //    }
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Insert a DNHeaderDetails
        /// </summary>
        internal override int InsertDNHeader(DNHeaderDetails dNHeader)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO DNHeader (WarehouseID, DNNo, SupplierID, ReceiveDate, AWBNo, UserID, CreateDate, Remark) VALUES (@WarehouseID, @DNNo, @SupplierID, @ReceiveDate, @AWBNo, @UserID, @CreateDate, @Remark);SELECT SCOPE_IDENTITY()", cn);        
            //    cmd.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = (object)dNHeader.WarehouseID ?? DBNull.Value;
            //    cmd.Parameters.Add("@DNNo", SqlDbType.VarChar).Value = dNHeader.DNNo;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = dNHeader.SupplierID;
            //    cmd.Parameters.Add("@ReceiveDate", SqlDbType.DateTime).Value = dNHeader.ReceiveDate;
            //    cmd.Parameters.Add("@AWBNo", SqlDbType.VarChar).Value = (object)dNHeader.AWBNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@UserID", SqlDbType.Char).Value = dNHeader.UserID;
            //    cmd.Parameters.Add("@CreateDate", SqlDbType.DateTime).Value = dNHeader.CreateDate;
            //    cmd.Parameters.Add("@Remark", SqlDbType.VarChar).Value = (object)dNHeader.Remark ?? DBNull.Value;
            //    cn.Open();

            //    int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
            //    return ret;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a DNHeaderDetails
        /// </summary>
        internal override bool UpdateDNHeader(DNHeaderDetails dNHeader)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE DNHeader SET WarehouseID = @WarehouseID, DNNo = @DNNo, SupplierID = @SupplierID, ReceiveDate = @ReceiveDate, AWBNo = @AWBNo, UserID = @UserID, CreateDate = @CreateDate, Remark = @Remark WHERE dNID = @DNID", cn);
            //    cmd.Parameters.Add("@DNID", SqlDbType.BigInt).Value = dNHeader.DNID;
            //    cmd.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = (object)dNHeader.WarehouseID ?? DBNull.Value;
            //    cmd.Parameters.Add("@DNNo", SqlDbType.VarChar).Value = dNHeader.DNNo;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = dNHeader.SupplierID;
            //    cmd.Parameters.Add("@ReceiveDate", SqlDbType.DateTime).Value = dNHeader.ReceiveDate;
            //    cmd.Parameters.Add("@AWBNo", SqlDbType.VarChar).Value = (object)dNHeader.AWBNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@UserID", SqlDbType.Char).Value = dNHeader.UserID;
            //    cmd.Parameters.Add("@CreateDate", SqlDbType.DateTime).Value = dNHeader.CreateDate;
            //    cmd.Parameters.Add("@Remark", SqlDbType.VarChar).Value = (object)dNHeader.Remark ?? DBNull.Value;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a DNHeader
        /// </summary>
        internal override bool DeleteDNHeader(Int64 dNID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM DNHeader WHERE dNID = @DNID", cn);
            //    cmd.Parameters.Add("@DNID", SqlDbType.BigInt).Value = dNID;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region methods for podetails
        // ************************************************************
        //  Methods that deal with PODetail
        // ************************************************************


        /// <summary>
        /// Returns a collection with all PODetailDetails
        /// </summary>
        internal override PODetailDetails.ListPODetailDetails GetPODetails(string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "PODetails.PODetailID ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM PODetails) AS AllPODetail WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cn.Open();
            //    return this.GetPODetailCollectionFromReader(ExecuteReader(cmd));
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of PODetail
        /// </summary>
        internal override int GetPODetailsCount()
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM PODetails", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            throw new Exception("The method or operation is not implemented.");
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all PODetailDetails by PONoSupplierIDMasterLotNo
        /// </summary>
        internal override PODetailDetails.ListPODetailDetails GetPODetailsPONoSupplierIDMasterLotNo(decimal pono, string supplierid, int masterlotno, string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "PODetails.PODetailID ASC");
            //    string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
            //        + " AS RowNum FROM PODetails where pono = @PONo AND supplierid = @SupplierID AND masterlotno = @MasterLotNo)"
            //        + " AS AllPODetail WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

            //    SqlCommand cmd = new SqlCommand(SQLString, cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pono;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplierid;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = masterlotno;

            //    cn.Open();
            //    return this.GetPODetailCollectionFromReader(ExecuteReader(cmd));
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of PODetailDetails by PONoSupplierIDMasterLotNo
        /// </summary>
        internal override int GetPODetailsPONoSupplierIDMasterLotNoCount(decimal pono, string supplierid, int masterlotno)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM PODetails where pono = @pono AND supplierid = @supplierid AND masterlotno = @masterlotno"), cn);
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pono;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplierid;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = masterlotno;

            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}

            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all PODetailDetails filtered by id
        /// </summary>
        internal override PODetailDetails GetPODetailByID(Int64 pODetailID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM PODetails WHERE pODetailID = @PODetailID", cn);
            //    cmd.Parameters.Add("@PODetailID", SqlDbType.BigInt).Value = pODetailID;

            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
            //    if (reader.Read())
            //    {
            //        return this.GetPODetailFromReader(reader);
            //    }
            //    else
            //    {
            //       return null;
            //    }
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Insert a PODetailDetails
        /// </summary>
        internal override int InsertPODetail(PODetailDetails pODetail)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO PODetails (PONo, SupplierID, MasterLotNo, ProdCode, SubProdCode, ProdQuantity, SubProdQuantity, UnitPrice, MintingCost, UserID, CreateDate) VALUES (@PONo, @SupplierID, @MasterLotNo, @ProdCode, @SubProdCode, @ProdQuantity, @SubProdQuantity, @UnitPrice, @MintingCost, @UserID, @CreateDate);SELECT SCOPE_IDENTITY()", cn);        
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pODetail.PONo;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = pODetail.SupplierID;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = pODetail.MasterLotNo;
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = pODetail.ProdCode;
            //    cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = pODetail.SubProdCode;
            //    cmd.Parameters.Add("@ProdQuantity", SqlDbType.BigInt).Value = pODetail.ProdQuantity;
            //    cmd.Parameters.Add("@SubProdQuantity", SqlDbType.BigInt).Value = pODetail.SubProdQuantity;
            //    cmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = pODetail.UnitPrice;
            //    cmd.Parameters.Add("@MintingCost", SqlDbType.Decimal).Value = pODetail.MintingCost;
            //    cmd.Parameters.Add("@UserID", SqlDbType.Char).Value = pODetail.UserID;
            //    cmd.Parameters.Add("@CreateDate", SqlDbType.DateTime).Value = pODetail.CreateDate;
            //    cn.Open();

            //    int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
            //    return ret;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a PODetailDetails
        /// </summary>
        internal override bool UpdatePODetail(PODetailDetails pODetail)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE PODetails SET PONo = @PONo, SupplierID = @SupplierID, MasterLotNo = @MasterLotNo, ProdCode = @ProdCode, SubProdCode = @SubProdCode, ProdQuantity = @ProdQuantity, SubProdQuantity = @SubProdQuantity, UnitPrice = @UnitPrice, MintingCost = @MintingCost, UserID = @UserID, CreateDate = @CreateDate WHERE pODetailID = @PODetailID", cn);
            //    cmd.Parameters.Add("@PODetailID", SqlDbType.BigInt).Value = pODetail.PODetailID;
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pODetail.PONo;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = pODetail.SupplierID;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = pODetail.MasterLotNo;
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = pODetail.ProdCode;
            //    cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = pODetail.SubProdCode;
            //    cmd.Parameters.Add("@ProdQuantity", SqlDbType.BigInt).Value = pODetail.ProdQuantity;
            //    cmd.Parameters.Add("@SubProdQuantity", SqlDbType.BigInt).Value = pODetail.SubProdQuantity;
            //    cmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = pODetail.UnitPrice;
            //    cmd.Parameters.Add("@MintingCost", SqlDbType.Decimal).Value = pODetail.MintingCost;
            //    cmd.Parameters.Add("@UserID", SqlDbType.Char).Value = pODetail.UserID;
            //    cmd.Parameters.Add("@CreateDate", SqlDbType.DateTime).Value = pODetail.CreateDate;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a PODetail
        /// </summary>
        internal override bool DeletePODetail(Int64 pODetailID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM PODetails WHERE pODetailID = @PODetailID", cn);
            //    cmd.Parameters.Add("@PODetailID", SqlDbType.BigInt).Value = pODetailID;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region methods for poheader
        // ************************************************************
        //  Methods that deal with POHeader
        // ************************************************************


        /// <summary>
        /// Returns a collection with all POHeaderDetails
        /// </summary>
        internal override POHeaderDetails.ListPOHeaderDetails GetPOHeaders(string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "POHeader.PONo, POHeader.SupplierID, POHeader.MasterLotNo ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM POHeader) AS AllPOHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cn.Open();
            //    return this.GetPOHeaderCollectionFromReader(ExecuteReader(cmd));
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of POHeader
        /// </summary>
        internal override int GetPOHeadersCount()
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM POHeader", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            throw new Exception("The method or operation is not implemented.");
        }


        #region parent based
        #endregion

        #region many to many

        /// <summary>
        /// Returns a collection with all POStatusDetails filtered by primary key
        /// </summary>
        internal override POStatusDetails.ListPOStatusDetails GetPOStatusListFromPOHeader(decimal pONo, string supplierID, int masterLotNo, string sortExpression, int pageIndex, int pageSize)
        {
            //            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //            {
            //                string SQLOrderBy = string.Format("SELECT AllPOHeader.*, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "Status ASC");
            //                string SQLString = @"SELECT TOP(@End) * FROM 
            //                (" + SQLOrderBy + @") AS RowNum FROM
            //                 (SELECT POStatuss.*, 
            //                  ROW_NUMBER() OVER (partition BY POStatuss.Status order by POStatuss.Status) as GrpRowNum
            //                  FROM POLog
            //                  inner join POHeader on 
            //                  POHeader.PONo = POLog.PONo AND POHeader.SupplierID = POLog.SupplierID AND POHeader.MasterLotNo = POLog.MasterLotNo
            //                  inner join POStatuss on 
            //                  POStatuss.Status = POLog.Status
            //                  where POHeader.PONo = @PONo AND POHeader.SupplierID = @SupplierID AND POHeader.MasterLotNo = @MasterLotNo)
            //                  AS AllPOHeader WHERE GrpRowNum = 1) as AllPOStatus
            //                WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

            //                SqlCommand cmd = new SqlCommand(SQLString, cn);
            //                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //                cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pONo;
            //                cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplierID;
            //                cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = masterLotNo;

            //                cn.Open(); 
            //                return this.GetPOStatusCollectionFromReader(ExecuteReader(cmd));
            //            }
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of POStatusDetails rows
        /// </summary>
        internal override int GetPOStatusListFromPOHeaderCount(decimal pONo, string supplierID, int masterLotNo)
        {
            //            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //            {
            //                string SQLString = @"select count(distinct POStatuss.Status) from POLog
            //                  inner join POHeader on 
            //                  POHeader.PONo = POLog.PONo AND POHeader.SupplierID = POLog.SupplierID AND POHeader.MasterLotNo = POLog.MasterLotNo
            //                  inner join POStatuss on 
            //                  POStatuss.Status = POLog.Status
            //                where POHeader.PONo = @PONo AND POHeader.SupplierID = @SupplierID AND POHeader.MasterLotNo = @MasterLotNo";

            //                SqlCommand cmd = new SqlCommand(SQLString, cn);
            //                cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pONo;
            //                cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplierID;
            //                cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = masterLotNo;

            //                cn.Open();
            //                return (int)this.ExecuteScalar(cmd);
            //            }
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all POHeaderDetails filtered by id
        /// </summary>
        internal override POHeaderDetails GetPOHeaderByID(decimal pONo, string supplierID, int masterLotNo)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM POHeader WHERE pONo = @PONo AND supplierID = @SupplierID AND masterLotNo = @MasterLotNo", cn);
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pONo;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplierID;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = masterLotNo;

            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
            //    if (reader.Read())
            //    {
            //        return this.GetPOHeaderFromReader(reader);
            //    }
            //    else
            //    {
            //       return null;
            //    }
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Insert a POHeaderDetails
        /// </summary>
        internal override int InsertPOHeader(POHeaderDetails pOHeader)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO POHeader (PONo, SupplierID, MasterLotNo, PODate, POPriority, Currency, ExRate, UserID, CreateDate, RefNo, DeliveryDate, warehouseid) VALUES (@PONo, @SupplierID, @MasterLotNo, @PODate, @POPriority, @Currency, @ExRate, @UserID, @CreateDate, @RefNo, @DeliveryDate, @warehouseid)", cn);        
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pOHeader.PONo;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = pOHeader.SupplierID;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = pOHeader.MasterLotNo;
            //    cmd.Parameters.Add("@PODate", SqlDbType.DateTime).Value = pOHeader.PODate;
            //    cmd.Parameters.Add("@POPriority", SqlDbType.TinyInt).Value = pOHeader.POPriority;
            //    cmd.Parameters.Add("@Currency", SqlDbType.Char).Value = pOHeader.Currency;
            //    cmd.Parameters.Add("@ExRate", SqlDbType.Float).Value = pOHeader.ExRate;
            //    cmd.Parameters.Add("@UserID", SqlDbType.Char).Value = pOHeader.UserID;
            //    cmd.Parameters.Add("@CreateDate", SqlDbType.DateTime).Value = pOHeader.CreateDate;
            //    cmd.Parameters.Add("@RefNo", SqlDbType.VarChar).Value = (object)pOHeader.RefNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@DeliveryDate", SqlDbType.DateTime).Value = (object)pOHeader.DeliveryDate ?? DBNull.Value;
            //    cmd.Parameters.Add("@warehouseid", SqlDbType.Int).Value = pOHeader.Warehouseid;
            //    cn.Open();

            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a POHeaderDetails
        /// </summary>
        internal override bool UpdatePOHeader(POHeaderDetails pOHeader)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE POHeader SET PONo = @PONo, SupplierID = @SupplierID, MasterLotNo = @MasterLotNo, PODate = @PODate, POPriority = @POPriority, Currency = @Currency, ExRate = @ExRate, UserID = @UserID, CreateDate = @CreateDate, RefNo = @RefNo, DeliveryDate = @DeliveryDate, warehouseid = @warehouseid WHERE pONo = @PONo AND supplierID = @SupplierID AND masterLotNo = @MasterLotNo", cn);
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pOHeader.PONo;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = pOHeader.SupplierID;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = pOHeader.MasterLotNo;
            //    cmd.Parameters.Add("@PODate", SqlDbType.DateTime).Value = pOHeader.PODate;
            //    cmd.Parameters.Add("@POPriority", SqlDbType.TinyInt).Value = pOHeader.POPriority;
            //    cmd.Parameters.Add("@Currency", SqlDbType.Char).Value = pOHeader.Currency;
            //    cmd.Parameters.Add("@ExRate", SqlDbType.Float).Value = pOHeader.ExRate;
            //    cmd.Parameters.Add("@UserID", SqlDbType.Char).Value = pOHeader.UserID;
            //    cmd.Parameters.Add("@CreateDate", SqlDbType.DateTime).Value = pOHeader.CreateDate;
            //    cmd.Parameters.Add("@RefNo", SqlDbType.VarChar).Value = (object)pOHeader.RefNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@DeliveryDate", SqlDbType.DateTime).Value = (object)pOHeader.DeliveryDate ?? DBNull.Value;
            //    cmd.Parameters.Add("@warehouseid", SqlDbType.Int).Value = pOHeader.Warehouseid;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a POHeader
        /// </summary>
        internal override bool DeletePOHeader(decimal pONo, string supplierID, int masterLotNo)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM POHeader WHERE pONo = @PONo AND supplierID = @SupplierID AND masterLotNo = @MasterLotNo", cn);
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pONo;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplierID;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = masterLotNo;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region methods for polog
        // ************************************************************
        //  Methods that deal with POLog
        // ************************************************************


        /// <summary>
        /// Returns a collection with all POLogDetails
        /// </summary>
        internal override POLogDetails.ListPOLogDetails GetPOLogs(string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "POLog.PONo, POLog.SupplierID, POLog.MasterLotNo, POLog.DateCreated ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM POLog) AS AllPOLog WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cn.Open();
            //    return this.GetPOLogCollectionFromReader(ExecuteReader(cmd));
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of POLog
        /// </summary>
        internal override int GetPOLogsCount()
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM POLog", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            throw new Exception("The method or operation is not implemented.");
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all POLogDetails by PONoSupplierIDMasterLotNo
        /// </summary>
        internal override POLogDetails.ListPOLogDetails GetPOLogsPONoSupplierIDMasterLotNo(decimal pono, string supplierid, int masterlotno, string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "POLog.PONo, POLog.SupplierID, POLog.MasterLotNo, POLog.DateCreated ASC");
            //    string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
            //        + " AS RowNum FROM POLog where pono = @PONo AND supplierid = @SupplierID AND masterlotno = @MasterLotNo)"
            //        + " AS AllPOLog WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

            //    SqlCommand cmd = new SqlCommand(SQLString, cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pono;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplierid;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = masterlotno;

            //    cn.Open();
            //    return this.GetPOLogCollectionFromReader(ExecuteReader(cmd));
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of POLogDetails by PONoSupplierIDMasterLotNo
        /// </summary>
        internal override int GetPOLogsPONoSupplierIDMasterLotNoCount(decimal pono, string supplierid, int masterlotno)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM POLog where pono = @pono AND supplierid = @supplierid AND masterlotno = @masterlotno"), cn);
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pono;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplierid;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = masterlotno;

            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        ///  Returns a collection with all POLogDetails by Status
        /// </summary>
        internal override POLogDetails.ListPOLogDetails GetPOLogsStatus(Byte status, string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "POLog.PONo, POLog.SupplierID, POLog.MasterLotNo, POLog.DateCreated ASC");
            //    string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
            //        + " AS RowNum FROM POLog where status = @Status)"
            //        + " AS AllPOLog WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

            //    SqlCommand cmd = new SqlCommand(SQLString, cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = status;

            //    cn.Open();
            //    return this.GetPOLogCollectionFromReader(ExecuteReader(cmd));
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of POLogDetails by Status
        /// </summary>
        internal override int GetPOLogsStatusCount(Byte status)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM POLog where status = @status"), cn);
            //    cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = status;

            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all POLogDetails filtered by id
        /// </summary>
        internal override POLogDetails GetPOLogByID(decimal pONo, string supplierID, int masterLotNo, DateTime dateCreated)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM POLog WHERE pONo = @PONo AND supplierID = @SupplierID AND masterLotNo = @MasterLotNo AND dateCreated = @DateCreated", cn);
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pONo;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplierID;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = masterLotNo;
            //    cmd.Parameters.Add("@DateCreated", SqlDbType.DateTime).Value = dateCreated;

            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
            //    if (reader.Read())
            //    {
            //        return this.GetPOLogFromReader(reader);
            //    }
            //    else
            //    {
            //       return null;
            //    }
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Insert a POLogDetails
        /// </summary>
        internal override int InsertPOLog(POLogDetails pOLog)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO POLog (PONo, SupplierID, MasterLotNo, DateCreated, UserID, RefPONo, RefMasterLotNo, DNID, Status, Remark) VALUES (@PONo, @SupplierID, @MasterLotNo, @DateCreated, @UserID, @RefPONo, @RefMasterLotNo, @DNID, @Status, @Remark)", cn);        
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pOLog.PONo;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = pOLog.SupplierID;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = pOLog.MasterLotNo;
            //    cmd.Parameters.Add("@DateCreated", SqlDbType.DateTime).Value = pOLog.DateCreated;
            //    cmd.Parameters.Add("@UserID", SqlDbType.Char).Value = pOLog.UserID;
            //    cmd.Parameters.Add("@RefPONo", SqlDbType.Decimal).Value = pOLog.RefPONo;
            //    cmd.Parameters.Add("@RefMasterLotNo", SqlDbType.Int).Value = pOLog.RefMasterLotNo;
            //    cmd.Parameters.Add("@DNID", SqlDbType.BigInt).Value = pOLog.DNID;
            //    cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = pOLog.Status;
            //    cmd.Parameters.Add("@Remark", SqlDbType.VarChar).Value = pOLog.Remark;
            //    cn.Open();

            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a POLogDetails
        /// </summary>
        internal override bool UpdatePOLog(POLogDetails pOLog)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE POLog SET PONo = @PONo, SupplierID = @SupplierID, MasterLotNo = @MasterLotNo, DateCreated = @DateCreated, UserID = @UserID, RefPONo = @RefPONo, RefMasterLotNo = @RefMasterLotNo, DNID = @DNID, Status = @Status, Remark = @Remark WHERE pONo = @PONo AND supplierID = @SupplierID AND masterLotNo = @MasterLotNo AND dateCreated = @DateCreated", cn);
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pOLog.PONo;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = pOLog.SupplierID;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = pOLog.MasterLotNo;
            //    cmd.Parameters.Add("@DateCreated", SqlDbType.DateTime).Value = pOLog.DateCreated;
            //    cmd.Parameters.Add("@UserID", SqlDbType.Char).Value = pOLog.UserID;
            //    cmd.Parameters.Add("@RefPONo", SqlDbType.Decimal).Value = pOLog.RefPONo;
            //    cmd.Parameters.Add("@RefMasterLotNo", SqlDbType.Int).Value = pOLog.RefMasterLotNo;
            //    cmd.Parameters.Add("@DNID", SqlDbType.BigInt).Value = pOLog.DNID;
            //    cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = pOLog.Status;
            //    cmd.Parameters.Add("@Remark", SqlDbType.VarChar).Value = pOLog.Remark;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a POLog
        /// </summary>
        internal override bool DeletePOLog(decimal pONo, string supplierID, int masterLotNo, DateTime dateCreated)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM POLog WHERE pONo = @PONo AND supplierID = @SupplierID AND masterLotNo = @MasterLotNo AND dateCreated = @DateCreated", cn);
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = pONo;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplierID;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = masterLotNo;
            //    cmd.Parameters.Add("@DateCreated", SqlDbType.DateTime).Value = dateCreated;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region methods for postatus
        // ************************************************************
        //  Methods that deal with POStatu
        // ************************************************************


        /// <summary>
        /// Returns a collection with all POStatusDetails
        /// </summary>
        internal override POStatusDetails.ListPOStatusDetails GetPOStatuses(string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "POStatus.Status ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM POStatus) AS AllPOStatus WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cn.Open();
            //    return this.GetPOStatusCollectionFromReader(ExecuteReader(cmd));
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of POStatus
        /// </summary>
        internal override int GetPOStatusesCount()
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM POStatus", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            throw new Exception("The method or operation is not implemented.");
        }


        #region parent based
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all POStatusDetails filtered by id
        /// </summary>
        internal override POStatusDetails GetPOStatusByID(Byte status)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM POStatus WHERE status = @Status", cn);
            //    cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = status;

            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
            //    if (reader.Read())
            //    {
            //        return this.GetPOStatusFromReader(reader);
            //    }
            //    else
            //    {
            //       return null;
            //    }
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Insert a POStatusDetails
        /// </summary>
        internal override int InsertPOStatus(POStatusDetails pOStatus)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO POStatus (Status, Description, DateCreated, IsActive) VALUES (@Status, @Description, @DateCreated, @IsActive)", cn);        
            //    cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = pOStatus.Status;
            //    cmd.Parameters.Add("@Description", SqlDbType.Char).Value = (object)pOStatus.Description ?? DBNull.Value;
            //    cmd.Parameters.Add("@DateCreated", SqlDbType.DateTime).Value = pOStatus.DateCreated;
            //    cmd.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = pOStatus.IsActive;
            //    cn.Open();

            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a POStatusDetails
        /// </summary>
        internal override bool UpdatePOStatus(POStatusDetails pOStatus)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE POStatus SET Description = @Description, DateCreated = @DateCreated, IsActive = @IsActive WHERE status = @Status", cn);
            //    cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = pOStatus.Status;
            //    cmd.Parameters.Add("@Description", SqlDbType.Char).Value = (object)pOStatus.Description ?? DBNull.Value;
            //    cmd.Parameters.Add("@DateCreated", SqlDbType.DateTime).Value = pOStatus.DateCreated;
            //    cmd.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = pOStatus.IsActive;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a POStatus
        /// </summary>
        internal override bool DeletePOStatus(Byte status)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM POStatus WHERE status = @Status", cn);
            //    cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = status;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region methods for prodcombination
        // ************************************************************
        //  Methods that deal with ProdCombination
        // ************************************************************


        /// <summary>
        /// Returns a collection with all ProdCombinationDetails
        /// </summary>
        internal override ProdCombinationDetails.ListProdCombinationDetails GetProdCombinations(string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "ProdCombination.ProdCode, ProdCombination.SubProdCode, ProdCombination.ProdType ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM ProdCombination) AS AllProdCombination WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cn.Open();
            //    return this.GetProdCombinationCollectionFromReader(ExecuteReader(cmd));
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of ProdCombination
        /// </summary>
        internal override int GetProdCombinationsCount()
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM ProdCombination", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            throw new Exception("The method or operation is not implemented.");
        }


        #region parent based
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all ProdCombinationDetails filtered by id
        /// </summary>
        internal override ProdCombinationDetails GetProdCombinationByID(string prodCode, string subProdCode, Byte prodType)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM ProdCombination WHERE prodCode = @ProdCode AND subProdCode = @SubProdCode AND prodType = @ProdType", cn);
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = prodCode;
            //    cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = subProdCode;
            //    cmd.Parameters.Add("@ProdType", SqlDbType.TinyInt).Value = prodType;

            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
            //    if (reader.Read())
            //    {
            //        return this.GetProdCombinationFromReader(reader);
            //    }
            //    else
            //    {
            //       return null;
            //    }
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Insert a ProdCombinationDetails
        /// </summary>
        internal override int InsertProdCombination(ProdCombinationDetails prodCombination)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO ProdCombination (ProdCode, SubProdCode, Quantity, ProdType, DateCreated, UserID) VALUES (@ProdCode, @SubProdCode, @Quantity, @ProdType, @DateCreated, @UserID)", cn);        
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = prodCombination.ProdCode;
            //    cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = prodCombination.SubProdCode;
            //    cmd.Parameters.Add("@Quantity", SqlDbType.Decimal).Value = prodCombination.Quantity;
            //    cmd.Parameters.Add("@ProdType", SqlDbType.TinyInt).Value = prodCombination.ProdType;
            //    cmd.Parameters.Add("@DateCreated", SqlDbType.DateTime).Value = prodCombination.DateCreated;
            //    cmd.Parameters.Add("@UserID", SqlDbType.VarChar).Value = prodCombination.UserID;
            //    cn.Open();

            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a ProdCombinationDetails
        /// </summary>
        internal override bool UpdateProdCombination(ProdCombinationDetails prodCombination)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE ProdCombination SET ProdCode = @ProdCode, SubProdCode = @SubProdCode, Quantity = @Quantity, ProdType = @ProdType, DateCreated = @DateCreated, UserID = @UserID WHERE prodCode = @ProdCode AND subProdCode = @SubProdCode AND prodType = @ProdType", cn);
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = prodCombination.ProdCode;
            //    cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = prodCombination.SubProdCode;
            //    cmd.Parameters.Add("@Quantity", SqlDbType.Decimal).Value = prodCombination.Quantity;
            //    cmd.Parameters.Add("@ProdType", SqlDbType.TinyInt).Value = prodCombination.ProdType;
            //    cmd.Parameters.Add("@DateCreated", SqlDbType.DateTime).Value = prodCombination.DateCreated;
            //    cmd.Parameters.Add("@UserID", SqlDbType.VarChar).Value = prodCombination.UserID;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a ProdCombination
        /// </summary>
        internal override bool DeleteProdCombination(string prodCode, string subProdCode, Byte prodType)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM ProdCombination WHERE prodCode = @ProdCode AND subProdCode = @SubProdCode AND prodType = @ProdType", cn);
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = prodCode;
            //    cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = subProdCode;
            //    cmd.Parameters.Add("@ProdType", SqlDbType.TinyInt).Value = prodType;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region methods for product
        // ************************************************************
        //  Methods that deal with Product
        // ************************************************************


        /// <summary>
        /// Returns a collection with all ProductDetails
        /// </summary>
        internal override ProductDetails.ListProductDetails GetProducts(string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Empty, cn);
            //    cmd.CommandType = CommandType.StoredProcedure;
            //    cmd.Parameters.AddWithValue("@Start", (pageIndex * pageSize) + 1);
            //    cmd.Parameters.AddWithValue("@End", ((pageIndex + 2) * pageSize));
            //    cn.Open();

            //    return this.GetProductCollectionFromReader(ExecuteReader(cmd));
            //}

            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Product.ProdCode ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_Product) AS AllProduct WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetProductCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of Product
        /// </summary>
        internal override int GetProductsCount()
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Empty, cn);
            //    cmd.CommandType = CommandType.StoredProcedure;
            //    cn.Open();

            //    return (int)this.ExecuteScalar(cmd);
            //}

            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_Product", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all ProductDetails filtered by id
        /// </summary>
        internal override ProductDetails GetProductByID(string prodCode)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Empty, cn);
            //    cmd.CommandType = CommandType.StoredProcedure;
            //    cmd.Parameters.AddWithValue("@ProdCode", prodCode);
            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);

            //    return reader.Read() ? this.GetProductFromReader(reader) : null;
            //}

            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_Product WHERE prodCode = @ProdCode", cn);
                cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = prodCode;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetProductFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a ProductDetails
        /// </summary>
        internal override int InsertProduct(ProductDetails product)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Empty, cn);
            //    cmd.CommandType = CommandType.StoredProcedure;
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = product.ProdCode;
            //    cmd.Parameters.Add("@ProdName", SqlDbType.VarChar).Value = product.ProdName;
            //    cmd.Parameters.Add("@MintName", SqlDbType.VarChar).Value = (object)product.MintName ?? DBNull.Value;
            //    cmd.Parameters.Add("@Category", SqlDbType.Char).Value = (object)product.Category ?? DBNull.Value;
            //    cmd.Parameters.Add("@Discontinued", SqlDbType.Bit).Value = (object)product.Discontinued ?? DBNull.Value;
            //    cmd.Parameters.Add("@Availability", SqlDbType.Int).Value = (object)product.Availability ?? DBNull.Value;
            //    cmd.Parameters.Add("@AvailCode", SqlDbType.Char).Value = (object)product.AvailCode ?? DBNull.Value;
            //    cmd.Parameters.Add("@FinishDesc", SqlDbType.VarChar).Value = (object)product.FinishDesc ?? DBNull.Value;
            //    cmd.Parameters.Add("@GoldContent", SqlDbType.VarChar).Value = product.GoldContent;
            //    cmd.Parameters.Add("@SilverContent", SqlDbType.VarChar).Value = product.SilverContent;
            //    cmd.Parameters.Add("@PlatinumContent", SqlDbType.VarChar).Value = product.PlatinumContent;
            //    cmd.Parameters.Add("@Denomination", SqlDbType.Decimal).Value = (object)product.Denomination ?? DBNull.Value;
            //    cmd.Parameters.Add("@DenomUnit", SqlDbType.VarChar).Value = (object)product.DenomUnit ?? DBNull.Value;
            //    cmd.Parameters.Add("@Mintage", SqlDbType.BigInt).Value = product.Mintage;
            //    cmd.Parameters.Add("@Designer", SqlDbType.VarChar).Value = (object)product.Designer ?? DBNull.Value;
            //    cmd.Parameters.Add("@IssueDate", SqlDbType.DateTime).Value = (object)product.IssueDate ?? DBNull.Value;
            //    cmd.Parameters.Add("@IssueAuth", SqlDbType.VarChar).Value = (object)product.IssueAuth ?? DBNull.Value;
            //    cmd.Parameters.Add("@EndorseAuth", SqlDbType.VarChar).Value = (object)product.EndorseAuth ?? DBNull.Value;
            //    cmd.Parameters.Add("@ProdTop", SqlDbType.Image).Value = (object)product.ProdTop ?? DBNull.Value;
            //    cmd.Parameters.Add("@ProdSide", SqlDbType.Image).Value = (object)product.ProdSide ?? DBNull.Value;
            //    cmd.Parameters.Add("@AvailCV", SqlDbType.Bit).Value = product.AvailCV;
            //    cmd.Parameters.Add("@AvailforOrder", SqlDbType.Bit).Value = product.AvailforOrder;
            //    cmd.Parameters.Add("@ProdImageSide", SqlDbType.VarChar).Value = (object)product.ProdImageSide ?? DBNull.Value;
            //    cmd.Parameters.Add("@ProdImageTop", SqlDbType.VarChar).Value = (object)product.ProdImageTop ?? DBNull.Value;
            //    cmd.Parameters.Add("@ProdThumbNail", SqlDbType.VarChar).Value = (object)product.ProdThumbNail ?? DBNull.Value;
            //    cmd.Parameters.Add("@Theme", SqlDbType.VarChar).Value = (object)product.Theme ?? DBNull.Value;
            //    cmd.Parameters.Add("@Edge", SqlDbType.VarChar).Value = (object)product.Edge ?? DBNull.Value;
            //    cmd.Parameters.Add("@SpecialFlag", SqlDbType.TinyInt).Value = product.SpecialFlag;
            //    cmd.Parameters.Add("@AvailforCan", SqlDbType.Bit).Value = (object)product.AvailforCan ?? DBNull.Value;
            //    cmd.Parameters.Add("@OnPromo", SqlDbType.TinyInt).Value = (object)product.OnPromo ?? DBNull.Value;
            //    cmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = (object)product.UnitPrice ?? DBNull.Value;
            //    cmd.Parameters.Add("@MintingCost", SqlDbType.Decimal).Value = (object)product.MintingCost ?? DBNull.Value;
            //    cmd.Parameters.Add("@Diameter", SqlDbType.VarChar).Value = (object)product.Diameter ?? DBNull.Value;
            //    cmd.Parameters.Add("@Weight", SqlDbType.VarChar).Value = (object)product.Weight ?? DBNull.Value;
            //    cmd.Parameters.Add("@AlertFlag", SqlDbType.Bit).Value = product.AlertFlag;
            //    cmd.Parameters.Add("@AlertLevel", SqlDbType.Int).Value = product.AlertLevel;
            //    cmd.Parameters.Add("@CurrentQuantity", SqlDbType.BigInt).Value = (object)product.CurrentQuantity ?? DBNull.Value;
            //    cmd.Parameters.Add("@ProdGroup", SqlDbType.VarChar).Value = (object)product.ProdGroup ?? DBNull.Value;
            //    cmd.Parameters.Add("@StockAlertlevel", SqlDbType.Int).Value = product.StockAlertlevel;
            //    cmd.Parameters.Add("@StockAlertFlag", SqlDbType.Bit).Value = (object)product.StockAlertFlag ?? DBNull.Value;
            //    cn.Open();

            //    return this.ExecuteNonQuery(cmd);
            //}

            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_Product (ProdCode, ProdName, MintName, Category, Discontinued, Availability, AvailCode, FinishDesc, GoldContent, SilverContent, PlatinumContent, Denomination, DenomUnit, Mintage, Designer, IssueDate, IssueAuth, EndorseAuth, ProdTop, ProdSide, AvailCV, AvailforOrder, ProdImageSide, ProdImageTop, ProdThumbNail, Theme, Edge, SpecialFlag, AvailforCan, OnPromo, UnitPrice, MintingCost, Diameter, Weight, AlertFlag, AlertLevel, CurrentQuantity, ProdGroup, StockAlertlevel, StockAlertFlag) VALUES (@ProdCode, @ProdName, @MintName, @Category, @Discontinued, @Availability, @AvailCode, @FinishDesc, @GoldContent, @SilverContent, @PlatinumContent, @Denomination, @DenomUnit, @Mintage, @Designer, @IssueDate, @IssueAuth, @EndorseAuth, @ProdTop, @ProdSide, @AvailCV, @AvailforOrder, @ProdImageSide, @ProdImageTop, @ProdThumbNail, @Theme, @Edge, @SpecialFlag, @AvailforCan, @OnPromo, @UnitPrice, @MintingCost, @Diameter, @Weight, @AlertFlag, @AlertLevel, @CurrentQuantity, @ProdGroup, @StockAlertlevel, @StockAlertFlag)", cn);
                cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = product.ProdCode;
                cmd.Parameters.Add("@ProdName", SqlDbType.VarChar).Value = product.ProdName;
                cmd.Parameters.Add("@MintName", SqlDbType.VarChar).Value = (object)product.MintName ?? DBNull.Value;
                cmd.Parameters.Add("@Category", SqlDbType.Char).Value = (object)product.Category ?? DBNull.Value;
                cmd.Parameters.Add("@Discontinued", SqlDbType.Bit).Value = (object)product.Discontinued ?? DBNull.Value;
                cmd.Parameters.Add("@Availability", SqlDbType.Int).Value = (object)product.Availability ?? DBNull.Value;
                cmd.Parameters.Add("@AvailCode", SqlDbType.Char).Value = (object)product.AvailCode ?? DBNull.Value;
                cmd.Parameters.Add("@FinishDesc", SqlDbType.VarChar).Value = (object)product.FinishDesc ?? DBNull.Value;
                cmd.Parameters.Add("@GoldContent", SqlDbType.VarChar).Value = product.GoldContent;
                cmd.Parameters.Add("@SilverContent", SqlDbType.VarChar).Value = product.SilverContent;
                cmd.Parameters.Add("@PlatinumContent", SqlDbType.VarChar).Value = product.PlatinumContent;
                cmd.Parameters.Add("@Denomination", SqlDbType.Decimal).Value = (object)product.Denomination ?? DBNull.Value;
                cmd.Parameters.Add("@DenomUnit", SqlDbType.VarChar).Value = (object)product.DenomUnit ?? DBNull.Value;
                cmd.Parameters.Add("@Mintage", SqlDbType.BigInt).Value = product.Mintage;
                cmd.Parameters.Add("@Designer", SqlDbType.VarChar).Value = (object)product.Designer ?? DBNull.Value;
                cmd.Parameters.Add("@IssueDate", SqlDbType.DateTime).Value = (object)product.IssueDate ?? DBNull.Value;
                cmd.Parameters.Add("@IssueAuth", SqlDbType.VarChar).Value = (object)product.IssueAuth ?? DBNull.Value;
                cmd.Parameters.Add("@EndorseAuth", SqlDbType.VarChar).Value = (object)product.EndorseAuth ?? DBNull.Value;
                cmd.Parameters.Add("@ProdTop", SqlDbType.Image).Value = (object)product.ProdTop ?? DBNull.Value;
                cmd.Parameters.Add("@ProdSide", SqlDbType.Image).Value = (object)product.ProdSide ?? DBNull.Value;
                cmd.Parameters.Add("@AvailCV", SqlDbType.Bit).Value = product.AvailCV;
                cmd.Parameters.Add("@AvailforOrder", SqlDbType.Bit).Value = product.AvailforOrder;
                cmd.Parameters.Add("@ProdImageSide", SqlDbType.VarChar).Value = (object)product.ProdImageSide ?? DBNull.Value;
                cmd.Parameters.Add("@ProdImageTop", SqlDbType.VarChar).Value = (object)product.ProdImageTop ?? DBNull.Value;
                cmd.Parameters.Add("@ProdThumbNail", SqlDbType.VarChar).Value = (object)product.ProdThumbNail ?? DBNull.Value;
                cmd.Parameters.Add("@Theme", SqlDbType.VarChar).Value = (object)product.Theme ?? DBNull.Value;
                cmd.Parameters.Add("@Edge", SqlDbType.VarChar).Value = (object)product.Edge ?? DBNull.Value;
                cmd.Parameters.Add("@SpecialFlag", SqlDbType.TinyInt).Value = product.SpecialFlag;
                cmd.Parameters.Add("@AvailforCan", SqlDbType.Bit).Value = (object)product.AvailforCan ?? DBNull.Value;
                cmd.Parameters.Add("@OnPromo", SqlDbType.TinyInt).Value = (object)product.OnPromo ?? DBNull.Value;
                cmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = (object)product.UnitPrice ?? DBNull.Value;
                cmd.Parameters.Add("@MintingCost", SqlDbType.Decimal).Value = (object)product.MintingCost ?? DBNull.Value;
                cmd.Parameters.Add("@Diameter", SqlDbType.VarChar).Value = (object)product.Diameter ?? DBNull.Value;
                cmd.Parameters.Add("@Weight", SqlDbType.VarChar).Value = (object)product.Weight ?? DBNull.Value;
                cmd.Parameters.Add("@AlertFlag", SqlDbType.Bit).Value = product.AlertFlag;
                cmd.Parameters.Add("@AlertLevel", SqlDbType.Int).Value = product.AlertLevel;
                cmd.Parameters.Add("@CurrentQuantity", SqlDbType.BigInt).Value = (object)product.CurrentQuantity ?? DBNull.Value;
                cmd.Parameters.Add("@ProdGroup", SqlDbType.VarChar).Value = (object)product.ProdGroup ?? DBNull.Value;
                cmd.Parameters.Add("@StockAlertlevel", SqlDbType.Int).Value = product.StockAlertlevel;
                cmd.Parameters.Add("@StockAlertFlag", SqlDbType.Bit).Value = (object)product.StockAlertFlag ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        /// Update a ProductDetails
        /// </summary>
        internal override bool UpdateProduct(ProductDetails product)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Empty, cn);
            //    cmd.CommandType = CommandType.StoredProcedure;
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = product.ProdCode;
            //    cmd.Parameters.Add("@ProdName", SqlDbType.VarChar).Value = product.ProdName;
            //    cmd.Parameters.Add("@MintName", SqlDbType.VarChar).Value = (object)product.MintName ?? DBNull.Value;
            //    cmd.Parameters.Add("@Category", SqlDbType.Char).Value = (object)product.Category ?? DBNull.Value;
            //    cmd.Parameters.Add("@Discontinued", SqlDbType.Bit).Value = (object)product.Discontinued ?? DBNull.Value;
            //    cmd.Parameters.Add("@Availability", SqlDbType.Int).Value = (object)product.Availability ?? DBNull.Value;
            //    cmd.Parameters.Add("@AvailCode", SqlDbType.Char).Value = (object)product.AvailCode ?? DBNull.Value;
            //    cmd.Parameters.Add("@FinishDesc", SqlDbType.VarChar).Value = (object)product.FinishDesc ?? DBNull.Value;
            //    cmd.Parameters.Add("@GoldContent", SqlDbType.VarChar).Value = product.GoldContent;
            //    cmd.Parameters.Add("@SilverContent", SqlDbType.VarChar).Value = product.SilverContent;
            //    cmd.Parameters.Add("@PlatinumContent", SqlDbType.VarChar).Value = product.PlatinumContent;
            //    cmd.Parameters.Add("@Denomination", SqlDbType.Decimal).Value = (object)product.Denomination ?? DBNull.Value;
            //    cmd.Parameters.Add("@DenomUnit", SqlDbType.VarChar).Value = (object)product.DenomUnit ?? DBNull.Value;
            //    cmd.Parameters.Add("@Mintage", SqlDbType.BigInt).Value = product.Mintage;
            //    cmd.Parameters.Add("@Designer", SqlDbType.VarChar).Value = (object)product.Designer ?? DBNull.Value;
            //    cmd.Parameters.Add("@IssueDate", SqlDbType.DateTime).Value = (object)product.IssueDate ?? DBNull.Value;
            //    cmd.Parameters.Add("@IssueAuth", SqlDbType.VarChar).Value = (object)product.IssueAuth ?? DBNull.Value;
            //    cmd.Parameters.Add("@EndorseAuth", SqlDbType.VarChar).Value = (object)product.EndorseAuth ?? DBNull.Value;
            //    cmd.Parameters.Add("@ProdTop", SqlDbType.Image).Value = (object)product.ProdTop ?? DBNull.Value;
            //    cmd.Parameters.Add("@ProdSide", SqlDbType.Image).Value = (object)product.ProdSide ?? DBNull.Value;
            //    cmd.Parameters.Add("@AvailCV", SqlDbType.Bit).Value = product.AvailCV;
            //    cmd.Parameters.Add("@AvailforOrder", SqlDbType.Bit).Value = product.AvailforOrder;
            //    cmd.Parameters.Add("@ProdImageSide", SqlDbType.VarChar).Value = (object)product.ProdImageSide ?? DBNull.Value;
            //    cmd.Parameters.Add("@ProdImageTop", SqlDbType.VarChar).Value = (object)product.ProdImageTop ?? DBNull.Value;
            //    cmd.Parameters.Add("@ProdThumbNail", SqlDbType.VarChar).Value = (object)product.ProdThumbNail ?? DBNull.Value;
            //    cmd.Parameters.Add("@Theme", SqlDbType.VarChar).Value = (object)product.Theme ?? DBNull.Value;
            //    cmd.Parameters.Add("@Edge", SqlDbType.VarChar).Value = (object)product.Edge ?? DBNull.Value;
            //    cmd.Parameters.Add("@SpecialFlag", SqlDbType.TinyInt).Value = product.SpecialFlag;
            //    cmd.Parameters.Add("@AvailforCan", SqlDbType.Bit).Value = (object)product.AvailforCan ?? DBNull.Value;
            //    cmd.Parameters.Add("@OnPromo", SqlDbType.TinyInt).Value = (object)product.OnPromo ?? DBNull.Value;
            //    cmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = (object)product.UnitPrice ?? DBNull.Value;
            //    cmd.Parameters.Add("@MintingCost", SqlDbType.Decimal).Value = (object)product.MintingCost ?? DBNull.Value;
            //    cmd.Parameters.Add("@Diameter", SqlDbType.VarChar).Value = (object)product.Diameter ?? DBNull.Value;
            //    cmd.Parameters.Add("@Weight", SqlDbType.VarChar).Value = (object)product.Weight ?? DBNull.Value;
            //    cmd.Parameters.Add("@AlertFlag", SqlDbType.Bit).Value = product.AlertFlag;
            //    cmd.Parameters.Add("@AlertLevel", SqlDbType.Int).Value = product.AlertLevel;
            //    cmd.Parameters.Add("@CurrentQuantity", SqlDbType.BigInt).Value = (object)product.CurrentQuantity ?? DBNull.Value;
            //    cmd.Parameters.Add("@ProdGroup", SqlDbType.VarChar).Value = (object)product.ProdGroup ?? DBNull.Value;
            //    cmd.Parameters.Add("@StockAlertlevel", SqlDbType.Int).Value = product.StockAlertlevel;
            //    cmd.Parameters.Add("@StockAlertFlag", SqlDbType.Bit).Value = (object)product.StockAlertFlag ?? DBNull.Value;
            //    cn.Open();

            //    return (this.ExecuteNonQuery(cmd) == 1);
            //}

            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_Product SET ProdCode = @ProdCode, ProdName = @ProdName, MintName = @MintName, Category = @Category, Discontinued = @Discontinued, Availability = @Availability, AvailCode = @AvailCode, FinishDesc = @FinishDesc, GoldContent = @GoldContent, SilverContent = @SilverContent, PlatinumContent = @PlatinumContent, Denomination = @Denomination, DenomUnit = @DenomUnit, Mintage = @Mintage, Designer = @Designer, IssueDate = @IssueDate, IssueAuth = @IssueAuth, EndorseAuth = @EndorseAuth, ProdTop = @ProdTop, ProdSide = @ProdSide, AvailCV = @AvailCV, AvailforOrder = @AvailforOrder, ProdImageSide = @ProdImageSide, ProdImageTop = @ProdImageTop, ProdThumbNail = @ProdThumbNail, Theme = @Theme, Edge = @Edge, SpecialFlag = @SpecialFlag, AvailforCan = @AvailforCan, OnPromo = @OnPromo, UnitPrice = @UnitPrice, MintingCost = @MintingCost, Diameter = @Diameter, Weight = @Weight, AlertFlag = @AlertFlag, AlertLevel = @AlertLevel, CurrentQuantity = @CurrentQuantity, ProdGroup = @ProdGroup, StockAlertlevel = @StockAlertlevel, StockAlertFlag = @StockAlertFlag WHERE prodCode = @ProdCode", cn);
                cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = product.ProdCode;
                cmd.Parameters.Add("@ProdName", SqlDbType.VarChar).Value = product.ProdName;
                cmd.Parameters.Add("@MintName", SqlDbType.VarChar).Value = (object)product.MintName ?? DBNull.Value;
                cmd.Parameters.Add("@Category", SqlDbType.Char).Value = (object)product.Category ?? DBNull.Value;
                cmd.Parameters.Add("@Discontinued", SqlDbType.Bit).Value = (object)product.Discontinued ?? DBNull.Value;
                cmd.Parameters.Add("@Availability", SqlDbType.Int).Value = (object)product.Availability ?? DBNull.Value;
                cmd.Parameters.Add("@AvailCode", SqlDbType.Char).Value = (object)product.AvailCode ?? DBNull.Value;
                cmd.Parameters.Add("@FinishDesc", SqlDbType.VarChar).Value = (object)product.FinishDesc ?? DBNull.Value;
                cmd.Parameters.Add("@GoldContent", SqlDbType.VarChar).Value = product.GoldContent;
                cmd.Parameters.Add("@SilverContent", SqlDbType.VarChar).Value = product.SilverContent;
                cmd.Parameters.Add("@PlatinumContent", SqlDbType.VarChar).Value = product.PlatinumContent;
                cmd.Parameters.Add("@Denomination", SqlDbType.Decimal).Value = (object)product.Denomination ?? DBNull.Value;
                cmd.Parameters.Add("@DenomUnit", SqlDbType.VarChar).Value = (object)product.DenomUnit ?? DBNull.Value;
                cmd.Parameters.Add("@Mintage", SqlDbType.BigInt).Value = product.Mintage;
                cmd.Parameters.Add("@Designer", SqlDbType.VarChar).Value = (object)product.Designer ?? DBNull.Value;
                cmd.Parameters.Add("@IssueDate", SqlDbType.DateTime).Value = (object)product.IssueDate ?? DBNull.Value;
                cmd.Parameters.Add("@IssueAuth", SqlDbType.VarChar).Value = (object)product.IssueAuth ?? DBNull.Value;
                cmd.Parameters.Add("@EndorseAuth", SqlDbType.VarChar).Value = (object)product.EndorseAuth ?? DBNull.Value;
                cmd.Parameters.Add("@ProdTop", SqlDbType.Image).Value = (object)product.ProdTop ?? DBNull.Value;
                cmd.Parameters.Add("@ProdSide", SqlDbType.Image).Value = (object)product.ProdSide ?? DBNull.Value;
                cmd.Parameters.Add("@AvailCV", SqlDbType.Bit).Value = product.AvailCV;
                cmd.Parameters.Add("@AvailforOrder", SqlDbType.Bit).Value = product.AvailforOrder;
                cmd.Parameters.Add("@ProdImageSide", SqlDbType.VarChar).Value = (object)product.ProdImageSide ?? DBNull.Value;
                cmd.Parameters.Add("@ProdImageTop", SqlDbType.VarChar).Value = (object)product.ProdImageTop ?? DBNull.Value;
                cmd.Parameters.Add("@ProdThumbNail", SqlDbType.VarChar).Value = (object)product.ProdThumbNail ?? DBNull.Value;
                cmd.Parameters.Add("@Theme", SqlDbType.VarChar).Value = (object)product.Theme ?? DBNull.Value;
                cmd.Parameters.Add("@Edge", SqlDbType.VarChar).Value = (object)product.Edge ?? DBNull.Value;
                cmd.Parameters.Add("@SpecialFlag", SqlDbType.TinyInt).Value = product.SpecialFlag;
                cmd.Parameters.Add("@AvailforCan", SqlDbType.Bit).Value = (object)product.AvailforCan ?? DBNull.Value;
                cmd.Parameters.Add("@OnPromo", SqlDbType.TinyInt).Value = (object)product.OnPromo ?? DBNull.Value;
                cmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = (object)product.UnitPrice ?? DBNull.Value;
                cmd.Parameters.Add("@MintingCost", SqlDbType.Decimal).Value = (object)product.MintingCost ?? DBNull.Value;
                cmd.Parameters.Add("@Diameter", SqlDbType.VarChar).Value = (object)product.Diameter ?? DBNull.Value;
                cmd.Parameters.Add("@Weight", SqlDbType.VarChar).Value = (object)product.Weight ?? DBNull.Value;
                cmd.Parameters.Add("@AlertFlag", SqlDbType.Bit).Value = product.AlertFlag;
                cmd.Parameters.Add("@AlertLevel", SqlDbType.Int).Value = product.AlertLevel;
                cmd.Parameters.Add("@CurrentQuantity", SqlDbType.BigInt).Value = (object)product.CurrentQuantity ?? DBNull.Value;
                cmd.Parameters.Add("@ProdGroup", SqlDbType.VarChar).Value = (object)product.ProdGroup ?? DBNull.Value;
                cmd.Parameters.Add("@StockAlertlevel", SqlDbType.Int).Value = product.StockAlertlevel;
                cmd.Parameters.Add("@StockAlertFlag", SqlDbType.Bit).Value = (object)product.StockAlertFlag ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a Product
        /// </summary>
        internal override bool DeleteProduct(string prodCode)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Empty, cn);
            //    cmd.CommandType = CommandType.StoredProcedure;
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = prodCode;

            //    cn.Open();
            //    return (this.ExecuteNonQuery(cmd) == 1);
            //}

            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_Product WHERE prodCode = @ProdCode", cn);
                cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = prodCode;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for subprodinventory
        // ************************************************************
        //  Methods that deal with SubProdInventory
        // ************************************************************


        /// <summary>
        /// Returns a collection with all SubProdInventoryDetails
        /// </summary>
        internal override SubProdInventoryDetails.ListSubProdInventoryDetails GetSubProdInventories(string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "SubProdInventory.SubProdCode, SubProdInventory.WarehouseID ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM SubProdInventory) AS AllSubProdInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cn.Open();
            //    return this.GetSubProdInventoryCollectionFromReader(ExecuteReader(cmd));
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of SubProdInventory
        /// </summary>
        internal override int GetSubProdInventoriesCount()
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM SubProdInventory", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            throw new Exception("The method or operation is not implemented.");
        }


        #region parent based
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all SubProdInventoryDetails filtered by id
        /// </summary>
        internal override SubProdInventoryDetails GetSubProdInventoryByID(string subProdCode, int warehouseID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM SubProdInventory WHERE subProdCode = @SubProdCode AND warehouseID = @WarehouseID", cn);
            //    cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = subProdCode;
            //    cmd.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = warehouseID;

            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
            //    if (reader.Read())
            //    {
            //        return this.GetSubProdInventoryFromReader(reader);
            //    }
            //    else
            //    {
            //       return null;
            //    }
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Insert a SubProdInventoryDetails
        /// </summary>
        internal override int InsertSubProdInventory(SubProdInventoryDetails subProdInventory)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO SubProdInventory (SubProdCode, WarehouseID, CurrentQuantity, ReserveQuantity, DefectQuantity, RepairQuantity, MeasureUnit, DateCreated, PendingQty, RPendingQty) VALUES (@SubProdCode, @WarehouseID, @CurrentQuantity, @ReserveQuantity, @DefectQuantity, @RepairQuantity, @MeasureUnit, @DateCreated, @PendingQty, @RPendingQty)", cn);        
            //    cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = subProdInventory.SubProdCode;
            //    cmd.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = subProdInventory.WarehouseID;
            //    cmd.Parameters.Add("@CurrentQuantity", SqlDbType.Decimal).Value = subProdInventory.CurrentQuantity;
            //    cmd.Parameters.Add("@ReserveQuantity", SqlDbType.Decimal).Value = subProdInventory.ReserveQuantity;
            //    cmd.Parameters.Add("@DefectQuantity", SqlDbType.BigInt).Value = (object)subProdInventory.DefectQuantity ?? DBNull.Value;
            //    cmd.Parameters.Add("@RepairQuantity", SqlDbType.Decimal).Value = (object)subProdInventory.RepairQuantity ?? DBNull.Value;
            //    cmd.Parameters.Add("@MeasureUnit", SqlDbType.Char).Value = (object)subProdInventory.MeasureUnit ?? DBNull.Value;
            //    cmd.Parameters.Add("@DateCreated", SqlDbType.DateTime).Value = (object)subProdInventory.DateCreated ?? DBNull.Value;
            //    cmd.Parameters.Add("@PendingQty", SqlDbType.Decimal).Value = (object)subProdInventory.PendingQty ?? DBNull.Value;
            //    cmd.Parameters.Add("@RPendingQty", SqlDbType.Decimal).Value = (object)subProdInventory.RPendingQty ?? DBNull.Value;
            //    cn.Open();

            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a SubProdInventoryDetails
        /// </summary>
        internal override bool UpdateSubProdInventory(SubProdInventoryDetails subProdInventory)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE SubProdInventory SET SubProdCode = @SubProdCode, WarehouseID = @WarehouseID, CurrentQuantity = @CurrentQuantity, ReserveQuantity = @ReserveQuantity, DefectQuantity = @DefectQuantity, RepairQuantity = @RepairQuantity, MeasureUnit = @MeasureUnit, DateCreated = @DateCreated, PendingQty = @PendingQty, RPendingQty = @RPendingQty WHERE subProdCode = @SubProdCode AND warehouseID = @WarehouseID", cn);
            //    cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = subProdInventory.SubProdCode;
            //    cmd.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = subProdInventory.WarehouseID;
            //    cmd.Parameters.Add("@CurrentQuantity", SqlDbType.Decimal).Value = subProdInventory.CurrentQuantity;
            //    cmd.Parameters.Add("@ReserveQuantity", SqlDbType.Decimal).Value = subProdInventory.ReserveQuantity;
            //    cmd.Parameters.Add("@DefectQuantity", SqlDbType.BigInt).Value = (object)subProdInventory.DefectQuantity ?? DBNull.Value;
            //    cmd.Parameters.Add("@RepairQuantity", SqlDbType.Decimal).Value = (object)subProdInventory.RepairQuantity ?? DBNull.Value;
            //    cmd.Parameters.Add("@MeasureUnit", SqlDbType.Char).Value = (object)subProdInventory.MeasureUnit ?? DBNull.Value;
            //    cmd.Parameters.Add("@DateCreated", SqlDbType.DateTime).Value = (object)subProdInventory.DateCreated ?? DBNull.Value;
            //    cmd.Parameters.Add("@PendingQty", SqlDbType.Decimal).Value = (object)subProdInventory.PendingQty ?? DBNull.Value;
            //    cmd.Parameters.Add("@RPendingQty", SqlDbType.Decimal).Value = (object)subProdInventory.RPendingQty ?? DBNull.Value;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a SubProdInventory
        /// </summary>
        internal override bool DeleteSubProdInventory(string subProdCode, int warehouseID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM SubProdInventory WHERE subProdCode = @SubProdCode AND warehouseID = @WarehouseID", cn);
            //    cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = subProdCode;
            //    cmd.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = warehouseID;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region methods for suppliers
        // ************************************************************
        //  Methods that deal with Supplier
        // ************************************************************


        /// <summary>
        /// Returns a collection with all SupplierDetails
        /// </summary>
        internal override SupplierDetails.ListSupplierDetails GetSuppliers(string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Empty, cn);
            //    cmd.CommandType = CommandType.StoredProcedure;
            //    cmd.Parameters.AddWithValue("@Start", (pageIndex * pageSize) + 1);
            //    cmd.Parameters.AddWithValue("@End", ((pageIndex + 2) * pageSize));
            //    cn.Open();

            //    return this.GetSupplierCollectionFromReader(cmd.ExecuteReader());
            //}

            using (SqlConnection cn = new SqlConnection(this.WMSConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Suppliers.SupplierID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_Suppliers WITH(NOLOCK)) AS AllSupplier WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetSupplierCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of Supplier
        /// </summary>
        internal override int GetSuppliersCount()
        {
            //using (SqlConnection cn = new SqlConnection(this.WMSConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Empty, cn);
            //    cmd.CommandType = CommandType.StoredProcedure;
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}

            using (SqlConnection cn = new SqlConnection(this.WMSConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_Suppliers WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all SupplierDetails filtered by id
        /// </summary>
        internal override SupplierDetails GetSupplierByID(string supplierID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Empty, cn);
            //    cmd.CommandType = CommandType.StoredProcedure;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplierID;
            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);

            //    return reader.Read() ? this.GetSupplierFromReader(reader) : null;
            //}

            using (SqlConnection cn = new SqlConnection(this.WMSConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_Suppliers WITH(NOLOCK) WHERE supplierID = @SupplierID", cn);
                cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplierID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetSupplierFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a SupplierDetails
        /// </summary>
        internal override int InsertSupplier(SupplierDetails supplier)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Empty, cn);
            //    cmd.CommandType = CommandType.StoredProcedure;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplier.SupplierID;
            //    cmd.Parameters.Add("@SupplierName", SqlDbType.VarChar).Value = supplier.SupplierName;
            //    cmd.Parameters.Add("@LastPONo", SqlDbType.Int).Value = supplier.LastPONo;
            //    cmd.Parameters.Add("@ContactPerson", SqlDbType.VarChar).Value = (object)supplier.ContactPerson ?? DBNull.Value;
            //    cmd.Parameters.Add("@TelNo", SqlDbType.VarChar).Value = (object)supplier.TelNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@FaxNo", SqlDbType.VarChar).Value = (object)supplier.FaxNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = (object)supplier.Email ?? DBNull.Value;
            //    cmd.Parameters.Add("@Addr1", SqlDbType.VarChar).Value = (object)supplier.Addr1 ?? DBNull.Value;
            //    cmd.Parameters.Add("@Addr2", SqlDbType.VarChar).Value = (object)supplier.Addr2 ?? DBNull.Value;
            //    cmd.Parameters.Add("@City", SqlDbType.VarChar).Value = (object)supplier.City ?? DBNull.Value;
            //    cmd.Parameters.Add("@State", SqlDbType.VarChar).Value = (object)supplier.State ?? DBNull.Value;
            //    cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = (object)supplier.CountryCode ?? DBNull.Value;
            //    cmd.Parameters.Add("@ZipCode", SqlDbType.VarChar).Value = (object)supplier.ZipCode ?? DBNull.Value;
            //    cmd.Parameters.Add("@Currency", SqlDbType.Char).Value = (object)supplier.Currency ?? DBNull.Value;
            //    //cmd.Parameters.Add("@IsMLAvailable", SqlDbType.TinyInt).Value = supplier.IsMLAvailable;
            //    //cmd.Parameters.Add("@IsMInvAvailable", SqlDbType.TinyInt).Value = supplier.IsMInvAvailable;
            //    //cmd.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = supplier.IsActive;
            //    cmd.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = 1;
            //    //cmd.Parameters.Add("@IsDummy", SqlDbType.TinyInt).Value = (object)supplier.IsDummy ?? DBNull.Value;
            //    //cmd.Parameters.Add("@IsShowDetail", SqlDbType.TinyInt).Value = (object)supplier.IsShowDetail ?? DBNull.Value;
            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);

            //    return this.ExecuteNonQuery(cmd);
            //}

            using (SqlConnection cn = new SqlConnection(this.WMSConnectionString))
            {   //amend by raymond chiu on 2010-Jan-05
                //SqlCommand cmd = new SqlCommand("INSERT INTO WMS_Suppliers (SupplierID, SupplierName, LastPONo, ContactPerson, TelNo, FaxNo, Email, Addr1, Addr2, City, State, CountryCode, ZipCode, Currency, IsMLAvailable, IsMInvAvailable, IsActive, IsDummy, IsShowDetail) VALUES (@SupplierID, @SupplierName, @LastPONo, @ContactPerson, @TelNo, @FaxNo, @Email, @Addr1, @Addr2, @City, @State, @CountryCode, @ZipCode, @Currency, @IsMLAvailable, @IsMInvAvailable, @IsActive, @IsDummy, @IsShowDetail)", cn);
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_Suppliers (SupplierID, SupplierName, LastPONo, ContactPerson, TelNo, FaxNo, Email, Addr1, Addr2, City, State, CountryCode, ZipCode, Currency, IsActive) VALUES (@SupplierID, @SupplierName, @LastPONo, @ContactPerson, @TelNo, @FaxNo, @Email, @Addr1, @Addr2, @City, @State, @CountryCode, @ZipCode, @Currency, @IsActive)", cn);

                cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplier.SupplierID;
                cmd.Parameters.Add("@SupplierName", SqlDbType.VarChar).Value = supplier.SupplierName;
                cmd.Parameters.Add("@LastPONo", SqlDbType.Int).Value = supplier.LastPONo;
                cmd.Parameters.Add("@ContactPerson", SqlDbType.VarChar).Value = (object)supplier.ContactPerson ?? DBNull.Value;
                cmd.Parameters.Add("@TelNo", SqlDbType.VarChar).Value = (object)supplier.TelNo ?? DBNull.Value;
                cmd.Parameters.Add("@FaxNo", SqlDbType.VarChar).Value = (object)supplier.FaxNo ?? DBNull.Value;
                cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = (object)supplier.Email ?? DBNull.Value;
                cmd.Parameters.Add("@Addr1", SqlDbType.VarChar).Value = (object)supplier.Addr1 ?? DBNull.Value;
                cmd.Parameters.Add("@Addr2", SqlDbType.VarChar).Value = (object)supplier.Addr2 ?? DBNull.Value;
                cmd.Parameters.Add("@City", SqlDbType.VarChar).Value = (object)supplier.City ?? DBNull.Value;
                cmd.Parameters.Add("@State", SqlDbType.VarChar).Value = (object)supplier.State ?? DBNull.Value;
                cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = (object)supplier.CountryCode ?? DBNull.Value;
                cmd.Parameters.Add("@ZipCode", SqlDbType.VarChar).Value = (object)supplier.ZipCode ?? DBNull.Value;
                cmd.Parameters.Add("@Currency", SqlDbType.Char).Value = (object)supplier.Currency ?? DBNull.Value;
                //cmd.Parameters.Add("@IsMLAvailable", SqlDbType.TinyInt).Value = supplier.IsMLAvailable;
                //cmd.Parameters.Add("@IsMInvAvailable", SqlDbType.TinyInt).Value = supplier.IsMInvAvailable;
                //cmd.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = supplier.IsActive;
                cmd.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = 1;
                //cmd.Parameters.Add("@IsDummy", SqlDbType.TinyInt).Value = (object)supplier.IsDummy ?? DBNull.Value;
                //cmd.Parameters.Add("@IsShowDetail", SqlDbType.TinyInt).Value = (object)supplier.IsShowDetail ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
            ////throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a SupplierDetails
        /// </summary>
        /// // add by raymond chiu on 31-Dec-2009
        internal override bool UpdateSupplier(SupplierDetails supplier)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Empty, cn);
            //    cmd.CommandType = CommandType.StoredProcedure;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplier.SupplierID;
            //    cmd.Parameters.Add("@SupplierName", SqlDbType.VarChar).Value = supplier.SupplierName;
            //    cmd.Parameters.Add("@LastPONo", SqlDbType.Int).Value = supplier.LastPONo;
            //    cmd.Parameters.Add("@ContactPerson", SqlDbType.VarChar).Value = (object)supplier.ContactPerson ?? DBNull.Value;
            //    cmd.Parameters.Add("@TelNo", SqlDbType.VarChar).Value = (object)supplier.TelNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@FaxNo", SqlDbType.VarChar).Value = (object)supplier.FaxNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = (object)supplier.Email ?? DBNull.Value;
            //    cmd.Parameters.Add("@Addr1", SqlDbType.VarChar).Value = (object)supplier.Addr1 ?? DBNull.Value;
            //    cmd.Parameters.Add("@Addr2", SqlDbType.VarChar).Value = (object)supplier.Addr2 ?? DBNull.Value;
            //    cmd.Parameters.Add("@City", SqlDbType.VarChar).Value = (object)supplier.City ?? DBNull.Value;
            //    cmd.Parameters.Add("@State", SqlDbType.VarChar).Value = (object)supplier.State ?? DBNull.Value;
            //    cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = (object)supplier.CountryCode ?? DBNull.Value;
            //    cmd.Parameters.Add("@ZipCode", SqlDbType.VarChar).Value = (object)supplier.ZipCode ?? DBNull.Value;
            //    cmd.Parameters.Add("@Currency", SqlDbType.Char).Value = (object)supplier.Currency ?? DBNull.Value;
            //    //cmd.Parameters.Add("@IsMLAvailable", SqlDbType.TinyInt).Value = supplier.IsMLAvailable;
            //    //cmd.Parameters.Add("@IsMInvAvailable", SqlDbType.TinyInt).Value = supplier.IsMInvAvailable;
            //    //cmd.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = supplier.IsActive;
            //    cmd.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = 1;
            //    //cmd.Parameters.Add("@IsDummy", SqlDbType.TinyInt).Value = (object)supplier.IsDummy ?? DBNull.Value;
            //    //cmd.Parameters.Add("@IsShowDetail", SqlDbType.TinyInt).Value = (object)supplier.IsShowDetail ?? DBNull.Value;
            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);

            //    return (this.ExecuteNonQuery(cmd) == 1);
            //}

            using (SqlConnection cn = new SqlConnection(this.WMSConnectionString))
            {   // Amend By Raymond Chiu on 2010-Jan-05
                //SqlCommand cmd = new SqlCommand("UPDATE WMS_Suppliers SET SupplierName = @SupplierName, LastPONo = @LastPONo, ContactPerson = @ContactPerson, TelNo = @TelNo, FaxNo = @FaxNo, Email = @Email, Addr1 = @Addr1, Addr2 = @Addr2, City = @City, State = @State, CountryCode = @CountryCode, ZipCode = @ZipCode, Currency = @Currency, IsMLAvailable = @IsMLAvailable, IsMInvAvailable = @IsMInvAvailable, IsActive = @IsActive, IsDummy = @IsDummy, IsShowDetail = @IsShowDetail WHERE supplierID = @SupplierID", cn);
                SqlCommand cmd = new SqlCommand("UPDATE WMS_Suppliers SET SupplierName = @SupplierName, LastPONo = @LastPONo, ContactPerson = @ContactPerson, TelNo = @TelNo, FaxNo = @FaxNo, Email = @Email, Addr1 = @Addr1, Addr2 = @Addr2, City = @City, State = @State, CountryCode = @CountryCode, ZipCode = @ZipCode, Currency = @Currency, IsActive = @IsActive WHERE supplierID = @SupplierID", cn);
                cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplier.SupplierID;
                cmd.Parameters.Add("@SupplierName", SqlDbType.VarChar).Value = supplier.SupplierName;
                cmd.Parameters.Add("@LastPONo", SqlDbType.Int).Value = supplier.LastPONo;
                cmd.Parameters.Add("@ContactPerson", SqlDbType.VarChar).Value = (object)supplier.ContactPerson ?? DBNull.Value;
                cmd.Parameters.Add("@TelNo", SqlDbType.VarChar).Value = (object)supplier.TelNo ?? DBNull.Value;
                cmd.Parameters.Add("@FaxNo", SqlDbType.VarChar).Value = (object)supplier.FaxNo ?? DBNull.Value;
                cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = (object)supplier.Email ?? DBNull.Value;
                cmd.Parameters.Add("@Addr1", SqlDbType.VarChar).Value = (object)supplier.Addr1 ?? DBNull.Value;
                cmd.Parameters.Add("@Addr2", SqlDbType.VarChar).Value = (object)supplier.Addr2 ?? DBNull.Value;
                cmd.Parameters.Add("@City", SqlDbType.VarChar).Value = (object)supplier.City ?? DBNull.Value;
                cmd.Parameters.Add("@State", SqlDbType.VarChar).Value = (object)supplier.State ?? DBNull.Value;
                cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = (object)supplier.CountryCode ?? DBNull.Value;
                cmd.Parameters.Add("@ZipCode", SqlDbType.VarChar).Value = (object)supplier.ZipCode ?? DBNull.Value;
                cmd.Parameters.Add("@Currency", SqlDbType.Char).Value = (object)supplier.Currency ?? DBNull.Value;
                //cmd.Parameters.Add("@IsMLAvailable", SqlDbType.TinyInt).Value = supplier.IsMLAvailable;
                //cmd.Parameters.Add("@IsMInvAvailable", SqlDbType.TinyInt).Value = supplier.IsMInvAvailable;
                cmd.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = supplier.IsActive;
                //cmd.Parameters.Add("@IsDummy", SqlDbType.TinyInt).Value = (object)supplier.IsDummy ?? DBNull.Value;
                //cmd.Parameters.Add("@IsShowDetail", SqlDbType.TinyInt).Value = (object)supplier.IsShowDetail ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
            //throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a Supplier
        /// </summary>
        internal override bool DeleteSupplier(string supplierID)
        {
            //using (SqlConnection cn = new SqlConnection(this.WMSConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Empty, cn);
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplierID;
            //    cn.Open();

            //    return (this.ExecuteNonQuery(cmd) == 1);
            //}

            //Amend by raymond chiu on 2010-Jan-04
            using (SqlConnection cn = new SqlConnection(this.WMSConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_Suppliers WHERE supplierID = @SupplierID", cn);
                cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = supplierID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
            //throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region methods for transactions
        // ************************************************************
        //  Methods that deal with Transaction
        // ************************************************************


        /// <summary>
        /// Returns a collection with all TransactionDetails
        /// </summary>
        internal override TransactionDetails.ListTransactionDetails GetTransactions(string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "Transactions.TransactionID ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM Transactions) AS AllTransaction WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cn.Open();
            //    return this.GetTransactionCollectionFromReader(ExecuteReader(cmd));
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of Transaction
        /// </summary>
        internal override int GetTransactionsCount()
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Transactions", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            throw new Exception("The method or operation is not implemented.");
        }


        #region parent based
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all TransactionDetails filtered by id
        /// </summary>
        internal override TransactionDetails GetTransactionByID(Int64 transactionID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM Transactions WHERE transactionID = @TransactionID", cn);
            //    cmd.Parameters.Add("@TransactionID", SqlDbType.BigInt).Value = transactionID;

            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
            //    if (reader.Read())
            //    {
            //        return this.GetTransactionFromReader(reader);
            //    }
            //    else
            //    {
            //       return null;
            //    }
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Insert a TransactionDetails
        /// </summary>
        internal override int InsertTransaction(TransactionDetails transaction)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO Transactions (WarehouseID, TransType, ShipNo, InvID, DNID, SSEID, SupplierID, PONo, MasterLotNo, ProdCode, SubProdCode, ProdQuantity, SubProdQuantity, TransDate, CreateDate, UserID, IsActive, Remark, AvailableOB, ReserveOB) VALUES (@WarehouseID, @TransType, @ShipNo, @InvID, @DNID, @SSEID, @SupplierID, @PONo, @MasterLotNo, @ProdCode, @SubProdCode, @ProdQuantity, @SubProdQuantity, @TransDate, @CreateDate, @UserID, @IsActive, @Remark, @AvailableOB, @ReserveOB);SELECT SCOPE_IDENTITY()", cn);        
            //    cmd.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = transaction.WarehouseID;
            //    cmd.Parameters.Add("@TransType", SqlDbType.Int).Value = transaction.TransType;
            //    cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = (object)transaction.ShipNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@InvID", SqlDbType.BigInt).Value = (object)transaction.InvID ?? DBNull.Value;
            //    cmd.Parameters.Add("@DNID", SqlDbType.BigInt).Value = (object)transaction.DNID ?? DBNull.Value;
            //    cmd.Parameters.Add("@SSEID", SqlDbType.BigInt).Value = (object)transaction.SSEID ?? DBNull.Value;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = (object)transaction.SupplierID ?? DBNull.Value;
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = (object)transaction.PONo ?? DBNull.Value;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = (object)transaction.MasterLotNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = transaction.ProdCode;
            //    cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = transaction.SubProdCode;
            //    cmd.Parameters.Add("@ProdQuantity", SqlDbType.BigInt).Value = transaction.ProdQuantity;
            //    cmd.Parameters.Add("@SubProdQuantity", SqlDbType.Decimal).Value = transaction.SubProdQuantity;
            //    cmd.Parameters.Add("@TransDate", SqlDbType.DateTime).Value = transaction.TransDate;
            //    cmd.Parameters.Add("@CreateDate", SqlDbType.DateTime).Value = transaction.CreateDate;
            //    cmd.Parameters.Add("@UserID", SqlDbType.Char).Value = transaction.UserID;
            //    cmd.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = transaction.IsActive;
            //    cmd.Parameters.Add("@Remark", SqlDbType.VarChar).Value = (object)transaction.Remark ?? DBNull.Value;
            //    cmd.Parameters.Add("@AvailableOB", SqlDbType.BigInt).Value = (object)transaction.AvailableOB ?? DBNull.Value;
            //    cmd.Parameters.Add("@ReserveOB", SqlDbType.BigInt).Value = (object)transaction.ReserveOB ?? DBNull.Value;
            //    cn.Open();

            //    int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
            //    return ret;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a TransactionDetails
        /// </summary>
        internal override bool UpdateTransaction(TransactionDetails transaction)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE Transactions SET WarehouseID = @WarehouseID, TransType = @TransType, ShipNo = @ShipNo, InvID = @InvID, DNID = @DNID, SSEID = @SSEID, SupplierID = @SupplierID, PONo = @PONo, MasterLotNo = @MasterLotNo, ProdCode = @ProdCode, SubProdCode = @SubProdCode, ProdQuantity = @ProdQuantity, SubProdQuantity = @SubProdQuantity, TransDate = @TransDate, CreateDate = @CreateDate, UserID = @UserID, IsActive = @IsActive, Remark = @Remark, AvailableOB = @AvailableOB, ReserveOB = @ReserveOB WHERE transactionID = @TransactionID", cn);
            //    cmd.Parameters.Add("@TransactionID", SqlDbType.BigInt).Value = transaction.TransactionID;
            //    cmd.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = transaction.WarehouseID;
            //    cmd.Parameters.Add("@TransType", SqlDbType.Int).Value = transaction.TransType;
            //    cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = (object)transaction.ShipNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@InvID", SqlDbType.BigInt).Value = (object)transaction.InvID ?? DBNull.Value;
            //    cmd.Parameters.Add("@DNID", SqlDbType.BigInt).Value = (object)transaction.DNID ?? DBNull.Value;
            //    cmd.Parameters.Add("@SSEID", SqlDbType.BigInt).Value = (object)transaction.SSEID ?? DBNull.Value;
            //    cmd.Parameters.Add("@SupplierID", SqlDbType.Char).Value = (object)transaction.SupplierID ?? DBNull.Value;
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = (object)transaction.PONo ?? DBNull.Value;
            //    cmd.Parameters.Add("@MasterLotNo", SqlDbType.Int).Value = (object)transaction.MasterLotNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = transaction.ProdCode;
            //    cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = transaction.SubProdCode;
            //    cmd.Parameters.Add("@ProdQuantity", SqlDbType.BigInt).Value = transaction.ProdQuantity;
            //    cmd.Parameters.Add("@SubProdQuantity", SqlDbType.Decimal).Value = transaction.SubProdQuantity;
            //    cmd.Parameters.Add("@TransDate", SqlDbType.DateTime).Value = transaction.TransDate;
            //    cmd.Parameters.Add("@CreateDate", SqlDbType.DateTime).Value = transaction.CreateDate;
            //    cmd.Parameters.Add("@UserID", SqlDbType.Char).Value = transaction.UserID;
            //    cmd.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = transaction.IsActive;
            //    cmd.Parameters.Add("@Remark", SqlDbType.VarChar).Value = (object)transaction.Remark ?? DBNull.Value;
            //    cmd.Parameters.Add("@AvailableOB", SqlDbType.BigInt).Value = (object)transaction.AvailableOB ?? DBNull.Value;
            //    cmd.Parameters.Add("@ReserveOB", SqlDbType.BigInt).Value = (object)transaction.ReserveOB ?? DBNull.Value;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a Transaction
        /// </summary>
        internal override bool DeleteTransaction(Int64 transactionID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM Transactions WHERE transactionID = @TransactionID", cn);
            //    cmd.Parameters.Add("@TransactionID", SqlDbType.BigInt).Value = transactionID;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region methods for validcountry
        // ************************************************************
        //  Methods that deal with ValidCountry
        // ************************************************************


        /// <summary>
        /// Returns a collection with all ValidCountryDetails
        /// </summary>
        internal override ValidCountryDetails.ListValidCountryDetails GetValidCountries(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetValidCountries", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@SortExpression", SqlDbType.Text).Value = sortExpression;
                cn.Open();

                return this.GetValidCountryCollectionFromReader(cmd.ExecuteReader());
            }

            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "ValidCountry.CountryName ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM ValidCountry WITH(NOLOCK)) AS AllValidCountry WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cn.Open();
            //    return this.GetValidCountryCollectionFromReader(ExecuteReader(cmd));
            //}
        }

        /// <summary>
        /// Returns the total number of ValidCountry
        /// </summary>
        internal override int GetValidCountriesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetValidCountriesCount", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                return (int)this.ExecuteScalar(cmd);
            }

            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM ValidCountry WITH(NOLOCK)", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
        }


        #region parent based
        #endregion

        #region many to many
        #endregion

        #region index based

        /// <summary>
        ///  Returns a collection with all ValidCountryDetails by CountryCode
        /// </summary>
        internal override ValidCountryDetails.ListValidCountryDetails GetValidCountries(string countryCode, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetValidCountries", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@sortExpression", SqlDbType.Text).Value = sortExpression;
                cn.Open();

                return this.GetValidCountryCollectionFromReader(cmd.ExecuteReader());
            }

            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "ValidCountry.CountryCode ASC");
            //    string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
            //        + " AS RowNum FROM ValidCountry where countryCode = @CountryCode)"
            //        + " AS AllValidCountry WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

            //    SqlCommand cmd = new SqlCommand(SQLString, cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = countryCode;

            //    cn.Open();
            //    return this.GetValidCountryCollectionFromReader(ExecuteReader(cmd));
            //}
        }

        /// <summary>
        /// Returns the total number of ValidCountryDetails by CountryCode
        /// </summary>
        internal override int GetValidCountriesCount(string countryCode)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetValidCountriesCount", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = countryCode;
                cn.Open();

                return (int)this.ExecuteScalar(cmd);
            }

            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM ValidCountry WITH (NOLOCK) where countryCode = @CountryCode"), cn);
            //    cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = countryCode;

            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
        }
        #endregion        

        /// <summary>
        /// Returns a collection with all ValidCountryDetails filtered by id
        /// </summary>
        internal override ValidCountryDetails GetValidCountryByID(string countryCode)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetValidCountryByID", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = countryCode;
                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);

                return reader.Read() ? this.GetValidCountryFromReader(reader) : null;
            }

            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM ValidCountry WITH(NOLOCK) WHERE countryCode = @CountryCode", cn);
            //    cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = countryCode;

            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
            //    if (reader.Read())
            //    {
            //        return this.GetValidCountryFromReader(reader);
            //    }
            //    else
            //    {
            //        return null;
            //    }
            //}
        }

        /// <summary>
        /// Insert a ValidCountryDetails
        /// </summary>
        internal override int InsertValidCountry(ValidCountryDetails validCountry)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO ValidCountry (CountryCode, CountryName, LongName, ShortName, CountryGroup, ZipCodeFlag, StatusFlag, Nationality, ShipFlag, ISOCode, PhoneCountryCode, OPFlag, UTCFlag, ZoneFlag, ComChequeFlag, Currency, IsCCAllowed) VALUES (@CountryCode, @CountryName, @LongName, @ShortName, @CountryGroup, @ZipCodeFlag, @StatusFlag, @Nationality, @ShipFlag, @ISOCode, @PhoneCountryCode, @OPFlag, @UTCFlag, @ZoneFlag, @ComChequeFlag, @Currency, @IsCCAllowed)", cn);        
            //    cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = validCountry.CountryCode;
            //    cmd.Parameters.Add("@CountryName", SqlDbType.VarChar).Value = validCountry.CountryName;
            //    cmd.Parameters.Add("@LongName", SqlDbType.VarChar).Value = validCountry.LongName;
            //    cmd.Parameters.Add("@ShortName", SqlDbType.Char).Value = validCountry.ShortName;
            //    cmd.Parameters.Add("@CountryGroup", SqlDbType.TinyInt).Value = validCountry.CountryGroup;
            //    cmd.Parameters.Add("@ZipCodeFlag", SqlDbType.Char).Value = validCountry.ZipCodeFlag;
            //    cmd.Parameters.Add("@StatusFlag", SqlDbType.Char).Value = validCountry.StatusFlag;
            //    cmd.Parameters.Add("@Nationality", SqlDbType.VarChar).Value = validCountry.Nationality;
            //    cmd.Parameters.Add("@ShipFlag", SqlDbType.TinyInt).Value = validCountry.ShipFlag;
            //    cmd.Parameters.Add("@ISOCode", SqlDbType.VarChar).Value = validCountry.ISOCode;
            //    cmd.Parameters.Add("@PhoneCountryCode", SqlDbType.VarChar).Value = validCountry.PhoneCountryCode;
            //    cmd.Parameters.Add("@OPFlag", SqlDbType.Bit).Value = validCountry.OPFlag;
            //    cmd.Parameters.Add("@UTCFlag", SqlDbType.Bit).Value = validCountry.UTCFlag;
            //    cmd.Parameters.Add("@ZoneFlag", SqlDbType.TinyInt).Value = (object)validCountry.ZoneFlag ?? DBNull.Value;
            //    cmd.Parameters.Add("@ComChequeFlag", SqlDbType.TinyInt).Value = validCountry.ComChequeFlag;
            //    cmd.Parameters.Add("@Currency", SqlDbType.Char).Value = validCountry.Currency;
            //    cmd.Parameters.Add("@IsCCAllowed", SqlDbType.TinyInt).Value = (object)validCountry.IsCCAllowed ?? DBNull.Value;
            //    cn.Open();

            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a ValidCountryDetails
        /// </summary>
        internal override bool UpdateValidCountry(ValidCountryDetails validCountry)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE ValidCountry SET CountryName = @CountryName, LongName = @LongName, ShortName = @ShortName, CountryGroup = @CountryGroup, ZipCodeFlag = @ZipCodeFlag, StatusFlag = @StatusFlag, Nationality = @Nationality, ShipFlag = @ShipFlag, ISOCode = @ISOCode, PhoneCountryCode = @PhoneCountryCode, OPFlag = @OPFlag, UTCFlag = @UTCFlag, ZoneFlag = @ZoneFlag, ComChequeFlag = @ComChequeFlag, Currency = @Currency, IsCCAllowed = @IsCCAllowed WHERE countryCode = @CountryCode", cn);
            //    cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = validCountry.CountryCode;
            //    cmd.Parameters.Add("@CountryName", SqlDbType.VarChar).Value = validCountry.CountryName;
            //    cmd.Parameters.Add("@LongName", SqlDbType.VarChar).Value = validCountry.LongName;
            //    cmd.Parameters.Add("@ShortName", SqlDbType.Char).Value = validCountry.ShortName;
            //    cmd.Parameters.Add("@CountryGroup", SqlDbType.TinyInt).Value = validCountry.CountryGroup;
            //    cmd.Parameters.Add("@ZipCodeFlag", SqlDbType.Char).Value = validCountry.ZipCodeFlag;
            //    cmd.Parameters.Add("@StatusFlag", SqlDbType.Char).Value = validCountry.StatusFlag;
            //    cmd.Parameters.Add("@Nationality", SqlDbType.VarChar).Value = validCountry.Nationality;
            //    cmd.Parameters.Add("@ShipFlag", SqlDbType.TinyInt).Value = validCountry.ShipFlag;
            //    cmd.Parameters.Add("@ISOCode", SqlDbType.VarChar).Value = validCountry.ISOCode;
            //    cmd.Parameters.Add("@PhoneCountryCode", SqlDbType.VarChar).Value = validCountry.PhoneCountryCode;
            //    cmd.Parameters.Add("@OPFlag", SqlDbType.Bit).Value = validCountry.OPFlag;
            //    cmd.Parameters.Add("@UTCFlag", SqlDbType.Bit).Value = validCountry.UTCFlag;
            //    cmd.Parameters.Add("@ZoneFlag", SqlDbType.TinyInt).Value = (object)validCountry.ZoneFlag ?? DBNull.Value;
            //    cmd.Parameters.Add("@ComChequeFlag", SqlDbType.TinyInt).Value = validCountry.ComChequeFlag;
            //    cmd.Parameters.Add("@Currency", SqlDbType.Char).Value = validCountry.Currency;
            //    cmd.Parameters.Add("@IsCCAllowed", SqlDbType.TinyInt).Value = (object)validCountry.IsCCAllowed ?? DBNull.Value;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a ValidCountry
        /// </summary>
        internal override bool DeleteValidCountry(string countryCode)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM ValidCountry WHERE countryCode = @CountryCode", cn);
            //    cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = countryCode;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region methods for validtranstypes
        // ************************************************************
        //  Methods that deal with ValidTransType
        // ************************************************************


        /// <summary>
        /// Returns a collection with all ValidTransTypeDetails
        /// </summary>
        internal override ValidTransTypeDetails.ListValidTransTypeDetails GetValidTransTypes(string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "ValidTransTypes.TransType ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM ValidTransTypes) AS AllValidTransType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cn.Open();
            //    return this.GetValidTransTypeCollectionFromReader(ExecuteReader(cmd));
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Returns the total number of ValidTransType
        /// </summary>
        internal override int GetValidTransTypesCount()
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM ValidTransTypes", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            throw new Exception("The method or operation is not implemented.");
        }


        #region parent based
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all ValidTransTypeDetails filtered by id
        /// </summary>
        internal override ValidTransTypeDetails GetValidTransTypeByID(int transType)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM ValidTransTypes WHERE transType = @TransType", cn);
            //    cmd.Parameters.Add("@TransType", SqlDbType.Int).Value = transType;

            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
            //    if (reader.Read())
            //    {
            //        return this.GetValidTransTypeFromReader(reader);
            //    }
            //    else
            //    {
            //       return null;
            //    }
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Insert a ValidTransTypeDetails
        /// </summary>
        internal override int InsertValidTransType(ValidTransTypeDetails validTransType)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO ValidTransTypes (TransType, Description, InOutFlag, ReserveInOutFlag, DefectInOutFlag, DateCreated, IsActive, PInOutFlag, PReserveInOutFlag) VALUES (@TransType, @Description, @InOutFlag, @ReserveInOutFlag, @DefectInOutFlag, @DateCreated, @IsActive, @PInOutFlag, @PReserveInOutFlag)", cn);        
            //    cmd.Parameters.Add("@TransType", SqlDbType.Int).Value = validTransType.TransType;
            //    cmd.Parameters.Add("@Description", SqlDbType.Char).Value = (object)validTransType.Description ?? DBNull.Value;
            //    cmd.Parameters.Add("@InOutFlag", SqlDbType.Int).Value = validTransType.InOutFlag;
            //    cmd.Parameters.Add("@ReserveInOutFlag", SqlDbType.Int).Value = validTransType.ReserveInOutFlag;
            //    cmd.Parameters.Add("@DefectInOutFlag", SqlDbType.Int).Value = validTransType.DefectInOutFlag;
            //    cmd.Parameters.Add("@DateCreated", SqlDbType.DateTime).Value = validTransType.DateCreated;
            //    cmd.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = validTransType.IsActive;
            //    cmd.Parameters.Add("@PInOutFlag", SqlDbType.Int).Value = validTransType.PInOutFlag;
            //    cmd.Parameters.Add("@PReserveInOutFlag", SqlDbType.Int).Value = validTransType.PReserveInOutFlag;
            //    cn.Open();

            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a ValidTransTypeDetails
        /// </summary>
        internal override bool UpdateValidTransType(ValidTransTypeDetails validTransType)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE ValidTransTypes SET Description = @Description, InOutFlag = @InOutFlag, ReserveInOutFlag = @ReserveInOutFlag, DefectInOutFlag = @DefectInOutFlag, DateCreated = @DateCreated, IsActive = @IsActive, PInOutFlag = @PInOutFlag, PReserveInOutFlag = @PReserveInOutFlag WHERE transType = @TransType", cn);
            //    cmd.Parameters.Add("@TransType", SqlDbType.Int).Value = validTransType.TransType;
            //    cmd.Parameters.Add("@Description", SqlDbType.Char).Value = (object)validTransType.Description ?? DBNull.Value;
            //    cmd.Parameters.Add("@InOutFlag", SqlDbType.Int).Value = validTransType.InOutFlag;
            //    cmd.Parameters.Add("@ReserveInOutFlag", SqlDbType.Int).Value = validTransType.ReserveInOutFlag;
            //    cmd.Parameters.Add("@DefectInOutFlag", SqlDbType.Int).Value = validTransType.DefectInOutFlag;
            //    cmd.Parameters.Add("@DateCreated", SqlDbType.DateTime).Value = validTransType.DateCreated;
            //    cmd.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = validTransType.IsActive;
            //    cmd.Parameters.Add("@PInOutFlag", SqlDbType.Int).Value = validTransType.PInOutFlag;
            //    cmd.Parameters.Add("@PReserveInOutFlag", SqlDbType.Int).Value = validTransType.PReserveInOutFlag;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a ValidTransType
        /// </summary>
        internal override bool DeleteValidTransType(int transType)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM ValidTransTypes WHERE transType = @TransType", cn);
            //    cmd.Parameters.Add("@TransType", SqlDbType.Int).Value = transType;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }
        #endregion

        #region methods for validwarehouse
        // ************************************************************
        //  Methods that deal with ValidWareHouse
        // ************************************************************


        /// <summary>
        /// Returns a collection with all ValidWareHouseDetails
        /// </summary>
        internal override ValidWareHouseDetails.ListValidWareHouseDetails GetValidWareHouses(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetValidWareHouses", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@SortExpression", SqlDbType.Text).Value = sortExpression;
                cn.Open();

                return this.GetValidWareHouseCollectionFromReader(cmd.ExecuteReader());
            }

            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "vw_ValidWareHouse.WareHouseID ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM vw_ValidWareHouse WITH(NOLOCK)) AS AllValidWareHouse WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cn.Open();
            //    return this.GetValidWareHouseCollectionFromReader(ExecuteReader(cmd));
            //}
        }

        /// <summary>
        /// Returns the total number of ValidWareHouse
        /// </summary>
        internal override int GetValidWareHousesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetValidWareHousesCount");
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                return (int)this.ExecuteScalar(cmd);
            }
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM vw_ValidWareHouse WITH(NOLOCK)", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
        }


        #region parent based
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all ValidWareHouseDetails filtered by id
        /// </summary>
        internal override ValidWareHouseDetails GetValidWareHouseByID(int wareHouseID)
        {            
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {                
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetValidWareHouseByID", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@WareHouseID", SqlDbType.Int).Value = wareHouseID;
                cn.Open();

                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                return reader.Read() ? this.GetValidWareHouseFromReader(reader) : null;
            }

            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM vw_ValidWareHouse WITH(NOLOCK) WHERE wareHouseID = @WareHouseID", cn);
            //    cmd.Parameters.Add("@WareHouseID", SqlDbType.Int).Value = wareHouseID;

            //    cn.Open();
            //    IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
            //    if (reader.Read())
            //    {
            //        return this.GetValidWareHouseFromReader(reader);
            //    }
            //    else
            //    {
            //        return null;
            //    }
            //}
        }

        /// <summary>
        /// Insert a ValidWareHouseDetails
        /// </summary>
        internal override int InsertValidWareHouse(ValidWareHouseDetails validWareHouse)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO ValidWareHouse (WareHouseID, Description, IsActive, CountryId, IsRepPickup, IsAllowShip) VALUES (@WareHouseID, @Description, @IsActive, @CountryId, @IsRepPickup, @IsAllowShip)", cn);        
            //    cmd.Parameters.Add("@WareHouseID", SqlDbType.Int).Value = validWareHouse.WareHouseID;
            //    cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)validWareHouse.Description ?? DBNull.Value;
            //    cmd.Parameters.Add("@IsActive", SqlDbType.Int).Value = (object)validWareHouse.IsActive ?? DBNull.Value;
            //    cmd.Parameters.Add("@CountryId", SqlDbType.VarChar).Value = (object)validWareHouse.CountryId ?? DBNull.Value;
            //    cmd.Parameters.Add("@IsRepPickup", SqlDbType.Int).Value = (object)validWareHouse.IsRepPickup ?? DBNull.Value;
            //    cmd.Parameters.Add("@IsAllowShip", SqlDbType.Int).Value = (object)validWareHouse.IsAllowShip ?? DBNull.Value;
            //    cn.Open();

            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Update a ValidWareHouseDetails
        /// </summary>
        internal override bool UpdateValidWareHouse(ValidWareHouseDetails validWareHouse)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE ValidWareHouse SET Description = @Description, IsActive = @IsActive, CountryId = @CountryId, IsRepPickup = @IsRepPickup, IsAllowShip = @IsAllowShip WHERE wareHouseID = @WareHouseID", cn);
            //    cmd.Parameters.Add("@WareHouseID", SqlDbType.Int).Value = validWareHouse.WareHouseID;
            //    cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)validWareHouse.Description ?? DBNull.Value;
            //    cmd.Parameters.Add("@IsActive", SqlDbType.Int).Value = (object)validWareHouse.IsActive ?? DBNull.Value;
            //    cmd.Parameters.Add("@CountryId", SqlDbType.VarChar).Value = (object)validWareHouse.CountryId ?? DBNull.Value;
            //    cmd.Parameters.Add("@IsRepPickup", SqlDbType.Int).Value = (object)validWareHouse.IsRepPickup ?? DBNull.Value;
            //    cmd.Parameters.Add("@IsAllowShip", SqlDbType.Int).Value = (object)validWareHouse.IsAllowShip ?? DBNull.Value;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        /// <summary>
        /// Delete a ValidWareHouse
        /// </summary>
        internal override bool DeleteValidWareHouse(int wareHouseID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM ValidWareHouse WHERE wareHouseID = @WareHouseID", cn);
            //    cmd.Parameters.Add("@WareHouseID", SqlDbType.Int).Value = wareHouseID;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
            throw new Exception("The method or operation is not implemented.");

        }
        #endregion
    }
}