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
    public partial class Admin_Print_LMID_putaway_incoming : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                if (Session["Putawaylist"] != null)
                {
                    if (Session["Putawaylist"] is OrderLine.ListOrderLine)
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
                    else if (Session["Putawaylist"] is Inventory.ListInventory)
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

        protected void gvwOrderLine_RowCreated11(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        int count = 0;
        protected void gvwOrderLine_RowCreated(object sender, GridViewRowEventArgs e)
        {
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

        int total = 0;
        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Inventory inventory = e.Row.DataItem as Inventory; //Inventory.GetInventoryByID(LMID);
                UnitOfMeasure.ListUnitOfMeasure productUOM = new UnitOfMeasure.ListUnitOfMeasure();
                string LMID = DataBinder.Eval(e.Row.DataItem, "LMID").ToString();
                if (!String.IsNullOrEmpty(LMID))
                {

                    if (inventory != null)
                    {
                        productUOM = inventory.ProductSupplimentByProductSupplimentID.ProductUOMList;
                        Label lbl = (Label)e.Row.FindControl("lblLocation");
                        lbl.Text = inventory.LocationByLocationID.DefaultLookUpText;

                        if (inventory.LocationByLocationID.StorageTypeByStorageTypeID != null)
                            ((Label)e.Row.FindControl("lblStorageType")).Text = inventory.LocationByLocationID.StorageTypeByStorageTypeID.DefaultLookUpText;
                    }
                }



                int Qty = Convert.ToInt32((DataBinder.Eval(e.Row.DataItem, "Quantity")));
                total += Qty;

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
                        _qty = String.Format("{0} {1}/ {2}", Qty / multiply, productUOM[k].DefaultLookUpText, _qty);
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }
                }


                e.Row.Cells[5].Text = _qty;
            }

            if (e.Row.RowType == DataControlRowType.Footer)
            {
                lblTotal.Text = "<strong>Total QTY. Pieces :</strong> " + total.ToString();
            }
        }
    }
}


/*
 <div class="repHeader">
        <asp:Repeater ID="rptHeader" runat="server" DataSourceID="objOrderHeader">
             <ItemTemplate>
                    <table style="border-collapse:collapse;"  cellpadding="4" cellspacing="4" border="0" width="100%" >
                      <tr>
                        <td >
                           <strong>Trans ID : <font ><%# Eval("OrderNo") %>  </font> </strong>
                        </td>
                         <td >
                         <strong>Receive Date : </strong> <%# Eval("OrderDate", "{0:d}") %> 
                        </td>
                      </tr>                     
                    </table>           
                </ItemTemplate>  
         </asp:Repeater>
         
         <p></p>
*/