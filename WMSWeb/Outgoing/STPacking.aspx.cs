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
using QI.BLL.Inventory;
using System.Text;
using QI.WS;
using QI.BLL.WMS;
using QI;
using Excel;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_packing_goods : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;
        Courier.ListCourier Couriers = new Courier.ListCourier();

        protected void Page_Load(object sender, EventArgs e)
        {
            btnPacked.Visible = this.IsInRole(Modules.ST_Packing, AccessLevel.WriteAccess);
            if (!Page.IsPostBack)
            {
                Couriers = Courier.GetCouriers();
                foreach (Courier courier in Couriers)
                {
                    ddlBulkCourier.Items.Add(new ListItem(courier.Fullname, courier.ID));
                }
                panelButton.Visible = false;

            }
            base.Page_Load(sender, e);
        }

        private void showAll()
        {
            gvwOrderLine.DataSource = OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packing, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, null);
            gvwOrderLine.DataBind();
            panelButton.Visible = gvwOrderLine.Rows.Count != 0;
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            showAll();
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

        #region  commented Packing code

        //protected void btnPacked_Click(object sender, EventArgs e)
        //{
        //    bool isValid = true;
        //    bool is1Checked = false;
        //    string ErrMsg = "";
        //    Hashtable ht = new Hashtable();


        //    Inventory.ListInventory inventoryList = new Inventory.ListInventory();
        //    OrderLine.ListOrderLine orderlineList = new OrderLine.ListOrderLine();

        //    if (gvwOrderLine.Rows.Count > 0)
        //    {             
        //        foreach (GridViewRow gvrow in gvwOrderLine.Rows)
        //        {
        //            if (((CheckBox)gvrow.FindControl("chkCheck")).Checked)
        //            {
        //                if (!is1Checked)
        //                    is1Checked = true;

        //                DropDownList ddlLocation = ((DropDownList)gvrow.FindControl("ddlLocation"));
        //                if (ddlLocation.SelectedValue != "")
        //                {

        //                    Inventory inventory = Inventory.GetInventoryByID(ddlLocation.SelectedValue);
        //                    if (inventory.Quantity >= Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text))
        //                    {
        //                        if (!inventory.ReservedQuantity.HasValue)
        //                            inventory.ReservedQuantity = 0;
        //                        inventory.ReservedQuantity = inventory.ReservedQuantity + Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);
        //                        inventory.Quantity = inventory.Quantity - Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);
        //                        inventoryList.Add(inventory.Clone());

        //                        OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));
        //                        orderline.LineInfo = ddlLocation.SelectedValue;
        //                        orderline.Status = OrderlineStatus.Packing.ToString();
        //                        orderlineList.Add(orderline.Clone());
        //                        ht.Add(orderline.OrderLineID, inventory.LocationID);
        //                    }
        //                    else
        //                    {
        //                        gvrow.ForeColor = System.Drawing.Color.Red;
        //                        if (isValid)
        //                            isValid = false;
        //                        ErrMsg = "Insufficient Inventory at selected Location.";
        //                        break;
        //                    }
        //                }
        //                else
        //                {
        //                     gvrow.ForeColor = System.Drawing.Color.Red;
        //                     if (isValid)
        //                        isValid = false;

        //                    if (ddlLocation.Items.Count > 1)
        //                        ErrMsg = "Location not specified for picking";
        //                    else
        //                        ErrMsg = "Stock not available for the selected Product.";

        //                    break;
        //                }
        //            }                    
        //        }

        //        if (!isValid)
        //        {
        //            PopupMsg(ErrMsg);
        //        }
        //         else if(!is1Checked)
        //        {
        //            PopupMsg("Please select Items to be picked.");
        //        }
        //        else if (isValid && is1Checked)
        //        {
        //            using (TransactionScope scope = new TransactionScope())
        //            {
        //                foreach (Inventory inv in inventoryList)
        //                {
        //                    Inventory.UpdateInventory(inv);
        //                }

        //                foreach (OrderLine order in orderlineList)
        //                {
        //                    ProductTransaction.InsertProductTransaction(order.LineInfo, order.SubQuantity, Globals.GetDate(), Convert.ToInt64(ht[order.OrderLineID]), null,
        //                        Convert.ToInt32(TransactionType.Stock_Reserve), order.OrderHeaderID, this.CurrentWarehouseID,
        //                        Convert.ToInt32(User.Identity.Name), Globals.GetDate());

        //                    OrderLine.UpdateOrderLine(order);
        //                }
        //               scope.Complete();
        //            }
        //            gvwOrderLine.DataBind();
        //            btnPacked.Visible = gvwOrderLine.Rows.Count != 0;
        //            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPicklist.aspx?flag=1\' width=\'900px\' height=\'500px\' title=\'Print Picklist\' ></iframe>');',1000);"), true);
        //        }
        //    } 
        //}

        //string orderno = "";

        #endregion


        protected void btnScanner_Click(object sender, EventArgs e)
        {
            string LMID = "";
            if (txtScanner.Text != "")
            {
                LMID = txtScanner.Text;
                if (LMID.Length == 12)
                {
                    Inventory inventory = Inventory.GetInventoryByID(LMID);
                    if (inventory != null)
                    {
                        int ReservedQty = 0;
                        if (inventory.ReservedQuantity.HasValue)
                            ReservedQty = Convert.ToInt32(inventory.ReservedQuantity);

                        foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                        {
                            if (ReservedQty > 0)
                            {
                                string rowLMID = ((HiddenField)gvrow.FindControl("hdnLMID")).Value;

                                if (LMID.Equals(rowLMID))
                                {
                                    CheckBox chk = ((CheckBox)gvrow.FindControl("chkCheck"));
                                    int rowQty = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);
                                    if (chk.Checked)
                                        ReservedQty = ReservedQty - rowQty;
                                    else
                                    {
                                        if (rowQty <= ReservedQty)
                                        {
                                            chk.Checked = true;
                                            ReservedQty = ReservedQty - rowQty;
                                        }
                                    }

                                }
                            }
                            else
                            {
                                break;
                            }

                        }

                    }
                }
                else
                {
                    txtScanner.Text = "";
                }
            }

            txtScanner.Text = "";
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_watcher", "setTimeout('ScannerDetector();',1000);document.getElementById('ctl00_MainContent_txtScanner').focus();", true);
        }

        protected void btnPacked_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            bool is1Checked = false;
            string ErrMsg = "";
            bool hasErrors = false;

            if (ddlPackingType.SelectedValue == "2")
                if (ddlBulkCourier.SelectedValue == "")
                {
                    ErrMsg = "Please Select Courier";
                    PopupMsg(ErrMsg);
                    return;
                }

            bool breakall = false;

            if (gvwOrderLine.Rows.Count > 0)
            {
                //WMSWebService ws = new WMSWebService();
                WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                OrderHeader.ListOrderHeader orderPacking = new OrderHeader.ListOrderHeader();
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        DropDownList ddlCourier = null;
                        if (ddlPackingType.SelectedValue == "1")
                            ddlCourier = ((DropDownList)gvrow.FindControl("ddlCourier"));
                        else
                            ddlCourier = ddlBulkCourier;

                        if (ddlCourier.SelectedValue != "")
                        {
                            Int64 orderlineID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[0]);
                            Int64 orderheaderID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[1]);
                            Int32 SubQty = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);

                            OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(orderheaderID);

                            bool isValidTrans = true;
                            if (Convert.ToInt32(orderheader.SubOrderType) != Convert.ToInt32(SubOrderType.StockTransferOut))
                            {
                                if (warehouse != null)
                                {
                                    DataSet ds = GetShipDataset();
                                    DataRow dr = ds.Tables[0].NewRow();
                                    dr[0] = Convert.ToDecimal(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2]); ;
                                    dr[1] = orderheader.OrderLinesByOrderHeaderID[0].ProductSupplimentBySubProductSupplimentID.ProductID;
                                    ds.Tables[0].Rows.Add(dr);
                                    DataSet dsResult = WMSWebService.wsShipPack(ConfigurationManager.AppSettings["ISMPass"].ToString(), ddlCourier.SelectedValue, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds);

                                    isValidTrans = false;
                                    if (dsResult.Tables.Count > 0)
                                    {
                                        if (dsResult.Tables[0].Columns.Count == 3)
                                        {
                                            WSTracking.InsertWSTracking(orderlineID, orderheader.OrderLinesByOrderHeaderID[0].ShipNo.ToString(), Globals.GetDate(), WsPackErrMsg(dsResult.Tables[0].Rows[0][2].ToString()), "Packing", Convert.ToInt32(User.Identity.Name), "");

                                            if (Convert.ToInt32(dsResult.Tables[0].Rows[0][2]) == 111)
                                            {
                                                isValidTrans = true;
                                            }
                                            else
                                            {
                                                ErrMsg = WsPackErrMsg(dsResult.Tables[0].Rows[0][2].ToString());

                                                //PopupMsg("ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " not packed." + ErrMsg);
                                                //return;
                                            }

                                        }
                                        else
                                        {
                                            ErrMsg = "Invalid dataset returned by webservice.";
                                            if (dsResult.Tables[0].Rows.Count > 0)
                                                WSTracking.InsertWSTracking(orderlineID, orderheader.OrderLinesByOrderHeaderID[0].ShipNo.ToString(), Globals.GetDate(), dsResult.Tables[0].Rows[0][0].ToString(), "Packing : failure case", Convert.ToInt32(User.Identity.Name), "");
                                            else
                                                WSTracking.InsertWSTracking(orderlineID, orderheader.OrderLinesByOrderHeaderID[0].ShipNo.ToString(), Globals.GetDate(), "an error or no record match", "Packing : failure case", Convert.ToInt32(User.Identity.Name), "");

                                        }
                                    }
                                    else
                                        ErrMsg = "Invalid dataset returned by webservice.";

                                }
                                else
                                {
                                    isValidTrans = false;
                                    ErrMsg = "Warehouse detailes are not available.";

                                }
                            }

                            if (((byte)orderheader.Status == (byte)OrderStatus.Packed) || ((byte)orderheader.Status == (byte)OrderStatus.Ready_to_ship) || ((byte)orderheader.Status == (byte)OrderStatus.Delivered))
                            {
                                isValidTrans = false;
                                ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                                gvrow.ToolTip = "Shipment already packed.";
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                ((Label)gvrow.FindControl("lblStatus")).Text = "Packed";

                                // PopupMsg(gvrow.ToolTip);
                                // return;

                            }

                            if (isValidTrans)
                            {
                                //eric 20110118, to add transaction 

                                //bool res = OrderLine.UpdateOrderLine(orderlineID, null, OrderlineStatus.Packed.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                                //if(!res)
                                //    OrderLine.UpdateOrderLine(orderlineID, null, OrderlineStatus.Packed.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                                //orderheader.CourierID = ddlCourier.SelectedValue;  
                                ////orderheader.Status = Convert.ToByte(OrderStatus.Packed);
                                ////orderheader.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                ////orderheader.UpatedDate = Globals.GetDate();
                                //bool res1 = OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.Packed), ddlCourier.SelectedValue, "", Convert.ToInt32(User.Identity.Name), Globals.GetDate()); //OrderHeader.UpdateOrderHeader(orderheader);

                                //if(!res1)
                                //    OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.Packed), ddlCourier.SelectedValue, "", Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                                orderheader.CourierID = ddlCourier.SelectedValue;
                                QI.BLL.WMS.WMSService WMSService = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                                WMSService.wsProcessSTPacking(orderlineID, orderheader, User.Identity.Name, Globals.GetDate());


                                orderPacking.Add(orderheader.Clone());

                                ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                                ddlCourier.Enabled = false;
                                gvrow.ForeColor = System.Drawing.Color.Green;
                                gvrow.ToolTip = "ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " packed successfully.";
                                ((Label)gvrow.FindControl("lblStatus")).Text = "Packed";

                            }
                            else
                            {
                                if (!hasErrors)
                                    hasErrors = true;

                                gvrow.ForeColor = System.Drawing.Color.Red;
                                if (((Label)gvrow.FindControl("lblStatus")).Text != "Packed")
                                    gvrow.ToolTip = "ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " not packed." + ErrMsg;
                                else
                                    gvrow.ToolTip = "Shipment already packed.";

                                //PopupMsg(gvrow.ToolTip);
                                //return;

                                ErrMsg = gvrow.ToolTip;
                                breakall = true;
                                break;
                            }
                        }
                        else
                        {
                            if (isValid)
                                isValid = false;

                            //PopupMsg("Please select courier service provider.");
                            //return;
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "Please select courier service provider.";
                            ErrMsg = "Please select courier service provider.";
                            breakall = true;
                            break;
                        }
                    }
                }


                if (breakall)
                {
                    PopupMsg(ErrMsg);
                }
                else if (!is1Checked)
                {
                    PopupMsg("Please select items to be packed.");
                }
                else if (!isValid)
                {
                    PopupMsg("Please select courier service provider.");
                }
                else if (isValid && is1Checked)
                {
                    if (!hasErrors)
                    {
                        if (ViewState["LastSearchBy"] != null)
                        {
                            if (ViewState["LastSearchBy"].ToString() == "Mixed")
                            {
                                lastSearch = "Mixed";
                                GetDataFromWebservice(false);
                            }
                            else if (ViewState["LastSearchBy"].ToString() == "SearchByShip")
                            {
                                lastSearch = "SearchByShip";
                                isSearchByShip = true;
                                GetDataFromWebservice(true);
                            }
                            else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                            {
                                lastSearch = "SearchByProd";
                                isSearchByShip = false;
                                GetDataFromWebservice(true);
                            }
                            else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                            {
                                lastSearch = "SearchByReship";
                                GetDataFromWebservice(false);
                            }
                            else
                            {
                                lastSearch = "SearchByWMSSO";
                                GetDataFromWebservice(false);
                            }
                        }
                        else
                            showAll();

                        Session["PrintPackingLabel"] = orderPacking;
                        this.PopupMsg("Packing Completed for selected items.");
                    }
                    else
                    {
                        this.PopupMsg("Some Items, which are marked with RED color, are not packed.");
                    }
                }

                HideAndSeek();
            }
        }

        private void HideAndSeek()
        {
            if (ViewState["LastSearchBy"] != null)
            {
                if (ViewState["LastSearchBy"].ToString() == "SearchByWMSSO")
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "hideseek", @"setTimeout('HideAndSeek(""3"");',1000);", true);
                }
                else if (ViewState["LastSearchBy"].ToString() == "SearchByReship")
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "hideseek", @"setTimeout('HideAndSeek(""2"")',1000);", true);
                }
            }
        }

        protected void btnRevertShipments_Click(object sender, EventArgs e)
        {
            bool is1Checked = false;
            bool isSuccess = false;
            bool isPartial = false;
            Inventory.ListInventory inventoryList = new Inventory.ListInventory();
            foreach (GridViewRow gvrow in gvwOrderLine.Rows)
            {
                if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                {
                    if (!is1Checked)
                        is1Checked = true;

                    Int64 orderlineID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[0]);
                    Int64 orderheaderID = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[1]);
                    Int32 SubQty = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);

                    bool isAllSuccess = true;

                    OrderLine orderline = OrderLine.GetOrderLineByID(orderlineID);
                    if (orderline != null)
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
                                        Inventory inventory = Inventory.GetInventoryByID(LMID_AND_Qty.GetValue(0).ToString());
                                        if (inventory != null)
                                        {
                                            if ((int)inventory.ReservedQuantity >= Convert.ToInt32(LMID_AND_Qty.GetValue(1)))
                                            {
                                                //inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                //inventory.Quantity = (int)inventory.Quantity +  Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                inventory.UpdatedBy = Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                inventoryList.Add(inventory);
                                            }
                                            else
                                                isAllSuccess = false;
                                        }
                                        else
                                            isAllSuccess = false;
                                    }
                                    else
                                        isAllSuccess = false;
                                }
                            }
                            else
                                isAllSuccess = false;
                        }
                        else
                            isAllSuccess = false;
                    }

                    if (!isAllSuccess)
                    {
                        isAllSuccess = true;
                        isPartial = true;
                    }

                    if (!isAllSuccess)
                    {
                        isPartial = true;
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " not cancelled, some of the Inventory Items can not be found.";
                    }
                    else
                    {
                        foreach (Inventory inv in inventoryList)
                        {
                            if (orderline.OrderHeaderByOrderHeaderID.SubOrderType.Value == (int)SubOrderType.SO)
                                Inventory.InsertInventory(Globals.GetUniqueKey(), inv.ProductSupplimentID, inv.UpdatedBy.Value, 0, inv.UOM, inv.BatchNo, null, inv.StockTypeID, inv.SubStockTypeID, inv.PutawayDate, InventoryStatus.Unpacked.ToString(), this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), inv.OrderLineID, inv.AuditID, inv.LotNo, inv.ExpiryDate);
                            else
                                Inventory.InsertInventory(Globals.GetUniqueKey(), inv.ProductSupplimentID, inv.UpdatedBy.Value, 0, inv.UOM, inv.BatchNo, null, inv.StockTypeID, inv.SubStockTypeID, inv.PutawayDate, InventoryStatus.Reverted_StockTransfer.ToString(), this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), inv.OrderLineID, inv.AuditID, inv.LotNo, inv.ExpiryDate);

                            Inventory.UpdateInventory(inv.LMID, 0, -inv.UpdatedBy.Value, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                        }

                        if (orderline.OrderHeaderByOrderHeaderID.SubOrderType.Value == (int)SubOrderType.SO)
                        {
                            OrderHeader.DeleteOrderHeader((long)orderline.OrderHeaderID);
                        }
                        else
                        {
                            OrderLine.UpdateOrderLine(orderline.OrderLineID, OrderlineStatus.Reverted.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                            OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(QI.OrderStatus.Cancelled), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                        }

                        ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                        gvrow.ToolTip = "Shipment reverted successfully.";
                        gvrow.ForeColor = System.Drawing.Color.Green;

                        isSuccess = true;
                        gvrow.ForeColor = System.Drawing.Color.Green;
                        ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                        gvrow.ToolTip = "ShipNo:" + gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2].ToString() + " has been rolled back.";

                        OrderLine.DeleteOrderLine(orderlineID);
                        OrderHeader.DeleteOrderHeader(orderheaderID);
                    }
                }
            }
            if (!is1Checked)
            {
                PopupMsg("Please select Items to be rolledback.");
            }
            else
            {
                if (isSuccess)
                {
                    if (isPartial)
                    {
                        PopupMsg("Some of the selected Shipments have rolled back.");
                    }
                    else
                    {
                        PopupMsg("Selected Shipments have successfully rolled back.");
                    }

                    if (ViewState["LastSearchBy"] != null)
                    {
                        if (ViewState["LastSearchBy"].ToString() == "Mixed")
                        {
                            lastSearch = "Mixed";
                            GetDataFromWebservice(false);
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByShip")
                        {
                            lastSearch = "SearchByShip";
                            isSearchByShip = true;
                            GetDataFromWebservice(true);
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                        {
                            lastSearch = "SearchByProd";
                            isSearchByShip = false;
                            GetDataFromWebservice(true);
                        }
                        else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                        {
                            lastSearch = "SearchByReship";
                            GetDataFromWebservice(false);
                        }
                        else
                        {
                            lastSearch = "SearchByWMSSO";
                            GetDataFromWebservice(false);
                        }
                    }
                }
            }
        }

        private DataSet GetShipDataset()
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            dt.Columns.Add("ShipNo");
            dt.Columns.Add("ProdCode");
            ds.Tables.Add(dt);

            return ds;
        }

        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (lastSearch == "SearchByWMSSO")
                    e.Row.Cells[11].Text = "To Warehouse";
                else
                    e.Row.Cells[11].Text = "IRID";

                if (Couriers.Count == 0)
                    Couriers = Courier.GetCouriers();
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                OrderLine orderline = e.Row.DataItem as OrderLine;
                if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType == (int)SubOrderType.StockTransferOut)
                    e.Row.Cells[11].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;

                if (Couriers.Count > 0)
                {
                    DropDownList ddl = ((DropDownList)e.Row.FindControl("ddlCourier"));
                    foreach (Courier courier in Couriers)
                    {
                        ddl.Items.Add(new ListItem(courier.Fullname, courier.ID));
                    }
                    ddl.Visible = int.Parse(ddlPackingType.SelectedValue) == 1;
                }

                var ckbCusKit = e.Row.FindControl("ckbCusKit") as CheckBox;
                if (ckbCusKit != null)
                {
                    ckbCusKit.Checked = (orderline.IsCusKit != 0);
                }
            }
        }



        string lastSearch = "";
        bool isSearchByShip = true;

        private void GetDataFromWebservice(bool isBulkSearch)
        {

            ViewState["LastSearchBy"] = lastSearch;

            bool call2Ws = true;

            if (lastSearch.Equals("SearchByWMSSO"))
                call2Ws = false;

            if (lastSearch.Equals("SearchByReship"))
                call2Ws = false;

            if (!call2Ws)
            {

                Int64? ProductID = null;
                if (lastSearch != "SearchByReship")
                    gvwOrderLine.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null, txtBatchNo.Text, null, null);
                else
                    gvwOrderLine.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packing, this.CurrentWarehouseID, Convert.ToByte(QI.OrderStatus.Pending), null, txtBatchNo.Text, null, null);

                Couriers = Courier.GetCouriers();
                gvwOrderLine.DataBind();

                panelButton.Visible = gvwOrderLine.Rows.Count != 0;
            }

            // lblMsg.Text = ErrorMsg;

        }


        protected void btnSearchTransfer_Click(object sender, EventArgs e)
        {
            if (ddlPOType.SelectedValue == "3")
                lastSearch = "SearchByWMSSO";
            else if (ddlPOType.SelectedValue == "2")
                lastSearch = "SearchByReship";
            GetDataFromWebservice(false);
        }


        protected void ddlPackingType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlBulkCourier.Visible = int.Parse(ddlPackingType.SelectedValue) == 2;

            foreach (GridViewRow gvrow in gvwOrderLine.Rows)
            {
                DropDownList ddlCourier = ((DropDownList)gvrow.FindControl("ddlCourier"));
                ddlCourier.Visible = int.Parse(ddlPackingType.SelectedValue) == 1;
            }
        }


        private string WsPackErrMsg(string errcode)
        {
            string res = "";

            if (errcode == "100")
                res = "Invalid Password";
            if (errcode == "101")
                res = "Invalid ShipNo";
            if (errcode == "102")
                res = "Different Product Code";
            if (errcode == "103")
                res = "Invalid status";
            if (errcode == "104")
                res = "Different courier";
            if (errcode == "105")
                res = "Different warehouse";
            if (errcode == "106")
                res = "Invalid TCType";
            if (errcode == "107")
                res = "Invalid ShipOutDetail";
            if (errcode == "108")
                res = "Duplicate ShipNo";
            if (errcode == "109")
                res = "Not enough stock";
            if (errcode == "110")
                res = "Webservice Error";
            if (errcode == "111")
                res = "Success";

            return res;
        }



    }
}