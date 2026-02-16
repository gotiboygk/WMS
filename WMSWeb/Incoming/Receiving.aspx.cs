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
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Transactions;
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_Incoming_Receiving1 : AdminBasePage
    {
        static string strQuantity = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                txtOrderDate.Text = DateTime.Now.ToShortDateString();

                if (Request.QueryString["vikatakavi"] != null)
                {
                    if (Globals.IsNumeric(Request.QueryString["vikatakavi"]))
                    {
                        OrderHeader order = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));

                        if (order != null)
                        {
                            if ((int)order.SubOrderType == Convert.ToInt32(SubOrderType.WMS_PO))
                            {
                                txtDocumentReference.Text = order.DocumentReference;
                                txtExternalReference.Text = order.ExternalReference;
                                txtForwardOrderRef.Text = order.ForwardOrderRef;
                            }
                        }
                    }
                }
            }
            base.Page_Load(sender, e);
        }
        public string ViewShip(string OrderlineID)
        {
            return String.Format(@"return ViewShip('{0}');", OrderlineID.ToString());
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Context.Response.Redirect("POfromWS.aspx");
        }


        #region Grid events
        protected void gvwOrderHeader_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderHeader_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderHeader_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void gvwOrderLine_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderLine_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderLine_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        #endregion

        protected void btnReceive_Click(object sender, EventArgs e)
        {
            bool IsValid = false;
            Int64 orderheaderid = 0;

            if (Request.QueryString["vikatakavi"] != null)
            {
                OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
                ProductTransaction.ListProductTransaction transList = new ProductTransaction.ListProductTransaction();

                if (gvwOrderLine.Rows.Count > 0)
                {
                    foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                    {
                        HiddenField hdnQty = (HiddenField)gvrow.FindControl("hdnReceiveQty");

                        if (hdnQty.Value != "" && hdnQty.Value != "0")
                        {
                            OrderLine pOrderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));

                            int OrgQty = 0, recQty = 0;

                            if (pOrderline.SubQuantity.HasValue)
                                OrgQty = (int)pOrderline.SubQuantity;

                            recQty = pOrderline.ReceivedQty;

                            if (Convert.ToInt32(hdnQty.Value) <= (OrgQty - recQty))
                            {
                                orderlines.Add(new OrderLine(0, 0, 0, 0, 0, Convert.ToInt32(hdnQty.Value), null, null, ((TextBox)gvrow.FindControl("txtBatchNo")).Text, null, OrderlineStatus.Unloaded.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value), null, null, null, ((TextBox)gvrow.FindControl("txtLotNo")).Text, null, null, null, null, null, null, null, null, null, null));
                                // commented by raymond chiu on 2010-04-20
                                //transList.Add(new ProductTransaction(0, null, Convert.ToInt32(hdnQty.Value), Globals.GetDate(), null, null, Convert.ToInt32(TransactionType.Stock_Unloaded), null, this.CurrentWarehouseID, null, null, null));
                                IsValid = true;
                            }
                            else
                            {
                                IsValid = false;
                                gvrow.ToolTip = "It has been received by another user!";
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                PopupMsg("It has been received by another user!");
                                return;
                            }
                        }
                        //else
                        //    IsValid = false;
                    }
                }
                //else
                //    IsValid = false;

                if (IsValid)
                {
                    OrderHeader order = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));
                    if (order != null)
                    {
                        try
                        {
                            TransManager.BeginTransaction();

                            Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.PO));

                            OrderHeader newOrder = new OrderHeader(0, seq.SqnceNo.ToString(), order.QNDBOrderNo, Convert.ToDateTime(txtOrderDate.Text), null, order.OrderTypeID,
                                 null, order.CustomerReference, txtDocumentReference.Text, txtExternalReference.Text, txtForwardOrderRef.Text,
                                 order.IsBOM, this.CurrentWarehouseID, order.OrderHeaderID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, order.SubOrderType, null, null, order.PONo, order.PODocType);

                            if (order.OrderLinesByOrderHeaderID.Count > 0)
                            {
                                foreach (OrderLine line in orderlines)
                                {
                                    for (int k = 0; k < order.OrderLinesByOrderHeaderID.Count; k++)
                                    {
                                        if (Convert.ToInt64(line.ParentID) == order.OrderLinesByOrderHeaderID[k].OrderLineID)
                                        {
                                            line.ProductSupplimentID = order.OrderLinesByOrderHeaderID[k].ProductSupplimentID;
                                            line.Quantity = order.OrderLinesByOrderHeaderID[k].Quantity;
                                            line.SubProductSupplimentID = order.OrderLinesByOrderHeaderID[k].SubProductSupplimentID;
                                            line.SUOM = order.OrderLinesByOrderHeaderID[k].SUOM;
                                            line.UpdatedDate = Globals.GetDate();
                                            line.ShipNo = order.OrderLinesByOrderHeaderID[k].ShipNo;
                                            line.PONo = order.OrderLinesByOrderHeaderID[k].PONo;
                                            line.ItemNoOfPO = order.OrderLinesByOrderHeaderID[k].ItemNoOfPO;
                                            line.IsDelete = order.OrderLinesByOrderHeaderID[k].IsDelete;
                                            line.ItemCat = order.OrderLinesByOrderHeaderID[k].ItemCat;
                                            line.AccCategory = order.OrderLinesByOrderHeaderID[k].AccCategory;
                                            line.StorageLoc = order.OrderLinesByOrderHeaderID[k].StorageLoc;

                                        }
                                    }
                                }
                            }

                            newOrder.OrderLines = orderlines;
                            newOrder.Remarks = order.Remarks;
                            orderheaderid = OrderHeader.InsertOrderHeader(newOrder);
                            seq.SqnceNo = (decimal)seq.SqnceNo + 1;
                            Sequenceno.UpdateSequenceno(seq);
                            // commented by raymond chiu on 2010-04-20
                            //foreach (ProductTransaction trans in transList)
                            //{
                            //    trans.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                            //    trans.UpdatedDate = Globals.GetDate();
                            //    trans.OrderHeaderID = order.OrderHeaderID;
                            //    trans.TransactionNo = seq.SqnceNo;

                            //    ProductTransaction.InsertProductTransaction(trans);
                            //}

                            if (OrderHeader.IsOrderCompleted(order.OrderHeaderID))
                                OrderHeader.UpdateOrderHeader(order.OrderHeaderID, Convert.ToByte(OrderStatus.Completed), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                            //else
                            //    OrderHeader.UpdateOrderHeader(order.OrderHeaderID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                            TransManager.CommitTransaction();
                        }
                        catch (Exception ex)
                        {
                            PopupMsg(ex.Message);
                            TransManager.RoleBackTransaction();
                        }
                        finally
                        {
                            this.btnUnload.Visible = true;
                        }
                        /////scope.Complete();
                        /////}

                    }
                }
            }

            if (IsValid)
            {
                gvwOrderHeader.DataBind();
                gvwOrderLine.DataBind();

                txtOrderDate.Text = "";
                txtDocumentReference.Text = "";
                txtExternalReference.Text = "";
                txtForwardOrderRef.Text = "";

                // Context.Response.Redirect("PendingPOs.aspx?flag=11&vikatakavi=" + orderheaderid.ToString() );
                Context.Response.Redirect("POfromWS.aspx?flag=11&vikatakavi=" + orderheaderid.ToString());
                // PopupMsg("Items " + ((Button)sender).Text + " Successfully.");
            }
            else
            {
                PopupMsg("Please enter the quantity to be unloaded.");
                this.btnUnload.Visible = true;
            }
        }
        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Repeater rpt = (Repeater)e.Row.FindControl("rptUOM");
                OrderLine orderline = e.Row.DataItem as OrderLine;

                Label lblQuantity = (Label)e.Row.FindControl("lblQuantity");
                strQuantity = lblQuantity.Text.ToString();

                rpt.DataSource = orderline.ProductSupplimentBySubProductSupplimentID.ProductUOMList;
                rpt.DataBind();

                var lblRecQuantity = e.Row.FindControl("lblRecQuantity") as Label;
                var txtQuantity = e.Row.FindControl("rptUOM").Controls[0].FindControl("txtQuantity") as TextBox;
                var hdnReceiveQty = e.Row.FindControl("hdnReceiveQty") as HiddenField;

                if (txtQuantity == null || lblRecQuantity == null || hdnReceiveQty == null)
                    return;

                txtQuantity.Text = (Convert.ToInt32(lblQuantity.Text) - Convert.ToInt32(lblRecQuantity.Text)).ToString();
                hdnReceiveQty.Value = txtQuantity.Text;
            }
        }
        public static string GetQuantity()
        {
            return strQuantity;
        }

    }
}