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
using System.IO;
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_Incoming_Print_QClist_v2 : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Request.QueryString["vikatakavi"] != null)
                {
                    if (Globals.IsNumeric(Request.QueryString["vikatakavi"]))
                    {
                        OrderHeader order = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));
                        if (order != null)
                        {
                            lblDate.Text = ((DateTime)order.OrderDate).ToString("d");
                            lblTransID.Text = order.OrderNo;

                            gvwOrderLine.DataSource = order.OrderLinesByOrderHeaderID;
                            gvwOrderLine.DataBind();
                        }
                    }
                }
            }
            base.Page_Load(sender, e);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {

            OrderHeader.ListOrderHeader orders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.QCCompleted), Convert.ToInt32(OrderType.QC), Convert.ToInt32(SubOrderType.QC), null, null, null, txtSearch.Text, null, null, null, null);
            if (orders.Count > 0)
            {
                OrderHeader order = orders[0];
                if (order != null)
                {
                    lblDate.Text = ((DateTime)order.OrderDate).ToString("d");
                    lblTransID.Text = order.OrderNo;

                    gvwOrderLine.DataSource = order.OrderLinesByOrderHeaderID;
                    gvwOrderLine.DataBind();
                }
            }
            else
                PopupMsg("No records found.");
        }
               

        protected void gvwOrderLine_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderLine_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        int count = 0;
        protected void gvwOrderLine_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                count++;
                if (count == 10)
                {
                    e.Row.Style.Add("page-break-after", "always");
                    count = 0;
                }
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderLine.Rows.Count > 0)
            {

                GridViewExportUtil.Export("QC Pick List", gvwOrderLine);
            }
        }
               
        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {

                OrderLine orderline = e.Row.DataItem as OrderLine;

                if (!String.IsNullOrEmpty(orderline.LMID1))
                {
                    Inventory inventory = Inventory.GetInventoryByID(orderline.LMID1);
                    if (inventory != null)
                    {
                        ((Label)e.Row.FindControl("lblLocation")).Text = inventory.LocationByLocationID.DefaultLookUpText;
                        if(inventory.LocationByLocationID.StorageTypeByStorageTypeID!= null)
                            ((Label)e.Row.FindControl("lblStorage")).Text = inventory.LocationByLocationID.StorageTypeByStorageTypeID.DefaultLookUpText;
                       // e.Row.Cells[13].Text = orderline.LMID1;
                    }

                }


                UnitOfMeasure.ListUnitOfMeasure productUOM = (UnitOfMeasure.ListUnitOfMeasure)(DataBinder.Eval(e.Row.DataItem, "ProductSupplimentBySubProductSupplimentID.ProductUOMList"));

                int Qty = Convert.ToInt32((DataBinder.Eval(e.Row.DataItem, "SubQuantity")));

                string _qty = "";
                int multiply = 1;
                for (int k = productUOM.Count - 1; k >= 0; k--)
                {
                    if (_qty == "")
                    {
                        _qty = "<strong>" + Qty.ToString() + " " + productUOM[k].DefaultLookUpText + "</strong>";
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }
                    else
                    {
                        _qty = String.Format("{0} {1}</br> {2}", Qty / multiply, productUOM[k].DefaultLookUpText, _qty);
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }
                }


                ((Label)e.Row.FindControl("lblQuantity")).Text = _qty;         
            }
        }


        public string ViewShip(string OrderlineID)
        {
            return String.Format(@"GetQCForm(""{0}"");", OrderlineID.ToString());
        }

        protected void btnGetQCform_Click(object sender, EventArgs e)
        {
            if (hdnOrderid.Value != "")
            {
                if (Globals.IsNumeric(hdnOrderid.Value))
                {
                    GetQCForm(Convert.ToInt64(hdnOrderid.Value));
                }
            }
        }

        private void GetQCForm(Int64 Orderlineid)
        {
            Context.Server.Execute(Context.Request.ApplicationPath + "/Incoming/WordTemplate.aspx?vikatakavi=" + Orderlineid.ToString() , true);
        }
    }
}