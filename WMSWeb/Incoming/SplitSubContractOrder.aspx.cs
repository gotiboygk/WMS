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
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_split_subcontract_order: AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Request.QueryString["vikatakavi"] != null)
                {
                    if (Globals.IsNumeric(Request.QueryString["vikatakavi"]))
                    {
                        OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));

                        if (orderline != null)
                        {
                            OrderLine.ListOrderLine orders = new OrderLine.ListOrderLine();
                            orders.Add(orderline);
                            gvwOrderLine.DataSource = orders;
                            gvwOrderLine.DataBind();
                        }
                    }
                }
            }
            base.Page_Load(sender, e);
        }

        protected void gvwOrderLine_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Response.Redirect("Receiving.aspx?vikatakavi=" + gvwOrderHeader.DataKeys[gvwOrderHeader.SelectedIndex].Value.ToString(), true);
        }

        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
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


                e.Row.Cells[6].Text = _qty;
                Repeater rpt = (Repeater)e.Row.FindControl("rptUOM");
                rpt.DataSource = productUOM;
                rpt.DataBind();
            }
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



        protected void btnGenerate_Click(object sender, EventArgs e)
        {
             if (gvwOrderLine.Rows.Count > 0)
            {
                    foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                    {
                        HiddenField hdnQty = (HiddenField)gvrow.FindControl("hdnReceiveQty");
                        if (hdnQty.Value != "" && hdnQty.Value != "0")
                        {

                            int cQty = Convert.ToInt32(hdnQty.Value);
                            OrderLine orderline1 = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value)).Clone();

                            BOM tmpBom = BOM.GetBOMByID(long.Parse(orderline1.SubProductSupplimentID.ToString()), long.Parse(orderline1.ProductSupplimentID.ToString()));
                            if (tmpBom != null)
                            {
                                double checkvalue = Convert.ToInt32(cQty) * 1000000 / tmpBom.Qty;
                                checkvalue = checkvalue * 0.000001;
                                double check = checkvalue - ((Int32)(Convert.ToInt32(cQty) / tmpBom.Qty));
                                if (check != 0)
                                {
                                    ProductSuppliment temp = ProductSuppliment.GetProductSupplimentByID(long.Parse(orderline1.SubProductSupplimentID.ToString()));
                                    PopupMsg(temp.DefaultLookUpText + " is incorrect in inputing sub quantity!Please correct");
                                    return;
                                }
                                
                            }
                            OrderLine orderline = orderline1.Clone();

                            orderline.SubQuantity = Convert.ToInt32(hdnQty.Value);
                            orderline.PutAwayQuantity = 0;
                            orderline.QCQty = 0;

                            orderline1.SubQuantity = (int)orderline1.SubQuantity - Convert.ToInt32(hdnQty.Value);

                            OrderLine.UpdateOrderLine(orderline1);
                            OrderLine.InsertOrderLine(orderline.OrderHeaderID, orderline.ProductSupplimentID, orderline.SubProductSupplimentID, orderline.Quantity, orderline.SubQuantity, orderline.PutAwayQuantity, orderline.SUOM,
                                orderline.BatchNo, orderline.LineInfo, orderline.Status, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.ParentID, orderline.Remarks, orderline.ShipNo, orderline.QCQty, orderline.LotNo,
                                orderline.Description, orderline.LMID, orderline.LMID1, orderline.PONo, orderline.ItemNoOfPO, orderline.IsDelete, orderline.ItemCat, orderline.AccCategory, orderline.StorageLoc);

                            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_parent_refresh", "parent.CallChildAction('" + Request.QueryString["chld_id"].ToString() + "','Refresh');parent.CloseParentModelPopup();", true);
                            
                        }
                        else
                        {
                           
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            PopupMsg("Please enter the Quantity to split.");
                        }
                        }
                  }
            }   

    }
}