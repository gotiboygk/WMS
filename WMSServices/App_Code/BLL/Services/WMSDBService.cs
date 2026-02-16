//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     17-May-2011   James Zhan          
//	   24-May-2011   Kerry				 Add logic for update orderheader orderline
//	   15-June-2011  James				 Add function UpdateOrderLineWithChangeLog
//     12-July-2011  Steven              Add function UpdateOrderLineLMID, IsOrderCompleted and InsertLMIDLink2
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
using System.Linq.Expressions;

namespace QI.BLL.Services
{
    /// <summary>
    /// Summary description for WMSService
    /// </summary>
    public class WMSDBService
    {
        public WMSDBService()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        /// <summary>
        /// Insert log into change log with transaction supported
        /// </summary>
        /// <param name="ModuleID">The module id</param>
        /// <param name="UserID">User ID</param>
        /// <param name="Submodule">Sub Module</param>
        /// <param name="action">Action</param>
        /// <param name="Description">Description</param>
        /// <param name="cn">SQL Connection</param>
        /// <param name="tran">SQL Transaction</param>
        public static void InsertChangeLog(int ModuleID, int UserID, string Submodule, QI.Actions action, string Description,SqlConnection cn, SqlTransaction tran)
        {
            if (BaseWMS.Settings.EnableChangelog)
            {
                var sql = "INSERT INTO WMS_ChangeLog (LogDate, ModuleID, UserID, Submodule, Action, Description) VALUES (@LogDate, @ModuleID, @UserID, @Submodule, @Action, @Description)";
                var sqlCommand = new SqlCommand(sql, cn, tran);
                sqlCommand.CommandType = CommandType.Text;
                sqlCommand.Parameters.Add("@LogDate", SqlDbType.DateTime).Value = (object)Globals.GetDate() ?? DBNull.Value;
                sqlCommand.Parameters.Add("@ModuleID", SqlDbType.Int).Value = (object)ModuleID ?? DBNull.Value;
                sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object)UserID ?? DBNull.Value;
                sqlCommand.Parameters.Add("@Submodule", SqlDbType.VarChar).Value = (object)Submodule ?? DBNull.Value;
                sqlCommand.Parameters.Add("@Action", SqlDbType.VarChar).Value = (object)action.ToString() ?? DBNull.Value;
                sqlCommand.Parameters.Add("@Description", SqlDbType.Text).Value = (object)(Description) ?? DBNull.Value;
                sqlCommand.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Insert Product Transaction list as well as Changelog list into db
        /// </summary>
        /// <param name="listProductTransaction">Product Transaction List</param>
        /// <param name="ChangeLogModule">Indicate which module</param>
        /// <param name="cn">SQL Connection</param>
        /// <param name="tran">SQL Transaction</param>
        public static void InsertProductTransactionList(ProductTransaction.ListProductTransaction listProductTransaction, int ChangeLogModule, SqlConnection cn, SqlTransaction tran)
        {
            foreach (ProductTransaction trans in listProductTransaction)
            {
                var sql = "INSERT INTO WMS_ProductTransaction (LMID, Quantity, TransactionDate, FromLocation, ToLocation, TransTypeID, OrderHeaderID, WarehouseSupplimentID, UpdatedBy, UpdatedDate, TransactionNo, OrderLineID, Remark) VALUES (@LMID, @Quantity, @TransactionDate, @FromLocation, @ToLocation, @TransTypeID, @OrderHeaderID, @WarehouseSupplimentID, @UpdatedBy, @UpdatedDate, @TransactionNo, @OrderLineID, @Remark)";
                var sqlCommand = new SqlCommand(sql, cn, tran);
                sqlCommand.CommandType = CommandType.Text;
                sqlCommand.Parameters.Add("@LMID", SqlDbType.VarChar).Value = (object)trans.LMID ?? DBNull.Value;
                sqlCommand.Parameters.Add("@Quantity", SqlDbType.Int).Value = (object)trans.Quantity ?? DBNull.Value;
                sqlCommand.Parameters.Add("@TransactionDate", SqlDbType.SmallDateTime).Value = (object)trans.TransactionDate ?? DBNull.Value;
                sqlCommand.Parameters.Add("@FromLocation", SqlDbType.BigInt).Value = (object)trans.FromLocation ?? DBNull.Value;
                sqlCommand.Parameters.Add("@ToLocation", SqlDbType.BigInt).Value = (object)trans.ToLocation ?? DBNull.Value;
                sqlCommand.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = (object)trans.TransTypeID ?? DBNull.Value;
                sqlCommand.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)trans.OrderHeaderID ?? DBNull.Value;
                sqlCommand.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = (object)trans.WarehouseSupplimentID ?? DBNull.Value;
                sqlCommand.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)trans.UpdatedBy ?? DBNull.Value;
                sqlCommand.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)trans.UpdatedDate ?? DBNull.Value;
                sqlCommand.Parameters.Add("@TransactionNo", SqlDbType.Decimal).Value = (object)null ?? DBNull.Value;
                sqlCommand.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = (object)trans.OrderLineID ?? DBNull.Value;
                sqlCommand.Parameters.Add("@Remark", SqlDbType.VarChar).Value = (object)trans.Remark ?? DBNull.Value;
                var return_rows = sqlCommand.ExecuteNonQuery();
                if (return_rows == 0)
                {
                    throw new Exception("Update ProductTransaction fail");
                }
                if (BaseWMS.Settings.EnableChangelog)
                {
                    sql = "INSERT INTO WMS_ChangeLog (LogDate, ModuleID, UserID, Submodule, Action, Description) VALUES (@LogDate, @ModuleID, @UserID, @Submodule, @Action, @Description)";
                    sqlCommand = new SqlCommand(sql, cn, tran);
                    sqlCommand.CommandType = CommandType.Text;
                    sqlCommand.Parameters.Add("@LogDate", SqlDbType.DateTime).Value = (object)Globals.GetDate() ?? DBNull.Value;
                    sqlCommand.Parameters.Add("@ModuleID", SqlDbType.Int).Value = (object)ChangeLogModule ?? DBNull.Value;
                    sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object)trans.UpdatedBy ?? DBNull.Value;
                    sqlCommand.Parameters.Add("@Submodule", SqlDbType.VarChar).Value = (object)"Product Transaction" ?? DBNull.Value;
                    sqlCommand.Parameters.Add("@Action", SqlDbType.VarChar).Value = (object)Actions.Add.ToString() ?? DBNull.Value;
                    sqlCommand.Parameters.Add("@Description", SqlDbType.Text).Value = (object)("Product Transaction#" + trans.LMID.ToString() + " has been Added.") ?? DBNull.Value;
                    sqlCommand.ExecuteNonQuery();
                }
            }
        }
       
        /// <summary>
        /// Function to update OrderHeader and Orderline
        /// </summary>
        /// <param name="userID">User ID</param>
        /// <param name="orderHeaderID">Orderheader ID</param>
        /// <param name="AWBill">AWBill NO</param>
        /// <param name="orderheader_OrderLinesByOrderHeaderID_Status">Orderline Status</param>
        /// <param name="orderheader_OrderLinesByOrderHeaderID_OrderLineID">Orderline ID</param>
        /// <param name="sqlConnection">SQL Connection</param>
        /// <param name="sqlTransaction">SQL Transaction</param>
        /// <returns></returns>
        public static bool wsSTShipmentAWB(Int32 userID,
            Int64 orderHeaderID,
            string AWBill,
            string orderheader_OrderLinesByOrderHeaderID_Status,
            Int64 orderheader_OrderLinesByOrderHeaderID_OrderLineID,
            SqlConnection sqlConnection, SqlTransaction sqlTransaction
            )
        {
            bool tmp_STShipmentAWB = true;

            //SqlConnection sqlConnection = new SqlConnection();
            //SqlTransaction sqlTransaction;
            SqlCommand sqlCommand;
            string sql = "";
            int return_rows;

            //sqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString);
            //sqlConnection.Open();
            //sqlTransaction = sqlConnection.BeginTransaction();

            try
            {
                sql = "UPDATE WMS_OrderHeader SET Status = @Status, ForwardOrderRef =@ForwardOrderRef, UpdatedBy = @UpdatedBy, UpatedDate = @UpatedDate WHERE orderHeaderID = @OrderHeaderID";
                sqlCommand = new SqlCommand(sql, sqlConnection, sqlTransaction);
                sqlCommand.CommandType = CommandType.Text;
                sqlCommand.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;
                sqlCommand.Parameters.Add("@Status", SqlDbType.TinyInt).Value = Convert.ToInt32( OrderStatus.Ready_to_ship);
                sqlCommand.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = userID;
                sqlCommand.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = Globals.GetDate();
                sqlCommand.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = AWBill;
                return_rows = sqlCommand.ExecuteNonQuery();
                if (return_rows == 0)
                {
                    throw new Exception("Update WMS_OrderHeader fail");
                }
                if (BaseWMS.Settings.EnableChangelog)
                {
                    sql = "INSERT INTO WMS_ChangeLog (LogDate, ModuleID, UserID, Submodule, Action, Description) VALUES (@LogDate, @ModuleID, @UserID, @Submodule, @Action, @Description)";
                    sqlCommand = new SqlCommand(sql, sqlConnection, sqlTransaction);
                    sqlCommand.CommandType = CommandType.Text;
                    sqlCommand.Parameters.Add("@LogDate", SqlDbType.DateTime).Value = (object)Globals.GetDate() ?? DBNull.Value;
                    sqlCommand.Parameters.Add("@ModuleID", SqlDbType.Int).Value = (object)Convert.ToInt32(Modules.Update_AWB) ?? DBNull.Value;
                    sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object)userID ?? DBNull.Value;
                    sqlCommand.Parameters.Add("@Submodule", SqlDbType.VarChar).Value = (object)"" ?? DBNull.Value;
                    sqlCommand.Parameters.Add("@Action", SqlDbType.VarChar).Value = (object)Actions.Update.ToString() ?? DBNull.Value;
                    sqlCommand.Parameters.Add("@Description", SqlDbType.Text).Value = (object)String.Format("Order ID# {0} status has been updated to {1}.", orderHeaderID, "Ready_to_ship") ?? DBNull.Value;
                    sqlCommand.ExecuteNonQuery();
                }

                if (orderheader_OrderLinesByOrderHeaderID_Status != OrderlineStatus.Packed.ToString())
                {
                    if (BaseWMS.Settings.EnableChangelog)
                    {
                        OrderLine orderline = OrderLine.GetOrderLineByID(orderheader_OrderLinesByOrderHeaderID_OrderLineID);
                        if (orderline != null)
                        {
                            if (orderline.Status == OrderlineStatus.OnHold.ToString())
                            {
                                QI.BLL.WMS.User user = QI.BLL.WMS.User.GetUserByID(userID);
                                sql = "INSERT INTO WMS_ChangeLog (LogDate, ModuleID, UserID, Submodule, Action, Description) VALUES (@LogDate, @ModuleID, @UserID, @Submodule, @Action, @Description)";
                                sqlCommand = new SqlCommand(sql, sqlConnection, sqlTransaction);
                                sqlCommand.CommandType = CommandType.Text;
                                sqlCommand.Parameters.Add("@LogDate", SqlDbType.DateTime).Value = (object)Globals.GetDate() ?? DBNull.Value;
                                sqlCommand.Parameters.Add("@ModuleID", SqlDbType.Int).Value = (object)Convert.ToInt32(Modules.ReleaseShipment) ?? DBNull.Value;
                                sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object)userID ?? DBNull.Value;
                                sqlCommand.Parameters.Add("@Submodule", SqlDbType.VarChar).Value = (object)orderline.ShipNo.ToString() ?? DBNull.Value;
                                sqlCommand.Parameters.Add("@Action", SqlDbType.VarChar).Value = (object)Actions.Update.ToString() ?? DBNull.Value;
                                sqlCommand.Parameters.Add("@Description", SqlDbType.Text).Value = (object)String.Format("ShipNo # {0}  has been released by {1}.", orderline.ShipNo, user.DefaultLookUpText) ?? DBNull.Value;
                                sqlCommand.ExecuteNonQuery();
                            }
                            else
                            {
                                sql = "INSERT INTO WMS_ChangeLog (LogDate, ModuleID, UserID, Submodule, Action, Description) VALUES (@LogDate, @ModuleID, @UserID, @Submodule, @Action, @Description)";
                                sqlCommand = new SqlCommand(sql, sqlConnection, sqlTransaction);
                                sqlCommand.CommandType = CommandType.Text;
                                sqlCommand.Parameters.Add("@LogDate", SqlDbType.DateTime).Value = (object)Globals.GetDate() ?? DBNull.Value;
                                sqlCommand.Parameters.Add("@ModuleID", SqlDbType.Int).Value = (object)Convert.ToInt32(Modules.New_Shipments) ?? DBNull.Value;
                                sqlCommand.Parameters.Add("@UserID", SqlDbType.Int).Value = (object)userID ?? DBNull.Value;
                                sqlCommand.Parameters.Add("@Submodule", SqlDbType.VarChar).Value = (object)"" ?? DBNull.Value;
                                sqlCommand.Parameters.Add("@Action", SqlDbType.VarChar).Value = (object)Actions.Update.ToString() ?? DBNull.Value;
                                sqlCommand.Parameters.Add("@Description", SqlDbType.Text).Value = (object)String.Format("Orderline ID# {0} status has been updated to {1}.", orderheader_OrderLinesByOrderHeaderID_OrderLineID, OrderlineStatus.Packed.ToString()) ?? DBNull.Value;
                                sqlCommand.ExecuteNonQuery();
                            }
                        }
                    }
                    sql = "UPDATE WMS_OrderLine SET Status = @Status, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE orderLineID = @OrderLineID";
                    sqlCommand = new SqlCommand(sql, sqlConnection, sqlTransaction);
                    sqlCommand.CommandType = CommandType.Text;
                    sqlCommand.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderheader_OrderLinesByOrderHeaderID_OrderLineID;
                    sqlCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = OrderlineStatus.Packed.ToString();
                    sqlCommand.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = userID;
                    sqlCommand.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = Globals.GetDate();
                    return_rows = sqlCommand.ExecuteNonQuery();
                    if (return_rows == 0)
                    {
                        throw new Exception("Update OrderLine fail");
                    }
                }

                //sqlTransaction.Commit();
            }
            catch (Exception ex)
            {
                sqlTransaction.Rollback();
                tmp_STShipmentAWB = false;
                WSTracking.InsertWSTracking(orderheader_OrderLinesByOrderHeaderID_OrderLineID, string.Empty, DateTime.Now, "ERROR", ex.Message, userID, ex.StackTrace);
                throw;
            }
            finally
            {
                //sqlConnection.Close();
            }

            return tmp_STShipmentAWB;
        }

        /// <summary>
        /// update wms_orderline
        /// </summary>
        /// <param name="orderLineID"></param>
        /// <param name="status"></param>
        /// <param name="updatedBy"></param>
        /// <param name="updatedDate"></param>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public static bool UpdateOrderLine(long orderLineID, string status, int updatedBy, DateTime updatedDate, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET Status = @Status, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE orderLineID = @OrderLineID", connection))
            {
                cmd.Transaction = transaction;
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = updatedDate;
                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }

        public static void UpdateOrderLineStatusWithLog(long orderLineID, string status, DateTime updatedDate, int ModuleID, int UserID, string Submodule, SqlConnection cn, SqlTransaction tran) 
        {
            bool success = UpdateOrderLine(orderLineID, status, UserID, updatedDate, cn, tran);

            if (success)
            {
                string Description = string.Format("OrderLine# {0} status has been updated to {1}", orderLineID, status);

                InsertChangeLog(ModuleID, UserID, Submodule, Actions.Update, Description, cn, tran);
            }
            else 
            {
                throw new Exception("Update Orderline Failed!");
            }
        }

        /// <summary>
        /// update wms_orderline
        /// </summary>
        /// <param name="orderLineID"></param>
        /// <param name="lineInfo"></param>
        /// <param name="status"></param>
        /// <param name="updatedBy"></param>
        /// <param name="updatedDate"></param>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public static bool UpdateOrderLine(long orderLineID, string lineInfo, string status, int updatedBy, DateTime updatedDate, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET  LineInfo = @LineInfo, Status = @Status, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE orderLineID = @OrderLineID", connection))
            {
                cmd.Transaction = transaction;
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;
                cmd.Parameters.Add("@LineInfo", SqlDbType.Text).Value = (object)lineInfo ?? DBNull.Value;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = updatedDate;
                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }

        /// <summary>
        /// update wms_orderline
        /// </summary>
        /// <param name="orderLineID"></param>
        /// <param name="putAwayQty"></param>
        /// <param name="updatedBy"></param>
        /// <param name="updatedDate"></param>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public static bool UpdateOrderLine(long orderLineID, int putAwayQty, int updatedBy, DateTime updatedDate, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET PutAwayQuantity = ISNULL(PutAwayQuantity,0) + @PutAwayQuantity, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE orderLineID = @OrderLineID", connection))
            {
                cmd.Transaction = transaction;
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;
                cmd.Parameters.Add("@PutAwayQuantity", SqlDbType.Int).Value = putAwayQty;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = updatedDate;
                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete Orderline
        /// </summary>
        /// <param name="orderLineID">orderline id</param>
        /// <param name="connection">sql connection</param>
        /// <param name="transaction">sql transaction</param>
        /// <returns>bool</returns>
        public static bool DeleteOrderLine(Int64 orderLineID,SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("DELETE FROM WMS_OrderLine WHERE orderLineID = @OrderLineID", connection,transaction))
            {
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;

                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }

        /// <summary>
        /// Delete OrderLine with adding changelog 
        /// </summary>
        /// <param name="orderLineID">orderline id</param>
        /// <param name="ModuleID">module id</param>
        /// <param name="UserID">user id</param>
        /// <param name="Submodule">sub module</param>
        /// <param name="cn">sql connection</param>
        /// <param name="tran">sql transaction</param>
        public static void DeleteOrderLineWithLog(Int64 orderLineID, int ModuleID, int UserID, string Submodule, SqlConnection cn, SqlTransaction tran) 
        {
            bool success = DeleteOrderLine(orderLineID, cn, tran);

            if (success)
            {
                string Description = string.Format("OrderLine# {0} has been deleted.", orderLineID);

                InsertChangeLog(ModuleID, UserID, Submodule, Actions.Delete, Description, cn, tran);
            }
            else 
            {
                throw new Exception("Delete OrderLine Failed!");
            }
        }

        /// <summary>
        /// update wms_orderheader
        /// </summary>
        /// <param name="orderHeaderID"></param>
        /// <param name="statusID"></param>
        /// <param name="updatedBy"></param>
        /// <param name="updatedDate"></param>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public static bool UpdateOrderHeader(long orderHeaderID, byte statusID, int updatedBy, DateTime updatedDate, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderHeader SET Status = @Status, UpdatedBy = @UpdatedBy, UpatedDate = @UpatedDate WHERE orderHeaderID = @OrderHeaderID", connection))
            {
                cmd.Transaction = transaction;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = updatedDate;
                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }

        public static void UpdateOrderHeaderStatusWithLog(long orderHeaderID, byte statusID, DateTime updatedDate, int ModuleID, int UserID, string Submodule, SqlConnection cn, SqlTransaction tran) 
        {
            bool success = UpdateOrderHeader(orderHeaderID, statusID, UserID, updatedDate, cn, tran);

            if (success)
            {
                string Description = string.Format("OrderHeader# {0} status has been updated to {1}.", orderHeaderID, statusID);

                InsertChangeLog(ModuleID, UserID, Submodule, Actions.Update, Description, cn, tran);
            }
            else 
            {
                throw new Exception("Update Orderheader Failed!");
            }
        }

        /// <summary>
        /// update wms_orderheader
        /// </summary>
        /// <param name="orderHeaderID"></param>
        /// <param name="ShipmentDate"></param>
        /// <param name="statusID"></param>
        /// <param name="updatedBy"></param>
        /// <param name="updatedDate"></param>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public static bool UpdateOrderHeader(long orderHeaderID, DateTime? ShipmentDate, byte statusID, int updatedBy, DateTime updatedDate, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderHeader SET ShipmentDate=@ShipmentDate, Status = @Status, UpdatedBy = @UpdatedBy, UpatedDate = @UpatedDate WHERE orderHeaderID = @OrderHeaderID", connection))
            {
                cmd.Transaction = transaction;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;
                cmd.Parameters.Add("@ShipmentDate", SqlDbType.SmallDateTime).Value = (object)ShipmentDate ?? DBNull.Value;
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = updatedDate;
                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }

        /// <summary>
        /// update wms_orderheader
        /// </summary>
        /// <param name="orderHeaderID"></param>
        /// <param name="CourierID"></param>
        /// <param name="AWBillNo"></param>
        /// <param name="statusID"></param>
        /// <param name="updatedBy"></param>
        /// <param name="updatedDate"></param>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public static bool UpdateOrderHeader(long orderHeaderID, string CourierID, string AWBillNo, byte statusID, int updatedBy, DateTime updatedDate, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderHeader SET Status = @Status, CourierID = @CourierID, ForwardOrderRef =@ForwardOrderRef, UpdatedBy = @UpdatedBy, UpatedDate = @UpatedDate WHERE orderHeaderID = @OrderHeaderID", connection))
            {
                cmd.Transaction = transaction;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = updatedDate;
                cmd.Parameters.Add("@CourierID", SqlDbType.Char).Value = CourierID;
                cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = AWBillNo;
                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }

        /// <summary>
        /// update wms_orderheader
        /// </summary>
        /// <param name="orderHeaderID"></param>
        /// <param name="AWBillNo"></param>
        /// <param name="statusID"></param>
        /// <param name="updatedBy"></param>
        /// <param name="updatedDate"></param>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public static bool UpdateOrderHeader(long orderHeaderID, string AWBillNo, byte statusID, int updatedBy, DateTime updatedDate, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderHeader SET Status = @Status, ForwardOrderRef =@ForwardOrderRef, UpdatedBy = @UpdatedBy, UpatedDate = @UpatedDate WHERE orderHeaderID = @OrderHeaderID", connection))
            {
                cmd.Transaction = transaction;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = orderHeaderID;
                cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = statusID;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = updatedDate;
                cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = AWBillNo;
                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }

        /// <summary>
        /// Update Orderheader
        /// </summary>
        /// <param name="wMS_OrderHeader">orderheader object</param>
        /// <returns></returns>
        public static bool UpdateOrderHeader(OrderHeader wMS_OrderHeader, SqlConnection conn, SqlTransaction trans)
        {
            SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderHeader SET OrderNo = @OrderNo, QNDBOrderNo = @QNDBOrderNo, OrderDate = @OrderDate, ShipmentDate = @ShipmentDate, OrderTypeID = @OrderTypeID, CourierID = @CourierID, CustomerReference = @CustomerReference, DocumentReference = @DocumentReference, ExternalReference = @ExternalReference, ForwardOrderRef = @ForwardOrderRef, IsBOM = @IsBOM, WarehouseSupplimentID = @WarehouseSupplimentID, ParentID = @ParentID, Status = @Status, UpdatedBy = @UpdatedBy, UpatedDate = @UpatedDate, ToWarehouseID = @ToWarehouseID, ISMCounter = @ISMCounter, CountryCode = @CountryCode, Remarks = @Remarks, SubOrderType = @SubOrderType, OrderYear = @OrderYear, OrderWeek = @OrderWeek, PONo=@PONo, PODocType=@PODocType  WHERE orderHeaderID = @OrderHeaderID", conn, trans);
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

            int ret = cmd.ExecuteNonQuery();
            return ret == 1;            
        }

        public static void UpdateOrderHeaderWithLog(OrderHeader orderheader, int ModuleID, int UserID, string Submodule, SqlConnection cn, SqlTransaction trans) 
        {
            bool issuccess = UpdateOrderHeader(orderheader, cn, trans);

            if (issuccess)
            {
                string description = string.Format("OrderHeader# {0} has been updated", orderheader.OrderHeaderID);

                InsertChangeLog(ModuleID, UserID, Submodule, Actions.Update, description, cn, trans);
            }
            else 
            {
                throw new Exception("Update OrderHeader Failed!");
            }
        }

        /// <summary>
        /// Delete OrderHeader
        /// </summary>
        /// <param name="orderHeaderID">orderheader id</param>
        /// <param name="connection">sql connection</param>
        /// <param name="transaction">sql transaction</param>
        /// <returns>bool</returns>
        public static bool DeleteOrderHeader(Int64 orderHeaderID, SqlConnection connection, SqlTransaction transaction)
        {

            SqlCommand cmd = new SqlCommand(@"DELETE FROM WMS_ProductTransaction  WHERE orderHeaderID = @OrderHeaderID1;  
                                              DELETE FROM WMS_Inventory WHERE OrderlineID IN (SELECT OrderLineID FROM WMS_OrderLine WHERE orderHeaderID = @OrderHeaderID2); 
                                              DELETE FROM WMS_OrderLine WHERE orderHeaderID = @OrderHeaderID3;
                                              DELETE FROM WMS_OrderHeader WHERE orderHeaderID = @OrderHeaderID4;", connection, transaction);
            cmd.Parameters.Add("@OrderHeaderID1", SqlDbType.BigInt).Value = orderHeaderID;
            cmd.Parameters.Add("@OrderHeaderID2", SqlDbType.BigInt).Value = orderHeaderID;
            cmd.Parameters.Add("@OrderHeaderID3", SqlDbType.BigInt).Value = orderHeaderID;
            cmd.Parameters.Add("@OrderHeaderID4", SqlDbType.BigInt).Value = orderHeaderID;

            int ret = cmd.ExecuteNonQuery();
            return ret >= 1;
        }

        /// <summary>
        /// Delete OrderHeader with adding changelog
        /// </summary>
        /// <param name="orderHeaderID">orderheader id</param>
        /// <param name="ModuleID">module id</param>
        /// <param name="UserID">user id</param>
        /// <param name="Submodule">sub module</param>
        /// <param name="cn">sql connection</param>
        /// <param name="tran">sql transaction</param>
        public static void DeleteOrderHeaderWithLog(Int64 orderHeaderID, int ModuleID, int UserID, string Submodule, SqlConnection cn, SqlTransaction tran) 
        {
            bool success = DeleteOrderHeader(orderHeaderID, cn, tran);

            if (success)
            {
                string Description = string.Format("OrderHeader# {0} has been deleted",orderHeaderID);

                InsertChangeLog(ModuleID, UserID, Submodule, Actions.Delete, Description, cn, tran);
            }
            else 
            {
                throw new Exception("Delete OrderHeader Failed!");
            }
        }

        /// <summary>
        /// insert wms_orderheader
        /// </summary>
        /// <param name="wMS_OrderHeader"></param>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public static int InsertOrderHeader(OrderHeader wMS_OrderHeader, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("INSERT INTO WMS_OrderHeader (OrderNo, QNDBOrderNo, OrderDate, ShipmentDate, OrderTypeID, CourierID, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, IsBOM, WarehouseSupplimentID, ParentID, Status, UpdatedBy, UpatedDate, ToWarehouseID, ISMCounter, CountryCode, Remarks, SubOrderType, OrderYear, OrderWeek, PONo, PODocType) VALUES (@OrderNo, @QNDBOrderNo, @OrderDate, @ShipmentDate, @OrderTypeID, @CourierID, @CustomerReference, @DocumentReference, @ExternalReference, @ForwardOrderRef, @IsBOM, @WarehouseSupplimentID, @ParentID, @Status, @UpdatedBy, @UpatedDate, @ToWarehouseID, @ISMCounter, @CountryCode, @Remarks, @SubOrderType, @OrderYear, @OrderWeek, @PONo, @PODocType);SELECT SCOPE_IDENTITY()", connection))
            {
                cmd.Transaction = transaction;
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

                int ret = Convert.ToInt32(cmd.ExecuteScalar());
                return ret;
            }
        }

        /// <summary>
        /// insert Insert Order Header with Child object OrderLines, ProductTransactions
        /// </summary>
        /// <param name="wMS_OrderHeader"></param>
        /// <param name="connection">SQL Connection</param>
        /// <param name="transaction">SQL Transaction</param>
        /// <returns>If failed, return false, else return true</returns>
        public static string InsertOrderHeader(OrderHeader wMS_OrderHeader, int userID,int moduleID, SqlConnection connection, SqlTransaction transaction)
        {
            var ErrorMsg = string.Empty;
            //bool InsertOHSuccess = false;
            //bool InsertOLSuccess = false;
            //bool InsertPTSuccess = false;
            long orderheaderId = 0;

            try
            {
                using (SqlCommand cmd = new SqlCommand("INSERT INTO WMS_OrderHeader (OrderNo, QNDBOrderNo, OrderDate, ShipmentDate, OrderTypeID, CourierID, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, IsBOM, WarehouseSupplimentID, ParentID, Status, UpdatedBy, UpatedDate, ToWarehouseID, ISMCounter, CountryCode, Remarks, SubOrderType, OrderYear, OrderWeek, PONo, PODocType) VALUES (@OrderNo, @QNDBOrderNo, @OrderDate, @ShipmentDate, @OrderTypeID, @CourierID, @CustomerReference, @DocumentReference, @ExternalReference, @ForwardOrderRef, @IsBOM, @WarehouseSupplimentID, @ParentID, @Status, @UpdatedBy, @UpatedDate, @ToWarehouseID, @ISMCounter, @CountryCode, @Remarks, @SubOrderType, @OrderYear, @OrderWeek, @PONo, @PODocType);SELECT SCOPE_IDENTITY()", connection))
                {
                    cmd.Transaction = transaction;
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

                    var ret = cmd.ExecuteScalar();

                    if (ret != null)
                    {
                        orderheaderId = Convert.ToInt64(ret);

                        if (BaseWMS.Settings.EnableChangelog)
                        {
                            WMSDBService.InsertChangeLog(
                                moduleID,userID, "STConfirmShipment", Actions.Add,
                                String.Format("Order No# {0} has been created.", ret),connection,transaction);
                        }
                    }
                    else
                        return string.Format("Insert Order No# {0} failed", wMS_OrderHeader.OrderNo);
                }

                if (wMS_OrderHeader.OrderLines != null)
                {
                    foreach (BLL.WMS.OrderLine item in wMS_OrderHeader.OrderLines)
                    {
                        try
                        {
                            var sqlquery = new SqlCommand("WMS_InsertOrderline", connection, transaction);
                            sqlquery.CommandType = CommandType.StoredProcedure;
                            sqlquery.Parameters.AddWithValue("@OrderHeaderID", orderheaderId);
                            sqlquery.Parameters.AddWithValue("@ProductSupplimentID", item.ProductSupplimentID);
                            sqlquery.Parameters.AddWithValue("@SubProductSupplimentID", item.SubProductSupplimentID);
                            sqlquery.Parameters.AddWithValue("@Quantity", item.Quantity);
                            sqlquery.Parameters.AddWithValue("@SubQuantity", item.SubQuantity);
                            sqlquery.Parameters.AddWithValue("@PutAwayQuantity", item.PutAwayQuantity);
                            sqlquery.Parameters.AddWithValue("@SUOM", item.SUOM);
                            sqlquery.Parameters.AddWithValue("@BatchNo", item.BatchNo);
                            sqlquery.Parameters.AddWithValue("@LineInfo", item.LineInfo);
                            sqlquery.Parameters.AddWithValue("@Status", item.Status);
                            sqlquery.Parameters.AddWithValue("@UpdatedBy", item.UpdatedBy);
                            sqlquery.Parameters.AddWithValue("@UpdatedDate", item.UpdatedDate);
                            sqlquery.Parameters.AddWithValue("@ParentID", item.ParentID);
                            sqlquery.Parameters.AddWithValue("@Remarks", item.Remarks);
                            sqlquery.Parameters.AddWithValue("@ShipNo", item.ShipNo);
                            sqlquery.Parameters.AddWithValue("@QCQty", item.QCQty);
                            sqlquery.Parameters.AddWithValue("@LotNo", item.LotNo);
                            sqlquery.Parameters.AddWithValue("@Description", item.Description);
                            sqlquery.Parameters.AddWithValue("@LMID", item.LMID);
                            sqlquery.Parameters.AddWithValue("@LMID1", item.LMID1);
                            sqlquery.Parameters.AddWithValue("@PONo", item.PONo);
                            sqlquery.Parameters.AddWithValue("@ItemNoOfPO", item.ItemNoOfPO);
                            sqlquery.Parameters.AddWithValue("@isDelete", item.IsDelete);
                            sqlquery.Parameters.AddWithValue("@ItemCat", item.ItemCat);
                            sqlquery.Parameters.AddWithValue("@AccCategory", item.AccCategory);
                            sqlquery.Parameters.AddWithValue("@StorageLoc", item.StorageLoc);
                            sqlquery.Parameters.AddWithValue("@SerialNum", item.SerialNum);
                            sqlquery.Parameters.AddWithValue("@IsChgProd", item.IsChgProd);
                            sqlquery.Parameters.AddWithValue("@IsCusKit", item.IsCusKit);

                            var orderlineid = 0d;
                            sqlquery.Parameters.AddWithValue("@OrderLineID", orderlineid);
                            sqlquery.Parameters["@OrderLineID"].Direction = ParameterDirection.Output;

                            var result = sqlquery.ExecuteNonQuery();

                            if (result == 0)
                            {
                                throw new Exception("Stored procedures WMS_InsertOrderline fail to exectue.");
                            }
                            else
                            {
                                //InsertOLSuccess = true;

                                var resultOrderLineID = Convert.ToInt64(sqlquery.Parameters["@OrderLineID"].Value.ToString());

                                if (BaseWMS.Settings.EnableChangelog)
                                {
                                    WMSDBService.InsertChangeLog(
                                    moduleID,userID, "STConfirmShipment", Actions.Add,
                                    String.Format("OrderLine No# {0} has been created.", resultOrderLineID), connection, transaction);
                                }
                            }
                            //var resultOrderLineID = Convert.ToInt32(sqlquery.Parameters["@OrderLineID"].Value.ToString());
                            //return resultOrderLineID;
                        }
                        catch (Exception ex)
                        {
                            throw;
                        }
                    }
                }

                if (wMS_OrderHeader.ProductTransactions != null)
                {
                    // insert the child ProductTransaction
                    foreach (BLL.WMS.ProductTransaction item in wMS_OrderHeader.ProductTransactions)
                    {
                        SqlCommand cmd = new SqlCommand("INSERT INTO WMS_ProductTransaction (LMID, Quantity, TransactionDate, FromLocation, ToLocation, TransTypeID, OrderHeaderID, WarehouseSupplimentID, UpdatedBy, UpdatedDate, TransactionNo) VALUES (@LMID, @Quantity, @TransactionDate, @FromLocation, @ToLocation, @TransTypeID, @OrderHeaderID, @WarehouseSupplimentID, @UpdatedBy, @UpdatedDate, @TransactionNo);SELECT SCOPE_IDENTITY()", connection,transaction);
                        //cmd.Parameters.Add("@TransactionID", SqlDbType.BigInt).Value = wMS_ProductTransaction.TransactionID;
                        cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = (object)item.LMID ?? DBNull.Value;
                        cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = (object)item.Quantity ?? DBNull.Value;
                        cmd.Parameters.Add("@TransactionDate", SqlDbType.SmallDateTime).Value = (object)item.TransactionDate ?? DBNull.Value;
                        cmd.Parameters.Add("@FromLocation", SqlDbType.BigInt).Value = (object)item.FromLocation ?? DBNull.Value;
                        cmd.Parameters.Add("@ToLocation", SqlDbType.BigInt).Value = (object)item.ToLocation ?? DBNull.Value;
                        cmd.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = (object)item.TransTypeID ?? DBNull.Value;
                        cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)item.OrderHeaderID ?? DBNull.Value;
                        cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = (object)item.WarehouseSupplimentID ?? DBNull.Value;
                        cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)item.UpdatedBy ?? DBNull.Value;
                        cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)item.UpdatedDate ?? DBNull.Value;
                        cmd.Parameters.Add("@TransactionNo", SqlDbType.Decimal).Value = (object)item.TransactionNo ?? DBNull.Value;

                        var ret = cmd.ExecuteScalar();

                        if (ret != null)
                        {
                            long transactionID = Convert.ToInt64(ret);

                            //InsertPTSuccess = true;

                            WMSDBService.InsertChangeLog(
                            moduleID,userID, "STConfirmShipment", Actions.Add,
                            String.Format("ProductTransaction No# {0} has been created.", transactionID), connection, transaction);
                        }
                        else
                        {
                            return string.Format("Insert Product Transaction LMID# {0} failed", item.LMID);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMsg = string.Format("Insert Order No# {0} failed", wMS_OrderHeader.OrderNo);
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ErrorMsg, userID, ex.StackTrace);
                return ErrorMsg;
            }
            return ErrorMsg;
        }

        public static string InsertOrderHeader(OrderHeader wMS_OrderHeader, int userID, int moduleID, ref long orderheaderid, SqlConnection connection, SqlTransaction transaction)
        {
            var ErrorMsg = string.Empty;

            try
            {
                using (SqlCommand cmd = new SqlCommand("INSERT INTO WMS_OrderHeader (OrderNo, QNDBOrderNo, OrderDate, ShipmentDate, OrderTypeID, CourierID, CustomerReference, DocumentReference, ExternalReference, ForwardOrderRef, IsBOM, WarehouseSupplimentID, ParentID, Status, UpdatedBy, UpatedDate, ToWarehouseID, ISMCounter, CountryCode, Remarks, SubOrderType, OrderYear, OrderWeek, PONo, PODocType) VALUES (@OrderNo, @QNDBOrderNo, @OrderDate, @ShipmentDate, @OrderTypeID, @CourierID, @CustomerReference, @DocumentReference, @ExternalReference, @ForwardOrderRef, @IsBOM, @WarehouseSupplimentID, @ParentID, @Status, @UpdatedBy, @UpatedDate, @ToWarehouseID, @ISMCounter, @CountryCode, @Remarks, @SubOrderType, @OrderYear, @OrderWeek, @PONo, @PODocType);SELECT SCOPE_IDENTITY()", connection))
                {
                    cmd.Transaction = transaction;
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

                    var ret = cmd.ExecuteScalar();

                    if (ret != null)
                    {
                        orderheaderid = Convert.ToInt64(ret);

                        if (BaseWMS.Settings.EnableChangelog)
                        {
                            WMSDBService.InsertChangeLog(
                                moduleID, userID, "STConfirmShipment", Actions.Add,
                                String.Format("Order No# {0} has been created.", ret), connection, transaction);
                        }
                    }
                    else
                        return string.Format("Insert Order No# {0} failed", wMS_OrderHeader.OrderNo);
                }

                if (wMS_OrderHeader.OrderLines != null)
                {
                    foreach (BLL.WMS.OrderLine item in wMS_OrderHeader.OrderLines)
                    {
                        try
                        {
                            var sqlquery = new SqlCommand("WMS_InsertOrderline", connection, transaction);
                            sqlquery.CommandType = CommandType.StoredProcedure;
                            sqlquery.Parameters.AddWithValue("@OrderHeaderID", orderheaderid);
                            sqlquery.Parameters.AddWithValue("@ProductSupplimentID", item.ProductSupplimentID);
                            sqlquery.Parameters.AddWithValue("@SubProductSupplimentID", item.SubProductSupplimentID);
                            sqlquery.Parameters.AddWithValue("@Quantity", item.Quantity);
                            sqlquery.Parameters.AddWithValue("@SubQuantity", item.SubQuantity);
                            sqlquery.Parameters.AddWithValue("@PutAwayQuantity", item.PutAwayQuantity);
                            sqlquery.Parameters.AddWithValue("@SUOM", item.SUOM);
                            sqlquery.Parameters.AddWithValue("@BatchNo", item.BatchNo);
                            sqlquery.Parameters.AddWithValue("@LineInfo", item.LineInfo);
                            sqlquery.Parameters.AddWithValue("@Status", item.Status);
                            sqlquery.Parameters.AddWithValue("@UpdatedBy", item.UpdatedBy);
                            sqlquery.Parameters.AddWithValue("@UpdatedDate", item.UpdatedDate);
                            sqlquery.Parameters.AddWithValue("@ParentID", item.ParentID);
                            sqlquery.Parameters.AddWithValue("@Remarks", item.Remarks);
                            sqlquery.Parameters.AddWithValue("@ShipNo", item.ShipNo);
                            sqlquery.Parameters.AddWithValue("@QCQty", item.QCQty);
                            sqlquery.Parameters.AddWithValue("@LotNo", item.LotNo);
                            sqlquery.Parameters.AddWithValue("@Description", item.Description);
                            sqlquery.Parameters.AddWithValue("@LMID", item.LMID);
                            sqlquery.Parameters.AddWithValue("@LMID1", item.LMID1);
                            sqlquery.Parameters.AddWithValue("@PONo", item.PONo);
                            sqlquery.Parameters.AddWithValue("@ItemNoOfPO", item.ItemNoOfPO);
                            sqlquery.Parameters.AddWithValue("@isDelete", item.IsDelete);
                            sqlquery.Parameters.AddWithValue("@ItemCat", item.ItemCat);
                            sqlquery.Parameters.AddWithValue("@AccCategory", item.AccCategory);
                            sqlquery.Parameters.AddWithValue("@StorageLoc", item.StorageLoc);
                            sqlquery.Parameters.AddWithValue("@SerialNum", item.SerialNum);
                            sqlquery.Parameters.AddWithValue("@IsChgProd", item.IsChgProd);
                            sqlquery.Parameters.AddWithValue("@IsCusKit", item.IsCusKit);

                            var orderlineid = 0d;
                            sqlquery.Parameters.AddWithValue("@OrderLineID", orderlineid);
                            sqlquery.Parameters["@OrderLineID"].Direction = ParameterDirection.Output;

                            var result = sqlquery.ExecuteNonQuery();

                            if (result == 0)
                            {
                                throw new Exception("Stored procedures WMS_InsertOrderline fail to exectue.");
                            }
                            else
                            {
                                //InsertOLSuccess = true;

                                var resultOrderLineID = Convert.ToInt64(sqlquery.Parameters["@OrderLineID"].Value.ToString());

                                if (BaseWMS.Settings.EnableChangelog)
                                {
                                    WMSDBService.InsertChangeLog(
                                    moduleID, userID, "STConfirmShipment", Actions.Add,
                                    String.Format("OrderLine No# {0} has been created.", resultOrderLineID), connection, transaction);
                                }
                            }
                            //var resultOrderLineID = Convert.ToInt32(sqlquery.Parameters["@OrderLineID"].Value.ToString());
                            //return resultOrderLineID;
                        }
                        catch (Exception ex)
                        {
                            throw;
                        }
                    }
                }

                if (wMS_OrderHeader.ProductTransactions != null)
                {
                    // insert the child ProductTransaction
                    foreach (BLL.WMS.ProductTransaction item in wMS_OrderHeader.ProductTransactions)
                    {
                        SqlCommand cmd = new SqlCommand("INSERT INTO WMS_ProductTransaction (LMID, Quantity, TransactionDate, FromLocation, ToLocation, TransTypeID, OrderHeaderID, WarehouseSupplimentID, UpdatedBy, UpdatedDate, TransactionNo) VALUES (@LMID, @Quantity, @TransactionDate, @FromLocation, @ToLocation, @TransTypeID, @OrderHeaderID, @WarehouseSupplimentID, @UpdatedBy, @UpdatedDate, @TransactionNo);SELECT SCOPE_IDENTITY()", connection, transaction);
                        //cmd.Parameters.Add("@TransactionID", SqlDbType.BigInt).Value = wMS_ProductTransaction.TransactionID;
                        cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = (object)item.LMID ?? DBNull.Value;
                        cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = (object)item.Quantity ?? DBNull.Value;
                        cmd.Parameters.Add("@TransactionDate", SqlDbType.SmallDateTime).Value = (object)item.TransactionDate ?? DBNull.Value;
                        cmd.Parameters.Add("@FromLocation", SqlDbType.BigInt).Value = (object)item.FromLocation ?? DBNull.Value;
                        cmd.Parameters.Add("@ToLocation", SqlDbType.BigInt).Value = (object)item.ToLocation ?? DBNull.Value;
                        cmd.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = (object)item.TransTypeID ?? DBNull.Value;
                        cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)item.OrderHeaderID ?? DBNull.Value;
                        cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = (object)item.WarehouseSupplimentID ?? DBNull.Value;
                        cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)item.UpdatedBy ?? DBNull.Value;
                        cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)item.UpdatedDate ?? DBNull.Value;
                        cmd.Parameters.Add("@TransactionNo", SqlDbType.Decimal).Value = (object)item.TransactionNo ?? DBNull.Value;

                        var ret = cmd.ExecuteScalar();

                        if (ret != null)
                        {
                            long transactionID = Convert.ToInt64(ret);

                            //InsertPTSuccess = true;

                            WMSDBService.InsertChangeLog(
                            moduleID, userID, "STConfirmShipment", Actions.Add,
                            String.Format("ProductTransaction No# {0} has been created.", transactionID), connection, transaction);
                        }
                        else
                        {
                            return string.Format("Insert Product Transaction LMID# {0} failed", item.LMID);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMsg = string.Format("Insert Order No# {0} failed", wMS_OrderHeader.OrderNo);
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ErrorMsg, userID, ex.StackTrace);
                return ErrorMsg;
            }
            return ErrorMsg;
        }


        /// <summary>
        /// Update Order line 
        /// </summary>
        /// <param name="orderLineID">OrderLine ID</param>
        /// <param name="lineInfo">Line information</param>
        /// <param name="status">Status</param>
        /// <param name="updatedBy">Updated By who</param>
        /// <param name="updatedDate">Updated Date</param>
        /// <returns>Return true if successful, else false</returns>
        public static bool UpdateOrderLineWithChangeLog(Int64 orderLineID, string lineInfo, string status, int updatedBy, DateTime updatedDate, SqlConnection cn, SqlTransaction tran)
        {
            bool ret; 
            try
            {
                if (BaseWMS.Settings.EnableChangelog)
                {
                    OrderLine orderline = OrderLine.GetOrderLineByID(orderLineID);
                    if (status == OrderlineStatus.OnHold.ToString())
                    {
                        if (orderline != null)
                        {
                            User user = User.GetUserByID(updatedBy);
                            InsertChangeLog(Convert.ToInt32(Modules.HoldShipment),
                            updatedBy, orderline.ShipNo.ToString(), Actions.Update,
                            String.Format("ShipNo # {0}  has been put on hold by {1}. {2}", orderline.ShipNo, user.DefaultLookUpText, String.IsNullOrEmpty(lineInfo) ? "" : "Remarks : " + lineInfo), cn, tran);
                        }
                    }
                    else if (status != OrderlineStatus.OnHold.ToString())
                    {
                        if (orderline != null)
                        {
                            if (orderline.Status == OrderlineStatus.OnHold.ToString())
                            {
                                User user = User.GetUserByID(updatedBy);
                                InsertChangeLog(Convert.ToInt32(Modules.ReleaseShipment),
                                updatedBy, orderline.ShipNo.ToString(), Actions.Update,
                                String.Format("ShipNo # {0}  has been released by {1}. {2}", orderline.ShipNo, user.DefaultLookUpText, String.IsNullOrEmpty(lineInfo) ? "" : "Remarks : " + lineInfo), cn, tran);
                            }
                            else
                            {
                                InsertChangeLog(Convert.ToInt32(Modules.New_Shipments),
                                    updatedBy, "", Actions.Update,
                                    String.Format("Orderline ID# {0} status has been updated to {1}.", orderLineID, status), cn, tran);
                            }
                        }
                    }
                }
                ret = UpdateOrderLine(orderLineID,
                    lineInfo,
                    status,
                    updatedBy,
                    updatedDate, cn, tran);
            }
            catch (Exception ex)
            {
                ret = false;
                throw;
            }
            return ret;
        }

        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     17-June-2011  Kerry Guo           Add functions for Transfer shipments
        /// <summary>
        /// Insert product transaction
        /// </summary>
        /// <param name="pTransactionList">ProductTransaction list</param>
        /// <param name="connection">SQL Connection</param>
        /// <param name="transaction">SQL Transaction</param>
        /// <returns>Return Row Infected</returns>
        public static int InsertProductTransaction(QI.BLL.WMS.ProductTransaction.ListProductTransaction pTransactionList, SqlConnection connection, SqlTransaction transaction)
        {
            string sql = string.Empty;
            SqlCommand sqlCommand;
            int return_rows = 0;

            foreach (ProductTransaction trans in pTransactionList)
            {
                // Modified by Jay Chung(2011-3-29) for including OrderLineID in Product Transaction
                sql = "INSERT INTO WMS_ProductTransaction (LMID, Quantity, TransactionDate, FromLocation, ToLocation, TransTypeID, OrderHeaderID, WarehouseSupplimentID, UpdatedBy, UpdatedDate, TransactionNo, OrderLineID) VALUES (@LMID, @Quantity, @TransactionDate, @FromLocation, @ToLocation, @TransTypeID, @OrderHeaderID, @WarehouseSupplimentID, @UpdatedBy, @UpdatedDate, @TransactionNo, @OrderLineID)";
                sqlCommand = new SqlCommand(sql, connection, transaction);
                sqlCommand.CommandType = CommandType.Text;
                sqlCommand.Parameters.Add("@LMID", SqlDbType.VarChar).Value = (object)trans.LMID ?? DBNull.Value;
                sqlCommand.Parameters.Add("@Quantity", SqlDbType.Int).Value = (object)trans.Quantity ?? DBNull.Value;
                sqlCommand.Parameters.Add("@TransactionDate", SqlDbType.SmallDateTime).Value = (object)trans.TransactionDate ?? DBNull.Value;
                sqlCommand.Parameters.Add("@FromLocation", SqlDbType.BigInt).Value = (object)trans.FromLocation ?? DBNull.Value;
                sqlCommand.Parameters.Add("@ToLocation", SqlDbType.BigInt).Value = (object)trans.ToLocation ?? DBNull.Value;
                sqlCommand.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = (object)trans.TransTypeID ?? DBNull.Value;
                sqlCommand.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)trans.OrderHeaderID ?? DBNull.Value;
                sqlCommand.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = (object)trans.WarehouseSupplimentID ?? DBNull.Value;
                sqlCommand.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)trans.UpdatedBy ?? DBNull.Value;
                sqlCommand.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)trans.UpdatedDate ?? DBNull.Value;
                sqlCommand.Parameters.Add("@TransactionNo", SqlDbType.Decimal).Value = (object)null ?? DBNull.Value;
                sqlCommand.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = (object)trans.OrderLineID ?? DBNull.Value;

                return_rows = sqlCommand.ExecuteNonQuery();

                //BizObject.PurgeCacheItems("WMS_ProductTransaction");
            }

            return return_rows;
        }

        /// <summary>
        /// update wms_orderline by orderheaderid
        /// </summary>
        /// <param name="orderheaderID">Order Header ID</param>
        /// <param name="status">Order Line Status to update</param>
        /// <param name="updatedBy">User ID</param>
        /// <param name="updatedDate">Update Date</param>
        /// <param name="connection">SQL Connection</param>
        /// <param name="transaction">SQL Transaction</param>
        /// <returns></returns>
        public static bool UpdateOrderlineByOrderHeaderID(long orderheaderID, string status, int updatedBy, DateTime updatedDate, SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET Status = @Status, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE orderheaderID = @orderheaderID", connection))
            {
                cmd.Transaction = transaction;
                cmd.Parameters.Add("@orderheaderID", SqlDbType.BigInt).Value = orderheaderID;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = status;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = updatedBy;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = updatedDate;
                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }        
        //     End Revisions -----------------------------------------------------------------


        //     Revisions -----------------------------------------------------------------
        //     Date          Name                Description
        //     12-July-2011  Steven Zhang        Add functions for Incoming \ Putaway
        #region Incoming Putaway relevant function updated
        /// <summary>
        /// Update the LMID of an orderline
        /// </summary>
        /// <param name="orderLineID">OrderLine ID</param>
        /// <param name="LMID">Result LMID</param>
        /// <param name="connWMS">Sql connection</param>
        /// <param name="tranWMS">Sql transaction</param>
        /// <returns></returns>
        public static bool UpdateOrderLineLMID(Int64 orderLineID, string LMID, SqlConnection connWMS, SqlTransaction tranWMS)
        {
            try
            {
                using (var cmd = new SqlCommand("UPDATE WMS_OrderLine SET LMID1=@LMID, UpdatedDate = getdate() WHERE orderLineID = @OrderLineID", connWMS))
                {
                    cmd.Transaction = tranWMS;
                    cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineID;
                    cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = LMID;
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

        /// <summary>
        /// Find out if there is records with specific orderline status and specific OrderHeader ID
        /// </summary>
        /// <param name="OrderHeaderID">OrderHeader ID</param>
        /// <param name="OrderLineStatus">OrderLine status using for search criteria</param>
        /// <param name="connWMS">Sql connection</param>
        /// <param name="tranWMS">Sql transaction</param>
        /// <returns>Return true if larger than 1 records found, else return false</returns>
        public static bool IsOrderCompleted(Int64 OrderHeaderID, string OrderLineStatus, SqlConnection connWMS, SqlTransaction tranWMS)
        {
            try
            {
                string SQLString = "SELECT COUNT(*) FROM (SELECT  WMS_OrderHeader.*,(SELECT COUNT(*) FROM WMS_OrderLine WHERE WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID) AS NoOfRec,"
                             + " (SELECT COUNT(*) FROM WMS_OrderLine WHERE WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID AND WMS_OrderLine.Status=@Status) AS NoOfStatusRec "
                             + " FROM  WMS_OrderHeader) AS T WHERE NoOfRec = NoOfStatusRec  AND OrderHeaderID=@OrderHeaderID ";

                SqlCommand cmd = new SqlCommand(SQLString, connWMS);
                cmd.Transaction = tranWMS;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = OrderLineStatus;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = OrderHeaderID;

                return ((int)cmd.ExecuteScalar() == 1);
            }
            catch
            {
                return false;
                throw;
            }
        }

        /// <summary>
        /// Insert LMIDLink2 into database
        /// </summary>
        /// <param name="whichtable">Indicate which table should be inserted, 2 options: 2 and others.</param>
        /// <param name="temp">The LMIDLink2 for inserted</param>
        /// <param name="connWMS">Sql connection</param>
        /// <param name="tranWMS">sql transaction</param>
        /// <returns>Return OrderHeader ID for the LMIDLink2 inserted</returns>
        public static int InsertLMIDLink2(int whichtable, LMIDLink2 temp, SqlConnection connWMS, SqlTransaction tranWMS)
        {
            try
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
                SqlCommand cmd = new SqlCommand(strSQL, connWMS);
                cmd.Transaction = tranWMS;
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

                int ret = Convert.ToInt32(cmd.ExecuteNonQuery());
                return ret;
            }
            catch
            {
                throw;
            }
        }
        #endregion
        //     End Revisions -----------------------------------------------------------------

        /// <summary>
        /// update orderline
        /// </summary>
        /// <param name="orderLineDetails"></param>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public static bool UpdateOrderLine(OrderLine orderLineDetails,SqlConnection connection,SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET OrderHeaderID = @OrderHeaderID, ProductSupplimentID = @ProductSupplimentID, " +
                "SubProductSupplimentID = @SubProductSupplimentID, Quantity = @Quantity, SubQuantity = @SubQuantity, PutAwayQuantity = @PutAwayQuantity, " +
                "SUOM = @SUOM, BatchNo = @BatchNo, LineInfo = @LineInfo, Status = @Status, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, " +
                "ParentID = @ParentID, Remarks = @Remarks, ShipNo = @ShipNo, QCQty = @QCQty, LotNo = @LotNo, Description = @Description, " +
                "LMID = @LMID, LMID1 = @LMID1, PONo=@PONo, ItemNoOfPO=@ItemNoOfPO, IsDelete=@isDelete, ItemCat=@ItemCat, " +
                "AccCategory=@AccCategory, StorageLoc=@StorageLoc, IsChgProd = @IsChgProd, IsCusKit = @IsCusKit WHERE orderLineID = @OrderLineID", connection,transaction))
            {
                //SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderLine SET OrderHeaderID = @OrderHeaderID, ProductSupplimentID = @ProductSupplimentID, SubProductSupplimentID = @SubProductSupplimentID, Quantity = @Quantity, SubQuantity = @SubQuantity, PutAwayQuantity = @PutAwayQuantity, SUOM = @SUOM, BatchNo = @BatchNo, LineInfo = @LineInfo, Status = @Status, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate, ParentID = @ParentID, Remarks = @Remarks, ShipNo = @ShipNo, QCQty = @QCQty, LotNo = @LotNo, Description = @Description, LMID = @LMID, LMID1 = @LMID1, PONo=@PONo, ItemNoOfPO=@ItemNoOfPO, IsDelete=@isDelete, ItemCat=@ItemCat, AccCategory=@AccCategory, StorageLoc=@StorageLoc, SerialNum=@SerialNum WHERE orderLineID = @OrderLineID", cn);
                
                cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = orderLineDetails.OrderLineID;
                cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = (object)orderLineDetails.OrderHeaderID ?? DBNull.Value;
                cmd.Parameters.Add("@ProductSupplimentID", SqlDbType.BigInt).Value = (object)orderLineDetails.ProductSupplimentID ?? DBNull.Value;
                cmd.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = (object)orderLineDetails.SubProductSupplimentID ?? DBNull.Value;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = (object)orderLineDetails.Quantity ?? DBNull.Value;
                cmd.Parameters.Add("@SubQuantity", SqlDbType.Int).Value = (object)orderLineDetails.SubQuantity ?? DBNull.Value;
                cmd.Parameters.Add("@PutAwayQuantity", SqlDbType.Int).Value = (object)orderLineDetails.PutAwayQuantity ?? DBNull.Value;
                cmd.Parameters.Add("@SUOM", SqlDbType.Int).Value = (object)orderLineDetails.SUOM ?? DBNull.Value;
                cmd.Parameters.Add("@BatchNo", SqlDbType.VarChar).Value = (object)orderLineDetails.BatchNo ?? DBNull.Value;
                cmd.Parameters.Add("@LineInfo", SqlDbType.Text).Value = (object)orderLineDetails.LineInfo ?? DBNull.Value;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = (object)orderLineDetails.Status ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = (object)orderLineDetails.UpdatedBy ?? DBNull.Value;
                cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = (object)orderLineDetails.UpdatedDate ?? DBNull.Value;
                cmd.Parameters.Add("@ParentID", SqlDbType.BigInt).Value = (object)orderLineDetails.ParentID ?? DBNull.Value;
                cmd.Parameters.Add("@Remarks", SqlDbType.Text).Value = (object)orderLineDetails.Remarks ?? DBNull.Value;
                cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = (object)orderLineDetails.ShipNo ?? DBNull.Value;
                cmd.Parameters.Add("@QCQty", SqlDbType.Int).Value = (object)orderLineDetails.QCQty ?? DBNull.Value;
                cmd.Parameters.Add("@LotNo", SqlDbType.VarChar).Value = (object)orderLineDetails.LotNo ?? DBNull.Value;
                cmd.Parameters.Add("@Description", SqlDbType.Text).Value = (object)orderLineDetails.Description ?? DBNull.Value;
                cmd.Parameters.Add("@LMID", SqlDbType.VarChar).Value = (object)orderLineDetails.LMID ?? DBNull.Value;
                cmd.Parameters.Add("@LMID1", SqlDbType.VarChar).Value = (object)orderLineDetails.LMID1 ?? DBNull.Value;
                cmd.Parameters.Add("@PONo", SqlDbType.Decimal).Value = (object)orderLineDetails.PONo ?? DBNull.Value;
                cmd.Parameters.Add("@ItemNoOfPO", SqlDbType.Decimal).Value = (object)orderLineDetails.ItemNoOfPO ?? DBNull.Value;
                cmd.Parameters.Add("@isDelete", SqlDbType.Char).Value = (object)orderLineDetails.IsDelete ?? DBNull.Value;
                cmd.Parameters.Add("@ItemCat", SqlDbType.Char).Value = (object)orderLineDetails.ItemCat ?? DBNull.Value;
                cmd.Parameters.Add("@AccCategory", SqlDbType.Char).Value = (object)orderLineDetails.AccCategory ?? DBNull.Value;
                cmd.Parameters.Add("@StorageLoc", SqlDbType.Char).Value = (object)orderLineDetails.StorageLoc ?? DBNull.Value;
                cmd.Parameters.Add("@SerialNum", SqlDbType.VarChar).Value = (object)orderLineDetails.SerialNum ?? DBNull.Value;
                //cmd.Parameters.AddWithValue("@IsChgProd", orderLineDetails.IsChgProd);
                //cmd.Parameters.AddWithValue("@IsCusKit", orderLineDetails.IsCusKit);
                cmd.Parameters.Add("@IsChgProd", SqlDbType.Int).Value = (object)orderLineDetails.IsChgProd ?? DBNull.Value;
                cmd.Parameters.Add("@IsCusKit", SqlDbType.Int).Value = (object)orderLineDetails.IsCusKit ?? DBNull.Value;

                int ret = cmd.ExecuteNonQuery();
                return ret == 1;
            }
        }
       
        /// <summary>
        /// insert orderline
        /// </summary>
        /// <param name="orderLineDetails"></param>
        /// <param name="connection"></param>
        /// <param name="transaction"></param>
        /// <returns></returns>
        public static int InsertOrderLine(OrderLine orderLineDetails, QI.Modules Module, int UserID, string SubModule, SqlConnection connection,SqlTransaction transaction)
        {
            using (SqlCommand sqlquery = new SqlCommand("WMS_InsertOrderline",connection,transaction))
            {                
                try
                {

                    sqlquery.CommandType = CommandType.StoredProcedure;
                    sqlquery.Parameters.AddWithValue("@OrderHeaderID", orderLineDetails.OrderHeaderID);
                    sqlquery.Parameters.AddWithValue("@ProductSupplimentID", orderLineDetails.ProductSupplimentID);
                    sqlquery.Parameters.AddWithValue("@SubProductSupplimentID", orderLineDetails.SubProductSupplimentID);
                    sqlquery.Parameters.AddWithValue("@Quantity", orderLineDetails.Quantity);
                    sqlquery.Parameters.AddWithValue("@SubQuantity", orderLineDetails.SubQuantity);
                    sqlquery.Parameters.AddWithValue("@PutAwayQuantity", orderLineDetails.PutAwayQuantity);
                    sqlquery.Parameters.AddWithValue("@SUOM", orderLineDetails.SUOM);
                    sqlquery.Parameters.AddWithValue("@BatchNo", orderLineDetails.BatchNo);
                    sqlquery.Parameters.AddWithValue("@LineInfo", orderLineDetails.LineInfo);
                    sqlquery.Parameters.AddWithValue("@Status", orderLineDetails.Status);
                    sqlquery.Parameters.AddWithValue("@UpdatedBy", orderLineDetails.UpdatedBy);
                    sqlquery.Parameters.AddWithValue("@UpdatedDate", orderLineDetails.UpdatedDate);
                    sqlquery.Parameters.AddWithValue("@ParentID", orderLineDetails.ParentID);
                    sqlquery.Parameters.AddWithValue("@Remarks", orderLineDetails.Remarks);
                    sqlquery.Parameters.AddWithValue("@ShipNo", orderLineDetails.ShipNo);
                    sqlquery.Parameters.AddWithValue("@QCQty", orderLineDetails.QCQty);
                    sqlquery.Parameters.AddWithValue("@LotNo", orderLineDetails.LotNo);
                    sqlquery.Parameters.AddWithValue("@Description", orderLineDetails.Description);
                    sqlquery.Parameters.AddWithValue("@LMID", orderLineDetails.LMID);
                    sqlquery.Parameters.AddWithValue("@LMID1", orderLineDetails.LMID1);
                    sqlquery.Parameters.AddWithValue("@PONo", orderLineDetails.PONo);
                    sqlquery.Parameters.AddWithValue("@ItemNoOfPO", orderLineDetails.ItemNoOfPO);
                    sqlquery.Parameters.AddWithValue("@isDelete", orderLineDetails.IsDelete);
                    sqlquery.Parameters.AddWithValue("@ItemCat", orderLineDetails.ItemCat);
                    sqlquery.Parameters.AddWithValue("@AccCategory", orderLineDetails.AccCategory);
                    sqlquery.Parameters.AddWithValue("@StorageLoc", orderLineDetails.StorageLoc);
                    sqlquery.Parameters.AddWithValue("@SerialNum", orderLineDetails.SerialNum);
                    sqlquery.Parameters.AddWithValue("@IsChgProd", orderLineDetails.IsChgProd);
                    sqlquery.Parameters.AddWithValue("@IsCusKit", orderLineDetails.IsCusKit);

                    var orderlineid = 0d;
                    sqlquery.Parameters.AddWithValue("@OrderLineID", orderlineid);
                    sqlquery.Parameters["@OrderLineID"].Direction = ParameterDirection.Output;

                    var result = sqlquery.ExecuteNonQuery();

                    if (result == 0)
                        throw new Exception("Stored procedures WMS_InsertOrderline fail to exectue.");

                    var resultOrderLineID = Convert.ToInt32(sqlquery.Parameters["@OrderLineID"].Value.ToString());

                    if(resultOrderLineID !=0)
                        InsertChangeLog(Convert.ToInt32(Module), UserID, SubModule, Actions.Add, string.Format("OrderLine ID#{0} has been created", resultOrderLineID), connection, transaction);

                    return resultOrderLineID;
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public static int GetQtyInOrderlines(long ProductSupplimentID, long warehouseSupplimentID, List<Parameters.KeyValue<int?, int?>> typeList)
        {
            using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["WMS"].ConnectionString))
            {
                var Query = new System.Text.StringBuilder();
                string sql = @"SELECT  ISNULL(SUM(WMS_OrderLine.SubQuantity), 0) AS Qty FROM  WMS_OrderLine WITH (NOLOCK) LEFT OUTER JOIN WMS_OrderHeader WITH (NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID 
                                        WHERE  (WMS_OrderLine.SubProductSupplimentID = @SubProductSupplimentID) AND
                                        (WMS_OrderHeader.WarehouseSupplimentID = @WarehouseSupplimentID) AND  (WMS_OrderLine.Description IS NOT NULL )  AND 
                                        (WMS_OrderLine.Status in ('Packing', 'Packed')) AND (WMS_OrderHeader.Status in (1,2,5))  ";
                if (typeList.Count > 0)
                {
                    Query.Append(sql).Append(" AND (");
                    int i = 0;
                    foreach (Parameters.KeyValue<int?, int?> item in typeList)
                    {
                        if (item.Key.HasValue & item.Value.HasValue)
                            Query.Append(string.Format("(WMS_OrderHeader.OrderTypeID= {0} AND WMS_OrderHeader.SubOrderType= {1})", item.Key.Value, item.Value.Value));
                        else if (item.Key.HasValue & !item.Value.HasValue)
                            Query.Append(string.Format("(WMS_OrderHeader.OrderTypeID= {0})", item.Key.Value));
                        else if (!item.Key.HasValue & item.Value.HasValue)
                            Query.Append(string.Format("(WMS_OrderHeader.SubOrderTypeID= {0})", item.Value.Value));

                        i++;
                        if (i != typeList.Count)
                            Query.Append(" OR ");
                    }
                    Query.Append(")");
                }

                SqlCommand cmd = new SqlCommand(Query.ToString(), conn);
                cmd.Parameters.Add("@WarehouseSupplimentID", SqlDbType.BigInt).Value = warehouseSupplimentID;
                cmd.Parameters.Add("@SubProductSupplimentID", SqlDbType.BigInt).Value = ProductSupplimentID;

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public static bool UpdateSequenceno(Sequenceno wMS_Sequenceno, SqlConnection conn, SqlTransaction tran)
        {
            SqlCommand cmd = new SqlCommand("UPDATE WMS_Sequencenos SET SqnceNo = @SqnceNo WHERE transTypeID = @TransTypeID", conn);
            cmd.Transaction = tran;
            cmd.Parameters.Add("@TransTypeID", SqlDbType.Int).Value = wMS_Sequenceno.TransTypeID;
            cmd.Parameters.Add("@SqnceNo", SqlDbType.Decimal).Value = (object)wMS_Sequenceno.SqnceNo ?? DBNull.Value;
            int ret = cmd.ExecuteNonQuery();
            return ret == 1;
        }

        /// <summary>
        /// Update CustomKitFGTrans IsActive Status
        /// </summary>
        /// <param name="shipno">ship no</param>
        /// <param name="status">status</param>
        /// <param name="isActive">true or false</param>
        /// <param name="cn">sql connection</param>
        /// <param name="tran">sql trainsaction</param>
        /// <returns>bool</returns>
        public static bool UpdateCustomKitFGTransActiveStatus(decimal shipno, int status, bool isActive, SqlConnection cn, SqlTransaction tran) 
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE WMS_CustomKitFGTrans SET IsActive = @IsActive WHERE ShipNo = @ShipNo AND StatusID = @StatusID", cn, tran)) 
            {
                cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = isActive;
                cmd.Parameters.Add("@ShipNo", SqlDbType.Decimal).Value = shipno;
                cmd.Parameters.Add("@StatusID", SqlDbType.Int).Value = status;

                int ret = cmd.ExecuteNonQuery();

                return ret >= 1;
            }
        }

        public static bool InsertQNDBSO2WMS(string OrderNo, DateTime OrderDate, long? ProductSupplID, long? SubProductSupplID, int? Quantity, int? SubQuantity, int? PutAwayQty, int? SUOM, string OrderlineStatus, decimal? ShipNo, long? WarehouseID, short? OrderYear, short? OrderWeek, int? SubOrderType, string CountryCode, string IRID, string Remarks, string LMID, byte? statusID, string batchNo, string lotNo, string courierID, string serialnum,SqlConnection connection, SqlTransaction transaction)
        {
            using (SqlCommand cmd = new SqlCommand("WMS_SP_QNDBSO_TO_WMSSO", connection,transaction))
            {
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

                int ret = cmd.ExecuteNonQuery();
                int retVal = Convert.ToInt32(parameter.Value);
                return retVal > 0;
            }
        }
        /// <summary>
        /// Get OrderLine count for OrderHeaderID and Status not in Status list
        /// </summary>
        /// <param name="OrderHeaderID">OrderHeaderID</param>
        /// <param name="OrderLineStatus">Exclusive OrderLine Status List</param>
        /// <returns>Count of OrderLines under OrderHeaderID and not in the Status list</returns>
        public static int GetOrderLinesByOrderHeaderIDExclusiveStatusCount(Int64 OrderHeaderID, List<string> ExclusiveStatusList)
        {
            using (var DC = new WMSDatabaseDataContext())
            {
                var Count = DC.WMS_OrderLines.Where(orderline => 
                    orderline.OrderHeaderID == OrderHeaderID &
                    !ExclusiveStatusList.Contains(orderline.Status)).Count();
                return Count;
            }
        }
    }
}