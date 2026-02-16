//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     17-May-2011   James Zhan          Functions
//     17-June-2011  Kerry Guo           Add Functions with transactions for Transfer Shipment
//     12-July-2011  Steven Zhang        Add function for UpdateInventory(QI.BLL.WMS.Inventory)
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
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using System.Xml;
using QI.BLL.WMS;
using System.Collections.Generic;

namespace QI.BLL.Services
{
    /// <summary>
    /// Summary description for UnPutawayService
    /// </summary>
    public class InventoryService
    {
        public InventoryService()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        /// <summary>
        /// This function si to get the location code, and final quantity and error message
        /// ReservedQuantity >=  Description Quantity
        /// </summary>
        /// <param name="product">input an ProductSuppliment object</param>
        /// <param name="UOM">UOM</param>
        /// <param name="Qty">input quantity</param>
        /// <param name="finalQty">Return final Quantity</param>
        /// <param name="location">return the long location code</param>
        /// <param name="isAutoLocation">flag is auto location</param>
        /// <param name="selectedLocation">input selected location</param>
        /// <param name="ErrMsg">return the error message</param>
        public static void getLocation(ProductSuppliment product, int UOM, int Qty, out int finalQty, out Int64 location, bool isAutoLocation, Int64 selectedLocation, out string ErrMsg, long CurrentWarehouseID)
        {
            decimal PL = 0;
            decimal PW = 0;
            decimal PH = 0;
            ErrMsg = "";
            int _productMultiple = 1;

            #region Select UOM and Product Multiple

            bool isUOMfound = false;
            if (product.UOM.HasValue)
            {
                if (product.UOM.ToString() == UOM.ToString())
                {
                    _productMultiple = 1;
                    isUOMfound = true;

                    PL = product.Length.HasValue ? (decimal)product.Length : 0;
                    PW = product.Width.HasValue ? (decimal)product.Width : 0;
                    PH = product.Height.HasValue ? (decimal)product.Height : 0;
                }

                if (product.SUOM1.HasValue)
                {
                    if (isUOMfound)
                        if (product.Factor1.HasValue)
                            _productMultiple = _productMultiple * Convert.ToInt32(product.Factor1);

                    if (product.SUOM1.ToString() == UOM.ToString())
                    {
                        isUOMfound = true;

                        PL = product.Length1.HasValue ? (decimal)product.Length1 : 0;
                        PW = product.Width1.HasValue ? (decimal)product.Width1 : 0;
                        PH = product.Height1.HasValue ? (decimal)product.Height1 : 0;
                    }


                    if (product.SUOM2.HasValue)
                    {
                        if (isUOMfound)
                            if (product.Factor2.HasValue)
                                _productMultiple = _productMultiple * Convert.ToInt32(product.Factor2);


                        if (product.SUOM2.ToString() == UOM.ToString())
                        {
                            isUOMfound = true;

                            PL = product.Length2.HasValue ? (decimal)product.Length2 : 0;
                            PW = product.Width2.HasValue ? (decimal)product.Width2 : 0;
                            PH = product.Height2.HasValue ? (decimal)product.Height2 : 0;
                        }

                        if (product.SUOM3.HasValue)
                        {
                            if (isUOMfound)
                                if (product.Factor3.HasValue)
                                    _productMultiple = _productMultiple * Convert.ToInt32(product.Factor3);

                            if (product.SUOM3.ToString() == UOM.ToString())
                            {
                                isUOMfound = true;

                                PL = product.Length3.HasValue ? (decimal)product.Length3 : 0;
                                PW = product.Width3.HasValue ? (decimal)product.Width3 : 0;
                                PH = product.Height3.HasValue ? (decimal)product.Height3 : 0;
                            }

                        }
                    }
                }
            }

            #endregion

            finalQty = _productMultiple * Qty;
            if (isAutoLocation)
            {
                location = Location.GetLocationWithSpecifiedSpace(Convert.ToInt32(Qty), PH, PW, PL, CurrentWarehouseID);
                if (location == -1)
                    ErrMsg = "Location is not available to place the product.";
            }
            else
            {
                Location _location = Location.GetLocationByID(selectedLocation);
                if (_location != null)
                {
                    if ((decimal)_location.Height < PH || (decimal)_location.Width < PW || (decimal)_location.Length < PL)
                    {
                        location = -1;
                        ErrMsg = "Product can not fit in the selected location.";
                    }
                    else if (_location.AvailSpaceDB < (PH * PW * PL * Qty))
                    {
                        location = -1;
                        ErrMsg = "Product can not fit in the selected location.";
                    }
                    else
                    {
                        location = selectedLocation;
                    }
                }
                else
                {
                    location = -1;
                    ErrMsg = "Selected Location not available.";
                }
            }
        }

