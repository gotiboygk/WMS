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
    public partial class Admin_Print_PickList : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                try
                {
                    BindGrid();

                    if (Request.QueryString["flag"] != null)
                    {
                        if (Request.QueryString["flag"].ToString() == "111")
                            if (Request.QueryString["vikatakavi"] != null)
                                this.PopupMsg("Picking completed successfully with process no #" + Request.QueryString["vikatakavi"].ToString());
                            else
                                this.PopupMsg("Picking completed successfully");
                    }
                }
                catch (Exception ex)
                {

                }
            }
            else
            {

            }
            base.Page_Load(sender, e);
        }

        private void BindGrid()
        {
            if (Session["CurrentPickList"] != null)
            {
                //Inventory.ListInventory invList = (Inventory.ListInventory)Session["CurrentPickList"];
                var invList = Session["CurrentPickList"] as IEnumerable<BLL.WMS.Inventory>;
                gvwInventory.DataSource = invList;
                gvwInventory.DataBind();
            }
            else
            {
                gvwInventory.DataBind();
            }
        }

        protected void gvwInventory_rowdatabind(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                UnitOfMeasure.ListUnitOfMeasure productUOM = (UnitOfMeasure.ListUnitOfMeasure)(DataBinder.Eval(e.Row.DataItem, "ProductSupplimentByProductSupplimentID.ProductUOMList"));

                int Qty = Convert.ToInt32((DataBinder.Eval(e.Row.DataItem, "UpdatedBy")));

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

        protected void btnShowCurrent_Click(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            Inventory.ListInventory invList = new Inventory.ListInventory();
            OrderLine.ListOrderLine orders = new OrderLine.ListOrderLine();
            if (txtBatchNo.Text != "" && txtPONo.Text != "")
            {
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Packing, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Packed, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Delivered, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));

                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y104), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Packing, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y104), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Packed, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y104), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Delivered, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));

                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y105), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Packing, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y105), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Packed, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y105), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Delivered, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));

                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F1), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Packing, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F1), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Packed, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F1), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Delivered, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));

                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F2), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Packing, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F2), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Packed, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F2), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Delivered, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));

                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.NES), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Packing, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.NES), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Packed, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.NES), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Delivered, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
            }
            else if (txtBatchNo.Text != "")
            {
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Packing, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Packed, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Delivered, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));

                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y104), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Packing, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y104), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Packed, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y104), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Delivered, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));


                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y105), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Packing, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y105), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Packed, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y105), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Delivered, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));


                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F1), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Packing, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F1), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Packed, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F1), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Delivered, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));


                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F2), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Packing, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F2), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Packed, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F2), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Delivered, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));

                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.NES), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Packing, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.NES), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Packed, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.NES), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Delivered, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
            }
            else if (txtPONo.Text != "")
            {
                var orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), null, Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID);

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), null, Convert.ToInt32(OrderType.Y104), null, this.CurrentWarehouseID);

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), null, Convert.ToInt32(OrderType.Y105), null, this.CurrentWarehouseID);

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), null, Convert.ToInt32(OrderType.Y1F1), null, this.CurrentWarehouseID);

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), null, Convert.ToInt32(OrderType.Y1F2), null, this.CurrentWarehouseID);

                if (orderline == null)
                    orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), null, Convert.ToInt32(OrderType.NES), null, this.CurrentWarehouseID);


                if (orderline != null)
                    orders.Add(orderline);
            }

            // if (orders.Count > 0)
            //{
            foreach (OrderLine orderline in orders)
            {

                if (!String.IsNullOrEmpty(orderline.Description))
                {
                    string[] LMID_Qty = orderline.Description.Split(new char[] { '$' });
                    if (LMID_Qty.Length > 0)
                    {
                        foreach (string lmid_qty in LMID_Qty)
                        {
                            string[] LMID_AND_Qty = lmid_qty.Split(new char[] { '#' });
                            if (LMID_AND_Qty.Length == 2)
                            {
                                Inventory inventory1 = Inventory.GetInventoryByID(LMID_AND_Qty.GetValue(0).ToString());
                                if (inventory1 != null)
                                {
                                    inventory1.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                    inventory1.Status = "AWB:" + orderline.OrderHeaderByOrderHeaderID.ForwardOrderRef;
                                    invList.Add(inventory1);
                                }
                            }
                        }
                    }
                }
            }

            gvwInventory.DataSource = invList;
            gvwInventory.DataBind();
            //}
            //else
            //{
            //    PopupMsg("Please enter search terms");
            //}



        }

    }
}