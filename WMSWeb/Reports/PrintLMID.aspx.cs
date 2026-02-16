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
    public partial class Admin_Print_LMID : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Session["Putawaylist"] != null)
                {
                    if (Session["Putawaylist"] is Inventory.ListInventory)
                    {
                        Inventory.ListInventory inventories = (Inventory.ListInventory)Session["Putawaylist"];

                        Inventory.ListInventory invList = new Inventory.ListInventory();
                        if (inventories.Count > 0)
                        {
                            foreach (Inventory inventory in inventories)
                            {
                                Inventory temp = Inventory.GetInventoryByID(inventory.LMID);
                                if (temp != null)
                                    invList.Add(temp);
                            }
                        }
                        gvwOrderLine.DataSource = invList;
                        gvwOrderLine.DataBind();
                    }
                    else if (Session["Putawaylist"] is OrderLine.ListOrderLine)
                    {
                        OrderLine.ListOrderLine orderlines1 = (OrderLine.ListOrderLine)Session["Putawaylist"];

                        OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
                        foreach (OrderLine orderline in orderlines1)
                        {
                            if (orderline.PutAwayQuantity.HasValue)
                            {
                                Inventory.ListInventory inventories = Inventory.GetInventoriesOrderlineID(orderline.OrderLineID);
                                if (inventories.Count > 0)
                                {
                                    foreach (Inventory inventory in inventories)
                                    {
                                        OrderLine temp = orderline;
                                        temp.LMID = inventory.LMID;
                                        temp.SubQuantity = inventory.Quantity;
                                        orderlines.Add(temp);
                                    }
                                }
                            }
                        }

                        gvwOrderLine.DataSource = orderlines;
                        gvwOrderLine.DataBind();
                    }
                }
            }
            base.Page_Load(sender, e);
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

        public string GetImagePath(object src)
        {
            string result = "";
            if (src != null)
            {
                if (!string.IsNullOrEmpty(src.ToString()))
                {
                    result = @"~/BarcodeFetch.ashx?vikatakavi=" + src.ToString();
                }
            }
            return result;
        }

        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Inventory orderline = e.Row.DataItem as Inventory;
                if (orderline == null)
                    return;

                Literal ltl = (Literal)e.Row.FindControl("ltlText");

                ltl.Text = "<br>" + orderline.ProductSupplimentByProductSupplimentID.ProductName + "(" + orderline.ProductSupplimentByProductSupplimentID.ProductID + ")<br>" + orderline.LocationByLocationID.DefaultLookUpText + "<br>Putaway : " + ((DateTime)orderline.PutawayDate).ToString("dd/MM/yyyy HH:mm:ss") + "<br><br>";

            }
        }

    }
}