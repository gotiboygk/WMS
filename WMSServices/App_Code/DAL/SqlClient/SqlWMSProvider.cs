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
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.Linq;
using System.Linq;
using QI.BLL.WMS;
using QI.DAL.Entity;
using QI.DAL.Provider;

namespace QI.DAL.SqlClient.WMS
{
    internal partial class DataProvider : WMSProvider
    {

        #region methods for vw_inventory_combo
        // ************************************************************
        //  Methods that deal with InventoryCombo
        // ************************************************************


        /// <summary>
        /// Returns a collection with all InventoryComboDetails
        /// </summary>
        internal override InventoryComboDetails.ListInventoryComboDetails GetInventoryCombos(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetInventoryCombos", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@sortExpression", SqlDbType.Text).Value = ConvertValueIntoDBFormat(sortExpression);
                cn.Open();
                return this.GetInventoryComboCollectionFromReader(ExecuteReader(cmd));

                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "vw_Inventory_Combo.ProdCode, vw_Inventory_Combo.SubProdCode, vw_Inventory_Combo.ProdType ASC");
                //SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                //+ "AS RowNum FROM vw_Inventory_Combo WITH(NOLOCK)) AS AllInventoryCombo WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                //cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                //cn.Open();
                //return this.GetInventoryComboCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of InventoryCombo
        /// </summary>
        internal override int GetInventoryCombosCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetInventoryCombosProductSupplementIDCount", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                return (int)this.ExecuteScalar(cmd);

                //SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM vw_Inventory_Combo WITH(NOLOCK)", cn);
                //cn.Open();
                //return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all InventoryComboDetails by ProductSupplementID
        /// </summary>
        internal override InventoryComboDetails.ListInventoryComboDetails GetInventoryCombosProductSupplementID(Int64 productsupplementid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetInventoryCombosProductSupplementID", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ProductSupplementID", SqlDbType.BigInt).Value = productsupplementid;
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@sortExpression", SqlDbType.Text).Value = ConvertValueIntoDBFormat(sortExpression);
                cn.Open();
                return this.GetInventoryComboCollectionFromReader(ExecuteReader(cmd));

                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "vw_Inventory_Combo.ProdCode, vw_Inventory_Combo.SubProdCode, vw_Inventory_Combo.ProdType ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM vw_Inventory_Combo WITH(NOLOCK) where (productsupplementid<>subproductsupplementid) AND productsupplementid = @ProductSupplementID)"
                //    + " AS AllInventoryCombo WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                //SqlCommand cmd = new SqlCommand(SQLString, cn);
                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                //cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                //cmd.Parameters.Add("@ProductSupplementID", SqlDbType.BigInt).Value = productsupplementid;

                //cn.Open();
                //return this.GetInventoryComboCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of InventoryComboDetails by ProductSupplementID
        /// </summary>
        internal override int GetInventoryCombosProductSupplementIDCount(Int64 productsupplementid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetInventoryCombosProductSupplementIDCount", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ProductSupplementID", SqlDbType.BigInt).Value = productsupplementid;
                cn.Open();
                return (int)this.ExecuteScalar(cmd);

                //SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM vw_Inventory_Combo WITH(NOLOCK) where  (productsupplementid<>subproductsupplementid) AND productsupplementid = @productsupplementid"), cn);
                //cmd.Parameters.Add("@ProductSupplementID", SqlDbType.BigInt).Value = productsupplementid;

                //cn.Open();
                //return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all InventoryComboDetails by SubProductSupplementID
        /// </summary>
        internal override InventoryComboDetails.ListInventoryComboDetails GetInventoryCombosSubProductSupplementID(Int64 subproductsupplementid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetInventoryCombosSubProductSupplementID", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@SubProductSupplementID", SqlDbType.BigInt).Value = subproductsupplementid;
                cn.Open();
                return this.GetInventoryComboCollectionFromReader(ExecuteReader(cmd));

                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "vw_Inventory_Combo.ProdCode, vw_Inventory_Combo.SubProdCode, vw_Inventory_Combo.ProdType ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM vw_Inventory_Combo WITH(NOLOCK) where subproductsupplementid = @SubProductSupplementID)"
                //    + " AS AllInventoryCombo WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                //SqlCommand cmd = new SqlCommand(SQLString, cn);
                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                //cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                //cmd.Parameters.Add("@SubProductSupplementID", SqlDbType.BigInt).Value = subproductsupplementid;

                //cn.Open();
                //return this.GetInventoryComboCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of InventoryComboDetails by SubProductSupplementID
        /// </summary>
        internal override int GetInventoryCombosSubProductSupplementIDCount(Int64 subproductsupplementid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                //WMS_SP_SELECT_GetInventoryCombosProductSupplementIDCount
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetInventoryCombosProductSupplementIDCount", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@SubProductSupplementID", SqlDbType.BigInt).Value = subproductsupplementid;
                cn.Open();
                return (int)this.ExecuteScalar(cmd);

                //SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM vw_Inventory_Combo WITH(NOLOCK) where subproductsupplementid = @subproductsupplementid"), cn);
                //cmd.Parameters.Add("@SubProductSupplementID", SqlDbType.BigInt).Value = subproductsupplementid;

