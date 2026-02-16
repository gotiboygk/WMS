using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QI.UI.Admin;
using QI.BLL.WMS;
using QI;
using System.Data.SqlClient;
using System.Data;


public partial class Reports_TestPage : AdminBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnSaveWS_Click(object sender, EventArgs e)
    {
        if (txtAWB.Text != "" && txtShipNo.Text != "")
        {
            OrderLine orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtShipNo.Text), null, 2, 5, this.CurrentWarehouseID) ;
            if (orderline != null)
            {
              OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(QI.OrderStatus.Ready_to_ship), txtAWB.Text, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                if(orderline.Status != OrderlineStatus.Packed.ToString())
                    OrderLine.UpdateOrderLine(orderline.OrderLineID, OrderlineStatus.Packed.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                this.PopupMsg("Updated successfully.");
            }
            else
                this.PopupMsg("Invalid Shipment details");
        }
        else
            this.PopupMsg("Please enter hipNo and AWB No");            
    }

    protected void btnSaveNoWS_Click(object sender, EventArgs e)
    {
        if (txtAWB.Text != "" && txtShipNo.Text != "")
        {
            OrderLine orderline = OrderLine.GetOrderLineByShipNo4Test(Convert.ToDecimal(txtShipNo.Text), null, 2, 5, this.CurrentWarehouseID);
            if (orderline != null)
            {
                OrderHeader.UpdateOrderHeader4Test(orderline.OrderHeaderID.Value, Convert.ToByte(QI.OrderStatus.Ready_to_ship), txtAWB.Text, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                if (orderline.Status != OrderlineStatus.Packed.ToString())
                    OrderLine.UpdateOrderLine4Test(orderline.OrderLineID, OrderlineStatus.Packed.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                this.PopupMsg("Updated successfully.");
            }
            else
                this.PopupMsg("Invalid Shipment details");
        }
        else
            this.PopupMsg("Please enter hipNo and AWB No");
    }

    protected void btnSaveDirect_Click(object sender, EventArgs e)
    {
        if (txtAWB.Text != "" && txtShipNo.Text != "")
        {
            bool isUpdated = false;
            using (SqlConnection cn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["LocalSqlServer"].ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(String.Format("SELECT WMS_OrderLine.OrderHeaderID,WMS_OrderLine.OrderLineID, WMS_OrderLine.Status  FROM WMS_OrderLine WITH(NOLOCK) INNER JOIN WMS_OrderHeader WITH(NOLOCK) ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID WHERE ShipNo = {0} AND WMS_OrderHeader.WarehouseSupplimentID={1} AND WMS_OrderHeader.OrderTypeID=2  AND WMS_OrderHeader.Status=5  ", txtShipNo.Text, this.CurrentWarehouseID), cn);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds != null)
                {
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            SqlCommand cmd = new SqlCommand("UPDATE WMS_OrderHeader SET Status = @Status, ForwardOrderRef =@ForwardOrderRef, UpdatedBy = @UpdatedBy, UpatedDate = @UpatedDate WHERE orderHeaderID = @OrderHeaderID", cn);
                            cmd.Parameters.Add("@OrderHeaderID", SqlDbType.BigInt).Value = ds.Tables[0].Rows[0]["OrderHeaderID"];
                            cmd.Parameters.Add("@Status", SqlDbType.TinyInt).Value = Convert.ToByte(QI.OrderStatus.Ready_to_ship);
                            cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = Convert.ToInt32(User.Identity.Name);
                            cmd.Parameters.Add("@UpatedDate", SqlDbType.DateTime).Value = Globals.GetDate();
                            cmd.Parameters.Add("@ForwardOrderRef", SqlDbType.VarChar).Value = txtAWB.Text;

                            if (cn.State == ConnectionState.Closed)
                                cn.Open();

                            int ret = cmd.ExecuteNonQuery();
                            

                            if (ret == 1)
                            {
                                isUpdated = true;

                                if (ds.Tables[0].Rows[0]["Status"].ToString() != OrderlineStatus.Packed.ToString())
                                {
                                    cmd.CommandText = "UPDATE WMS_OrderLine SET Status = @Status, UpdatedBy = @UpdatedBy, UpdatedDate = @UpdatedDate WHERE orderLineID = @OrderLineID";
                                    cmd.Parameters.RemoveAt("@OrderHeaderID");
                                    cmd.Parameters.RemoveAt("@Status");
                                    cmd.Parameters.RemoveAt("@ForwardOrderRef");
                                    cmd.Parameters.RemoveAt("@UpdatedBy");
                                    cmd.Parameters.RemoveAt("@UpatedDate");

                                    cmd.Parameters.Add("@OrderLineID", SqlDbType.BigInt).Value = ds.Tables[0].Rows[0]["OrderLineID"];
                                    cmd.Parameters.Add("@Status", SqlDbType.VarChar).Value = OrderlineStatus.Packed.ToString();
                                    cmd.Parameters.Add("@UpdatedBy", SqlDbType.Int).Value = Convert.ToInt32(User.Identity.Name); ;
                                    cmd.Parameters.Add("@UpdatedDate", SqlDbType.DateTime).Value = Globals.GetDate();
                                    if(cn.State == ConnectionState.Closed)
                                        cn.Open();

                                    ret = cmd.ExecuteNonQuery();
                                    
                                }
                            }
                        }
                    }
                }
                
               if(isUpdated)
                   this.PopupMsg("Updated successfully");
               else
                   this.PopupMsg("Invalid Shipment details");
            }
        }
        else
            this.PopupMsg("Please enter ShipNo and AWB No");
    }
}
