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
using System.Linq;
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
using System.Text;
using QI.BLL.WMS;
using QI.WS;
using QI;
using Excel;
using QI.BLL.Inventory;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_Picking_goods : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;

        QI.BLL.Inventory.Courier.ListCourier courierlist = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            btnPacked.Visible = this.IsInRole(Modules.TransferShipment, AccessLevel.WriteAccess);

            if (!Page.IsPostBack)
            {
                //Product Binding
                var products = ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                ddlProductSupplimentProductSupplimentIDList.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();
                ddlProductName1.DataSource = products;
                ddlProductName1.DataBind();
                ddlProductCode1.DataSource = products;
                ddlProductCode1.DataBind();

                if (this.GetWHIDByUserId(Convert.ToInt32(Globals.LoggedinUserID())) > 0)
                {
                    //this.ddlWarehouseList.DataSource = WarehouseSuppliment.GetWarehouseSupplimentsAssigned2User(Convert.ToInt32(Globals.LoggedinUserID()));
                    this.ddlWarehouseList.DataSource = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSuppliments();
                    this.ddlWarehouseList.DataBind();
                    this.ddlWarehouseList.Visible = true;
                }
                else
                {
                    ddlWarehouseList.DataSource = WarehouseSuppliment.GetWarehouseSupplimentsAssigned2User(Convert.ToInt32(Globals.LoggedinUserID()));
                    ddlWarehouseList.DataBind();
                    if (Session["WarehouseID"] != null)
                    {
                        ListItem lt = ddlWarehouseList.Items.FindByValue(Session["WarehouseID"].ToString());
                        if (lt != null)
                            lt.Selected = true;
                    }
                    ddlWarehouseList.Enabled = false;
                }

                gvwOrderLine.DataBind();
                panelButton.Visible = gvwOrderLine.Rows.Count != 0;

                ddlWarehouseList.SelectedValue = this.CurrentWarehouseID.ToString();
            }
            lblMsg.Text = "";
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

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string ErrMsg = "";
            try
            {
                bool istrue = false;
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
                                    lstSearchValues.Items.Add(new ListItem(row[0].ToString()));
                                }
                            }
                        }
                    }
                }

                if (lstSearchValues.Items.Count > 0)
                {
                    lstSearchValues.Visible = true;
                    btnRemoveSearchByShip.Visible = true;
                    btnSearchByShip.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ErrMsg = ex.Message;
                this.PopupMsg(ErrMsg);
            }
        }


        bool isClientSearch = true;
        protected void btnPacked_Click(object sender, EventArgs e)
        {

            bool is1Checked = false;
            Hashtable ht = new Hashtable();

            DataTable dt = new DataTable();
            dt.Columns.Add("ShipNo");

            DataSet dsChgLoc = new DataSet();
            DataTable dtChgLoc = new DataTable();
            dtChgLoc.Columns.Add("SAPSONo", typeof(string));
            dtChgLoc.Columns.Add("SAPSOMaterialNo", typeof(string));
            dtChgLoc.Columns.Add("MaterialCode", typeof(Int64));
            dtChgLoc.Columns.Add("StorageLoc", typeof(string));
            dtChgLoc.Columns.Add("ShipNo", typeof(string));

            if (gvwOrderLine.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {

                    gvrow.ForeColor = System.Drawing.Color.Black;
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        decimal ShipNo = Convert.ToDecimal(((HiddenField)gvrow.FindControl("hdnShipNo")).Value);

                        DataRow dr = dt.NewRow();
                        dr[0] = ShipNo;
                        dt.Rows.Add(dr);

                        ht.Add(ShipNo, gvrow.RowIndex);
                    }
                }


                if (!is1Checked)
                {
                    PopupMsg("Please select shipment to be transfered.");
                }
                else if (is1Checked)
                {
                    //var wmsservice = new WMSWebService();

                    var cwarehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt64(ddlWarehouseList.SelectedValue));
                    var twarehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt64(ddlWarehouses.SelectedValue));

                    if (!cwarehouse.WarehouseID.HasValue)
                    {
                        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", string.Format("cwarehouse {0} contains no value @warehouseid",
                            cwarehouse.WarehouseSupplID), Globals.LoggedinUserID(), string.Empty);
                        return;
                    }

                    if (!twarehouse.WarehouseID.HasValue)
                    {
                        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", string.Format("twarehouse {0} contains no value @warehouseid",
                            twarehouse.WarehouseSupplID), Globals.LoggedinUserID(), string.Empty);
                        return;
                    }



                    DataSet ds = new DataSet();
                    ds.Tables.Add(dt);

                    DataSet dsResult = WMSWebService.wsTransferSalesOrder(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName(), ds,
                        cwarehouse.WarehouseID.Value, twarehouse.WarehouseID.Value, txtRemarks.Text);
                    //DataSet dsResult = wmsservice.wsTransferSalesOrder(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName(), ds,
                    //    cwarehouse.WarehouseID.Value, twarehouse.WarehouseID.Value, txtRemarks.Text);

                    if (dsResult.Tables.Count > 0)
                    {
                        if (dsResult.Tables[0].Columns.Count >= 2)
                        {
                            bool allTransfered = false;

                            if (dsResult.Tables[0].Rows.Count > 0)
                            {
                                if (dsResult.Tables[0].Rows.Count == 1 && ht.Count > 0)
                                {
                                    if (dsResult.Tables[0].Rows[0][2].ToString() == "111")
                                        allTransfered = true;
                                    else
                                    {
                                        PopupMsg(WsError(dsResult.Tables[0].Rows[0][2].ToString()));
                                        return;
                                    }
                                }

                                if (!allTransfered)
                                {
                                    if (dsResult.Tables[0].Columns.Count == 2)
                                    {
                                        foreach (DataRow dr in dsResult.Tables[0].Rows)
                                        {
                                            Inventory.ListInventory inventoryList = new Inventory.ListInventory();

                                            decimal shipno = Convert.ToDecimal(dr[0]);
                                            GridViewRow gvwrow = gvwOrderLine.Rows[Convert.ToInt32(ht[shipno])];
                                            if (dr[1].ToString() == "111")
                                            {
                                                gvwrow.ToolTip = "Shipment transfered to " + twarehouse.DefaultLookUpText;
                                                gvwrow.ForeColor = System.Drawing.Color.Green;
                                                ((CheckBox)gvwrow.FindControl("chkCheck")).Visible = false;
                                                ((CheckBox)gvwrow.FindControl("chkCheck")).Enabled = false;

                                                #region Inventory rollback

                                                bool isAllSuccess = true;
                                                OrderLine orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.SO), null, Convert.ToInt64(ddlWarehouseList.SelectedValue));

                                                if (orderline == null)
                                                    orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.SAPSO), null, Convert.ToInt64(ddlWarehouseList.SelectedValue));


                                                if (orderline != null)
                                                {
                                                    DataRow drChgLoc = dtChgLoc.NewRow();
                                                    drChgLoc["SAPSONo"] = orderline.OrderHeaderByOrderHeaderID.OrderNo.ToString();
                                                    drChgLoc["SAPSOMaterialNo"] = orderline.ItemNoOfPO.ToString();
                                                    ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(long.Parse(orderline.SubProductSupplimentID.ToString()));
                                                    drChgLoc["MaterialCode"] = Convert.ToInt64(prod.ProductID);
                                                    drChgLoc["StorageLoc"] = WarehouseSuppliment.GetSAPLocation(twarehouse.WarehouseSupplID);
                                                    drChgLoc["ShipNo"] = shipno.ToString();
                                                    dtChgLoc.Rows.Add(drChgLoc);

                                                    if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType != Convert.ToInt32(SubOrderType.StockTransferOut))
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
                                                                                // inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                                                // inventory.Quantity = (int)inventory.Quantity + Convert.ToInt32(LMID_AND_Qty.GetValue(1));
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
                                                            isAllSuccess = true; // Unpicked Shipments
                                                    }
                                                    else
                                                        isAllSuccess = false;


                                                    if (isAllSuccess)
                                                    {
                                                        foreach (Inventory inv in inventoryList)
                                                        {
                                                            Inventory.InsertInventory(Globals.GetUniqueKey(), inv.ProductSupplimentID, inv.UpdatedBy.Value, 0, inv.UOM, inv.BatchNo,
                                                                null, inv.StockTypeID, inv.SubStockTypeID, inv.PutawayDate, InventoryStatus.Unpacked.ToString(), Convert.ToInt64(ddlWarehouseList.SelectedValue),
                                                                Convert.ToInt32(User.Identity.Name), Globals.GetDate(), inv.OrderLineID, inv.AuditID, inv.LotNo, inv.ExpiryDate);
                                                            Inventory.UpdateInventory(inv.LMID, 0, -inv.UpdatedBy.Value, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                                        }

                                                        OrderHeader.DeleteOrderHeader((long)orderline.OrderHeaderID);
                                                    }

                                                }
                                                else
                                                {
                                                    // No Data in WMS
                                                    DataRow drChgLoc = dtChgLoc.NewRow();
                                                    drChgLoc["SAPSONo"] = ((HiddenField)gvwrow.FindControl("hdnShipNo")).Value.ToString();
                                                    drChgLoc["SAPSOMaterialNo"] = "";
                                                    drChgLoc["MaterialCode"] = Convert.ToInt64(((HiddenField)gvwrow.FindControl("hdnProductid")).Value);
                                                    drChgLoc["StorageLoc"] = WarehouseSuppliment.GetSAPLocation(twarehouse.WarehouseSupplID);
                                                    drChgLoc["ShipNo"] = shipno.ToString();
                                                    dtChgLoc.Rows.Add(drChgLoc);

                                                }
                                                #endregion

                                            }
                                            else
                                            {
                                                gvwrow.ToolTip = "Error: " + WsError(dr[1].ToString());
                                                gvwrow.ForeColor = System.Drawing.Color.Red;
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (DictionaryEntry item in ht)
                                    {
                                        Inventory.ListInventory inventoryList = new Inventory.ListInventory();

                                        decimal shipno = Convert.ToDecimal(item.Key);
                                        GridViewRow gvwrow = gvwOrderLine.Rows[Convert.ToInt32(item.Value)];

                                        gvwrow.ToolTip = "Shipment transfered to " + twarehouse.DefaultLookUpText;
                                        gvwrow.ForeColor = System.Drawing.Color.Green;
                                        ((CheckBox)gvwrow.FindControl("chkCheck")).Visible = false;
                                        ((CheckBox)gvwrow.FindControl("chkCheck")).Enabled = false;

                                        #region Inventory rollback

                                        bool isAllSuccess = true;
                                        OrderLine orderline = OrderLine.GetOrderLineByShipNo(shipno, null, 0, null, Convert.ToInt64(ddlWarehouseList.SelectedValue));
                                        if (orderline == null)
                                            orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.Y105), null, Convert.ToInt64(ddlWarehouseList.SelectedValue));
                                        if (orderline == null)
                                            orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.NES), null, Convert.ToInt64(ddlWarehouseList.SelectedValue));
                                        if (orderline == null)
                                            orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.Y104), null, Convert.ToInt64(ddlWarehouseList.SelectedValue));
                                        if (orderline == null)
                                            orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.Y1F1), null, Convert.ToInt64(ddlWarehouseList.SelectedValue));
                                        if (orderline == null)
                                            orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.Y1F2), null, Convert.ToInt64(ddlWarehouseList.SelectedValue));

                                        if (orderline != null)
                                        {
                                            if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType != Convert.ToInt32(SubOrderType.StockTransferOut))
                                            {
                                                DataRow drChgLoc = dtChgLoc.NewRow();
                                                drChgLoc["SAPSONo"] = orderline.OrderHeaderByOrderHeaderID.OrderNo.ToString();
                                                drChgLoc["SAPSOMaterialNo"] = orderline.ItemNoOfPO.ToString();
                                                ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(long.Parse(orderline.SubProductSupplimentID.ToString()));
                                                drChgLoc["MaterialCode"] = Convert.ToInt64(prod.ProductID);
                                                drChgLoc["StorageLoc"] = WarehouseSuppliment.GetSAPLocation(twarehouse.WarehouseSupplID);
                                                drChgLoc["ShipNo"] = shipno.ToString();
                                                dtChgLoc.Rows.Add(drChgLoc);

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
                                                                        // inventory.ReservedQuantity = (int)inventory.ReservedQuantity - Convert.ToInt32(LMID_AND_Qty.GetValue(1));
                                                                        // inventory.Quantity = (int)inventory.Quantity + Convert.ToInt32(LMID_AND_Qty.GetValue(1));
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
                                                    isAllSuccess = true; // Unpicked Shipments
                                            }
                                            else
                                                isAllSuccess = false;


                                            if (isAllSuccess)
                                            {
                                                foreach (Inventory inv in inventoryList)
                                                {
                                                    Inventory.InsertInventory(Globals.GetUniqueKey(), inv.ProductSupplimentID, inv.UpdatedBy.Value, 0, inv.UOM, inv.BatchNo, null, inv.StockTypeID,
                                                        inv.SubStockTypeID, inv.PutawayDate, InventoryStatus.Unpacked.ToString(), this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name),
                                                        Globals.GetDate(), inv.OrderLineID, inv.AuditID, inv.LotNo, inv.ExpiryDate);
                                                    Inventory.UpdateInventory(inv.LMID, 0, -inv.UpdatedBy.Value, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                                }

                                                OrderHeader.DeleteOrderHeader((long)orderline.OrderHeaderID);
                                            }

                                        }
                                        else
                                        {
                                            // No Data in WMS
                                            DataRow drChgLoc = dtChgLoc.NewRow();
                                            drChgLoc["SAPSONo"] = ((HiddenField)gvwrow.FindControl("hdnShipNo")).Value.ToString();
                                            drChgLoc["SAPSOMaterialNo"] = "";
                                            drChgLoc["MaterialCode"] = Convert.ToInt64(((HiddenField)gvwrow.FindControl("hdnProductid")).Value);
                                            drChgLoc["StorageLoc"] = WarehouseSuppliment.GetSAPLocation(twarehouse.WarehouseSupplID);
                                            drChgLoc["ShipNo"] = shipno.ToString();
                                            dtChgLoc.Rows.Add(drChgLoc);

                                        }
                                        #endregion

                                    }
                                }
                            }
                        }
                    }

                    dsChgLoc.Tables.Add(dtChgLoc);
                    DataSet QNDS = new DataSet();
                    SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();

                    if (dsChgLoc.Tables[0].Rows.Count > 0)
                    {
                        QNDS = wsSoms.wsProcessChgSLoc(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsChgLoc, Convert.ToInt64(Globals.LoggedinUserID()));
                        base.errorlogofSOMS(QNDS);
                        PopupMsg("Transfer shipment completed.");
                    }

                    //if (ViewState["LastSearchBy"] != null)
                    //{
                    //    isClientSearch = false;
                    //    if (ViewState["LastSearchBy"].ToString() == "Mixed")
                    //    {
                    //        lastSearch = "Mixed";
                    //        GetDataFromWebservice(false);
                    //    }
                    //    else if (ViewState["LastSearchBy"].ToString() == "SearchByShip")
                    //    {
                    //        lastSearch = "SearchByShip";
                    //        isSearchByShip = true;
                    //        GetDataFromWebservice(true);
                    //    }
                    //    else if (ViewState["LastSearchBy"].ToString() == "SearchByProd")
                    //    {
                    //        lastSearch = "SearchByProd";
                    //        isSearchByShip = false;
                    //        GetDataFromWebservice(true);
                    //    }
                    //    else if (ViewState["LastSearchBy"].ToString() == "SearchByReship")
                    //    {
                    //        lastSearch = "SearchByReship";
                    //        GetDataFromWebservice(false);
                    //    }
                    //    else
                    //    {                            
                    //        lastSearch = "SearchByWMSSO";
                    //        GetDataFromWebservice(false);
                    //    }
                    //}                                       


                }

            }



        }


        //string orderno = "";
        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (lastSearch == "SearchByWMSSO")
                    e.Row.Cells[12].Text = "To Warehouse";
                else
                    e.Row.Cells[12].Text = "IRID";
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int CurrentQty = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "SubProductSupplimentID")), this.CurrentWarehouseID, false);
                //if (CurrentQty == 0)
                //{
                //    ((CheckBox)e.Row.FindControl("chkCheck")).Visible = false;
                //}
                e.Row.Cells[11].Text = CurrentQty.ToString();

                OrderLine orderline = e.Row.DataItem as OrderLine;

                string AddressDescription = null;
                if (orderline.OrderHeaderByOrderHeaderID != null)
                {
                    AddressDescription = orderline.OrderHeaderByOrderHeaderID.Address;
                    if (lastSearch == "SearchByWMSSO")
                    {
                        if (orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID != null)
                        {
                            e.Row.Cells[12].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;
                            AddressDescription = null;
                            e.Row.Cells[15].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.Address;
                        }
                        else
                            e.Row.Cells[12].Text = orderline.OrderHeaderByOrderHeaderID.CustomerReference;
                    }
                    else
                        e.Row.Cells[12].Text = orderline.OrderHeaderByOrderHeaderID.CustomerReference;

                    e.Row.Cells[13].Text = orderline.OrderHeaderByOrderHeaderID.OrderYear.ToString();
                    e.Row.Cells[14].Text = orderline.OrderHeaderByOrderHeaderID.OrderWeek.ToString();
                    e.Row.Cells[10].Text = ((TimeSpan)(Globals.GetDate().Date - ((DateTime)orderline.OrderHeaderByOrderHeaderID.OrderDate).Date)).Days.ToString();

                    ((HiddenField)e.Row.FindControl("hdnOrderType")).Value = orderline.OrderHeaderByOrderHeaderID.SubOrderType.ToString();

                }
                else
                {
                    AddressDescription = orderline.Description;
                    e.Row.Cells[12].Text = orderline.LMID1;
                    e.Row.Cells[13].Text = orderline.BatchNo;
                    e.Row.Cells[14].Text = orderline.LineInfo;
                    ((HiddenField)e.Row.FindControl("hdnOrderType")).Value = ((int)SubOrderType.SO).ToString();
                }

                if (!String.IsNullOrEmpty(AddressDescription))
                {
                    string[] stringSeparators = new string[] { "&lt;br&gt;" };
                    string[] address = AddressDescription.Split(stringSeparators, StringSplitOptions.None);

                    if (address.Length == 7)
                    {
                        e.Row.Cells[15].Text = address.GetValue(1).ToString().Replace("Address1: ", "");
                        e.Row.Cells[16].Text = address.GetValue(2).ToString().Replace("Address2: ", "");
                        e.Row.Cells[17].Text = address.GetValue(3).ToString().Replace("City: ", "");
                        e.Row.Cells[18].Text = address.GetValue(4).ToString().Replace("ZipCode: ", "");
                        e.Row.Cells[19].Text = address.GetValue(5).ToString().Replace("State: ", "");
                        e.Row.Cells[20].Text = address.GetValue(6).ToString().Replace("Country: ", "");
                    }
                }


            }
        }

        string lastSearch = "";
        protected void btnGo_Click(object sender, EventArgs e)
        {
            if (ddlProductCode.SelectedValue == "" && ddlProductSupplimentProductSupplimentIDList.SelectedValue == "" &&
                txtIRID.Text.Trim() == "" && txtShipNo.Text.Trim() == "" && ddlValidCountryCountryCodeList.SelectedValue == "" &&
                txtYearFrom.Text.Trim() == "" && txtYearTo.Text.Trim() == "" &&
                txtWeekFrom.Text.Trim() == "" && txtToWeek.Text.Trim() == "" && txtOrderNo.Text.Trim() == "")
            {
                PopupMsg("Please input valid parameters!");
                return;
            }
            isClientSearch = true;
            lastSearch = "Mixed";
            GetDataFromWebservice(false);
        }


        bool isSearchByShip = true;
        protected void btnBultSearch_Click(object sender, EventArgs e)
        {
            isClientSearch = true;

            if (((Button)sender).ID == "btnSearchByShip")
            {
                lastSearch = "SearchByShip";
                isSearchByShip = true;
            }
            else
            {
                lastSearch = "SearchByProd";
                isSearchByShip = false;
            }
            GetDataFromWebservice(true);
        }

        private void GetDataFromWebservice(bool isBulkSearch)
        {
            var user = BLL.WMS.User.GetUserByID(Globals.LoggedinUserID().Value);
            var whsupp = WarehouseSuppliment.GetWarehouseSupplimentByID(CurrentWarehouseID);
            var exceptionList = System.Configuration.ConfigurationManager.AppSettings["BlockWHAccess"];
            var exceptionWHIDs = exceptionList.Split(';');

            if (user.SuperUser.HasValue && user.SuperUser.Value == 0)
            {
                if (exceptionWHIDs.Contains(whsupp.WarehouseID.Value.ToString()))
                {
                    gvwOrderLine.DataSource = null;
                    gvwOrderLine.DataBind();
                    return;
                }
            }

            if (string.IsNullOrEmpty(ddlWarehouseList.SelectedValue))
            {
                PopupMsg("Current warehouse is not selected!");
                ddlWarehouseList.Focus();
                return;
            }

            ViewState["LastSearchBy"] = lastSearch;

            bool call2Ws = true;

            if (lastSearch.Equals("SearchByWMSSO"))
                call2Ws = false;

            if (lastSearch.Equals("SearchByReship"))
                call2Ws = false;

            if (call2Ws)
            {
                DataSet ds = null;
                string ErrorMsg = "";

                #region Normal search

                int YearFrom = 0;
                if (txtYearFrom.Text != "")
                    YearFrom = Convert.ToInt32(txtYearFrom.Text);

                int YearTo = 0;
                if (txtYearTo.Text != "")
                    YearTo = Convert.ToInt32(txtYearTo.Text);
                int WeekFrom = 0;
                if (txtWeekFrom.Text != "")
                    WeekFrom = Convert.ToInt32(txtWeekFrom.Text);
                int weekTo = 0;
                if (txtToWeek.Text != "")
                    weekTo = Convert.ToInt32(txtToWeek.Text);

                decimal shipno = 0;
                if (txtShipNo.Text != "")
                {
                    shipno = Convert.ToDecimal(txtShipNo.Text);
                }

                string productcode = "";
                if (ddlProductCode.SelectedValue != "")
                {
                    productcode = ddlProductCode.SelectedItem.Text;
                }

                string Status = ddlStatus.SelectedItem.Text; //"Normal Outstanding";

                //if (ddlPOType.SelectedValue == "1")
                //    Status = "Normal Outstanding";
                //else if (ddlPOType.SelectedValue == "2")
                //    Status = "Return Outstanding";
                //else
                //    Status = OrderStatus.Pending.ToString();


                #endregion

                #region Bulk Search

                DataSet inputds = new DataSet();
                DataTable dt = new DataTable();
                dt.Columns.Add("SearchValue");
                int SearchType = 1;
                StringBuilder Searchlist = new StringBuilder();

                if (isSearchByShip)
                {
                    SearchType = 1;
                    foreach (ListItem lt in lstSearchValues.Items)
                    {
                        DataRow dr = dt.NewRow();
                        dr[0] = lt.Value;
                        dt.Rows.Add(dr);
                        Searchlist.Append(lt.Value + ",");
                    }
                }
                else
                {
                    SearchType = 2;
                    foreach (ListItem lt in lstProducts.Items)
                    {
                        DataRow dr = dt.NewRow();
                        dr[0] = lt.Text;
                        dt.Rows.Add(dr);
                        Searchlist.Append(lt.Value + ",");
                    }
                }

                inputds.Tables.Add(dt);

                if (isBulkSearch)
                {
                    if (dt.Rows.Count == 0)
                    {
                        if (SearchType == 1)
                            lblMsg.Text = "Please add list of ShipNos to search list before you search.";
                        else
                            lblMsg.Text = "Please add list of Products  to search list  before you search.";

                        return;
                    }
                }

                #endregion

                OrderLine.ListOrderLine orderlineDS = new OrderLine.ListOrderLine();

                // If User Click on search Button
                if (isClientSearch)
                {

                    //WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                    WarehouseSuppliment cwarehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt64(ddlWarehouseList.SelectedValue));
                    if (!cwarehouse.WarehouseID.HasValue)
                    {
                        WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", string.Format("warehouse {0} contains no value @warehouseid",
                            cwarehouse.WarehouseSupplID), Globals.LoggedinUserID(), string.Empty);
                        return;
                    }

                    //WMSWebService wmsservice = new WMSWebService();

                    if (!isBulkSearch)
                        ds = WMSWebService.wsGetShipmentInfo(ConfigurationManager.AppSettings["ISMPass"].ToString(), productcode, ddlValidCountryCountryCodeList.SelectedValue,
                            YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, Status, cwarehouse.WarehouseID.Value, txtOrderNo.Text);
                        //ds = wmsservice.wsGetShipmentInfo(ConfigurationManager.AppSettings["ISMPass"].ToString(), productcode, ddlValidCountryCountryCodeList.SelectedValue,
                        //    YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, Status, cwarehouse.WarehouseID.Value, txtOrderNo.Text);
                    else
                        ds = WMSWebService.wsGetShipmentInfo_bulk(ConfigurationManager.AppSettings["ISMPass"].ToString(), SearchType, inputds, Status,
                            cwarehouse.WarehouseID.Value);
                        //ds = wmsservice.wsGetShipmentInfo_bulk(ConfigurationManager.AppSettings["ISMPass"].ToString(), SearchType, inputds, Status,
                        //   cwarehouse.WarehouseID.Value);

                    panelWSResult.Visible = false;


                    try
                    {
                        // new code goes here                
                        if (ds.Tables.Count > 0)
                        {

                            if (ds.Tables[0].Columns.Count > 1)
                            {
                                bool isSuccess = true;
                                /////using (TransactionScope scope = new TransactionScope())
                                /////{
                                TransManager.BeginTransaction();
                                int orderIndex = 1;
                                ds.Tables[0].DefaultView.Sort = "OrderNum";
                                DataView dv = ds.Tables[0].DefaultView;
                                foreach (DataRowView dr in dv) // foreach (DataRow dr in ds.Tables[0].Rows)
                                {
                                    ProductSuppliment productMain = null;
                                    ProductSuppliment productSub = null;

                                    if (dr["ComboProdCode"] != DBNull.Value)
                                    {
                                        if (!String.IsNullOrEmpty(dr["ComboProdCode"].ToString()))
                                        {
                                            productMain = ProductSuppliment.GetProductSupplimentByCode(dr["ComboProdCode"].ToString());
                                        }
                                    }

                                    productSub = ProductSuppliment.GetProductSupplimentByCode(dr["ProdCode"].ToString());

                                    if (productSub != null)
                                    {
                                        if (!productSub.StorageUOM.HasValue)
                                        {
                                            ErrorMsg = "Please set UOM for the Product : " + productSub.ProductName + "(" + productSub.ProductID + ").<br>** You can not receive SOs until you setup UOM for the products, which involved in SO.<br>You can view the result received from the ISM service at the bottom of this page.<br><br> Below SOs are displayed from Warehouse Management System.";
                                            isSuccess = false;
                                            gvwISMResult.DataSource = ds;
                                            gvwISMResult.DataBind();
                                            panelWSResult.Visible = true;
                                            break;
                                        }
                                        else
                                        {
                                            int Qty = 1;

                                            if (dr["Quantity"] != DBNull.Value)
                                                Qty = Convert.ToInt32(dr["Quantity"]);

                                            string countryCode = null;
                                            if (dr["Country"] != DBNull.Value)
                                                if (dr["Country"] != null)
                                                    countryCode = QI.BLL.Inventory.ValidCountry.GetCountryCode(dr["Country"].ToString());
                                            string IRID = null;
                                            if (dr["IRID"] != DBNull.Value)
                                                IRID = dr["IRID"].ToString();

                                            StringBuilder address = new StringBuilder();
                                            if (dr["IRName"] != DBNull.Value)
                                                address.Append(dr["IRName"].ToString());

                                            if (dr["IRID"] != DBNull.Value)
                                                address.Append("(" + dr["IRID"].ToString() + ")");

                                            if (dr["Addr1"] != DBNull.Value)
                                                address.Append("<br> Address1: " + dr["Addr1"].ToString());

                                            if (dr["Addr2"] != DBNull.Value)
                                                address.Append("<br> Address2: " + dr["Addr2"].ToString());

                                            if (dr["City"] != DBNull.Value)
                                                address.Append("<br> City: " + dr["City"].ToString());

                                            if (dr["ZipCode"] != DBNull.Value)
                                                address.Append("<br> ZipCode: " + dr["ZipCode"].ToString());

                                            if (dr["State"] != DBNull.Value)
                                                address.Append("<br> State: " + dr["State"].ToString());

                                            if (dr["Country"] != DBNull.Value)
                                                address.Append("<br> Country: " + dr["Country"].ToString());

                                            // bool ret = false;
                                            bool ret = true;
                                            if (productMain != null)
                                            {
                                                //   ret = OrderLine.InsertQNDBSO2WMS(dr["OrderNum"].ToString(), Globals.GetDate(), productMain.ProductSupplimentID, productSub.ProductSupplimentID, 1, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, OrderlineStatus.Pending.ToString(), Convert.ToDecimal(dr["ShipNo"]), this.CurrentWarehouseID, Convert.ToInt16(dr["Year"]), Convert.ToInt16(dr["Week"]), Convert.ToInt32(SubOrderType.SO), countryCode, IRID, HttpUtility.HtmlEncode(address.ToString()));
                                                OrderLine orderline = new OrderLine(orderIndex, 1, productMain.ProductSupplimentID, productSub.ProductSupplimentID, 1, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, Convert.ToInt16(dr["Year"]).ToString(), Convert.ToInt16(dr["Week"]).ToString(), OrderlineStatus.Pending.ToString(), null, null, null, dr["OrderNum"].ToString(), Convert.ToDecimal(dr["ShipNo"]), 0, null, HttpUtility.HtmlEncode(address.ToString()), countryCode, IRID, null, null, null, null, null, null, null);
                                                orderline.ProductSupplimentByProductSupplimentID = productMain;
                                                orderline.ProductSupplimentBySubProductSupplimentID = productSub;
                                                orderlineDS.Add(orderline);
                                                orderIndex = +1;
                                            }
                                            else
                                            {
                                                // ret = OrderLine.InsertQNDBSO2WMS(dr["OrderNum"].ToString(), Globals.GetDate(), null, productSub.ProductSupplimentID, null, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, OrderlineStatus.Pending.ToString(), Convert.ToDecimal(dr["ShipNo"]), this.CurrentWarehouseID, Convert.ToInt16(dr["Year"]), Convert.ToInt16(dr["Week"]), Convert.ToInt32(SubOrderType.SO), countryCode, IRID, HttpUtility.HtmlEncode(address.ToString()));
                                                OrderLine orderline = new OrderLine(orderIndex, 1, null, productSub.ProductSupplimentID, null, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, Convert.ToInt16(dr["Year"]).ToString(), Convert.ToInt16(dr["Week"]).ToString(), OrderlineStatus.Pending.ToString(), null, null, null, dr["OrderNum"].ToString(), Convert.ToDecimal(dr["ShipNo"]), 0, null, HttpUtility.HtmlEncode(address.ToString()), countryCode, IRID, null, null, null, null, null, null, null);
                                                orderline.ProductSupplimentBySubProductSupplimentID = productSub;
                                                orderlineDS.Add(orderline);
                                                orderIndex = +1;
                                            }

                                            if (!ret)
                                                if (isSuccess)
                                                    isSuccess = false;
                                        }
                                    }
                                }
                                /////if (isSuccess)
                                /////    scope.Complete();
                                /////}

                                if (isSuccess)
                                    TransManager.CommitTransaction();
                                else
                                    TransManager.RoleBackTransaction();
                            }
                            else
                            {
                                ErrorMsg = "Webservice :" + ds.Tables[0].Rows[0][0].ToString();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        if (ErrorMsg == "")
                            ErrorMsg = ex.Message;
                        TransManager.RoleBackTransaction();
                    }

                }

                // Get Data from WMS
                SubOrderType subOrderType = SubOrderType.SO;
                if (ddlPOType.SelectedValue == "1")
                    subOrderType = SubOrderType.SO;
                else if (ddlPOType.SelectedValue == "2")
                    subOrderType = SubOrderType.ReShipment;

                OrderLine.ListOrderLine localOrders = new OrderLine.ListOrderLine();
                if (isBulkSearch)
                {
                    //gvwOrderLine.DataSource = OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Pending, this.CurrentWarehouseID);
                    // gvwOrderLine.DataBind();
                    localOrders = OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, Convert.ToInt64(ddlWarehouseList.SelectedValue));
                    if (Status != "Normal Outstanding")
                        orderlineDS.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.OnHold, Convert.ToInt64(ddlWarehouseList.SelectedValue)));

                }
                else
                {
                    Int64? ProductID = null;
                    if (ddlProductCode.SelectedValue != "")
                        ProductID = Convert.ToInt64(ddlProductCode.SelectedValue);

                    //gvwOrderLine.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID);
                    // gvwOrderLine.DataBind();
                    localOrders = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, Convert.ToInt64(ddlWarehouseList.SelectedValue));
                    if (Status != "Normal Outstanding")
                        orderlineDS.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.OnHold, Convert.ToInt64(ddlWarehouseList.SelectedValue)));

                }

                foreach (OrderLine orderline in localOrders)
                {
                    for (int k = 0; k < orderlineDS.Count; k++)
                    {
                        if (orderline.ShipNo == orderlineDS[k].ShipNo)
                        {
                            orderlineDS.RemoveAt(k);
                            k = orderlineDS.Count;
                        }
                    }
                }

                // Session["WSSoList"] = orderlineDS;
                gvwOrderLine.DataSource = orderlineDS;
                gvwOrderLine.DataBind();

                panelButton.Visible = gvwOrderLine.Rows.Count != 0;

                lblMsg.Text = ErrorMsg;
            }
            else
            {
                Int64? productid = null;
                if (lastSearch != "SearchByReship")
                    gvwOrderLine.DataSource = OrderLine.GetSOList(productid, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Pending, Convert.ToInt64(ddlWarehouseList.SelectedValue));
                else
                    gvwOrderLine.DataSource = OrderLine.GetSOList(productid, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Pending, Convert.ToInt64(ddlWarehouseList.SelectedValue));

                gvwOrderLine.DataBind();
                panelButton.Visible = gvwOrderLine.Rows.Count != 0;

            }

            if (gvwOrderLine.Rows.Count > 0 && gvwOrderLine.Columns.Count > 1 && lastSearch.Equals("SearchByWMSSO"))
                gvwOrderLine.Columns[1].Visible = true;
            else
                gvwOrderLine.Columns[1].Visible = false;

        }

        protected void btnAddSearch_Click(object sender, EventArgs e)
        {
            if (((Button)sender).ID == "btnAddSearchByShip")
            {
                if (txtSearchValue.Text != "")
                {
                    if (lstSearchValues.Items.FindByText(txtSearchValue.Text) == null)
                        lstSearchValues.Items.Add(new ListItem(txtSearchValue.Text));
                }

                if (lstSearchValues.Items.Count > 0)
                {
                    lstSearchValues.Visible = true;
                    btnRemoveSearchByShip.Visible = true;
                    btnSearchByShip.Visible = true;
                }
            }
            else
            {
                if (ddlProductCode1.SelectedValue != "")
                {
                    if (lstProducts.Items.FindByText(ddlProductCode1.SelectedItem.Text) == null)
                        lstProducts.Items.Add(new ListItem(ddlProductCode1.SelectedItem.Text, ddlProductName1.SelectedValue));
                }

                if (lstProducts.Items.Count > 0)
                {
                    lstProducts.Visible = true;
                    btnRemoveSearchByProd.Visible = true;
                    btnSearchByProd.Visible = true;
                }
            }

        }

        protected void btnSearchTransfer_Click(object sender, EventArgs e)
        {
            if (ddlPOType.SelectedValue == "3")
                lastSearch = "SearchByWMSSO";
            else if (ddlPOType.SelectedValue == "2")
                lastSearch = "SearchByReship";
            GetDataFromWebservice(false);
        }

        protected void btnBultSearchRomove_Click(object sender, EventArgs e)
        {
            if (lstSearchValues.Items.Count > 0)
            {
                if (lstSearchValues.SelectedIndex > -1)
                    lstSearchValues.Items.RemoveAt(lstSearchValues.SelectedIndex);
            }

            if (lstSearchValues.Items.Count == 0)
            {
                lstSearchValues.Visible = false;
                btnRemoveSearchByShip.Visible = false;
                btnSearchByShip.Visible = false;
            }


            if (lstProducts.Items.Count > 0)
            {
                if (lstProducts.SelectedIndex > -1)
                    lstProducts.Items.RemoveAt(lstProducts.SelectedIndex);
            }

            if (lstProducts.Items.Count == 0)
            {
                lstProducts.Visible = false;
                btnRemoveSearchByProd.Visible = false;
                btnSearchByProd.Visible = false;
            }
        }


        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderLine.Rows.Count > 0)
            {
                GridViewExportUtil.Export1("Sales Orders", gvwOrderLine);
                // Table tbl =  GridViewExportUtil.Export2Table(gvwOrderLine);
            }
        }

        protected void lnkDownload_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=Shipment.doc");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/Shipment.doc"));
            Response.End();
        }

        public string ViewShip(string OrderlineID)
        {
            string retstring = "";

            retstring = String.Format(@"GetQCForm(""{0}"");", OrderlineID.ToString());

            return retstring;
        }

        protected void btnGetQCform_Click(object sender, EventArgs e)
        {
            if (hdnOrderid.Value != "")
            {
                if (Globals.IsNumeric(hdnOrderid.Value))
                {
                    GetQCForm(Convert.ToInt64(hdnOrderid.Value));
                }
            }
        }

        private void GetQCForm(Int64 Orderlineid)
        {
            Context.Server.Execute(Context.Request.ApplicationPath + "/Outgoing/WordTemplate.aspx?vikatakavi=" + Orderlineid.ToString(), true);
        }

        protected void gvwOrderLine_SelectedIndexChanged(object sender, EventArgs e)
        {
            Int64 OrderLineID = Convert.ToInt64(gvwOrderLine.SelectedValue);
            if (OrderLineID != 0)
            {
                OrderLine orderline = OrderLine.GetOrderLineByID(OrderLineID);
                if (orderline != null)
                {
                    OrderHeader.DeleteOrderHeader((long)orderline.OrderHeaderID);
                    //OrderHeader.UpdateOrderHeader(OrderHeaderID, (Byte)OrderStatus.Cancelled, Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                    lastSearch = "SearchByWMSSO";
                    GetDataFromWebservice(false);
                    this.PopupMsg("WMS-SO deleted successfully.");
                }

            }
        }



        private string WsError(string errcode)
        {
            string errmsg = "Successful";

            if (errcode == "100")
                errmsg = "Invalid password";
            else if (errcode == "101")
                errmsg = "Invalid Userid";
            else if (errcode == "102")
                errmsg = "No record found ";
            else if (errcode == "103")
                errmsg = "Different warehouse";
            else if (errcode == "104")
                errmsg = "Invalid ShipOutDetail (empty or >100)";
            else if (errcode == "105")
                errmsg = "Duplicate ShipNo";
            else if (errcode == "106")
                errmsg = "Invalid warehouse";
            else if (errcode == "110")
                errmsg = "Webservice Error";
            else if (errcode == "111")
                errmsg = "Successful";

            return errmsg;

        }

        private int GetWHIDByUserId(object userID)
        {
            object whId = QI.BLL.WMS.User.GetUserByID((Int32)userID).ChangeWHID;
            return (Int32)whId;
        }
    }
}