                //cn.Open();
                //return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all InventoryComboDetails filtered by id
        /// </summary>
        internal override InventoryComboDetails GetInventoryComboByID(string prodCode, string subProdCode, Byte prodType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                //SqlCommand cmd = new SqlCommand("SELECT * FROM vw_Inventory_Combo WITH(NOLOCK) WHERE prodCode = @ProdCode AND subProdCode = @SubProdCode AND prodType = @ProdType", cn);
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetInventoryComboByID", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = prodCode;
                cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = subProdCode;
                cmd.Parameters.Add("@ProdType", SqlDbType.TinyInt).Value = prodType;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetInventoryComboFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a InventoryComboDetails
        /// </summary>
        internal override int InsertInventoryCombo(InventoryComboDetails vw_Inventory_Combo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO vw_Inventory_Combo (ProdCode, SubProdCode, ProdType, Quantity, ProductSupplementID, SubProductSupplementID, ProdName, SubProdName, AvailableQty, AvailableComboQty) VALUES (@ProdCode, @SubProdCode, @ProdType, @Quantity, @ProductSupplementID, @SubProductSupplementID, @ProdName, @SubProdName, @AvailableQty, @AvailableComboQty)", cn);
                cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = vw_Inventory_Combo.ProdCode;
                cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = vw_Inventory_Combo.SubProdCode;
                cmd.Parameters.Add("@ProdType", SqlDbType.TinyInt).Value = vw_Inventory_Combo.ProdType;
                cmd.Parameters.Add("@Quantity", SqlDbType.Decimal).Value = vw_Inventory_Combo.Quantity;
                cmd.Parameters.Add("@ProductSupplementID", SqlDbType.BigInt).Value = (object)vw_Inventory_Combo.ProductSupplementID ?? DBNull.Value;
                cmd.Parameters.Add("@SubProductSupplementID", SqlDbType.BigInt).Value = (object)vw_Inventory_Combo.SubProductSupplementID ?? DBNull.Value;
                cmd.Parameters.Add("@ProdName", SqlDbType.VarChar).Value = (object)vw_Inventory_Combo.ProdName ?? DBNull.Value;
                cmd.Parameters.Add("@SubProdName", SqlDbType.VarChar).Value = (object)vw_Inventory_Combo.SubProdName ?? DBNull.Value;
                cmd.Parameters.Add("@AvailableQty", SqlDbType.Int).Value = (object)vw_Inventory_Combo.AvailableQty ?? DBNull.Value;
                cmd.Parameters.Add("@AvailableComboQty", SqlDbType.Decimal).Value = (object)vw_Inventory_Combo.AvailableComboQty ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        /// Update a InventoryComboDetails
        /// </summary>
        internal override bool UpdateInventoryCombo(InventoryComboDetails vw_Inventory_Combo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE vw_Inventory_Combo SET ProdCode = @ProdCode, SubProdCode = @SubProdCode, ProdType = @ProdType, Quantity = @Quantity, ProductSupplementID = @ProductSupplementID, SubProductSupplementID = @SubProductSupplementID, ProdName = @ProdName, SubProdName = @SubProdName, AvailableQty = @AvailableQty, AvailableComboQty = @AvailableComboQty WHERE prodCode = @ProdCode AND subProdCode = @SubProdCode AND prodType = @ProdType", cn);
                cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = vw_Inventory_Combo.ProdCode;
                cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = vw_Inventory_Combo.SubProdCode;
                cmd.Parameters.Add("@ProdType", SqlDbType.TinyInt).Value = vw_Inventory_Combo.ProdType;
                cmd.Parameters.Add("@Quantity", SqlDbType.Decimal).Value = vw_Inventory_Combo.Quantity;
                cmd.Parameters.Add("@ProductSupplementID", SqlDbType.BigInt).Value = (object)vw_Inventory_Combo.ProductSupplementID ?? DBNull.Value;
                cmd.Parameters.Add("@SubProductSupplementID", SqlDbType.BigInt).Value = (object)vw_Inventory_Combo.SubProductSupplementID ?? DBNull.Value;
                cmd.Parameters.Add("@ProdName", SqlDbType.VarChar).Value = (object)vw_Inventory_Combo.ProdName ?? DBNull.Value;
                cmd.Parameters.Add("@SubProdName", SqlDbType.VarChar).Value = (object)vw_Inventory_Combo.SubProdName ?? DBNull.Value;
                cmd.Parameters.Add("@AvailableQty", SqlDbType.Int).Value = (object)vw_Inventory_Combo.AvailableQty ?? DBNull.Value;
                cmd.Parameters.Add("@AvailableComboQty", SqlDbType.Decimal).Value = (object)vw_Inventory_Combo.AvailableComboQty ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a InventoryCombo
        /// </summary>
        internal override bool DeleteInventoryCombo(string prodCode, string subProdCode, Byte prodType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM vw_Inventory_Combo WHERE prodCode = @ProdCode AND subProdCode = @SubProdCode AND prodType = @ProdType", cn);
                cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = prodCode;
                cmd.Parameters.Add("@SubProdCode", SqlDbType.VarChar).Value = subProdCode;
                cmd.Parameters.Add("@ProdType", SqlDbType.TinyInt).Value = prodType;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_accountstatus
        // ************************************************************
        //  Methods that deal with AccountStatus
        // ************************************************************


        /// <summary>
        /// Returns a collection with all AccountStatusDetails
        /// </summary>
        internal override AccountStatusDetails.ListAccountStatusDetails GetAccountStatuses(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_AccountStatus.Status ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_AccountStatus WITH(NOLOCK)) AS AllAccountStatus WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetAccountStatusCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of AccountStatus
        /// </summary>
        internal override int GetAccountStatusesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_AccountStatus WITH(NOLOCK)", cn);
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
        /// Returns a collection with all AccountStatusDetails filtered by id
        /// </summary>
        internal override AccountStatusDetails GetAccountStatusByID(string status)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_AccountStatus WITH(NOLOCK) WHERE status = @Status", cn);
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetAccountStatusFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a AccountStatusDetails
        /// </summary>
        internal override int InsertAccountStatus(AccountStatusDetails wMS_AccountStatus)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_AccountStatus (Status, Description) VALUES (@Status, @Description)", cn);
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = wMS_AccountStatus.Status;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_AccountStatus.Description ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        /// Update a AccountStatusDetails
        /// </summary>
        internal override bool UpdateAccountStatus(AccountStatusDetails wMS_AccountStatus)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_AccountStatus SET Description = @Description WHERE status = @Status", cn);
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = wMS_AccountStatus.Status;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_AccountStatus.Description ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a AccountStatus
        /// </summary>
        internal override bool DeleteAccountStatus(string status)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_AccountStatus WHERE status = @Status", cn);
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_alerttype
        // ************************************************************
        //  Methods that deal with AlertType
        // ************************************************************


        /// <summary>
        /// Returns a collection with all AlertTypeDetails
        /// </summary>
        internal override AlertTypeDetails.ListAlertTypeDetails GetAlertTypes(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_AlertType.AlertTypeID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_AlertType WITH(NOLOCK)) AS AllAlertType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetAlertTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of AlertType
        /// </summary>
        internal override int GetAlertTypesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_AlertType WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all AlertTypeDetails by UpdatedBy
        /// </summary>
        internal override AlertTypeDetails.ListAlertTypeDetails GetAlertTypesUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_AlertType.AlertTypeID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_AlertType WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllAlertType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetAlertTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of AlertTypeDetails by UpdatedBy
        /// </summary>
        internal override int GetAlertTypesUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_AlertType WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all AlertTypeDetails by RoleID
        /// </summary>
        internal override AlertTypeDetails.ListAlertTypeDetails GetAlertTypesRoleID(int roleid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_AlertType.AlertTypeID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_AlertType WITH(NOLOCK) where roleid = @RoleID)"
                    + " AS AllAlertType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleid;

                cn.Open();
                return this.GetAlertTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of AlertTypeDetails by RoleID
        /// </summary>
        internal override int GetAlertTypesRoleIDCount(int roleid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_AlertType WITH(NOLOCK) where roleid = @roleid"), cn);
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all AlertTypeDetails filtered by id
        /// </summary>
        internal override AlertTypeDetails GetAlertTypeByID(int alertTypeID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_AlertType WITH(NOLOCK) WHERE alertTypeID = @AlertTypeID", cn);
                cmd.Parameters.Add("@AlertTypeID", SqlDbType.Int).Value = alertTypeID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetAlertTypeFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a AlertTypeDetails
        /// </summary>
        internal override int InsertAlertType(AlertTypeDetails wMS_AlertType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_AlertType (AlertType, Messege, UpdatedBy, UpdatedDate, RoleID, flag) VALUES (@AlertType, @Messege, @UpdatedBy, @UpdatedDate, @RoleID, @flag);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@AlertType", SqlDbType.VarChar).Value = (object)wMS_AlertType.AlertTypeProperty ?? DBNull.Value;
                cmd.Parameters.Add("@Messege", SqlDbType.Text).Value = (object)wMS_AlertType.Messege ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_AlertType.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_AlertType.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = (object)wMS_AlertType.RoleID ?? DBNull.Value;
                cmd.Parameters.Add("@flag", SqlDbType.TinyInt).Value = (object)wMS_AlertType.Flag ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a AlertTypeDetails
        /// </summary>
        internal override bool UpdateAlertType(AlertTypeDetails wMS_AlertType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_AlertType SET AlertType = @AlertType, Messege = @Messege, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, RoleID = @RoleID, flag = @flag WHERE alertTypeID = @AlertTypeID", cn);
                cmd.Parameters.Add("@AlertTypeID", SqlDbType.Int).Value = wMS_AlertType.AlertTypeID;
                cmd.Parameters.Add("@AlertType", SqlDbType.VarChar).Value = (object)wMS_AlertType.AlertTypeProperty ?? DBNull.Value;
                cmd.Parameters.Add("@Messege", SqlDbType.Text).Value = (object)wMS_AlertType.Messege ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_AlertType.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_AlertType.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = (object)wMS_AlertType.RoleID ?? DBNull.Value;
                cmd.Parameters.Add("@flag", SqlDbType.TinyInt).Value = (object)wMS_AlertType.Flag ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a AlertType
        /// </summary>
        internal override bool DeleteAlertType(int alertTypeID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_AlertType WHERE alertTypeID = @AlertTypeID", cn);
                cmd.Parameters.Add("@AlertTypeID", SqlDbType.Int).Value = alertTypeID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_audit
        // ************************************************************
        //  Methods that deal with Audit
        // ************************************************************


        /// <summary>
        /// Returns a collection with all AuditDetails
        /// </summary>
        internal override AuditDetails.ListAuditDetails GetAudits(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Audit.AuditID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_Audit WITH(NOLOCK)) AS AllAudit WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetAuditCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of Audit
        /// </summary>
        internal override int GetAuditsCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_Audit WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all AuditDetails by UserID
        /// </summary>
        internal override AuditDetails.ListAuditDetails GetAuditsUserID(int userid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Audit.AuditID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Audit WITH(NOLOCK) where userid = @UserID)"
                    + " AS AllAudit WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userid;

                cn.Open();
                return this.GetAuditCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of AuditDetails by UserID
        /// </summary>
        internal override int GetAuditsUserIDCount(int userid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Audit WITH(NOLOCK) where userid = @userid"), cn);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all AuditDetails filtered by id
        /// </summary>
        internal override AuditDetails GetAuditByID(Int64 auditID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_Audit WITH(NOLOCK) WHERE auditID = @AuditID", cn);
                cmd.Parameters.Add("@AuditID", SqlDbType.BigInt).Value = auditID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetAuditFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a AuditDetails
        /// </summary>
        internal override Int64 InsertAudit(AuditDetails wMS_Audit)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_Audit (UserID, LoginTime, LogoutTime, IP) VALUES (@UserID, @LoginTime, @LogoutTime, @IP);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = (object)wMS_Audit.UserID ?? DBNull.Value;
                cmd.Parameters.Add("@LoginTime", SqlDbType.DateTime).Value = (object)wMS_Audit.LoginTime ?? DBNull.Value;
                cmd.Parameters.Add("@LogoutTime", SqlDbType.DateTime).Value = (object)wMS_Audit.LogoutTime ?? DBNull.Value;
                cmd.Parameters.Add("@IP", SqlDbType.VarChar).Value = (object)wMS_Audit.IP ?? DBNull.Value;
                cn.Open();

                Int64 ret = Convert.ToInt64(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a AuditDetails
        /// </summary>
        internal override bool UpdateAudit(AuditDetails wMS_Audit)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_Audit SET UserID = @UserID, LoginTime = @LoginTime, LogoutTime = @LogoutTime, IP = @IP WHERE auditID = @AuditID", cn);
                cmd.Parameters.Add("@AuditID", SqlDbType.BigInt).Value = wMS_Audit.AuditID;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = (object)wMS_Audit.UserID ?? DBNull.Value;
                cmd.Parameters.Add("@LoginTime", SqlDbType.DateTime).Value = (object)wMS_Audit.LoginTime ?? DBNull.Value;
                cmd.Parameters.Add("@LogoutTime", SqlDbType.DateTime).Value = (object)wMS_Audit.LogoutTime ?? DBNull.Value;
                cmd.Parameters.Add("@IP", SqlDbType.VarChar).Value = (object)wMS_Audit.IP ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Update a AuditDetails
        /// </summary>
        internal override bool UpdateAudit(Int64 auditID, DateTime logoutTime)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_Audit SET LogoutTime = @LogoutTime WHERE auditID = @AuditID", cn);
                cmd.Parameters.Add("@AuditID", SqlDbType.BigInt).Value = auditID;
                cmd.Parameters.Add("@LogoutTime", SqlDbType.DateTime).Value = (object)logoutTime ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }



        /// <summary>
        /// Delete a Audit
        /// </summary>
        internal override bool DeleteAudit(Int64 auditID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_Audit WHERE auditID = @AuditID", cn);
                cmd.Parameters.Add("@AuditID", SqlDbType.BigInt).Value = auditID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_bom
        // ************************************************************
        //  Methods that deal with BOM
        // ************************************************************


        /// <summary>
        /// Returns a collection with all BOMDetails
        /// </summary>
        internal override BOMDetails.ListBOMDetails GetBOMs(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *,1 as RootQty,  dbo.GetBOMFirstLevelCount(ProductID) as [Level], '' as [Path], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_BOM.UpdatedDate DESC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_BOM WITH(NOLOCK)  WHERE (AssemblyID IS NULL)) AS AllBOM WHERE [Level]>0 AND RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetBOMCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of BOM
        /// </summary>
        internal override int GetBOMsCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM (Select *, dbo.GetBOMFirstLevelCount(ProductID) as [Level] FROM WMS_BOM WITH(NOLOCK) WHERE (AssemblyID IS NULL)) AS ALLBOM WHERE [Level]>0", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all BOMDetails by AssemblyID
        /// </summary>
        internal override BOMDetails.ListBOMDetails GetBOMsAssemblyID(Int64 assemblyid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "ProductID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM BOMbyAssembly(@AssemblyID))"
                    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyid;

                cn.Open();
                return this.GetBOMCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override BOMDetails.ListBOMDetails GetBOMsAssemblyIDLevel1(Int64 assemblyid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT productid, assemblyid, qty, 1 as rootqty, 1 as level, '' as path, updateddate , ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "ProductID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Bom with(nolock) where assemblyid=@AssemblyID)"
                    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyid;

                cn.Open();
                return this.GetBOMCollectionFromReader(ExecuteReader(cmd));
            }
        }
        /// <summary>
        /// Returns the total number of BOMDetails by AssemblyID
        /// </summary>
        internal override int GetBOMsAssemblyIDCount(Int64 assemblyid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM BOMbyAssembly(@AssemblyID)"), cn);
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        /// Returns the max number of levels in BOMDetails by AssemblyID
        /// </summary>
        internal override int GetMaxBOMLevelByAssemblyID(Int64 assemblyid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_BOM_GetMaxLevelInBOMByAssemblyID", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all BOMDetails by ProductID
        /// </summary>
        internal override BOMDetails.ListBOMDetails GetBOMsProductID(Int64 productid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *,1 as RootQty,0 as [Level], '' as [Path], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_BOM.ProductID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_BOM WITH(NOLOCK) where productid = @ProductID AND (AssemblyID IS NULL))"
                    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productid;

                cn.Open();
                return this.GetBOMCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of BOMDetails by ProductID
        /// </summary>
        internal override int GetBOMsProductIDCount(Int64 productid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_BOM WITH(NOLOCK) where productid = @ProductID AND (AssemblyID IS NULL)"), cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based

        /// <summary>
        ///  Returns a collection with all BOMDetails by ProductID and Assembly
        /// </summary>
        internal override BOMDetails.ListBOMDetails GetBOMs(Int64 productID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *,1 as RootQty, 0 as [Level], '' as [Path], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_BOM.ProductID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_BOM WITH(NOLOCK) where productID = @ProductID AND (AssemblyID IS NULL))"
                    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productID;
                //cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyid;

                cn.Open();
                return this.GetBOMCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of BOMDetails by Master ProductID
        /// </summary>
        internal override int GetBOMsCount(Int64 productID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_BOM WITH(NOLOCK) where productID = @ProductID AND (AssemblyID IS NULL) "), cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productID;
                //cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyid;
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        /// <summary>
        /// Returns a collection with all BOMDetails filtered by id
        /// </summary>
        internal override BOMDetails GetBOMByID(Int64 productID, Int64 assemblyid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT *,1 as RootQty,0 as [Level], '' as [Path] FROM WMS_BOM WITH(NOLOCK) WHERE productID = @ProductID   AND assemblyid = @AssemblyID", cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productID;
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyid;


                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetBOMFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        internal override string[] GetCheckBOMByID(Int64 productID, Int64 assemblyid)
        {
            string[] result = new string[4];
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                cn.Open();
                string str = "";  // will be used in result[1]
                string assemblycode = "";
                string str1 = "";  // will be used in result[2]

                // Check whether the relationship exists between product id and assembly id
                if (GetBOMByID(long.Parse(productID.ToString()), long.Parse(assemblyid.ToString())) != null)
                {
                    str = "Duplicate Entries found.";
                }

                // Get the bom structure from parent product or FG Product, depends on FGID=GetFGID(assemblyid)
                // If the parent product is in line relationship with FG, then checking FG will be processed.
                // Otherwise only parent product is checked.
                SqlCommand cmd = new SqlCommand("select * from dbo.BombyAssembly(@AssemblyID)", cn);
                cmd.Parameters.Clear();
                Int64? FGID = GetFGID(assemblyid);

                // set default string="" into result[0];
                result.SetValue("", 0);
                if (FGID == 0)
                {
                    Int64? mostParentID = assemblyid;

                    //Call GetMostParentID to withdraw where the node happen in more than two parent
                    string tmpstr = "";
                    mostParentID = GetMostParentID(assemblyid, ref tmpstr);
                    // Get the product code of mostParentID
                    ProductSupplimentDetails tempProd = GetProductSupplimentByID(long.Parse(mostParentID.ToString()));
                    assemblycode = tempProd.ProductID;
                    //Set the string in the result
                    tmpstr = "Note: The Product " + tmpstr + " would be affected with your change as they contain the parent product " + assemblycode + " you want to add. ";
                    result.SetValue(tmpstr, 0);

                    str1 = "Check the Bom of Parent Only(" + assemblycode + ")(there is at least two root nodes in the upper level, cannot check in FG Level) :";
                    cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = mostParentID;
                }
                else
                {
                    string FGcode = "";
                    ProductSupplimentDetails tempProd = GetProductSupplimentByID(long.Parse(FGID.ToString()));
                    FGcode = tempProd.ProductID;
                    str1 = "Check the Bom of FG " + FGcode + ": ";
                    cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = FGID;
                }

                // Checking for Duplicates of product ID and its' sub components
                // If the path in the bom does not contain 'assemblyid'.'productid' string, but it contain 'productid', 
                // it means there is duplicate.
                // If the path contain 'assemblyid'.'productid' string, it need to contain at least two 'productid' in the path 
                //, then it means there is duplicate.

                //reset the str for checking duplicate below
                IDataReader reader = this.ExecuteReader(cmd);
                if (reader.Read())
                {
                    do
                    {
                        BOMDetails tempbom = this.GetBOMFromReader(reader);
                        int j = 0;
                        if (tempbom != null)
                        {

                            if (!tempbom.Path.Contains(assemblyid.ToString() + "." + productID.ToString()) && tempbom.Path.Contains(productID.ToString()))
                            {
                                j = 2;
                            }
                            else
                            {
                                string[] arrlist = tempbom.Path.Split('.');
                                int i = 0;
                                while (i < arrlist.Length)
                                {
                                    if (tempbom.Path.Contains(assemblyid.ToString() + "." + productID.ToString()) && arrlist[i].ToString().Trim().Equals(productID.ToString()))
                                    {
                                        j++;
                                    }

                                    i++;
                                }
                            }

                            //Check the product id tree duplicate in the tree of parent or FG product.
                            GetCheckProductIDTree(productID, tempbom.Path, ref str);
                        }
                        if (j > 1)
                        {
                            string dupProductID = GetProductSupplimentByID(long.Parse(productID.ToString())).ProductID.ToString();
                            if (str != "" && !str.Contains("Duplicate Entries found! (" + dupProductID + ")"))
                                str += " And Duplicate Entries found! (" + dupProductID + ") ";
                            else if (str == "")
                                str = "Duplicate Entries found! (" + dupProductID + ") ";
                        }
                    } while (reader.Read());

                }

                string str2 = "";
                OrderLineDetails.ListOrderLineDetails orderline = GetOrderLinesProductSupplimentID(assemblyid, "", 0, 5);
                if (orderline != null && orderline.Count != 0)
                    str2 = "The Parent Product exists order transaction.";
                orderline = GetOrderLinesProductSupplimentID(productID, "", 0, 5);
                if (orderline != null && orderline.Count != 0)
                    str2 += " The Child Product exists order transaction.";
                result.SetValue(str2, 3);

                result.SetValue(str, 1);
                if (!str.Contains("Duplicate Entries found") && !str1.Contains("Check the Bom of Parent Only") && str2 == "")
                    str1 += " Successful";
                else
                    str1 += " Invalid Bom Modification!";

                if (str2 == "" && result[0].ToString() != "")
                    result.SetValue(result[0].ToString() + "Please tick the Force Update CheckBox to update if you are sure.", 0);


                if (str.Contains("Duplicate Entries found"))
                    result.SetValue("", 0);

                result.SetValue(str1, 2);
                return result;
            }
        }

        private void GetCheckProductIDTree(Int64 productID, string path, ref string str)
        {
            SqlConnection cn = new SqlConnection(this.ConnectionString);
            cn.Open();
            // Get the tree list of product ID
            SqlCommand cmd = new SqlCommand("select * from dbo.BombyAssembly(@AssemblyID)", cn);
            cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = productID;
            IDataReader reader = this.ExecuteReader(cmd);

            if (reader.Read())
            {
                do
                {
                    BOMDetails tempbom = this.GetBOMFromReader(reader);
                    string[] arrlist = path.Split('.');
                    int i = 0;
                    while (i < arrlist.Length)
                    {
                        if (arrlist[i].ToString().Trim().Equals(tempbom.ProductID.ToString()))
                        {
                            string dupProductID = GetProductSupplimentByID(long.Parse(tempbom.ProductID.ToString())).ProductID.ToString();
                            if (str != "" && !str.Contains("Duplicate Entries found! (" + dupProductID + ")"))
                                str += " And Duplicate Entries found! (" + dupProductID + ") ";
                            else if (str == "")
                                str = "Duplicate Entries found! (" + dupProductID + ") ";
                        }

                        i++;
                    }

                } while (reader.Read());

            }

        }

        private Int64? GetMostParentID(Int64? assemblyid, ref string tmpstr)
        {
            SqlConnection cn = new SqlConnection(this.ConnectionString);
            cn.Open();
            while (true)
            {
                // Get Parent Product from assemblyid
                // If there is more than or equal to 2 parent product, it will break.
                // Otherwise, assemblyid will be newly assigned and searched again.
                SqlCommand cmd2 = new SqlCommand("SELECT *,1 as RootQty,0 as [Level], '' as [Path] FROM WMS_BOM WITH(NOLOCK) WHERE assemblyid is not null and productID = @ProductID", cn);
                cmd2.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = assemblyid;
                IDataReader reader2 = this.ExecuteReader(cmd2);
                int i = 0;
                tmpstr = "";
                BOMDetails tempbom = null;
                if (reader2.Read())
                {
                    do
                    {
                        tempbom = this.GetBOMFromReader(reader2);
                        if (tempbom != null)
                        {
                            ProductSupplimentDetails tempProd = GetProductSupplimentByID(long.Parse(tempbom.AssemblyID.ToString()));
                            if (tmpstr == "")
                                tmpstr = tempProd.ProductID;
                            else
                                tmpstr += ", " + tempProd.ProductID;
                            i++;
                        }

                    }
                    while (reader2.Read());
                }

                reader2.Close();

                if (i >= 2)
                {
                    break;
                }
                else if (i == 1)
                {
                    assemblyid = tempbom.AssemblyID;
                }
                else
                {
                    break;
                }
            }

            return assemblyid;
        }
        private Int64? GetFGID(Int64 AssemblyID)
        {
            //Alogrithm: use DB Function dbo.BombyAssemblyupwards. If there is only one item in one level, it is valid. 
            // Otherwise, no.
            // If Yes, get the smallest level no and get the assembly id.
            SqlConnection cn = new SqlConnection(this.ConnectionString);
            cn.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.BombyAssemblyUpwards(@AssemblyID)", cn);
            cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = AssemblyID;
            IDataReader reader = this.ExecuteReader(cmd);
            Int64? smallAssemblyID = 0;
            int smallestlevel = 0;
            int i = 0;
            if (reader.Read())
            {
                do
                {
                    i++;
                    BOMDetails tempbom = this.GetBOMFromReader(reader);
                    if (smallestlevel > tempbom.Level)
                    {
                        smallestlevel = tempbom.Level;
                        smallAssemblyID = tempbom.AssemblyID;
                    }

                } while (reader.Read());
            }

            if (smallestlevel == 0)
                return AssemblyID;
            else if (i == smallestlevel * -1)
                return smallAssemblyID;
            else
                return 0;
        }
        /// <summary>
        /// Insert a BOMDetails
        /// </summary>
        internal override int InsertBOM(BOMDetails wMS_BOM)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_BOM (ProductID, AssemblyID, Qty, UpdatedDate) VALUES (@ProductID, @AssemblyID, @Qty, @UpdatedDate)", cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = wMS_BOM.ProductID;
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = (object)wMS_BOM.AssemblyID ?? DBNull.Value;
                cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = wMS_BOM.Qty;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_BOM.UpdatedDate ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        /// Update a BOMDetails
        /// </summary>
        internal override bool UpdateBOM(BOMDetails wMS_BOM)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_BOM SET Qty = @Qty, UpdatedDate=@UpdatedDate  WHERE productID = @ProductID AND AssemblyID = @AssemblyID", cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = wMS_BOM.ProductID;
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = (object)wMS_BOM.AssemblyID ?? DBNull.Value;
                cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = wMS_BOM.Qty;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_BOM.UpdatedDate ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a BOM
        /// </summary>
        internal override bool DeleteBOM(Int64 productID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_BOM WHERE assemblyID = @ProductID ; DELETE FROM WMS_BOM WHERE productID = @ProductID", cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a BOM
        /// </summary>
        internal override bool DeleteBOM(Int64 productID, Int64 assemblyID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_BOM WHERE productID = @ProductID AND AssemblyID=@AssemblyID", cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productID;
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }



        #endregion

        #region methods for wms_changelog
        // ************************************************************
        //  Methods that deal with ChangeLog
        // ************************************************************


        /// <summary>
        /// Returns a collection with all ChangeLogDetails
        /// </summary>
        internal override ChangeLogDetails.ListChangeLogDetails GetChangeLogs(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ChangeLog.LogID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_ChangeLog WITH(NOLOCK)) AS AllChangeLog WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);

                if (sortExpression == "OrderProcessing")
                {
                    if (pageSize > 0)
                        cmd.CommandText = "SELECT * FROM WMS_ChangeLog WITH(NOLOCK) WHERE Submodule='" + pageSize.ToString() + "' AND (ModuleID=1054 OR ModuleID=1055)";
                    else
                        cmd.CommandText = "SELECT * FROM WMS_ChangeLog WITH(NOLOCK) WHERE (ModuleID=1054 OR ModuleID=1055)";

                    cmd.Parameters.Clear();
                }
                cn.Open();
                return this.GetChangeLogCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ChangeLog
        /// </summary>
        internal override int GetChangeLogsCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_ChangeLog WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all ChangeLogDetails by ModuleID
        /// </summary>
        internal override ChangeLogDetails.ListChangeLogDetails GetChangeLogsModuleID(int moduleid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ChangeLog.LogID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ChangeLog WITH(NOLOCK) where moduleid = @ModuleID)"
                    + " AS AllChangeLog WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = moduleid;

                cn.Open();
                return this.GetChangeLogCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ChangeLogDetails by ModuleID
        /// </summary>
        internal override int GetChangeLogsModuleIDCount(int moduleid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ChangeLog WITH(NOLOCK) where moduleid = @moduleid"), cn);
                cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = moduleid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all ChangeLogDetails by UserID
        /// </summary>
        internal override ChangeLogDetails.ListChangeLogDetails GetChangeLogsUserID(int userid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ChangeLog.LogID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ChangeLog WITH(NOLOCK) where userid = @UserID)"
                    + " AS AllChangeLog WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userid;

                cn.Open();
                return this.GetChangeLogCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ChangeLogDetails by UserID
        /// </summary>
        internal override int GetChangeLogsUserIDCount(int userid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ChangeLog WITH(NOLOCK) where userid = @userid"), cn);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all ChangeLogDetails filtered by id
        /// </summary>
        internal override ChangeLogDetails GetChangeLogByID(Int64 logID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_ChangeLog WITH(NOLOCK) WHERE logID = @LogID", cn);
                cmd.Parameters.Add("@LogID", SqlDbType.BigInt).Value = logID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetChangeLogFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a ChangeLogDetails
        /// </summary>
        internal override int InsertChangeLog(ChangeLogDetails wMS_ChangeLog)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_ChangeLog (LogDate, ModuleID, UserID, Submodule, Action, Description) VALUES (@LogDate, @ModuleID, @UserID, @Submodule, @Action, @Description);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@LogDate", SqlDbType.DateTime).Value = (object)wMS_ChangeLog.LogDate ?? DBNull.Value;
                cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = (object)wMS_ChangeLog.ModuleID ?? DBNull.Value;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = (object)wMS_ChangeLog.UserID ?? DBNull.Value;
                cmd.Parameters.Add("@Submodule", SqlDbType.VarChar).Value = (object)wMS_ChangeLog.Submodule ?? DBNull.Value;
                cmd.Parameters.Add("@Action", SqlDbType.VarChar).Value = (object)wMS_ChangeLog.Action ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.Text).Value = (object)wMS_ChangeLog.Description ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a ChangeLogDetails
        /// </summary>
        internal override bool UpdateChangeLog(ChangeLogDetails wMS_ChangeLog)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_ChangeLog SET LogDate = @LogDate, ModuleID = @ModuleID, UserID = @UserID, Submodule = @Submodule, Action = @Action, Description = @Description WHERE logID = @LogID", cn);
                cmd.Parameters.Add("@LogID", SqlDbType.BigInt).Value = wMS_ChangeLog.LogID;
                cmd.Parameters.Add("@LogDate", SqlDbType.DateTime).Value = (object)wMS_ChangeLog.LogDate ?? DBNull.Value;
                cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = (object)wMS_ChangeLog.ModuleID ?? DBNull.Value;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = (object)wMS_ChangeLog.UserID ?? DBNull.Value;
                cmd.Parameters.Add("@Submodule", SqlDbType.VarChar).Value = (object)wMS_ChangeLog.Submodule ?? DBNull.Value;
                cmd.Parameters.Add("@Action", SqlDbType.VarChar).Value = (object)wMS_ChangeLog.Action ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.Text).Value = (object)wMS_ChangeLog.Description ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a ChangeLog
        /// </summary>
        internal override bool DeleteChangeLog(Int64 logID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_ChangeLog WHERE logID = @LogID", cn);
                cmd.Parameters.Add("@LogID", SqlDbType.BigInt).Value = logID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_category
        // ************************************************************
        //  Methods that deal with Category
        // ************************************************************


        /// <summary>
        /// Returns a collection with all CategoryDetails
        /// </summary>
        internal override CategoryDetails.ListCategoryDetails GetCategories(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Category.CategoryID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_Category WITH(NOLOCK)) AS AllCategory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetCategoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of Category
        /// </summary>
        internal override int GetCategoriesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_Category WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all CategoryDetails by UpdatedBy
        /// </summary>
        internal override CategoryDetails.ListCategoryDetails GetCategoriesUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Category.CategoryID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Category WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllCategory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetCategoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of CategoryDetails by UpdatedBy
        /// </summary>
        internal override int GetCategoriesUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Category WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all CategoryDetails filtered by id
        /// </summary>
        internal override CategoryDetails GetCategoryByID(int categoryID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_Category WITH(NOLOCK) WHERE categoryID = @CategoryID", cn);
                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = categoryID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetCategoryFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a CategoryDetails
        /// </summary>
        internal override int InsertCategory(CategoryDetails wMS_Category)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_Category (Category, UpdatedBy, UpdatedDate, Description) VALUES (@Category, @UpdatedBy, @UpdatedDate, @Description);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@Category", SqlDbType.VarChar).Value = (object)wMS_Category.CategoryProperty ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_Category.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_Category.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_Category.Description ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a CategoryDetails
        /// </summary>
        internal override bool UpdateCategory(CategoryDetails wMS_Category)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_Category SET Category = @Category, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, Description = @Description WHERE categoryID = @CategoryID", cn);
                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = wMS_Category.CategoryID;
                cmd.Parameters.Add("@Category", SqlDbType.VarChar).Value = (object)wMS_Category.CategoryProperty ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_Category.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_Category.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_Category.Description ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a Category
        /// </summary>
        internal override bool DeleteCategory(int categoryID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_Category WHERE categoryID = @CategoryID", cn);
                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = categoryID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_classofgoods
        // ************************************************************
        //  Methods that deal with ClassOfGood
        // ************************************************************


        /// <summary>
        /// Returns a collection with all ClassOfGoodDetails
        /// </summary>
        internal override ClassOfGoodDetails.ListClassOfGoodDetails GetClassOfGoods(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ClassOfGoods.ClassID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_ClassOfGoods WITH(NOLOCK)) AS AllClassOfGood WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetClassOfGoodCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ClassOfGood
        /// </summary>
        internal override int GetClassOfGoodsCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_ClassOfGoods WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all ClassOfGoodDetails by UpdatedBy
        /// </summary>
        internal override ClassOfGoodDetails.ListClassOfGoodDetails GetClassOfGoodsUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ClassOfGoods.ClassID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ClassOfGoods WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllClassOfGood WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetClassOfGoodCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ClassOfGoodDetails by UpdatedBy
        /// </summary>
        internal override int GetClassOfGoodsUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ClassOfGoods WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all ClassOfGoodDetails filtered by id
        /// </summary>
        internal override ClassOfGoodDetails GetClassOfGoodByID(int classID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_ClassOfGoods WITH(NOLOCK) WHERE classID = @ClassID", cn);
                cmd.Parameters.Add("@ClassID", SqlDbType.Int).Value = classID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetClassOfGoodFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a ClassOfGoodDetails
        /// </summary>
        internal override int InsertClassOfGood(ClassOfGoodDetails wMS_ClassOfGood)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_ClassOfGoods (Class, UpdatedBy, UpdatedDate, Description) VALUES (@Class, @UpdatedBy, @UpdatedDate, @Description);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@Class", SqlDbType.VarChar).Value = (object)wMS_ClassOfGood.Class ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_ClassOfGood.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_ClassOfGood.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_ClassOfGood.Description ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a ClassOfGoodDetails
        /// </summary>
        internal override bool UpdateClassOfGood(ClassOfGoodDetails wMS_ClassOfGood)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_ClassOfGoods SET Class = @Class, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, Description = @Description WHERE classID = @ClassID", cn);
                cmd.Parameters.Add("@ClassID", SqlDbType.Int).Value = wMS_ClassOfGood.ClassID;
                cmd.Parameters.Add("@Class", SqlDbType.VarChar).Value = (object)wMS_ClassOfGood.Class ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_ClassOfGood.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_ClassOfGood.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_ClassOfGood.Description ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a ClassOfGood
        /// </summary>
        internal override bool DeleteClassOfGood(int classID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_ClassOfGoods WHERE classID = @ClassID", cn);
                cmd.Parameters.Add("@ClassID", SqlDbType.Int).Value = classID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_inventory
        // ************************************************************
        //  Methods that deal with Inventory
        // ************************************************************


        /// <summary>
        /// Returns a collection with all InventoryDetails
        /// </summary>
        internal override InventoryDetails.ListInventoryDetails GetInventories(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.PutawayDate ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_Inventory WITH(NOLOCK) "
                + " WHERE Status NOT IN ('Cancelled') AND (LocationID IS NOT NULL) AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4)"
                + " ) AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        ///  Returns a collection with all InventoryDetails by LocationID
        /// </summary>
        internal override InventoryDetails.ListInventoryDetails GetInventoriesLocationID(Int64 locationid, bool CheckOnlyAvailableInventory, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.LMID ASC");
                string SQLString = "";

                if (CheckOnlyAvailableInventory)
                    SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) "
                    + " WHERE locationid = @LocationID AND Status NOT IN ('Cancelled') AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                    + " AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0))"
                    + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";
                else
                    SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Inventory WITH(NOLOCK)"
                    + " WHERE locationid = @LocationID AND Status NOT IN ('Cancelled') AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                    + ") AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";


                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@LocationID", SqlDbType.BigInt).Value = locationid;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        ///  Returns a collection with all InventoryDetails by ProductSupplimentID
        /// </summary>
        internal override InventoryDetails.ListInventoryDetails GetInventoriesProductSupplimentID(Int64 productsupplimentid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.LMID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) "
                    + " WHERE Status NOT IN ('Cancelled') AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                    + " AND productsupplimentid = @ProductSupplimentID)"
                    + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productsupplimentid;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        ///  Returns a collection with all InventoryDetails by StockTypeID
        /// </summary>
        internal override InventoryDetails.ListInventoryDetails GetInventoriesStockTypeID(int stocktypeid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.LMID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) where stocktypeid = @StockTypeID "
                    + " AND Status NOT IN ('Cancelled') AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                    + " ) AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@StockTypeID", SqlDbType.Int).Value = stocktypeid;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        ///  Returns a collection with all InventoryDetails by SubStockTypeID
        /// </summary>
        internal override InventoryDetails.ListInventoryDetails GetInventoriesSubStockTypeID(int substocktypeid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.LMID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) "
                    + " WHERE substocktypeid = @SubStockTypeID"
                    + " AND Status NOT IN ('Cancelled') AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                    + " ) AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@SubStockTypeID", SqlDbType.Int).Value = substocktypeid;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        ///  Returns a collection with all InventoryDetails by UOM
        /// </summary>
        internal override InventoryDetails.ListInventoryDetails GetInventoriesUOM(int uom, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.LMID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) "
                    + " WHERE uom = @UOM "
                    + " AND Status NOT IN ('Cancelled') AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                    + " ) AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UOM", SqlDbType.Int).Value = uom;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        ///  Returns a collection with all InventoryDetails by UpdatedBy
        /// </summary>
        internal override InventoryDetails.ListInventoryDetails GetInventoriesUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.LMID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) "
                    + " WHERE updatedby = @UpdatedBy "
                    + " AND Status NOT IN ('Cancelled') AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) "
                    + " ) AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        ///  Returns a collection with all InventoryDetails by WarehouseSupplimentID
        /// </summary>
        internal override InventoryDetails.ListInventoryDetails GetInventoriesWarehouseSupplimentID(Int64 warehousesupplimentid, bool CheckOnlyAvailableInventory, string status, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Inventory.PutawayDate ASC");
                string SQLString = "";

                string whrStatus = "";
                if (!String.IsNullOrEmpty(status))
                    whrStatus = " AND Status=@Status AND lmid not in (select lmid from dbo.WMS_CustomKitFGTrans WITH(NOLOCK) WHERE StatusID = 4) ";

                if (!CheckOnlyAvailableInventory)
                    SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) "
                    + " WHERE warehousesupplimentid = @WarehouseSupplimentID " + whrStatus + " )"
                    + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";
                else
                    SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                   + " AS RowNum FROM WMS_Inventory WITH(NOLOCK) where warehousesupplimentid = @WarehouseSupplimentID " + whrStatus + "  AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0))"
                   + " AS AllInventory WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";



                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehousesupplimentid;
                if (!String.IsNullOrEmpty(status))
                    cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;

                cn.Open();
                return this.GetInventoryCollectionFromReader(ExecuteReader(cmd));
            }
        }


        /// <summary>
        /// Returns the total number of Inventory
        /// </summary>
        internal override int GetInventoriesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        #region parent based

        /// <summary>
        /// Returns the total number of InventoryDetails by LocationID
        /// </summary>
        internal override int GetInventoriesLocationIDCount(Int64 locationid, bool CheckOnlyAvailableInventory)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string sql = "";
                if (CheckOnlyAvailableInventory)
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where locationid = @locationid  AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0)";
                else
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where locationid = @locationid";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.Add("@LocationID", SqlDbType.BigInt).Value = locationid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        /// Returns the total number of InventoryDetails by ProductSupplimentID
        /// </summary>
        internal override int GetInventoriesProductSupplimentIDCount(Int64 productsupplimentid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where productsupplimentid = @productsupplimentid"), cn);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productsupplimentid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        /// Returns the total number of InventoryDetails by StockTypeID
        /// </summary>
        internal override int GetInventoriesStockTypeIDCount(int stocktypeid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where stocktypeid = @stocktypeid"), cn);
                cmd.Parameters.Add("@StockTypeID", SqlDbType.Int).Value = stocktypeid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        /// Returns the total number of InventoryDetails by SubStockTypeID
        /// </summary>
        internal override int GetInventoriesSubStockTypeIDCount(int substocktypeid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where substocktypeid = @substocktypeid"), cn);
                cmd.Parameters.Add("@SubStockTypeID", SqlDbType.Int).Value = substocktypeid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        /// <summary>
        /// Returns the total number of InventoryDetails by UOM
        /// </summary>
        internal override int GetInventoriesUOMCount(int uom)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where uom = @uom"), cn);
                cmd.Parameters.Add("@UOM", SqlDbType.Int).Value = uom;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        /// Returns the total number of InventoryDetails by UpdatedBy
        /// </summary>
        internal override int GetInventoriesUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        /// Returns the total number of InventoryDetails by WarehouseSupplimentID
        /// </summary>
        internal override int GetInventoriesWarehouseSupplimentIDCount(Int64 warehousesupplimentid, bool CheckOnlyAvailableInventory, string status)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string sql = "";
                string whrStatus = "";
                if (!String.IsNullOrEmpty(status))
                    whrStatus = " AND Status=@Status";

                if (!CheckOnlyAvailableInventory)
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where warehousesupplimentid = @warehousesupplimentid " + whrStatus;
                else
                    sql = "SELECT COUNT(*) FROM WMS_Inventory WITH(NOLOCK) where warehousesupplimentid = @warehousesupplimentid AND (isnull(Quantity,0) + isnull(ReservedQuantity,0) >0) " + whrStatus;

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehousesupplimentid;
                if (!String.IsNullOrEmpty(status))
                    cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all InventoryDetails filtered by id
        /// </summary>
        internal override InventoryDetails GetInventoryByID(string lMID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_Inventory WITH(NOLOCK) WHERE lMID = @LMID", cn);
                cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = lMID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetInventoryFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a InventoryDetails
        /// </summary>
        internal override int InsertInventory(InventoryDetails wMS_Inventory)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_Inventory (LMID, ProductSupplimentID, Quantity, ReservedQuantity, UOM, BatchNo, LocationID, StockTypeID, SubStockTypeID, PutawayDate, Status, WarehouseSupplimentID, UpdatedBy, Updatedate, OrderlineID, AuditID, LotNo, ExpiryDate) VALUES (@LMID, @ProductSupplimentID, @Quantity, @ReservedQuantity, @UOM, @BatchNo, @LocationID, @StockTypeID, @SubStockTypeID, @PutawayDate, @Status, @WarehouseSupplimentID, @UpdatedBy, @Updatedate, @OrderlineID, @AuditID, @LotNo, @ExpiryDate)", cn);
                cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = wMS_Inventory.LMID;
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = (object)wMS_Inventory.ProductSupplimentID ?? DBNull.Value;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = (object)wMS_Inventory.Quantity ?? DBNull.Value;
                cmd.Parameters.Add("@ReservedQuantity", SqlDbType.Int).Value = (object)wMS_Inventory.ReservedQuantity ?? DBNull.Value;
                cmd.Parameters.Add("@UOM", SqlDbType.Int).Value = (object)wMS_Inventory.UOM ?? DBNull.Value;
                cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = (object)wMS_Inventory.BatchNo ?? DBNull.Value;
                cmd.Parameters.Add("@LocationID", SqlDbType.BigInt).Value = (object)wMS_Inventory.LocationID ?? DBNull.Value;
                cmd.Parameters.Add("@StockTypeID", SqlDbType.Int).Value = (object)wMS_Inventory.StockTypeID ?? DBNull.Value;
                cmd.Parameters.Add("@SubStockTypeID", SqlDbType.Int).Value = (object)wMS_Inventory.SubStockTypeID ?? DBNull.Value;
                cmd.Parameters.Add("@PutawayDate", SqlDbType.SmallDateTime).Value = (object)wMS_Inventory.PutawayDate ?? DBNull.Value;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = (object)wMS_Inventory.Status ?? DBNull.Value;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = (object)wMS_Inventory.WarehouseSupplimentID ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_Inventory.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@Updatedate", SqlDbType.DateTime).Value = (object)wMS_Inventory.Updatedate ?? DBNull.Value;
                cmd.Parameters.Add("@OrderlineID", SqlDbType.BigInt).Value = (object)wMS_Inventory.OrderLineID ?? DBNull.Value;
                cmd.Parameters.Add("@AuditID", SqlDbType.BigInt).Value = (object)wMS_Inventory.AuditID ?? DBNull.Value;
                cmd.Parameters.Add("@LotNo", SqlDbType.VarChar).Value = (object)wMS_Inventory.LotNo ?? DBNull.Value;
                cmd.Parameters.Add("@ExpiryDate", SqlDbType.DateTime).Value = (object)wMS_Inventory.ExpiryDate ?? DBNull.Value;


                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        /// Update a InventoryDetails
        /// </summary>
        internal override bool UpdateInventory(InventoryDetails wMS_Inventory)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_Inventory SET ProductSupplimentID = @ProductSupplimentID, Quantity = @Quantity, ReservedQuantity = @ReservedQuantity, UOM = @UOM, BatchNo = @BatchNo, LocationID = @LocationID, StockTypeID = @StockTypeID, SubStockTypeID = @SubStockTypeID, PutawayDate = @PutawayDate, Status = @Status, WarehouseSupplimentID = @WarehouseSupplimentID, UpdatedBy = @UpdatedBy, Updatedate = @Updatedate, OrderlineID=@OrderlineID, AuditID=@AuditID, LotNo=@LotNo, ExpiryDate=@ExpiryDate WHERE lMID = @LMID", cn);
                cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = wMS_Inventory.LMID;
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = (object)wMS_Inventory.ProductSupplimentID ?? DBNull.Value;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = (object)wMS_Inventory.Quantity ?? DBNull.Value;
                cmd.Parameters.Add("@ReservedQuantity", SqlDbType.Int).Value = (object)wMS_Inventory.ReservedQuantity ?? DBNull.Value;
                cmd.Parameters.Add("@UOM", SqlDbType.Int).Value = (object)wMS_Inventory.UOM ?? DBNull.Value;
                cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = (object)wMS_Inventory.BatchNo ?? DBNull.Value;
                cmd.Parameters.Add("@LocationID", SqlDbType.BigInt).Value = (object)wMS_Inventory.LocationID ?? DBNull.Value;
                cmd.Parameters.Add("@StockTypeID", SqlDbType.Int).Value = (object)wMS_Inventory.StockTypeID ?? DBNull.Value;
                cmd.Parameters.Add("@SubStockTypeID", SqlDbType.Int).Value = (object)wMS_Inventory.SubStockTypeID ?? DBNull.Value;
                cmd.Parameters.Add("@PutawayDate", SqlDbType.SmallDateTime).Value = (object)wMS_Inventory.PutawayDate ?? DBNull.Value;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = (object)wMS_Inventory.Status ?? DBNull.Value;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = (object)wMS_Inventory.WarehouseSupplimentID ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_Inventory.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@Updatedate", SqlDbType.DateTime).Value = (object)wMS_Inventory.Updatedate ?? DBNull.Value;
                cmd.Parameters.Add("@OrderlineID", SqlDbType.BigInt).Value = (object)wMS_Inventory.OrderLineID ?? DBNull.Value;
                cmd.Parameters.Add("@AuditID", SqlDbType.BigInt).Value = (object)wMS_Inventory.AuditID ?? DBNull.Value;
                cmd.Parameters.Add("@LotNo", SqlDbType.VarChar).Value = (object)wMS_Inventory.LotNo ?? DBNull.Value;
                cmd.Parameters.Add("@ExpiryDate", SqlDbType.DateTime).Value = (object)wMS_Inventory.ExpiryDate ?? DBNull.Value;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a Inventory
        /// </summary>
        internal override bool DeleteInventory(string lMID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_Inventory WHERE lMID = @LMID", cn);
                cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = lMID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_locations
        // ************************************************************
        //  Methods that deal with Location
        // ************************************************************


        /// <summary>
        /// Returns a collection with all LocationDetails
        /// </summary>
        internal override LocationDetails.ListLocationDetails GetLocations(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Locations.Zone,WMS_Locations.Aisle,WMS_Locations.Bay,WMS_Locations.Level ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_Locations WITH(NOLOCK)) AS AllLocation WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetLocationCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of Location
        /// </summary>
        internal override int GetLocationsCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_Locations WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all LocationDetails by StorageTypeID
        /// </summary>
        internal override LocationDetails.ListLocationDetails GetLocationsStorageTypeID(int storagetypeid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Locations.Zone,WMS_Locations.Aisle,WMS_Locations.Bay,WMS_Locations.Level ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Locations WITH(NOLOCK) where storagetypeid = @StorageTypeID)"
                    + " AS AllLocation WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@StorageTypeID", SqlDbType.Int).Value = storagetypeid;

                cn.Open();
                return this.GetLocationCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of LocationDetails by StorageTypeID
        /// </summary>
        internal override int GetLocationsStorageTypeIDCount(int storagetypeid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Locations WITH(NOLOCK) where storagetypeid = @storagetypeid"), cn);
                cmd.Parameters.Add("@StorageTypeID", SqlDbType.Int).Value = storagetypeid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all LocationDetails by Units
        /// </summary>
        internal override LocationDetails.ListLocationDetails GetLocationsUnits(int units, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Locations.Zone,WMS_Locations.Aisle,WMS_Locations.Bay,WMS_Locations.Level ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Locations WITH(NOLOCK) where units = @Units)"
                    + " AS AllLocation WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@Units", SqlDbType.Int).Value = units;

                cn.Open();
                return this.GetLocationCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of LocationDetails by Units
        /// </summary>
        internal override int GetLocationsUnitsCount(int units)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Locations WITH(NOLOCK) where units = @units"), cn);
                cmd.Parameters.Add("@Units", SqlDbType.Int).Value = units;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all LocationDetails by UpdatedBy
        /// </summary>
        internal override LocationDetails.ListLocationDetails GetLocationsUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Locations.Zone,WMS_Locations.Aisle,WMS_Locations.Bay,WMS_Locations.Level ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Locations WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllLocation WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetLocationCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of LocationDetails by UpdatedBy
        /// </summary>
        internal override int GetLocationsUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Locations WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all LocationDetails by Status
        /// </summary>
        internal override LocationDetails.ListLocationDetails GetLocationsStatus(string status, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Locations.Zone,WMS_Locations.Aisle,WMS_Locations.Bay,WMS_Locations.Level ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Locations WITH(NOLOCK) where status = @Status)"
                    + " AS AllLocation WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;

                cn.Open();
                return this.GetLocationCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of LocationDetails by Status
        /// </summary>
        internal override int GetLocationsStatusCount(string status)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Locations WITH(NOLOCK) where status = @status"), cn);
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all LocationDetails filtered by id
        /// </summary>
        internal override LocationDetails GetLocationByID(Int64 locationID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_Locations WITH(NOLOCK) WHERE locationID = @LocationID", cn);
                cmd.Parameters.Add("@LocationID", SqlDbType.BigInt).Value = locationID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetLocationFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a LocationDetails
        /// </summary>
        internal override int InsertLocation(LocationDetails wMS_Location)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_Locations (WarehouseID, Zone, Aisle, Bay, Level, Capacity, Units, Height, Length, Width, LabelWidth, LabelHeight, LabelLength, BayType, Barcode, Status, StorageTypeID, UpdatedBy, UpdatedDate) VALUES (@WarehouseID, @Zone, @Aisle, @Bay, @Level, @Capacity, @Units, @Height, @Length, @Width, @LabelWidth, @LabelHeight, @LabelLength, @BayType, @Barcode, @Status, @StorageTypeID, @UpdatedBy, @UpdatedDate);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = (object)wMS_Location.WarehouseID ?? DBNull.Value;
                cmd.Parameters.Add("@Zone", SqlDbType.VarChar).Value = (object)wMS_Location.Zone ?? DBNull.Value;
                cmd.Parameters.Add("@Aisle", SqlDbType.SmallInt).Value = (object)wMS_Location.Aisle ?? DBNull.Value;
                cmd.Parameters.Add("@Bay", SqlDbType.SmallInt).Value = (object)wMS_Location.Bay ?? DBNull.Value;
                cmd.Parameters.Add("@Level", SqlDbType.SmallInt).Value = (object)wMS_Location.Level ?? DBNull.Value;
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

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a LocationDetails
        /// </summary>
        internal override bool UpdateLocation(LocationDetails wMS_Location)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_Locations SET WarehouseID = @WarehouseID, Zone = @Zone, Aisle = @Aisle, Bay = @Bay, Level = @Level, Capacity = @Capacity, Units = @Units, Height = @Height, Length = @Length, Width = @Width, LabelWidth = @LabelWidth, LabelHeight = @LabelHeight, LabelLength = @LabelLength, BayType = @BayType, Barcode = @Barcode, Status = @Status, StorageTypeID = @StorageTypeID, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE locationID = @LocationID", cn);
                cmd.Parameters.Add("@LocationID", SqlDbType.BigInt).Value = wMS_Location.LocationID;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = (object)wMS_Location.WarehouseID ?? DBNull.Value;
                cmd.Parameters.Add("@Zone", SqlDbType.VarChar).Value = (object)wMS_Location.Zone ?? DBNull.Value;
                cmd.Parameters.Add("@Aisle", SqlDbType.SmallInt).Value = (object)wMS_Location.Aisle ?? DBNull.Value;
                cmd.Parameters.Add("@Bay", SqlDbType.SmallInt).Value = (object)wMS_Location.Bay ?? DBNull.Value;
                cmd.Parameters.Add("@Level", SqlDbType.SmallInt).Value = (object)wMS_Location.Level ?? DBNull.Value;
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
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a Location
        /// </summary>
        internal override bool DeleteLocation(Int64 locationID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_Locations WHERE locationID = @LocationID", cn);
                cmd.Parameters.Add("@LocationID", SqlDbType.BigInt).Value = locationID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_modules
        // ************************************************************
        //  Methods that deal with Module
        // ************************************************************


        /// <summary>
        /// Returns a collection with all ModuleDetails
        /// </summary>
        internal override ModuleDetails.ListModuleDetails GetModules(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand();
                if (sortExpression != "CUSTOMGROUPID")
                {
                    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Modules.ModuleID ASC");
                    cmd.CommandText = "SELECT * FROM (" + SQLOrderBy + ") "
                    + "AS RowNum FROM WMS_Modules WITH(NOLOCK)) AS AllModule WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";
                    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                }
                else
                {
                    cmd.CommandText = "SELECT * FROM WMS_Modules WITH(NOLOCK) WHERE GroupID=@GroupID ";
                    cmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = pageSize;
                }


                cmd.Connection = cn;
                cn.Open();
                return this.GetModuleCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of Module
        /// </summary>
        internal override int GetModulesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_Modules WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all ModuleDetails by UpdatedBy
        /// </summary>
        internal override ModuleDetails.ListModuleDetails GetModulesUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Modules.ModuleID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Modules WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllModule WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetModuleCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ModuleDetails by UpdatedBy
        /// </summary>
        internal override int GetModulesUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Modules WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override ModuleDetails.ListModuleDetails GetModulesGroupID(int groupID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Modules.ModuleID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Modules WITH(NOLOCK) where GroupID = @GroupID)"
                    + " AS AllModule WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = groupID;

                cn.Open();
                return this.GetModuleCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override int GetModulesGroupIDCount(int groupID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Modules WITH(NOLOCK) where GroupID = @GroupID"), cn);
                cmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = groupID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all ModuleDetails filtered by id
        /// </summary>
        internal override ModuleDetails GetModuleByID(int moduleID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_Modules WITH(NOLOCK) WHERE moduleID = @ModuleID", cn);
                cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = moduleID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetModuleFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a ModuleDetails
        /// </summary>
        internal override int InsertModule(ModuleDetails wMS_Module)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_Modules (ModuleID, ModuleName, UpdatedBy, UpdatedDate, [Description]) VALUES (@ModuleID, @ModuleName, @UpdatedBy, @UpdatedDate, @Description)", cn);
                cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = wMS_Module.ModuleID;
                cmd.Parameters.Add("@ModuleName", SqlDbType.VarChar).Value = (object)wMS_Module.ModuleName ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_Module.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_Module.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_Module.Description ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        /// Update a ModuleDetails
        /// </summary>
        internal override bool UpdateModule(ModuleDetails wMS_Module)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_Modules SET ModuleName = @ModuleName, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, Description=@Description WHERE moduleID = @ModuleID", cn);
                cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = wMS_Module.ModuleID;
                cmd.Parameters.Add("@ModuleName", SqlDbType.VarChar).Value = (object)wMS_Module.ModuleName ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_Module.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_Module.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_Module.Description ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a Module
        /// </summary>
        internal override bool DeleteModule(int moduleID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_Modules WHERE moduleID = @ModuleID", cn);
                cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = moduleID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_orderheader
        // ************************************************************
        //  Methods that deal with OrderHeader
        // ************************************************************


        /// <summary>
        /// Returns a collection with all OrderHeaderDetails
        /// </summary>
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeaders(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderHeader.OrderHeaderID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_OrderHeader WITH(NOLOCK)) AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderHeader
        /// </summary>
        internal override int GetOrderHeadersCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based


        /// <summary>
        ///  Returns a collection with all OrderHeaderDetails by WarehouseSupplimentID
        /// </summary>
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersWarehouseSupplimentID(Int64 warehousesupplimentid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderHeader.OrderHeaderID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderHeader WITH(NOLOCK) where warehousesupplimentid = @WarehouseSupplimentID)"
                    + " AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehousesupplimentid;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderHeaderDetails by WarehouseSupplimentID
        /// </summary>
        internal override int GetOrderHeadersWarehouseSupplimentIDCount(Int64 warehousesupplimentid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK) where warehousesupplimentid = @warehousesupplimentid"), cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehousesupplimentid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        /// <summary>
        ///  Returns a collection with all OrderHeaderDetails by ParentID
        /// </summary>
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersParentID(Int64 parentid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderHeader.OrderHeaderID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderHeader WITH(NOLOCK) where parentid = @ParentID)"
                    + " AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ParentID", SqlDbType.BigInt).Value = parentid;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderHeaderDetails by ParentID
        /// </summary>
        internal override int GetOrderHeadersParentIDCount(Int64 parentid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK) where parentid = @parentid"), cn);
                cmd.Parameters.Add("@ParentID", SqlDbType.BigInt).Value = parentid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all OrderHeaderDetails by OrderTypeID
        /// </summary>
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersOrderTypeID(int ordertypeid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderHeader.OrderHeaderID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderHeader WITH(NOLOCK) where ordertypeid = @OrderTypeID)"
                    + " AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = ordertypeid;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderHeaderDetails by OrderTypeID
        /// </summary>
        internal override int GetOrderHeadersOrderTypeIDCount(int ordertypeid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK) where ordertypeid = @ordertypeid"), cn);
                cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = ordertypeid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        /// <summary>
        ///  Returns a collection with all OrderHeaderDetails by ToWarehouseID
        /// </summary>
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersToWarehouseID(Int64 towarehouseid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderHeader.OrderHeaderID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderHeader WITH(NOLOCK) where towarehouseid = @ToWarehouseID)"
                    + " AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ToWarehouseID", SqlDbType.BigInt).Value = towarehouseid;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderHeaderDetails by ToWarehouseID
        /// </summary>
        internal override int GetOrderHeadersToWarehouseIDCount(Int64 towarehouseid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK) where towarehouseid = @towarehouseid"), cn);
                cmd.Parameters.Add("@ToWarehouseID", SqlDbType.BigInt).Value = towarehouseid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        /// <summary>
        ///  Returns a collection with all OrderHeaderDetails by UpdatedBy
        /// </summary>
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderHeader.OrderHeaderID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderHeader WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderHeaderDetails by UpdatedBy
        /// </summary>
        internal override int GetOrderHeadersUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all OrderHeaderDetails by CourierID
        /// </summary>
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersCourierID(string courierid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderHeader.OrderHeaderID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderHeader WITH(NOLOCK) where courierid = @CourierID)"
                    + " AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@CourierID", SqlDbType.Char).Value = courierid;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderHeaderDetails by CourierID
        /// </summary>
        internal override int GetOrderHeadersCourierIDCount(string courierid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK) where courierid = @courierid"), cn);
                cmd.Parameters.Add("@CourierID", SqlDbType.Char).Value = courierid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        /// <summary>
        ///  Returns a collection with all OrderHeaderDetails by CountryCode
        /// </summary>
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersCountryCode(string countrycode, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderHeader.OrderHeaderID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderHeader WITH(NOLOCK) where countrycode = @CountryCode)"
                    + " AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = countrycode;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderHeaderDetails by CountryCode
        /// </summary>
        internal override int GetOrderHeadersCountryCodeCount(string countrycode)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK) where countrycode = @countrycode"), cn);
                cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = countrycode;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all OrderHeaderDetails by OrderHeaderID
        /// </summary>
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersOrderHeaderID(Int64 orderheaderid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderHeader.OrderHeaderID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderHeader WITH(NOLOCK) where orderheaderid = @OrderHeaderID)"
                    + " AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderheaderid;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderHeaderDetails by OrderHeaderID
        /// </summary>
        internal override int GetOrderHeadersOrderHeaderIDCount(Int64 orderheaderid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK) where orderheaderid = @orderheaderid"), cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderheaderid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all OrderHeaderDetails by Status
        /// </summary>
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersStatus(Byte status, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderHeader.OrderHeaderID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderHeader WITH(NOLOCK) where status = @Status)"
                    + " AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = status;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderHeaderDetails by Status
        /// </summary>
        internal override int GetOrderHeadersStatusCount(Byte status)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK) where status = @status"), cn);
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = status;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override Int64 GetNewPONo()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT Max(isnull(PONo,0))+1 FROM WMS_OrderHeader WITH(NOLOCK)", cn);

                cn.Open();
                Int64 ret = 0;
                ret = long.Parse(this.ExecuteScalar(cmd).ToString());
                return ret;
            }
        }

        /// <summary>
        ///  Returns a collection with all OrderHeaderDetails by SubOrderType
        /// </summary>
        internal override OrderHeaderDetails.ListOrderHeaderDetails GetOrderHeadersSubOrderType(int subordertype, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderHeader.OrderHeaderID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderHeader WITH(NOLOCK) where subordertype = @SubOrderType)"
                    + " AS AllOrderHeader WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@SubOrderType", SqlDbType.Int).Value = subordertype;

                cn.Open();
                return this.GetOrderHeaderCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderHeaderDetails by SubOrderType
        /// </summary>
        internal override int GetOrderHeadersSubOrderTypeCount(int subordertype)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderHeader WITH(NOLOCK) where subordertype = @subordertype"), cn);
                cmd.Parameters.Add("@SubOrderType", SqlDbType.Int).Value = subordertype;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all OrderHeaderDetails filtered by id
        /// </summary>
        internal override OrderHeaderDetails GetOrderHeaderByID(Int64 orderHeaderID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_OrderHeader WITH(NOLOCK) WHERE orderHeaderID = @OrderHeaderID", cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetOrderHeaderFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a OrderHeaderDetails
        /// </summary>
        internal override int InsertOrderHeader(OrderHeaderDetails wMS_OrderHeader)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_OrderHeader (OrderNo, QNDBOrderNo, OrderDate, ShipmentDate, OrderTypeID, CourierID, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, IsBOM, WarehouseSupplimentID, ParentID, Status, UpdatedBy, UpatedDate, ToWarehouseID, ISMCounter, CountryCode, Remarks, SubOrderType, OrderYear, OrderWeek, PONo, PODocType) VALUES (@OrderNo, @QNDBOrderNo, @OrderDate, @ShipmentDate, @OrderTypeID, @CourierID, @CustomerReference, @DocumentReference, @ExternalReference, @ForwardOrderRef, @IsBOM, @WarehouseSupplimentID, @ParentID, @Status, @UpdatedBy, @UpatedDate, @ToWarehouseID, @ISMCounter, @CountryCode, @Remarks, @SubOrderType, @OrderYear, @OrderWeek, @PONo, @PODocType);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@OrderNo", SqlDbType.VarChar).Value = (object)wMS_OrderHeader.OrderNo ?? DBNull.Value;
                cmd.Parameters.Add("@QNDBOrderNo", SqlDbType.VarChar).Value = (object)wMS_OrderHeader.QNDBOrderNo ?? DBNull.Value;
                cmd.Parameters.Add("@OrderDate", SqlDbType.SmallDateTime).Value = (object)wMS_OrderHeader.OrderDate ?? DBNull.Value;
                cmd.Parameters.Add("@ShipmentDate", SqlDbType.SmallDateTime).Value = (object)wMS_OrderHeader.ShipmentDate ?? DBNull.Value;
                cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = (object)wMS_OrderHeader.OrderTypeID ?? DBNull.Value;
                cmd.Parameters.Add("@CourierID", SqlDbType.Char).Value = (object)wMS_OrderHeader.CourierID ?? DBNull.Value;
                cmd.Parameters.Add("@CustomerReference", SqlDbType.VarChar).Value = (object)wMS_OrderHeader.CustomerReference ?? DBNull.Value;
                cmd.Parameters.Add("@DocumentReference", SqlDbType.VarChar).Value = (object)wMS_OrderHeader.DocumentReference ?? DBNull.Value;
                cmd.Parameters.Add("@ExternalReference", SqlDbType.VarChar).Value = (object)wMS_OrderHeader.ExternalReference ?? DBNull.Value;
                cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = (object)wMS_OrderHeader.ForwardOrderRef ?? DBNull.Value;
                cmd.Parameters.Add("@IsBOM", SqlDbType.Bit).Value = (object)wMS_OrderHeader.IsBOM ?? DBNull.Value;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = (object)wMS_OrderHeader.WarehouseSupplimentID ?? DBNull.Value;
                cmd.Parameters.Add("@ParentID", SqlDbType.BigInt).Value = (object)wMS_OrderHeader.ParentID ?? DBNull.Value;
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = (object)wMS_OrderHeader.Status ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_OrderHeader.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = (object)wMS_OrderHeader.UpatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@ToWarehouseID", SqlDbType.BigInt).Value = (object)wMS_OrderHeader.ToWarehouseID ?? DBNull.Value;
                cmd.Parameters.Add("@ISMCounter", SqlDbType.Int).Value = (object)wMS_OrderHeader.ISMCounter ?? DBNull.Value;
                cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = (object)wMS_OrderHeader.CountryCode ?? DBNull.Value;
                cmd.Parameters.Add("@Remarks", SqlDbType.Text).Value = (object)wMS_OrderHeader.Remarks ?? DBNull.Value;
                cmd.Parameters.Add("@SubOrderType", SqlDbType.Int).Value = (object)wMS_OrderHeader.SubOrderType ?? DBNull.Value;
                cmd.Parameters.Add("@OrderYear", SqlDbType.SmallInt).Value = (object)wMS_OrderHeader.OrderYear ?? DBNull.Value;
                cmd.Parameters.Add("@OrderWeek", SqlDbType.SmallInt).Value = (object)wMS_OrderHeader.OrderWeek ?? DBNull.Value;
                cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = (object)wMS_OrderHeader.PONo ?? DBNull.Value;
                cmd.Parameters.Add("@PODocType", SqlDbType.NChar).Value = (object)wMS_OrderHeader.PODocType ?? DBNull.Value;

                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a OrderHeaderDetails
        /// </summary>
        internal override bool UpdateOrderHeader(OrderHeaderDetails wMS_OrderHeader)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderHeader SET OrderNo = @OrderNo, QNDBOrderNo = @QNDBOrderNo, OrderDate = @OrderDate, ShipmentDate = @ShipmentDate, OrderTypeID = @OrderTypeID, CourierID = @CourierID, CustomerReference = @CustomerReference, DocumentReference = @DocumentReference, ExternalReference = @ExternalReference, ForwardOrderRef = @ForwardOrderRef, IsBOM = @IsBOM, WarehouseSupplimentID = @WarehouseSupplimentID, ParentID = @ParentID, Status = @Status, UpdatedBy = @UpdatedBy, UpatedDate = @UpatedDate, ToWarehouseID = @ToWarehouseID, ISMCounter = @ISMCounter, CountryCode = @CountryCode, Remarks = @Remarks, SubOrderType = @SubOrderType, OrderYear = @OrderYear, OrderWeek = @OrderWeek, PONo=@PONo, PODocType=@PODocType  WHERE orderHeaderID = @OrderHeaderID", cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = wMS_OrderHeader.OrderHeaderID;
                cmd.Parameters.Add("@OrderNo", SqlDbType.VarChar).Value = (object)wMS_OrderHeader.OrderNo ?? DBNull.Value;
                cmd.Parameters.Add("@QNDBOrderNo", SqlDbType.VarChar).Value = (object)wMS_OrderHeader.QNDBOrderNo ?? DBNull.Value;
                cmd.Parameters.Add("@OrderDate", SqlDbType.SmallDateTime).Value = (object)wMS_OrderHeader.OrderDate ?? DBNull.Value;
                cmd.Parameters.Add("@ShipmentDate", SqlDbType.SmallDateTime).Value = (object)wMS_OrderHeader.ShipmentDate ?? DBNull.Value;
                cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = (object)wMS_OrderHeader.OrderTypeID ?? DBNull.Value;
                cmd.Parameters.Add("@CourierID", SqlDbType.Char).Value = (object)wMS_OrderHeader.CourierID ?? DBNull.Value;
                cmd.Parameters.Add("@CustomerReference", SqlDbType.VarChar).Value = (object)wMS_OrderHeader.CustomerReference ?? DBNull.Value;
                cmd.Parameters.Add("@DocumentReference", SqlDbType.VarChar).Value = (object)wMS_OrderHeader.DocumentReference ?? DBNull.Value;
                cmd.Parameters.Add("@ExternalReference", SqlDbType.VarChar).Value = (object)wMS_OrderHeader.ExternalReference ?? DBNull.Value;
                cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = (object)wMS_OrderHeader.ForwardOrderRef ?? DBNull.Value;
                cmd.Parameters.Add("@IsBOM", SqlDbType.Bit).Value = (object)wMS_OrderHeader.IsBOM ?? DBNull.Value;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = (object)wMS_OrderHeader.WarehouseSupplimentID ?? DBNull.Value;
                cmd.Parameters.Add("@ParentID", SqlDbType.BigInt).Value = (object)wMS_OrderHeader.ParentID ?? DBNull.Value;
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = (object)wMS_OrderHeader.Status ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_OrderHeader.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = (object)wMS_OrderHeader.UpatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@ToWarehouseID", SqlDbType.BigInt).Value = (object)wMS_OrderHeader.ToWarehouseID ?? DBNull.Value;
                cmd.Parameters.Add("@ISMCounter", SqlDbType.Int).Value = (object)wMS_OrderHeader.ISMCounter ?? DBNull.Value;
                cmd.Parameters.Add("@CountryCode", SqlDbType.Char).Value = (object)wMS_OrderHeader.CountryCode ?? DBNull.Value;
                cmd.Parameters.Add("@Remarks", SqlDbType.Text).Value = (object)wMS_OrderHeader.Remarks ?? DBNull.Value;
                cmd.Parameters.Add("@SubOrderType", SqlDbType.Int).Value = (object)wMS_OrderHeader.SubOrderType ?? DBNull.Value;
                cmd.Parameters.Add("@OrderYear", SqlDbType.SmallInt).Value = (object)wMS_OrderHeader.OrderYear ?? DBNull.Value;
                cmd.Parameters.Add("@OrderWeek", SqlDbType.SmallInt).Value = (object)wMS_OrderHeader.OrderWeek ?? DBNull.Value;
                cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = (object)wMS_OrderHeader.PONo ?? DBNull.Value;
                cmd.Parameters.Add("@PODocType", SqlDbType.NChar).Value = (object)wMS_OrderHeader.PODocType ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a OrderHeader
        /// </summary>
        internal override bool DeleteOrderHeader(Int64 orderHeaderID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(@"DELETE FROM WMS_ProductTransaction  WHERE orderHeaderID = @OrderHeaderID1;  
                                                  DELETE FROM WMS_Inventory WHERE OrderlineID IN (SELECT OrderLineID FROM WMS_OrderLine WHERE orderHeaderID = @OrderHeaderID2); 
                                                  DELETE FROM WMS_OrderLine WHERE orderHeaderID = @OrderHeaderID3;
                                                  DELETE FROM WMS_OrderHeader WHERE orderHeaderID = @OrderHeaderID4;", cn);
                cmd.Parameters.Add("@OrderHeaderID1", SqlDbType.BigInt).Value = orderHeaderID;
                cmd.Parameters.Add("@OrderHeaderID2", SqlDbType.BigInt).Value = orderHeaderID;
                cmd.Parameters.Add("@OrderHeaderID3", SqlDbType.BigInt).Value = orderHeaderID;
                cmd.Parameters.Add("@OrderHeaderID4", SqlDbType.BigInt).Value = orderHeaderID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_orderline
        // ************************************************************
        //  Methods that deal with OrderLine
        // ************************************************************


        /// <summary>
        /// Returns a collection with all OrderLineDetails
        /// </summary>
        internal override OrderLineDetails.ListOrderLineDetails GetOrderLines(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderLine.OrderLineID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_OrderLine WITH(NOLOCK)) AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        // added by raymond chiu on 2010-04-08-------------------------------------------
        internal override OrderLineDetails.ListOrderLineDetails GetOrderLineBatchNoByProduct(Int32 productSupplimentID, DateTime datefrom, DateTime dateto)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string strSQL = "select * from ( " +
                "select b.* from wms_orderheader a with(nolock) inner join wms_orderline b  with(nolock)  " +
                "on a.orderheaderid=b.orderheaderid  " +
                "where a.subordertype in (2,7,8,14) and b.status='Delivered' and b.subproductsupplimentid=@productsupplimentID  " +
                "and b.updateddate between @datefr and @dateto  " +
                "Union all " +
                "select b.* from wms_orderheader a  with(nolock) inner join wms_orderline b with(nolock)   " +
                "on a.orderheaderid=b.orderheaderid  " +
                "where a.subordertype = 18 and b.status='Returned' and b.subproductsupplimentid=@productsupplimentID  " +
                "and b.updateddate between @datefr and @dateto  " +
                "Union all " +
                "select b.* from wms_orderheader a  with(nolock) inner join wms_orderline b with(nolock)   " +
                "on a.orderheaderid=b.orderheaderid  " +
                "where a.ordertypeid = 3 and b.status='kitted'  " +
                "and b.productsupplimentid!= b.subproductsupplimentid " +
                "and b.productsupplimentid=@productsupplimentID  " +
                "and b.updateddate between @datefr and @dateto  " +
                "Union all " +
                "select b.* from wms_orderheader a  with(nolock) inner join wms_orderline b with(nolock)   " +
                "on a.orderheaderid=b.orderheaderid  " +
                "where a.ordertypeid = 4 and b.status='unkitted'  " +
                "and b.productsupplimentid = b.subproductsupplimentid " +
                "and b.subproductsupplimentid=@productsupplimentID  " +
                "and b.updateddate between @datefr and @dateto  " +
                ") c order by c.updateddate desc ";
                SqlCommand cmd = new SqlCommand(strSQL, cn);
                cmd.Parameters.Add("@productsupplimentID", SqlDbType.Int).Value = productSupplimentID;
                cmd.Parameters.Add("@datefr", SqlDbType.DateTime).Value = datefrom;
                cmd.Parameters.Add("@dateto", SqlDbType.DateTime).Value = dateto;

                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));

            }
        }

        internal override OrderLineDetails.ListOrderLineDetails GetOrderLineBatchNoByShipNo(Int32 ShipNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string strSQL = "select b.* from wms_orderheader a  with(nolock) inner join wms_orderline b with(nolock)  " +
                    " on a.orderheaderid=b.orderheaderid " +
                    " where a.subordertype in (2,7,8,14) and b.status='Delivered' and b.shipno=@ShipNo order by b.updateddate desc";
                SqlCommand cmd = new SqlCommand(strSQL, cn);
                cmd.Parameters.Add("@ShipNo", SqlDbType.Int).Value = ShipNo;

                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override OrderLineDetails.ListOrderLineDetails GetOrderLineBatchNoByBatchNo(string BatchNo)
        {
            List<string> LMID = new List<string>();
            OrderLineDetails.ListOrderLineDetails tmporderline = new OrderLineDetails.ListOrderLineDetails();

            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string strSQL = "select LMID from wms_inventory with(nolock)  where BatchNo=@BatchNo";
                SqlCommand cmd = new SqlCommand(strSQL, cn);
                cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = BatchNo;
                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd);
                if (reader.Read())
                {
                    do
                    {
                        string tmpstr = DataAccess.CastTo<string>(reader["LMID"]);
                        LMID.Add(tmpstr);
                    } while (reader.Read());
                }
                else
                    return tmporderline;
            }

            foreach (string str in LMID)
            {
                using (SqlConnection cn = new SqlConnection(this.ConnectionString))
                {
                    string strSQL = "select * from ( " +
                    "select b.* from wms_orderheader a  with(nolock) inner join wms_orderline b with(nolock)   " +
                    "on a.orderheaderid=b.orderheaderid  " +
                    "where a.subordertype in (2,7,8,14) and b.status='Delivered' and b.Description like @LMID  " +
                    "Union All " +
                    "select b.* from wms_orderheader a with(nolock)  inner join wms_orderline b  with(nolock)  " +
                    "on a.orderheaderid=b.orderheaderid  " +
                    "where a.subordertype = 18 and b.status='Returned'  " +
                    "and b.Description like @LMID  " +
                    "Union all " +
                    "select b.* from wms_orderheader a  with(nolock) inner join wms_orderline b with(nolock)   " +
                    "on a.orderheaderid=b.orderheaderid  " +
                    "where a.ordertypeid = 3 and b.status='kitted'  " +
                    "and b.productsupplimentid!= b.subproductsupplimentid " +
                    "and b.Description like @LMID  " +
                    "Union all " +
                    "select b.* from wms_orderheader a with(nolock)  inner join wms_orderline b  with(nolock)  " +
                    "on a.orderheaderid=b.orderheaderid  " +
                    "where a.ordertypeid = 4 and b.status='unkitted'  " +
                    "and b.productsupplimentid = b.subproductsupplimentid " +
                    "and b.Description like @LMID  " +
                    ") c order by c.updateddate desc";
                    cn.Open();
                    SqlCommand cmd1 = new SqlCommand(strSQL, cn);
                    cmd1.Parameters.Add("@LMID", SqlDbType.VarChar).Value = "%" + str + "%";
                    OrderLineDetails.ListOrderLineDetails tmpresult = new OrderLineDetails.ListOrderLineDetails();
                    tmpresult = this.GetOrderLineCollectionFromReader(ExecuteReader(cmd1));

                    foreach (OrderLineDetails temp in tmpresult)
                    {
                        tmporderline.Add(temp);
                    }
                }
            }
            return tmporderline;

        }
        //-------------------------------------------------------------------------------
        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        internal override int GetOrderLinesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_OrderLine WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all OrderLineDetails by OrderHeaderID
        /// </summary>
        internal override OrderLineDetails.ListOrderLineDetails GetOrderLinesOrderHeaderID(Int64 orderheaderid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderLine.OrderLineID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderLine WITH(NOLOCK) where orderheaderid = @OrderHeaderID and (isDelete != 'Y' or isDelete is null)) "
                    + " AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderheaderid;

                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderLineDetails by OrderHeaderID
        /// </summary>
        internal override int GetOrderLinesOrderHeaderIDCount(Int64 orderheaderid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderLine WITH(NOLOCK) where orderheaderid = @orderheaderid"), cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderheaderid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override OrderLineDetails.ListOrderLineDetails GetOrderLinesOrderHeaderIDIgnoreCancel(Int64 orderheaderid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderLine.OrderLineID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderLine WITH(NOLOCK) where status NOT IN ('Cancelled', 'Reverted') and orderheaderid = @OrderHeaderID and (isDelete != 'Y' or isDelete is null)) "
                    + " AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderheaderid;

                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderLineDetails by OrderHeaderID
        /// </summary>
        internal override int GetOrderLinesOrderHeaderIDIgnoreCancelCount(Int64 orderheaderid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderLine WITH(NOLOCK) where status NOT IN ('Cancelled', 'Reverted') and orderheaderid = @orderheaderid"), cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderheaderid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        /// <summary>
        ///  Returns a collection with all OrderLineDetails by UpdatedBy
        /// </summary>
        internal override OrderLineDetails.ListOrderLineDetails GetOrderLinesUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderLine.OrderLineID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderLine WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderLineDetails by UpdatedBy
        /// </summary>
        internal override int GetOrderLinesUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderLine WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all OrderLineDetails by ProductSupplimentID
        /// </summary>
        internal override OrderLineDetails.ListOrderLineDetails GetOrderLinesProductSupplimentID(Int64 productsupplimentid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderLine.OrderLineID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderLine WITH(NOLOCK) where productsupplimentid = @ProductSupplimentID)"
                    + " AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productsupplimentid;

                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderLineDetails by ProductSupplimentID
        /// </summary>
        internal override int GetOrderLinesProductSupplimentIDCount(Int64 productsupplimentid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderLine WITH(NOLOCK) where productsupplimentid = @productsupplimentid"), cn);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productsupplimentid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all OrderLineDetails by SUOM
        /// </summary>
        internal override OrderLineDetails.ListOrderLineDetails GetOrderLinesSUOM(int suom, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderLine.OrderLineID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderLine WITH(NOLOCK) where suom = @SUOM)"
                    + " AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@SUOM", SqlDbType.Int).Value = suom;

                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderLineDetails by SUOM
        /// </summary>
        internal override int GetOrderLinesSUOMCount(int suom)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderLine WITH(NOLOCK) where suom = @suom"), cn);
                cmd.Parameters.Add("@SUOM", SqlDbType.Int).Value = suom;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all OrderLineDetails by ParentID
        /// </summary>
        internal override OrderLineDetails.ListOrderLineDetails GetOrderLinesParentID(Int64 parentid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderLine.OrderLineID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderLine WITH(NOLOCK) where parentid = @ParentID and status NOT IN ('Cancelled', 'Reverted'))"
                    + " AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ParentID", SqlDbType.BigInt).Value = parentid;

                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderLineDetails by ParentID
        /// </summary>
        internal override int GetOrderLinesParentIDCount(Int64 parentid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderLine WITH(NOLOCK) where parentid = @parentid"), cn);
                cmd.Parameters.Add("@ParentID", SqlDbType.BigInt).Value = parentid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all OrderLineDetails by SubProductSupplimentID
        /// </summary>
        internal override OrderLineDetails.ListOrderLineDetails GetOrderLinesSubProductSupplimentID(Int64 subproductsupplimentid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderLine.OrderLineID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderLine WITH(NOLOCK) where subproductsupplimentid = @SubProductSupplimentID)"
                    + " AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = subproductsupplimentid;

                cn.Open();
                return this.GetOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderLineDetails by SubProductSupplimentID
        /// </summary>
        internal override int GetOrderLinesSubProductSupplimentIDCount(Int64 subproductsupplimentid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderLine WITH(NOLOCK) where subproductsupplimentid = @subproductsupplimentid"), cn);
                cmd.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = subproductsupplimentid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all OrderLineDetails filtered by id
        /// </summary>
        internal override OrderLineDetails GetOrderLineByID(Int64 orderLineID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_OrderLine WITH(NOLOCK) WHERE orderLineID = @OrderLineID", cn);
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;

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

        /// <summary>
        /// Insert a OrderLineDetails
        /// </summary>
        /// 
        // added by raymond chiu on 2010-02-23 for SAP Integration

        internal override int InsertSAP_GoodsReceive_NormalPO(string Movement_Type, string Movement_Code, string Movement_Doc,
            Int64? PONo, Int64? OrderheaderID, Int64? OrderlineID, Int64? MaterialCode, Int64? SubProductSupplimentID,
            Int32? ItemNoOfPO, int? Quantity, string StorageLoc, DateTime? CreateDate, int? CreatedBy, string DocNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string str = "insert into mySAP_Control_GoodsReceive_NormalPO ( Movement_Type,Movement_Code,Movement_Doc,";
                str += "PONo,OrderheaderID,OrderlineID,MaterialCode,SubProductSupplimentID,";
                str += "ItemNoOfPO,Quantity,StorageLoc,CreateDate,CreatedBy,DocNo) values ";
                str += "    (@Movement_Type,@Movement_Code,@Movement_Doc,";
                str += "@PONo,@OrderheaderID,@OrderlineID,@MaterialCode,@SubProductSupplimentID,";
                str += "@ItemNoOfPO,@Quantity,@StorageLoc,@CreateDate,@CreatedBy,@DocNo)";
                SqlCommand cmd = new SqlCommand(str, cn);
                cmd.Parameters.Add("@Movement_Type", SqlDbType.Char).Value = Movement_Type;
                cmd.Parameters.Add("@Movement_Code", SqlDbType.Char).Value = Movement_Code;
                cmd.Parameters.Add("@Movement_Doc", SqlDbType.Char).Value = Movement_Doc;
                cmd.Parameters.Add("@PONo", SqlDbType.BigInt).Value = PONo;
                cmd.Parameters.Add("@OrderheaderID", SqlDbType.BigInt).Value = OrderheaderID;
                cmd.Parameters.Add("@OrderlineID", SqlDbType.BigInt).Value = OrderlineID;
                cmd.Parameters.Add("@MaterialCode", SqlDbType.BigInt).Value = MaterialCode;
                cmd.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = SubProductSupplimentID;
                cmd.Parameters.Add("@ItemNoOfPO", SqlDbType.Int).Value = ItemNoOfPO;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = Quantity;
                cmd.Parameters.Add("@StorageLoc", SqlDbType.Char).Value = StorageLoc;
                cmd.Parameters.Add("@CreateDate", SqlDbType.DateTime).Value = CreateDate;
                cmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = CreatedBy;
                cmd.Parameters.Add("@DocNo", SqlDbType.VarChar).Value = DocNo;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }
        // added by raymond chiu on 2010-02-23 for SAP Integration

        internal override int InsertSAP_GoodsReceive_SubContractPO(string Movement_Type, string Movement_Code, string Movement_Doc,
            Int64? PONo, Int64? OrderheaderID, Int64? OrderlineID, Int64? FGMaterialCode, Int64? ProductSupplimentID,
            Int32? ItemNoOfPO, int? Quantity, string StorageLoc, Int64? ComponentCode, Int64? SubProductSupplimentID, string DocNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string str = "insert into mySAP_Control_GoodsReceive_SubContractPO ( Movement_Type,Movement_Code,Movement_Doc,";
                str += "PONo,OrderheaderID,OrderlineID,FGMaterialCode,ProductSupplimentID,";
                str += "ItemNoOfPO,Quantity,StorageLoc,ComponentCode,SubProductSupplimentID,DocNo) values ";
                str += "    (@Movement_Type,@Movement_Code,@Movement_Doc,";
                str += "@PONo,@OrderheaderID,@OrderlineID,@FGMaterialCode,@ProductSupplimentID,";
                str += "@ItemNoOfPO,@Quantity,@StorageLoc,@ComponentCode,@SubProductSupplimentID,@DocNo)";
                SqlCommand cmd = new SqlCommand(str, cn);
                cmd.Parameters.Add("@Movement_Type", SqlDbType.Char).Value = Movement_Type;
                cmd.Parameters.Add("@Movement_Code", SqlDbType.Char).Value = Movement_Code;
                cmd.Parameters.Add("@Movement_Doc", SqlDbType.Char).Value = Movement_Doc;
                cmd.Parameters.Add("@PONo", SqlDbType.BigInt).Value = PONo;
                cmd.Parameters.Add("@OrderheaderID", SqlDbType.BigInt).Value = OrderheaderID;
                cmd.Parameters.Add("@OrderlineID", SqlDbType.BigInt).Value = OrderlineID;
                cmd.Parameters.Add("@FGMaterialCode", SqlDbType.BigInt).Value = FGMaterialCode;
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = ProductSupplimentID;
                cmd.Parameters.Add("@ItemNoOfPO", SqlDbType.Int).Value = ItemNoOfPO;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = Quantity;
                cmd.Parameters.Add("@StorageLoc", SqlDbType.Char).Value = StorageLoc;
                cmd.Parameters.Add("@ComponentCode", SqlDbType.BigInt).Value = ComponentCode;
                cmd.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = SubProductSupplimentID;
                cmd.Parameters.Add("@DocNo", SqlDbType.VarChar).Value = DocNo;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }
        // added by raymond chiu on 2010-02-23 for SAP Integration

        internal override int InsertSAP_GoodsReceive_SubConIssue(string Movement_Type,
            Int64? PONo, Int64? OrderheaderID, Int64? OrderlineID, Int64? ComponentCode, Int64? SubProductSupplimentID,
            Int32? ItemNoOfPO, int? Quantity, string StorageLoc, string DocNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string str = "insert into mySAP_Control_GoodsReceive_SubConIssue ( Movement_Type,";
                str += "PONo,OrderheaderID,OrderlineID,ComponentCode,SubProductSupplimentID,";
                str += "ItemNoOfPO,Quantity,StorageLoc,DocNo) values ";
                str += "    (@Movement_Type,@PONo,@OrderheaderID,@OrderlineID,@ComponentCode,@SubProductSupplimentID,";
                str += "@ItemNoOfPO,@Quantity,@StorageLoc,@DocNo)";
                SqlCommand cmd = new SqlCommand(str, cn);
                cmd.Parameters.Add("@Movement_Type", SqlDbType.Char).Value = Movement_Type;
                cmd.Parameters.Add("@PONo", SqlDbType.BigInt).Value = PONo;
                cmd.Parameters.Add("@OrderheaderID", SqlDbType.BigInt).Value = OrderheaderID;
                cmd.Parameters.Add("@OrderlineID", SqlDbType.BigInt).Value = OrderlineID;
                cmd.Parameters.Add("@ItemNoOfPO", SqlDbType.Int).Value = ItemNoOfPO;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = Quantity;
                cmd.Parameters.Add("@StorageLoc", SqlDbType.Char).Value = StorageLoc;
                cmd.Parameters.Add("@ComponentCode", SqlDbType.BigInt).Value = ComponentCode;
                cmd.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = SubProductSupplimentID;
                cmd.Parameters.Add("@DocNo", SqlDbType.VarChar).Value = DocNo;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        // added by raymond chiu on 2010-03-15 for return goods issue SAP Integraion
        internal override int InsertSAP_GoodsIssue_Return(string Movement_Type, Int64? OrderHeaderID
            , Int64? OrderLineID, Int64? ReturnSONo, Int64? ProductSupplimentID, Int64? SO_MaterialNo
            , string Material_Code, Int64? Quantity, string Storage_Loc)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string str = "insert into mySAP_Control_ReturnGoodsIssue( Movement_Type,ReturnSONo,OrderHeaderID";
                str += " ,OrderLineID,SO_MaterialNo,Material_Code,ProductSupplimentID ,Quantity,StorageLoc ";
                str += " ) values (@Movement_Type,@SONo,@OrderHeaderID ,@OrderLineID";
                str += " ,@MaterialNo,@MaterialDesc,@ProductSupplimentID,@Quantity,@StorageLoc ";
                str += " )";
                SqlCommand cmd = new SqlCommand(str, cn);
                cmd.Parameters.Add("@Movement_Type", SqlDbType.Char).Value = Movement_Type;
                cmd.Parameters.Add("@SONo", SqlDbType.BigInt).Value = ReturnSONo;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = OrderHeaderID;
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = OrderLineID;
                cmd.Parameters.Add("@MaterialNo", SqlDbType.BigInt).Value = SO_MaterialNo;
                cmd.Parameters.Add("@MaterialDesc", SqlDbType.VarChar).Value = Material_Code;
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = ProductSupplimentID;
                cmd.Parameters.Add("@Quantity", SqlDbType.BigInt).Value = Quantity;
                cmd.Parameters.Add("@StorageLoc", SqlDbType.Char).Value = Storage_Loc;
                cn.Open();
                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }

        }


        // added by raymond chiu on 2010-03-02 for goods issue SAP Integration
        internal override int InsertSAP_GoodsIssue_NormalSO(string Movement_Type, Int64? SONo, Int64? OrderHeaderID
      , Int64? OrderLineID, Int64? MaterialNo, string MaterialDesc, Int64? ProductSupplimentID, Int64? Quantity
      , string StorageLoc)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string str = "insert into mySAP_Control_GoodsIssue_NormalSO( Movement_Type,SONo,OrderHeaderID";
                str += " ,OrderLineID,MaterialNo,MaterialDesc,ProductSupplimentID ,Quantity,StorageLoc ";
                str += " ) values (@Movement_Type,@SONo,@OrderHeaderID ,@OrderLineID";
                str += " ,@MaterialNo,@MaterialDesc,@ProductSupplimentID,@Quantity,@StorageLoc,@IsChgProd ";
                str += " )";
                SqlCommand cmd = new SqlCommand(str, cn);
                cmd.Parameters.Add("@Movement_Type", SqlDbType.Char).Value = Movement_Type;
                cmd.Parameters.Add("@SONo", SqlDbType.BigInt).Value = SONo;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = OrderHeaderID;
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = OrderLineID;
                cmd.Parameters.Add("@MaterialNo", SqlDbType.BigInt).Value = MaterialNo;
                cmd.Parameters.Add("@MaterialDesc", SqlDbType.VarChar).Value = MaterialDesc;
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = ProductSupplimentID;
                cmd.Parameters.Add("@Quantity", SqlDbType.BigInt).Value = Quantity;
                cmd.Parameters.Add("@StorageLoc", SqlDbType.Char).Value = StorageLoc;
                cn.Open();
                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        internal override int InsertSAP_ReverseGoodsIssue(Int64 OrderHeaderID, Int64 OrderLineID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string str = "select DONo from mySAP_Control_GoodsIssue_NormalSO with(nolock)  where orderlineID=@OrderLineID";
                SqlCommand cmd = new SqlCommand(str, cn);
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = OrderLineID;
                cn.Open();
                Int64? DONo;
                int ret = 0;
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    DONo = DataAccess.CastTo<Int64?>(reader["DONo"]);
                    if (DONo != null)
                    {
                        str = "Insert into mySAP_Control_ReverseGoodsIssue (Movement_Type, OrderHeaderID, OrderLineID,";
                        str += " DONo ) values (@Movement_Type, @OrderHeaderID, @OrderLineID, @DONo)";
                        SqlCommand cmd1 = new SqlCommand(str, cn);
                        cmd1.Parameters.Add("@Movement_Type", SqlDbType.Char).Value = "602";
                        cmd1.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = OrderHeaderID;
                        cmd1.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = OrderLineID;
                        cmd1.Parameters.Add("@DONo", SqlDbType.BigInt).Value = DONo;
                        ret = Convert.ToInt32(this.ExecuteScalar(cmd1));
                        return ret;
                    }
                }

                return ret;

            }
        }

        internal override int UpdateSAP_GoodsIssue_NormalSO(string AWBNo, string Remarks, Int64 OrderLineID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string str = "update mySAP_Control_GoodsIssue_NormalSO set AWBNo=@AWBNo, Remarks=@Remarks ";
                str += " where OrderLineID=@OrderLineID ";
                SqlCommand cmd = new SqlCommand(str, cn);
                cmd.Parameters.Add("@AWBNo", SqlDbType.VarChar).Value = AWBNo;
                cmd.Parameters.Add("@Remarks", SqlDbType.VarChar).Value = Remarks;
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = OrderLineID;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        internal override int InsertOrderLine(OrderLineDetails orderLineDetail)
        {
            using (var wmsDB = new WMSDatabaseDataContext())
            {
                wmsDB.Connection.Open();
                wmsDB.Transaction = wmsDB.Connection.BeginTransaction();

                try
                {
                    var orderline = new WMS_OrderLine();
                    orderline.AccCategory = string.IsNullOrEmpty(orderLineDetail.AccCategory) ? (char?)null : Convert.ToChar(orderLineDetail.AccCategory);
                    orderline.BatchNo = orderLineDetail.BatchNo;
                    orderline.Description = orderLineDetail.Description;
                    orderline.IsChgProd = orderLineDetail.IsChgProd.HasValue ? orderLineDetail.IsChgProd.Value : 0;
                    orderline.IsCusKit = orderLineDetail.IsCusKit.HasValue ? orderLineDetail.IsCusKit.Value : 0;
                    orderline.isDelete = string.IsNullOrEmpty(orderLineDetail.IsDelete) ? (char?)null : Convert.ToChar(orderLineDetail.IsDelete);
                    orderline.ItemCat = string.IsNullOrEmpty(orderLineDetail.ItemCat) ? (char?)null : Convert.ToChar(orderLineDetail.ItemCat);
                    orderline.ItemNoOfPO = orderLineDetail.ItemNoOfPO;
                    orderline.LineInfo = orderLineDetail.LineInfo;
                    orderline.LMID = orderLineDetail.LMID;
                    orderline.LMID1 = orderLineDetail.LMID1;
                    orderline.LotNo = orderLineDetail.LotNo;
                    orderline.OrderHeaderID = orderLineDetail.OrderHeaderID;
                    orderline.ParentID = orderLineDetail.ParentID;
                    orderline.PONo = orderLineDetail.PONo;
                    orderline.ProductSupplimentID = orderLineDetail.ProductSupplimentID;
                    orderline.PutAwayQuantity = orderLineDetail.PutAwayQuantity;
                    orderline.QCQty = orderLineDetail.QCQty;
                    orderline.Quantity = orderLineDetail.Quantity;
                    orderline.Remarks = orderLineDetail.Remarks;
                    orderline.SerialNum = orderLineDetail.SerialNum;
                    orderline.ShipNo = orderLineDetail.ShipNo;
                    orderline.Status = orderLineDetail.Status;
                    orderline.StorageLoc = orderLineDetail.StorageLoc;
                    orderline.SubProductSupplimentID = orderLineDetail.SubProductSupplimentID;
                    orderline.SubQuantity = orderLineDetail.SubQuantity;
                    orderline.SUOM = orderLineDetail.SUOM;
                    orderline.UpdatedBy = orderLineDetail.UpdatedBy;
                    orderline.UpdatedDate = DateTime.Now;
                    wmsDB.WMS_OrderLines.InsertOnSubmit(orderline);
                    wmsDB.SubmitChanges();
                    wmsDB.Transaction.Commit();
                    return (int)orderline.OrderLineID;
                }
                catch (Exception ex)
                {
                    wmsDB.Transaction.Rollback();
                    throw ex;
                }
                finally
                {
                    wmsDB.Connection.Close();
                }
            }

            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    //SqlCommand cmd = new SqlCommand("INSERT INTO WMS_OrderLine (OrderHeaderID, ProductSupplimentID, SubProductSupplimentID, Quantity, SubQuantity, PutAwayQuantity, SUOM, BatchNo, LineInfo, Status, UpdatedBy, UpdatedDate, ParentID, Remarks, ShipNo, QCQty, LotNo, Description, LMID, LMID1, PONo, ItemNoOfPO, isDelete, ItemCat, AccCategory, StorageLoc, SerialNum) VALUES (@OrderHeaderID, @ProductSupplimentID, @SubProductSupplimentID, @Quantity, @SubQuantity, @PutAwayQuantity, @SUOM, @BatchNo, @LineInfo, @Status, @UpdatedBy, @UpdatedDate, @ParentID, @Remarks, @ShipNo, @QCQty, @LotNo, @Description, @LMID, @LMID1, @PONo, @ItemNoOfPO, @isDelete, @ItemCat, @AccCategory, @StorageLoc, @SerialNum);SELECT SCOPE_IDENTITY()", cn);
            //    SqlCommand cmd = new SqlCommand("INSERT INTO WMS_OrderLine (OrderHeaderID, ProductSupplimentID, SubProductSupplimentID, Quantity, SubQuantity, PutAwayQuantity, SUOM, BatchNo, LineInfo, Status, UpdatedBy, UpdatedDate, ParentID, Remarks, ShipNo, QCQty, LotNo, Description, LMID, LMID1, PONo, ItemNoOfPO, isDelete, ItemCat, AccCategory, StorageLoc, IsChgProd) VALUES (@OrderHeaderID, @ProductSupplimentID, @SubProductSupplimentID, @Quantity, @SubQuantity, @PutAwayQuantity, @SUOM, @BatchNo, @LineInfo, @Status, @UpdatedBy, @UpdatedDate, @ParentID, @Remarks, @ShipNo, @QCQty, @LotNo, @Description, @LMID, @LMID1, @PONo, @ItemNoOfPO, @isDelete, @ItemCat, @AccCategory, @StorageLoc, @IsChgProd);SELECT SCOPE_IDENTITY()", cn);
            //    cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)wMS_OrderLine.OrderHeaderID ?? DBNull.Value;
            //    cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = (object)wMS_OrderLine.ProductSupplimentID ?? DBNull.Value;
            //    cmd.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = (object)wMS_OrderLine.SubProductSupplimentID ?? DBNull.Value;
            //    cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = (object)wMS_OrderLine.Quantity ?? DBNull.Value;
            //    cmd.Parameters.Add("@SubQuantity", SqlDbType.Int).Value = (object)wMS_OrderLine.SubQuantity ?? DBNull.Value;
            //    cmd.Parameters.Add("@PutAwayQuantity", SqlDbType.Int).Value = (object)wMS_OrderLine.PutAwayQuantity ?? DBNull.Value;
            //    cmd.Parameters.Add("@SUOM", SqlDbType.Int).Value = (object)wMS_OrderLine.SUOM ?? DBNull.Value;
            //    cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = (object)wMS_OrderLine.BatchNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@LineInfo", SqlDbType.Text).Value = (object)wMS_OrderLine.LineInfo ?? DBNull.Value;
            //    cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = (object)wMS_OrderLine.Status ?? DBNull.Value;
            //    cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_OrderLine.UpdatedBy ?? DBNull.Value;
            //    cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_OrderLine.UpdatedDate ?? DBNull.Value;
            //    cmd.Parameters.Add("@ParentID", SqlDbType.BigInt).Value = (object)wMS_OrderLine.ParentID ?? DBNull.Value;
            //    cmd.Parameters.Add("@Remarks", SqlDbType.Text).Value = (object)wMS_OrderLine.Remarks ?? DBNull.Value;
            //    cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = (object)wMS_OrderLine.ShipNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@QCQty", SqlDbType.Int).Value = (object)wMS_OrderLine.QCQty ?? DBNull.Value;
            //    cmd.Parameters.Add("@LotNo", SqlDbType.VarChar).Value = (object)wMS_OrderLine.LotNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@Description", SqlDbType.Text).Value = (object)wMS_OrderLine.Description ?? DBNull.Value;
            //    cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = (object)wMS_OrderLine.LMID ?? DBNull.Value;
            //    cmd.Parameters.Add("@LMID1", SqlDbType.VarChar).Value = (object)wMS_OrderLine.LMID1 ?? DBNull.Value;
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = (object)wMS_OrderLine.PONo ?? DBNull.Value;
            //    cmd.Parameters.Add("@ItemNoOfPO", SqlDbType.Decimal).Value = (object)wMS_OrderLine.ItemNoOfPO ?? DBNull.Value;
            //    cmd.Parameters.Add("@isDelete", SqlDbType.Char).Value = (object)wMS_OrderLine.IsDelete ?? DBNull.Value;
            //    cmd.Parameters.Add("@ItemCat", SqlDbType.Char).Value = (object)wMS_OrderLine.ItemCat ?? DBNull.Value;
            //    cmd.Parameters.Add("@AccCategory", SqlDbType.Char).Value = (object)wMS_OrderLine.AccCategory ?? DBNull.Value;
            //    cmd.Parameters.Add("@SerialNum", SqlDbType.VarChar).Value = (object)wMS_OrderLine.SerialNum ?? DBNull.Value;

            //    if ((object)wMS_OrderLine.StorageLoc == DBNull.Value || (object)wMS_OrderLine.StorageLoc == null)
            //    {
            //        OrderHeader ordhdr = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(wMS_OrderLine.OrderHeaderID));
            //        string storageloc = WarehouseSuppliment.GetSAPLocation(Convert.ToInt64(ordhdr.WarehouseSupplimentID));

            //        if (string.IsNullOrEmpty(storageloc))
            //            cmd.Parameters.Add("@StorageLoc", SqlDbType.Char).Value = DBNull.Value;
            //        else
            //            cmd.Parameters.Add("@StorageLoc", SqlDbType.Char).Value = storageloc;
            //    }
            //    else
            //        cmd.Parameters.Add("@StorageLoc", SqlDbType.Char).Value = (object)wMS_OrderLine.StorageLoc ?? DBNull.Value;

            //    cmd.Parameters.AddWithValue("@IsChgProd", wMS_OrderLine.IsChgProd);
            //    cn.Open();

            //    int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
            //    return ret;
            //}
        }

        /// <summary>
        /// Update a OrderLineDetails
        /// </summary>
        /// 
        internal override bool DeleteOrderLineItems(long orderlineid, int? UpdUser)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(this.ConnectionString))
                {
                    SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET isDelete='Y', UpdatedDate=getdate(), UpdatedBy=@UpdUser where orderlineid = @OrderLineID ", cn);
                    cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderlineid;
                    cmd.Parameters.Add("@UpdUser", SqlDbType.Int).Value = UpdUser;
                    cn.Open();
                    int ret = this.ExecuteNonQuery(cmd);

                }

            }
            catch (Exception e)
            {
                return false;
            }
            return true;
        }


        internal override bool UpdateOrderLine(OrderLineDetails orderLineDetail)
        {
            using (var wmsDB = new WMSDatabaseDataContext())
            {
                wmsDB.Connection.Open();
                wmsDB.Transaction = wmsDB.Connection.BeginTransaction();

                try
                {
                    var orderline = wmsDB.WMS_OrderLines.Single(t => t.OrderLineID == orderLineDetail.OrderLineID);
                    orderline.AccCategory = string.IsNullOrEmpty(orderLineDetail.AccCategory) ? (char?)null : Convert.ToChar(orderLineDetail.AccCategory);
                    orderline.BatchNo = orderLineDetail.BatchNo;
                    orderline.Description = orderLineDetail.Description;
                    orderline.IsChgProd = orderLineDetail.IsChgProd.HasValue ? orderLineDetail.IsChgProd.Value : 0;
                    orderline.IsCusKit = orderLineDetail.IsCusKit.HasValue ? orderLineDetail.IsCusKit.Value : 0;
                    orderline.isDelete = string.IsNullOrEmpty(orderLineDetail.IsDelete) ? (char?)null : Convert.ToChar(orderLineDetail.IsDelete);
                    orderline.ItemCat = string.IsNullOrEmpty(orderLineDetail.ItemCat) ? (char?)null : Convert.ToChar(orderLineDetail.ItemCat);
                    orderline.ItemNoOfPO = orderLineDetail.ItemNoOfPO;
                    orderline.LineInfo = orderLineDetail.LineInfo;
                    orderline.LMID = orderLineDetail.LMID;
                    orderline.LMID1 = orderLineDetail.LMID1;
                    orderline.LotNo = orderLineDetail.LotNo;
                    orderline.OrderHeaderID = orderLineDetail.OrderHeaderID;
                    orderline.ParentID = orderLineDetail.ParentID;
                    orderline.PONo = orderLineDetail.PONo;
                    orderline.ProductSupplimentID = orderLineDetail.ProductSupplimentID;
                    orderline.PutAwayQuantity = orderLineDetail.PutAwayQuantity;
                    orderline.QCQty = orderLineDetail.QCQty;
                    orderline.Quantity = orderLineDetail.Quantity;
                    orderline.Remarks = orderLineDetail.Remarks;
                    orderline.SerialNum = orderLineDetail.SerialNum;
                    orderline.ShipNo = orderLineDetail.ShipNo;
                    orderline.Status = orderLineDetail.Status;
                    orderline.StorageLoc = orderLineDetail.StorageLoc;
                    orderline.SubProductSupplimentID = orderLineDetail.SubProductSupplimentID;
                    orderline.SubQuantity = orderLineDetail.SubQuantity;
                    orderline.SUOM = orderLineDetail.SUOM;
                    orderline.UpdatedBy = orderLineDetail.UpdatedBy;
                    orderline.UpdatedDate = DateTime.Now;
                    wmsDB.SubmitChanges();
                    wmsDB.Transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    wmsDB.Transaction.Rollback();
                    throw ex;
                }
                finally
                {
                    wmsDB.Connection.Close();
                }
            }

            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    //SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET OrderHeaderID = @OrderHeaderID, ProductSupplimentID = @ProductSupplimentID, SubProductSupplimentID = @SubProductSupplimentID, Quantity = @Quantity, SubQuantity = @SubQuantity, PutAwayQuantity = @PutAwayQuantity, SUOM = @SUOM, BatchNo = @BatchNo, LineInfo = @LineInfo, Status = @Status, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, ParentID = @ParentID, Remarks = @Remarks, ShipNo = @ShipNo, QCQty = @QCQty, LotNo = @LotNo, Description = @Description, LMID = @LMID, LMID1 = @LMID1, PONo=@PONo, ItemNoOfPO=@ItemNoOfPO, IsDelete=@isDelete, ItemCat=@ItemCat, AccCategory=@AccCategory, StorageLoc=@StorageLoc, SerialNum=@SerialNum WHERE orderLineID = @OrderLineID", cn);
            //    SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET OrderHeaderID = @OrderHeaderID, ProductSupplimentID = @ProductSupplimentID, SubProductSupplimentID = @SubProductSupplimentID, Quantity = @Quantity, SubQuantity = @SubQuantity, PutAwayQuantity = @PutAwayQuantity, SUOM = @SUOM, BatchNo = @BatchNo, LineInfo = @LineInfo, Status = @Status, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, ParentID = @ParentID, Remarks = @Remarks, ShipNo = @ShipNo, QCQty = @QCQty, LotNo = @LotNo, Description = @Description, LMID = @LMID, LMID1 = @LMID1, PONo=@PONo, ItemNoOfPO=@ItemNoOfPO, IsDelete=@isDelete, ItemCat=@ItemCat, AccCategory=@AccCategory, StorageLoc=@StorageLoc, IsChgProd = @IsChgProd WHERE orderLineID = @OrderLineID", cn);
            //    cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = wMS_OrderLine.OrderLineID;
            //    cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)wMS_OrderLine.OrderHeaderID ?? DBNull.Value;
            //    cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = (object)wMS_OrderLine.ProductSupplimentID ?? DBNull.Value;
            //    cmd.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = (object)wMS_OrderLine.SubProductSupplimentID ?? DBNull.Value;
            //    cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = (object)wMS_OrderLine.Quantity ?? DBNull.Value;
            //    cmd.Parameters.Add("@SubQuantity", SqlDbType.Int).Value = (object)wMS_OrderLine.SubQuantity ?? DBNull.Value;
            //    cmd.Parameters.Add("@PutAwayQuantity", SqlDbType.Int).Value = (object)wMS_OrderLine.PutAwayQuantity ?? DBNull.Value;
            //    cmd.Parameters.Add("@SUOM", SqlDbType.Int).Value = (object)wMS_OrderLine.SUOM ?? DBNull.Value;
            //    cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = (object)wMS_OrderLine.BatchNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@LineInfo", SqlDbType.Text).Value = (object)wMS_OrderLine.LineInfo ?? DBNull.Value;
            //    cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = (object)wMS_OrderLine.Status ?? DBNull.Value;
            //    cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_OrderLine.UpdatedBy ?? DBNull.Value;
            //    cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_OrderLine.UpdatedDate ?? DBNull.Value;
            //    cmd.Parameters.Add("@ParentID", SqlDbType.BigInt).Value = (object)wMS_OrderLine.ParentID ?? DBNull.Value;
            //    cmd.Parameters.Add("@Remarks", SqlDbType.Text).Value = (object)wMS_OrderLine.Remarks ?? DBNull.Value;
            //    cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = (object)wMS_OrderLine.ShipNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@QCQty", SqlDbType.Int).Value = (object)wMS_OrderLine.QCQty ?? DBNull.Value;
            //    cmd.Parameters.Add("@LotNo", SqlDbType.VarChar).Value = (object)wMS_OrderLine.LotNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@Description", SqlDbType.Text).Value = (object)wMS_OrderLine.Description ?? DBNull.Value;
            //    cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = (object)wMS_OrderLine.LMID ?? DBNull.Value;
            //    cmd.Parameters.Add("@LMID1", SqlDbType.VarChar).Value = (object)wMS_OrderLine.LMID1 ?? DBNull.Value;
            //    cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = (object)wMS_OrderLine.PONo ?? DBNull.Value;
            //    cmd.Parameters.Add("@ItemNoOfPO", SqlDbType.Decimal).Value = (object)wMS_OrderLine.ItemNoOfPO ?? DBNull.Value;
            //    cmd.Parameters.Add("@isDelete", SqlDbType.Char).Value = (object)wMS_OrderLine.IsDelete ?? DBNull.Value;
            //    cmd.Parameters.Add("@ItemCat", SqlDbType.Char).Value = (object)wMS_OrderLine.ItemCat ?? DBNull.Value;
            //    cmd.Parameters.Add("@AccCategory", SqlDbType.Char).Value = (object)wMS_OrderLine.AccCategory ?? DBNull.Value;
            //    cmd.Parameters.Add("@StorageLoc", SqlDbType.Char).Value = (object)wMS_OrderLine.StorageLoc ?? DBNull.Value;
            //    cmd.Parameters.Add("@SerialNum", SqlDbType.VarChar).Value = (object)wMS_OrderLine.SerialNum ?? DBNull.Value;
            //    cmd.Parameters.AddWithValue("@IsChgProd", wMS_OrderLine.IsChgProd);
            //    cmd.Parameters.AddWithValue("@IsChgProd", wMS_OrderLine.IsChgProd);

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
        }

        /// <summary>
        /// Delete a OrderLine
        /// </summary>
        internal override bool DeleteOrderLine(Int64 orderLineID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_OrderLine WHERE orderLineID = @OrderLineID", cn);
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_orderstatus
        // ************************************************************
        //  Methods that deal with OrderStatus
        // ************************************************************


        /// <summary>
        /// Returns a collection with all OrderStatusDetails
        /// </summary>
        internal override OrderStatusDetails.ListOrderStatusDetails GetOrderStatuses(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderStatus.StatusID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_OrderStatus WITH(NOLOCK)) AS AllOrderStatus WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetOrderStatusCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderStatus
        /// </summary>
        internal override int GetOrderStatusesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_OrderStatus WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all OrderStatusDetails by UpdatedBy
        /// </summary>
        internal override OrderStatusDetails.ListOrderStatusDetails GetOrderStatussesUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderStatuss.StatusID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderStatus  WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllOrderStatus WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetOrderStatusCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderStatusDetails by UpdatedBy
        /// </summary>
        internal override int GetOrderStatussesUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderStatus WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all OrderStatusDetails filtered by id
        /// </summary>
        /// 
        internal override long? getOrderLineID(long orderheaderid, decimal ItemNoOfPO)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT orderlineid FROM WMS_OrderLine WITH(NOLOCK) where orderheaderid= @orderheaderid and ItemNoOfPO=@ItemNoOfPO", cn);
                cn.Open();
                cmd.Parameters.Add("@orderheaderid", SqlDbType.BigInt).Value = orderheaderid;
                cmd.Parameters.Add("@ItemNoOfPO", SqlDbType.Decimal).Value = ItemNoOfPO;
                return (long?)this.ExecuteScalar(cmd);
            }
        }

        internal override bool getEnableSerialNum(string productid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("Select count(*) from  Gqnet.dbo.ProdAttributes with(Nolock)  where   Attributecode = 55 and prodcode=@productid", cn);
                cn.Open();
                cmd.Parameters.Add("@productid", SqlDbType.VarChar).Value = productid.Trim();
                int recno = (int)this.ExecuteScalar(cmd);
                if (recno == 0)
                    return false;
                else
                    return true;
            }
        }
        internal override OrderStatusDetails GetOrderStatusByID(Byte statusID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_OrderStatus WITH(NOLOCK) WHERE statusID = @StatusID", cn);
                cmd.Parameters.Add("@StatusID", SqlDbType.TinyInt).Value = statusID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetOrderStatusFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a OrderStatusDetails
        /// </summary>
        internal override int InsertOrderStatus(OrderStatusDetails wMS_OrderStatus)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_OrderStatus (StatusID, Status, Description, IsActive, UpdatedDate, UpdatedBy) VALUES (@StatusID, @Status, @Description, @IsActive, @UpdatedDate, @UpdatedBy)", cn);
                cmd.Parameters.Add("@StatusID", SqlDbType.TinyInt).Value = wMS_OrderStatus.StatusID;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = wMS_OrderStatus.Status;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_OrderStatus.Description ?? DBNull.Value;
                cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = wMS_OrderStatus.IsActive;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_OrderStatus.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_OrderStatus.UpdatedBy ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        /// Update a OrderStatusDetails
        /// </summary>
        internal override bool UpdateOrderStatus(OrderStatusDetails wMS_OrderStatus)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderStatus SET Status = @Status, Description = @Description, IsActive = @IsActive, UpdatedDate = @UpdatedDate, UpdatedBy = @UpdatedBy WHERE statusID = @StatusID", cn);
                cmd.Parameters.Add("@StatusID", SqlDbType.TinyInt).Value = wMS_OrderStatus.StatusID;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = wMS_OrderStatus.Status;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_OrderStatus.Description ?? DBNull.Value;
                cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = wMS_OrderStatus.IsActive;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_OrderStatus.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_OrderStatus.UpdatedBy ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a OrderStatus
        /// </summary>
        internal override bool DeleteOrderStatus(Byte statusID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_OrderStatus WHERE statusID = @StatusID", cn);
                cmd.Parameters.Add("@StatusID", SqlDbType.TinyInt).Value = statusID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_ordertype
        // ************************************************************
        //  Methods that deal with OrderType
        // ************************************************************


        /// <summary>
        /// Returns a collection with all OrderTypeDetails
        /// </summary>
        internal override OrderTypeDetails.ListOrderTypeDetails GetOrderTypes(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderType.OrderTypeID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_OrderType WITH(NOLOCK)) AS AllOrderType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetOrderTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderType
        /// </summary>
        internal override int GetOrderTypesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_OrderType WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all OrderTypeDetails by UpdatedBy
        /// </summary>
        internal override OrderTypeDetails.ListOrderTypeDetails GetOrderTypesUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_OrderType.OrderTypeID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_OrderType WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllOrderType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetOrderTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderTypeDetails by UpdatedBy
        /// </summary>
        internal override int GetOrderTypesUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_OrderType WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all OrderTypeDetails filtered by id
        /// </summary>
        internal override OrderTypeDetails GetOrderTypeByID(int orderTypeID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_OrderType WITH(NOLOCK) WHERE orderTypeID = @OrderTypeID", cn);
                cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetOrderTypeFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a OrderTypeDetails
        /// </summary>
        internal override int InsertOrderType(OrderTypeDetails wMS_OrderType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_OrderType (OrderTypeID, OrderType, UpdatedBy, UpdatedDate) VALUES (@OrderTypeID, @OrderType, @UpdatedBy, @UpdatedDate)", cn);
                cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = wMS_OrderType.OrderTypeID;
                cmd.Parameters.Add("@OrderType", SqlDbType.VarChar).Value = (object)wMS_OrderType.OrderTypeProperty ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_OrderType.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_OrderType.UpdatedDate ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        /// Update a OrderTypeDetails
        /// </summary>
        internal override bool UpdateOrderType(OrderTypeDetails wMS_OrderType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderType SET OrderType = @OrderType, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE orderTypeID = @OrderTypeID", cn);
                cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = wMS_OrderType.OrderTypeID;
                cmd.Parameters.Add("@OrderType", SqlDbType.VarChar).Value = (object)wMS_OrderType.OrderTypeProperty ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_OrderType.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_OrderType.UpdatedDate ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a OrderType
        /// </summary>
        internal override bool DeleteOrderType(int orderTypeID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_OrderType WHERE orderTypeID = @OrderTypeID", cn);
                cmd.Parameters.Add("@OrderTypeID", SqlDbType.Int).Value = orderTypeID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_privileges
        // ************************************************************
        //  Methods that deal with Privilege
        // ************************************************************


        /// <summary>
        /// Returns a collection with all PrivilegeDetails
        /// </summary>
        internal override PrivilegeDetails.ListPrivilegeDetails GetPrivileges(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Privileges.PrivilegeID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_Privileges WITH(NOLOCK)) AS AllPrivilege WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetPrivilegeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of Privilege
        /// </summary>
        internal override int GetPrivilegesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_Privileges WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all PrivilegeDetails by ModuleID
        /// </summary>
        internal override PrivilegeDetails.ListPrivilegeDetails GetPrivilegesModuleID(int moduleid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Privileges.PrivilegeID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Privileges WITH(NOLOCK) where moduleid = @ModuleID)"
                    + " AS AllPrivilege WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = moduleid;

                cn.Open();
                return this.GetPrivilegeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of PrivilegeDetails by ModuleID
        /// </summary>
        internal override int GetPrivilegesModuleIDCount(int moduleid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Privileges WITH(NOLOCK) where moduleid = @moduleid"), cn);
                cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = moduleid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all PrivilegeDetails by RoleID
        /// </summary>
        internal override PrivilegeDetails.ListPrivilegeDetails GetPrivilegesRoleID(int roleid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Privileges.PrivilegeID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Privileges WITH(NOLOCK) where roleid = @RoleID)"
                    + " AS AllPrivilege WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleid;

                cn.Open();
                return this.GetPrivilegeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of PrivilegeDetails by RoleID
        /// </summary>
        internal override int GetPrivilegesRoleIDCount(int roleid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Privileges WITH(NOLOCK) where roleid = @roleid"), cn);
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all PrivilegeDetails by UpdatedBy
        /// </summary>
        internal override PrivilegeDetails.ListPrivilegeDetails GetPrivilegesUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Privileges.PrivilegeID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Privileges WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllPrivilege WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetPrivilegeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of PrivilegeDetails by UpdatedBy
        /// </summary>
        internal override int GetPrivilegesUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Privileges WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all PrivilegeDetails filtered by id
        /// </summary>
        internal override PrivilegeDetails GetPrivilegeByID(Int64 privilegeID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_Privileges WITH(NOLOCK) WHERE privilegeID = @PrivilegeID", cn);
                cmd.Parameters.Add("@PrivilegeID", SqlDbType.BigInt).Value = privilegeID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetPrivilegeFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a PrivilegeDetails
        /// </summary>
        internal override int InsertPrivilege(PrivilegeDetails wMS_Privilege)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_Privileges (RoleID, ModuleID, ReadAccess, WriteAccess, DeleteAccess, UpdateAccess, UpdatedBy, UpdatedDate) VALUES (@RoleID, @ModuleID, @ReadAccess, @WriteAccess, @DeleteAccess, @UpdateAccess, @UpdatedBy, @UpdatedDate);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = (object)wMS_Privilege.RoleID ?? DBNull.Value;
                cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = (object)wMS_Privilege.ModuleID ?? DBNull.Value;
                cmd.Parameters.Add("@ReadAccess", SqlDbType.Bit).Value = wMS_Privilege.ReadAccess;
                cmd.Parameters.Add("@WriteAccess", SqlDbType.Bit).Value = wMS_Privilege.WriteAccess;
                cmd.Parameters.Add("@DeleteAccess", SqlDbType.Bit).Value = wMS_Privilege.DeleteAccess;
                cmd.Parameters.Add("@UpdateAccess", SqlDbType.Bit).Value = wMS_Privilege.UpdateAccess;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_Privilege.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_Privilege.UpdatedDate ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a PrivilegeDetails
        /// </summary>
        internal override bool UpdatePrivilege(PrivilegeDetails wMS_Privilege)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_Privileges SET RoleID = @RoleID, ModuleID = @ModuleID, ReadAccess = @ReadAccess, WriteAccess = @WriteAccess, DeleteAccess = @DeleteAccess, UpdateAccess = @UpdateAccess, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE privilegeID = @PrivilegeID", cn);
                cmd.Parameters.Add("@PrivilegeID", SqlDbType.BigInt).Value = wMS_Privilege.PrivilegeID;
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = (object)wMS_Privilege.RoleID ?? DBNull.Value;
                cmd.Parameters.Add("@ModuleID", SqlDbType.Int).Value = (object)wMS_Privilege.ModuleID ?? DBNull.Value;
                cmd.Parameters.Add("@ReadAccess", SqlDbType.Bit).Value = wMS_Privilege.ReadAccess;
                cmd.Parameters.Add("@WriteAccess", SqlDbType.Bit).Value = wMS_Privilege.WriteAccess;
                cmd.Parameters.Add("@DeleteAccess", SqlDbType.Bit).Value = wMS_Privilege.DeleteAccess;
                cmd.Parameters.Add("@UpdateAccess", SqlDbType.Bit).Value = wMS_Privilege.UpdateAccess;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_Privilege.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_Privilege.UpdatedDate ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a Privilege
        /// </summary>
        internal override bool DeletePrivilege(Int64 privilegeID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_Privileges WHERE privilegeID = @PrivilegeID", cn);
                cmd.Parameters.Add("@PrivilegeID", SqlDbType.BigInt).Value = privilegeID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }


        /// <summary>
        /// Delete a Privilege
        /// </summary>
        internal override bool DeletePrivilegeByRole(int roleID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_Privileges WHERE RoleID = @RoleID", cn);
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret > 0;
            }
        }


        /// <summary>
        /// Delete a Privilege
        /// </summary>
        internal override bool DeletePrivilegeByRole(int roleID, int ModuleGroupID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM  WMS_Privileges WHERE PrivilegeID in (SELECT WMS_Privileges.PrivilegeID FROM  WMS_Privileges INNER JOIN WMS_Modules ON WMS_Privileges.ModuleID = WMS_Modules.ModuleID WHERE WMS_Modules.GroupID=@GroupID  AND WMS_Privileges.RoleID=@RoleID)", cn);
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID;
                cmd.Parameters.Add("@GroupID", SqlDbType.Int).Value = ModuleGroupID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret > 0;
            }
        }


        #endregion

        #region methods for wms_productsuppliment
        // ************************************************************
        //  Methods that deal with ProductSuppliment
        // ************************************************************


        /// <summary>
        /// Returns a collection with All ProductSupplementDetails
        /// </summary>
        internal override ProductSupplimentDetails.ListProductSupplimentDetails GetProductSuppliments(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                //cmd.Connection = cn;                
                SqlCommand cmd = null;
                if (sortExpression == "Next7DayReport")
                {
                    cmd = new SqlCommand("WMS_SP_SELECT_GetProductSupplimentsNext7DayReport", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@pageSize", SqlDbType.Int).Value = pageSize;
                }
                else if (sortExpression == "Finished2ComponentReport")
                {
                    cmd = new SqlCommand();
                    cmd.Connection = cn;
                    cmd.CommandText = @"WITH BOMCTE 
                            AS 
                            ( SELECT ProductID AS PID, AssemblyID
                              FROM WMS_BOM WITH(NOLOCK)
                              WHERE AssemblyID IS NOT NULL
                            )
                            Select WMS_ProductSuppliment.ProductSupplimentID, WMS_ProductSuppliment.ProductID, '' as ProductDesc, NULL as CategoryID, NULL as ProductTypeID, NULL as ClassID, NULL as ProductImage, NULL as UOM, NULL as Height, NULL as Width, NULL as Length, NULL as SUOM1, NULL as SUOM2, NULL as SUOM3, NULL as Factor1, NULL as Factor2, NULL as Factor3, NULL as 
                                                  Width1, NULL as Width2, NULL as Width3, NULL as Height1, NULL as Height2, NULL as Height3, NULL as Length1, NULL as Length2, NULL as Length3, NULL as GrossWeight, NULL as GrossWeight1, NULL as GrossWeight2, NULL as GrossWeight3, NULL as Price, NULL as MovementType, NULL as 
                                                  Attachment1, NULL as Attachment2, NULL as CountryOfOrigin, NULL as Barcode, NULL as Tariff, WMS_ProductSuppliment.Status, NULL as UpdatedBy, NULL as UpdatedDate,  NULL as LastCountDate, NULL as Price1, NULL as Price3, NULL as Price4, NULL as Price5, NULL as 
                                                  BufferLevel, NULL as ChelanNo, NULL as CycleCountDays, cast(BOMCTE.AssemblyID as decimal(18,2)) as Price2
                              From BOMCTE Left Outer join WMS_ProductSuppliment WITH(NOLOCK)
                              On BOMCTE.PID = WMS_ProductSuppliment.ProductSupplimentID Order By BOMCTE.AssemblyID";
                    cmd.Parameters.Clear();
                }
                else
                {
                    string SQLOrderBy = string.Format("SELECT  [ProductSupplimentID],[ProductID],ProductDesc, [CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3] ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductSuppliment.ProductSupplimentID ASC");
                    SQLOrderBy = "SELECT * FROM (" + SQLOrderBy + ") "
                    + "AS RowNum FROM WMS_ProductSuppliment WITH(NOLOCK)) AS AllProductSuppliment WHERE RowNum BETWEEN @Start AND @End ";

                    cmd = new SqlCommand(SQLOrderBy, cn);
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                }

                cn.Open();
                //cmd.Connection = cn;
                return this.GetProductSupplimentCollectionFromReader(ExecuteReader(cmd));
                //if (sortExpression == "Next7DayReport")
                //{
                //    cmd.CommandText = "SELECT * FROM ( SELECT  [ProductSupplimentID],[ProductID],ProductDesc, [CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3] ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], (SELECT COUNTDATE FROM vw_LastStockCount WHERE vw_LastStockCount.WarehouseID=" + pageSize.ToString() + " AND vw_LastStockCount.ProductID=ProductSupplimentID) AS [LastCountDate] FROM WMS_ProductSuppliment) T WHERE  DATEADD(day,[CycleCountDays] , [LastCountDate])  Between GETDATE() AND DATEADD(day,7,GETDATE()) Order By  DATEADD(day,[CycleCountDays] , [LastCountDate]) ";
                //    cmd.Parameters.Clear();
                //}
                //cn.Open();                
            }
        }

        internal override DataSet GetProductSupplimentFilteredList()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                cn.Open();

                DataSet dataset = new DataSet();
                //SqlCommand cmd = new SqlCommand("SELECT WMS_ProductSuppliment.[ProductSupplimentID], WMS_ProductSuppliment.[ProductID], WMS_ProductSuppliment.[ProductID] + ' - ' + b.prodname  as ProductName, b.prodname as [ProductDesc], b.prodname as defaultlookuptext FROM WMS_ProductSuppliment WITH(NOLOCK) inner join inventory.dbo.product b with(nolock) on WMS_ProductSuppliment.productid=b.prodcode group by WMS_ProductSuppliment.productsupplimentid,WMS_ProductSuppliment.productid,b.prodname order by WMS_ProductSuppliment.[ProductID]", cn);
                SqlCommand cmd = new SqlCommand("SELECT ProductSupplimentID, ProductID, ProductID + ' - ' + ProductDesc  as ProductName, ProductDesc, ProductDesc as defaultlookuptext FROM WMS_ProductSuppliment WITH(NOLOCK) group by productsupplimentid,productid,productdesc order by ProductID", cn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dataset);

                return dataset;
            }
        }
        // Added by raymond chiu for using in getting product list by filtering
        internal override ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsByFilter(string productID, string productDesc, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT  [ProductSupplimentID],[ProductID],ProductDesc, [CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3] ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductSuppliment.ProductSupplimentID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_ProductSuppliment WITH(NOLOCK)) AS AllProductSuppliment WHERE RowNum BETWEEN @Start AND @End and ProductID like @ProductID and ProductDesc like @ProductDesc ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductID", SqlDbType.VarChar).Value = productID;
                cmd.Parameters.Add("@ProductDesc", SqlDbType.VarChar).Value = productDesc;

                cn.Open();
                return this.GetProductSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductSuppliment
        /// </summary>
        internal override int GetProductSupplimentsCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_ProductSuppliment WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with All ProductSupplementDetails by CategoryID
        /// </summary>
        internal override ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsCategoryID(int categoryid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT  [ProductSupplimentID],[ProductID],ProductDesc,[CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3]  ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductSuppliment.ProductSupplimentID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductSuppliment WITH(NOLOCK) where categoryid = @CategoryID)"
                    + " AS AllProductSuppliment WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = categoryid;

                cn.Open();
                return this.GetProductSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductSupplimentDetails by CategoryID
        /// </summary>
        internal override int GetProductSupplimentsCategoryIDCount(int categoryid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductSuppliment WITH(NOLOCK) where categoryid = @categoryid"), cn);
                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = categoryid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplementDetails by ClassID
        /// </summary>
        internal override ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsClassID(int classid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT  [ProductSupplimentID],[ProductID],ProductDesc, [CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3]  ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductSuppliment.ProductSupplimentID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductSuppliment WITH(NOLOCK) where classid = @ClassID)"
                    + " AS AllProductSuppliment WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ClassID", SqlDbType.Int).Value = classid;

                cn.Open();
                return this.GetProductSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductSupplimentDetails by ClassID
        /// </summary>
        internal override int GetProductSupplimentsClassIDCount(int classid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductSuppliment WITH(NOLOCK) where classid = @classid"), cn);
                cmd.Parameters.Add("@ClassID", SqlDbType.Int).Value = classid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplementDetails by UpdatedUser
        /// </summary>
        internal override ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT  [ProductSupplimentID],[ProductID],ProductDesc,[CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3]  ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductSuppliment.ProductSupplimentID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductSuppliment WITH(NOLOCK) where UpdatedBy = @userID)"
                    + " AS AllProductSuppliment WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@userID", SqlDbType.Int).Value = userID;

                cn.Open();
                return this.GetProductSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductSupplimentDetails by UpdatedUser
        /// </summary>
        internal override int GetProductSupplimentsUpdatedByCount(int userID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductSuppliment WITH(NOLOCK) where UpdatedBy = @userID"), cn);
                cmd.Parameters.Add("@userID", SqlDbType.Int).Value = userID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        /// <summary>
        ///  Returns a collection with All ProductSupplementDetails by ProductTypeID
        /// </summary>
        internal override ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsProductTypeID(int producttypeid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT  [ProductSupplimentID],[ProductID],ProductDesc, [CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3]  ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductSuppliment.ProductSupplimentID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductSuppliment WITH(NOLOCK) where producttypeid = @ProductTypeID)"
                    + " AS AllProductSuppliment WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductTypeID", SqlDbType.Int).Value = producttypeid;

                cn.Open();
                return this.GetProductSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductSupplimentDetails by ProductTypeID
        /// </summary>
        internal override int GetProductSupplimentsProductTypeIDCount(int producttypeid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductSuppliment WITH(NOLOCK) where producttypeid = @producttypeid"), cn);
                cmd.Parameters.Add("@ProductTypeID", SqlDbType.Int).Value = producttypeid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplementDetails by UOM
        /// </summary>
        internal override ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsUOM(int uom, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT  [ProductSupplimentID],[ProductID],ProductDesc, [CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3]  ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductSuppliment.ProductSupplimentID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductSuppliment WITH(NOLOCK) where uom = @UOM)"
                    + " AS AllProductSuppliment WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UOM", SqlDbType.Int).Value = uom;

                cn.Open();
                return this.GetProductSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductSupplimentDetails by UOM
        /// </summary>
        internal override int GetProductSupplimentsUOMCount(int uom)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductSuppliment WITH(NOLOCK) where uom = @uom"), cn);
                cmd.Parameters.Add("@UOM", SqlDbType.Int).Value = uom;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplementDetails by SUOM1
        /// </summary>
        internal override ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsSUOM1(int suom1, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT  [ProductSupplimentID],[ProductID],ProductDesc,[CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3]  ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductSuppliment.ProductSupplimentID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductSuppliment WITH(NOLOCK) where suom1 = @SUOM1)"
                    + " AS AllProductSuppliment WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@SUOM1", SqlDbType.Int).Value = suom1;

                cn.Open();
                return this.GetProductSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductSupplimentDetails by SUOM1
        /// </summary>
        internal override int GetProductSupplimentsSUOM1Count(int suom1)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductSuppliment WITH(NOLOCK) where suom1 = @suom1"), cn);
                cmd.Parameters.Add("@SUOM1", SqlDbType.Int).Value = suom1;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplementDetails by SUOM2
        /// </summary>
        internal override ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsSUOM2(int suom2, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT  [ProductSupplimentID],[ProductID],ProductDesc,[CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3]  ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductSuppliment.ProductSupplimentID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductSuppliment WITH(NOLOCK) where suom2 = @SUOM2)"
                    + " AS AllProductSuppliment WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@SUOM2", SqlDbType.Int).Value = suom2;

                cn.Open();
                return this.GetProductSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductSupplimentDetails by SUOM2
        /// </summary>
        internal override int GetProductSupplimentsSUOM2Count(int suom2)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductSuppliment WITH(NOLOCK) where suom2 = @suom2"), cn);
                cmd.Parameters.Add("@SUOM2", SqlDbType.Int).Value = suom2;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplementDetails by SUOM3
        /// </summary>
        internal override ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsSUOM3(int suom3, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT  [ProductSupplimentID],[ProductID],ProductDesc, [CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3]  ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductSuppliment.ProductSupplimentID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductSuppliment WITH(NOLOCK) where suom3 = @SUOM3)"
                    + " AS AllProductSuppliment WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@SUOM3", SqlDbType.Int).Value = suom3;

                cn.Open();
                return this.GetProductSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductSupplimentDetails by SUOM3
        /// </summary>
        internal override int GetProductSupplimentsSUOM3Count(int suom3)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductSuppliment WITH(NOLOCK) where suom3 = @suom3"), cn);
                cmd.Parameters.Add("@SUOM3", SqlDbType.Int).Value = suom3;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with All ProductSupplementDetails by ProductSupplimentID
        /// </summary>
        internal override ProductSupplimentDetails.ListProductSupplimentDetails GetProductSupplimentsProductSupplimentID(Int64 productsupplimentid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT  [ProductSupplimentID],[ProductID], ProductDesc, [CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3]  ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate], ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductSuppliment.ProductSupplimentID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductSuppliment WITH(NOLOCK) where productsupplimentid = @ProductSupplimentID)"
                    + " AS AllProductSuppliment WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productsupplimentid;

                cn.Open();
                return this.GetProductSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductSupplimentDetails by ProductSupplimentID
        /// </summary>
        internal override int GetProductSupplimentsProductSupplimentIDCount(Int64 productsupplimentid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductSuppliment WITH(NOLOCK) where productsupplimentid = @productsupplimentid"), cn);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productsupplimentid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with All ProductSupplementDetails filtered by id
        /// </summary>
        internal override ProductSupplimentDetails GetProductSupplimentByID(Int64 productSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT  [ProductSupplimentID],[ProductID],ProductDesc, [CategoryID],[ProductTypeID],[ClassID],[UOM],[Height],[Width],[Length],[SUOM1],[SUOM2],[SUOM3],[Factor1],[Factor2],[Factor3],[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3] ,[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2],[CountryOfOrigin],[Barcode],[Tariff],[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo ,[Status],[UpdatedBy],[UpdatedDate], [CycleCountDays], [LastCountDate] FROM WMS_ProductSuppliment WITH(NOLOCK) WHERE productSupplimentID = @ProductSupplimentID", cn);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;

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

        /// <summary>
        /// Insert a ProductSupplimentDetails
        /// </summary>
        internal override int InsertProductSuppliment(ProductSupplimentDetails wMS_ProductSuppliment)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_ProductSuppliment (ProductID, ProductDesc, CategoryID, ProductTypeID, ClassID, UOM, Height, Width, Length, SUOM1, SUOM2, SUOM3, Factor1, Factor2, Factor3,[Width1],[Width2],[Width3],[Height1],[Height2],[Height3],[Length1],[Length2],[Length3],[GrossWeight],[GrossWeight1],[GrossWeight2],[GrossWeight3],[Price],[MovementType],[Attachment1],[Attachment2], CountryOfOrigin, Barcode, Tariff,[Price1],[Price2],[Price3],[Price4],[Price5],[BufferLevel], ChelanNo, Status, UpdatedBy, UpdatedDate, CycleCountDays, LastCountDate) VALUES (@ProductID, @ProductDesc, @CategoryID, @ProductTypeID, @ClassID, @UOM, @Height, @Width, @Length, @SUOM1, @SUOM2, @SUOM3, @Factor1, @Factor2, @Factor3,@Width1,@Width2,@Width3,@Height1,@Height2,@Height3,@Length1,@Length2,@Length3,@GrossWeight,@GrossWeight1,@GrossWeight2,@GrossWeight3,@Price,@MovementType,@Attachment1,@Attachment2, @CountryOfOrigin, @Barcode, @Tariff,@Price1, @Price2, @Price3, @Price4, @Price5, @BufferLevel, @ChelanNo, @Status, @UpdatedBy, @UpdatedDate, @CycleCountDays, @LastCountDate);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.ProductID ?? DBNull.Value;
                cmd.Parameters.Add("@ProductDesc", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.ProductDesc ?? DBNull.Value;
                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.CategoryID ?? DBNull.Value;
                cmd.Parameters.Add("@ProductTypeID", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.ProductTypeID ?? DBNull.Value;
                cmd.Parameters.Add("@ClassID", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.ClassID ?? DBNull.Value;
                // cmd.Parameters.Add("@ProductImage", SqlDbType.Image).Value = (object)wMS_ProductSuppliment.ProductImage ?? DBNull.Value;
                cmd.Parameters.Add("@UOM", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.UOM ?? DBNull.Value;
                cmd.Parameters.Add("@Height", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Height ?? DBNull.Value;
                cmd.Parameters.Add("@Width", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Width ?? DBNull.Value;
                cmd.Parameters.Add("@Length", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Length ?? DBNull.Value;
                cmd.Parameters.Add("@Height1", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Height1 ?? DBNull.Value;
                cmd.Parameters.Add("@Width1", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Width1 ?? DBNull.Value;
                cmd.Parameters.Add("@Length1", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Length1 ?? DBNull.Value;
                cmd.Parameters.Add("@Height2", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Height2 ?? DBNull.Value;
                cmd.Parameters.Add("@Width2", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Width2 ?? DBNull.Value;
                cmd.Parameters.Add("@Length2", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Length2 ?? DBNull.Value;
                cmd.Parameters.Add("@Height3", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Height3 ?? DBNull.Value;
                cmd.Parameters.Add("@Width3", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Width3 ?? DBNull.Value;
                cmd.Parameters.Add("@Length3", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Length3 ?? DBNull.Value;
                cmd.Parameters.Add("@SUOM1", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.SUOM1 ?? DBNull.Value;
                cmd.Parameters.Add("@SUOM2", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.SUOM2 ?? DBNull.Value;
                cmd.Parameters.Add("@SUOM3", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.SUOM3 ?? DBNull.Value;
                cmd.Parameters.Add("@Factor1", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.Factor1 ?? DBNull.Value;
                cmd.Parameters.Add("@Factor2", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.Factor2 ?? DBNull.Value;
                cmd.Parameters.Add("@Factor3", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.Factor3 ?? DBNull.Value;
                cmd.Parameters.Add("@GrossWeight", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.GrossWeight ?? DBNull.Value;
                cmd.Parameters.Add("@GrossWeight1", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.GrossWeight1 ?? DBNull.Value;
                cmd.Parameters.Add("@GrossWeight2", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.GrossWeight2 ?? DBNull.Value;
                cmd.Parameters.Add("@GrossWeight3", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.GrossWeight3 ?? DBNull.Value;
                cmd.Parameters.Add("@Price", SqlDbType.Money).Value = (object)wMS_ProductSuppliment.Price ?? DBNull.Value;
                cmd.Parameters.Add("@MovementType", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.MovementType ?? DBNull.Value;
                cmd.Parameters.Add("@Attachment1", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.Attachment1 ?? DBNull.Value;
                cmd.Parameters.Add("@Attachment2", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.Attachment2 ?? DBNull.Value;
                cmd.Parameters.Add("@CountryOfOrigin", SqlDbType.Char).Value = (object)wMS_ProductSuppliment.CountryOfOrigin ?? DBNull.Value;
                cmd.Parameters.Add("@Barcode", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.Barcode ?? DBNull.Value;
                cmd.Parameters.Add("@Tariff", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.Tariff ?? DBNull.Value;
                cmd.Parameters.Add("@Price1", SqlDbType.Money).Value = (object)wMS_ProductSuppliment.Price1 ?? DBNull.Value;
                cmd.Parameters.Add("@Price2", SqlDbType.Money).Value = (object)wMS_ProductSuppliment.Price2 ?? DBNull.Value;
                cmd.Parameters.Add("@Price3", SqlDbType.Money).Value = (object)wMS_ProductSuppliment.Price3 ?? DBNull.Value;
                cmd.Parameters.Add("@Price4", SqlDbType.Money).Value = (object)wMS_ProductSuppliment.Price4 ?? DBNull.Value;
                cmd.Parameters.Add("@Price5", SqlDbType.Money).Value = (object)wMS_ProductSuppliment.Price5 ?? DBNull.Value;
                cmd.Parameters.Add("@BufferLevel", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.BufferLevel ?? DBNull.Value;
                cmd.Parameters.Add("@ChelanNo", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.ChelanNo ?? DBNull.Value;
                cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = 1;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_ProductSuppliment.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@CycleCountDays", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.CycleCountDays ?? DBNull.Value;
                cmd.Parameters.Add("@LastCountDate", SqlDbType.DateTime).Value = (object)wMS_ProductSuppliment.LastCountDate ?? DBNull.Value;

                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a ProductSupplimentDetails
        /// </summary>
        internal override bool UpdateProductSuppliment(ProductSupplimentDetails wMS_ProductSuppliment)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_ProductSuppliment SET ProductID = @ProductID, ProductDesc=@ProductDesc, CategoryID = @CategoryID, ProductTypeID = @ProductTypeID, ClassID = @ClassID, UOM = @UOM, Height = @Height, Width = @Width, Length = @Length, SUOM1 = @SUOM1, SUOM2 = @SUOM2, SUOM3 = @SUOM3, Factor1 = @Factor1, Factor2 = @Factor2, Factor3 = @Factor3, Width1 = @Width1, Width2 = @Width2, Width3 = @Width3, Height1 = @Height1, Height2=@Height2, Height3 = @Height3, Length1 = @Length1, Length2 =@Length2, Length3 =@Length3, GrossWeight = @GrossWeight, GrossWeight1 = @GrossWeight1, GrossWeight2 = @GrossWeight2, GrossWeight3 = @GrossWeight3, [Price] = @Price, MovementType = @MovementType, Attachment1 = @Attachment1, Attachment2=@Attachment2, CountryOfOrigin = @CountryOfOrigin, Barcode = @Barcode, Tariff = @Tariff, [Price1]=@Price1, [Price2]=@Price2, [Price3]=@Price3, [Price4]=@Price4, [Price5]=@Price5, [BufferLevel] =@BufferLevel, ChelanNo=@ChelanNo, Status = @Status, UpdatedBy=@UpdatedBy, UpdatedDate=@UpdatedDate, CycleCountDays=@CycleCountDays WHERE productSupplimentID = @ProductSupplimentID", cn);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = wMS_ProductSuppliment.ProductSupplimentID;
                cmd.Parameters.Add("@ProductID", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.ProductID ?? DBNull.Value;
                cmd.Parameters.Add("@ProductDesc", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.ProductDesc ?? DBNull.Value;
                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.CategoryID ?? DBNull.Value;
                cmd.Parameters.Add("@ProductTypeID", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.ProductTypeID ?? DBNull.Value;
                cmd.Parameters.Add("@ClassID", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.ClassID ?? DBNull.Value;
                //cmd.Parameters.Add("@ProductImage", SqlDbType.Image).Value = (object)wMS_ProductSuppliment.ProductImage ?? DBNull.Value;
                cmd.Parameters.Add("@UOM", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.UOM ?? DBNull.Value;
                cmd.Parameters.Add("@Height", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Height ?? DBNull.Value;
                cmd.Parameters.Add("@Width", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Width ?? DBNull.Value;
                cmd.Parameters.Add("@Length", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Length ?? DBNull.Value;
                cmd.Parameters.Add("@Height1", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Height1 ?? DBNull.Value;
                cmd.Parameters.Add("@Width1", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Width1 ?? DBNull.Value;
                cmd.Parameters.Add("@Length1", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Length1 ?? DBNull.Value;
                cmd.Parameters.Add("@Height2", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Height2 ?? DBNull.Value;
                cmd.Parameters.Add("@Width2", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Width2 ?? DBNull.Value;
                cmd.Parameters.Add("@Length2", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Length2 ?? DBNull.Value;
                cmd.Parameters.Add("@Height3", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Height3 ?? DBNull.Value;
                cmd.Parameters.Add("@Width3", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Width3 ?? DBNull.Value;
                cmd.Parameters.Add("@Length3", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.Length3 ?? DBNull.Value;
                cmd.Parameters.Add("@SUOM1", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.SUOM1 ?? DBNull.Value;
                cmd.Parameters.Add("@SUOM2", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.SUOM2 ?? DBNull.Value;
                cmd.Parameters.Add("@SUOM3", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.SUOM3 ?? DBNull.Value;
                cmd.Parameters.Add("@Factor1", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.Factor1 ?? DBNull.Value;
                cmd.Parameters.Add("@Factor2", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.Factor2 ?? DBNull.Value;
                cmd.Parameters.Add("@Factor3", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.Factor3 ?? DBNull.Value;
                cmd.Parameters.Add("@GrossWeight", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.GrossWeight ?? DBNull.Value;
                cmd.Parameters.Add("@GrossWeight1", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.GrossWeight1 ?? DBNull.Value;
                cmd.Parameters.Add("@GrossWeight2", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.GrossWeight2 ?? DBNull.Value;
                cmd.Parameters.Add("@GrossWeight3", SqlDbType.Decimal).Value = (object)wMS_ProductSuppliment.GrossWeight3 ?? DBNull.Value;
                cmd.Parameters.Add("@Price", SqlDbType.Money).Value = (object)wMS_ProductSuppliment.Price ?? DBNull.Value;
                cmd.Parameters.Add("@MovementType", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.MovementType ?? DBNull.Value;
                cmd.Parameters.Add("@Attachment1", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.Attachment1 ?? DBNull.Value;
                cmd.Parameters.Add("@Attachment2", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.Attachment2 ?? DBNull.Value;
                cmd.Parameters.Add("@CountryOfOrigin", SqlDbType.Char).Value = (object)wMS_ProductSuppliment.CountryOfOrigin ?? DBNull.Value;
                cmd.Parameters.Add("@Barcode", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.Barcode ?? DBNull.Value;
                cmd.Parameters.Add("@Tariff", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.Tariff ?? DBNull.Value;
                cmd.Parameters.Add("@Price1", SqlDbType.Money).Value = (object)wMS_ProductSuppliment.Price1 ?? DBNull.Value;
                cmd.Parameters.Add("@Price2", SqlDbType.Money).Value = (object)wMS_ProductSuppliment.Price2 ?? DBNull.Value;
                cmd.Parameters.Add("@Price3", SqlDbType.Money).Value = (object)wMS_ProductSuppliment.Price3 ?? DBNull.Value;
                cmd.Parameters.Add("@Price4", SqlDbType.Money).Value = (object)wMS_ProductSuppliment.Price4 ?? DBNull.Value;
                cmd.Parameters.Add("@Price5", SqlDbType.Money).Value = (object)wMS_ProductSuppliment.Price5 ?? DBNull.Value;
                cmd.Parameters.Add("@ChelanNo", SqlDbType.VarChar).Value = (object)wMS_ProductSuppliment.ChelanNo ?? DBNull.Value;
                cmd.Parameters.Add("@BufferLevel", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.BufferLevel ?? DBNull.Value;
                cmd.Parameters.Add("@Status", SqlDbType.Bit).Value = (object)wMS_ProductSuppliment.Status ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_ProductSuppliment.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@CycleCountDays", SqlDbType.Int).Value = (object)wMS_ProductSuppliment.CycleCountDays ?? DBNull.Value;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a ProductSuppliment
        /// </summary>
        internal override bool DeleteProductSuppliment(Int64 productSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_ProductSuppliment WHERE productSupplimentID = @ProductSupplimentID", cn);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_producttransaction
        // ************************************************************
        //  Methods that deal with ProductTransaction
        // ************************************************************


        /// <summary>
        /// Returns a collection with all ProductTransactionDetails
        /// </summary>
        internal override ProductTransactionDetails.ListProductTransactionDetails GetProductTransactions(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductTransaction.TransactionID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_ProductTransaction WITH(NOLOCK)) AS AllProductTransaction WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetProductTransactionCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductTransaction
        /// </summary>
        internal override int GetProductTransactionsCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_ProductTransaction WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all ProductTransactionDetails by LMID
        /// </summary>
        internal override ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionsLMID(string lmid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductTransaction.TransactionID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductTransaction WITH(NOLOCK) where lmid = @LMID)"
                    + " AS AllProductTransaction WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = lmid;

                cn.Open();
                return this.GetProductTransactionCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductTransactionDetails by LMID
        /// </summary>
        internal override int GetProductTransactionsLMIDCount(string lmid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductTransaction WITH(NOLOCK) where lmid = @lmid"), cn);
                cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = lmid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all ProductTransactionDetails by FromLocation
        /// </summary>
        internal override ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionsFromLocation(Int64 fromlocation, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductTransaction.TransactionID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductTransaction WITH(NOLOCK) where fromlocation = @FromLocation)"
                    + " AS AllProductTransaction WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@FromLocation", SqlDbType.BigInt).Value = fromlocation;

                cn.Open();
                return this.GetProductTransactionCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductTransactionDetails by FromLocation
        /// </summary>
        internal override int GetProductTransactionsFromLocationCount(Int64 fromlocation)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductTransaction WITH(NOLOCK) where fromlocation = @fromlocation"), cn);
                cmd.Parameters.Add("@FromLocation", SqlDbType.BigInt).Value = fromlocation;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all ProductTransactionDetails by ToLocation
        /// </summary>
        internal override ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionsToLocation(Int64 tolocation, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductTransaction.TransactionID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductTransaction WITH(NOLOCK) where tolocation = @ToLocation)"
                    + " AS AllProductTransaction WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ToLocation", SqlDbType.BigInt).Value = tolocation;

                cn.Open();
                return this.GetProductTransactionCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductTransactionDetails by ToLocation
        /// </summary>
        internal override int GetProductTransactionsToLocationCount(Int64 tolocation)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductTransaction WITH(NOLOCK) where tolocation = @tolocation"), cn);
                cmd.Parameters.Add("@ToLocation", SqlDbType.BigInt).Value = tolocation;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all ProductTransactionDetails by OrderHeaderID
        /// </summary>
        internal override ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionsOrderHeaderID(Int64 orderheaderid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductTransaction.TransactionID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductTransaction WITH(NOLOCK) where orderheaderid = @OrderHeaderID)"
                    + " AS AllProductTransaction WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderheaderid;

                cn.Open();
                return this.GetProductTransactionCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductTransactionDetails by OrderHeaderID
        /// </summary>
        internal override int GetProductTransactionsOrderHeaderIDCount(Int64 orderheaderid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductTransaction WITH(NOLOCK) where orderheaderid = @orderheaderid"), cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderheaderid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all ProductTransactionDetails by TransTypeID
        /// </summary>
        internal override ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionsTransTypeID(int transtypeid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductTransaction.TransactionID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductTransaction WITH(NOLOCK) where transtypeid = @TransTypeID)"
                    + " AS AllProductTransaction WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = transtypeid;

                cn.Open();
                return this.GetProductTransactionCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductTransactionDetails by TransTypeID
        /// </summary>
        internal override int GetProductTransactionsTransTypeIDCount(int transtypeid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductTransaction WITH(NOLOCK) where transtypeid = @transtypeid"), cn);
                cmd.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = transtypeid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all ProductTransactionDetails by UpdatedBy
        /// </summary>
        internal override ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionsUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductTransaction.TransactionID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductTransaction WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllProductTransaction WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetProductTransactionCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductTransactionDetails by UpdatedBy
        /// </summary>
        internal override int GetProductTransactionsUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductTransaction WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all ProductTransactionDetails by WarehouseSupplimentID
        /// </summary>
        internal override ProductTransactionDetails.ListProductTransactionDetails GetProductTransactionsWarehouseSupplimentID(Int64 warehousesupplimentid, Int64? orderHeaderID, int? transID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string whrTrans = "";
                if (transID.HasValue)
                    whrTrans = " AND TransTypeID=@TransTypeID ";

                string whrorderHeaderID = "";
                if (orderHeaderID.HasValue)
                    whrorderHeaderID = " AND OrderHeaderID=@OrderHeaderID ";

                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductTransaction.TransactionID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductTransaction WITH(NOLOCK) where warehousesupplimentid = @WarehouseSupplimentID " + whrTrans + whrorderHeaderID + " )"
                    + " AS AllProductTransaction WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehousesupplimentid;
                if (transID.HasValue)
                    cmd.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = transID;
                if (orderHeaderID.HasValue)
                    cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;


                cn.Open();
                return this.GetProductTransactionCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductTransactionDetails by WarehouseSupplimentID
        /// </summary>
        internal override int GetProductTransactionsWarehouseSupplimentIDCount(Int64 warehousesupplimentid, Int64? orderHeaderID, int? transID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string whrTrans = "";
                if (transID.HasValue)
                    whrTrans = " AND TransTypeID=@TransTypeID ";

                string whrorderHeaderID = "";
                if (orderHeaderID.HasValue)
                    whrorderHeaderID = " AND OrderHeaderID=@OrderHeaderID ";

                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductTransaction WITH(NOLOCK) where warehousesupplimentid = @warehousesupplimentid  " + whrTrans + whrorderHeaderID), cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehousesupplimentid;

                if (transID.HasValue)
                    cmd.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = transID;
                if (orderHeaderID.HasValue)
                    cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;


                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all ProductTransactionDetails filtered by id
        /// </summary>
        internal override ProductTransactionDetails GetProductTransactionByID(Int64 transactionID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_ProductTransaction WITH(NOLOCK) WHERE transactionID = @TransactionID", cn);
                cmd.Parameters.Add("@TransactionID", SqlDbType.BigInt).Value = transactionID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetProductTransactionFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a ProductTransactionDetails
        /// </summary>
        internal override int InsertProductTransaction(ProductTransactionDetails wMS_ProductTransaction)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_ProductTransaction (LMID, Quantity, TransactionDate, FromLocation, ToLocation, TransTypeID, OrderHeaderID, WarehouseSupplimentID, UpdatedBy, UpdatedDate, TransactionNo) VALUES (@LMID, @Quantity, @TransactionDate, @FromLocation, @ToLocation, @TransTypeID, @OrderHeaderID, @WarehouseSupplimentID, @UpdatedBy, @UpdatedDate, @TransactionNo);SELECT SCOPE_IDENTITY()", cn);
                //cmd.Parameters.Add("@TransactionID", SqlDbType.BigInt).Value = wMS_ProductTransaction.TransactionID;
                cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = (object)wMS_ProductTransaction.LMID ?? DBNull.Value;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = (object)wMS_ProductTransaction.Quantity ?? DBNull.Value;
                cmd.Parameters.Add("@TransactionDate", SqlDbType.SmallDateTime).Value = (object)wMS_ProductTransaction.TransactionDate ?? DBNull.Value;
                cmd.Parameters.Add("@FromLocation", SqlDbType.BigInt).Value = (object)wMS_ProductTransaction.FromLocation ?? DBNull.Value;
                cmd.Parameters.Add("@ToLocation", SqlDbType.BigInt).Value = (object)wMS_ProductTransaction.ToLocation ?? DBNull.Value;
                cmd.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = (object)wMS_ProductTransaction.TransTypeID ?? DBNull.Value;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)wMS_ProductTransaction.OrderHeaderID ?? DBNull.Value;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = (object)wMS_ProductTransaction.WarehouseSupplimentID ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_ProductTransaction.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_ProductTransaction.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@TransactionNo", SqlDbType.Decimal).Value = (object)wMS_ProductTransaction.TransactionNo ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a ProductTransactionDetails
        /// </summary>
        internal override bool UpdateProductTransaction(ProductTransactionDetails wMS_ProductTransaction)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_ProductTransaction SET LMID = @LMID, Quantity = @Quantity, TransactionDate = @TransactionDate, FromLocation = @FromLocation, ToLocation = @ToLocation, TransTypeID = @TransTypeID, OrderHeaderID = @OrderHeaderID, WarehouseSupplimentID = @WarehouseSupplimentID, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, TransactionNo=@TransactionNo WHERE transactionID = @TransactionID", cn);
                cmd.Parameters.Add("@TransactionID", SqlDbType.BigInt).Value = wMS_ProductTransaction.TransactionID;
                cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = (object)wMS_ProductTransaction.LMID ?? DBNull.Value;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = (object)wMS_ProductTransaction.Quantity ?? DBNull.Value;
                cmd.Parameters.Add("@TransactionDate", SqlDbType.SmallDateTime).Value = (object)wMS_ProductTransaction.TransactionDate ?? DBNull.Value;
                cmd.Parameters.Add("@FromLocation", SqlDbType.BigInt).Value = (object)wMS_ProductTransaction.FromLocation ?? DBNull.Value;
                cmd.Parameters.Add("@ToLocation", SqlDbType.BigInt).Value = (object)wMS_ProductTransaction.ToLocation ?? DBNull.Value;
                cmd.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = (object)wMS_ProductTransaction.TransTypeID ?? DBNull.Value;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)wMS_ProductTransaction.OrderHeaderID ?? DBNull.Value;
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = (object)wMS_ProductTransaction.WarehouseSupplimentID ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_ProductTransaction.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_ProductTransaction.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@TransactionNo", SqlDbType.Decimal).Value = (object)wMS_ProductTransaction.TransactionNo ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a ProductTransaction
        /// </summary>
        internal override bool DeleteProductTransaction(Int64 transactionID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_ProductTransaction WHERE transactionID = @TransactionID", cn);
                cmd.Parameters.Add("@TransactionID", SqlDbType.BigInt).Value = transactionID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_producttype
        // ************************************************************
        //  Methods that deal with ProductType
        // ************************************************************


        /// <summary>
        /// Returns a collection with all ProductTypeDetails
        /// </summary>
        internal override ProductTypeDetails.ListProductTypeDetails GetProductTypes(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductType.ProductTypeId ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_ProductType WITH(NOLOCK)) AS AllProductType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetProductTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductType
        /// </summary>
        internal override int GetProductTypesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_ProductType WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all ProductTypeDetails by ProductTypeId
        /// </summary>
        internal override ProductTypeDetails.ListProductTypeDetails GetProductTypesProductTypeId(int producttypeid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductType.ProductTypeId ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductType WITH(NOLOCK) where producttypeid = @ProductTypeId)"
                    + " AS AllProductType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductTypeId", SqlDbType.Int).Value = producttypeid;

                cn.Open();
                return this.GetProductTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductTypeDetails by ProductTypeId
        /// </summary>
        internal override int GetProductTypesProductTypeIdCount(int producttypeid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductType WITH(NOLOCK) where producttypeid = @producttypeid"), cn);
                cmd.Parameters.Add("@ProductTypeId", SqlDbType.Int).Value = producttypeid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all ProductTypeDetails by UpdatedBy
        /// </summary>
        internal override ProductTypeDetails.ListProductTypeDetails GetProductTypesUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductType.ProductTypeId ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_ProductType WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllProductType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetProductTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of ProductTypeDetails by UpdatedBy
        /// </summary>
        internal override int GetProductTypesUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ProductType WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all ProductTypeDetails filtered by id
        /// </summary>
        internal override ProductTypeDetails GetProductTypeByID(int productTypeId)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_ProductType WITH(NOLOCK) WHERE productTypeId = @ProductTypeId", cn);
                cmd.Parameters.Add("@ProductTypeId", SqlDbType.Int).Value = productTypeId;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetProductTypeFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a ProductTypeDetails
        /// </summary>
        internal override int InsertProductType(ProductTypeDetails wMS_ProductType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_ProductType (ProductType, UpdatedBy, UpdatedDate, Description) VALUES (@ProductType, @UpdatedBy, @UpdatedDate, @Description);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@ProductType", SqlDbType.VarChar).Value = (object)wMS_ProductType.ProductTypeProperty ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_ProductType.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_ProductType.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_ProductType.Description ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a ProductTypeDetails
        /// </summary>
        internal override bool UpdateProductType(ProductTypeDetails wMS_ProductType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_ProductType SET ProductType = @ProductType, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, Description = @Description WHERE productTypeId = @ProductTypeId", cn);
                cmd.Parameters.Add("@ProductTypeId", SqlDbType.Int).Value = wMS_ProductType.ProductTypeId;
                cmd.Parameters.Add("@ProductType", SqlDbType.VarChar).Value = (object)wMS_ProductType.ProductTypeProperty ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_ProductType.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_ProductType.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_ProductType.Description ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a ProductType
        /// </summary>
        internal override bool DeleteProductType(int productTypeId)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_ProductType WHERE productTypeId = @ProductTypeId", cn);
                cmd.Parameters.Add("@ProductTypeId", SqlDbType.Int).Value = productTypeId;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_roles
        // ************************************************************
        //  Methods that deal with Role
        // ************************************************************


        /// <summary>
        /// Returns a collection with all RoleDetails
        /// </summary>
        internal override RoleDetails.ListRoleDetails GetRoles(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Roles.RoleID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_Roles WITH(NOLOCK)) AS AllRole WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetRoleCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of Role
        /// </summary>
        internal override int GetRolesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_Roles WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all RoleDetails by UpdatedBy
        /// </summary>
        internal override RoleDetails.ListRoleDetails GetRolesUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Roles.RoleID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Roles WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllRole WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetRoleCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of RoleDetails by UpdatedBy
        /// </summary>
        internal override int GetRolesUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Roles WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all RoleDetails filtered by id
        /// </summary>
        internal override RoleDetails GetRoleByID(int roleID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_Roles WITH(NOLOCK) WHERE roleID = @RoleID", cn);
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetRoleFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a RoleDetails
        /// </summary>
        internal override int InsertRole(RoleDetails wMS_Role)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_Roles (Name, Description, UpdatedBy, UpdatedDate) VALUES (@Name, @Description, @UpdatedBy, @UpdatedDate);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = (object)wMS_Role.Name ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_Role.Description ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_Role.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_Role.UpdatedDate ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a RoleDetails
        /// </summary>
        internal override bool UpdateRole(RoleDetails wMS_Role)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_Roles SET Name = @Name, Description = @Description, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE roleID = @RoleID", cn);
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = wMS_Role.RoleID;
                cmd.Parameters.Add("@Name", SqlDbType.VarChar).Value = (object)wMS_Role.Name ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_Role.Description ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_Role.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_Role.UpdatedDate ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a Role
        /// </summary>
        internal override bool DeleteRole(int roleID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_Roles WHERE roleID = @RoleID", cn);
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_stocklevel
        // ************************************************************
        //  Methods that deal with StockLevel
        // ************************************************************


        /// <summary>
        /// Returns a collection with all StockLevelDetails
        /// </summary>
        internal override StockLevelDetails.ListStockLevelDetails GetStockLevels(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockLevel.ProductID, WMS_StockLevel.WarehouseID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_StockLevel WITH(NOLOCK)) AS AllStockLevel WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetStockLevelCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of StockLevel
        /// </summary>
        internal override int GetStockLevelsCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_StockLevel WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all StockLevelDetails by AlertTypeID
        /// </summary>
        internal override StockLevelDetails.ListStockLevelDetails GetStockLevelsAlertTypeID(int alerttypeid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockLevel.ProductID, WMS_StockLevel.WarehouseID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StockLevel WITH(NOLOCK) where alerttypeid = @AlertTypeID)"
                    + " AS AllStockLevel WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@AlertTypeID", SqlDbType.Int).Value = alerttypeid;

                cn.Open();
                return this.GetStockLevelCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of StockLevelDetails by AlertTypeID
        /// </summary>
        internal override int GetStockLevelsAlertTypeIDCount(int alerttypeid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StockLevel WITH(NOLOCK) where alerttypeid = @alerttypeid"), cn);
                cmd.Parameters.Add("@AlertTypeID", SqlDbType.Int).Value = alerttypeid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all StockLevelDetails by UserID
        /// </summary>
        internal override StockLevelDetails.ListStockLevelDetails GetStockLevelsUpdatedBy(int userID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockLevel.ProductID, WMS_StockLevel.WarehouseID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StockLevel WITH(NOLOCK) where UpdatedBy = @UpdatedBy)"
                    + " AS AllStockLevel WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = userID;

                cn.Open();
                return this.GetStockLevelCollectionFromReader(ExecuteReader(cmd));
            }
        }


        /// <summary>
        /// Returns the total number of StockLevelDetails by UserID
        /// </summary>
        internal override int GetStockLevelsUpdatedByCount(int userID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StockLevel WITH(NOLOCK) where UpdatedBy = @UpdatedBy"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = userID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all StockLevelDetails by WarehouseID
        /// </summary>
        internal override StockLevelDetails.ListStockLevelDetails GetStockLevelsWarehouseID(Int64 warehouseid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockLevel.ProductID, WMS_StockLevel.WarehouseID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StockLevel WITH(NOLOCK) where warehouseid = @WarehouseID)"
                    + " AS AllStockLevel WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseid;

                cn.Open();
                return this.GetStockLevelCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of StockLevelDetails by WarehouseID
        /// </summary>
        internal override int GetStockLevelsWarehouseIDCount(Int64 warehouseid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StockLevel WITH(NOLOCK) where warehouseid = @warehouseid"), cn);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all StockLevelDetails by ProductID
        /// </summary>
        internal override StockLevelDetails.ListStockLevelDetails GetStockLevelsProductID(Int64 productid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockLevel.ProductID, WMS_StockLevel.WarehouseID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StockLevel WITH(NOLOCK) where productid = @ProductID)"
                    + " AS AllStockLevel WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productid;

                cn.Open();
                return this.GetStockLevelCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of StockLevelDetails by ProductID
        /// </summary>
        internal override int GetStockLevelsProductIDCount(Int64 productid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StockLevel WITH(NOLOCK) where productid = @productid"), cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all StockLevelDetails filtered by id
        /// </summary>
        internal override StockLevelDetails GetStockLevelByID(Int64 productID, Int64 warehouseID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_StockLevel WITH(NOLOCK) WHERE productID = @ProductID AND warehouseID = @WarehouseID", cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productID;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetStockLevelFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        internal override StockLevelDetails.ListStockLevelDetails GetStockLevelByWarehouse(long warehouseID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetStockLevelByWarehouse", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseID;
                cn.Open();
                return this.GetStockLevelCollectionFromReader(ExecuteReader(cmd));
                //                SqlCommand cmd = new SqlCommand(@"
                //                            SELECT     WMS_StockLevel.ProductID, WMS_StockLevel.WarehouseID, WMS_StockLevel.QtyLevel, WMS_StockLevel.UpdatedDate, vw_Product_Inventory.Qty AS AlertTypeID, 
                //                                                  vw_Product_Inventory.Reserved AS UpdatedBy
                //                            FROM         vw_Product_Inventory INNER JOIN
                //                                                  WMS_StockLevel ON vw_Product_Inventory.WarehouseSupplimentID = WMS_StockLevel.WarehouseID AND 
                //                                                  vw_Product_Inventory.ProductSupplimentID = WMS_StockLevel.ProductID 
                //                            WHERE   vw_Product_Inventory.Qty <= WMS_StockLevel.QtyLevel AND   (WMS_StockLevel.WarehouseID = @WarehouseID)", cn);

                //                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseID;

                //                cn.Open();

            }
        }

        /// <summary>
        /// Insert a StockLevelDetails
        /// </summary>
        internal override int InsertStockLevel(StockLevelDetails wMS_StockLevel)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_StockLevel (ProductID, WarehouseID, QtyLevel, AlertTypeID, UpdatedBy, UpdatedDate) VALUES (@ProductID, @WarehouseID, @QtyLevel, @AlertTypeID, @UpdatedBy, @UpdatedDate)", cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = wMS_StockLevel.ProductID;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = wMS_StockLevel.WarehouseID;
                cmd.Parameters.Add("@QtyLevel", SqlDbType.Int).Value = wMS_StockLevel.QtyLevel;
                cmd.Parameters.Add("@AlertTypeID", SqlDbType.Int).Value = (object)wMS_StockLevel.AlertTypeID ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_StockLevel.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_StockLevel.UpdatedDate ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        /// Update a StockLevelDetails
        /// </summary>
        internal override bool UpdateStockLevel(StockLevelDetails wMS_StockLevel)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_StockLevel SET ProductID = @ProductID, WarehouseID = @WarehouseID, QtyLevel = @QtyLevel, AlertTypeID = @AlertTypeID,  UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE productID = @ProductID AND warehouseID = @WarehouseID", cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = wMS_StockLevel.ProductID;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = wMS_StockLevel.WarehouseID;
                cmd.Parameters.Add("@QtyLevel", SqlDbType.Int).Value = wMS_StockLevel.QtyLevel;
                cmd.Parameters.Add("@AlertTypeID", SqlDbType.Int).Value = (object)wMS_StockLevel.AlertTypeID ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_StockLevel.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_StockLevel.UpdatedDate ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a StockLevel
        /// </summary>
        internal override bool DeleteStockLevel(Int64 productID, Int64 warehouseID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_StockLevel WHERE productID = @ProductID AND warehouseID = @WarehouseID", cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productID;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_stocktype
        // ************************************************************
        //  Methods that deal with StockType
        // ************************************************************


        /// <summary>
        /// Returns a collection with all StockTypeDetails
        /// </summary>
        internal override StockTypeDetails.ListStockTypeDetails GetStockTypes(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockType.StockTypeId ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_StockType WITH(NOLOCK)) AS AllStockType WHERE ([ParentID] IS NULL) AND (RowNum BETWEEN @Start AND @End) ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetStockTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns a collection with all StockTypeDetails Where parent Is Not null
        /// </summary>
        internal override StockTypeDetails.ListStockTypeDetails GetStockTypesParentNotNull(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockType.StockTypeId ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_StockType WITH(NOLOCK)) AS AllStockType WHERE ([ParentID] IS NOT NULL) AND (RowNum BETWEEN @Start AND @End) ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetStockTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }



        /// <summary>
        /// Returns the total number of StockType
        /// </summary>
        internal override int GetStockTypesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_StockType WITH(NOLOCK) WHERE ([ParentID] IS NULL)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        /// Returns the total number of StockType
        /// </summary>
        internal override int GetStockTypesParentNotNullCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_StockType WITH(NOLOCK) WHERE ([ParentID] IS NOT NULL)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all StockTypeDetails by ParentID
        /// </summary>
        internal override StockTypeDetails.ListStockTypeDetails GetStockTypesParentID(int parentid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockType.StockTypeId ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StockType WITH(NOLOCK) where parentid = @ParentID)"
                    + " AS AllStockType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ParentID", SqlDbType.Int).Value = parentid;

                cn.Open();
                return this.GetStockTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of StockTypeDetails by ParentID
        /// </summary>
        internal override int GetStockTypesParentIDCount(int parentid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StockType WITH(NOLOCK) where parentid = @parentid"), cn);
                cmd.Parameters.Add("@ParentID", SqlDbType.Int).Value = parentid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all StockTypeDetails by UpdatedBy
        /// </summary>
        internal override StockTypeDetails.ListStockTypeDetails GetStockTypesUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockType.StockTypeId ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StockType WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllStockType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetStockTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of StockTypeDetails by UpdatedBy
        /// </summary>
        internal override int GetStockTypesUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StockType WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all StockTypeDetails filtered by id
        /// </summary>
        internal override StockTypeDetails GetStockTypeByID(int stockTypeId)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_StockType WITH(NOLOCK) WHERE stockTypeId = @StockTypeId", cn);
                cmd.Parameters.Add("@StockTypeId", SqlDbType.Int).Value = stockTypeId;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetStockTypeFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a StockTypeDetails
        /// </summary>
        internal override int InsertStockType(StockTypeDetails wMS_StockType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_StockType (StockType, ParentID, UpdatedBy, UpdatedDate, Description, IsAllowPicking ) VALUES (@StockType, @ParentID, @UpdatedBy, @UpdatedDate, @Description, @IsAllowPicking );SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@StockType", SqlDbType.VarChar).Value = (object)wMS_StockType.StockTypeProperty ?? DBNull.Value;
                cmd.Parameters.Add("@ParentID", SqlDbType.Int).Value = (object)wMS_StockType.ParentID ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_StockType.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_StockType.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_StockType.Description ?? DBNull.Value;
                cmd.Parameters.Add("@IsAllowPicking", SqlDbType.Bit).Value = wMS_StockType.IsAllowPicking;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a StockTypeDetails
        /// </summary>
        internal override bool UpdateStockType(StockTypeDetails wMS_StockType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_StockType SET StockType = @StockType, ParentID = @ParentID, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, Description=@Description, IsAllowPicking=@IsAllowPicking  WHERE stockTypeId = @StockTypeId", cn);
                cmd.Parameters.Add("@StockTypeId", SqlDbType.Int).Value = wMS_StockType.StockTypeId;
                cmd.Parameters.Add("@StockType", SqlDbType.VarChar).Value = (object)wMS_StockType.StockTypeProperty ?? DBNull.Value;
                cmd.Parameters.Add("@ParentID", SqlDbType.Int).Value = (object)wMS_StockType.ParentID ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_StockType.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_StockType.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_StockType.Description ?? DBNull.Value;
                cmd.Parameters.Add("@IsAllowPicking", SqlDbType.Bit).Value = wMS_StockType.IsAllowPicking;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a StockType
        /// </summary>
        internal override bool DeleteStockType(int stockTypeId)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_StockType WHERE stockTypeId = @StockTypeId", cn);
                cmd.Parameters.Add("@StockTypeId", SqlDbType.Int).Value = stockTypeId;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_storagetype
        // ************************************************************
        //  Methods that deal with StorageType
        // ************************************************************


        /// <summary>
        /// Returns a collection with all StorageTypeDetails
        /// </summary>
        internal override StorageTypeDetails.ListStorageTypeDetails GetStorageTypes(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StorageType.StorageTypeID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_StorageType WITH(NOLOCK)) AS AllStorageType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetStorageTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of StorageType
        /// </summary>
        internal override int GetStorageTypesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_StorageType WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all StorageTypeDetails by UpdatedBy
        /// </summary>
        internal override StorageTypeDetails.ListStorageTypeDetails GetStorageTypesUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StorageType.StorageTypeID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StorageType WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllStorageType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetStorageTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of StorageTypeDetails by UpdatedBy
        /// </summary>
        internal override int GetStorageTypesUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StorageType WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all StorageTypeDetails filtered by id
        /// </summary>
        internal override StorageTypeDetails GetStorageTypeByID(int storageTypeID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_StorageType WITH(NOLOCK) WHERE storageTypeID = @StorageTypeID", cn);
                cmd.Parameters.Add("@StorageTypeID", SqlDbType.Int).Value = storageTypeID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetStorageTypeFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a StorageTypeDetails
        /// </summary>
        internal override int InsertStorageType(StorageTypeDetails wMS_StorageType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_StorageType (StorageType, UpdatedBy, UpdatedDate) VALUES (@StorageType, @UpdatedBy, @UpdatedDate);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@StorageType", SqlDbType.VarChar).Value = (object)wMS_StorageType.StorageTypeProperty ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_StorageType.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_StorageType.UpdatedDate ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a StorageTypeDetails
        /// </summary>
        internal override bool UpdateStorageType(StorageTypeDetails wMS_StorageType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_StorageType SET StorageType = @StorageType, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE storageTypeID = @StorageTypeID", cn);
                cmd.Parameters.Add("@StorageTypeID", SqlDbType.Int).Value = wMS_StorageType.StorageTypeID;
                cmd.Parameters.Add("@StorageType", SqlDbType.VarChar).Value = (object)wMS_StorageType.StorageTypeProperty ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_StorageType.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_StorageType.UpdatedDate ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a StorageType
        /// </summary>
        internal override bool DeleteStorageType(int storageTypeID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_StorageType WHERE storageTypeID = @StorageTypeID", cn);
                cmd.Parameters.Add("@StorageTypeID", SqlDbType.Int).Value = storageTypeID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_transactiontype
        // ************************************************************
        //  Methods that deal with TransactionType
        // ************************************************************


        /// <summary>
        /// Returns a collection with all TransactionTypeDetails
        /// </summary>
        internal override TransactionTypeDetails.ListTransactionTypeDetails GetTransactionTypes(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_TransactionType.TransID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_TransactionType WITH(NOLOCK)) AS AllTransactionType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetTransactionTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of TransactionType
        /// </summary>
        internal override int GetTransactionTypesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_TransactionType WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all TransactionTypeDetails by UpdatedBy
        /// </summary>
        internal override TransactionTypeDetails.ListTransactionTypeDetails GetTransactionTypesUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_TransactionType.TransID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_TransactionType WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllTransactionType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetTransactionTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of TransactionTypeDetails by UpdatedBy
        /// </summary>
        internal override int GetTransactionTypesUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_TransactionType WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all TransactionTypeDetails filtered by id
        /// </summary>
        internal override TransactionTypeDetails GetTransactionTypeByID(int transID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_TransactionType WITH(NOLOCK) WHERE transID = @TransID", cn);
                cmd.Parameters.Add("@TransID", SqlDbType.Int).Value = transID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetTransactionTypeFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a TransactionTypeDetails
        /// </summary>
        internal override int InsertTransactionType(TransactionTypeDetails wMS_TransactionType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_TransactionType (transID, TransactionName, Description, UpdatedBy, UpdatedDate) VALUES (@TransID, @TransactionName, @Description, @UpdatedBy, @UpdatedDate);", cn);
                cmd.Parameters.Add("@TransID", SqlDbType.Int).Value = wMS_TransactionType.TransID;
                cmd.Parameters.Add("@TransactionName", SqlDbType.VarChar).Value = (object)wMS_TransactionType.TransactionName ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_TransactionType.Description ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_TransactionType.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_TransactionType.UpdatedDate ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        /// Update a TransactionTypeDetails
        /// </summary>
        internal override bool UpdateTransactionType(TransactionTypeDetails wMS_TransactionType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_TransactionType SET TransactionName = @TransactionName, Description = @Description, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE transID = @TransID", cn);
                cmd.Parameters.Add("@TransID", SqlDbType.Int).Value = wMS_TransactionType.TransID;
                cmd.Parameters.Add("@TransactionName", SqlDbType.VarChar).Value = (object)wMS_TransactionType.TransactionName ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_TransactionType.Description ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_TransactionType.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_TransactionType.UpdatedDate ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a TransactionType
        /// </summary>
        internal override bool DeleteTransactionType(int transID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_TransactionType WHERE transID = @TransID", cn);
                cmd.Parameters.Add("@TransID", SqlDbType.Int).Value = transID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_unitofmeasure
        // ************************************************************
        //  Methods that deal with UnitOfMeasure
        // ************************************************************


        /// <summary>
        /// Returns a collection with all UnitOfMeasureDetails
        /// </summary>
        internal override UnitOfMeasureDetails.ListUnitOfMeasureDetails GetUnitOfMeasures(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_UnitOfMeasure.UOMID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_UnitOfMeasure WITH(NOLOCK)) AS AllUnitOfMeasure WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetUnitOfMeasureCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of UnitOfMeasure
        /// </summary>
        internal override int GetUnitOfMeasuresCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_UnitOfMeasure WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all UnitOfMeasureDetails by UpdatedBy
        /// </summary>
        internal override UnitOfMeasureDetails.ListUnitOfMeasureDetails GetUnitOfMeasuresUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_UnitOfMeasure.UOMID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_UnitOfMeasure WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllUnitOfMeasure WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetUnitOfMeasureCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of UnitOfMeasureDetails by UpdatedBy
        /// </summary>
        internal override int GetUnitOfMeasuresUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_UnitOfMeasure WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all UnitOfMeasureDetails filtered by id
        /// </summary>
        /// 
        // added by raymond chiu on 2010-04-29
        internal override string GetSAPUOMByID(int uOMID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string strSQL = "SELECT UOM FROM SysInterfaceDB_mySAP.dbo.mySAP_Control_UOM where UOM_SupplimentID=@UOMID";
                SqlCommand cmd = new SqlCommand(strSQL, cn);
                cmd.Parameters.Add("@UOMID", SqlDbType.Int).Value = uOMID;
                cn.Open();
                object result = this.ExecuteScalar(cmd);
                string ret;
                if (result == null || result == DBNull.Value)
                    ret = "";
                else
                    ret = result.ToString();
                return ret;
            }
        }

        internal override UnitOfMeasureDetails GetUnitOfMeasureByID(int uOMID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_UnitOfMeasure WITH(NOLOCK) WHERE uOMID = @UOMID", cn);
                cmd.Parameters.Add("@UOMID", SqlDbType.Int).Value = uOMID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetUnitOfMeasureFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a UnitOfMeasureDetails
        /// </summary>
        internal override int InsertUnitOfMeasure(UnitOfMeasureDetails wMS_UnitOfMeasure)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_UnitOfMeasure (UOM, UpdatedBy, UpdatedDate, Description) VALUES (@UOM, @UpdatedBy, @UpdatedDate, @Description);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@UOM", SqlDbType.VarChar).Value = (object)wMS_UnitOfMeasure.UOM ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_UnitOfMeasure.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_UnitOfMeasure.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.Text).Value = (object)wMS_UnitOfMeasure.Description ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a UnitOfMeasureDetails
        /// </summary>
        internal override bool UpdateUnitOfMeasure(UnitOfMeasureDetails wMS_UnitOfMeasure)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_UnitOfMeasure SET UOM = @UOM, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, Description=@Description WHERE uOMID = @UOMID", cn);
                cmd.Parameters.Add("@UOMID", SqlDbType.Int).Value = wMS_UnitOfMeasure.UOMID;
                cmd.Parameters.Add("@UOM", SqlDbType.VarChar).Value = (object)wMS_UnitOfMeasure.UOM ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_UnitOfMeasure.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_UnitOfMeasure.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.Text).Value = (object)wMS_UnitOfMeasure.Description ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a UnitOfMeasure
        /// </summary>
        internal override bool DeleteUnitOfMeasure(int uOMID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_UnitOfMeasure WHERE uOMID = @UOMID", cn);
                cmd.Parameters.Add("@UOMID", SqlDbType.Int).Value = uOMID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_users
        // ************************************************************
        //  Methods that deal with User
        // ************************************************************


        /// <summary>
        /// Returns a collection with all UserDetails
        /// </summary>
        internal override UserDetails.ListUserDetails GetUsers(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Users.UserID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_Users WITH(NOLOCK)) AS AllUser WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetUserCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of User
        /// </summary>
        internal override int GetUsersCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_Users WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all UserDetails by UpdatedBy
        /// </summary>
        internal override UserDetails.ListUserDetails GetUsersUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Users.UserID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Users WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllUser WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetUserCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of UserDetails by UpdatedBy
        /// </summary>
        internal override int GetUsersUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Users WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all UserDetails by Status
        /// </summary>
        internal override UserDetails.ListUserDetails GetUsersStatus(string status, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Users.UserID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_Users WITH(NOLOCK) where status = @Status)"
                    + " AS AllUser WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;

                cn.Open();
                return this.GetUserCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of UserDetails by Status
        /// </summary>
        internal override int GetUsersStatusCount(string status)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_Users WITH(NOLOCK) where status = @status"), cn);
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all UserDetails filtered by id
        /// </summary>
        internal override UserDetails GetUserByID(int userID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_Users WITH(NOLOCK) WHERE userID = @UserID", cn);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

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
        /// Insert a UserDetails
        /// </summary>
        internal override int InsertUser(UserDetails wMS_User)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_Users (UserName, FullName, NRIC, Designation, Address, ContactNo, Email, DOB, Status, Password, UpdatedBy, UpdatedDate, DepartmentID, AccessLevelID) VALUES (@UserName, @FullName, @NRIC, @Designation, @Address, @ContactNo, @Email, @DOB, @Status, @Password, @UpdatedBy, @UpdatedDate, @DepartmentID, @AccessLevelID);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@UserName", SqlDbType.VarChar).Value = (object)wMS_User.UserName ?? DBNull.Value;
                cmd.Parameters.Add("@FullName", SqlDbType.VarChar).Value = (object)wMS_User.FullName ?? DBNull.Value;
                cmd.Parameters.Add("@NRIC", SqlDbType.VarChar).Value = (object)wMS_User.NRIC ?? DBNull.Value;
                cmd.Parameters.Add("@Designation", SqlDbType.VarChar).Value = (object)wMS_User.Designation ?? DBNull.Value;
                cmd.Parameters.Add("@Address", SqlDbType.Text).Value = (object)wMS_User.Address ?? DBNull.Value;
                cmd.Parameters.Add("@ContactNo", SqlDbType.VarChar).Value = (object)wMS_User.ContactNo ?? DBNull.Value;
                cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = (object)wMS_User.Email ?? DBNull.Value;
                cmd.Parameters.Add("@DOB", SqlDbType.DateTime).Value = (object)wMS_User.DOB ?? DBNull.Value;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = (object)wMS_User.Status ?? DBNull.Value;
                cmd.Parameters.Add("@Password", SqlDbType.VarChar).Value = (object)wMS_User.Password ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_User.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_User.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@DepartmentID", SqlDbType.VarChar).Value = (object)wMS_User.DepartmentID ?? DBNull.Value;
                cmd.Parameters.Add("@AccessLevelID", SqlDbType.Int).Value = (object)wMS_User.AccessLevelID ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a UserDetails
        /// </summary>
        internal override bool UpdateUser(UserDetails wMS_User)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_Users SET UserName = @UserName, FullName = @FullName, NRIC = @NRIC, Designation = @Designation, Address = @Address, ContactNo = @ContactNo, Email = @Email, DOB = @DOB, Status = @Status, Password = @Password, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, DepartmentID=@DepartmentID, AccessLevelID=@AccessLevelID WHERE userID = @UserID", cn);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = wMS_User.UserID;
                cmd.Parameters.Add("@UserName", SqlDbType.VarChar).Value = (object)wMS_User.UserName ?? DBNull.Value;
                cmd.Parameters.Add("@FullName", SqlDbType.VarChar).Value = (object)wMS_User.FullName ?? DBNull.Value;
                cmd.Parameters.Add("@NRIC", SqlDbType.VarChar).Value = (object)wMS_User.NRIC ?? DBNull.Value;
                cmd.Parameters.Add("@Designation", SqlDbType.VarChar).Value = (object)wMS_User.Designation ?? DBNull.Value;
                cmd.Parameters.Add("@Address", SqlDbType.Text).Value = (object)wMS_User.Address ?? DBNull.Value;
                cmd.Parameters.Add("@ContactNo", SqlDbType.VarChar).Value = (object)wMS_User.ContactNo ?? DBNull.Value;
                cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = (object)wMS_User.Email ?? DBNull.Value;
                cmd.Parameters.Add("@DOB", SqlDbType.DateTime).Value = (object)wMS_User.DOB ?? DBNull.Value;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = (object)wMS_User.Status ?? DBNull.Value;
                cmd.Parameters.Add("@Password", SqlDbType.VarChar).Value = (object)wMS_User.Password ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_User.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_User.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@DepartmentID", SqlDbType.VarChar).Value = (object)wMS_User.DepartmentID ?? DBNull.Value;
                cmd.Parameters.Add("@AccessLevelID", SqlDbType.Int).Value = (object)wMS_User.AccessLevelID ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a User
        /// </summary>
        internal override bool DeleteUser(int userID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_Users WHERE userID = @UserID", cn);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_warehousesuppliment
        // ************************************************************
        //  Methods that deal with WarehouseSuppliment
        // ************************************************************

        /// <summary>
        /// Returns a collection with All WarehouseSupplementDetails
        /// </summary>
        internal override WarehouseSupplimentDetails.ListWarehouseSupplimentDetails GetWarehouseSuppliments(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WarehouseSuppliment.WarehouseSupplID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_WarehouseSuppliment WITH(NOLOCK)) AS AllWarehouseSuppliment "
                + "INNER JOIN inventory.dbo.validwarehouse validwarehouse ON validwarehouse.warehouseid = AllWarehouseSuppliment.WarehouseID "
                + "WHERE RowNum BETWEEN @Start AND @End "
                + "AND validwarehouse.IsActive = 1 "
                + "ORDER BY validwarehouse.description ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetWarehouseSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WarehouseSuppliment
        /// </summary>
        internal override int GetWarehouseSupplimentsCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_WarehouseSuppliment AllWarehouseSuppliment WITH(NOLOCK)"
                    + "INNER JOIN inventory.dbo.validwarehouse validwarehouse ON validwarehouse.warehouseid = AllWarehouseSuppliment.WarehouseID "
                    + "WHERE  validwarehouse.IsActive = 1 "
                    , cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override string GetSAPLocation(Int64 WarehouseSupplimentID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT SAPSLoc FROM SysInterfaceDB_mySAP.dbo.mySAP_Control_StorageLocation WITH(NOLOCK) where WMSLoc=@WarehouseSupplimentID", cn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.Float).Value = WarehouseSupplimentID;
                cn.Open();
                return (string)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with All WarehouseSupplementDetails by UpdatedBy
        /// </summary>
        internal override WarehouseSupplimentDetails.ListWarehouseSupplimentDetails GetWarehouseSupplimentsUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WarehouseSuppliment.WarehouseSupplID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_WarehouseSuppliment WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllWarehouseSuppliment WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetWarehouseSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WarehouseSupplimentDetails by UpdatedBy
        /// </summary>
        internal override int GetWarehouseSupplimentsUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_WarehouseSuppliment WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with All WarehouseSupplementDetails by PersonIncharge
        /// </summary>
        internal override WarehouseSupplimentDetails.ListWarehouseSupplimentDetails GetWarehouseSupplimentsPersonIncharge(int personincharge, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WarehouseSuppliment.WarehouseSupplID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_WarehouseSuppliment WITH(NOLOCK) where personincharge = @PersonIncharge)"
                    + " AS AllWarehouseSuppliment WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@PersonIncharge", SqlDbType.Int).Value = personincharge;

                cn.Open();
                return this.GetWarehouseSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WarehouseSupplimentDetails by PersonIncharge
        /// </summary>
        internal override int GetWarehouseSupplimentsPersonInchargeCount(int personincharge)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_WarehouseSuppliment WITH(NOLOCK) where personincharge = @personincharge"), cn);
                cmd.Parameters.Add("@PersonIncharge", SqlDbType.Int).Value = personincharge;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with All WarehouseSupplementDetails by WarehouseID
        /// </summary>
        internal override WarehouseSupplimentDetails.ListWarehouseSupplimentDetails GetWarehouseSupplimentsWarehouseID(int warehouseid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WarehouseSuppliment.WarehouseSupplID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_WarehouseSuppliment WITH(NOLOCK) where warehouseid = @WarehouseID)"
                    + " AS AllWarehouseSuppliment WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = warehouseid;

                cn.Open();
                return this.GetWarehouseSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WarehouseSupplimentDetails by WarehouseID
        /// </summary>
        internal override int GetWarehouseSupplimentsWarehouseIDCount(int warehouseid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_WarehouseSuppliment WITH(NOLOCK) where warehouseid = @warehouseid"), cn);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = warehouseid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with All WarehouseSupplementDetails by WarehouseTypeID
        /// </summary>
        internal override WarehouseSupplimentDetails.ListWarehouseSupplimentDetails GetWarehouseSupplimentsWarehouseTypeID(int warehousetypeid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WarehouseSuppliment.WarehouseSupplID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_WarehouseSuppliment WITH(NOLOCK) where warehousetypeid = @WarehouseTypeID)"
                    + " AS AllWarehouseSuppliment WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@WarehouseTypeID", SqlDbType.Int).Value = warehousetypeid;

                cn.Open();
                return this.GetWarehouseSupplimentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WarehouseSupplimentDetails by WarehouseTypeID
        /// </summary>
        internal override int GetWarehouseSupplimentsWarehouseTypeIDCount(int warehousetypeid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_WarehouseSuppliment WITH(NOLOCK) where warehousetypeid = @warehousetypeid"), cn);
                cmd.Parameters.Add("@WarehouseTypeID", SqlDbType.Int).Value = warehousetypeid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with All WarehouseSupplementDetails filtered by id
        /// </summary>
        internal override WarehouseSupplimentDetails GetWarehouseSupplimentByID(Int64 warehouseSupplID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_WarehouseSuppliment WITH(NOLOCK) WHERE warehouseSupplID = @WarehouseSupplID", cn);
                cmd.Parameters.Add("@WarehouseSupplID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetWarehouseSupplimentFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a WarehouseSupplimentDetails
        /// </summary>
        internal override int InsertWarehouseSuppliment(WarehouseSupplimentDetails wMS_WarehouseSuppliment)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_WarehouseSuppliment (WarehouseID, ContactNo1, ContactNo2, Fax, Email, Address, PersonIncharge, UpdatedBy, UpdatedDate, Memo1, Memo2, Memo3, WarehouseTypeID) VALUES (@WarehouseID, @ContactNo1, @ContactNo2, @Fax, @Email, @Address, @PersonIncharge, @UpdatedBy, @UpdatedDate, @Memo1, @Memo2, @Memo3, @WarehouseTypeID);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = (object)wMS_WarehouseSuppliment.WarehouseID ?? DBNull.Value;
                cmd.Parameters.Add("@ContactNo1", SqlDbType.VarChar).Value = (object)wMS_WarehouseSuppliment.ContactNo1 ?? DBNull.Value;
                cmd.Parameters.Add("@ContactNo2", SqlDbType.VarChar).Value = (object)wMS_WarehouseSuppliment.ContactNo2 ?? DBNull.Value;
                cmd.Parameters.Add("@Fax", SqlDbType.VarChar).Value = (object)wMS_WarehouseSuppliment.Fax ?? DBNull.Value;
                cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = (object)wMS_WarehouseSuppliment.Email ?? DBNull.Value;
                cmd.Parameters.Add("@Address", SqlDbType.Text).Value = (object)wMS_WarehouseSuppliment.Address ?? DBNull.Value;
                cmd.Parameters.Add("@PersonIncharge", SqlDbType.Int).Value = (object)wMS_WarehouseSuppliment.PersonIncharge ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_WarehouseSuppliment.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_WarehouseSuppliment.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@Memo1", SqlDbType.Text).Value = (object)wMS_WarehouseSuppliment.Memo1 ?? DBNull.Value;
                cmd.Parameters.Add("@Memo2", SqlDbType.Text).Value = (object)wMS_WarehouseSuppliment.Memo2 ?? DBNull.Value;
                cmd.Parameters.Add("@Memo3", SqlDbType.Text).Value = (object)wMS_WarehouseSuppliment.Memo3 ?? DBNull.Value;
                cmd.Parameters.Add("@WarehouseTypeID", SqlDbType.Int).Value = (object)wMS_WarehouseSuppliment.WarehouseTypeID ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a WarehouseSupplimentDetails
        /// </summary>
        internal override bool UpdateWarehouseSuppliment(WarehouseSupplimentDetails wMS_WarehouseSuppliment)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_WarehouseSuppliment SET WarehouseID = @WarehouseID, ContactNo1 = @ContactNo1, ContactNo2 = @ContactNo2, Fax = @Fax, Email = @Email, Address = @Address, PersonIncharge = @PersonIncharge, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, Memo1=@Memo1, Memo2=@Memo2, Memo3=@Memo3, WarehouseTypeID=@WarehouseTypeID WHERE warehouseSupplID = @WarehouseSupplID", cn);
                cmd.Parameters.Add("@WarehouseSupplID", SqlDbType.BigInt).Value = wMS_WarehouseSuppliment.WarehouseSupplID;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.Int).Value = (object)wMS_WarehouseSuppliment.WarehouseID ?? DBNull.Value;
                cmd.Parameters.Add("@ContactNo1", SqlDbType.VarChar).Value = (object)wMS_WarehouseSuppliment.ContactNo1 ?? DBNull.Value;
                cmd.Parameters.Add("@ContactNo2", SqlDbType.VarChar).Value = (object)wMS_WarehouseSuppliment.ContactNo2 ?? DBNull.Value;
                cmd.Parameters.Add("@Fax", SqlDbType.VarChar).Value = (object)wMS_WarehouseSuppliment.Fax ?? DBNull.Value;
                cmd.Parameters.Add("@Email", SqlDbType.VarChar).Value = (object)wMS_WarehouseSuppliment.Email ?? DBNull.Value;
                cmd.Parameters.Add("@Address", SqlDbType.Text).Value = (object)wMS_WarehouseSuppliment.Address ?? DBNull.Value;
                cmd.Parameters.Add("@PersonIncharge", SqlDbType.Int).Value = (object)wMS_WarehouseSuppliment.PersonIncharge ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_WarehouseSuppliment.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_WarehouseSuppliment.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@Memo1", SqlDbType.Text).Value = (object)wMS_WarehouseSuppliment.Memo1 ?? DBNull.Value;
                cmd.Parameters.Add("@Memo2", SqlDbType.Text).Value = (object)wMS_WarehouseSuppliment.Memo2 ?? DBNull.Value;
                cmd.Parameters.Add("@Memo3", SqlDbType.Text).Value = (object)wMS_WarehouseSuppliment.Memo3 ?? DBNull.Value;
                cmd.Parameters.Add("@WarehouseTypeID", SqlDbType.Int).Value = (object)wMS_WarehouseSuppliment.WarehouseTypeID ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a WarehouseSuppliment
        /// </summary>
        internal override bool DeleteWarehouseSuppliment(Int64 warehouseSupplID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_WarehouseSuppliment WHERE warehouseSupplID = @WarehouseSupplID", cn);
                cmd.Parameters.Add("@WarehouseSupplID", SqlDbType.BigInt).Value = warehouseSupplID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_warehousetype
        // ************************************************************
        //  Methods that deal with WarehouseType
        // ************************************************************


        /// <summary>
        /// Returns a collection with all WarehouseTypeDetails
        /// </summary>
        internal override WarehouseTypeDetails.ListWarehouseTypeDetails GetWarehouseTypes(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WarehouseType.WarehouseTypeID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_WarehouseType WITH(NOLOCK)) AS AllWarehouseType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetWarehouseTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WarehouseType
        /// </summary>
        internal override int GetWarehouseTypesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_WarehouseType WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all WarehouseTypeDetails by WarehouseTypeID
        /// </summary>
        internal override WarehouseTypeDetails.ListWarehouseTypeDetails GetWarehouseTypesWarehouseTypeID(int warehousetypeid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WarehouseType.WarehouseTypeID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_WarehouseType WITH(NOLOCK) where warehousetypeid = @WarehouseTypeID)"
                    + " AS AllWarehouseType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@WarehouseTypeID", SqlDbType.Int).Value = warehousetypeid;

                cn.Open();
                return this.GetWarehouseTypeCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WarehouseTypeDetails by WarehouseTypeID
        /// </summary>
        internal override int GetWarehouseTypesWarehouseTypeIDCount(int warehousetypeid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_WarehouseType WITH(NOLOCK) where warehousetypeid = @warehousetypeid"), cn);
                cmd.Parameters.Add("@WarehouseTypeID", SqlDbType.Int).Value = warehousetypeid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all WarehouseTypeDetails filtered by id
        /// </summary>
        internal override WarehouseTypeDetails GetWarehouseTypeByID(int warehouseTypeID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_WarehouseType WITH(NOLOCK) WHERE warehouseTypeID = @WarehouseTypeID", cn);
                cmd.Parameters.Add("@WarehouseTypeID", SqlDbType.Int).Value = warehouseTypeID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetWarehouseTypeFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a WarehouseTypeDetails
        /// </summary>
        internal override int InsertWarehouseType(WarehouseTypeDetails wMS_WarehouseType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_WarehouseType (WarehouseTypeID, WarehouseType, Description) VALUES (@WarehouseTypeID,@WarehouseType, @Description);", cn); //SELECT SCOPE_IDENTITY()
                cmd.Parameters.Add("@WarehouseTypeID", SqlDbType.Int).Value = wMS_WarehouseType.WarehouseTypeID;
                cmd.Parameters.Add("@WarehouseType", SqlDbType.VarChar).Value = (object)wMS_WarehouseType.WarehouseTypeProperty ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.Text).Value = (object)wMS_WarehouseType.Description ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a WarehouseTypeDetails
        /// </summary>
        internal override bool UpdateWarehouseType(WarehouseTypeDetails wMS_WarehouseType)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_WarehouseType SET WarehouseType = @WarehouseType, Description = @Description WHERE warehouseTypeID = @WarehouseTypeID", cn);
                cmd.Parameters.Add("@WarehouseTypeID", SqlDbType.Int).Value = wMS_WarehouseType.WarehouseTypeID;
                cmd.Parameters.Add("@WarehouseType", SqlDbType.VarChar).Value = (object)wMS_WarehouseType.WarehouseTypeProperty ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.Text).Value = (object)wMS_WarehouseType.Description ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a WarehouseType
        /// </summary>
        internal override bool DeleteWarehouseType(int warehouseTypeID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_WarehouseType WHERE warehouseTypeID = @WarehouseTypeID", cn);
                cmd.Parameters.Add("@WarehouseTypeID", SqlDbType.Int).Value = warehouseTypeID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_warehouseusers
        // ************************************************************
        //  Methods that deal with WarehouseUser
        // ************************************************************


        /// <summary>
        /// Returns a collection with all WarehouseUserDetails
        /// </summary>
        internal override WarehouseUserDetails.ListWarehouseUserDetails GetWarehouseUsers(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WarehouseUsers.WarehouseID, WMS_WarehouseUsers.UserID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_WarehouseUsers WITH(NOLOCK)) AS AllWarehouseUser WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetWarehouseUserCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WarehouseUser
        /// </summary>
        internal override int GetWarehouseUsersCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_WarehouseUsers WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all WarehouseUserDetails by UserID
        /// </summary>
        internal override WarehouseUserDetails.ListWarehouseUserDetails GetWarehouseUsersUserID(int userid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WarehouseUsers.WarehouseID, WMS_WarehouseUsers.UserID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_WarehouseUsers WITH(NOLOCK) where userid = @UserID)"
                    + " AS AllWarehouseUser WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userid;

                cn.Open();
                return this.GetWarehouseUserCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WarehouseUserDetails by UserID
        /// </summary>
        internal override int GetWarehouseUsersUserIDCount(int userid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_WarehouseUsers WITH(NOLOCK) where userid = @userid"), cn);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all WarehouseUserDetails by UpdatedBy
        /// </summary>
        internal override WarehouseUserDetails.ListWarehouseUserDetails GetWarehouseUsersUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WarehouseUsers.WarehouseID, WMS_WarehouseUsers.UserID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_WarehouseUsers WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllWarehouseUser WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetWarehouseUserCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WarehouseUserDetails by UpdatedBy
        /// </summary>
        internal override int GetWarehouseUsersUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_WarehouseUsers WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all WarehouseUserDetails by WarehouseID
        /// </summary>
        internal override WarehouseUserDetails.ListWarehouseUserDetails GetWarehouseUsersWarehouseID(Int64 warehouseid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WarehouseUsers.WarehouseID, WMS_WarehouseUsers.UserID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_WarehouseUsers WITH(NOLOCK) where warehouseid = @WarehouseID)"
                    + " AS AllWarehouseUser WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseid;

                cn.Open();
                return this.GetWarehouseUserCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WarehouseUserDetails by WarehouseID
        /// </summary>
        internal override int GetWarehouseUsersWarehouseIDCount(Int64 warehouseid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_WarehouseUsers WITH(NOLOCK) where warehouseid = @warehouseid"), cn);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all WarehouseUserDetails by RoleID
        /// </summary>
        internal override WarehouseUserDetails.ListWarehouseUserDetails GetWarehouseUsersRoleID(int roleid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WarehouseUsers.WarehouseID, WMS_WarehouseUsers.UserID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_WarehouseUsers WITH(NOLOCK) where roleid = @RoleID)"
                    + " AS AllWarehouseUser WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleid;

                cn.Open();
                return this.GetWarehouseUserCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WarehouseUserDetails by RoleID
        /// </summary>
        internal override int GetWarehouseUsersRoleIDCount(int roleid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_WarehouseUsers WITH(NOLOCK) where roleid = @roleid"), cn);
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = roleid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all WarehouseUserDetails filtered by id
        /// </summary>
        internal override WarehouseUserDetails GetWarehouseUserByID(Int64 warehouseID, int userID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_WarehouseUsers WITH(NOLOCK) WHERE warehouseID = @WarehouseID AND userID = @UserID", cn);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseID;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetWarehouseUserFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a WarehouseUserDetails
        /// </summary>
        internal override int InsertWarehouseUser(WarehouseUserDetails wMS_WarehouseUser)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_WarehouseUsers (WarehouseID, UserID, RoleID, IsPopMsgAllowed, UpdatedBy, UpdatedDate) VALUES (@WarehouseID, @UserID, @RoleID, @IsPopMsgAllowed, @UpdatedBy, @UpdatedDate)", cn);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = wMS_WarehouseUser.WarehouseID;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = wMS_WarehouseUser.UserID;
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = (object)wMS_WarehouseUser.RoleID ?? DBNull.Value;
                cmd.Parameters.Add("@IsPopMsgAllowed", SqlDbType.Bit).Value = wMS_WarehouseUser.IsPopMsgAllowed;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_WarehouseUser.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_WarehouseUser.UpdatedDate ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        /// Update a WarehouseUserDetails
        /// </summary>
        internal override bool UpdateWarehouseUser(WarehouseUserDetails wMS_WarehouseUser)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_WarehouseUsers SET WarehouseID = @WarehouseID, UserID = @UserID, RoleID = @RoleID, IsPopMsgAllowed=@IsPopMsgAllowed, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE warehouseID = @WarehouseID AND userID = @UserID", cn);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = wMS_WarehouseUser.WarehouseID;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = wMS_WarehouseUser.UserID;
                cmd.Parameters.Add("@RoleID", SqlDbType.Int).Value = (object)wMS_WarehouseUser.RoleID ?? DBNull.Value;
                cmd.Parameters.Add("@IsPopMsgAllowed", SqlDbType.Bit).Value = wMS_WarehouseUser.IsPopMsgAllowed;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_WarehouseUser.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_WarehouseUser.UpdatedDate ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a WarehouseUser
        /// </summary>
        internal override bool DeleteWarehouseUser(Int64 warehouseID, int userID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_WarehouseUsers WHERE warehouseID = @WarehouseID AND userID = @UserID", cn);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseID;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_stockcount
        // ************************************************************
        //  Methods that deal with StockCount
        // ************************************************************


        /// <summary>
        /// Returns a collection with all StockCountDetails
        /// </summary>
        internal override StockCountDetails.ListStockCountDetails GetStockCounts(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockCount.StockCountID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_StockCount WITH(NOLOCK)) AS AllStockCount WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetStockCountCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of StockCount
        /// </summary>
        internal override int GetStockCountsCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_StockCount WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all StockCountDetails by LocationID
        /// </summary>
        internal override StockCountDetails.ListStockCountDetails GetStockCountsLocationID(Int64 locationid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockCount.StockCountID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StockCount WITH(NOLOCK) where locationid = @LocationID)"
                    + " AS AllStockCount WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@LocationID", SqlDbType.BigInt).Value = locationid;

                cn.Open();
                return this.GetStockCountCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of StockCountDetails by LocationID
        /// </summary>
        internal override int GetStockCountsLocationIDCount(Int64 locationid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StockCount WITH(NOLOCK) where locationid = @locationid"), cn);
                cmd.Parameters.Add("@LocationID", SqlDbType.BigInt).Value = locationid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all StockCountDetails by ProductID
        /// </summary>
        internal override StockCountDetails.ListStockCountDetails GetStockCountsProductID(Int64 productid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockCount.StockCountID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StockCount WITH(NOLOCK) where productid = @ProductID)"
                    + " AS AllStockCount WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productid;

                cn.Open();
                return this.GetStockCountCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of StockCountDetails by ProductID
        /// </summary>
        internal override int GetStockCountsProductIDCount(Int64 productid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StockCount WITH(NOLOCK) where productid = @productid"), cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all StockCountDetails by UOM
        /// </summary>
        internal override StockCountDetails.ListStockCountDetails GetStockCountsUOM(int uom, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockCount.StockCountID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StockCount WITH(NOLOCK) where uom = @UOM)"
                    + " AS AllStockCount WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UOM", SqlDbType.Int).Value = uom;

                cn.Open();
                return this.GetStockCountCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of StockCountDetails by UOM
        /// </summary>
        internal override int GetStockCountsUOMCount(int uom)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StockCount WITH(NOLOCK) where uom = @uom"), cn);
                cmd.Parameters.Add("@UOM", SqlDbType.Int).Value = uom;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all StockCountDetails by UpdatedBy
        /// </summary>
        internal override StockCountDetails.ListStockCountDetails GetStockCountsUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockCount.StockCountID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StockCount WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllStockCount WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetStockCountCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of StockCountDetails by UpdatedBy
        /// </summary>
        internal override int GetStockCountsUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StockCount WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all StockCountDetails by WarehouseID
        /// </summary>
        internal override StockCountDetails.ListStockCountDetails GetStockCountsWarehouseID(Int64 warehouseid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_StockCount.StockCountID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_StockCount WITH(NOLOCK) where warehouseid = @WarehouseID)"
                    + " AS AllStockCount WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseid;

                cn.Open();
                return this.GetStockCountCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of StockCountDetails by WarehouseID
        /// </summary>
        internal override int GetStockCountsWarehouseIDCount(Int64 warehouseid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_StockCount WITH(NOLOCK) where warehouseid = @warehouseid"), cn);
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = warehouseid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all StockCountDetails filtered by id
        /// </summary>
        internal override StockCountDetails GetStockCountByID(Int64 stockCountID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_StockCount WITH(NOLOCK) WHERE stockCountID = @StockCountID", cn);
                cmd.Parameters.Add("@StockCountID", SqlDbType.BigInt).Value = stockCountID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetStockCountFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a StockCountDetails
        /// </summary>
        internal override int InsertStockCount(StockCountDetails wMS_StockCount)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_StockCount (CountDate, ProductID, ActualQty, PhyQty, UOM, LocationID, GropuID, UpdatedBy, UpdatedDate, WarehouseID) VALUES (@CountDate, @ProductID, @ActualQty, @PhyQty, @UOM, @LocationID, @GropuID, @UpdatedBy, @UpdatedDate, @WarehouseID);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@CountDate", SqlDbType.DateTime).Value = (object)wMS_StockCount.CountDate ?? DBNull.Value;
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = (object)wMS_StockCount.ProductID ?? DBNull.Value;
                cmd.Parameters.Add("@ActualQty", SqlDbType.Int).Value = (object)wMS_StockCount.ActualQty ?? DBNull.Value;
                cmd.Parameters.Add("@PhyQty", SqlDbType.Int).Value = (object)wMS_StockCount.PhyQty ?? DBNull.Value;
                cmd.Parameters.Add("@UOM", SqlDbType.Int).Value = (object)wMS_StockCount.UOM ?? DBNull.Value;
                cmd.Parameters.Add("@LocationID", SqlDbType.BigInt).Value = (object)wMS_StockCount.LocationID ?? DBNull.Value;
                cmd.Parameters.Add("@GropuID", SqlDbType.VarChar).Value = (object)wMS_StockCount.GropuID ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_StockCount.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_StockCount.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = (object)wMS_StockCount.WarehouseID ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a StockCountDetails
        /// </summary>
        internal override bool UpdateStockCount(StockCountDetails wMS_StockCount)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_StockCount SET CountDate = @CountDate, ProductID = @ProductID, ActualQty = @ActualQty, PhyQty = @PhyQty, UOM = @UOM, LocationID = @LocationID, GropuID = @GropuID, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, WarehouseID = @WarehouseID WHERE stockCountID = @StockCountID", cn);
                cmd.Parameters.Add("@StockCountID", SqlDbType.BigInt).Value = wMS_StockCount.StockCountID;
                cmd.Parameters.Add("@CountDate", SqlDbType.DateTime).Value = (object)wMS_StockCount.CountDate ?? DBNull.Value;
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = (object)wMS_StockCount.ProductID ?? DBNull.Value;
                cmd.Parameters.Add("@ActualQty", SqlDbType.Int).Value = (object)wMS_StockCount.ActualQty ?? DBNull.Value;
                cmd.Parameters.Add("@PhyQty", SqlDbType.Int).Value = (object)wMS_StockCount.PhyQty ?? DBNull.Value;
                cmd.Parameters.Add("@UOM", SqlDbType.Int).Value = (object)wMS_StockCount.UOM ?? DBNull.Value;
                cmd.Parameters.Add("@LocationID", SqlDbType.BigInt).Value = (object)wMS_StockCount.LocationID ?? DBNull.Value;
                cmd.Parameters.Add("@GropuID", SqlDbType.VarChar).Value = (object)wMS_StockCount.GropuID ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_StockCount.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_StockCount.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@WarehouseID", SqlDbType.BigInt).Value = (object)wMS_StockCount.WarehouseID ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a StockCount
        /// </summary>
        internal override bool DeleteStockCount(Int64 stockCountID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_StockCount WHERE stockCountID = @StockCountID", cn);
                cmd.Parameters.Add("@StockCountID", SqlDbType.BigInt).Value = stockCountID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_sequencenos
        // ************************************************************
        //  Methods that deal with Sequenceno
        // ************************************************************


        /// <summary>
        /// Returns a collection with all SequencenoDetails
        /// </summary>
        internal override SequencenoDetails.ListSequencenoDetails GetSequencenos(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_Sequencenos.TransTypeID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_Sequencenos WITH(NOLOCK)) AS AllSequenceno WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetSequencenoCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of Sequenceno
        /// </summary>
        internal override int GetSequencenosCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_Sequencenos WITH(NOLOCK)", cn);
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
        /// Returns a collection with all SequencenoDetails filtered by id
        /// </summary>
        internal override SequencenoDetails GetSequencenoByID(int transTypeID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_Sequencenos WITH(NOLOCK) WHERE transTypeID = @TransTypeID", cn);
                cmd.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = transTypeID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetSequencenoFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a SequencenoDetails
        /// </summary>
        internal override int InsertSequenceno(SequencenoDetails wMS_Sequenceno)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_Sequencenos (TransTypeID, SqnceNo) VALUES (@TransTypeID, @SqnceNo)", cn);
                cmd.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = wMS_Sequenceno.TransTypeID;
                cmd.Parameters.Add("@SqnceNo", SqlDbType.Decimal).Value = (object)wMS_Sequenceno.SqnceNo ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        /// Update a SequencenoDetails
        /// </summary>
        internal override bool UpdateSequenceno(SequencenoDetails wMS_Sequenceno)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_Sequencenos SET SqnceNo = @SqnceNo WHERE transTypeID = @TransTypeID", cn);
                cmd.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = wMS_Sequenceno.TransTypeID;
                cmd.Parameters.Add("@SqnceNo", SqlDbType.Decimal).Value = (object)wMS_Sequenceno.SqnceNo ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a Sequenceno
        /// </summary>
        internal override bool DeleteSequenceno(int transTypeID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_Sequencenos WHERE transTypeID = @TransTypeID", cn);
                cmd.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = transTypeID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for wms_warehouse
        // ************************************************************
        //  Methods that deal with WareHouse
        // ************************************************************


        /// <summary>
        /// Returns a collection with all WareHouseDetails
        /// </summary>
        internal override WareHouseDetails.ListWareHouseDetails GetWareHouses(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WareHouse.WareHouseID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_WareHouse WITH(NOLOCK)) AS AllWareHouse WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetWareHouseCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WareHouse
        /// </summary>
        internal override int GetWareHousesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_WareHouse WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all WareHouseDetails by UpdatedBy
        /// </summary>
        internal override WareHouseDetails.ListWareHouseDetails GetWareHousesUpdatedBy(int updatedby, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WareHouse.WareHouseID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_WareHouse WITH(NOLOCK) where updatedby = @UpdatedBy)"
                    + " AS AllWareHouse WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return this.GetWareHouseCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WareHouseDetails by UpdatedBy
        /// </summary>
        internal override int GetWareHousesUpdatedByCount(int updatedby)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_WareHouse WITH(NOLOCK) where updatedby = @updatedby"), cn);
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedby;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all WareHouseDetails filtered by id
        /// </summary>
        internal override WareHouseDetails GetWareHouseByID(int wareHouseID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_WareHouse WITH(NOLOCK) WHERE wareHouseID = @WareHouseID", cn);
                cmd.Parameters.Add("@WareHouseID", SqlDbType.Int).Value = wareHouseID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetWareHouseFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a WareHouseDetails
        /// </summary>
        internal override int InsertWareHouse(WareHouseDetails wMS_WareHouse)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_WareHouse (WareHouseID, Description, IsActive, CountryId, IsRepPickup, IsAllowShip, UpdatedBy, UpdatedDate) VALUES (@WareHouseID, @Description, @IsActive, @CountryId, @IsRepPickup, @IsAllowShip, @UpdatedBy, @UpdatedDate)", cn);
                cmd.Parameters.Add("@WareHouseID", SqlDbType.Int).Value = wMS_WareHouse.WareHouseID;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_WareHouse.Description ?? DBNull.Value;
                cmd.Parameters.Add("@IsActive", SqlDbType.Int).Value = (object)wMS_WareHouse.IsActive ?? DBNull.Value;
                cmd.Parameters.Add("@CountryId", SqlDbType.VarChar).Value = (object)wMS_WareHouse.CountryId ?? DBNull.Value;
                cmd.Parameters.Add("@IsRepPickup", SqlDbType.Int).Value = (object)wMS_WareHouse.IsRepPickup ?? DBNull.Value;
                cmd.Parameters.Add("@IsAllowShip", SqlDbType.Int).Value = (object)wMS_WareHouse.IsAllowShip ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_WareHouse.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_WareHouse.UpdatedDate ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        /// <summary>
        /// Update a WareHouseDetails
        /// </summary>
        internal override bool UpdateWareHouse(WareHouseDetails wMS_WareHouse)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_WareHouse SET Description = @Description, IsActive = @IsActive, CountryId = @CountryId, IsRepPickup = @IsRepPickup, IsAllowShip = @IsAllowShip, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE wareHouseID = @WareHouseID", cn);
                cmd.Parameters.Add("@WareHouseID", SqlDbType.Int).Value = wMS_WareHouse.WareHouseID;
                cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)wMS_WareHouse.Description ?? DBNull.Value;
                cmd.Parameters.Add("@IsActive", SqlDbType.Int).Value = (object)wMS_WareHouse.IsActive ?? DBNull.Value;
                cmd.Parameters.Add("@CountryId", SqlDbType.VarChar).Value = (object)wMS_WareHouse.CountryId ?? DBNull.Value;
                cmd.Parameters.Add("@IsRepPickup", SqlDbType.Int).Value = (object)wMS_WareHouse.IsRepPickup ?? DBNull.Value;
                cmd.Parameters.Add("@IsAllowShip", SqlDbType.Int).Value = (object)wMS_WareHouse.IsAllowShip ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)wMS_WareHouse.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_WareHouse.UpdatedDate ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a WareHouse
        /// </summary>
        internal override bool DeleteWareHouse(int wareHouseID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_WareHouse WHERE wareHouseID = @WareHouseID", cn);
                cmd.Parameters.Add("@WareHouseID", SqlDbType.Int).Value = wareHouseID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region methods for vw_shipments
        // ************************************************************
        //  Methods that deal with Shipment
        // ************************************************************

        /// <summary>
        /// Returns a collection with all ShipmentDetails
        /// </summary>
        internal override ShipmentDetails.ListShipmentDetails GetShipmentsSearch(decimal? ShipNo, string OrderNum, string ReceiptNum, DateTime? OrderDate1, DateTime? OrderDate2)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetShipmentsByFilters", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = ConvertValueIntoDBFormat(ShipNo);
                if (string.IsNullOrEmpty(OrderNum))
                    cmd.Parameters.Add("@OrderNum", SqlDbType.VarChar).Value = DBNull.Value;
                else
                    cmd.Parameters.Add("@OrderNum", SqlDbType.VarChar, 30).Value = OrderNum;

                if (string.IsNullOrEmpty(ReceiptNum))
                    cmd.Parameters.Add("@ReceiptNum", SqlDbType.VarChar).Value = DBNull.Value;
                else
                    cmd.Parameters.Add("@ReceiptNum", SqlDbType.VarChar, 30).Value = ReceiptNum;

                DateTime dt1, dt2;
                if (OrderDate1 != null)
                {
                    DateTime.TryParseExact(string.Format("{0:yyyy-MM-dd}", OrderDate1), "yyyy-MM-dd", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None, out dt1);
                    cmd.Parameters.Add("@OrderDate1", SqlDbType.DateTime).Value = ConvertValueIntoDBFormat(dt1);
                }
                else
                    cmd.Parameters.Add("@OrderDate1", SqlDbType.DateTime).Value = DBNull.Value;
                if (OrderDate2 != null)
                {
                    DateTime.TryParseExact(string.Format("{0:yyyy-MM-dd}", OrderDate2), "yyyy-MM-dd", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None, out dt2);
                    cmd.Parameters.Add("@OrderDate2", SqlDbType.DateTime).Value = ConvertValueIntoDBFormat(dt2);
                }
                else
                    cmd.Parameters.Add("@OrderDate2", SqlDbType.DateTime).Value = DBNull.Value;

                cn.Open();

                return this.GetShipmentCollectionFromReader(ExecuteReader(cmd));
            }

            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand();
            //    StringBuilder strSQL = new StringBuilder();
            //    strSQL.Append("SELECT * FROM vw_shipments  WITH(NOLOCK)");
            //    bool isWhere = false;

            //    if (ShipNo.HasValue || !String.IsNullOrEmpty(OrderNum) || !String.IsNullOrEmpty(ReceiptNum) || (OrderDate1.HasValue && OrderDate2.HasValue))
            //    {
            //        strSQL.Append(" WHERE ");
            //    }


            //    if (ShipNo.HasValue)
            //    {
            //        isWhere = true;
            //        strSQL.Append(" ShipNo = @ShipNo ");
            //        cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = ShipNo;
            //    }

            //    if (!String.IsNullOrEmpty(OrderNum))
            //    {
            //        if (!isWhere)
            //        {
            //            isWhere = true;
            //        }
            //        else
            //            strSQL.Append(" AND ");

            //        strSQL.Append(" OrderNum = @OrderNum ");
            //        cmd.Parameters.Add("@OrderNum", SqlDbType.VarChar).Value = OrderNum;
            //    }

            //    if (!String.IsNullOrEmpty(ReceiptNum))
            //    {
            //        if (!isWhere)
            //        {
            //            isWhere = true;
            //        }
            //        else
            //            strSQL.Append(" AND ");

            //        strSQL.Append(" ReceiptNum = @ReceiptNum ");
            //        cmd.Parameters.Add("@ReceiptNum", SqlDbType.VarChar).Value = ReceiptNum;
            //    }

            //    if (OrderDate1.HasValue && OrderDate2.HasValue)
            //    {
            //        if (!isWhere)
            //        {
            //            isWhere = true;
            //        }
            //        else
            //            strSQL.Append(" AND ");

            //        strSQL.Append(" (OrderDate BETWEEN @OrderDate1 AND @OrderDate2) ");
            //        cmd.Parameters.Add("@OrderDate1", SqlDbType.DateTime).Value = OrderDate1;
            //        cmd.Parameters.Add("@OrderDate2", SqlDbType.DateTime).Value = OrderDate2;
            //    }

            //    cmd.CommandText = strSQL.ToString() + " Order By OrderDate ";
            //    cmd.Connection = cn;
            //    cn.Open();
            //    return this.GetShipmentCollectionFromReader(ExecuteReader(cmd));
            //}
        }

        /// <summary>
        /// Returns a collection with all ShipmentDetails
        /// </summary>
        internal override ShipmentDetails.ListShipmentDetails GetShipments(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetShipments", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@sortExpression", SqlDbType.Text).Value = ConvertValueIntoDBFormat(sortExpression);
                cn.Open();

                //string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "vw_shipments.ShipNo ASC");
                //SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                //+ "AS RowNum FROM vw_shipments WITH(NOLOCK)) AS AllShipment WHERE RowNum BETWEEN @Start AND @Efnd ORDER BY RowNum ASC", cn);
                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                //cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                //cn.Open();
                return this.GetShipmentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of Shipment
        /// </summary>
        internal override int GetShipmentsCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetShipmentsCount", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }

            //SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM vw_shipments  WITH(NOLOCK)", cn);
            //cn.Open();
        }

        internal override ShipmentDetails.ListShipmentDetails GetShipmentStats(DateTime date, string Description)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetShipmentStats", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Year", SqlDbType.Int).Value = date.Year;
                cmd.Parameters.Add("@orderdate", SqlDbType.DateTime).Value = date;
                cmd.Parameters.Add("@Description", SqlDbType.Text).Value = ConvertValueIntoDBFormat(Description);
                cn.Open();
                return this.GetShipmentCollectionFromReader1(ExecuteReader(cmd));
            }
            //                string sql = "";
            //                if (!String.IsNullOrEmpty(Description))
            //                    sql = " AND (Description =@Description) ";

            //                SqlCommand cmd = new SqlCommand(@" 
            //                      SELECT * FROM  (
            //                                SELECT 
            //                                  count(shipno) AS FIELD_1,
            //                                  'Shipped To TCO' AS FIELD_2,
            //                                  'Yester Day' AS FIELD_3,
            //                                  '1' AS FIELD_4
            //                                FROM
            //                                  vw_shipments  WITH(NOLOCK)
            //                                WHERE
            //                                  (statusdesc = 'Shipped To TCO') " + sql + @"  AND 
            //                                  (year(transdate) = @Year) AND 
            //                                  (datediff(day,transdate, @orderdate)  = 1 )
            //                                UNION
            //
            //                                SELECT 
            //                                  count(shipno) AS FIELD_1,
            //                                  'Shipped To TCO' AS FIELD_2,
            //                                  'Last Week' AS FIELD_3,
            //                                  '2' AS FIELD_4
            //                                FROM
            //                                  vw_shipments  WITH(NOLOCK)
            //                                WHERE
            //                                  (statusdesc = 'Shipped To TCO') " + sql + @"  AND 
            //                                  (year(transdate) =  @Year) AND 
            //                                  (datediff(day,transdate, @orderdate)  BETWEEN 1 AND 7)
            //
            //                                UNION
            //
            //                                SELECT 
            //                                  count(shipno) AS FIELD_1,
            //                                  'Shipped To TCO' AS FIELD_2,
            //                                  'Last Months' AS FIELD_3,
            //                                  '3' AS FIELD_4
            //                                FROM
            //                                  vw_shipments  WITH(NOLOCK)
            //                                WHERE
            //                                  (statusdesc = 'Shipped To TCO') " + sql + @"  AND 
            //                                  (year(transdate) = @Year) AND 
            //                                  (datediff(day, transdate, @orderdate ) BETWEEN 1 AND 30)
            //
            //                                UNION
            //
            //                                SELECT 
            //                                  count(shipno) AS FIELD_1,
            //                                  'Shipped To TCO' AS FIELD_2,
            //                                  'Last Year' AS FIELD_3,
            //                                  '4' AS FIELD_4
            //                                FROM
            //                                  vw_shipments  WITH(NOLOCK)
            //                                WHERE
            //                                  (statusdesc = 'Shipped To TCO') " + sql + @"  AND 
            //                                  (year(transdate) =  @Year) AND 
            //                                  (datediff(day, transdate, @orderdate) BETWEEN 1 AND 365)
            //                                ) T  Order By T.FIELD_4
            //                        "
            //                      , cn);
            //                cmd.Parameters.Add("@Year", SqlDbType.Int).Value = date.Year;
            //                cmd.Parameters.Add("@orderdate", SqlDbType.DateTime).Value = date;
            //                if (!String.IsNullOrEmpty(sql))
            //                    cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description;

            //                cn.Open();                            
        }

        #region parent based
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all ShipmentDetails filtered by id
        /// </summary>
        internal override ShipmentDetails.ListShipmentDetails GetShipmentByID(decimal shipNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetShipmentByID", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = shipNo;
                cn.Open();


                //SqlCommand cmd = new SqlCommand("SELECT * FROM vw_shipments WHERE shipNo = @ShipNo", cn);
                //cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = shipNo;
                //cn.Open();
                return this.GetShipmentCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Insert a ShipmentDetails
        /// </summary>
        internal override int InsertShipment(ShipmentDetails vw_shipment)
        {
            throw new NotImplementedException();
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("INSERT INTO vw_shipments (ShipNo, OrderNum, ReceiptNum, OrderDate, Week, Year, RecipientName, ContactNo, ContactNo_Home, ContactNo_Mobile, ContactNo_Office, Addr1, ZipCode, Addr2, City, State, LogNo, TransDate, UserID, StatusDesc, CountryName, Description) VALUES (@ShipNo, @OrderNum, @ReceiptNum, @OrderDate, @Week, @Year, @RecipientName, @ContactNo, @ContactNo_Home, @ContactNo_Mobile, @ContactNo_Office, @Addr1, @ZipCode, @Addr2, @City, @State, @LogNo, @TransDate, @UserID, @StatusDesc, @CountryName, @Description)", cn);
            //    cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = vw_shipment.ShipNo;
            //    cmd.Parameters.Add("@OrderNum", SqlDbType.VarChar).Value = (object)vw_shipment.OrderNum ?? DBNull.Value;
            //    cmd.Parameters.Add("@ReceiptNum", SqlDbType.VarChar).Value = (object)vw_shipment.ReceiptNum ?? DBNull.Value;
            //    cmd.Parameters.Add("@OrderDate", SqlDbType.DateTime).Value = (object)vw_shipment.OrderDate ?? DBNull.Value;
            //    cmd.Parameters.Add("@Week", SqlDbType.Int).Value = (object)vw_shipment.Week ?? DBNull.Value;
            //    cmd.Parameters.Add("@Year", SqlDbType.Int).Value = (object)vw_shipment.Year ?? DBNull.Value;
            //    cmd.Parameters.Add("@RecipientName", SqlDbType.VarChar).Value = (object)vw_shipment.RecipientName ?? DBNull.Value;
            //    cmd.Parameters.Add("@ContactNo", SqlDbType.VarChar).Value = (object)vw_shipment.ContactNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@ContactNo_Home", SqlDbType.VarChar).Value = (object)vw_shipment.ContactNoHome ?? DBNull.Value;
            //    cmd.Parameters.Add("@ContactNo_Mobile", SqlDbType.VarChar).Value = (object)vw_shipment.ContactNoMobile ?? DBNull.Value;
            //    cmd.Parameters.Add("@ContactNo_Office", SqlDbType.VarChar).Value = (object)vw_shipment.ContactNoOffice ?? DBNull.Value;
            //    cmd.Parameters.Add("@Addr1", SqlDbType.VarChar).Value = (object)vw_shipment.Addr1 ?? DBNull.Value;
            //    cmd.Parameters.Add("@ZipCode", SqlDbType.VarChar).Value = (object)vw_shipment.ZipCode ?? DBNull.Value;
            //    cmd.Parameters.Add("@Addr2", SqlDbType.VarChar).Value = (object)vw_shipment.Addr2 ?? DBNull.Value;
            //    cmd.Parameters.Add("@City", SqlDbType.VarChar).Value = (object)vw_shipment.City ?? DBNull.Value;
            //    cmd.Parameters.Add("@State", SqlDbType.VarChar).Value = (object)vw_shipment.State ?? DBNull.Value;
            //    cmd.Parameters.Add("@LogNo", SqlDbType.Decimal).Value = vw_shipment.LogNo;
            //    cmd.Parameters.Add("@TransDate", SqlDbType.DateTime).Value = (object)vw_shipment.TransDate ?? DBNull.Value;
            //    cmd.Parameters.Add("@UserID", SqlDbType.VarChar).Value = (object)vw_shipment.UserID ?? DBNull.Value;
            //    cmd.Parameters.Add("@StatusDesc", SqlDbType.VarChar).Value = (object)vw_shipment.StatusDesc ?? DBNull.Value;
            //    cmd.Parameters.Add("@CountryName", SqlDbType.VarChar).Value = (object)vw_shipment.CountryName ?? DBNull.Value;
            //    cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)vw_shipment.Description ?? DBNull.Value;
            //    cn.Open();

            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret;
            //}
        }

        /// <summary>
        /// Update a ShipmentDetails
        /// </summary>
        internal override bool UpdateShipment(ShipmentDetails vw_shipment)
        {
            throw new NotImplementedException();

            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("UPDATE vw_shipments SET OrderNum = @OrderNum, ReceiptNum = @ReceiptNum, OrderDate = @OrderDate, Week = @Week, Year = @Year, RecipientName = @RecipientName, ContactNo = @ContactNo, ContactNo_Home = @ContactNo_Home, ContactNo_Mobile = @ContactNo_Mobile, ContactNo_Office = @ContactNo_Office, Addr1 = @Addr1, ZipCode = @ZipCode, Addr2 = @Addr2, City = @City, State = @State, LogNo = @LogNo, TransDate = @TransDate, UserID = @UserID, StatusDesc = @StatusDesc, CountryName = @CountryName, Description = @Description WHERE shipNo = @ShipNo", cn);
            //    cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = vw_shipment.ShipNo;
            //    cmd.Parameters.Add("@OrderNum", SqlDbType.VarChar).Value = (object)vw_shipment.OrderNum ?? DBNull.Value;
            //    cmd.Parameters.Add("@ReceiptNum", SqlDbType.VarChar).Value = (object)vw_shipment.ReceiptNum ?? DBNull.Value;
            //    cmd.Parameters.Add("@OrderDate", SqlDbType.DateTime).Value = (object)vw_shipment.OrderDate ?? DBNull.Value;
            //    cmd.Parameters.Add("@Week", SqlDbType.Int).Value = (object)vw_shipment.Week ?? DBNull.Value;
            //    cmd.Parameters.Add("@Year", SqlDbType.Int).Value = (object)vw_shipment.Year ?? DBNull.Value;
            //    cmd.Parameters.Add("@RecipientName", SqlDbType.VarChar).Value = (object)vw_shipment.RecipientName ?? DBNull.Value;
            //    cmd.Parameters.Add("@ContactNo", SqlDbType.VarChar).Value = (object)vw_shipment.ContactNo ?? DBNull.Value;
            //    cmd.Parameters.Add("@ContactNo_Home", SqlDbType.VarChar).Value = (object)vw_shipment.ContactNoHome ?? DBNull.Value;
            //    cmd.Parameters.Add("@ContactNo_Mobile", SqlDbType.VarChar).Value = (object)vw_shipment.ContactNoMobile ?? DBNull.Value;
            //    cmd.Parameters.Add("@ContactNo_Office", SqlDbType.VarChar).Value = (object)vw_shipment.ContactNoOffice ?? DBNull.Value;
            //    cmd.Parameters.Add("@Addr1", SqlDbType.VarChar).Value = (object)vw_shipment.Addr1 ?? DBNull.Value;
            //    cmd.Parameters.Add("@ZipCode", SqlDbType.VarChar).Value = (object)vw_shipment.ZipCode ?? DBNull.Value;
            //    cmd.Parameters.Add("@Addr2", SqlDbType.VarChar).Value = (object)vw_shipment.Addr2 ?? DBNull.Value;
            //    cmd.Parameters.Add("@City", SqlDbType.VarChar).Value = (object)vw_shipment.City ?? DBNull.Value;
            //    cmd.Parameters.Add("@State", SqlDbType.VarChar).Value = (object)vw_shipment.State ?? DBNull.Value;
            //    cmd.Parameters.Add("@LogNo", SqlDbType.Decimal).Value = vw_shipment.LogNo;
            //    cmd.Parameters.Add("@TransDate", SqlDbType.DateTime).Value = (object)vw_shipment.TransDate ?? DBNull.Value;
            //    cmd.Parameters.Add("@UserID", SqlDbType.VarChar).Value = (object)vw_shipment.UserID ?? DBNull.Value;
            //    cmd.Parameters.Add("@StatusDesc", SqlDbType.VarChar).Value = (object)vw_shipment.StatusDesc ?? DBNull.Value;
            //    cmd.Parameters.Add("@CountryName", SqlDbType.VarChar).Value = (object)vw_shipment.CountryName ?? DBNull.Value;
            //    cmd.Parameters.Add("@Description", SqlDbType.VarChar).Value = (object)vw_shipment.Description ?? DBNull.Value;
            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
        }

        /// <summary>
        /// Delete a Shipment
        /// </summary>
        internal override bool DeleteShipment(decimal shipNo)
        {
            throw new NotImplementedException();
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("DELETE FROM vw_shipments WHERE shipNo = @ShipNo", cn);
            //    cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = shipNo;

            //    cn.Open();
            //    int ret = this.ExecuteNonQuery(cmd);
            //    return ret == 1;
            //}
        }
        #endregion

        #region methods for wms_wstracking
        // ************************************************************
        //  Methods that deal with WSTracking
        // ************************************************************


        /// <summary>
        /// Returns a collection with all WMS_WSTracking
        /// </summary>
        internal override WSTrackingDetails.ListWSTrackingDetails GetWSTrackings(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WSTracking.TrackID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_WSTracking) AS AllWSTracking WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetWSTrackingCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WMS_WSTracking
        /// </summary>
        internal override int GetWSTrackingsCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_WSTracking", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all WMS_WSTracking by OrderlineID
        /// </summary>
        internal override WSTrackingDetails.ListWSTrackingDetails GetWSTrackingsOrderlineID(Int64 orderlineid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WSTracking.TrackID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_WSTracking where orderlineid = @OrderlineID)"
                    + " AS AllWSTracking WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@OrderlineID", SqlDbType.BigInt).Value = orderlineid;

                cn.Open();
                return this.GetWSTrackingCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WMS_WSTracking by OrderlineID
        /// </summary>
        internal override int GetWSTrackingsOrderlineIDCount(Int64 orderlineid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_WSTracking where orderlineid = @orderlineid"), cn);
                cmd.Parameters.Add("@OrderlineID", SqlDbType.BigInt).Value = orderlineid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        /// <summary>
        ///  Returns a collection with all WMS_WSTracking by UserID
        /// </summary>
        internal override WSTrackingDetails.ListWSTrackingDetails GetWSTrackingsUserID(int userid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_WSTracking.TrackID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_WSTracking where userid = @UserID)"
                    + " AS AllWSTracking WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userid;

                cn.Open();
                return this.GetWSTrackingCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of WMS_WSTracking by UserID
        /// </summary>
        internal override int GetWSTrackingsUserIDCount(int userid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_WSTracking where userid = @userid"), cn);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }
        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all WMS_WSTracking filtered by id
        /// </summary>
        internal override WSTrackingDetails GetWSTrackingByID(Int64 trackID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_WSTracking WHERE trackID = @TrackID", cn);
                cmd.Parameters.Add("@TrackID", SqlDbType.BigInt).Value = trackID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetWSTrackingFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a W M S_ W S Tracking
        /// </summary>
        internal override int InsertWSTracking(WSTrackingDetails wMS_WSTracking)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_WSTracking (OrderlineID, ShipNo, TrackingDate, StatusReceived, Description, UserID, Remarks) VALUES (@OrderlineID, @ShipNo, @TrackingDate, @StatusReceived, @Description, @UserID, @Remarks);SELECT SCOPE_IDENTITY()", cn);
                cmd.Parameters.Add("@OrderlineID", SqlDbType.BigInt).Value = (object)wMS_WSTracking.OrderlineID ?? DBNull.Value;
                cmd.Parameters.Add("@ShipNo", SqlDbType.VarChar).Value = (object)wMS_WSTracking.ShipNo ?? DBNull.Value;
                cmd.Parameters.Add("@TrackingDate", SqlDbType.DateTime).Value = (object)wMS_WSTracking.TrackingDate ?? DBNull.Value;
                cmd.Parameters.Add("@StatusReceived", SqlDbType.VarChar).Value = (object)wMS_WSTracking.StatusReceived ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.Text).Value = (object)wMS_WSTracking.Description ?? DBNull.Value;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = (object)wMS_WSTracking.UserID ?? DBNull.Value;
                cmd.Parameters.Add("@Remarks", SqlDbType.Text).Value = (object)wMS_WSTracking.Remarks ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        /// <summary>
        /// Update a W M S_ W S Tracking
        /// </summary>
        internal override bool UpdateWSTracking(WSTrackingDetails wMS_WSTracking)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_WSTracking SET OrderlineID = @OrderlineID, ShipNo = @ShipNo, TrackingDate = @TrackingDate, StatusReceived = @StatusReceived, Description = @Description, UserID = @UserID, Remarks = @Remarks WHERE trackID = @TrackID", cn);
                cmd.Parameters.Add("@TrackID", SqlDbType.BigInt).Value = wMS_WSTracking.TrackID;
                cmd.Parameters.Add("@OrderlineID", SqlDbType.BigInt).Value = (object)wMS_WSTracking.OrderlineID ?? DBNull.Value;
                cmd.Parameters.Add("@ShipNo", SqlDbType.VarChar).Value = (object)wMS_WSTracking.ShipNo ?? DBNull.Value;
                cmd.Parameters.Add("@TrackingDate", SqlDbType.DateTime).Value = (object)wMS_WSTracking.TrackingDate ?? DBNull.Value;
                cmd.Parameters.Add("@StatusReceived", SqlDbType.VarChar).Value = (object)wMS_WSTracking.StatusReceived ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.Text).Value = (object)wMS_WSTracking.Description ?? DBNull.Value;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = (object)wMS_WSTracking.UserID ?? DBNull.Value;
                cmd.Parameters.Add("@Remarks", SqlDbType.Text).Value = (object)wMS_WSTracking.Remarks ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete a W M S_ W S Tracking
        /// </summary>
        internal override bool DeleteWSTracking(Int64 trackID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_WSTracking WHERE trackID = @TrackID", cn);
                cmd.Parameters.Add("@TrackID", SqlDbType.BigInt).Value = trackID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }
        #endregion

        #region Product Price

        internal override ProductPriceDetails.ListProductPriceDetails GetProductPrice(long productSupplimentID, string CountryCode, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string contryCond = "";
                if (!String.IsNullOrEmpty(CountryCode))
                    contryCond = " AND CountryCode='" + CountryCode + "' ";
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ProductPrice.ProductSupplementID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_ProductPrice WITH(NOLOCK) WHERE ProductSupplementID=@ProductSupplementID " + contryCond + ") AS AllWarehouseType WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@ProductSupplementID", SqlDbType.BigInt).Value = productSupplimentID;
                cn.Open();
                return this.GetProductPriceCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override int GetProductPriceCount(long productSupplimentID, string CountryCode)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string contryCond = "";
                if (!String.IsNullOrEmpty(CountryCode))
                    contryCond = " AND CountryCode='" + CountryCode + "' ";

                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_ProductPrice WITH(NOLOCK) WHERE ProductSupplementID=@ProductSupplementID " + contryCond, cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override int InsertProductPrice(ProductPriceDetails wms_productprice)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_ProductPrice (ProductSupplimentID, CountryCode, Price1, Price2, Price3, Price4, Price5, Field1, Field2, Field3) VALUES (@ProductSupplimentID, @CountryCode, @Price1, @Price2, @Price3, @Price4, @Price5, @Field1, @Field2, @Field3);", cn); //SELECT SCOPE_IDENTITY()
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.Int).Value = (object)wms_productprice.ProductSupplimentID;
                cmd.Parameters.Add("@CountryCode", SqlDbType.VarChar).Value = wms_productprice.CountryCode;
                cmd.Parameters.Add("@Price1", SqlDbType.Money).Value = (object)wms_productprice.Price1 ?? DBNull.Value;
                cmd.Parameters.Add("@Price2", SqlDbType.Money).Value = (object)wms_productprice.Price2 ?? DBNull.Value;
                cmd.Parameters.Add("@Price3", SqlDbType.Money).Value = (object)wms_productprice.Price3 ?? DBNull.Value;
                cmd.Parameters.Add("@Price4", SqlDbType.Money).Value = (object)wms_productprice.Price4 ?? DBNull.Value;
                cmd.Parameters.Add("@Price5", SqlDbType.Money).Value = (object)wms_productprice.Price5 ?? DBNull.Value;
                cmd.Parameters.Add("@Field1", SqlDbType.VarChar).Value = (object)wms_productprice.Field1 ?? DBNull.Value;
                cmd.Parameters.Add("@Field2", SqlDbType.VarChar).Value = (object)wms_productprice.Field2 ?? DBNull.Value;
                cmd.Parameters.Add("@Field3", SqlDbType.VarChar).Value = (object)wms_productprice.Field3 ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteNonQuery(cmd));
                return ret;
            }
        }

        internal override bool UpdateProductPrice(ProductPriceDetails wms_productprice)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_ProductPrice SET  Price1=@Price1, Price2=@Price2, Price3=@Price3, Price4=@Price4, Price5=@Price5, Field1=@Field1, Field2=@Field2, Field3=@Field3  WHERE ProductSupplimentID=@ProductSupplimentID, CountryCode=@CountryCode", cn); //SELECT SCOPE_IDENTITY()
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.Int).Value = (object)wms_productprice.ProductSupplimentID;
                cmd.Parameters.Add("@CountryCode", SqlDbType.VarChar).Value = wms_productprice.CountryCode;
                cmd.Parameters.Add("@Price1", SqlDbType.Money).Value = (object)wms_productprice.Price1 ?? DBNull.Value;
                cmd.Parameters.Add("@Price2", SqlDbType.Money).Value = (object)wms_productprice.Price2 ?? DBNull.Value;
                cmd.Parameters.Add("@Price3", SqlDbType.Money).Value = (object)wms_productprice.Price3 ?? DBNull.Value;
                cmd.Parameters.Add("@Price4", SqlDbType.Money).Value = (object)wms_productprice.Price4 ?? DBNull.Value;
                cmd.Parameters.Add("@Price5", SqlDbType.Money).Value = (object)wms_productprice.Price5 ?? DBNull.Value;
                cmd.Parameters.Add("@Field1", SqlDbType.VarChar).Value = (object)wms_productprice.Field1 ?? DBNull.Value;
                cmd.Parameters.Add("@Field2", SqlDbType.VarChar).Value = (object)wms_productprice.Field2 ?? DBNull.Value;
                cmd.Parameters.Add("@Field3", SqlDbType.VarChar).Value = (object)wms_productprice.Field3 ?? DBNull.Value;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        internal override bool DeleteProductPrice(long productSupplimentID, string CountryCode)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string contryCond = "";
                if (!String.IsNullOrEmpty(CountryCode))
                    contryCond = " AND CountryCode='" + CountryCode + "' ";


                SqlCommand cmd = new SqlCommand("DELETE FROM WMS_ProductPrice WHERE ProductSupplimentID = @ProductSupplimentID" + contryCond, cn);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = productSupplimentID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret > 0;
            }
        }

        #endregion

        #region methods for WMS_StockRelease_Shipments
        internal override WMS_GetSRBatchno_Details.ListWMS_GetSRBatchno_Details GetSRBatchno(string courier, int? WarehouseID, string sortExpression, int pageIndex, int maximumRows)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd;
                cmd = new SqlCommand("Inventory_StockRelease_Batch", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlParameter myPara = new SqlParameter("@warehouseid", SqlDbType.Int);
                myPara.Value = WarehouseID.ToString();
                cmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@Courier", SqlDbType.Char, 3);
                myPara.Value = courier;
                cmd.Parameters.Add(myPara);

                SqlDataAdapter myDataAdapter = new SqlDataAdapter(cmd);
                DataSet myDs = new DataSet();
                myDataAdapter.Fill(myDs);
                WMS_GetSRBatchno_Details.ListWMS_GetSRBatchno_Details temp = new WMS_GetSRBatchno_Details.ListWMS_GetSRBatchno_Details();
                foreach (DataRow dr in myDs.Tables[0].Rows)
                {
                    temp.Add(new WMS_GetSRBatchno_Details(dr["SRBatchno"].ToString()));
                }
                return temp;
            }
        }

        /// <summary>
        /// Returns the total number of BOM
        /// </summary>
        internal override int GetSRBatchnoCount(string courier, int? WarehouseID)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_StockRelease_Shipments WITH(NOLOCK) WHERE WarehouseID=@WarehouseID", cn);
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            return 0;
        }

        internal override bool InsertWMS_StockRelease_Shipments(WMS_StockRelease_Shipments_Details wMS_StockRelease_Shipments)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand();
                SqlTransaction myTrans = cn.BeginTransaction();
                int i;
                string sSQL;
                cmd.Connection = cn;
                cmd.Transaction = myTrans;

                try
                {
                    DataSet ShipName = wMS_StockRelease_Shipments.ShipNo;
                    DateTime? DateReceive = wMS_StockRelease_Shipments.SRDate;
                    int? WarehouseID = wMS_StockRelease_Shipments.WarehouseID;

                    sSQL = "select max(batchno) from WMS_StockRelease_Shipment with(nolock) "
                        + " where convert(varchar, SRDate, 111) = @DateReceive and WarehouseID=@WarehouseID";
                    cmd.Parameters.Add("@DateReceive", string.Format("{0:yyyy/MM/dd}", DateReceive));
                    cmd.Parameters.Add("@WarehouseID", Convert.ToInt32(WarehouseID));
                    cmd.CommandText = sSQL;

                    Int32 Batchno;
                    if (cmd.ExecuteScalar() == DBNull.Value)
                        Batchno = 1;
                    else
                        Batchno = ((Int32)cmd.ExecuteScalar()) + 1;

                    cmd.Parameters.Clear();

                    for (i = 0; i <= ShipName.Tables[0].Rows.Count - 1; i++)
                    {
                        DataRow dr = ShipName.Tables[0].Rows[i];
                        if (dr[0] != null)
                        {
                            cmd.CommandText = "Inventory_StockRelease_Add";
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@shipno", Convert.ToDecimal(dr[0].ToString()));
                            cmd.Parameters.Add("@SRDate", string.Format("{0:yyyy-MM-dd}", DateReceive));
                            cmd.Parameters.Add("@Batchno", Convert.ToInt32(Batchno));
                            cmd.Parameters.Add("@warehouseid", Convert.ToInt16(WarehouseID));
                            cmd.ExecuteNonQuery();
                            cmd.Parameters.Clear();
                        }
                    }

                    myTrans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    try
                    {
                        myTrans.Rollback();
                        throw ex;
                    }
                    catch (SqlException e)
                    {
                        if (myTrans.Connection != null)
                            return false;
                    }
                    return false;
                }
                finally
                {
                    if (cn.State != ConnectionState.Closed)
                        cn.Close();
                }
            }
        }
        #endregion

        #region India_Invoice
        internal override DataSet India_PrintBulkShipUpdate(DataSet myDs, System.Xml.XmlDocument BulkShip)
        {
            SqlConnection myConn = new SqlConnection(this.ConnectionString);
            myConn.Open();
            SqlCommand myCmd = new SqlCommand();
            SqlTransaction myTrans = myConn.BeginTransaction();
            myCmd.Connection = myConn;
            myCmd.Transaction = myTrans;
            int i;

            try
            {
                for (i = 0; i <= myDs.Tables[0].Rows.Count - 1; i++)
                {
                    DataRow dr = myDs.Tables[0].Rows[i];
                    myCmd.CommandText = "India_UpdateWMS_INDDetail";
                    myCmd.CommandType = CommandType.StoredProcedure;
                    myCmd.Parameters.Add("@InvoiceNo", dr["InvoiceNo"]);
                    myCmd.Parameters.Add("@ChallanNo", dr["ChallanNo"]);
                    myCmd.Parameters.Add("@IRID", dr["IRID"]);
                    myCmd.Parameters.Add("@IRNAME", dr["IRNAME"]);
                    myCmd.Parameters.Add("@Itemno", dr["Itemno"]);
                    myCmd.Parameters.Add("@ReceiptDate", dr["Recipitdate"]);
                    myCmd.Parameters.Add("@Prodcode", dr["Prodcode"]);
                    myCmd.Parameters.Add("@Prodname", dr["Prodname"]);
                    myCmd.Parameters.Add("@QTY", dr["Quantity"]);
                    myCmd.Parameters.Add("@Addr1", dr["Addr1"]);
                    myCmd.Parameters.Add("@Addr2", dr["Addr2"]);
                    myCmd.Parameters.Add("@City", dr["City"]);
                    myCmd.Parameters.Add("@ZipCode", dr["ZipCode"]);
                    myCmd.Parameters.Add("@State", dr["State"]);
                    myCmd.Parameters.Add("@CountryName", dr["CountryName"]);
                    myCmd.Parameters.Add("@ShipNo", dr["ShipNo"]);
                    myCmd.Parameters.Add("@ProductPrice", dr["ProductPrice"]);
                    myCmd.Parameters.Add("@ShipFEE", dr["ShipFee"]);
                    myCmd.Parameters.Add("@TaxPrice", dr["TaxPrice"]);
                    myCmd.Parameters.Add("@TaxRate", dr["TaxType"]);
                    myCmd.Parameters.Add("@Courier", dr["Courier"]);
                    myCmd.Parameters.Add("@AWBDate", DateTime.ParseExact(dr["awbDate"].ToString(), "yyyy-MM-dd", new System.Globalization.CultureInfo("en-US"), System.Globalization.DateTimeStyles.None));
                    myCmd.Parameters.Add("@AWB", dr["AWB"]);
                    myCmd.Parameters.Add("@HomeNo", dr["HomeNo"]);

                    myCmd.ExecuteNonQuery();
                    myCmd.Parameters.Clear();
                }

                myTrans.Commit();

                myCmd.CommandText = "India_GetWMS_INDDetail";
                myCmd.CommandType = CommandType.StoredProcedure;
                myCmd.Parameters.Add("@ShipList", BulkShip.InnerXml);
                DataSet myDs1 = new DataSet();
                myCmd.CommandTimeout = 6000;
                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                myDataAdapter.Fill(myDs1);
                return myDs1;


            }
            catch (Exception ex)
            {
                try
                {
                    myTrans.Rollback();
                }
                catch (Exception ex1)
                {
                    //ReturnMsg = ex.Message;
                    if (myTrans.Connection != null)
                        return null;
                }
                //ReturnMsg = ex.Message;
                return null;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }

        }

        internal override DataSet India_RePrintInvoice(System.Xml.XmlDocument BulkShip)
        {
            DataSet myDs = new DataSet();
            SqlConnection myConn = new SqlConnection(this.ConnectionString);
            myConn.Open();

            try
            {
                SqlCommand sqlstatement = new SqlCommand("Set ARITHABORT ON", myConn);
                sqlstatement.CommandType = CommandType.Text;
                sqlstatement.ExecuteNonQuery();

                SqlCommand myCmd = new SqlCommand("India_RePrintInvoice", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;
                myCmd.Parameters.Add("@ShipList", BulkShip.InnerXml);
                myCmd.CommandTimeout = 6000;
                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                myDataAdapter.Fill(myDs);
                return myDs;
            }
            catch (Exception ex)
            {
                myConn.Close();
                return null;
            }
            finally
            {
                myConn.Close();
            }

        }


        internal override DataSet India_PrintBulkShipAdd(System.Xml.XmlDocument BulkShip, string type)
        {
            DataSet myDs = new DataSet();
            SqlConnection myConn = new SqlConnection(this.ConnectionString);
            myConn.Open();

            try
            {
                SqlCommand sqlstatement = new SqlCommand("Set ARITHABORT ON", myConn);
                sqlstatement.CommandType = CommandType.Text;
                sqlstatement.ExecuteNonQuery();

                SqlCommand myCmd = new SqlCommand("India_Checking", myConn);
                myCmd.CommandType = CommandType.StoredProcedure;
                myCmd.Parameters.Add("@ShipList", BulkShip.InnerXml);
                myCmd.Parameters.Add("@Type", type.Trim());
                myCmd.CommandTimeout = 6000;
                SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
                myDataAdapter.Fill(myDs);
                return myDs;
            }
            catch (Exception ex)
            {
                myConn.Close();
                return null;
            }
            finally
            {
                myConn.Close();
            }

        }

        internal override Boolean India_BulkShipAdd(DataSet BulkShip, string DateReceive, string UserID, ref int BatchNo, ref string ReturnMsg)
        {
            SqlConnection myConn = new SqlConnection(this.ConnectionString);
            myConn.Open();
            SqlCommand myCmd = new SqlCommand();
            SqlTransaction myTrans = myConn.BeginTransaction();
            int i;
            long INID;
            string SQL;

            DataSet myDs = new DataSet();


            myCmd.Connection = myConn;
            myCmd.Transaction = myTrans;

            try
            {

                SQL = "SELECT  MAX(ImportBatchNo) FROM WMS_INDHEADER with(Nolock)"
                  + " WHERE CONVERT(VARCHAR(10), CreateDate, 111) = '" + DateReceive + "' ";
                myCmd.CommandText = SQL;
                if (myCmd.ExecuteScalar() == DBNull.Value)
                    BatchNo = 1;
                else
                    BatchNo = ((Int32)myCmd.ExecuteScalar()) + 1;

                myCmd.CommandText = "India_InvoiceHeaderAdd";
                myCmd.CommandType = CommandType.StoredProcedure;

                myCmd.Parameters.Add("@UserID", UserID);
                myCmd.Parameters.Add("@Importbathcno", BatchNo);

                INID = (long)myCmd.ExecuteScalar();

                myCmd.Parameters.Clear();


                for (i = 0; i <= BulkShip.Tables[0].Rows.Count - 1; i++)
                {
                    myCmd.CommandText = "India_InvoiceDetailAdd";
                    myCmd.CommandType = CommandType.StoredProcedure;

                    myCmd.Parameters.Add("@INID", INID);
                    DataRow dr = BulkShip.Tables[0].Rows[i];
                    if (dr["ShipNo"] == null)
                        myCmd.Parameters.Add("@ShipNo", 0);
                    else
                        myCmd.Parameters.Add("@ShipNo", Convert.ToDecimal(dr["ShipNo"]));
                    myCmd.Parameters.Add("@Importbathcno", BatchNo);

                    myCmd.ExecuteNonQuery();
                    myCmd.Parameters.Clear();
                }

                myTrans.Commit();

                return true;
            }
            catch (Exception ex)
            {
                try
                {
                    myTrans.Rollback();
                }
                catch (Exception ex1)
                {
                    ReturnMsg = ex.Message;
                    if (myTrans.Connection != null)
                        return false;
                }
                ReturnMsg = ex.Message;
                return false;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }

        }

        internal override Boolean India_BulkShipUpdate(DateTime DateReceive, int BatchNo, ref string ReturnMsg)
        {

            SqlConnection myConn = new SqlConnection(this.ConnectionString);
            myConn.Open();
            SqlCommand myCmd = new SqlCommand();
            SqlTransaction myTrans = myConn.BeginTransaction();
            int i;
            string SQL;

            myCmd.Connection = myConn;
            myCmd.Transaction = myTrans;
            try
            {

                myCmd.CommandText = "India_InvoiceUpdate";
                myCmd.CommandType = CommandType.StoredProcedure;
                myCmd.Parameters.Add("@Date", string.Format("{0:yyyy/MM/dd}", DateReceive));
                myCmd.Parameters.Add("@Importbatchno", BatchNo);
                myCmd.ExecuteNonQuery();
                myCmd.Parameters.Clear();

                myTrans.Commit();

                ReturnMsg = "Successful Upload !!";
                return true;
            }
            catch (Exception ex)
            {
                try
                {
                    myTrans.Rollback();
                }
                catch (Exception ex1)
                {
                    if (myTrans.Connection != null)
                        return false;
                }
                ReturnMsg = ex.Message;
                return false;
            }
            finally
            {
                if (myConn.State != ConnectionState.Closed)
                    myConn.Close();
            }
        }

        internal override DataSet India_Export(DateTime DateReceive, int BatchNo)
        {
            SqlConnection myConn = new SqlConnection(this.ConnectionString);
            string SQL;


            SQL = "Select b.shipno , InvoiceNo , ChallanNo from WMS_INDheader a with(nolock) "
                + " inner join WMS_INDDetail b with(nolock) on a.INID = b.INIDNo where Convert(varchar , a.[Createdate] , 111)  = @Date and "
                + " a.ImportBatchno = @ImportBatchno and isactive = 1 ";

            SqlCommand myCmd = new SqlCommand(SQL, myConn);

            myCmd.Parameters.Add("@ImportBatchno", BatchNo);
            myCmd.Parameters.Add("@Date", string.Format("{0:yyyy/MM/dd}", DateReceive));

            SqlDataAdapter myDataAdapter = new SqlDataAdapter(myCmd);
            DataSet myDs = new DataSet();

            myDataAdapter.Fill(myDs);
            return myDs;

        }
        #endregion

        #region Rep Office
        internal override string AddRHS(string RecipientName, string RecipientID, string remark, DateTime EPUDate, string UserID, string Country, DataSet OutTable, Int32 warehouseid)
        {
            SqlConnection myConn = new SqlConnection(this.ConnectionString);
            myConn.Open();
            SqlTransaction myTrans = myConn.BeginTransaction();
            SqlCommand myCmd = new SqlCommand();
            myCmd.Connection = myConn;
            myCmd.Transaction = myTrans;
            long RSID = 0;

            try
            {
                Int32 i;
                SqlParameter myPara;

                myCmd.CommandText = "Inventory_ROPHeaderAdd";
                myCmd.CommandType = CommandType.StoredProcedure;

                SqlParameter ParaRSID = new SqlParameter("@RSID", SqlDbType.BigInt);
                ParaRSID.Direction = ParameterDirection.Output;
                myCmd.Parameters.Add(ParaRSID);

                myPara = new SqlParameter("@RecipientName", SqlDbType.NVarChar, 100);
                myPara.Value = RecipientName;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@RecipientID", SqlDbType.VarChar, 50);
                myPara.Value = RecipientID;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@UserID", SqlDbType.VarChar, 20);
                myPara.Value = UserID;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@TypeID", SqlDbType.Char, 3);
                myPara.Value = "CPU";
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@Remark", SqlDbType.VarChar, 500);
                myPara.Value = remark;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@RSIDNo", SqlDbType.VarChar, 50);
                myPara.Value = GetMaxRISNo(Country);
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@Country", SqlDbType.VarChar, 3);
                myPara.Value = Country;
                myCmd.Parameters.Add(myPara);

                myPara = new SqlParameter("@Warehouseid", SqlDbType.Int);
                myPara.Value = warehouseid;
                myCmd.Parameters.Add(myPara);


                myCmd.ExecuteNonQuery();
                RSID = long.Parse(ParaRSID.Value.ToString());
                myCmd.Parameters.Clear();

                for (i = 0; i <= OutTable.Tables[0].Rows.Count - 1; i++)
                {
                    DataRow dr = OutTable.Tables[0].Rows[i];

                    decimal tmpShipNo = 0;
                    if (dr["Shipno"] != null)
                        tmpShipNo = Convert.ToDecimal(dr["Shipno"]);
                    else
                        tmpShipNo = 0;

                    myCmd.CommandText = "Inventory_ROPDetailAdd";
                    myCmd.CommandType = CommandType.StoredProcedure;

                    myPara = new SqlParameter("@RSID", SqlDbType.BigInt);
                    myPara.Value = RSID;
                    myCmd.Parameters.Add(myPara);

                    myPara = new SqlParameter("@TCO", SqlDbType.VarChar, 8);
                    myPara.Value = dr["IRID"].ToString();
                    myCmd.Parameters.Add(myPara);

                    myPara = new SqlParameter("@TCOName", SqlDbType.NVarChar, 200);
                    myPara.Value = dr["IRName"].ToString();
                    myCmd.Parameters.Add(myPara);

                    myPara = new SqlParameter("@TCExt", SqlDbType.Char, 3);
                    if (dr["TCExt"] == "&nbsp;")
                        myPara.Value = "";
                    else
                        myPara.Value = dr["tcext"].ToString();
                    myCmd.Parameters.Add(myPara);

                    myPara = new SqlParameter("@EarnType", SqlDbType.VarChar, 3);
                    myPara.Value = dr["Earntype"].ToString();
                    myCmd.Parameters.Add(myPara);


                    myPara = new SqlParameter("@CANNo", SqlDbType.VarChar, 50);
                    myPara.Value = dr["Canno"].ToString();
                    myCmd.Parameters.Add(myPara);

                    myPara = new SqlParameter("@Orderno", SqlDbType.Char, 10);
                    myPara.Value = dr["OrderNum"].ToString();
                    myCmd.Parameters.Add(myPara);

                    myPara = new SqlParameter("@ItemNo", SqlDbType.Int);
                    myPara.Value = Convert.ToInt32(dr["itemno"]);
                    myCmd.Parameters.Add(myPara);


                    myPara = new SqlParameter("@CountryCode", SqlDbType.NVarChar, 200);
                    myPara.Value = dr["Country"].ToString();
                    myCmd.Parameters.Add(myPara);

                    myPara = new SqlParameter("@Year", SqlDbType.Int);
                    myPara.Value = Convert.ToInt32(dr["Year"]);
                    myCmd.Parameters.Add(myPara);

                    myPara = new SqlParameter("@Week", SqlDbType.Int);
                    myPara.Value = Convert.ToInt32(dr["Week"]);
                    myCmd.Parameters.Add(myPara);

                    myPara = new SqlParameter("@Prodcode", SqlDbType.VarChar, 13);
                    myPara.Value = dr["ProdCode"].ToString();
                    myCmd.Parameters.Add(myPara);

                    myPara = new SqlParameter("@Description", SqlDbType.VarChar, 500);
                    myPara.Value = dr["ProdName"].ToString();
                    myCmd.Parameters.Add(myPara);

                    myPara = new SqlParameter("@EPUDate", SqlDbType.DateTime);
                    myPara.Value = EPUDate;
                    myCmd.Parameters.Add(myPara);

                    myPara = new SqlParameter("@ShipNo", SqlDbType.Decimal);
                    myPara.Value = tmpShipNo;
                    myCmd.Parameters.Add(myPara);

                    myPara = new SqlParameter("@UserID", SqlDbType.VarChar, 20);
                    myPara.Value = UserID;
                    myCmd.Parameters.Add(myPara);

                    myCmd.ExecuteNonQuery();
                    myCmd.Parameters.Clear();
                }
                myTrans.Commit();
                myConn.Close();
                return RSID.ToString();

            }
            catch (Exception ex)
            {
                try
                {
                    myTrans.Rollback();
                }
                catch (Exception e)
                {
                    //If Not myTrans.Connection Is Nothing Then
                    //    'An error was occurred while attempting to roll back the transaction !"
                    //End If
                }
                return "Record cannot be Added . Process Failed ." + ex.Message.ToString();
            }
            finally
            {
                myConn.Close();
            }
        }
        internal override string UpdateWMS_RopDetails_InActive(DataSet ds)
        {
            try
            {
                SqlConnection myConn = new SqlConnection(this.ConnectionString);
                myConn.Open();
                string SQL;
                for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                {
                    DataRow dr = ds.Tables[0].Rows[i];
                    SQL = "Update WMS_ROPDetails set isactive=0 where ShipNo=@ShipNo";
                    SqlCommand myCmd = new SqlCommand(SQL, myConn);
                    myCmd.Parameters.Add("@ShipNo", dr["ShipNo"].ToString());
                    myCmd.CommandType = CommandType.Text;
                    myCmd.ExecuteNonQuery();
                    myCmd.Parameters.Clear();
                }
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }


        }
        internal override string GetMaxRISNo(string CountryID)
        {
            SqlConnection myConn = new SqlConnection(this.ConnectionString);
            string SQL;

            SQL = "SELECT MAX(RSIDNo) FROM WMS_ROPHeader with(nolock)"
                   + " WHERE Country  = @CountryID "
                    + " AND CONVERT(varchar, CreateDate, 111) = @Date ";
            SqlCommand myCmd = new SqlCommand(SQL, myConn);
            myCmd.Parameters.Add("@CountryID", CountryID.Trim());
            myCmd.Parameters.Add("@Date", string.Format("{0:yyyy/MM/dd}", DateTime.Now.Date));
            myCmd.CommandType = CommandType.Text;
            myConn.Open();

            string RISNo;
            if (myCmd.ExecuteScalar() == DBNull.Value)
                RISNo = "";
            else
                RISNo = myCmd.ExecuteScalar().ToString();

            myConn.Close();

            if (RISNo == "")
                return string.Format("{0:yyyyMMdd}", DateTime.Now.Date) + "-001";
            else
            {
                long tmpROISNo;
                tmpROISNo = long.Parse(RISNo.Substring(RISNo.Length - 3, 3));
                return string.Format("{0:yyyyMMdd}", DateTime.Now.Date) + "-" + StrDup(3 - (tmpROISNo + 1).ToString().Length, "0") + (tmpROISNo + 1).ToString();
            }

        }

        public string StrDup(int i, string s)
        {
            string ret = "";
            for (int j = 1; j <= i; j++)
                ret += s;
            return ret;
        }
        #endregion

        #region methods for wms_SubContract
        internal override SubContractDetails.ListSubContractDetails GetSubContractOrderLines(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_SubContract.OrderLineID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_SubContract WITH(NOLOCK)) AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetSubContractOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        internal override int GetSubContractOrderLinesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_SubContract WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all OrderLineDetails by OrderHeaderID
        /// </summary>
        internal override SubContractDetails.ListSubContractDetails GetSubContractOrderLinesOrderHeaderID(Int64 orderheaderid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_SubContract.OrderLineID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_SubContract WITH(NOLOCK) where orderheaderid = @OrderHeaderID)"
                    + " AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderheaderid;

                cn.Open();
                return this.GetSubContractOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderLineDetails by OrderHeaderID
        /// </summary>
        internal override int GetSubContractOrderLinesOrderHeaderIDCount(Int64 orderheaderid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_SubContract WITH(NOLOCK) where orderheaderid = @orderheaderid"), cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderheaderid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all OrderLineDetails filtered by id
        /// </summary>
        internal override SubContractDetails GetSubContractOrderLineByID(Int64 orderLineID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_SubContract WITH(NOLOCK) WHERE orderLineID = @OrderLineID", cn);
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetSubContractOrderLineFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a OrderLineDetails
        /// </summary>
        internal override int InsertSubContractOrderLine(SubContractDetails wMS_SubContract)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("insert into [WMS_SubContract] ([OrderHeaderID],[OrderLineID],[PONo],[ItemNoOfPO], [ProductID],[ProdReqQty],[ProdRecIssueQty],[OutProdDesc],[CreateUser],[CreateDate],[UpdateUser],[UpdateDate],[IsActive]) Values (@OrderHeaderID,@OrderLineID,@PONo,@ItemNoOfPO, @ProductID,@ProdReqQty,@ProdRecQty,@OutProdDesc,@CreateUser,@CreateDate,@UpdateUser,@UpdateDate,@IsActive)", cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)wMS_SubContract.OrderHeaderID ?? DBNull.Value;
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = (object)wMS_SubContract.OrderLineID ?? DBNull.Value;
                cmd.Parameters.Add("@PONo", SqlDbType.VarChar).Value = (object)wMS_SubContract.PONo ?? DBNull.Value;
                cmd.Parameters.Add("@ItemNoOfPO", SqlDbType.Decimal).Value = (object)wMS_SubContract.ItemNoOfPO ?? DBNull.Value;
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = (object)wMS_SubContract.ProductID ?? DBNull.Value;
                cmd.Parameters.Add("@ProdReqQty", SqlDbType.Decimal).Value = (object)wMS_SubContract.ProdReqQty ?? DBNull.Value;
                cmd.Parameters.Add("@ProdRecQty", SqlDbType.Decimal).Value = (object)wMS_SubContract.ProdRecQty ?? DBNull.Value;
                cmd.Parameters.Add("@OutProdDesc", SqlDbType.VarChar).Value = (object)wMS_SubContract.OutProdDesc ?? DBNull.Value;
                cmd.Parameters.Add("@IsActive", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@CreateUser", SqlDbType.BigInt).Value = (object)wMS_SubContract.CreateUser ?? DBNull.Value;
                cmd.Parameters.Add("@UpdateUser", SqlDbType.BigInt).Value = (object)wMS_SubContract.UpdateUser ?? DBNull.Value;
                cmd.Parameters.Add("@CreateDate", SqlDbType.DateTime).Value = DateTime.Now;
                cmd.Parameters.Add("@UpdateDate", SqlDbType.DateTime).Value = (object)wMS_SubContract.UpdateDate ?? DBNull.Value;


                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        internal override bool DeleteSubContractOrderHeaderID(long orderheaderid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("delete from wms_SubContract where orderheaderid=@orderheaderid", cn);
                cmd.Parameters.Add("@orderheaderid", SqlDbType.BigInt).Value = orderheaderid;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret > 0;
            }
        }


        /// <summary>
        /// Update a OrderLineDetails
        /// </summary>
        internal override bool UpdateSubContractOrderLine(SubContractDetails wMS_SubContract)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_SubContract SET OrderHeaderID = @OrderHeaderID, ProductID = @ProductID,ProdReqQty = @ProdReqQty, ProdRecIssueQty=@ProdRecQty, OutProdDesc=@OutProdDesc, PONo=@PONo, ItemNoOfPO=@ItemNoOfPO, UpdateUser=@UpdateUser, UpdateDate=@UpdateDate WHERE orderLineID = @OrderLineID", cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)wMS_SubContract.OrderHeaderID ?? DBNull.Value;
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = (object)wMS_SubContract.OrderLineID ?? DBNull.Value;
                cmd.Parameters.Add("@PONo", SqlDbType.VarChar).Value = (object)wMS_SubContract.PONo ?? DBNull.Value;
                cmd.Parameters.Add("@ItemNoOfPO", SqlDbType.Decimal).Value = (object)wMS_SubContract.ItemNoOfPO ?? DBNull.Value;
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = (object)wMS_SubContract.ProductID ?? DBNull.Value;
                cmd.Parameters.Add("@ProdReqQty", SqlDbType.Decimal).Value = (object)wMS_SubContract.ProdReqQty ?? DBNull.Value;
                cmd.Parameters.Add("@ProdRecQty", SqlDbType.Decimal).Value = (object)wMS_SubContract.ProdRecQty ?? DBNull.Value;
                cmd.Parameters.Add("@OutProdDesc", SqlDbType.VarChar).Value = (object)wMS_SubContract.OutProdDesc ?? DBNull.Value;
                cmd.Parameters.Add("@UpdateUser", SqlDbType.BigInt).Value = (object)wMS_SubContract.UpdateUser ?? DBNull.Value;
                cmd.Parameters.Add("@UpdateDate", SqlDbType.DateTime).Value = DateTime.Now;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }


        #endregion

        # region methods for wms_LMIDLINK1,2
        internal override LMIDLink1Details.ListLMIDLink1Details GetLMIDLink1ByParentLMID(string LMIDParent, Int64 orderLineID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string strSQL = "select * from WMS_SubContract_GoodReceive_LMIDLink1 where LMIDParent=@LMIDParent and OrderLineID=@orderLineID";
                SqlCommand cmd = new SqlCommand(strSQL, cn);
                cmd.Parameters.Add("@LMIDParent", SqlDbType.VarChar).Value = LMIDParent;
                cmd.Parameters.Add("@orderLineID", SqlDbType.BigInt).Value = orderLineID;
                cn.Open();
                return this.GetLMIDLink1CollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override LMIDLink2Details.ListLMIDLink2Details GetLMIDLink2ByParentLMID(int whichtable, string LMIDParent, Int64 orderLineID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string strSQL = "";
                if (whichtable == 2)
                    strSQL = "select * from WMS_SubContract_GoodsReceive_LMIDLink2 where LMIDParent=@LMIDParent and OrderLineID=@orderLineID";
                else
                    strSQL = "select * from WMS_SubContract_GoodsReceive_LMIDLink3 where LMIDParent=@LMIDParent and OrderLineID=@orderLineID";

                SqlCommand cmd = new SqlCommand(strSQL, cn);
                cmd.Parameters.Add("@LMIDParent", SqlDbType.VarChar).Value = LMIDParent;
                cmd.Parameters.Add("@orderLineID", SqlDbType.BigInt).Value = orderLineID;
                cn.Open();
                return this.GetLMIDLink2CollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override DataSet GetLMIDLink1ByBatchNo(string BatchNo)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string strSQL = "select convert(varchar(10), createdate, 111) as IssueDate, " +
                "convert(varchar(20), a.PONo) as PONo, " +
                "c.productdesc + '(' + c.productid + ')' as Product , " +
                "convert(varchar(13), a.childqty) as IssueQty, " +
                "b.batchno + '#CancelQty:' + convert(varchar(13), a.CancelQty) as BatchNo " +
                "from " +
                "WMS_SubContract_GoodReceive_LMIDLink1 a  with(nolock)  " +
                "inner join wms_inventory b   with(nolock) " +
                "on a.LMIDChild=b.LMID " +
                "inner join wms_productsuppliment c " +
                "on a.childid=c.productsupplimentid " +
                "where b.BatchNo=@BatchNo order by a.createdate desc";
                SqlCommand cmd = new SqlCommand(strSQL, cn);
                cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = BatchNo;
                cn.Open();
                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                da.Fill(ds);
                return ds;
            }
        }

        internal override DataSet GetLMIDLink1ByProduct(Int64 Product, DateTime datefrom, DateTime dateto)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string strSQL = "select convert(varchar(10), createdate, 111) as IssueDate, " +
                "convert(varchar(20), a.PONo) as PONo, " +
                "c.productdesc + '(' + c.productid + ')' as Product , " +
                "convert(varchar(13), a.childqty) as IssueQty, " +
                "b.batchno  + '#CancelQty:' + convert(varchar(13), a.CancelQty) as BatchNo " +
                "from " +
                "WMS_SubContract_GoodReceive_LMIDLink1 a  with(nolock) " +
                "inner join wms_inventory b with(nolock)  " +
                "on a.LMIDChild=b.LMID " +
                "inner join wms_productsuppliment c " +
                "on a.childid=c.productsupplimentid " +
                "where a.parentid=@ProductSupplimentID " +
                "and a.createdate between @datefrom and @dateto  order by a.createdate desc";
                SqlCommand cmd = new SqlCommand(strSQL, cn);
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = Product;
                cmd.Parameters.Add("@datefrom", SqlDbType.DateTime).Value = datefrom;
                cmd.Parameters.Add("@dateto", SqlDbType.DateTime).Value = dateto;
                cn.Open();
                DataSet ds = new DataSet();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                da.Fill(ds);
                return ds;
            }
        }

        internal override int InsertLMIDLink1(LMIDLink1Details temp)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string strSQL = "Insert into WMS_SubContract_GoodReceive_LMIDLink1 ( " +
                "OrderHeaderID,OrderLineID,PONo,ItemNoOfPO,LMIDParent " +
                ",ParentID,ParentQty,LMIDChild,ChildID,ChildQty " +
                ",BomQty,LMIDAltChild,AltChildID,AltChildQty,AltBomQty, CreateDate, CancelQty) " +
                "Values (@OrderHeaderID,@OrderLineID,@PONo,@ItemNoOfPO,@LMIDParent " +
                ",@ParentID,@ParentQty,@LMIDChild,@ChildID,@ChildQty " +
                ",@BomQty,@LMIDAltChild,@AltChildID,@AltChildQty,@AltBomQty, getdate(), 0)";
                SqlCommand cmd = new SqlCommand(strSQL, cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)temp.OrderHeaderID ?? DBNull.Value;
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = (object)temp.OrderLineID ?? DBNull.Value;
                cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = (object)temp.PONo ?? DBNull.Value;
                cmd.Parameters.Add("@ItemNoOfPO", SqlDbType.Decimal).Value = (object)temp.ItemNoOfPO ?? DBNull.Value;
                cmd.Parameters.Add("@LMIDParent", SqlDbType.VarChar).Value = (object)temp.LMIDParent ?? DBNull.Value;
                cmd.Parameters.Add("@ParentID", SqlDbType.BigInt).Value = (object)temp.ParentID ?? DBNull.Value;
                cmd.Parameters.Add("@ParentQty", SqlDbType.Int).Value = (object)temp.ParentQty ?? DBNull.Value;
                cmd.Parameters.Add("@LMIDChild", SqlDbType.VarChar).Value = (object)temp.LMIDChild ?? DBNull.Value;
                cmd.Parameters.Add("@ChildID", SqlDbType.BigInt).Value = (object)temp.ChildID ?? DBNull.Value;
                cmd.Parameters.Add("@ChildQty", SqlDbType.Int).Value = (object)temp.ChildQty ?? DBNull.Value;
                cmd.Parameters.Add("@BomQty", SqlDbType.Int).Value = (object)temp.BomQty ?? DBNull.Value;
                cmd.Parameters.Add("@LMIDAltChild", SqlDbType.VarChar).Value = (object)temp.LMIDAltChild ?? DBNull.Value;
                cmd.Parameters.Add("@AltChildID", SqlDbType.BigInt).Value = (object)temp.AltChildID ?? DBNull.Value;
                cmd.Parameters.Add("@AltChildQty", SqlDbType.Int).Value = (object)temp.AltChildQty ?? DBNull.Value;
                cmd.Parameters.Add("@AltBomQty", SqlDbType.Int).Value = (object)temp.AltBomQty ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        internal override int UpdateCancelQty(Int64 ID, int CancelQty)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string strSQL = "update WMS_SubContract_GoodReceive_LMIDLink1 set CancelQty=@CancelQty, CreateDate=getdate() " +
                    " where ID=@ID";
                SqlCommand cmd = new SqlCommand(strSQL, cn);
                cmd.Parameters.Add("@ID", SqlDbType.BigInt).Value = ID;
                cmd.Parameters.Add("@CancelQty", SqlDbType.Int).Value = CancelQty;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        internal override int InsertLMIDLink2(int whichtable, LMIDLink2Details temp)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string strSQL = "";
                if (whichtable == 2)
                    strSQL = "Insert into WMS_SubContract_GoodsReceive_LMIDLink2 ( " +
                    "OrderHeaderID,OrderLineID,PONo,ItemNoOfPO,LMIDParent " +
                    ",ParentID,ParentQty,LMIDChild,ChildID,ChildQty) " +
                    "Values (@OrderHeaderID,@OrderLineID,@PONo,@ItemNoOfPO,@LMIDParent " +
                    ",@ParentID,@ParentQty,@LMIDChild,@ChildID,@ChildQty)";
                else
                    strSQL = "Insert into WMS_SubContract_GoodsReceive_LMIDLink3 ( " +
                    "OrderHeaderID,OrderLineID,PONo,ItemNoOfPO,LMIDParent " +
                    ",ParentID,ParentQty,LMIDChild,ChildID,ChildQty) " +
                    "Values (@OrderHeaderID,@OrderLineID,@PONo,@ItemNoOfPO,@LMIDParent " +
                    ",@ParentID,@ParentQty,@LMIDChild,@ChildID,@ChildQty)";
                SqlCommand cmd = new SqlCommand(strSQL, cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)temp.OrderHeaderID ?? DBNull.Value;
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = (object)temp.OrderLineID ?? DBNull.Value;
                cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = (object)temp.PONo ?? DBNull.Value;
                cmd.Parameters.Add("@ItemNoOfPO", SqlDbType.Decimal).Value = (object)temp.ItemNoOfPO ?? DBNull.Value;
                cmd.Parameters.Add("@LMIDParent", SqlDbType.VarChar).Value = (object)temp.LMIDParent ?? DBNull.Value;
                cmd.Parameters.Add("@ParentID", SqlDbType.BigInt).Value = (object)temp.ParentID ?? DBNull.Value;
                cmd.Parameters.Add("@ParentQty", SqlDbType.Int).Value = (object)temp.ParentQty ?? DBNull.Value;
                cmd.Parameters.Add("@LMIDChild", SqlDbType.VarChar).Value = (object)temp.LMIDChild ?? DBNull.Value;
                cmd.Parameters.Add("@ChildID", SqlDbType.BigInt).Value = (object)temp.ChildID ?? DBNull.Value;
                cmd.Parameters.Add("@ChildQty", SqlDbType.Int).Value = (object)temp.ChildQty ?? DBNull.Value;
                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }
        #endregion

        #region methods for wms_SubContractSubProduct
        internal override SubContractSubProductDetails.ListSubContractSubProductDetails GetSubContractSubProductOrderLines(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_SubContractSubProduct.OrderLineID ASC");
                SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
                + "AS RowNum FROM WMS_SubContractSubProduct WITH(NOLOCK)) AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cn.Open();
                return this.GetSubContractSubProductOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        /// <summary>
        /// Returns the total number of OrderLine
        /// </summary>
        internal override int GetSubContractSubProductOrderLinesCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM WMS_SubContractSubProduct WITH(NOLOCK)", cn);
                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #region parent based

        /// <summary>
        ///  Returns a collection with all OrderLineDetails by OrderHeaderID
        /// </summary>
        internal override SubContractSubProductDetails.ListSubContractSubProductDetails GetSubContractSubProductOrderLinesOrderHeaderID(Int64 orderheaderid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_SubContractSubProduct.OrderLineID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_SubContractSubProduct WITH(NOLOCK) where orderheaderid = @OrderHeaderID)"
                    + " AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderheaderid;

                cn.Open();
                return this.GetSubContractSubProductOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override SubContractSubProductDetails.ListSubContractSubProductDetails GetSubContractSubProductOrderLinesOrderLineID(Int64 orderlineid, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_SubContractSubProduct.OrderLineID ASC");
                string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                    + " AS RowNum FROM WMS_SubContractSubProduct WITH(NOLOCK) where orderlineid = @OrderLineID)"
                    + " AS AllOrderLine WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderlineid;

                cn.Open();
                return this.GetSubContractSubProductOrderLineCollectionFromReader(ExecuteReader(cmd));
            }
        }
        /// <summary>
        /// Returns the total number of OrderLineDetails by OrderHeaderID
        /// </summary>
        internal override int GetSubContractSubProductOrderLinesOrderHeaderIDCount(Int64 orderheaderid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_SubContractSubProduct WITH(NOLOCK) where orderheaderid = @orderheaderid"), cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderheaderid;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }


        #endregion

        #region many to many
        #endregion

        #region index based
        #endregion

        /// <summary>
        /// Returns a collection with all OrderLineDetails filtered by id
        /// </summary>
        internal override SubContractSubProductDetails GetSubContractSubProductOrderLineByID(Int64 orderLineID, Int64 subProductID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_SubContractSubProduct WITH(NOLOCK) WHERE orderLineID = @OrderLineID and subProductID=@SubProductID", cn);
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;
                cmd.Parameters.Add("@SubProductID", SqlDbType.BigInt).Value = subProductID;
                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return this.GetSubContractSubProductOrderLineFromReader(reader);
                }
                else
                {
                    return null;
                }
            }
        }

        /// <summary>
        /// Insert a OrderLineDetails
        /// </summary>
        internal override int InsertSubContractSubProductOrderLine(SubContractSubProductDetails wMS_SubContract)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("insert into [WMS_SubContractSubProduct] ([OrderHeaderID],[OrderLineID],[PONo],[ItemNoOfPO], [SubProductID],[SubProdReqQty],[SubProdRecIssueQty],[OutSubProdDesc],[CreateUser],[CreateDate],[UpdateUser],[UpdateDate],[IsActive], AltProductID, AltQty) Values (@OrderHeaderID,@OrderLineID,@PONo,@ItemNoOfPO,@SubProductID,@SubProdReqQty,@SubProdRecQty,@OutSubProdDesc,@CreateUser,@CreateDate,@UpdateUser,@UpdateDate,@IsActive,@AltProductID,@AltQty)", cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)wMS_SubContract.OrderHeaderID ?? DBNull.Value;
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = (object)wMS_SubContract.OrderLineID ?? DBNull.Value;
                cmd.Parameters.Add("@PONo", SqlDbType.VarChar).Value = (object)wMS_SubContract.PONo ?? DBNull.Value;
                cmd.Parameters.Add("@ItemNoOfPO", SqlDbType.Decimal).Value = (object)wMS_SubContract.ItemNoOfPO ?? DBNull.Value;
                cmd.Parameters.Add("@SubProductID", SqlDbType.BigInt).Value = (object)wMS_SubContract.SubProductID ?? DBNull.Value;
                cmd.Parameters.Add("@SubProdReqQty", SqlDbType.Decimal).Value = (object)wMS_SubContract.SubProdReqQty ?? DBNull.Value;
                cmd.Parameters.Add("@SubProdRecQty", SqlDbType.Decimal).Value = (object)wMS_SubContract.SubProdRecQty ?? DBNull.Value;
                cmd.Parameters.Add("@OutSubProdDesc", SqlDbType.VarChar).Value = (object)wMS_SubContract.OutSubProdDesc ?? DBNull.Value;
                cmd.Parameters.Add("@IsActive", SqlDbType.Int).Value = 1;
                cmd.Parameters.Add("@CreateUser", SqlDbType.BigInt).Value = (object)wMS_SubContract.CreateUser ?? DBNull.Value;
                cmd.Parameters.Add("@UpdateUser", SqlDbType.BigInt).Value = (object)wMS_SubContract.UpdateUser ?? DBNull.Value;
                cmd.Parameters.Add("@CreateDate", SqlDbType.DateTime).Value = DateTime.Now;
                cmd.Parameters.Add("@UpdateDate", SqlDbType.DateTime).Value = (object)wMS_SubContract.UpdateDate ?? DBNull.Value;
                cmd.Parameters.Add("@AltProductID", SqlDbType.BigInt).Value = (object)wMS_SubContract.AltProductID ?? DBNull.Value;
                cmd.Parameters.Add("@AltQty", SqlDbType.Int).Value = (object)wMS_SubContract.AltQty ?? DBNull.Value;

                cn.Open();

                int ret = Convert.ToInt32(this.ExecuteScalar(cmd));
                return ret;
            }
        }

        internal override bool DeleteSubContractSubProductOrderHeaderID(long orderheaderid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("delete from wms_SubContractSubProduct where orderheaderid=@orderheaderid", cn);
                cmd.Parameters.Add("@orderheaderid", SqlDbType.BigInt).Value = orderheaderid;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret > 0;
            }
        }


        /// <summary>
        /// Update a OrderLineDetails
        /// </summary>
        internal override bool UpdateSubContractSubProductOrderLine(SubContractSubProductDetails wMS_SubContract1)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_SubContractSubProduct SET OrderHeaderID = @OrderHeaderID, SubProdReqQty = @SubProdReqQty, SubProdRecIssueQty=@SubProdRecQty, OutSubProdDesc=@OutSubProdDesc, PONo=@PONo, UpdateUser=@UpdateUser, UpdateDate=@UpdateDate, ItemNoOfPO=@ItemNoOfPO, AltProductID=@AltProductID, AltQty=@AltQty WHERE orderLineID = @OrderLineID and SubProductID = @SubProductID", cn);
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)wMS_SubContract1.OrderHeaderID ?? DBNull.Value;
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = (object)wMS_SubContract1.OrderLineID ?? DBNull.Value;
                cmd.Parameters.Add("@PONo", SqlDbType.VarChar).Value = (object)wMS_SubContract1.PONo ?? DBNull.Value;
                cmd.Parameters.Add("@ItemNoOfPO", SqlDbType.Decimal).Value = (object)wMS_SubContract1.ItemNoOfPO ?? DBNull.Value;
                cmd.Parameters.Add("@SubProductID", SqlDbType.BigInt).Value = (object)wMS_SubContract1.SubProductID ?? DBNull.Value;
                cmd.Parameters.Add("@SubProdReqQty", SqlDbType.Decimal).Value = (object)wMS_SubContract1.SubProdReqQty ?? DBNull.Value;
                cmd.Parameters.Add("@SubProdRecQty", SqlDbType.Decimal).Value = (object)wMS_SubContract1.SubProdRecQty ?? DBNull.Value;
                cmd.Parameters.Add("@OutSubProdDesc", SqlDbType.VarChar).Value = (object)wMS_SubContract1.OutSubProdDesc ?? DBNull.Value;
                cmd.Parameters.Add("@UpdateUser", SqlDbType.BigInt).Value = (object)wMS_SubContract1.UpdateUser ?? DBNull.Value;
                cmd.Parameters.Add("@UpdateDate", SqlDbType.DateTime).Value = DateTime.Now;
                cmd.Parameters.Add("@AltProductID", SqlDbType.BigInt).Value = (object)wMS_SubContract1.AltProductID ?? DBNull.Value;
                cmd.Parameters.Add("@AltQty", SqlDbType.Int).Value = (object)wMS_SubContract1.AltQty ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }


        #endregion
        internal override BOMDetails.ListBOMDetails GetBOMsPOLevel1(long orderlineid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLString = "select b.subproductid as ProductID, a.productid as AssemblyID, ";
                SQLString += "Convert(int, b.subprodreqqty/(a.prodreqqty*b.altqty)) as Qty, 1 as rootqty, 1 as level, '' as path, ";
                SQLString += " getdate() as updateddate from wms_subcontract a with(nolock) inner join ";
                SQLString += " wms_subcontractsubproduct b with(nolock) ";
                SQLString += " on a.orderlineid=b.orderlineid where a.orderlineid=@OrderLineID";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderlineid;

                cn.Open();
                return this.GetBOMCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override long? GetOrderLineIDByPONo(string PONo, decimal ItemNoOfPO)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT orderlineid FROM WMS_OrderLine WITH(NOLOCK) where ParentID is null and PONo= @PONo and ItemNoOfPO=@ItemNoOfPO", cn);
                cn.Open();
                cmd.Parameters.Add("@PONo", SqlDbType.VarChar).Value = PONo;
                cmd.Parameters.Add("@ItemNoOfPO", SqlDbType.Decimal).Value = ItemNoOfPO;
                return (long?)this.ExecuteScalar(cmd);
            }
        }

        internal override string getBatchNoFromRSID(Int32 RSID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string strSql = "select a.Country + '-' + a.RSIDNo as RSNo from WMS_ROPHeader a with(nolock) inner join ";
                strSql += " WMS_ROPDetails b  with(nolock) on a.RSID = b.RSID   where a.RSID =  @RSID ";
                strSql += " and b.isactive = 1 ";
                SqlCommand cmd = new SqlCommand(strSql, cn);
                cn.Open();
                cmd.Parameters.Add("@RSID", SqlDbType.Int).Value = RSID;
                return this.ExecuteScalar(cmd).ToString();
            }
        }
        //Utility
        private object ConvertValueIntoDBFormat(string value)
        {
            return string.IsNullOrEmpty(value) ? DBNull.Value : (object)value;
        }

        private object ConvertValueIntoDBFormat(decimal? obj)
        {
            return obj.HasValue ? (object)obj.Value : DBNull.Value;
        }

        private object ConvertValueIntoDBFormat(DateTime? obj)
        {
            return obj.HasValue ? (object)obj.Value : DBNull.Value;
        }

        internal override string Test(Int64 PONo)
        {
            using (SqlConnection connection = new SqlConnection(this.ConnectionString))
            {
                SqlCommand command = new SqlCommand("SP_MySap_PO", connection);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter po = command.Parameters.Add("@PONo", SqlDbType.BigInt);
                po.Value = PONo;

                SqlParameter result = command.Parameters.Add("@result", SqlDbType.VarChar, 200);
                result.Value = "";
                result.Direction = ParameterDirection.Output;

                connection.Open();
                command.ExecuteNonQuery();
                return result.Value.ToString();
            }

        }

        // added by raymond chiu on 2010-03-23 for alternative bom

        internal override ALTBOMDetails.ListALTBOMDetails GetALTBOMs(string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                //string SQLOrderBy = string.Format("SELECT ProductID, AssemblyID, Qty, 1 as RootQty, 0 as [Level], '' as [Path], UpdateDate as UpdatedDate, UpdatedBy as UserID, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ALTBOM.ProductID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM WMS_ALTBOM WITH(NOLOCK) where  isActive=1 )"
                //    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                //SqlCommand cmd = new SqlCommand(SQLString, cn);
                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                //cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);

                //cn.Open();
                //return this.GetALTBOMCollectionFromReader(ExecuteReader(cmd));
                return null;
            }
        }

        internal override ALTPOBOMDetails.ListALTPOBOMDetails GetAltBomByOrderlineID(long orderlineid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLString = "SELECT orderlineid, subproductid, altproductid, altqty from wms_subcontractsubproduct with(nolock)  where orderlineid=@OrderLineID";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderlineid;

                cn.Open();
                return this.GetALTPOBOMCollectionFromReader(ExecuteReader(cmd));
            }
        }

        internal override int GetAltProductIDCount(long altProductID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                string SQLString = "SELECT count(*) from wms_subcontractsubproduct with(nolock)  where AltProductID=@altproductid";

                SqlCommand cmd = new SqlCommand(SQLString, cn);
                cmd.Parameters.Add("@altproductid", SqlDbType.BigInt).Value = altProductID;

                cn.Open();
                return (int)this.ExecuteScalar(cmd);
            }
        }

        internal override int GetALTBOMsCount()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                //SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ALTBOM WITH(NOLOCK) where  isActive=1 "), cn);
                //cn.Open();
                //return (int)this.ExecuteScalar(cmd);
                return 0;
            }
        }

        internal override ALTBOMDetails.ListALTBOMDetails GetALTBOMsAssemblyID(Int64 productSupplimentID, string sortExpression, int pageIndex, int pageSize)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                //string SQLOrderBy = string.Format("SELECT ProductID, AssemblyID, Qty, 1 as RootQty, 0 as [Level], '' as [Path], UpdateDate as UpdatedDate, UpdatedBy as UserID, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "WMS_ALTBOM.ProductID ASC");
                //string SQLString = "SELECT TOP(@End) * FROM (" + SQLOrderBy + ") "
                //    + " AS RowNum FROM WMS_ALTBOM with(nolock) where  isActive=1 and assemblyid=@AssemblyID )"
                //    + " AS AllBOM WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC";

                //SqlCommand cmd = new SqlCommand(SQLString, cn);
                //cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
                //cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
                //cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = productSupplimentID;

                //cn.Open();
                //return this.GetALTBOMCollectionFromReader(ExecuteReader(cmd));
                return null;
            }
        }


        internal override int GetALTBOMsAssemblyIDCount(Int64 assemblyid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                //SqlCommand cmd = new SqlCommand(string.Format("SELECT COUNT(*) FROM WMS_ALTBOM with(nolock) where isActive=1 and assemblyid=@AssemblyID"), cn);
                //cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyid;

                //cn.Open();
                //return (int)this.ExecuteScalar(cmd);
                return 0;
            }
        }

        internal override int InsertALTBOM(ALTBOMDetails wMS_BOM)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("INSERT INTO WMS_ALTBOM (ProductID, AssemblyID, Qty, CreateDate, CreatedBy, UpdateDate, UpdatedBy, isActive) VALUES (@ProductID, @AssemblyID, @Qty, @UpdatedDate, @UpdatedBy,@UpdatedDate, @UpdatedBy,1)", cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = wMS_BOM.ProductID;
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = (object)wMS_BOM.AssemblyID ?? DBNull.Value;
                cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = wMS_BOM.Qty;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_BOM.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.BigInt).Value = (object)wMS_BOM.UserID ?? DBNull.Value;
                cn.Open();

                int ret = this.ExecuteNonQuery(cmd);
                return ret;
            }
        }

        internal override bool UpdateALTBOM(ALTBOMDetails wMS_BOM)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_ALTBOM SET Qty = @Qty, UpdateDate=@UpdatedDate, UpdatedBy=@UpdatedBy  WHERE productID = @ProductID AND AssemblyID = @AssemblyID", cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = wMS_BOM.ProductID;
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = (object)wMS_BOM.AssemblyID ?? DBNull.Value;
                cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = wMS_BOM.Qty;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)wMS_BOM.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.BigInt).Value = (object)wMS_BOM.UserID ?? DBNull.Value;
                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        internal override bool DeleteALTBOM(Int64 productID, Int64 assemblyID)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("Update WMS_ALTBOM set isActive=0 WHERE productID = @ProductID AND AssemblyID=@AssemblyID", cn);
                cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productID;
                cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyID;

                cn.Open();
                int ret = this.ExecuteNonQuery(cmd);
                return ret == 1;
            }
        }

        internal override ALTBOMDetails GetALTBOMByID(Int64 productID, Int64 assemblyid)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                //SqlCommand cmd = new SqlCommand("SELECT ProductID, AssemblyID, Qty, 1 as RootQty, 0 as [Level], '' as [Path], UpdateDate as UpdatedDate, UpdatedBy as UserID FROM WMS_ALTBOM WITH(NOLOCK) WHERE productID = @ProductID   AND assemblyid = @AssemblyID and isactive=1", cn);
                //cmd.Parameters.Add("@ProductID", SqlDbType.BigInt).Value = productID;
                //cmd.Parameters.Add("@AssemblyID", SqlDbType.BigInt).Value = assemblyid;


                //cn.Open();
                //IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                //if (reader.Read())
                //{
                //    return this.GetALTBOMFromReader(reader);
                //}
                //else
                //{
                return null;
                //}
            }
        }
        //--------------------------------------------------------------------
    }
}