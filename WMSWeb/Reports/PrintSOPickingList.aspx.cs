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
using Excel;

namespace QI.UI.Admin
{
    public partial class Admin_Print_PickList_rpt : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                BindGrid();

                if (Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "111")
                        this.PopupMsg("Picking completed successfully.");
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
                Inventory.ListInventory invList = (Inventory.ListInventory)Session["CurrentPickList"];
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
                var productUOM = DataBinder.Eval(e.Row.DataItem, "ProductSupplimentByProductSupplimentID.ProductUOMList") as UnitOfMeasure.ListUnitOfMeasure;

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
            OrderType[] ordertypes = { OrderType.SO, OrderType.NES, OrderType.Y104, OrderType.Y105, OrderType.Y1F1, OrderType.Y1F2 };
            OrderlineStatus[] orderlineStatuses = { OrderlineStatus.Packing, OrderlineStatus.Packed, OrderlineStatus.Delivered };

            Inventory.ListInventory invList = new Inventory.ListInventory();
            OrderLine.ListOrderLine orders = new OrderLine.ListOrderLine();
            if (txtBatchNo.Text != "" && txtPONo.Text != "")
            {
                foreach (var ordertype in ordertypes)
                {
                    foreach (var orderlineStatus in orderlineStatuses)
                    {
                        var items = OrderLine.GetSOList(null, Convert.ToInt32(ordertype), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, orderlineStatus, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null);
                        if (items != null)
                            orders.AddRange(items);
                    }
                }
                //orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Packing, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                //orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Packed, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                //orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), null, null, 0, 0, 0, 0, Convert.ToDecimal(txtPONo.Text), null, OrderlineStatus.Delivered, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
            }
            else if (txtBatchNo.Text != "")
            {
                foreach (var ordertype in ordertypes)
                {
                    foreach (var orderlineStatus in orderlineStatuses)
                    {
                        var items = OrderLine.GetSOList(null, Convert.ToInt32(ordertype), null, null, 0, 0, 0, 0, 0, null, orderlineStatus, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null);
                        if (items != null)
                            orders.AddRange(items);
                    }
                }
                //orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Packing, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                //orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Packed, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
                //orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), null, null, 0, 0, 0, 0, 0, null, OrderlineStatus.Delivered, this.CurrentWarehouseID, null, null, txtBatchNo.Text, null, null));
            }
            else if (txtPONo.Text != "")
            {
                foreach (var ordertype in ordertypes)
                {
                    var items = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), null, Convert.ToInt32(ordertype), null, this.CurrentWarehouseID);
                    if (items != null)
                        orders.Add(items);
                }

                //orders.Add(OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtPONo.Text), null, Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID));
            }

            if (orders.Count > 0)
            {
                foreach (OrderLine orderline in orders)
                {
                    if (orderline == null)
                        continue;

                    if (String.IsNullOrEmpty(orderline.Description))
                        continue;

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

                gvwInventory.DataSource = invList;
                gvwInventory.DataBind();
            }
            else
            {
                PopupMsg("Please enter search terms");
            }


        }

        protected void btnBulk_Click(object sender, EventArgs e)
        {
            string ErrMsg = "";
            try
            {
                OrderLine.ListOrderLine orders = new OrderLine.ListOrderLine();
                ExcelDataReader excelReader = new ExcelDataReader(fuExcel.FileContent, true);
                fuExcel.FileContent.Close();
                DataSet wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
                DataTable dt = excelReader.WorkbookData.Tables[0];
                if (dt.Rows.Count > 0)
                {
                    if (dt.Columns.Count == 1)
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row[0] != DBNull.Value)
                            {
                                if (Globals.IsNumeric(row[0]))
                                {
                                    orders.Add(OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(row[0]), null, Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID));
                                }
                            }
                        }
                    }
                }

                if (orders.Count > 0)
                {
                    Inventory.ListInventory invList = new Inventory.ListInventory();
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
                }
            }
            catch (Exception ex)
            {
                ErrMsg = ex.Message;
                this.PopupMsg(ErrMsg);
            }
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=ShipSearchTemplate.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/ShipSearchTemplate.xls"));
            Response.End();
        }

    }
}