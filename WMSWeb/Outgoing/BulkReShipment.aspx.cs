using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Data;
using System.Text;
using System.Net.Mail;
using System.Web.UI;
using System.Configuration;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Xml.Serialization;
using System.Web.Script.Services;
using Microsoft.Web.Services3.Security.Tokens;

using QI.WS;
using QI.BLL.WMS;
using QI.BLL.Inventory;

using Excel;
using System.Drawing;

namespace QI.UI.Admin
{

    public partial class Outgoing_BulkReShipment : AdminBasePage
    {
        private string productCode = string.Empty;

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            string msg = "";
            bool popWMSmsg = true;
          
            var productsupplimentid = (long?)null;

            if (this.txtIRID.Text.ToString().Trim().ToUpper() == "ADV00001")
            {
                lblMsg.Text = "IRID for NES SO not allowed to process reship.";
                return;
            }
            if (txtIRID.Text != "")
            {
                var orderline = OrderLine.GetOrderLineByiRID(Convert.ToInt32(OrderType.SO), Convert.ToByte(OrderStatus.Returned), this.txtIRID.Text, this.CurrentWarehouseID);

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByiRID(Convert.ToInt32(OrderType.RepOfficeOutgoing), Convert.ToByte(OrderStatus.Returned), this.txtIRID.Text, this.CurrentWarehouseID);

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByiRID(Convert.ToInt32(OrderType.Stockiest), Convert.ToByte(OrderStatus.Returned), this.txtIRID.Text, this.CurrentWarehouseID);

                //if (orderline == null)
                //{

                //    if (chkISM.Checked)
                //    {
                //        if (GetShipInfoFromWS(out msg))
                //        {
                //            orderline = OrderLine.GetOrderLineByiRID(Convert.ToInt32(OrderType.SO), Convert.ToByte(OrderStatus.Returned), this.CurrentWarehouseID);
                //        }
                //        else
                //            popWMSmsg = false;
                //    }
                //}

                if (orderline != null)
                {
                    gvwOrderHeader.DataSource = orderline;
                    gvwOrderHeader.DataBind();
                    btnConfirm.Visible = true;
                    divRemarks.Visible = true;
                    //if (orderline.Tables[0].AsEnumerable().Any(row => OrderlineStatus.Reship.ToString() == row.Field<String>("Status")))
                    //{
                    //    btnConfirm.Visible = false;
                    //    divRemarks.Visible = false;
                    //    lblMsg.Text = "Re-shipment order already generated.";
                    //}

                }
                else
                {
                    gvwOrderHeader.DataSource = null;
                    gvwOrderHeader.DataBind();
                    btnConfirm.Visible = false;
                    divRemarks.Visible = false;
                    if (popWMSmsg)
                        lblMsg.Text = "No shipment found to reship.";
                    else
                        lblMsg.Text = msg;
                }
            }
        }

        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //find contro using
                Label lbl_status = (Label)e.Row.FindControl("lbl_status");
                string shipStatus = lbl_status.Text;

                if (lbl_status != null)
                {
                    if (lbl_status.Text == OrderlineStatus.Reship.ToString()) 
                    { 
                        CheckBox chk_shipNo = (CheckBox)e.Row.FindControl("chk_shipno");
                        if (chk_shipNo != null)
                            chk_shipNo.Visible = false;
                    }
                }
                Int64 orderID = Convert.ToInt64(gvwOrderHeader.DataKeys[e.Row.RowIndex].Value.ToString());
                HiddenField hid_orderLineDesc = (HiddenField)e.Row.FindControl("hid_orderLineDesc");
                string orderLineDesc = Convert.ToString(hid_orderLineDesc.Value);

                if ((orderLineDesc != "Returned Outstanding") && (shipStatus == OrderlineStatus.Reship.ToString()))
                {
                    lbl_status.Text = "Re-shipment order already generated.";
                    lbl_status.ForeColor = Color.Red;
                }
                else if ((orderLineDesc == "Returned Outstanding") && (shipStatus == OrderlineStatus.Reship.ToString()))
                {
                    lbl_status.Text = "Re-shipment order already generated.";
                    lbl_status.ForeColor = Color.Red;
                }
                else if ((orderLineDesc != "Returned Outstanding") && (OrderHeader.GetOrderHeadersParentIDCount(orderID) >= 2))
                {
                    lbl_status.Text = "Re-shipment order already generated.";
                    lbl_status.ForeColor = Color.Red;
                }
                else if ((orderLineDesc == "Returned Outstanding") && (OrderHeader.GetOrderHeadersParentIDCount(orderID) >= 1))
                {
                    lbl_status.Text = "Re-shipment order already generated.";
                    lbl_status.ForeColor = Color.Red;
                }
            }
        }

        protected void gvwOrderHeader_DataBound(object sender, EventArgs e)
        {
            bool isAllCheckVisible = false;
            CheckBox chk_allShipNO = ((CheckBox)this.gvwOrderHeader.HeaderRow.FindControl("chk_all"));
            foreach (GridViewRow row in gvwOrderHeader.Rows)
            {
                CheckBox chk_ship = (CheckBox)row.FindControl("chk_shipno");
                if (chk_ship.Visible)
                {
                    isAllCheckVisible = true;
                    chk_allShipNO.Visible = true;
                    break;
                }
            }

            if (isAllCheckVisible)
            {
                chk_allShipNO.Visible = true;
            }

        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            bool isSuccess = true;
            var parameter = new List<OutgoingReshipmentParameter>();

            if (ddlShipAction.SelectedIndex == 0)
            {
                PopupMsg("Please decise this shipment will process 'change product' or not.");
                return;
            }

            foreach (GridViewRow row in gvwOrderHeader.Rows)
            {
                CheckBox chk_ship = (CheckBox)row.FindControl("chk_shipno");
                if (chk_ship.Checked)
                {
                    parameter.Add(new OutgoingReshipmentParameter
                    {
                        orderID = Convert.ToInt64(gvwOrderHeader.DataKeys[row.RowIndex].Value.ToString()),
                        shipAction = Convert.ToInt32(ddlShipAction.SelectedValue),
                        password = ConfigurationManager.AppSettings["ISMPass"].ToString(),
                        remark = txtDocumentReference.Text,
                        currentWarehouseID = this.CurrentWarehouseID,
                        userName = Globals.LoggedinUserName(),
                        newShipnofromISM = "",
                        userID = Convert.ToInt32(User.Identity.Name)
                    });
                }
            }

            if (parameter.Count() == 0)
            {
                PopupMsg("Please select shipment no.");
                return;
            }


           

            isSuccess = WMSService.OutgoingReshipmentConfirmClickBulk(ref parameter);
            if (isSuccess)
            {
                gvwOrderHeader.DataBind();
                txtDocumentReference.Text = "";

                btnConfirm.Visible = false;
                divRemarks.Visible = false;
                PopupMsg("Shipment updated successfully.");
                //if (parameter.newShipnofromISM != "")
                //    PopupMsg("Shipment updated successfully. New shipno is " + parameter.newShipnofromISM);
                //else
                //    PopupMsg("Shipment updated successfully.");
            }
            else
            {
                //PopupMsg(parameter.errMsg);
                PopupMsg("Shipment failed!");
            }

            //reset control
            if (ddlShipAction != null)
                ddlShipAction.SelectedIndex = 0;
        }

    }

}
