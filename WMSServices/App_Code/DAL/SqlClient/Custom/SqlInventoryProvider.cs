//--------------------------------------------------------------------------------
// <Customization> 
//     Created: Tuesday October 21, 2008  
//
//     This file can be used to save custom user code and 
//     won't be over-written in subsequent runs if renamed 
//     from SqlInventoryProvider.txt 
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
using System.Data.SqlClient;
using QI.DAL.Entity;
using QI.DAL.Provider;

namespace QI.DAL.SqlClient.Inventory
{
    internal partial class DataProvider : InventoryProvider
    {
        #region user content
        // just rename this file to SqlInventoryProvider.cs and you're away
        // this would probably contain the override methods as defined in your custom provider file.
        #endregion

        internal override ProdCombinationDetails.ListProdCombinationDetails GetProdCombinationByMainProdCode(string prodCode, string sortExpression, int pageIndex, int pageSize)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    string SQLOrderBy = string.Format("SELECT *, ROW_NUMBER() OVER (ORDER BY {0}", sortExpression != "" ? sortExpression : "ProdCombination.ProdCode, ProdCombination.SubProdCode ASC");
            //    SqlCommand cmd = new SqlCommand("SELECT * FROM (" + SQLOrderBy + ") "
            //    + "AS RowNum FROM ProdCombination WITH(NOLOCK) WHERE prodCode = @ProdCode AND subProdCode <> prodCode ) AS AllProdCombination WHERE RowNum BETWEEN @Start AND @End ORDER BY RowNum ASC", cn);
            //    cmd.Parameters.Add("@Start", SqlDbType.Int).Value = (pageIndex * pageSize) + 1;
            //    cmd.Parameters.Add("@End", SqlDbType.Int).Value = ((pageIndex + 2) * pageSize);
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = prodCode;
            //    cn.Open();
            //    return this.GetProdCombinationCollectionFromReader(ExecuteReader(cmd));
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        internal override int GetProdCombinationByMainProdCodeCount(string prodCode)
        {
            //using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            //{
            //    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM ProdCombination WITH(NOLOCK)  WHERE prodCode = @ProdCode AND subProdCode <> prodCode ", cn);
            //    cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = prodCode;
            //    cn.Open();
            //    return (int)this.ExecuteScalar(cmd);
            //}
            throw new Exception("The method or operation is not implemented.");
        }

        internal override string GetCoutryCode(string countryName)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("WMS_SP_SELECT_GetCoutryCode", cn))
                {
                    cn.Open();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CountryName", SqlDbType.NVarChar).Value = countryName;
                    object ret = this.ExecuteScalar(cmd);

                    if (ret == null || ret == DBNull.Value)
                        return null;

                    return ret.ToString();
                }
            }
        }
        //internal override string GetCoutryCode(string countryName)
        //{
        //    using (SqlConnection cn = new SqlConnection(this.ConnectionString))
        //    {
        //        SqlCommand cmd = new SqlCommand("SELECT [CountryCode] FROM ValidCountry WITH(NOLOCK) WHERE [CountryName] = @CountryName ", cn);
        //        cmd.Parameters.Add("@CountryName", SqlDbType.Char).Value = countryName;
        //        cn.Open();
        //        object ret = this.ExecuteScalar(cmd);

        //        if (ret == DBNull.Value)
        //            return null;
        //        if (ret == null)
        //            return null;

        //        return ret.ToString();

        //    }
        //}

        internal override bool IsProductCodeAvailable(string prodCode)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("WMS_SP_IsProdCodeAvailable", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ProdCode", SqlDbType.VarChar).Value = prodCode;

                cn.Open();
                return Convert.ToInt32(this.ExecuteScalar(cmd)) == 0;
            }
        }

        internal override bool IsSupplierIDAvailable(string supplierID)
        {
            using (SqlConnection cn = new SqlConnection(this.WMSConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM WMS_Suppliers WITH(NOLOCK) WHERE supplierID = @supplierID", cn);
                cmd.Parameters.Add("@supplierID", SqlDbType.VarChar).Value = supplierID;

                cn.Open();
                IDataReader reader = this.ExecuteReader(cmd, CommandBehavior.SingleRow);
                if (reader.Read())
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }

        internal override ProductDetails.ListProductDetails GetProductsQNDB()
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT ProdCode FROM Product EXCEPT SELECT ProductID FROM WMS_ProductSuppliment", cn);
                cn.Open();
                return this.GetProductCollectionFromReader1(ExecuteReader(cmd));
            }
        }



        protected virtual ProductDetails GetProductFromReader1(IDataReader reader)
        {
            return new ProductDetails(
                DataAccess.CastTo<string>(reader["ProdCode"]),
                "", "", "", null, 0, "", "", "", "", "", null, "", 0, "", null, "", "", null, null,
                false, false, "", "", "", "", "", 0, null, null, null, null, "", "", false, 0, 0, "", 0, false);
        }

        protected virtual ProductDetails.ListProductDetails GetProductCollectionFromReader1(IDataReader reader)
        {
            ProductDetails.ListProductDetails product = new ProductDetails.ListProductDetails();

            while (reader.Read())
            {
                product.Add(GetProductFromReader1(reader));
            }
            return product;
        }

        /// <summary>
        /// Returns a collection with all ProductDetails
        /// </summary>
        internal override ReturnListDetails.ListReturnDetails GetRptReturnList(string prodCode, string dayFr, string dayTo, string pType, int wareHouseId)
        {
            using (SqlConnection cn = new SqlConnection(this.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("rpt_ReturnList", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@prod", prodCode);
                cmd.Parameters.AddWithValue("@Dayfr", dayFr);
                cmd.Parameters.AddWithValue("@Dayto", dayTo);
                cmd.Parameters.AddWithValue("@Type", pType);
                cmd.Parameters.AddWithValue("@warehouseid", wareHouseId);
                cn.Open();

                return this.GetReturnListCollectionFromReader(ExecuteReader(cmd));
            }
        }
    }
}