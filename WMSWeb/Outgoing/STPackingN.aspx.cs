//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     2011-05-23    Kerry               Modify btnPacked_Click() function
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
using System.Collections.Generic;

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
            GetDataFromWebservice(false);
            #region Old Version
            //gvwOrderLine.DataSource = OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packing, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, null);                        
            //Session["STPacking_List"] = gvwOrderLine.DataSource;
            //gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["UnpackShipmentSize"].ToString());
            //gvwOrderLine.DataBind();
            //panelButton.Visible = gvwOrderLine.Rows.Count != 0;
            #endregion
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
            bool is1Checked = false;
            string ErrMsg = "";
            bool hasError = false;

            if (ddlPackingType.SelectedValue == "2")
                if (ddlBulkCourier.SelectedValue == "")
                {
                    ErrMsg = "Please Select Courier";
                    PopupMsg(ErrMsg);
                    return;
                }

            try
            {
                if (gvwOrderLine.Rows.Count > 0)
                {
                    StockTransferPackedParameter stockParamater = new StockTransferPackedParameter();
                    List<StockTransferRowInfo> rowInfoList = new List<StockTransferRowInfo>();
                    var OrderHeaderIDList = new List<long>();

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

                                StockTransferRowInfo rowInfo = new StockTransferRowInfo();
                                rowInfo.OrderHeaderID = orderheaderID;
                                rowInfo.OrderLineID = orderlineID;
                                rowInfo.SubQty = SubQty;
                                rowInfo.Courier = ddlCourier.SelectedValue;
                                rowInfo.rowIndex = gvrow.RowIndex;
                                rowInfo.ShipNo = Convert.ToDecimal(gvwOrderLine.DataKeys[gvrow.RowIndex].Values[2]);
                                rowInfoList.Add(rowInfo);
                                OrderHeaderIDList.Add(orderheaderID);
                            }
                            else
                            {
                                PopupMsg("Please select courier service provider.");
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                        }
                    }

                    stockParamater.UserID = Convert.ToInt32(User.Identity.Name);
                    stockParamater.UserName = Globals.LoggedinUserName();
                    stockParamater.WarehouseID = this.CurrentWarehouseID;
                    stockParamater.StockTransferGVRowInfer = rowInfoList.ToArray();

                    if (!is1Checked)
                    {
                        PopupMsg("Please select items to be packed.");
                        return;
                    }

                    ErrMsg = WMSServiceProxy.StockTransferPackedClick(ref stockParamater);

                    if (ErrMsg != "")
                    {
                        hasError = true;

                        GridViewRow gvrow = gvwOrderLine.Rows[stockParamater.errorRowIndex];
                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = ErrMsg;
                        PopupMsg(ErrMsg);
                        return;
                    }
                    
                    if (!hasError)
                    {
                        if (ViewState["LastSearchBy"] != null)
                        {
                            if (ViewState["LastSearchBy"].ToString() == "Mixed")
                            {
                                lastSearch = "Mixed";
                                BindNullDataSource(gvwOrderLine);
                                //GetDataFromWebservice(false);
                            }
                            else if (ViewState["LastSearchBy"].ToString() == "SearchByShip")
                            {
                                lastSearch = "SearchByShip";
                                isSearchByShip = true;
                                BindNullDataSource(gvwOrderLine);
                                //GetDataFromWebservice(true);
                            }
                            else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                            {
                                lastSearch = "SearchByProd";
                                isSearchByShip = false;
                                BindNullDataSource(gvwOrderLine);
                                //GetDataFromWebservice(true);
                            }
                            else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                            {
                                lastSearch = "SearchByReship";
                                BindNullDataSource(gvwOrderLine);
                                //GetDataFromWebservice(false);
                            }
                            else
                            {
                                lastSearch = "SearchByWMSSO";
                                BindNullDataSource(gvwOrderLine);
                                //GetDataFromWebservice(false);
                            }
                            Session["PrintPackingLabel"] = OrderHeaderIDList;
                        }
                        //else
                            //showAll();

                        this.PopupMsg("Packing Completed for selected items.");
                    }

                    HideAndSeek();
                }
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "Stock Transfer Packing Error:" + ex.Message, Convert.ToInt32(User.Identity.Name), ex.StackTrace);
                ErrMsg = ex.Message;
                PopupMsg(ErrMsg);
            }
        }

        //Add by Kerry 2011-05-25
        private void BindNullDataSource(GridView gv)
        {
            gv.DataSource = null; ;
            gv.DataBind();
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
                PopupMsg("Please select item(s) to roll back.");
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
                    e.Row.Cells[12].Text = "To Warehouse";
                else
                    e.Row.Cells[12].Text = "IRID";

                if (Couriers.Count == 0)
                    Couriers = Courier.GetCouriers();
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //OrderLine orderline = e.Row.DataItem as OrderLine;
                var stModel = e.Row.DataItem as STPackingModel;
                if (Convert.ToInt32(stModel.SubOrderType) == (int)SubOrderType.StockTransferOut)
                    e.Row.Cells[12].Text = stModel.WarehouseSuppliment;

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
                    ckbCusKit.Checked = (stModel.IsCusKit != null & stModel.IsCusKit != 0);
                }
            }
        }



        string lastSearch = "";
        bool isSearchByShip = true;

        private void GetDataFromWebservice(bool isBulkSearch)
        {
            var parameter = new SearchParameters();
            var OrderTypes = new List<int>();
            var SubOrderTypes = new List<int>();

            ViewState["LastSearchBy"] = lastSearch;

            parameter.productID = null;
            parameter.validCountryCode = "";
            parameter.yearTo = 0;
            parameter.yearFrom = 0;
            parameter.weekFrom = 0;
            parameter.weekTo = 0;
            parameter.currentWarehouseID = this.CurrentWarehouseID;
            parameter.courier = null;
            parameter.batchNo = txtBatchNo.Text;
            parameter.lotNo = null;
            parameter.onlyPickShipment = null;
            parameter.userId = null;
            parameter.orderDate = null;

            OrderTypes.Add(Convert.ToInt32(OrderType.SO));
            SubOrderTypes.Add(Convert.ToInt32(SubOrderType.StockTransferOut));

            var result = WMSServiceProxy.GetDataFromWebServiceSTPacking(lastSearch, isBulkSearch, parameter, Convert.ToByte(QI.OrderStatus.Pending), OrderlineStatus.Packing, OrderTypes.ToArray(), SubOrderTypes.ToArray());

            Session["STPacking_List"] = result;
            gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["STPackingSize"].ToString());
            Couriers = Courier.GetCouriers();
            gvwOrderLine.DataSource = result;
            gvwOrderLine.DataBind();

            panelButton.Visible = gvwOrderLine.Rows.Count != 0;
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

        protected static WMSService WMSServiceProxy
        {
            get
            {
                WMSService proxy = null;

                if (HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    if (HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name] != null)
                    {
                        proxy = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                    }
                    else
                        HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");
                }
                else
                    HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");
                proxy.Timeout = -1;

                return proxy;
            }
        }

        protected void gvwOrderLine_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            if (Session["STPacking_List"] == null)
                return;

            var invlist = Session["STPacking_List"] as STPackingModel[];

            if (invlist == null)
                return;

            gvwOrderLine.PageIndex = e.NewPageIndex;
            gvwOrderLine.DataSource = invlist;
            gvwOrderLine.DataBind();
        }

    }
}