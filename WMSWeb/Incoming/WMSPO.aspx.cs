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
using QI.WS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_Incoming_PO_New : AdminBasePage
    {
        BOM.ListBOM polist = new BOM.ListBOM();
        protected void Page_Load(object sender, EventArgs e)
        {
            lblMsg.Text = "";  
            if (!Page.IsPostBack)
            {
                txtOrderDate.Text = Globals.GetDate().ToShortDateString();
                Session["POList"] = new BOM.ListBOM();
                Session["AddPO"] = null;
                //polist[0].ProductSupplimentByProductID.ProductID
                if (Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "11")
                    {
                        this.PopupMsg("PO (" + Request.QueryString["PONO"].ToString() + ") saved successfully.");
                        lblMsg.Text = "  PO (" + Request.QueryString["PONO"].ToString() + ") saved successfully.";
                    }                  
                }
                
            }
            base.Page_Load(sender, e);
        }

        int ComboQty = 0;
        protected void gvwCombo_RowDataBind(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {                
                GridView ctrl = e.Row.FindControl("gvwComponent") as GridView;
                if (ctrl != null && e.Row.DataItem != null)
                {
                    BOM.ListBOM inv = (BOM.ListBOM)DataBinder.Eval(e.Row.DataItem, "ChildBOM");
                    ctrl.DataSource = inv;
                    ComboQty = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Qty"));
                    ctrl.DataBind();
                }
            }
        }

        public string GetjScript(int index)
        {
            return String.Format(@"javascript:parent.GetParentModelPopup1('Add a Product to PO','<iframe src=\'Incoming/WMSSPOLine.aspx?chld_id='+ window.frameElement.id + '&edit={0}' +'\' width=\'100%\' height=\'500px\' title=\'Modify PO Product\' ></iframe>'); return false;", index);
        }

        protected void gvwComponent_RowDataBind(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
               if (e.Row.DataItem != null)
                {
                    BOM inv = (BOM)e.Row.DataItem as BOM;
                    e.Row.Cells[3].Text = String.Format("{0:f0}", inv.RootQty * ComboQty);
                }
            }
        }

        protected void gvwCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["POList"] != null)
            {
                BOM.ListBOM dt = (BOM.ListBOM)Session["POList"];
                dt.RemoveAt(gvwCombo.SelectedIndex);
                gvwCombo.DataSource = dt;
                gvwCombo.DataBind();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            if (Session["POList"] != null)
            {
                BOM.ListBOM dt = (BOM.ListBOM)Session["POList"];
                gvwCombo.DataSource = dt;
                gvwCombo.DataBind();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            string errMsg = "";
            if (Session["POList"] != null)
            {
                BOM.ListBOM polist = (BOM.ListBOM)Session["POList"];
                Int64 PONumber = OrderHeader.GetNewPONo();
                if (polist.Count > 0)
                {
                    OrderHeader order=null;
                    if(this.ddlPOType.SelectedValue=="2")
                        order = new OrderHeader(0, "PO" + Globals.GetDate().ToString("yyyyMMddHHmmss"), "PO" + Globals.GetDate().ToString("yyyyMMddHHmmss"), DateTime.Parse(txtOrderDate.Text), null, Convert.ToInt32(OrderType.ReturnPO),
                        null, ddlSuppliers.SelectedValue, txtDocumentReference.Text, null, txtForwardOrderRef.Text, false, this.CurrentWarehouseID, null, Convert.ToByte(OrderStatus.Pending),
                        Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, Convert.ToInt32(SubOrderType.ReturnPO), null, null, PONumber, null);
                    else
                        order = new OrderHeader(0, "PO" + Globals.GetDate().ToString("yyyyMMddHHmmss"), "PO" + Globals.GetDate().ToString("yyyyMMddHHmmss"), DateTime.Parse(txtOrderDate.Text), null, Convert.ToInt32(OrderType.PO),
                        null, ddlSuppliers.SelectedValue, txtDocumentReference.Text, null, txtForwardOrderRef.Text, false, this.CurrentWarehouseID, null, Convert.ToByte(OrderStatus.Pending),
                        Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, Convert.ToInt32(SubOrderType.WMS_PO), null, null, PONumber, null);
                    int i = 1;
                    OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
                    foreach (BOM item in polist)
                    {
                        if (!item.ProductSupplimentByProductID.StorageUOM.HasValue)
                        {
                            isValid = false;
                            errMsg = item.ProductSupplimentByProductID.DefaultLookUpText + " :- UOM  not configured. Please set UOM for all the products before you perform any transaction.";
                            goto stop;
                        }

                        if (item.ChildBOM.Count > 0)
                        {
                            order.IsBOM = true;
                            foreach (BOM bom in item.ChildBOM)
                            {
                                if (!bom.ProductSupplimentByProductID.StorageUOM.HasValue)
                                {
                                    isValid = false;
                                    errMsg = item.ProductSupplimentByProductID.DefaultLookUpText + " : " + bom.ProductSupplimentByProductID.DefaultLookUpText + " :- UOM  not configured. Please set UOM for all the products before you perform any transaction.";
                                    goto stop;
                                }
                                orderlines.Add(new OrderLine(0, 0, item.ProductID, bom.ProductID, item.Qty, bom.Qty * item.Qty, null, bom.ProductSupplimentByProductID.StorageUOM, null, null, null, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null, null, PONumber, i, null, null, null, null,null));
                                i = i + 1;
                            }
                        }
                        else
                        {
                            orderlines.Add(new OrderLine(0, 0, item.ProductID, item.ProductID, item.Qty, item.Qty, null, item.ProductSupplimentByProductID.StorageUOM, null, null, null, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null, null, PONumber, i, null, null, null, null,null));
                            i = i + 1;
                        }
                    }

                    if (orderlines.Count > 0)
                    {
                        order.OrderLines = orderlines;
                        OrderHeader.InsertOrderHeader(order);
                        Session["POList"] = null;
                        Response.Redirect("WMSPO.aspx?flag=11&PONO=" + order.OrderNo , true);
                                                
                    }
                    else
                    {
                        errMsg = "Please add PO items before you save.";
                        isValid = false;
                    }
                }
                else
                {
                    errMsg = "Please add PO items before you save.";
                    isValid = false;
                }
            }
            else
            {
                if (this.CurrentWarehouseID == -1)
                    Response.Redirect("Default.aspx");
                Session["POList"] = new BOM.ListBOM();
                errMsg = "Please add PO items before you save.";
                isValid = false;
            }

        stop:
            {
                if (!isValid)
                {
                    if (errMsg != "")
                        PopupMsg(errMsg);
                }
            }
        }        
    }
}