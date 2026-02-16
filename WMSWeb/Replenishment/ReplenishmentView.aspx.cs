//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Tuesday October 10, 2009  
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
using QI.BLL.Inventory;
using System.Transactions;
using System.Text;
using QI.WS;
using QI.BLL.WMS;
using QI;
using Excel;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_UnpackShipment : AdminBasePage
    {
        OrderHeader order = null;
        protected void Page_Load(object sender, EventArgs e)
        {          
            if (!Page.IsPostBack)
            {
                if (Request.QueryString["vikatakavi"] != null)
                {
                     order = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));
                    if (order != null)
                    {
                        ltlOrderNo.Text = order.OrderNo;
                        ltlReqName.Text = order.OrderLinesByOrderHeaderID[0].UserByUpdatedBy.FullName;
                        ltlreqDate.Text = order.OrderDate.Value.ToString("d");

                        rptStockLevel.DataSource = order.OrderLinesByOrderHeaderID;
                        rptStockLevel.DataBind();

                        rptStockLevel1.DataSource = order.OrderLinesByOrderHeaderID;
                        rptStockLevel1.DataBind();


                        if (order.WarehouseSupplimentByToWarehouseSupplimentID != null)
                        {
                            ltlWarehouse.Text = order.WarehouseSupplimentByToWarehouseSupplimentID.WarehouseName;
                            ltlWarehouseFrom.Text = order.WarehouseSupplimentByToWarehouseSupplimentID.WarehouseName;
                            ltlAddress.Text = order.WarehouseSupplimentByToWarehouseSupplimentID.Address;

                            if (order.WarehouseSupplimentByToWarehouseSupplimentID.WarehouseTypeID.HasValue)
                            {
                                if ((int)WarehouseType.RepOffice == order.WarehouseSupplimentByToWarehouseSupplimentID.WarehouseTypeID.Value)
                                {
                                    ltlRepOff.Text = " X ";
                                }
                                else if ((int)WarehouseType.Stockiest == order.WarehouseSupplimentByToWarehouseSupplimentID.WarehouseTypeID.Value)
                                {
                                    ltlStockiest.Text = " X ";
                                }
                            }
                        }
                    }
                }
            }
            base.Page_Load(sender, e);
        }
       

        protected void rptStockLevel_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
            {
                OrderLine orderline = e.Item.DataItem as OrderLine;
                
                ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID4CurrentStock(orderline.SubProductSupplimentID.Value,   order.ToWarehouseID.Value);
                if (prod != null)
                {
                    ((Literal)e.Item.FindControl("ltlCurrent")).Text = prod.NonReservedQty.ToString();
                   // ((Literal)e.Item.FindControl("ltlReserved")).Text = prod.OutgoingQty.ToString();
                }


            }
        }

        protected void rptStockLevel1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.AlternatingItem || e.Item.ItemType == ListItemType.Item)
            {
               // OrderLine orderline = e.Item.DataItem as OrderLine;



            }
        }
}
}