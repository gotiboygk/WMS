//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Tuesday September 28, 2009  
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
using System.Linq;
using System.Data.Linq;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Transactions;
using QI.BLL.WMS;
using QI;
using System.Collections.Generic;

namespace QI.UI.Admin
{

    public partial class RepOffice_RepOfficeSearch : AdminBasePage
    {
        private static int MAXROWS = int.MaxValue / 2;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
                panelButtons.Visible = false;
            base.Page_Load(sender, e);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            //QI.WS.WMSWebService ws = new QI.WS.WMSWebService();
            WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
            //DataSet dsResult = ws.wsStockistPickUp_info(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToInt32(warehouse.WarehouseID), ConfigurationManager.AppSettings["wmsWsuser"].ToString(), txtIRID.Text);
            DataSet dsResult = WMSWebService.wsStockistPickUp_info(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), txtIRID.Text);
            //DataSet dsResult = ws.wsStockistPickUp_info(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), txtIRID.Text);

            if (dsResult.Tables.Count > 0)
            {
                dsResult.Tables[0].DefaultView.Sort = "ordernum";
                gvwOrderHeader.DataSource = dsResult.Tables[0].DefaultView;
            }
            gvwOrderHeader.DataBind();
            panelButtons.Visible = gvwOrderHeader.Rows.Count > 0;

        }

        #region Grid events

        protected void gvwOrderHeader_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderHeader_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderHeader_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        #endregion

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            bool isSelected = false;
            bool isFailure = false;

            Hashtable ht = new Hashtable();

            Hashtable htPQty = new Hashtable();

            string IRID = "";
            string ErrMsg = "";

            var dtoList = new List<SOMSWebService.SOListDisplayDTO>();

            foreach (GridViewRow row in gvwOrderHeader.Rows)
            {
                var lblShipNo = row.FindControl("lblShipNo") as Label;

                if (lblShipNo != null)
                {
                    var soDTO = new SOMSWebService.SOListDisplayDTO();
                    soDTO.ShipNo = lblShipNo.Text;
                    soDTO.RowIndex = row.RowIndex;
                    dtoList.Add(soDTO);
                }

                if (((CheckBox)row.FindControl("chkCheck")).Checked && ((CheckBox)row.FindControl("chkCheck")).Enabled)
                {
                    isSelected = true;

                    if (string.IsNullOrEmpty(IRID))
                    {
                        IRID = ((Label)row.FindControl("lblIRID")).Text;
                    }

                    ProductSuppliment product = ProductSuppliment.GetProductSupplimentByCode(((Label)row.FindControl("lblProdCode")).Text);
                    if (product != null)
                    {
                        if (htPQty.ContainsKey(product.ProductSupplimentID))
                            htPQty[product.ProductSupplimentID] = Convert.ToInt32(htPQty[product.ProductSupplimentID]) + 1;
                        else
                            htPQty.Add(product.ProductSupplimentID, 1);
                    }
                }
            }

            var somsws = new SOMSWebService.SOMSService();
            var solist = somsws.wsCheckAllowGIDeliveryOrder(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dtoList.ToArray());

            if (solist.Where(t => t.IsError).Count() > 0)
            {
                foreach (var item in solist.Where(t => t.IsError))
                {
                    var row = gvwOrderHeader.Rows[item.RowIndex];
                    var chkCheck = row.FindControl("chkCheck") as CheckBox;

                    if (chkCheck != null)
                    {
                        chkCheck.Checked = false;
                        chkCheck.Enabled = false;
                        chkCheck.Visible = false;
                    }

                    row.ForeColor = System.Drawing.Color.Red;
                    row.ToolTip = item.ToolTip;
                }

                return;
            }

            foreach (DictionaryEntry item in htPQty)
            {
                int AvailQty = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(item.Key), this.CurrentWarehouseID, false, true);

                if (AvailQty >= Convert.ToInt32(htPQty[item.Key]))
                {

                }
                else
                {
                    ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(item.Key));
                    PopupMsg("Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " , Required : " + Convert.ToInt32(htPQty[item.Key]).ToString());
                    return;
                }

            }

            if (isSelected)
            {

                try
                {
                    DataSet dsGI = new DataSet();
                    DataTable dtGI = new DataTable();
                    dtGI.Columns.Add("SONo", typeof(string));
                    dtGI.Columns.Add("OrderLineID", typeof(Int64));
                    dtGI.Columns.Add("SONoMaterialNo", typeof(string));
                    dtGI.Columns.Add("MaterialCode", typeof(Int64));
                    dtGI.Columns.Add("Quantity", typeof(Int64));
                    dtGI.Columns.Add("StorageLoc", typeof(string));
                    dtGI.Columns.Add("SOMSShipmentNo", typeof(string));
                    dtGI.Columns.Add("AWBNo", typeof(string));
                    dtGI.Columns.Add("UnitOfMesurement", typeof(string));

                    DataSet dsGIComplete = new DataSet();
                    DataTable dtGIComplete = new DataTable();
                    dtGIComplete.Columns.Add("OrderLineID", typeof(Int64));
                    dtGIComplete.Columns.Add("AWBNo", typeof(string));
                    dtGIComplete.Columns.Add("Remarks", typeof(string));


                    //QI.WS.WMSWebService ws = new QI.WS.WMSWebService();
                    WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

                    foreach (GridViewRow row in gvwOrderHeader.Rows)
                    {
                        if (((CheckBox)row.FindControl("chkCheck")).Checked && ((CheckBox)row.FindControl("chkCheck")).Enabled)
                        {
                            DataSet ds = new DataSet();
                            DataTable dt = new DataTable();
                            dt.Columns.Add("ShipNo");
                            dt.Columns.Add("Remarks");
                            DataRow dr = dt.NewRow();
                            dr[0] = gvwOrderHeader.DataKeys[row.RowIndex].Values[0];
                            dr[1] = string.Empty;
                            dt.Rows.Add(dr);
                            ds.Tables.Add(dt);

                            decimal ShipNo = decimal.Parse(gvwOrderHeader.DataKeys[row.RowIndex].Values[0].ToString());
                            ProductSuppliment product = ProductSuppliment.GetProductSupplimentByCode(((Label)row.FindControl("lblProdCode")).Text);

                            OrderLine ShipOrder = OrderLine.GetOrderLineByShipNo(ShipNo, product.ProductSupplimentID, 0, null, this.CurrentWarehouseID, "IgnoreCancel");

                            //OrderLine ShipOrder = OrderLine.GetOrderLineByShipNo(ShipNo, product.ProductSupplimentID, Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID, "IgnoreCancel");
                            //OrderLine ShipOrderRepOffice = OrderLine.GetOrderLineByShipNo(ShipNo, product.ProductSupplimentID, Convert.ToInt32(OrderType.RepOfficeOutgoing), null, this.CurrentWarehouseID, "IgnoreCancel");
                            //OrderLine ShipOrderSAPSO = OrderLine.GetOrderLineByShipNo(ShipNo, product.ProductSupplimentID, Convert.ToInt32(OrderType.SAPSO), null, this.CurrentWarehouseID, "IgnoreCancel");

                            //if (ShipOrder == null && ShipOrderRepOffice == null && ShipOrderSAPSO == null)
                            if (ShipOrder != null && ShipOrder.Status != OrderlineStatus.Pending.ToString())
                            {
                                isFailure = true;
                                row.ToolTip = "This shipment has been picked in outgoing or repoffice module!";
                                row.ForeColor = System.Drawing.Color.Red;
                                ((CheckBox)row.FindControl("chkCheck")).Enabled = false;
                            }

                            //DataSet dsResult = ws.wsStockistPicUp_Update(ConfigurationManager.AppSettings["ISMPass"].ToString(), ConfigurationManager.AppSettings["wmsWsuser"].ToString(), txtLineInfo.Text, ds, Convert.ToInt32(ddlStatus.SelectedValue), warehouse.WarehouseID.Value); //Globals.LoggedinUserName()
                            DataSet dsResult = WMSWebService.wsStockistPicUp_Update(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName(), txtLineInfo.Text, ds, Convert.ToInt32(ddlStatus.SelectedValue), warehouse.WarehouseID.Value);
                            //DataSet dsResult = ws.wsStockistPicUp_Update(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName(), txtLineInfo.Text, ds, Convert.ToInt32(ddlStatus.SelectedValue), warehouse.WarehouseID.Value);

                            //int cnt = 0;
                            if (dsResult.Tables.Count > 0)
                            {
                                if (dsResult.Tables[0].Columns.Count == 2)
                                {
                                    if (dsResult.Tables[0].Rows.Count > 0)
                                    {
                                        Inventory.ListInventory inventoryList = new Inventory.ListInventory();
                                        WarehouseSuppliment.ListWarehouseSuppliment repwarehouse = new WarehouseSuppliment.ListWarehouseSuppliment();
                                        foreach (DataRow row1 in dsResult.Tables[0].Rows)
                                        {

                                            if (row1[1].ToString() == "111")
                                            {
                                                int warehouseid = Convert.ToInt32(gvwOrderHeader.DataKeys[row.RowIndex].Values[1]);

                                                int iswarehouseexistlocally = -1;
                                                foreach (WarehouseSuppliment wrhouse in repwarehouse)
                                                {
                                                    if (wrhouse.WarehouseID.Value == warehouseid)
                                                        iswarehouseexistlocally = repwarehouse.IndexOf(wrhouse);
                                                }

                                                if (iswarehouseexistlocally == -1)
                                                {
                                                    repwarehouse.AddRange(WarehouseSuppliment.GetWarehouseSupplimentsWarehouseID(warehouseid));
                                                    iswarehouseexistlocally = repwarehouse.Count - 1;
                                                }

                                                if (product != null)
                                                {
                                                    if (ShipOrder == null)
                                                    {
                                                        OrderLine.InsertQNDBSO2WMS(((Label)row.FindControl("lblOrderNo")).Text, Globals.GetDate(),
                                                            Convert.ToInt64(User.Identity.Name), product.ProductSupplimentID, 1, 1,
                                                            Convert.ToInt32(((Label)row.FindControl("lblItemNo")).Text), product.StorageUOM,
                                                            OrderlineStatus.Delivered.ToString(), Convert.ToDecimal(((Label)row.FindControl("lblShipNo")).Text),
                                                            this.CurrentWarehouseID, Convert.ToInt16(((Label)row.FindControl("lblYear")).Text),
                                                            Convert.ToInt16(((Label)row.FindControl("lblWeek")).Text), Convert.ToInt32(SubOrderType.Stockiest),
                                                            null, IRID, txtLineInfo.Text, null, Convert.ToByte(OrderStatus.Delivered), repwarehouse[iswarehouseexistlocally].WarehouseSupplID.ToString(),
                                                            ddlStatus.SelectedItem.Text, null, null);
                                                        ShipOrder = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(((Label)row.FindControl("lblShipNo")).Text), product.ProductSupplimentID, Convert.ToInt32(OrderType.Stockiest), Convert.ToByte(OrderStatus.Delivered), this.CurrentWarehouseID);
                                                    }
                                                    else
                                                    {
                                                        ShipOrder.Status = OrderlineStatus.Delivered.ToString();
                                                        OrderLine.UpdateOrderLine(ShipOrder);
                                                        OrderHeader.UpdateOrderHeader(ShipOrder.OrderHeaderID.Value, Convert.ToByte(OrderStatus.Delivered), Globals.LoggedinUserID().Value, DateTime.Now);
                                                    }
                                                }

                                                int AvailQty = Inventory.GetCurrentAvailableProductStock(product.ProductSupplimentID, this.CurrentWarehouseID, false, true);
                                                if (AvailQty >= 1)
                                                {
                                                    int reqQty = 1;
                                                    Inventory.ListInventory inventories = Inventory.GetInventoriesProductSupplimentID(product.ProductSupplimentID, this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
                                                    foreach (Inventory inventory in inventories)
                                                    {
                                                        Inventory tempInv = inventory;
                                                        if (Convert.ToInt32(inventory.Quantity) >= reqQty)
                                                        {
                                                            tempInv.Quantity = Convert.ToInt32(tempInv.Quantity) - reqQty;
                                                            tempInv.UpdatedBy = reqQty;
                                                            //tempInv.ReservedQuantity += reqQty;
                                                            reqQty = 0;
                                                        }
                                                        else if ((Convert.ToInt32(inventory.Quantity) < reqQty) && inventory.Quantity > 0)
                                                        {
                                                            // tempInv.ReservedQuantity += (int)tempInv.Quantity;
                                                            reqQty -= Convert.ToInt32(tempInv.Quantity);
                                                            tempInv.UpdatedBy = tempInv.Quantity;
                                                            tempInv.Quantity = 0;
                                                        }

                                                        inventoryList.Add(tempInv);
                                                        if (reqQty == 0)
                                                            break;
                                                    }
                                                    string sLMID = "";
                                                    // added by raymond chiu on 2010-04-23--------
                                                    foreach (Inventory inv in inventoryList)
                                                    {
                                                        int QtyTaken = Convert.ToInt32(inv.UpdatedBy);
                                                        Inventory.UpdateInventory(inv.LMID, -QtyTaken, 0, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                                                        ProductTransaction.InsertProductTransaction(inv.LMID, -1 * QtyTaken, Globals.GetDate(), inv.LocationID, null,
                                                          Convert.ToInt32(TransactionType.Stock_out), ShipOrder.OrderHeaderID, this.CurrentWarehouseID,
                                                          Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                                                        if (sLMID == "")
                                                            sLMID = inv.LMID.ToString() + "#" + QtyTaken.ToString();
                                                        else
                                                            sLMID += "$" + inv.LMID.ToString() + "#" + QtyTaken.ToString();

                                                        inv.Quantity = QtyTaken;
                                                        inv.UpdatedBy = QtyTaken;
                                                    }
                                                    // added by raymond chiu on 2010-04-23--------
                                                    ShipOrder.Description = sLMID;
                                                    OrderLine.UpdateOrderLine(ShipOrder);

                                                    DataRow dr1 = dtGI.NewRow();
                                                    dr1["SONo"] = ShipOrder.OrderHeaderByOrderHeaderID.OrderNo;
                                                    dr1["OrderLineID"] = ShipOrder.OrderLineID;
                                                    dr1["SONoMaterialNo"] = "";
                                                    dr1["MaterialCode"] = Convert.ToInt64(product.ProductID);
                                                    dr1["Quantity"] = Convert.ToInt64(ShipOrder.SubQuantity);
                                                    dr1["StorageLoc"] = ShipOrder.StorageLoc;
                                                    dr1["SOMSShipmentNo"] = ShipOrder.ShipNo.ToString();
                                                    dr1["AWBNo"] = "";
                                                    dr1["UnitOfMesurement"] = "";

                                                    dtGI.Rows.Add(dr1);


                                                    //---------------------------------------------

                                                    if (ddlStatus.SelectedValue == "50")
                                                    {
                                                        row.ToolTip = "Shipment successfully Shipped to TCO";
                                                        DataRow dr2 = dtGIComplete.NewRow();
                                                        dr2["OrderLineID"] = ShipOrder.OrderLineID;
                                                        dr2["AWBNo"] = this.txtLineInfo.Text.Trim();
                                                        dr2["Remarks"] = "";
                                                        dtGIComplete.Rows.Add(dr2);
                                                    }
                                                    else
                                                    {
                                                        row.ToolTip = "Shipment successfully picked up";
                                                        DataRow dr2 = dtGIComplete.NewRow();
                                                        dr2["OrderLineID"] = ShipOrder.OrderLineID;
                                                        dr2["AWBNo"] = "";
                                                        dr2["Remarks"] = this.txtLineInfo.Text.Trim();
                                                        dtGIComplete.Rows.Add(dr2);
                                                    }

                                                    row.ForeColor = System.Drawing.Color.Green;
                                                    ((CheckBox)row.FindControl("chkCheck")).Enabled = false;

                                                }
                                                else
                                                {

                                                    if (AvailQty >= 0)
                                                        ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " , Required : 1";
                                                    else
                                                        ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " (Stock  is pending in Kitting/Unkitting putaway) , Required : 1";
                                                    isFailure = true;
                                                    row.ToolTip = ErrMsg;
                                                    row.ForeColor = System.Drawing.Color.Red;

                                                    ((CheckBox)row.FindControl("chkCheck")).Enabled = false;
                                                }



                                            }
                                            else
                                            {
                                                isFailure = true;
                                                row.ToolTip = wsError(row1[1].ToString());
                                                row.ForeColor = System.Drawing.Color.Red;
                                                ((CheckBox)row.FindControl("chkCheck")).Enabled = false;

                                            }
                                        }
                                    }
                                }
                            }
                        }

                    }

                    // add SAP Code Here
                    dsGI.Tables.Add(dtGI);
                    dsGIComplete.Tables.Add(dtGIComplete);
                    try
                    {
                        DataSet QNDS1 = new DataSet();
                        SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                        if (dsGI.Tables[0].Rows.Count > 0)
                        {
                            QNDS1 = wsSoms.wsProcessGIPickup(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGI, Convert.ToInt64(Globals.LoggedinUserID()));
                            base.errorlogofSOMS(QNDS1);
                        }
                    }
                    catch (Exception ex)
                    {
                        PopupMsg(ex.Message);
                        base.ExceptionError(ex);
                    }
                }
                catch (Exception ex)
                {
                    PopupMsg(ex.Message);
                    isFailure = true;
                }
                if (isFailure)
                {
                    //if (ht.Keys.Count == cnt)
                    //{
                    //    PopupMsg("Shipments not updated, please check the error details");
                    //}
                    //else
                    //{
                    //    if(cnt==-1)
                    //        PopupMsg("Some of the selected shipments not updated, Webservice error.");
                    //    else
                    PopupMsg("Some of the selected shipments not updated, please check the error details");
                    //}
                }
                else
                {
                    if (ddlStatus.SelectedValue == "50")
                        PopupMsg("Shipment(s) successfully Shipped to TCO.");
                    else
                        PopupMsg("Shipment(s) successfully picked up.");

                    txtLineInfo.Text = "";
                    ddlStatus.SelectedValue = "";
                }

            }
            else
            {
                PopupMsg("Please select item/s to be pickup.");
            }


        }


        private string wsError(string errcode)
        {
            string res = "Successful";

            if (errcode == "100")
                res = "Invalid Password";
            else if (errcode == "101")
                res = "Invalid warehouse";
            else if (errcode == "102")
                res = "Invalid UserID";
            else if (errcode == "103")
                res = "Invalid ShipStatus";
            else if (errcode == "104")
                res = "Duplicate ShipNo";
            else if (errcode == "105")
                res = "No record found";
            else if (errcode == "106")
                res = "Invalid TCType";
            else if (errcode == "107")
                res = "Not Enough Stock";
            else if (errcode == "110")
                res = "Webservice Error";
            else if (errcode == "111")
                res = "Successful";

            return res;

        }
    }
}
