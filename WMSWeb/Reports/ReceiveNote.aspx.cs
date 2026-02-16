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
using System.IO;

namespace QI.UI.Admin
{
    public partial class Admin_Receive_note : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {          
                
                if (Request.QueryString["vikatakavi"] != null)
                {
                    BindData(Convert.ToInt64(Request.QueryString["vikatakavi"]));
                }
            }

            base.Page_Load(sender, e);
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            //string query = "Select OrderHeaderID from WMS_OrderHeader Where OrderNo='" + txtTransaction.Text + "' AND  OrderTypeID=1";
            this.lblInvalidNo.Text = "";
            DataSet ds = QI.BLL.Inventory.Product.GetOrderHeaderIDByOrderNo(txtTransaction.Text.Trim());
            if (ds != null)
            {
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        BindData(Convert.ToInt64(ds.Tables[0].Rows[0][0]));
                    }
                    else
                    {
                        this.lblInvalidNo.Text = "OrderNo does not exist";
                    }
                }
                else
                {
                    this.lblInvalidNo.Text = "OrderNo does not exist";
                }
            }
            else
            {
                this.lblInvalidNo.Text = "OrderNo does not exist";
            }
        }

      
        private void BindData(Int64 OrderHeaderID)
        {
            OrderLine.ListOrderLine orders1 = OrderLine.GetOrderLinesOrderHeaderID(OrderHeaderID);
            OrderLine.ListOrderLine orders = new OrderLine.ListOrderLine();
            if (orders1.Count > 0)
            {
                foreach (OrderLine orderline1 in orders1)
                {
                    bool isSubline = false;
                    foreach (OrderLine orderline in orders)
                    {
                        if ((Int64)orderline1.SubProductSupplimentID == (Int64)orderline.SubProductSupplimentID && orderline1.BatchNo == orderline.BatchNo && orderline.LotNo == orderline1.LotNo)
                        {
                            if (orderline1.ProductSupplimentID == orderline.ProductSupplimentID)
                            {
                                if (!String.IsNullOrEmpty(orderline1.LMID1) && !String.IsNullOrEmpty(orderline.LMID1))
                                {
                                    Inventory inventory1 = Inventory.GetInventoryByID(orderline1.LMID1);
                                    Inventory inventory = Inventory.GetInventoryByID(orderline.LMID1);

                                    if (inventory1.StockTypeID == inventory.StockTypeID)
                                    {
                                        isSubline = true;
                                        orderline.SubQuantity += (int)orderline1.SubQuantity;
                                        break;
                                    }
                                }
                            }
                        }
                    }

                    if (!isSubline)
                    {
                        orders.Add(orderline1);
                    }
                }

                gvwOrderLine.DataSource = orders;
                gvwOrderLine.DataBind();
            }
        }

        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {                               
                //Modified by Kerry 2011-11-14
                UnitOfMeasure.ListUnitOfMeasure productUOM = (UnitOfMeasure.ListUnitOfMeasure)DataBinder.Eval(e.Row.DataItem, "ProductSupplimentBySubProductSupplimentID.ProductUOMList");

                int Qty = Convert.ToInt32((DataBinder.Eval(e.Row.DataItem, "SubQuantity")));

                string _qty = "";
                int multiply = 1;
                for (int k = productUOM.Count - 1; k >= 0; k--)
                {
                    if (_qty == "")
                    {
                        _qty = Qty.ToString() + " " + productUOM[k].DefaultLookUpText;
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }
                    else
                    {                        
                        _qty = String.Format(@"{0} &nbsp; {1} &nbsp; / &nbsp; {2}", Qty / multiply, productUOM[k].DefaultLookUpText, _qty);
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }
                }
                
                
                OrderLine orderline = e.Row.DataItem as OrderLine;
                OrderLine parentOrderline = orderline.OrderLineByParentID;

                string _qty1 = "";
                multiply = 1;
                if (parentOrderline != null)
                {
                    for (int k = productUOM.Count - 1; k >= 0; k--)
                    {
                        if (_qty1 == "")
                        {
                            _qty1 = parentOrderline.SubQuantity.ToString() + " " + productUOM[k].DefaultLookUpText;
                        }
                        else
                        {
                            multiply = multiply * (int)productUOM[k].UpdatedBy;
                            _qty1 = String.Format(@"&nbsp; {0} &nbsp; {1}&nbsp; / &nbsp; {2}", (int)parentOrderline.SubQuantity / multiply, productUOM[k].DefaultLookUpText, _qty1);
                        }
                    }
                }

                ((Literal)e.Row.FindControl("ltlAdvised")).Text = @" Advised : &nbsp;&nbsp;&nbsp;" + _qty1;
                ((Literal)e.Row.FindControl("ltlReceived")).Text = @"<strong> Received : &nbsp;&nbsp;&nbsp;" + _qty + "&nbsp; </strong>";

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
   }
}