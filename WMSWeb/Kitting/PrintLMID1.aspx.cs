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
using System.Collections.Generic;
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
    public partial class Admin_Print_LMID_unkitting : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                BindGrid();

                if(Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "11")
                    {
                        PopupMsg("Kitting proccess completed successfully.");
                    }
                     
                    if (Request.QueryString["flag"].ToString() == "111")
                    {
                        PopupMsg("Un-kitting process successfully completed.");
                    }

                    
                    if (Request.QueryString["vikatakavi"] != null)
                    {
                        lblTransID.Text = Request.QueryString["vikatakavi"].ToString();
                        lblDate.Text = Globals.GetDate().ToShortDateString();
                    }
                }
            }
            base.Page_Load(sender, e);
        }

        private void BindGrid()
        {
            if (Session["KittedList"] != null)
            {
                Inventory.ListInventory inventories = (Inventory.ListInventory)Session["KittedList"];

                Inventory.ListInventory invList = new Inventory.ListInventory();
                if (inventories.Count > 0)
                {
                    foreach (Inventory inventory in inventories)
                    {
                        Inventory temp = Inventory.GetInventoryByID(inventory.LMID);
                        if (temp != null)
                        {
                            temp.ReservedQuantity = inventory.ReservedQuantity;
                            temp.Quantity = inventory.Quantity;
                            invList.Add(temp);
                        }

                    }
                }
                gvwInventory.DataSource = invList;
                gvwInventory.DataBind();
            }
        }

        protected void gvwInventory_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwInventory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwInventory_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void gvwInventory_Rowdatabound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                UnitOfMeasure.ListUnitOfMeasure productUOM = (UnitOfMeasure.ListUnitOfMeasure)(DataBinder.Eval(e.Row.DataItem, "ProductSupplimentByProductSupplimentID.ProductUOMList"));

                int Qty = Convert.ToInt32((DataBinder.Eval(e.Row.DataItem, "Quantity")));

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


                e.Row.Cells[4].Text = _qty;

                Inventory inv = e.Row.DataItem as Inventory;
                if (inv.OrderLineID.HasValue)
                {
                    OrderLine Orderline = OrderLine.GetOrderLineByID((Int64)inv.OrderLineID);
                    e.Row.Cells[1].Text = Orderline.OrderHeaderByOrderHeaderID.OrderNo;
                }
            }
        }
}
}