        /// <summary>
        /// Calculate and validate the inventory list by Orderline.Description
        /// </summary>
        /// <param name="inventoryList">return the inventory list to update</param>
        /// <param name="transactionList">return the transaction list to update</param>
        /// <param name="orderline">orderline object</param>
        /// <param name="CurrentWarehouseID">CurrentWarehouseID</param>
        /// <param name="UserID">user id</param>
        /// <param name="TransactionType">for product transaction</param>
        /// <returns>if successful, return empty string, else error message</returns>
        public static string CalculateInventory(ref QI.BLL.WMS.Inventory.ListInventory inventoryList, ref ProductTransaction.ListProductTransaction transactionList, OrderLine orderline, long CurrentWarehouseID, int UserID, int TransactionType)
        {
            String ErrorMsg = string.Empty;
            int ReqQty = 0;

            if (!String.IsNullOrEmpty(orderline.Description))
            {
                string[] LMID_Qty = orderline.Description.Split(new char[] { '$' });
                if (LMID_Qty.Length > 0)
                {
                    foreach (string lmid_qty in LMID_Qty)
                    {
                        string[] LMID_AND_Qty = lmid_qty.Split(new char[] { '#' });
                        if (LMID_AND_Qty.Length == 2)
                        {
                            var inventory = QI.BLL.WMS.Inventory.GetInventoryByID(LMID_AND_Qty.GetValue(0).ToString());
                            if (inventory != null)
                            {
                                if ((int)inventory.ReservedQuantity >= Convert.ToInt32(LMID_AND_Qty.GetValue(1)))
                                {
                                    ReqQty += Convert.ToInt32(LMID_AND_Qty.GetValue(1));

                                    if (ReqQty > 0)
                                    {
                                        inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));

                                        inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));

                                        if (inventory.UpdatedBy > 0)
                                        {
                                            inventoryList.Add(inventory);

                                            ProductTransaction ProdTran = new ProductTransaction(0, inventory.LMID, -1 * Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, TransactionType, orderline.OrderHeaderID, CurrentWarehouseID, UserID, Globals.GetDate(), null);
                                            ProdTran.OrderLineID = orderline.OrderLineID;
                                            transactionList.Add(ProdTran);
                                        }
                                        else
                                        {
                                            ErrorMsg = "Shipment Quantity should > 0";
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        ErrorMsg = "Request Quantity should > 0";
                                        break;
                                    }
                                }
                                else
                                {
                                    ErrorMsg = "Inventory ReservedQuantity < quantity in orderline description";
                                    break;
                                }
                            }
                            else
                            {
                                ErrorMsg = "Inventory not found. LMID:" + LMID_AND_Qty.GetValue(0).ToString();
                                break;
                            }
                        }
                        else
                        {
                            ErrorMsg = "Orderline description doesn't have LMID and quantity after splitting by #";
                            break;
                        }
                    }
                }
                else
                {
                    ErrorMsg = "No record after splitting Orderline description by $";
                }
            }
            else
            {
                ErrorMsg = "Orderline decription is blank or null";
            }

            return ErrorMsg;
        }

        /// <summary>
        /// Validate the inventory list by Orderline.Description
        /// </summary>
        /// <param name="orderline">orderline object</param>
        /// <param name="CurrentWarehouseID">CurrentWarehouseID</param>
        /// <param name="UserID">user id</param>
        /// <returns>if successful, return empty string, else error message</returns>
        public static string CheckInventory(OrderLine orderline, long CurrentWarehouseID, int UserID)
        {
            String ErrorMsg = string.Empty;
            int ReqQty = 0;

            if (!String.IsNullOrEmpty(orderline.Description))
            {
                string[] LMID_Qty = orderline.Description.Split(new char[] { '$' });
                if (LMID_Qty.Length > 0)
                {
                    foreach (string lmid_qty in LMID_Qty)
                    {
                        string[] LMID_AND_Qty = lmid_qty.Split(new char[] { '#' });
                        if (LMID_AND_Qty.Length == 2)
                        {
                            var inventory = QI.BLL.WMS.Inventory.GetInventoryByID(LMID_AND_Qty.GetValue(0).ToString());
                            if (inventory != null)
                            {
                                if ((int)inventory.ReservedQuantity >= Convert.ToInt32(LMID_AND_Qty.GetValue(1)))
                                {
                                    ReqQty += Convert.ToInt32(LMID_AND_Qty.GetValue(1));

                                    if (ReqQty > 0)
                                    {
                                        inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));

                                        inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));

                                        if (inventory.UpdatedBy > 0)
                                        {
                                           
                                        }
                                        else
                                        {
                                            ErrorMsg = "Shipment Quantity should > 0";
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        ErrorMsg = "Request Quantity should > 0";
                                        break;
                                    }
                                }
                                else
                                {
                                    ErrorMsg = "Inventory ReservedQuantity < quantity in orderline description";
                                    break;
                                }
                            }
                            else
                            {
                                ErrorMsg = "Inventory not found. LMID:" + LMID_AND_Qty.GetValue(0).ToString();
                                break;
                            }
                        }
                        else
                        {
                            ErrorMsg = "Orderline description doesn't have LMID and quantity after splitting by #";
                            break;
                        }
                    }
                }
                else
                {
                    ErrorMsg = "No record after splitting Orderline description by $";
                }
            }
            else
            {
                ErrorMsg = "Orderline decription is blank or null";
            }

            return ErrorMsg;
        }

        /// <summary>
        /// Input an orderline, then update Inventory according to the description in orderline
        /// </summary>
        /// <param name="orderline">Input a orderline</param>
        /// <param name="CurrentWarehouseID">CurrentWarehouseID</param>
        /// <param name="userid">userid</param>
        /// <param name="TransactionType">Product Transaction Type</param>
        /// <param name="ChangeLogModule">Change Log Module</param>
        /// <param name="cn">SQL Connection</param>
        /// <param name="tran">SQL Transaction</param>
        /// <returns></returns>
        public static string UpdateInventoryByDescription(OrderLine orderline, long CurrentWarehouseID, int userid,int TransactionType, int ChangeLogModule, SqlConnection cn, SqlTransaction tran)
        {
            try
            {
                var inventorylist = new QI.BLL.WMS.Inventory.ListInventory();
                var transactionList = new ProductTransaction.ListProductTransaction();

                var ErrorMsg = CalculateInventory(ref inventorylist, ref transactionList, orderline, CurrentWarehouseID, userid, TransactionType);
                if (!string.IsNullOrEmpty(ErrorMsg))
                    return ErrorMsg;

                UpdateInventoryList(inventorylist,userid,cn,tran);

                WMSDBService.InsertProductTransactionList(transactionList, ChangeLogModule, cn, tran);
            }
            catch (Exception ex)
            {
                throw;
            }
            return string.Empty;
        }
        
        /// <summary>
        /// Update WMS_Inventory.ReservedQuantity with Transaction Support
        /// </summary>
        /// <param name="lMID">LIMD of Inventory</param>
        /// <param name="UpdatableQuantity">UpdatableQuantity</param>
        /// <param name="UpdatableReservedQuantity">UpdatableReservedQuantity</param>
        /// <param name="updatedBy">updatedBy</param>
        /// <param name="updatedate">updatedate</param>
        /// <param name="cn">SQL Connection</param>
        /// <param name="Tran">SQL Transaction</param>
        /// <returns>IF update failed, or record not found, then return error.</returns>
        public static string UpdateInventory(string lMID, int UpdatableQuantity, int UpdatableReservedQuantity, int updatedBy, DateTime updatedate, SqlConnection cn, SqlTransaction Tran)
        {
            SqlCommand cmd = new SqlCommand("UPDATE WMS_Inventory SET  Quantity = Quantity + @UpdatableQuantity, ReservedQuantity = ReservedQuantity + @ReservedQuantity, UpdatedBy = @UpdatedBy, Updatedate = @Updatedate WHERE lMID = @LMID", cn);
            cmd.Transaction = Tran;
            cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = lMID;
            cmd.Parameters.Add("@UpdatableQuantity", SqlDbType.Int).Value = UpdatableQuantity;
            cmd.Parameters.Add("@ReservedQuantity", SqlDbType.Int).Value = UpdatableReservedQuantity;
            cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
            cmd.Parameters.Add("@Updatedate", SqlDbType.DateTime).Value = updatedate;
            var result = cmd.ExecuteNonQuery();
            if (result == 0)
            {
                return "Failed to update Inventory";
            }
            return string.Empty;
        }

        /// <summary>
        /// Update inventory with adding changelog
        /// </summary>
        /// <param name="inv">inventory object</param>
        /// <param name="updatedate">update date</param>
        /// <param name="ModuleID">module ID</param>
        /// <param name="UserID">UserID</param>
        /// <param name="Submodule">sub module</param>
        /// <param name="cn">sql connection</param>
        /// <param name="tran">sql transaction</param>
        public static void UpdateInventoryWithLog(QI.BLL.WMS.Inventory inv, DateTime updatedate,
            int ModuleID, int UserID, string Submodule, SqlConnection cn, SqlTransaction tran)
        {
            string result = UpdateInventory(inv.LMID, inv.UpdatedBy.Value, -inv.UpdatedBy.Value, UserID, updatedate, cn, tran);

            if (string.IsNullOrEmpty(result))
            {
                string Description = string.Format("LMID# {0} with Qty# {1} And reserved Qty# {2} has been updated.", inv.LMID, inv.Quantity, inv.ReservedQuantity);

                WMSDBService.InsertChangeLog(ModuleID, UserID, Submodule, Actions.Update, Description, cn, tran);
            }
            else
            {
                throw new Exception("Update Inventory Failed!");
            }
        }
       
        /// <summary>
        /// Update the inventory list, if any one of the inventory list update is not succesful, return error message.
        /// </summary>
        /// <param name="inventoryList">Inventory list to update</param>
        /// <param name="userid">User id</param>
        /// <param name="cn">SQL Connection</param>
        /// <param name="tran">SQL Transaction</param>
        /// <returns></returns>
        public static string UpdateInventoryList(QI.BLL.WMS.Inventory.ListInventory inventoryList, int userid, SqlConnection cn, SqlTransaction tran)
        {
            var ErrorMsg = string.Empty;

            foreach (var inv in inventoryList)
            {
                ErrorMsg = UpdateInventory(inv.LMID, Convert.ToInt32(inv.Quantity), Convert.ToInt32(inv.ReservedQuantity), userid, Globals.GetDate(), cn, tran);
                
                if (!string.IsNullOrEmpty(ErrorMsg))
                    return string.Format( "Inventory LMID: {0} "+ ErrorMsg,inv.LMID);
            }
            return string.Empty;
        }

        /// <summary>
        /// Update Inventory table using the update amount
        /// </summary>
        /// <param name="updatableQty">The Amount to add to Quantity field</param>
        /// <param name="updatableReservdQty">The Amount to add to ReservedQuantity field</param>
        /// <param name="LMID">Key of Inventory table</param>
        /// <param name="UserID">User ID</param>
        /// <param name="UpdateTime">Update Time</param>
        /// <param name="cn">SQL Connection</param>
        /// <param name="tran">SQL Transaction</param>
        /// <returns>Return true if successful, else false</returns>
        public static bool UpdateInventory(int updatableQty, int updatableReservdQty, string LMID, int UserID, DateTime UpdateTime, SqlConnection cn, SqlTransaction tran)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("UPDATE WMS_Inventory SET Quantity = Quantity + @Quantity, ReservedQuantity = ReservedQuantity + @ReservedQuantity, UpdatedBy = @UpdatedBy, Updatedate = @Updatedate WHERE lMID = @LMID", cn, tran);
                cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = LMID;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = updatableQty;
                cmd.Parameters.Add("@ReservedQuantity", SqlDbType.Int).Value = updatableReservdQty;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = UserID;
                cmd.Parameters.Add("@Updatedate", SqlDbType.DateTime).Value = UpdateTime;

                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #region /// Added a new function UpdateInventoryReservedQty by Jason on 2012-Jan-03
        /// <summary>
        /// Update InventoryReservedQty for RepOfficeUpdate
        /// </summary>
        /// <param name="lMID"></param>
        /// <param name="UpdatableQuantity"></param>
        /// <param name="UpdatableReservedQuantity"></param>
        /// <param name="updatedBy"></param>
        /// <param name="updatedate"></param>
        /// <param name="cn"></param>
        /// <param name="Tran"></param>
        public static void UpdateInventoryReservedQty(string lMID, int UpdatableQuantity, int UpdatableReservedQuantity, int updatedBy, DateTime updatedate, SqlConnection cn, SqlTransaction Tran)
        {
            SqlCommand cmd = new SqlCommand("UPDATE WMS_Inventory SET ReservedQuantity = @ReservedQuantity, UpdatedBy = @UpdatedBy, Updatedate = @Updatedate WHERE lMID = @LMID", cn);
            cmd.Transaction = Tran;
            cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = lMID;
            //cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = UpdatableQuantity;
            cmd.Parameters.Add("@ReservedQuantity", SqlDbType.Int).Value = UpdatableReservedQuantity;
            cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
            cmd.Parameters.Add("@Updatedate", SqlDbType.DateTime).Value = updatedate;
            cmd.ExecuteNonQuery();
        }
        #endregion

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     17-June-2011  Kerry Guo           Functions with transactions for Transfer Shipment
        /// <summary>
        /// Insert Inventory functions with transaction
        /// </summary>
        /// <param name="wMS_Inventory">Inventory Object</param>
        /// <param name="connection">SQL Connection</param>
        /// <param name="transaction">SQL Transaction</param>
        /// <returns>Return the row being infected</returns>
        public static int InsertInventory(QI.BLL.WMS.Inventory wMS_Inventory, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand sqlquery = new SqlCommand("WMS_InsertInventory", connection, transaction))
            {
                try
                {
                    sqlquery.CommandType = CommandType.StoredProcedure;
                    sqlquery.Parameters.AddWithValue("@LMID", wMS_Inventory.LMID);
                    sqlquery.Parameters.AddWithValue("@ProductSupplimentID", wMS_Inventory.ProductSupplimentID);
                    sqlquery.Parameters.AddWithValue("@Quantity", wMS_Inventory.Quantity);
                    sqlquery.Parameters.AddWithValue("@ReservedQuantity", wMS_Inventory.ReservedQuantity);
                    sqlquery.Parameters.AddWithValue("@UOM", wMS_Inventory.UOM);
                    sqlquery.Parameters.AddWithValue("@BatchNo", wMS_Inventory.BatchNo);
                    sqlquery.Parameters.AddWithValue("@LocationID", wMS_Inventory.LocationID);
                    sqlquery.Parameters.AddWithValue("@StockTypeID", wMS_Inventory.StockTypeID);
                    sqlquery.Parameters.AddWithValue("@SubStockTypeID", wMS_Inventory.SubStockTypeID);
                    sqlquery.Parameters.AddWithValue("@PutawayDate", wMS_Inventory.PutawayDate);
                    sqlquery.Parameters.AddWithValue("@Status", wMS_Inventory.Status);
                    sqlquery.Parameters.AddWithValue("@WarehouseSupplimentID", wMS_Inventory.WarehouseSupplimentID);
                    sqlquery.Parameters.AddWithValue("@UpdatedBy", wMS_Inventory.UpdatedBy);
                    sqlquery.Parameters.AddWithValue("@Updatedate", wMS_Inventory.Updatedate);
                    sqlquery.Parameters.AddWithValue("@OrderlineID", wMS_Inventory.OrderLineID);
                    sqlquery.Parameters.AddWithValue("@AuditID", wMS_Inventory.AuditID);
                    sqlquery.Parameters.AddWithValue("@LotNo", wMS_Inventory.LotNo);
                    sqlquery.Parameters.AddWithValue("@ExpiryDate", wMS_Inventory.ExpiryDate);
                    var result = sqlquery.ExecuteNonQuery();

                    //if (BaseWMS.Settings.EnableChangelog)
                    //{
                    //    ChangeLog.InsertChangeLog(Globals.GetDate(),
                    //        Convert.ToInt32(Modules.Stock_Movement),
                    //        wMS_Inventory.UpdatedBy, "Inventory", Actions.Add.ToString(),
                    //       String.Format("LMID# " + wMS_Inventory.LMID + " with Qty# {0} has been Added.", wMS_Inventory.Quantity.HasValue ? wMS_Inventory.Quantity.ToString() : "0"));
                    //}

                    return result;
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// Analysis of SOMS Service return dataset, check if there is error.
        /// </summary>
        /// <param name="ds">SOMS service returned dataset</param>
        /// <param name="UserID">User ID</param>
        /// <param name="errorMsg">Error Message for return</param>
        /// <returns>Return true if succecss, else return false</returns>
        public static bool errorlogofSOMS(DataSet ds, Int64 UserID, ref string errorMsg)
        {
            bool iserror = false;

            if (!ds.Tables[0].Columns.Contains("ErrorCode"))
            {
                return iserror;
            }

            string str = "SOMS Error: (";

            for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
            {
                if (i == 0 && ds.Tables[0].Rows[0][0] is DataSet)
                {
                    str += " (";
                    DataSet ds1 = ((DataSet)ds.Tables[0].Rows[0][0]);
                    for (int k = 0; k < ds1.Tables[0].Rows.Count; k++)
                    {
                        str += ds1.Tables[0].Columns[i].ColumnName.ToString() + ", ";
                    }
                    str += ") {";
                }
                else
                {
                    str += ds.Tables[0].Columns[i].ColumnName.ToString() + ", ";
                }
            }
            str += ")";

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                if (ds.Tables[0].Rows[i]["ErrorCode"].ToString() != "0")
                {
                    str += " (";
                    if (ds.Tables[0].Rows[i][0] is DataSet)
                    {
                        DataSet ds1 = ((DataSet)ds.Tables[0].Rows[i][0]);
                        str += " (";
                        for (int k = 0; k < ds1.Tables[0].Rows.Count; k++)
                        {
                            if (ds.Tables[0].Rows[i][k] == null)
                                str += "null,";
                            else
                                str += ds.Tables[0].Rows[i][k].ToString() + ",";
                        }
                        str += ") (";
                    }
                    else
                    {
                        if (ds.Tables[0].Rows[i][0] == null)
                            str += "null,";
                        else
                            str += ds.Tables[0].Rows[i][0].ToString() + ",";
                    }

                    for (int j = 1; j < ds.Tables[0].Columns.Count; j++)
                    {
                        if (ds.Tables[0].Rows[i][j] == null)
                            str += "null,";
                        else
                            str += ds.Tables[0].Rows[i][j].ToString() + ",";
                    }
                    str += ")";
                    iserror = true;
                }
            }

            if (iserror)
            {
                //QNWebService.QNWebService ws = new QNWebService.QNWebService();
                //ws.AddErrorLog(string.Format("{0:yyyy-MM-dd hh24:mm:ss}", DateTime.Now), Page.User.Identity.Name, "SOMS Error", str);
                InsertWSTracking("SOMS ERROR", str.Replace("'", ""), "", Convert.ToInt32(UserID));
            }

            errorMsg = str;

            return iserror;
        }

        /// <summary>
        /// Insert WSTracking for errorlogofSOMS function
        /// </summary>
        /// <param name="status">Status</param>
        /// <param name="desc">Description</param>
        /// <param name="remark">Remark</param>
        /// <param name="userid">User ID</param>
        /// <returns>Return infected row count</returns>
        private static int InsertWSTracking(string status, string desc, string remark, int userid)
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

        /// <summary>
        /// Select Inventory LMID list
        /// </summary>
        /// <param name="OrderHeaderID"></param>
        /// <returns></returns>
        public static List<string> GetInventoryLmidList(Int64 OrderHeaderID,SqlConnection connection,SqlTransaction transaction)
        {
            SqlCommand cmd = new SqlCommand("SELECT Lmid AS lmid FROM WMS_Inventory WHERE OrderlineID IN (SELECT OrderLineID FROM WMS_OrderLine WHERE orderHeaderID = @OrderHeaderID)", connection,transaction);
    
            cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = OrderHeaderID;

            SqlDataReader reader = cmd.ExecuteReader();

            List<string> lmidList = new List<string>();

            while (reader.Read())
            {
                lmidList.Add(reader["lmid"].ToString());
            }

            reader.Close();

            return lmidList;
            
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="inventoryList"></param>
        /// <param name="productSuppID"></param>
        /// <param name="reqQty"></param>
        /// <returns></returns>
        public static string GerOrderLineDescriptionByInventory(QI.BLL.WMS.Inventory.ListInventory inventoryList, long productSuppID, int reqQty)
        {
            System.Text.StringBuilder lmidList = new System.Text.StringBuilder();
            bool isFirstLMID = true;

            for (int k = 0; k < inventoryList.Count; k++)
            {
                if ((int)inventoryList[k].Quantity > 0 && (Int64)inventoryList[k].ProductSupplimentID == productSuppID)
                {
                    int QtyTaken = (int)inventoryList[k].Quantity;

                    if (QtyTaken >= reqQty)
                    {
                        if (isFirstLMID)
                        {
                            lmidList.Append(inventoryList[k].LMID);
                            lmidList.Append("#");
                            lmidList.Append(reqQty.ToString());
                            isFirstLMID = false;
                        }
                        else
                        {
                            lmidList.Append("$");
                            lmidList.Append(inventoryList[k].LMID);
                            lmidList.Append("#");
                            lmidList.Append(reqQty.ToString());
                        }

                        QtyTaken = QtyTaken - reqQty;
                        inventoryList[k].Quantity = QtyTaken;
                        k = inventoryList.Count;
                    }
                    else
                    {
                        if (isFirstLMID)
                        {
                            lmidList.Append(inventoryList[k].LMID);
                            lmidList.Append("#");
                            lmidList.Append(QtyTaken.ToString());
                            isFirstLMID = false;
                        }
                        else
                        {
                            lmidList.Append("$");
                            lmidList.Append(inventoryList[k].LMID);
                            lmidList.Append("#");
                            lmidList.Append(QtyTaken.ToString());
                        }

                        reqQty = reqQty - QtyTaken;
                        inventoryList[k].Quantity = 0;
                        if (reqQty == 0)
                            k = inventoryList.Count;
                    }
                }
            }

            return lmidList.ToString();
        }

        /// <summary>
        /// update wms_inventory
        /// </summary>
        /// <param name="OrderHeaderID"></param>
        /// <param name="updateBy"></param>
        /// <param name="updatedDate"></param>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public static bool UpdateInventory(Int64 OrderHeaderID, string status, int updateBy, DateTime updatedDate, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("Update WMS_Inventory SET Status = @Status,UpdatedBy = @UserID,UpdateDate = @Date  WHERE OrderlineID IN (SELECT OrderLineID FROM WMS_OrderLine WHERE orderHeaderID = @OrderHeaderID)", connection, transaction))
            {
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = updateBy;
                cmd.Parameters.Add("@Date", SqlDbType.DateTime).Value = updatedDate;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = OrderHeaderID;

                int ret = cmd.ExecuteNonQuery();

                return ret > 0;
            }
        }
        //     End Revisions -----------------------------------------------------------------


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     12-July-2011  Steven Zhang        Add functions for Incoming \ Putaway
        public static bool UpdateInventory(QI.BLL.WMS.Inventory wMS_Inventory, SqlConnection connWMS, SqlTransaction tranWMS)
        {
            try
            {
                using (var cmd = new SqlCommand("UPDATE WMS_Inventory SET ProductSupplimentID = @ProductSupplimentID, Quantity = @Quantity, ReservedQuantity = @ReservedQuantity, UOM = @UOM, BatchNo = @BatchNo, LocationID = @LocationID, StockTypeID = @StockTypeID, SubStockTypeID = @SubStockTypeID, PutawayDate = @PutawayDate, Status = @Status, WarehouseSupplimentID = @WarehouseSupplimentID, UpdatedBy = @UpdatedBy, Updatedate = @Updatedate, OrderlineID=@OrderlineID, AuditID=@AuditID, LotNo=@LotNo, ExpiryDate=@ExpiryDate WHERE lMID = @LMID", connWMS))
                {
                    cmd.Transaction = tranWMS;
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

                    int ret = cmd.ExecuteNonQuery();
                    return ret == 1;
                }
            }
            catch
            {
                return false;
                throw;
            }
        }
        //     End Revisions -----------------------------------------------------------------

        /// <summary>
        /// Get the current deductable quantity. Criterias:
        /// </summary>
        /// <param name="ProductSupplimentID">Product Suppliment ID</param>
        /// <param name="WarehouseSupplimentID">WareHouse Suppliment ID</param>
        /// <returns>Quantity</returns>
        public static int GetCurrentDeductableProductStock(long ProductSupplimentID, long WarehouseSupplimentID)
        {
            var count = 0;
            var inventories = QI.BLL.WMS.Inventory.GetInventoriesProductSupplimentID(ProductSupplimentID, WarehouseSupplimentID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, Convert.ToInt32(Int32.MaxValue / 2));
            count = inventories.Sum(x => x.Quantity).Value;
            return count;
        }

        /// <summary>
        /// Get the current deductable quantity. Criterias by removing logic for Custom Kitting:
        /// </summary>
        /// <param name="ProductSupplimentID">Product Suppliment ID</param>
        /// <param name="WarehouseSupplimentID">WareHouse Suppliment ID</param>
        /// <returns>Quantity</returns>
        public static int GetCurrentDeductableProductStockForStockTransfer(long ProductSupplimentID, long WarehouseSupplimentID)
        {
            var count = 0;
            var inventories = QI.BLL.WMS.Inventory.GetInventoriesProductSupplimentIDForStockTransfer(ProductSupplimentID, WarehouseSupplimentID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, Convert.ToInt32(Int32.MaxValue / 2));
            count = inventories.Sum(x => x.Quantity).Value;
            return count;
        }

        /// <summary>
        /// Get the current deductable quantity. Criterias:
        /// </summary>
        /// <param name="ProductSupplimentID">Product Suppliment ID</param>
        /// <param name="WarehouseSupplimentID">WareHouse Suppliment ID</param>
        /// <returns>Quantity</returns>
        public static int GetCurrentDeductableProductStock(long ProductSupplimentID, long WarehouseSupplimentID, bool isReservedQtyIncluded, int MinQuantity)
        {
            var count = 0;
            var inventories = QI.BLL.WMS.Inventory.GetInventoriesProductSupplimentIDForNewShipment(ProductSupplimentID, WarehouseSupplimentID, MinQuantity, isReservedQtyIncluded, "SOPICKUPINVENTORY_SPECIALQUERY", 0, Convert.ToInt32(Int32.MaxValue / 2));
            //var inventories = QI.BLL.WMS.Inventory.GetInventoriesProductSupplimentID(ProductSupplimentID, WarehouseSupplimentID, MinQuantity, isReservedQtyIncluded, "SOPICKUPINVENTORY_SPECIALQUERY", 0, Convert.ToInt32(Int32.MaxValue / 2));
            count = inventories.Sum(x => x.Quantity).Value;
            return count;
        }

        public static bool GetAutoPickedInventory(ref QI.BLL.WMS.Inventory.ListInventory inventoryList,
            ProductSuppliment product, bool isRepOffice, long warehouseID, int reqQty, ref string errMsg)
        {
            bool isValid = true;
            var productSupplimentID = product.ProductSupplimentID * (isRepOffice ? -1 : 1);
            int AvailQty = GetCurrentDeductableProductStock(productSupplimentID, warehouseID);

            if (AvailQty >= reqQty)
            {
                var inventories = QI.BLL.WMS.Inventory.GetInventoriesProductSupplimentID(productSupplimentID, warehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, Convert.ToInt32(Int32.MaxValue / 2));
                foreach (var inv in inventories)
                {
                    if (Convert.ToInt32(inv.Quantity) >= reqQty)
                    {
                        inv.Quantity = Convert.ToInt32(inv.Quantity) - reqQty;
                        inv.UpdatedBy = reqQty;
                        reqQty = 0;
                    }
                    else
                    {
                        reqQty = reqQty - Convert.ToInt32(inv.Quantity);
                        inv.UpdatedBy = inv.Quantity;
                        inv.Quantity = 0;
                    }

                    inventoryList.Add(inv);
                    if (reqQty == 0)
                        break;
                }

                return isValid;
            }
            else
            {
                if (AvailQty >= 0)
                    errMsg = string.Format(
                        "Insufficient Inventory : {0} ({1})--> Available :{2} , Required :{3}", product.ProductName, product.ProductID, AvailQty, reqQty);
                else
                    errMsg = string.Format(
                        "Insufficient Inventory : {0} ({1})--> Available :{2} (Stock  is pending in Kitting/Unkitting putaway) , Required :{3}", product.ProductName, product.ProductID, AvailQty, reqQty);

                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", errMsg, null, string.Format("WebService Error: At function GetAutoPickedInventory."));
                isValid = false;
                return isValid;
            }
        }
    }
}