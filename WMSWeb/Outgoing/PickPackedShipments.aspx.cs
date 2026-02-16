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
using System.IO;
using System.Linq;
using System.Web;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Configuration;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using System.Xml.Serialization;

using QI.WS;
using QI.BLL.WMS;

using Excel;
using QI.BLL.Inventory;
using System.Collections;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_PickingPacked : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;
        protected void Page_Load(object sender, EventArgs e)
        {
            //Server.ScriptTimeout = 1000;

            btnConfirm.Visible = this.IsInRole(Modules.SO_Picking, AccessLevel.WriteAccess);
            if (!Page.IsPostBack)
            {
                //Product Binding
                //DataSet products = null;
                //ProductSuppliment.ListProductSuppliment products = ProductSuppliment.GetProductSuppliments();
                var products = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                ddlProductSupplimentProductSupplimentIDList.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();
                ddlProductName1.DataSource = products;
                ddlProductName1.DataBind();
                ddlProductCode1.DataSource = products;
                ddlProductCode1.DataBind();
            }

            //var items = Session["WMS_ProductXML"] as List<ProductXML>;

            //if (items == null)
            //{
            //    using (var sr = new StreamReader(Server.MapPath(ConfigurationManager.AppSettings["XMLFolder"] + @"WMS_ProductSuppliments.xml")))
            //    {
            //        var deserializer = new XmlSerializer(typeof(List<ProductXML>));
            //        items = (List<ProductXML>)deserializer.Deserialize(sr);
            //    }
            //}

            //ddlProductSupplimentProductSupplimentIDList.DataSource = items.OrderBy(t => t.ProductDesc);
            //ddlProductSupplimentProductSupplimentIDList.DataBind();

            //ddlProductCode.DataSource = items.OrderBy(t => t.ProductID);
            //ddlProductCode.DataBind();

            //ddlProductName1.DataSource = items.OrderBy(t => t.ProductDesc);
            //ddlProductName1.DataBind();

            //ddlProductCode1.DataSource = items.OrderBy(t => t.ProductID);
            //ddlProductCode1.DataBind();

            base.Page_Load(sender, e);
        }
        protected void btnRefreshProd_Click(object sender, EventArgs e)
        {
            string selectprodid = "";
            DataSet products = base.GetSelectProduct(((DataSet)Session["dt"]), ddlProductCode, ref selectprodid);

            ddlProductSupplimentProductSupplimentIDList.DataSource = products;
            ddlProductSupplimentProductSupplimentIDList.DataBind();
            ddlProductSupplimentProductSupplimentIDList.SelectedValue = selectprodid;

            ddlProductCode.DataSource = products;
            ddlProductCode.DataBind();
            ddlProductCode.SelectedValue = selectprodid;
            ddlProductName1.DataSource = products;
            ddlProductName1.DataBind();
            ddlProductName1.SelectedValue = selectprodid;
            ddlProductCode1.DataSource = products;
            ddlProductCode1.DataBind();
            ddlProductCode1.SelectedValue = selectprodid;
        }

        private void showAll()
        {
            var orderlines = new OrderLine.ListOrderLine();
            orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null, false));
            orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null, false));
            orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null, false));
            orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null, false));
            orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null, false));
            orderlines.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null, false));

            gvwOrderHeader.DataSource = orderlines;
            gvwOrderHeader.DataBind();
        }
        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            showAll();
        }

        public string ViewShip(string OrderheaderID)
        {
            return String.Format(@"return ViewShip('{0}');", OrderheaderID.ToString());
        }

        public string GetSummary(object orderslines)
        {
            StringBuilder str = new StringBuilder();

            if (orderslines != null)
            {
                OrderLine.ListOrderLine orders = (OrderLine.ListOrderLine)orderslines;
                foreach (OrderLine order in orders)
                {
                    str.Append("&nbsp;&nbsp;" + order.ProductSupplimentBySubProductSupplimentID.ProductName + " (" + order.ProductSupplimentBySubProductSupplimentID.ProductID + ")<br>");

                }
            }
            return str.ToString();
        }

        protected void btnScanner_Click(object sender, EventArgs e)
        {
            //if (txtAirwayBill.Text != "" && txtLMID.Text != "")
            if (txtAirwayBill.Text != "")
            {
                bool isMatched = false;
                //bool isProdMatched = true;

                foreach (GridViewRow row in gvwOrderHeader.Rows)
                {
                    CheckBox chk = (CheckBox)row.FindControl("chkCheck");
                    Label lbl = (Label)row.FindControl("lblAWB");
                    //TextBox txt = (TextBox)row.FindControl("txtProdLMID");
                    lblMsg.Text = "";
                    if (!chk.Checked && lbl.Text.Equals(txtAirwayBill.Text))
                    {
                        isMatched = true;
                        chk.Checked = true;
                        row.ForeColor = System.Drawing.Color.Green;
                        /*
                        Inventory inventory = Inventory.GetInventoryByID(txtLMID.Text);
                        if (inventory != null)
                        {
                            int Qty = Convert.ToInt32(((Label)row.FindControl("lblQty")).Text);
                            Int64 ProductID = Convert.ToInt32(((HiddenField)row.FindControl("hdnProdID")).Value);

                            if (Convert.ToInt64(inventory.ProductSupplimentID) == ProductID)
                            {
                                if ((int)inventory.ReservedQuantity >= Qty)
                                {
                                    chk.Checked = true;
                                    row.ForeColor = System.Drawing.Color.Green;
                                    txt.Text = txtLMID.Text;
                                    row.ToolTip = "Matched";
                                    lblMsg.Text = "  Done.";
                                }
                                else
                                {
                                    row.ForeColor = System.Drawing.Color.Red;
                                    row.ToolTip = "Insufficient Inventory at specified location.";
                                    lblMsg.Text = "Insufficient Inventory at specified location.";
                                }
                            }
                            else
                            {
                                row.ForeColor = System.Drawing.Color.Red;
                                row.ToolTip = "Product Not Matched.";
                                lblMsg.Text = "Product Not Matched."; 

                            }
                        }
                        else
                        {
                            row.ForeColor = System.Drawing.Color.Red;
                            row.ToolTip = "Invalid LMID.";
                            lblMsg.Text = "Invalid LMID.";
                        }
                         break;
                        */

                    }
                    //else
                    //    if(!chk.Checked)
                    //        row.ForeColor = System.Drawing.Color.White;


                }
                if (!isMatched)
                    lblMsg.Text = " Not Matched";
            }
            txtAirwayBill.Text = "";
            //txtLMID.Text = "";

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "refresh_scannerWatcher", "StartWatcher();", true);

        }

        protected void btnConfirm_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            bool is1Checked = false;
            string ErrMsg = "";
            Hashtable ht = new Hashtable();



            Inventory.ListInventory inventoryList = new Inventory.ListInventory();
            OrderLine.ListOrderLine orderlineList = new OrderLine.ListOrderLine();

            //OrderLine.ListOrderLine orderlineDS = null;
            //bool isConcurrent = false;

            if (gvwOrderHeader.Rows.Count == 0)
                return;

            foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
            {
                var chkCheck = gvrow.FindControl("chkCheck") as CheckBox;
                //if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                if (chkCheck == null || !chkCheck.Checked | !chkCheck.Visible)
                    continue;

                if (!is1Checked)
                    is1Checked = true;

                decimal ShipNo = Convert.ToDecimal(((Label)gvrow.FindControl("lblShipNo")).Text);

                int hdnOrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                Int64 SubProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                int SubQuantity = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);

                OrderLine orderline;
                if (hdnOrderType == Convert.ToInt32(SubOrderType.SO))
                {
                    orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value));
                    orderlineList.Add(orderline);
                }
                else
                {
                    orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value));
                    orderlineList.Add(orderline);
                }

                OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(orderline.OrderHeaderID));

                if ((byte)orderheader.Status == (int)OrderStatus.Delivered)
                {
                    isValid = false;
                    string ErrorMsg = "Shipment already delived.";
                    gvrow.ForeColor = System.Drawing.Color.Red;
                    gvrow.ToolTip = "Airway Bill No:" + orderheader.ForwardOrderRef + ": not Confirmed." + ErrorMsg;
                    PopupMsg(gvrow.ToolTip);
                    return;
                }

                //check if description is null or empty in the case. 
                //if null or empty then normal prod; else custom kit prod used
                if (string.IsNullOrEmpty(orderline.LMID))
                {
                    if (ht.ContainsKey(SubProductSupplimentID))
                        ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + Convert.ToInt32(SubQuantity);
                    else
                        ht.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));
                }

                gvrow.ForeColor = System.Drawing.Color.Black;
            }

            if (!is1Checked)
            {
                ErrMsg = "Please select a item to process packing";
                PopupMsg(ErrMsg);
                return;
            }

            #region Process Inventories
            foreach (DictionaryEntry item in ht)
            {
                ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(item.Key));

                if (Session["ManualPick2#" + item.Key.ToString()] == null)
                {
                    int AvailQty = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(item.Key), this.CurrentWarehouseID, false, true);

                    if (AvailQty >= Convert.ToInt32(item.Value))
                    {
                        int reqQty = Convert.ToInt32(item.Value);
                        Inventory.ListInventory inventories = Inventory.GetInventoriesProductSupplimentID(Convert.ToInt64(item.Key), this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);

                        if (inventories.Count == 0)
                        {
                            isValid = false;
                            ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " , Required :" + item.Value.ToString();
                            break;
                        }

                        foreach (Inventory inventory in inventories)
                        {
                            Inventory tempInv = inventory;
                            if (Convert.ToInt32(inventory.Quantity) >= reqQty)
                            {
                                tempInv.Quantity = Convert.ToInt32(tempInv.Quantity) - reqQty;
                                tempInv.UpdatedBy = reqQty;
                                tempInv.ReservedQuantity += reqQty;
                                reqQty = 0;
                            }
                            else if ((Convert.ToInt32(inventory.Quantity) < reqQty) && inventory.Quantity > 0)
                            {
                                tempInv.ReservedQuantity += (int)tempInv.Quantity;
                                reqQty -= Convert.ToInt32(tempInv.Quantity);
                                tempInv.UpdatedBy = tempInv.Quantity;
                                tempInv.Quantity = 0;
                            }

                            inventoryList.Add(tempInv);
                            if (reqQty == 0)
                                break;
                        }

                        if (inventoryList.Count == 0)
                        {
                            isValid = false;
                            ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " , Required :" + item.Value.ToString();
                            break;
                        }
                    }
                    else
                    {
                        isValid = false;

                        if (AvailQty >= 0)
                            ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " , Required :" + item.Value.ToString();
                        else
                            ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + AvailQty.ToString() + " (Stock  is pending in Kitting/Unkitting putaway) , Required :" + item.Value.ToString();
                        break;
                    }
                }
                else
                    inventoryList.AddRange((Inventory.ListInventory)Session["ManualPick2#" + item.Key.ToString()]);
            }

            #endregion

            DataSet dsGI = new DataSet();
            DataTable dtGI = new DataTable();
            dtGI.Columns.Add("SONo", typeof(string));
            dtGI.Columns.Add("OrderLineID", typeof(Int64));
            dtGI.Columns.Add("SONoMaterialNo", typeof(string));
            dtGI.Columns.Add("MaterialCode", typeof(string));
            dtGI.Columns.Add("Quantity", typeof(Int64));
            dtGI.Columns.Add("StorageLoc", typeof(string));
            dtGI.Columns.Add("SOMSShipmentNo", typeof(string));
            dtGI.Columns.Add("AWBNo", typeof(string));
            dtGI.Columns.Add("UnitOfMesurement", typeof(string));

            if (!isValid)
            {
                PopupMsg(ErrMsg);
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
            else if (!is1Checked)
            {
                PopupMsg("Please select Items to be picked.");
            }
            else if (isValid && is1Checked)
            {

                try
                {
                    //get the result from web service to see which inventory is successfully process in ws side
                    var returnInventoryList = WMSServiceProxy.wsPickPackedShipments(Globals.LoggedinUserID().Value, this.CurrentWarehouseID, inventoryList.ToArray(), orderlineList.ToArray());

                    if (returnInventoryList.Count() == 0)
                        PopupMsg("Picked process cannot completed. Please try again");
                    else
                        Session["CurrentPickList"] = returnInventoryList;

                    #region Comment
                    /////using (TransactionScope scope = new TransactionScope())
                    /////{

                    //TransManager.BeginTransaction();
                    //foreach (Inventory inv in inventoryList)
                    //{
                    //    int QtyTaken = Convert.ToInt32(inv.UpdatedBy);

                    //    //Updated on 10/05/2009

                    //    // inv.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                    //    // inv.Updatedate = Globals.GetDate();
                    //    //Inventory.UpdateInventory(inv);

                    //    Inventory.UpdateInventory(inv.LMID, -QtyTaken, QtyTaken, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                    //    ProductTransaction.InsertProductTransaction(inv.LMID, QtyTaken, Globals.GetDate(), inv.LocationID, null,
                    //      Convert.ToInt32(TransactionType.Stock_Reserve), null, this.CurrentWarehouseID,
                    //      Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                    //    ProductTransaction.InsertProductTransaction(inv.LMID, -1 * QtyTaken, Globals.GetDate(), inv.LocationID, null,
                    //      Convert.ToInt32(TransactionType.Stock_Reserve), null, this.CurrentWarehouseID,
                    //      Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);


                    //    inv.Quantity = QtyTaken;
                    //    inv.UpdatedBy = QtyTaken;
                    //}

                    //foreach (OrderLine order in orderlineList)
                    //{
                    //    StringBuilder lmidList = new StringBuilder();
                    //    int ReqQty = (int)order.SubQuantity;
                    //    bool isFirstLMID = true;
                    //    for (int k = 0; k < inventoryList.Count; k++)
                    //    {
                    //        if ((int)inventoryList[k].Quantity > 0 && (Int64)inventoryList[k].ProductSupplimentID == (Int64)order.SubProductSupplimentID)
                    //        {
                    //            int QtyTaken = (int)inventoryList[k].Quantity;

                    //            if (QtyTaken >= ReqQty)
                    //            {
                    //                if (isFirstLMID)
                    //                {
                    //                    lmidList.Append(inventoryList[k].LMID + "#" + ReqQty.ToString());
                    //                    isFirstLMID = false;
                    //                }
                    //                else
                    //                {
                    //                    lmidList.Append("$" + inventoryList[k].LMID + "#" + ReqQty.ToString());
                    //                }

                    //                QtyTaken = QtyTaken - ReqQty;
                    //                inventoryList[k].Quantity = QtyTaken;
                    //                k = inventoryList.Count;
                    //            }
                    //            else
                    //            {
                    //                if (isFirstLMID)
                    //                {
                    //                    lmidList.Append(inventoryList[k].LMID + "#" + QtyTaken.ToString());
                    //                    isFirstLMID = false;
                    //                }
                    //                else
                    //                {
                    //                    lmidList.Append("$" + inventoryList[k].LMID + "#" + QtyTaken.ToString());
                    //                }

                    //                ReqQty = ReqQty - QtyTaken;
                    //                inventoryList[k].Quantity = 0;
                    //                if (ReqQty == 0)
                    //                    k = inventoryList.Count;
                    //            }
                    //        }
                    //    }


                    //    order.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                    //    order.UpdatedDate = Globals.GetDate();
                    //    if (string.IsNullOrEmpty(order.Description))
                    //        order.Description = lmidList.ToString();
                    //    else
                    //        order.Description += "$" + lmidList.ToString();
                    //    OrderLine.UpdateOrderLine(order);

                    //    ProductSuppliment Prod = ProductSuppliment.GetProductSupplimentByID(long.Parse(order.SubProductSupplimentID.ToString()));

                    //    DataRow dr = dtGI.NewRow();
                    //    dr["SONo"] = order.OrderHeaderByOrderHeaderID.OrderNo;
                    //    dr["OrderLineID"] = order.OrderLineID;
                    //    dr["SONoMaterialNo"] = "";
                    //    dr["MaterialCode"] = Prod.ProductID.ToString().Trim();
                    //    dr["Quantity"] = Convert.ToInt64(order.SubQuantity);
                    //    dr["StorageLoc"] = order.StorageLoc;
                    //    dr["SOMSShipmentNo"] = order.ShipNo.ToString();
                    //    dr["AWBNo"] = "";
                    //    dr["UnitOfMesurement"] = "";
                    //    dtGI.Rows.Add(dr);

                    //    //OrderLine.InsertSAP_GoodsIssue_NormalSO("601", long.Parse(order.OrderHeaderByOrderHeaderID.OrderNo.ToString()),
                    //    //    order.OrderHeaderID, order.OrderLineID, long.Parse(Prod.ProductID.ToString()), Prod.ProductDesc,
                    //    //    Prod.ProductSupplimentID, ReqQty, order.StorageLoc);
                    //    //(new SOMSWebService.Service()).wsProcessGoodsIssueBasedOnSalesOrder(
                    //    //    Convert.ToInt64(orderline.OrderHeaderByOrderHeaderID.OrderNo), orderline.OrderHeaderID, orderline.OrderLineID,
                    //    //    Convert.ToInt64(Prod.ProductID), Prod.ProductDesc,
                    //    //    Prod.ProductSupplimentID, ReqQty, orderline.StorageLoc, (long)Globals.LoggedinUserID());

                    //    foreach (DictionaryEntry item in ht)
                    //    {
                    //        Session["picklist21"] = null;
                    //        Session["picklist22"] = null;
                    //        Session["ManualPick2"] = null;
                    //        if (Session["ManualPick2#" + item.Key.ToString()] != null)
                    //        {
                    //            Session.Remove("ManualPick2#" + item.Key.ToString());
                    //        }
                    //    }
                    //}

                    //dsGI.Tables.Add(dtGI);
                    //try
                    //{
                    //    DataSet QNDS = new DataSet();
                    //    SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                    //    if (dsGI.Tables[0].Rows.Count > 0)
                    //    {
                    //        QNDS = wsSoms.wsProcessGI(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGI, Convert.ToInt64(Globals.LoggedinUserID()));
                    //        base.errorlogofSOMS(QNDS);
                    //    }
                    //}
                    //catch (Exception ex)
                    //{
                    //    PopupMsg(ex.Message);
                    //    base.ExceptionError(ex);
                    //}

                    //Session["WSSoList"] = null;
                    ///////   scope.Complete();

                    //Session["CurrentPickList"] = inventoryList;
                    /////// }
                    //TransManager.CommitTransaction(); 
                    #endregion
                }
                catch (Exception ex)
                {
                    PopupMsg(ex.Message);
                    TransManager.RoleBackTransaction();
                    return;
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
                    else if (ViewState["LastSearchBy"].ToString() == "SearchByReship")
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


                //gvwOrderLine.DataBind();
                //btnPacked.Visible = false; //gvwOrderLine.Rows.Count != 0;
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx?flag=111\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);
            }
        }

        // Added for CustKit by Paul on 20101203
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

                return proxy;
            }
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

        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (lastSearch == "SearchByWMSSO")
                    e.Row.Cells[11].Text = "To Warehouse";
                else
                    e.Row.Cells[11].Text = "IRID";
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                OrderLine orderline = e.Row.DataItem as OrderLine;
                if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType == (int)SubOrderType.StockTransferOut)
                    e.Row.Cells[11].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;

                var ckbCusKit = e.Row.FindControl("ckbCusKit") as CheckBox;
                if (ckbCusKit != null)
                {
                    ckbCusKit.Checked = (orderline.IsCusKit != 0);
                }
            }
        }

        #endregion


        #region Search Area

        string lastSearch = "";
        protected void btnGo_Click(object sender, EventArgs e)
        {
            lastSearch = "Mixed";
            GetDataFromWebservice(false);
        }


        bool isSearchByShip = true;
        protected void btnBultSearch_Click(object sender, EventArgs e)
        {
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

            ViewState["LastSearchBy"] = lastSearch;

            bool call2Ws = true;

            if (lastSearch.Equals("SearchByWMSSO"))
                call2Ws = false;

            if (lastSearch.Equals("SearchByReship"))
                call2Ws = false;

            if (call2Ws)
            {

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

                #endregion

                #region Bulk Search

                int SearchType = 1;
                StringBuilder Searchlist = new StringBuilder();

                if (isSearchByShip)
                {
                    SearchType = 1;
                    foreach (ListItem lt in lstSearchValues.Items)
                    {
                        Searchlist.Append(lt.Value + ",");
                    }
                }
                else
                {
                    SearchType = 2;
                    foreach (ListItem lt in lstProducts.Items)
                    {
                        Searchlist.Append(lt.Value + ",");
                    }
                }

                if (isBulkSearch)
                {
                    if (Searchlist.Length <= 0)
                    {
                        if (SearchType == 1)
                            lblMsg.Text = "Please add list of ShipNos to search list before you search.";
                        else
                            lblMsg.Text = "Please add list of Products  to search list  before you search.";

                        return;
                    }
                }

                #endregion

                // Get Data from WMS
                SubOrderType subOrderType = SubOrderType.SO;
                if (ddlPOType.SelectedValue == "1")
                    subOrderType = SubOrderType.SO;
                else if (ddlPOType.SelectedValue == "2")
                    subOrderType = SubOrderType.ReShipment;
                else if (ddlPOType.SelectedValue == "3")
                    subOrderType = SubOrderType.StockTransferOut;

                OrderLine.ListOrderLine result = new OrderLine.ListOrderLine();

                if (isBulkSearch)
                {
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, false));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, false));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, false));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, false));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, false));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, false));
                    result.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1R4), Convert.ToInt32(SubOrderType.Y1R4), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, false));

                    gvwOrderHeader.DataSource = result;
                    gvwOrderHeader.DataBind();
                }
                else
                {
                    Int64? ProductID = null;
                    //if (ddlProductCode.SelectedValue != "")
                    //    ProductID = Convert.ToInt64(ddlProductCode.SelectedValue);

                    if (Request[ddlProductCode.UniqueID] != null && Request[ddlProductCode.UniqueID] != "")
                        ProductID = Convert.ToInt64(Request[ddlProductCode.UniqueID]);
                    //if (ddlProductCode.SelectedValue != "")
                    //    ProductID = Convert.ToInt64(ddlProductCode.SelectedValue);

                    DateTime? orderdate = null;
                    int? userid = null;

                    //if (ddlUserUserIDList.SelectedValue != "")
                    //    userid = Convert.ToInt32(ddlUserUserIDList.SelectedValue);

                    if (txtOrderDate.Text != "")
                        orderdate = Convert.ToDateTime(txtOrderDate.Text);

                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, false, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, false, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, false, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, false, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, false, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, false, userid, orderdate));
                    result.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1R4), Convert.ToInt32(SubOrderType.Y1R4), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, false, userid, orderdate));
                    gvwOrderHeader.DataSource = result;
                    gvwOrderHeader.DataBind();
                }
            }
            else
            {
                Int64? ProductID = null;
                if (lastSearch != "SearchByReship")
                    gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue);
                else
                    gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue);

                gvwOrderHeader.DataBind();
            }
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
                //if (ddlProductCode1.SelectedValue != "")
                //{
                //    if (lstProducts.Items.FindByText(ddlProductCode1.SelectedItem.Text) == null)
                //        lstProducts.Items.Add(new ListItem(ddlProductCode1.SelectedItem.Text, ddlProductName1.SelectedValue));
                //}

                if (!string.IsNullOrEmpty(Request[ddlProductCode1.UniqueID]))
                {
                    var product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(Request[ddlProductCode1.UniqueID]));
                    if (lstProducts.Items.FindByText(product.DefaultLookUpText) == null)
                        lstProducts.Items.Add(new ListItem(product.DefaultLookUpText, product.ProductSupplimentID.ToString()));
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


        #endregion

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

        #region ShipNo Download and upload area
        protected void btnDownloadShip_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=ShipSearchTemplate.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/ShipSearchTemplate.xls"));
            Response.End();
        }

        protected void btnUpdateShipNo_Click(object sender, EventArgs e)
        {
            string ErrMsg = "";
            try
            {
                bool istrue = false;
                ExcelDataReader excelReader = new ExcelDataReader(fuShipNoUpload.FileContent, true);
                fuShipNoUpload.FileContent.Close();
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

        #endregion


        #region Export to excel

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderHeader.Rows.Count > 0)
            {
                StringBuilder excelbld = new StringBuilder();
                excelbld.Append("<table>");
                if (gvwOrderHeader.HeaderRow != null)
                {
                    excelbld.Append("<tr>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[2].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[3].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[4].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[5].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[6].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[7].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[8].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[9].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[10].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[11].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[12].Text + "</td>");
                    excelbld.Append("<td>" + gvwOrderHeader.HeaderRow.Cells[13].Text + "</td>");
                    excelbld.Append("</tr>");
                }
                foreach (GridViewRow row in gvwOrderHeader.Rows)
                {
                    excelbld.Append("<tr>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[2].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((Label)row.Cells[3].Controls[1]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[4].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[5].Controls[2]).Text + "</td>");
                    excelbld.Append("<td>" + ((Label)row.Cells[6].Controls[1]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[7].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[8].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[9].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((Label)row.Cells[10].Controls[1]).Text + "</td>");
                    excelbld.Append("<td>" + row.Cells[11].Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[12].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[13].Controls[0]).Text + "</td>");
                    excelbld.Append("</tr>");
                }
                excelbld.Append("</table>");

                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.ClearHeaders();
                HttpContext.Current.Response.ClearContent();
                HttpContext.Current.Response.AddHeader(
                    "content-disposition", "attachment; filename=ShipmentsList.xls");
                HttpContext.Current.Response.ContentType = "application/ms-excel";
                HttpContext.Current.Response.Write(excelbld.ToString());
                HttpContext.Current.Response.End();
            }
        }

        #endregion


        protected void btnDownload_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=AWBTemplate.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/AWBTemplate.xls"));
            Response.End();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string ErrMsg = "";
            int k = 0;
            try
            {
                ExcelDataReader excelReader = new ExcelDataReader(fuExcel.FileContent, true);
                fuExcel.FileContent.Close();
                DataSet wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
                DataTable dt = excelReader.WorkbookData.Tables[0];

                if (dt.Rows.Count > 0)
                {
                    if (dt.Columns.Count > 1)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            if (dr[0] != DBNull.Value && dr[1] != DBNull.Value)
                            {
                                if (Globals.IsNumeric(dr[0]) && !String.IsNullOrEmpty(dr[1].ToString()))
                                {
                                    foreach (GridViewRow row in gvwOrderHeader.Rows)
                                    {
                                        if (((Label)row.FindControl("lblShipNo")).Text != dr[0].ToString() && ((Label)row.FindControl("lblAWB")).Text != dr[1].ToString())
                                        {
                                            ((CheckBox)row.FindControl("chkCheck")).Checked = true;
                                            k += 1;
                                        }
                                    }
                                }
                                else
                                {
                                    ErrMsg = "Invalid data.";
                                }
                            }
                        }
                    }
                    else
                        ErrMsg = "Uploaded file is not in a specified format, please download the excel template, fill in the details and upload.";
                }
                else
                    ErrMsg = "Please enter the details, before you upload.";
            }
            catch (Exception ex)
            {
                // ErrMsg = "Incorrect format. Please check and upload again.";
                ErrMsg = ex.Message;
            }

            if (ErrMsg != "")
                PopupMsg(ErrMsg);

            if (k > 0)
                PopupMsg(k.ToString() + " record(s) matched.");

        }

        protected void btnConfirmPick_Click(object sender, EventArgs e)
        {

            bool is1Checked = false;
            Hashtable ht = new Hashtable();
            Hashtable ht1 = new Hashtable();
            Hashtable ht2 = new Hashtable();

            bool isConcurrent = false;
            if (gvwOrderHeader.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                {
                    bool isCustomKit = false;
                    gvrow.ForeColor = System.Drawing.Color.Black;


                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Visible)
                    {

                        if (!is1Checked)
                            is1Checked = true;

                        //use back for check
                        OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderHeader.DataKeys[gvrow.RowIndex].Value)).Clone();

                        //since this is awb process, therefore description should be null or a num if bom
                        //else error.
                        isCustomKit = !string.IsNullOrEmpty(orderline.LMID);
                        decimal ShipNo = Convert.ToDecimal(((Label)gvrow.FindControl("lblShipNo")).Text);

                        int hdnOrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                        Int64 SubProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                        int SubQuantity = Convert.ToInt32(((Label)gvrow.FindControl("lblSubQuantity")).Text);

                        if (hdnOrderType != Convert.ToInt32(SubOrderType.SO))
                        {
                            if (isCustomKit)
                            {
                                if (ht1.ContainsKey(SubProductSupplimentID))
                                    ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + 0;
                                else
                                    ht1.Add(SubProductSupplimentID, 0);

                                if (ht2.ContainsKey(SubProductSupplimentID))
                                    ht2[SubProductSupplimentID] = Convert.ToInt32(ht2[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht2.Add(SubProductSupplimentID, SubQuantity);
                            }
                            else
                            {
                                if (ht1.ContainsKey(SubProductSupplimentID))
                                    ht1[SubProductSupplimentID] = Convert.ToInt32(ht1[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht1.Add(SubProductSupplimentID, Convert.ToInt32(SubQuantity));
                            }
                        }
                        else
                        {
                            if (isCustomKit)
                            {
                                if (ht.ContainsKey(SubProductSupplimentID))
                                    ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + 0;
                                else
                                    ht.Add(SubProductSupplimentID, 0);

                                ht2.Add(SubProductSupplimentID, SubQuantity);
                            }
                            else
                            {
                                if (ht.ContainsKey(SubProductSupplimentID))
                                    ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + SubQuantity;
                                else
                                    ht.Add(SubProductSupplimentID, SubQuantity);
                            }
                        }

                    }
                }
            }
            if (ht.Count > 0 || ht1.Count > 0)
            {
                Session["picklist21"] = ht;
                Session["picklist22"] = ht1;
                Session["picklist23"] = ht2;

                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_pickconfirm", "callConfirm();", true);
            }
            else
            {
                if (!is1Checked)
                    PopupMsg("Please select items to be picked.");
            }

            if (isConcurrent)
            {
                PopupMsg("Some of the shipments have been picked by another user.");
            }

        }
    }
}