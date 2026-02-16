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
using QI.BLL.WMS;
using QI.BLL.Inventory;
using QI;
using System.Text;
using System.Collections.Generic;

namespace QI.UI.Admin
{
    public partial class Admin_Incoming_SubContractReceive_goods : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;
        protected void Page_Load(object sender, EventArgs e)
        {
            btnReceive.Visible = this.IsInRole(Modules.SubContractPO_Receive, AccessLevel.WriteAccess);

            if (!Page.IsPostBack)
            {
                gvwOrderLine.DataBind();
                gvwOrderLine.SelectedIndex = -1;
                btnReceive.Visible = gvwOrderLine.Rows.Count != 0;
                btnPrint.Visible = gvwOrderLine.Rows.Count != 0;
                btnPrintLMIDBarcode.Visible = gvwOrderLine.Rows.Count != 0;

                panelOrder.Visible = gvwOrderLine.Rows.Count != 0;
                panelOrder.Enabled = gvwOrderLine.Rows.Count != 0;

                if (Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "11")
                    {
                        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "getPOPunloadlist", String.Format(@"parent.GetParentModelPopup1('Unload List','<iframe src=""Incoming/UnloadList.aspx?vikatakavi={0}"" width=""100%"" height=""500px"" title=""Unload List"" ></iframe>""'); ", Request.QueryString["vikatakavi"].ToString()), true);                       
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "getPOPunloadlist", String.Format(@"window.open('../Reports/UnloadList.aspx?vikatakavi={0}', 'UnloadList{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString()), true);
                    }
                }
                // btnPrint.OnClientClick = String.Format(@"parent.GetParentModelPopup1('Unload List','<iframe src=""Incoming/UnloadList.aspx?vikatakavi={0}"" width=""100%"" height=""500px"" title=""Unload List"" ></iframe>""'); return false; ", Request.QueryString["vikatakavi"].ToString());
                if (btnPrint.Visible)
                {
                    btnPrint.OnClientClick = String.Format(@"window.open('../Reports/UnloadList.aspx?vikatakavi={0}', 'UnloadList{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString());
                    btnPrintLMIDBarcode.OnClientClick = String.Format(@"window.open('../Reports/IncomingReceiveLMIDALL.aspx?vikatakavi={0}', 'UnloadList{1}', 'height=600px,width=300px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString());
                }
            }

            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Unload loading screen", @"parent.GetActionBlockerModelPopupOFF();", true);
            base.Page_Load(sender, e);


            //for disable button after click
            PostBackOptions optionsSubmit = new PostBackOptions(btnReceive);
            btnReceive.OnClientClick = "disableButtonOnClick(this, '',''); ";
            btnReceive.OnClientClick += ClientScript.GetPostBackEventReference(optionsSubmit);
        }

        public string ViewShip(string OrderlineID)
        {
            return String.Format(@"return OrderSplit('{0}');", OrderlineID.ToString());
        }

        public string ViewShip1(string OrderlineID)
        {
            return String.Format(@"javascript:PrintBarcode('{0}');", OrderlineID.ToString());
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            gvwOrderLine.DataBind();
        }

        public string GetFactorQty()
        {
            string _result = "";
            if (counter == 0)
                _result = Qty1.ToString();
            else if (counter == 1)
                _result = Qty2.ToString();
            else if (counter == 2)
                _result = Qty3.ToString();
            else if (counter == 3)
                _result = Qty4.ToString();

            counter += 1;
            return _result;
        }

        int Qty1 = 0;
        int Qty2 = 0;
        int Qty3 = 0;
        int Qty4 = 0;
        int counter = 0;

        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //var productUOM = DataBinder.Eval(e.Row.DataItem, "ProductSupplimentBySubProductSupplimentID.ProductUOMList") as QI.BLL.WMS.UnitOfMeasure[];

                OrderLine order= (OrderLine)e.Row.DataItem;
                QI.BLL.WMS.UnitOfMeasure[] productUOM = order.ProductSupplimentBySubProductSupplimentID.ProductUOMList.ToArray();


                counter = 0;
                int multiply = 1;
                int Qty = Convert.ToInt32((DataBinder.Eval(e.Row.DataItem, "SubQuantity")));

                string _qty = "";

                int TemQty = 0;
                for (int k = productUOM.Length - 1; k >= 0; k--)
                {
                    if (_qty == "")
                    {
                        _qty = "completed";
                        TemQty = Qty;
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }
                    else
                    {
                        TemQty = Qty / multiply;
                        multiply = multiply * (int)productUOM[k].UpdatedBy;
                    }

                    if (k == 3)
                        Qty4 = TemQty;
                    if (k == 2)
                        Qty3 = TemQty;
                    if (k == 1)
                        Qty2 = TemQty;
                    if (k == 0)
                        Qty1 = TemQty;
                }

                Repeater rpt = (Repeater)e.Row.FindControl("rptUOM");
                rpt.DataSource = productUOM;
                rpt.DataBind(); 

                Button btnSplit = (Button)e.Row.FindControl("btnSplit");
                HiddenField hdnRemarks = (HiddenField)e.Row.FindControl("hdnRemarks");

                btnSplit.OnClientClick = "javascript:openWindow('" + hdnRemarks.ClientID + "'); return false;";

                OrderLine orderline = e.Row.DataItem as OrderLine;

                //Disable OrderLine Status that is Received, Unloaded.
                //var disableStatusList = new System.Collections.Generic.List<string>() { OrderlineStatus.Received.ToString(), OrderlineStatus.Unloaded.ToString() };

                if (orderline.Status == OrderlineStatus.Unloaded.ToString())
                    e.Row.Visible = true;
                else
                    e.Row.Visible = false;
            }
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

        protected void ddlStockType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlStockType = (DropDownList)sender;
            GridViewRow gvr = (GridViewRow)((DropDownList)sender).Parent.Parent.Parent.Parent;
            DropDownList ddlSubStockType = (DropDownList)gvr.FindControl("ddlSubStockType");
            ddlSubStockType.Items.Clear();
            if (ddlStockType.SelectedValue != "")
            {
                StockType.ListStockType substocktype = StockType.GetStockTypesParentID(Convert.ToInt32(((DropDownList)sender).SelectedValue));
                ddlSubStockType.DataSource = substocktype;
                ddlSubStockType.DataBind();
            }
            if (ddlSubStockType.Items.Count > 0)
                ddlSubStockType.Visible = true;
            else
                ddlSubStockType.Visible = false;

        }

        protected void ddlStorageType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlStorageType = (DropDownList)sender;
            GridViewRow gvr = (GridViewRow)((DropDownList)sender).Parent.Parent.Parent.Parent;
            DropDownList ddlLocation = (DropDownList)gvr.FindControl("ddlLocation");
            ddlLocation.Items.Clear();
            if (ddlStorageType.SelectedValue != "")
            {
                ddlLocation.DataSource = Location.GetLocationsStorageTypeID(Convert.ToInt32(ddlStorageType.SelectedValue), this.CurrentWarehouseID);
                ddlLocation.DataBind();
            }
            else
            {
                this.PopupMsg("Select Storage Type");
            }

            if (ddlLocation.Items.Count > 0)
                ddlLocation.Items.Insert(0, new ListItem("Auto Location", "0"));
            else
                ddlLocation.Items.Insert(0, new ListItem("Not Available", ""));
            ddlLocation.Visible = true;
        }

        //protected ALTORDBOM.ListALTORDBOM getAfterAltBomList(string orderlineid, BOM.ListBOM beforeAltbomlist)
        //{

        //    ALTORDBOM.ListALTORDBOM oAltBom = new ALTORDBOM.ListALTORDBOM();
        //    foreach (BOM temp in beforeAltbomlist)
        //    {
        //        ALTORDBOM a = new ALTORDBOM();
        //        a.ProductID = temp.ProductID;
        //        a.AssemblyID = temp.AssemblyID;
        //        a.Qty = temp.Qty;
        //        a.RootQty = temp.RootQty;
        //        a.Level = temp.Level;
        //        a.Path = temp.Path;
        //        a.UpdatedDate = temp.UpdatedDate;
        //        a.AltQty = 1;
        //        a.AltProductID = null;
        //        oAltBom.Add(a);
        //    }

        //    foreach (GridViewRow gvrow in gvwOrderLine.Rows)
        //    {
        //        string hdnorderlineid = ((HiddenField)gvrow.FindControl("hdnOrderLineID")).Value.ToString();

        //        if (hdnorderlineid == orderlineid)
        //        {
        //            foreach (ALTORDBOM oBom in oAltBom)
        //            {
        //                GridView Component = ((GridView)gvrow.FindControl("gvwComponent"));
        //                foreach (GridViewRow orow in Component.Rows)
        //                {
        //                    if (oBom.ProductID == long.Parse(((HiddenField)orow.FindControl("hdnAssemblyID")).Value.ToString()))
        //                    {
        //                        if (((DropDownList)orow.FindControl("ddlAltProduct")).SelectedValue != "")
        //                        {
        //                            long newID = long.Parse(((DropDownList)orow.FindControl("ddlAltProduct")).SelectedValue.ToString());
        //                            ALTBOM getQtyBom = ALTBOM.GetALTBOMByID(newID, oBom.ProductID);
        //                            oBom.AltProductID = newID;
        //                            oBom.AltQty = getQtyBom.Qty;
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    return oAltBom;
        //}

        protected void btn_ReceiveVendor_Click()
        {
            bool is1Checked = false;
            string ErrMsg = "";
            Hashtable ht = new Hashtable();
            Hashtable orderReqQty = new Hashtable();
            Inventory.ListInventory createinventories = new Inventory.ListInventory();
            Inventory.ListInventory inventoryList = new Inventory.ListInventory();
            OrderLine.ListOrderLine orderlineList = new OrderLine.ListOrderLine();

            OrderLine.ListOrderLine orderlineDS = null;
            bool isConcurrent = false;
            bool isValid = false;
            Int64 orderheaderid = 0;
            ProductTransaction.ListProductTransaction issueTrans = new ProductTransaction.ListProductTransaction();

            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
            //ProductTransaction.ListProductTransaction transList = new ProductTransaction.ListProductTransaction();

            if (gvwOrderLine.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    if (((CheckBox)gvrow.FindControl("chkSelect")).Checked && ((CheckBox)gvrow.FindControl("chkSelect")).Visible)
                    {
                        HiddenField hdnQty = (HiddenField)gvrow.FindControl("hdnReceiveQty");

                        if (hdnQty.Value != "" && hdnQty.Value != "0")
                        {
                            OrderLine pOrderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));

                            int OrgQty = 0, recQty = 0;

                            orderReqQty.Add(pOrderline.OrderLineID, Convert.ToInt32(hdnQty.Value));

                            if (pOrderline.SubQuantity.HasValue)
                                OrgQty = (int)pOrderline.SubQuantity;

                            recQty = pOrderline.ReceivedSubContractQty;

                            //BOM tmpBom = BOM.GetBOMByID(long.Parse(pOrderline.SubProductSupplimentID.ToString()), long.Parse(pOrderline.ProductSupplimentID.ToString()));
                            //if (tmpBom != null)
                            //{
                            //    double checkvalue = Convert.ToInt32(hdnQty.Value) * 1000000 / tmpBom.Qty;
                            //    checkvalue = checkvalue * 0.000001;
                            //    double check = checkvalue - ((Int32)(Convert.ToInt32(hdnQty.Value) / tmpBom.Qty));
                            //    if (check != 0)
                            //    {
                            //        PopupMsg(pOrderline.ProductSupplimentBySubProductSupplimentID.DefaultLookUpText + " is incorrect in inputing sub quantity!Please correct");
                            //        return;
                            //    }
                            //}
                            if (Convert.ToInt32(hdnQty.Value) <= (OrgQty - recQty))
                            {
                                orderlines.Add(new OrderLine(0, 0, 0, 0, 0, Convert.ToInt32(hdnQty.Value), null, null, ((TextBox)gvrow.FindControl("txtBatchNo")).Text, null, OrderlineStatus.Unloaded.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value), null, null, null, ((TextBox)gvrow.FindControl("txtLotNo")).Text, null, null, null, null, null, null, null, null, null, null));
                                //transList.Add(new ProductTransaction(0, null, Convert.ToInt32(hdnQty.Value), Globals.GetDate(), null, null, Convert.ToInt32(TransactionType.Stock_Unloaded), null, this.CurrentWarehouseID, null, null, null));
                                isValid = true;
                            }
                            else
                            {
                                isValid = false;
                                gvrow.ToolTip = "It has been received by another user!";
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                PopupMsg("It has been received by another user!");
                                return;
                            }

                        }
                    }

                }

                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {

                    gvrow.ForeColor = System.Drawing.Color.Black;
                    if (((CheckBox)gvrow.FindControl("chkSelect")).Checked && ((CheckBox)gvrow.FindControl("chkSelect")).Visible)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        //int hdnOrderType = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnOrderType")).Value);
                        Int64 SubProductSupplimentID = Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnProdID")).Value);
                        HiddenField hdnQty = (HiddenField)gvrow.FindControl("hdnReceiveQty");
                        Int32 Qty = 0;
                        if (hdnQty.Value != "" && hdnQty.Value != "0")
                        {
                            Qty = Convert.ToInt32(hdnQty.Value);
                        }
                        else
                        {
                            Qty = 0;
                        }

                        OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value));
                        orderlineList.Add(orderline);

                        string LMID = Globals.GetUniqueKey();
                        Int32 finalQty = (Int32)orderline.SubQuantity;
                        string BatchNo = ((TextBox)gvrow.FindControl("txtBatchNo")).Text.Trim();
                        string LotNo = ((TextBox)gvrow.FindControl("txtLotNo")).Text.Trim();
                        // get location of storage type == subcontract
                        Location.ListLocation loc = (Location.ListLocation)Location.GetLocationsStorageTypeID(11, this.CurrentWarehouseID);
                        long? location;
                        if (loc == null || loc.Count == 0)
                            location = null;
                        else
                            location = loc[0].LocationID;


                        // Inventory Stock Type=13
                        createinventories.Add(new Inventory(LMID, orderline.SubProductSupplimentID, 0, Qty, orderline.ProductSupplimentBySubProductSupplimentID.StorageUOM,
                                BatchNo, location, 13, null, Globals.GetDate(), InventoryStatus.Received_QCZone.ToString(), this.CurrentWarehouseID,
                                Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, Convert.ToInt64(Session["AuditID"]), LotNo, null));

                        // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                        ProductTransaction ProdTran = new ProductTransaction(0, LMID, Qty, Globals.GetDate(), null, location, Convert.ToInt32(TransactionType.Stock_Issue), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                        ProdTran.OrderLineID = orderline.OrderLineID;

                        issueTrans.Add(ProdTran);
                        // --------------------------------- End Modify ---------------------------------- //

                        //issueTrans.Add(new ProductTransaction(0, LMID, Qty, Globals.GetDate(), null, location, Convert.ToInt32(TransactionType.Stock_Issue), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

                        if (ht.ContainsKey(SubProductSupplimentID))
                        {
                            //isValid = false;
                            //ErrMsg = "Cannot Process Duplicate items! Please uncheck one of them and process again!";
                            ht[SubProductSupplimentID] = Convert.ToInt32(ht[SubProductSupplimentID]) + Convert.ToInt32(Qty);
                        }
                        else
                            ht.Add(SubProductSupplimentID, Convert.ToInt32(Qty));
                    }
                }

                Hashtable htchildqty = new Hashtable();
                if (ht.Count > 0 && isValid != false)
                {
                    foreach (DictionaryEntry item in ht)
                    {
                        //if (Session["ManualPick2#" + item.Key.ToString()] == null)
                        //{
                        foreach (OrderLine order in orderlineList)
                        {
                            if (item.Key.ToString() == order.SubProductSupplimentID.ToString())
                            {
                                int ReqParentQty = 0;
                                foreach (DictionaryEntry orditem in orderReqQty)
                                {
                                    if (orditem.Key.ToString() == order.OrderLineID.ToString())
                                        ReqParentQty = Convert.ToInt32(orditem.Value);
                                }
                                BOM.ListBOM beforeAltbomlist = SubContract.GetBOMsPOLevel1(long.Parse(order.OrderLineID.ToString()));
                                //ALTORDBOM.ListALTORDBOM bomlist = getAfterAltBomList(order.OrderLineID.ToString(), beforeAltbomlist);
                                if (beforeAltbomlist.Count > 0)
                                {
                                    //foreach (ALTORDBOM oBom in bomlist)
                                    foreach (BOM oBom in beforeAltbomlist)
                                    {
                                        //Int64 ChildReqQty = oBom.Qty * oBom.AltQty * ReqParentQty;
                                        //Int64 ChildID;
                                        //if (oBom.AltProductID == null)
                                        //    ChildID = oBom.ProductID;
                                        //else
                                        //    ChildID = Convert.ToInt64(oBom.AltProductID);
                                        long ChildReqQty = oBom.Qty * ReqParentQty;
                                        long ChildID = oBom.ProductID; ;
                                        //if (oBom.AltProductID == null)
                                        //    ChildID = oBom.ProductID;
                                        //else
                                        //    ChildID = Convert.ToInt64(oBom.AltProductID);
                                        //if (oBom.AltProductID == null)
                                        //    ChildID = oBom.ProductID;
                                        //else
                                        //    ChildID = Convert.ToInt64(oBom.AltProductID);

                                        //int AvailQty = Inventory.GetCurrentAvailableProductStock(ChildID, this.CurrentWarehouseID, false, true);
                                        int AvailQty = WMSServiceProxy.GetCurrentDeductableProductStock(ChildID, this.CurrentWarehouseID);
                                        int TotalAvailQty = AvailQty;
                                        //int TotalReqQty = Convert.ToInt32(item.Value) * oBom.Qty * oBom.AltQty;
                                        int TotalReqQty = Convert.ToInt32(item.Value) * oBom.Qty;

                                        if (htchildqty.ContainsKey(ChildID))
                                            AvailQty = Convert.ToInt32(AvailQty - Convert.ToInt64(htchildqty[ChildID]));

                                        if (AvailQty >= Convert.ToInt32(ChildReqQty))
                                        {
                                            int reqQty = Convert.ToInt32(ChildReqQty);
                                            Inventory.ListInventory inventories = Inventory.GetInventoriesProductSupplimentID(ChildID, this.CurrentWarehouseID, 1, false, "SOPICKUPINVENTORY_SPECIALQUERY", 0, MAXROWS);
                                            foreach (Inventory inventory in inventories)
                                            {
                                                Inventory tempInv = inventory;
                                                tempInv.UpdatedBy = 0;
                                                bool breakflag = false;
                                                foreach (Inventory invpending in inventoryList.ToArray())
                                                {
                                                    if (invpending.LMID.ToString() == inventory.LMID.ToString())
                                                    {
                                                        if (invpending.Quantity > 0)
                                                        {
                                                            tempInv = invpending;
                                                            inventoryList.Remove(invpending);
                                                        }
                                                        else
                                                        {
                                                            breakflag = true;
                                                        }
                                                        break;
                                                    }
                                                }
                                                if (breakflag)
                                                    continue;

                                                if (Convert.ToInt32(tempInv.Quantity) >= reqQty)
                                                {
                                                    tempInv.Quantity = Convert.ToInt32(tempInv.Quantity) - reqQty;
                                                    tempInv.UpdatedBy += reqQty;
                                                    //tempInv.ReservedQuantity += reqQty;
                                                    reqQty = 0;
                                                }
                                                else if ((Convert.ToInt32(tempInv.Quantity) < reqQty) && tempInv.Quantity > 0)
                                                {
                                                    //tempInv.ReservedQuantity += (int)tempInv.Quantity;
                                                    reqQty -= Convert.ToInt32(tempInv.Quantity);
                                                    tempInv.UpdatedBy += tempInv.Quantity;
                                                    tempInv.Quantity = 0;
                                                }

                                                inventoryList.Add(tempInv);
                                                if (reqQty == 0)
                                                    break;
                                            }

                                            if (htchildqty.ContainsKey(ChildID))
                                                htchildqty[ChildID] = Convert.ToInt64(htchildqty[ChildID]) + ChildReqQty;
                                            else
                                                htchildqty.Add(Convert.ToInt64(ChildID), Convert.ToInt64(ChildReqQty));

                                            if (reqQty != 0)
                                            {
                                                isValid = false;
                                                ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(ChildID);
                                                if (AvailQty >= 0)
                                                    ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + TotalAvailQty.ToString() + " , Required :" + TotalReqQty.ToString();
                                                else
                                                    ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + TotalAvailQty.ToString() + " (Stock  is pending in Kitting/Unkitting putaway) , Required :" + TotalReqQty.ToString();
                                                PopupMsg(ErrMsg);
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            isValid = false;
                                            ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(ChildID);
                                            if (AvailQty >= 0)
                                                ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + TotalAvailQty.ToString() + " , Required :" + TotalReqQty.ToString();
                                            else
                                                ErrMsg = "Insufficient Inventory : " + product.ProductName + " (" + product.ProductID + ")--> Available :" + TotalAvailQty.ToString() + " (Stock  is pending in Kitting/Unkitting putaway) , Required :" + TotalReqQty.ToString();
                                            PopupMsg(ErrMsg);
                                            return;
                                        }
                                    }
                                }
                                else
                                {
                                    isValid = false;
                                    ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(item.Key));
                                    ErrMsg = "No Bom in SubContract PO( " + order.PONo.ToString() + ") of " + product.ProductName + " (" + product.ProductID + "), Please Check!!!";
                                    PopupMsg(ErrMsg);
                                    return;
                                }
                                //}
                                //else
                                //    inventoryList.AddRange((Inventory.ListInventory)Session["ManualPick2#" + item.Key.ToString()]);
                            }
                        }
                    }
                }
                else if (!isValid)
                {
                    if (!is1Checked)
                        ErrMsg = "Please select at least one record.";
                    PopupMsg(ErrMsg);

                }
                else
                {
                    ErrMsg = "Please select at least one record.";
                }

                DataSet dsGRSubIssue = new DataSet();
                DataTable dtGRSubIssue = new DataTable();
                dtGRSubIssue.Columns.Add("ComponentCode", typeof(Int64));
                dtGRSubIssue.Columns.Add("ItemNoOfPO", typeof(Int64));
                dtGRSubIssue.Columns.Add("PONo", typeof(Int64));
                dtGRSubIssue.Columns.Add("OrderLineID", typeof(Int64));
                dtGRSubIssue.Columns.Add("Quantity", typeof(decimal));
                dtGRSubIssue.Columns.Add("StorageLoc", typeof(string));




                if (!isValid)
                {
                    if (!is1Checked)
                        ErrMsg = "Please select at least one record.";
                    PopupMsg(ErrMsg);

                }
                else if (!is1Checked)
                {
                    PopupMsg("Please select Items to be picked.");
                }
                else if (isValid && is1Checked)
                {

                    try
                    {
                        TransManager.BeginTransaction();

                        OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(Request.QueryString["vikatakavi"]));
                        if (orderheader != null)
                        {

                            Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.PO));

                            OrderHeader newOrder = new OrderHeader(0, seq.SqnceNo.ToString(), orderheader.QNDBOrderNo, DateTime.Now, null, orderheader.OrderTypeID,
                                 null, orderheader.CustomerReference, "", "", "",
                                 orderheader.IsBOM, this.CurrentWarehouseID, orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, Convert.ToInt32(SubOrderType.SubContractPO), null, null, orderheader.PONo, orderheader.PODocType);

                            if (orderheader.OrderLinesByOrderHeaderID.Count > 0)
                            {
                                foreach (OrderLine line in orderlines)
                                {
                                    for (int k = 0; k < orderheader.OrderLinesByOrderHeaderID.Count; k++)
                                    {
                                        if (Convert.ToInt64(line.ParentID) == orderheader.OrderLinesByOrderHeaderID[k].OrderLineID)
                                        {
                                            line.ProductSupplimentID = orderheader.OrderLinesByOrderHeaderID[k].ProductSupplimentID;
                                            line.Quantity = orderheader.OrderLinesByOrderHeaderID[k].Quantity;
                                            line.SubProductSupplimentID = orderheader.OrderLinesByOrderHeaderID[k].SubProductSupplimentID;
                                            line.SUOM = orderheader.OrderLinesByOrderHeaderID[k].SUOM;
                                            line.UpdatedDate = Globals.GetDate();
                                            line.ShipNo = orderheader.OrderLinesByOrderHeaderID[k].ShipNo;
                                            line.PONo = orderheader.OrderLinesByOrderHeaderID[k].PONo;
                                            line.ItemNoOfPO = orderheader.OrderLinesByOrderHeaderID[k].ItemNoOfPO;
                                            line.IsDelete = orderheader.OrderLinesByOrderHeaderID[k].IsDelete;
                                            line.ItemCat = orderheader.OrderLinesByOrderHeaderID[k].ItemCat;
                                            line.AccCategory = orderheader.OrderLinesByOrderHeaderID[k].AccCategory;
                                            line.StorageLoc = orderheader.OrderLinesByOrderHeaderID[k].StorageLoc;

                                        }
                                    }
                                }
                            }

                            newOrder.OrderLines = orderlines;
                            newOrder.Remarks = orderheader.Remarks;
                            orderheaderid = OrderHeader.InsertOrderHeader(newOrder);
                            seq.SqnceNo = (decimal)seq.SqnceNo + 1;
                            Sequenceno.UpdateSequenceno(seq);

                            //foreach (ProductTransaction trans in transList)
                            //{
                            //    trans.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                            //    trans.UpdatedDate = Globals.GetDate();
                            //    trans.OrderHeaderID = orderheader.OrderHeaderID;
                            //    trans.TransactionNo = seq.SqnceNo;

                            //    ProductTransaction.InsertProductTransaction(trans);
                            //}

                            if (OrderHeader.IsOrderCompleted(orderheader.OrderHeaderID))
                                OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.Completed), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                            //else
                            //    OrderHeader.UpdateOrderHeader(orderheader.OrderHeaderID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                        }

                        foreach (Inventory inv in createinventories)
                        {
                            Inventory.InsertInventory(inv);
                        }
                        foreach (ProductTransaction trans in issueTrans)
                        {
                            // Modified by Jay Chung(2011-3-28) for including OrderLineID in Product Transaction
                            WMSServiceProxy.AddProductTransaction(trans, Convert.ToInt32(Globals.LoggedinUserID()));
                            //ProductTransaction.InsertProductTransaction(trans);
                        }
                        foreach (Inventory inv in inventoryList)
                        {
                            int QtyTaken = Convert.ToInt32(inv.UpdatedBy);

                            Inventory.UpdateInventory(inv.LMID, -QtyTaken, 0, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                            // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                            ProductTransaction ProdTran = new ProductTransaction(0, inv.LMID, -1 * QtyTaken, Globals.GetDate(), inv.LocationID, null,
                              Convert.ToInt32(TransactionType.Stock_Issue), null, this.CurrentWarehouseID,
                              Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                            //ProdTran.OrderLineID = inv.OrderLineID;

                            WMSServiceProxy.AddProductTransaction(ProdTran, Convert.ToInt32(Globals.LoggedinUserID()));
                            //ProductTransaction.InsertProductTransaction(ProdTran);
                            // ------------------------------------------ End Modify ---------------------------------- //

                            //ProductTransaction.InsertProductTransaction(inv.LMID, -1 * QtyTaken, Globals.GetDate(), inv.LocationID, null,
                            //  Convert.ToInt32(TransactionType.Stock_Issue), null, this.CurrentWarehouseID,
                            //  Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);

                            inv.Quantity = QtyTaken;
                            inv.UpdatedBy = QtyTaken; // Convert.ToInt32(User.Identity.Name)
                        }


                        foreach (OrderLine order in orderlineList)
                        {
                            int ReqQty = 0;
                            foreach (DictionaryEntry item in orderReqQty)
                            {
                                if (item.Key.ToString() == order.OrderLineID.ToString())
                                    ReqQty = Convert.ToInt32(item.Value);
                            }
                            // added by raymond chiu on 2010-04-13 used in adding SubContract_GoodsReceive_LMIDLink1
                            string LMIDParent = "";
                            Int64 ParentID = 0;
                            int ParentQty = 0;
                            foreach (Inventory inv in createinventories)
                            {
                                if (inv.OrderLineID.ToString() == order.OrderLineID.ToString())
                                {
                                    LMIDParent = inv.LMID.ToString();
                                    ParentID = Convert.ToInt64(inv.ProductSupplimentID);
                                    ParentQty = Convert.ToInt32(inv.ReservedQuantity);
                                    break;
                                }
                            }

                            if (LMIDParent == "")
                            {
                                PopupMsg("Error: Please contract MIS!");
                                TransManager.RoleBackTransaction();
                                return;
                            }
                            //--------------------------------------------------------------------------------------
                            BOM.ListBOM beforeAltbomlist = SubContract.GetBOMsPOLevel1(long.Parse(order.OrderLineID.ToString()));
                            //ALTORDBOM.ListALTORDBOM bomlist = getAfterAltBomList(order.OrderLineID.ToString(), beforeAltbomlist);
                            //foreach (ALTORDBOM oBom in bomlist)
                            foreach (BOM oBom in beforeAltbomlist)
                            {
                                LMIDLink1.ListLMIDLink1 ListLMIDLink1 = new LMIDLink1.ListLMIDLink1();

                                StringBuilder lmidList = new StringBuilder();
                                //int ReqBomQty = ReqQty * oBom.Qty * oBom.AltQty;
                                //int UpdReqBomQty = ReqQty * oBom.Qty * oBom.AltQty;
                                //Int64 ProductID4Inv;
                                //if (oBom.AltProductID == null)
                                //    ProductID4Inv = oBom.ProductID;
                                //else
                                //    ProductID4Inv = Convert.ToInt64(oBom.AltProductID);
                                int ReqBomQty = ReqQty * oBom.Qty;
                                int UpdReqBomQty = ReqQty * oBom.Qty;
                                Int64 ProductID4Inv = oBom.ProductID; ;
                                SubContractSubProduct subContractUpdate = SubContractSubProduct.GetSubContractSubProductOrderLineByID(long.Parse(order.OrderLineID.ToString()), oBom.ProductID);

                                bool isFirstLMID = true;
                                if (subContractUpdate.OutSubProdDesc != null)
                                    if (subContractUpdate.OutSubProdDesc.Trim() != "")
                                        isFirstLMID = false;
                                for (int k = 0; k < inventoryList.Count; k++)
                                {
                                    if ((int)inventoryList[k].Quantity > 0 && (Int64)inventoryList[k].ProductSupplimentID == ProductID4Inv)
                                    {
                                        //added by raymond chiu on 2010-04-13 used in adding SubContract_GoodsReceive_LMIDLink1
                                        LMIDLink1 LMIDLink1 = new LMIDLink1();
                                        LMIDLink1.OrderHeaderID = Convert.ToInt64(subContractUpdate.OrderHeaderID);
                                        LMIDLink1.OrderLineID = Convert.ToInt64(subContractUpdate.OrderLineID);
                                        if (string.IsNullOrEmpty(subContractUpdate.PONo))
                                            LMIDLink1.PONo = null;
                                        else
                                            LMIDLink1.PONo = decimal.Parse(subContractUpdate.PONo);
                                        LMIDLink1.ItemNoOfPO = subContractUpdate.ItemNoOfPO;
                                        LMIDLink1.LMIDParent = LMIDParent;
                                        LMIDLink1.ParentID = ParentID;
                                        LMIDLink1.ParentQty = ParentQty;
                                        LMIDLink1.ChildID = oBom.ProductID;
                                        LMIDLink1.BomQty = oBom.Qty;
                                        //LMIDLink1.AltBomQty = oBom.AltQty;
                                        LMIDLink1.AltBomQty = 1;
                                        //-------------------------------------------------------------
                                        int QtyTaken = (int)inventoryList[k].Quantity;
                                        if (QtyTaken >= ReqBomQty)
                                        {
                                            if (isFirstLMID)
                                            {
                                                lmidList.Append(inventoryList[k].LMID + "#" + ReqBomQty.ToString());
                                                isFirstLMID = false;
                                            }
                                            else
                                            {
                                                lmidList.Append("$" + inventoryList[k].LMID + "#" + ReqBomQty.ToString());
                                            }

                                            QtyTaken = QtyTaken - ReqBomQty;
                                            inventoryList[k].Quantity = QtyTaken;
                                            //added by raymond chiu on 2010-04-13 used in adding SubContract_GoodsReceive_LMIDLink1
                                            LMIDLink1.AltChildID = null;
                                            LMIDLink1.LMIDAltChild = null;
                                            LMIDLink1.AltChildQty = null;
                                            LMIDLink1.LMIDChild = inventoryList[k].LMID.ToString();
                                            LMIDLink1.ChildQty = ReqBomQty;

                                            //if (oBom.AltProductID == null)
                                            //{
                                            //    LMIDLink1.AltChildID = null;
                                            //    LMIDLink1.LMIDAltChild = null;
                                            //    LMIDLink1.AltChildQty = null;
                                            //    LMIDLink1.LMIDChild = inventoryList[k].LMID.ToString();
                                            //    LMIDLink1.ChildQty = ReqBomQty;
                                            //}
                                            //else
                                            //{
                                            //    LMIDLink1.AltChildID = oBom.AltProductID;
                                            //    LMIDLink1.LMIDAltChild = inventoryList[k].LMID.ToString();
                                            //    LMIDLink1.AltChildQty = ReqBomQty;
                                            //    LMIDLink1.LMIDChild = null;
                                            //    LMIDLink1.ChildQty = null;
                                            //}
                                            k = inventoryList.Count;

                                            //---------------------------------------------------------------
                                        }
                                        else
                                        {
                                            if (isFirstLMID)
                                            {
                                                lmidList.Append(inventoryList[k].LMID + "#" + QtyTaken.ToString());
                                                isFirstLMID = false;
                                            }
                                            else
                                            {
                                                lmidList.Append("$" + inventoryList[k].LMID + "#" + QtyTaken.ToString());
                                            }

                                            ReqBomQty = ReqBomQty - QtyTaken;
                                            inventoryList[k].Quantity = 0;
                                            //added by raymond chiu on 2010-04-13 used in adding SubContract_GoodsReceive_LMIDLink1
                                            LMIDLink1.AltChildID = null;
                                            LMIDLink1.LMIDAltChild = null;
                                            LMIDLink1.AltChildQty = null;
                                            LMIDLink1.LMIDChild = inventoryList[k].LMID.ToString();
                                            LMIDLink1.ChildQty = QtyTaken;

                                            //if (oBom.AltProductID == null)
                                            //{
                                            //    LMIDLink1.AltChildID = null;
                                            //    LMIDLink1.LMIDAltChild = null;
                                            //    LMIDLink1.AltChildQty = null;
                                            //    LMIDLink1.LMIDChild = inventoryList[k].LMID.ToString();
                                            //    LMIDLink1.ChildQty = QtyTaken;
                                            //}
                                            //else
                                            //{
                                            //    LMIDLink1.AltChildID = oBom.AltProductID;
                                            //    LMIDLink1.LMIDAltChild = inventoryList[k].LMID.ToString();
                                            //    LMIDLink1.AltChildQty = QtyTaken;
                                            //    LMIDLink1.LMIDChild = null;
                                            //    LMIDLink1.ChildQty = null;
                                            //}
                                            //---------------------------------------------------------------
                                            if (ReqBomQty == 0)
                                                k = inventoryList.Count;

                                        }
                                        ListLMIDLink1.Add(LMIDLink1);
                                    }
                                }

                                subContractUpdate.SubProdRecIssueQty += UpdReqBomQty;
                                subContractUpdate.UpdateUser = Convert.ToInt32(User.Identity.Name);
                                subContractUpdate.UpdateDate = Globals.GetDate();
                                if (subContractUpdate.OutSubProdDesc == null)
                                    subContractUpdate.OutSubProdDesc = lmidList.ToString();
                                else
                                    subContractUpdate.OutSubProdDesc = subContractUpdate.OutSubProdDesc + lmidList.ToString();

                                //added by raymond chiu on 2010-04-13 used in adding SubContract_GoodsReceive_LMIDLink1
                                foreach (LMIDLink1 tmpLMIDLink1 in ListLMIDLink1)
                                {
                                    // insert data here
                                    LMIDLink1.InsertLMIDLink1(tmpLMIDLink1);
                                }
                                //-------------------------------------------------------

                                //SubContractSubProduct.UpdateSubContractSubProductOrderLine1(subContractUpdate.OrderLineID,
                                //    subContractUpdate.OrderHeaderID, subContractUpdate.PONo, subContractUpdate.ItemNoOfPO,
                                //    subContractUpdate.SubProductID, subContractUpdate.SubProdReqQty, subContractUpdate.SubProdRecQty,
                                //    subContractUpdate.OutSubProdDesc, subContractUpdate.CreateUser,
                                //    subContractUpdate.CreateDate, subContractUpdate.UpdateUser, subContractUpdate.UpdateDate,
                                //    subContractUpdate.IsActive, oBom.AltProductID, oBom.AltQty);

                                SubContractSubProduct.UpdateSubContractSubProductOrderLine1(subContractUpdate.OrderLineID,
                                    subContractUpdate.OrderHeaderID, subContractUpdate.PONo, subContractUpdate.ItemNoOfPO,
                                    subContractUpdate.SubProductID, subContractUpdate.SubProdReqQty, subContractUpdate.SubProdRecQty,
                                    subContractUpdate.OutSubProdDesc, subContractUpdate.CreateUser,
                                    subContractUpdate.CreateDate, subContractUpdate.UpdateUser, subContractUpdate.UpdateDate,
                                    subContractUpdate.IsActive, null, 1);

                                OrderLine order1 = OrderLine.GetOrderLineByID(long.Parse(subContractUpdate.OrderLineID.ToString()));
                                ProductSuppliment subprod = ProductSuppliment.GetProductSupplimentByID(long.Parse(ProductID4Inv.ToString()));
                                //(new SOMSWebService.Service()).wsProcessGoodsReceiptForComponentIssue(Convert.ToInt64(subContractUpdate.PONo),
                                //    subContractUpdate.OrderHeaderID, subContractUpdate.OrderLineID, Convert.ToInt64(subprod.ProductID), 
                                //    subprod.ProductSupplimentID, Convert.ToInt32(subContractUpdate.ItemNoOfPO), UpdReqBomQty, order1.StorageLoc);

                                DataRow dr = dtGRSubIssue.NewRow();
                                dr["ComponentCode"] = Convert.ToInt64(subprod.ProductID);
                                dr["ItemNoOfPO"] = order1.ItemNoOfPO;
                                dr["PONo"] = order1.PONo;
                                dr["OrderLineID"] = order1.OrderLineID;
                                dr["Quantity"] = UpdReqBomQty;
                                dr["StorageLoc"] = order1.StorageLoc;
                                dtGRSubIssue.Rows.Add(dr);
                                //OrderLine.InsertSAP_GoodsReceive_SubConIssue("541", long.Parse(subContractUpdate.PONo.ToString()), subContractUpdate.OrderHeaderID,
                                //    subContractUpdate.OrderLineID, long.Parse(subprod.ProductID.ToString()), subprod.ProductSupplimentID,
                                //    Convert.ToInt32(subContractUpdate.ItemNoOfPO), UpdReqBomQty, order1.StorageLoc, null);

                            }
                        }

                        dsGRSubIssue.Tables.Add(dtGRSubIssue);

                        foreach (DictionaryEntry item in ht)
                        {
                            Session["ManualPick2"] = null;
                            if (Session["ManualPick2#" + item.Key.ToString()] != null)
                            {
                                Session.Remove("ManualPick2#" + item.Key.ToString());
                            }
                        }

                        Session["WSSoList"] = null;
                        /////   scope.Complete();

                        Session["CurrentPickList"] = inventoryList;
                        ///// }

                        bool isChecked = false;
                        bool isQtyEntered = false;
                        isValid = true;
                        ErrMsg = "";

                        DataTable dt = GetWStable();

                        orderlines = new OrderLine.ListOrderLine();
                        Inventory.ListInventory inventories = new Inventory.ListInventory();
                        Inventory.ListInventory updateInvList = new Inventory.ListInventory();
                        ProductTransaction.ListProductTransaction ProductTrans = new ProductTransaction.ListProductTransaction();
                        SubContract.ListSubContract SubContractList = new SubContract.ListSubContract();
                        OrderLine.ListOrderLine splitOrderlines = new OrderLine.ListOrderLine();
                        LMIDLink2.ListLMIDLink2 ListTotalLMIDLink2 = new LMIDLink2.ListLMIDLink2();

                        if (gvwOrderLine.Rows.Count > 0)
                        {
                            foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                            {
                                if (gvrow.Enabled)
                                {
                                    gvrow.ForeColor = System.Drawing.Color.Black;
                                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked)
                                    {
                                        if (!isChecked)
                                            isChecked = true;
                                        if (((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value != "" && ((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value != "0")
                                        {
                                            if (!isQtyEntered)
                                                isQtyEntered = true;

                                            Int64 Orderlineid = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value.ToString());

                                            DropDownList ddlLoc = (DropDownList)gvrow.FindControl("ddlLocation");
                                            HiddenField ddlUOM = (HiddenField)gvrow.FindControl("hdnDefaultUOM");

                                            OrderLine orderline = OrderLine.GetOrderLineByID(Orderlineid);
                                            if (orderline.Status != OrderlineStatus.Unloaded.ToString())
                                            {
                                                isValid = false;
                                                gvrow.ForeColor = System.Drawing.Color.Red;
                                                gvrow.ToolTip = "It has been unloaded by another user.";
                                                ErrMsg = "It has been unloaded by another user.";
                                                PopupMsg(ErrMsg);
                                                return;
                                            }
                                            //OrderLine orderline = orderline1.Clone();
                                            int finalQty = 0;
                                            int subQty = (int)orderline.SubQuantity;
                                            orderline.SubQuantity = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value);
                                            if (orderline.SubQuantity == null)
                                                finalQty = 0;
                                            else
                                                finalQty = (int)orderline.SubQuantity;

                                            if (subQty > finalQty)
                                            {
                                                OrderLine splitOrderline = orderline.Clone();
                                                splitOrderline.PutAwayQuantity = 0;
                                                splitOrderline.QCQty = 0;
                                                splitOrderline.SubQuantity = subQty - finalQty;

                                                splitOrderlines.Add(splitOrderline);
                                            }

                                            if (String.IsNullOrEmpty(ddlUOM.Value) || ddlUOM.Value == "")
                                            {
                                                isValid = false;
                                                gvrow.ForeColor = System.Drawing.Color.Red;
                                                gvrow.ToolTip = "Please set UOM for this product before you process the transaction";

                                                ErrMsg = "Please set UOM before you process this transaction";
                                                break;
                                            }

                                            Int64 location = 0;

                                            if (ddlLoc.Items.Count > 0)
                                            {

                                                if (ddlLoc.SelectedValue == "")
                                                {
                                                    isValid = false;
                                                    ErrMsg = "No location found to putaway.";
                                                }
                                                else
                                                {
                                                    getLocation(orderline.ProductSupplimentBySubProductSupplimentID, Convert.ToInt32(ddlUOM.Value), (int)orderline.SubQuantity, out finalQty, out location, Convert.ToInt64(ddlLoc.SelectedValue) == 0, Convert.ToInt64(ddlLoc.SelectedValue), out ErrMsg);
                                                }
                                            }

                                            if (location == -1)
                                            {
                                                isValid = false;
                                                gvrow.ForeColor = System.Drawing.Color.Red;
                                                gvrow.ToolTip = ErrMsg;

                                                break;
                                            }
                                            OrderLine POOrderLine = OrderLine.GetOrderLineByID(Orderlineid);
                                            Inventory.ListInventory POInventorylist = Inventory.GetInventoriesOrderlineID(long.Parse(POOrderLine.ParentID.ToString()));

                                            SubContract subContractUpd = SubContract.GetSubContractOrderLineByID(long.Parse(POOrderLine.ParentID.ToString()));
                                            subContractUpd.UpdateUser = Globals.LoggedinUserID();
                                            LMIDLink2.ListLMIDLink2 ListLMIDLink2 = new LMIDLink2.ListLMIDLink2();

                                            if ((int)orderline.SubQuantity < finalQty)
                                            {
                                                isValid = false;
                                                gvrow.ForeColor = System.Drawing.Color.Red;
                                                gvrow.ToolTip = "Receiving Quantity can not be more than unloaded quantity.";
                                                ErrMsg = "Receiving Quantity can not be more than unloaded quantity.";
                                                break;
                                            }
                                            else
                                            {
                                                orderline.SubQuantity = finalQty;
                                                Int32 ReqQty = finalQty;
                                                foreach (Inventory inv in POInventorylist)
                                                {
                                                    if (ReqQty == 0)
                                                        break;
                                                    if (inv.ReservedQuantity >= ReqQty)
                                                    {
                                                        // added by raymond chiu on 2010-04-14 for used in SubContract_GoodsReceive_LMIDLink2
                                                        LMIDLink2 LMIDLink2 = new LMIDLink2();
                                                        LMIDLink2.OrderHeaderID = Convert.ToInt64(POOrderLine.OrderHeaderID);
                                                        LMIDLink2.OrderLineID = POOrderLine.OrderLineID;
                                                        LMIDLink2.PONo = POOrderLine.PONo;
                                                        LMIDLink2.ItemNoOfPO = POOrderLine.ItemNoOfPO;
                                                        LMIDLink2.LMIDChild = inv.LMID;
                                                        LMIDLink2.ChildID = Convert.ToInt64(inv.ProductSupplimentID);
                                                        LMIDLink2.ChildQty = ReqQty;
                                                        LMIDLink2.LMIDParent = "";
                                                        LMIDLink2.ParentID = 0;
                                                        LMIDLink2.ParentQty = 0;
                                                        ListLMIDLink2.Add(LMIDLink2);
                                                        //----------------------------------------------------------------------
                                                        inv.ReservedQuantity = inv.ReservedQuantity - ReqQty;
                                                        inv.Updatedate = DateTime.Now;
                                                        inv.UpdatedBy = Globals.LoggedinUserID();
                                                        updateInvList.Add(inv);

                                                        // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                                                        ProductTransaction ProdTran = new ProductTransaction(0, inv.LMID, -1 * ReqQty, Globals.GetDate(), inv.LocationID, null, Convert.ToInt32(TransactionType.Stock_Issue), POOrderLine.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                                        ProdTran.OrderLineID = LMIDLink2.OrderLineID;
                                                        ProductTrans.Add(ProdTran);
                                                        // --------------------------------- End Modify ----------------------------------- //
                                                        //ProductTrans.Add(new ProductTransaction(0, inv.LMID, -1 * ReqQty, Globals.GetDate(), inv.LocationID, null, Convert.ToInt32(TransactionType.Stock_Issue), POOrderLine.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));
                                                        if (subContractUpd != null)
                                                        {
                                                            subContractUpd.ProdRecQty += ReqQty;
                                                            if (subContractUpd.OutProdDesc != null && subContractUpd.OutProdDesc != "")
                                                                subContractUpd.OutProdDesc += "$" + inv.LMID.ToString() + "#" + ReqQty.ToString();
                                                            else
                                                                subContractUpd.OutProdDesc = inv.LMID.ToString() + "#" + ReqQty.ToString();
                                                        }
                                                        ReqQty = 0;
                                                        break;
                                                    }
                                                    else
                                                    {
                                                        if (inv.ReservedQuantity > 0)
                                                        {
                                                            // added by raymond chiu on 2010-04-14 for used in SubContract_GoodsReceive_LMIDLink2
                                                            LMIDLink2 LMIDLink2 = new LMIDLink2();
                                                            LMIDLink2.OrderHeaderID = Convert.ToInt64(POOrderLine.OrderHeaderID);
                                                            LMIDLink2.OrderLineID = POOrderLine.OrderLineID;
                                                            LMIDLink2.PONo = POOrderLine.PONo;
                                                            LMIDLink2.ItemNoOfPO = POOrderLine.ItemNoOfPO;
                                                            LMIDLink2.LMIDChild = inv.LMID;
                                                            LMIDLink2.ChildID = Convert.ToInt64(inv.ProductSupplimentID);
                                                            LMIDLink2.ChildQty = Convert.ToInt32(inv.ReservedQuantity);
                                                            LMIDLink2.LMIDParent = "";
                                                            LMIDLink2.ParentID = 0;
                                                            LMIDLink2.ParentQty = 0;
                                                            ListLMIDLink2.Add(LMIDLink2);
                                                            //----------------------------------------------------------------------

                                                            // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                                                            ProductTransaction ProdTran = new ProductTransaction(0, inv.LMID, -1 * ReqQty, Globals.GetDate(), inv.LocationID, null, Convert.ToInt32(TransactionType.Stock_Issue), POOrderLine.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                                            ProdTran.OrderLineID = LMIDLink2.OrderLineID;
                                                            ProductTrans.Add(ProdTran);
                                                            // --------------------------------- End Modify ----------------------------------- //
                                                            //ProductTrans.Add(new ProductTransaction(0, inv.LMID, -1 * inv.ReservedQuantity, Globals.GetDate(), inv.LocationID, null, Convert.ToInt32(TransactionType.Stock_Issue), POOrderLine.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));
                                                            if (subContractUpd != null)
                                                            {
                                                                subContractUpd.ProdRecQty += inv.ReservedQuantity;
                                                                if (subContractUpd.OutProdDesc != null && subContractUpd.OutProdDesc != "")
                                                                    subContractUpd.OutProdDesc += "$" + inv.LMID.ToString() + "#" + inv.ReservedQuantity.ToString();
                                                                else
                                                                    subContractUpd.OutProdDesc = inv.LMID.ToString() + "#" + inv.ReservedQuantity.ToString();
                                                            }
                                                            inv.Updatedate = DateTime.Now;
                                                            inv.UpdatedBy = Globals.LoggedinUserID();
                                                            ReqQty = (Int32)(ReqQty - inv.ReservedQuantity);
                                                            inv.ReservedQuantity = 0;
                                                            updateInvList.Add(inv);
                                                            if (ReqQty == 0)
                                                                break;
                                                        }
                                                    }
                                                    if (ReqQty == 0)
                                                        break;
                                                }
                                                if (ReqQty != 0)
                                                {
                                                    PopupMsg("Data Problem! Please call MIS!");
                                                    return;
                                                }
                                            }

                                            DropDownList ddlStock = (DropDownList)gvrow.FindControl("ddlStockType");
                                            DropDownList ddlSubStock = (DropDownList)gvrow.FindControl("ddlSubStockType");

                                            int? stocktype = null, subStocktype = null;
                                            if (ddlStock.SelectedValue != "")
                                                stocktype = Convert.ToInt32(ddlStock.SelectedValue);
                                            if (ddlSubStock.Items.Count > 0)
                                                if (ddlSubStock.SelectedValue != "")
                                                    subStocktype = Convert.ToInt32(ddlSubStock.SelectedValue);

                                            orderline.Status = OrderlineStatus.Received.ToString();
                                            orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                            orderline.UpdatedDate = Globals.GetDate();
                                            orderline.BatchNo = ((TextBox)gvrow.FindControl("txtBatchNo")).Text;
                                            orderline.LotNo = ((TextBox)gvrow.FindControl("txtLotNo")).Text;

                                            if (!String.IsNullOrEmpty(((TextBox)gvrow.FindControl("txtExpiryDate")).Text))
                                                orderline.Description = ((TextBox)gvrow.FindControl("txtExpiryDate")).Text;

                                            string LMID = Globals.GetUniqueKey();
                                            orderline.LMID1 = LMID;
                                            orderline.Remarks = ((HiddenField)gvrow.FindControl("hdnRemarks")).Value;
                                            //Int32 ParentQty = 0;
                                            //BOM tmpBom = BOM.GetBOMByID(long.Parse(orderline.SubProductSupplimentID.ToString()), long.Parse(orderline.ProductSupplimentID.ToString()));
                                            //if (tmpBom != null)
                                            //{
                                            //    double checkvalue = Convert.ToInt32(finalQty) * 1000000 / tmpBom.Qty;
                                            //    checkvalue = checkvalue * 0.000001;
                                            //    double check = checkvalue - ((Int32)(Convert.ToInt32(finalQty) / tmpBom.Qty));
                                            //    if (check != 0)
                                            //    {
                                            //        PopupMsg(orderline.ProductSupplimentBySubProductSupplimentID.DefaultLookUpText + " is incorrect in inputing sub quantity!Please correct");
                                            //        return;
                                            //    }
                                            //    ParentQty = (Int32)(finalQty / tmpBom.Qty);
                                            //}
                                            //else
                                            //{
                                            //    ParentQty = (Int32)(finalQty);

                                            //}

                                            // ProductSupplimentID cannot be null due to it is subcontract.
                                            orderline.SubProductSupplimentID = orderline.ProductSupplimentID;
                                            orderline.ProductSupplimentBySubProductSupplimentID = orderline.ProductSupplimentByProductSupplimentID;
                                            orderline.SubQuantity = finalQty;

                                            orderlines.Add(orderline);

                                            DataRow dr = dt.NewRow();
                                            dr[0] = orderline.OrderHeaderByOrderHeaderID.QNDBOrderNo;
                                            dr[1] = orderline.ProductSupplimentByProductSupplimentID.ProductID;
                                            dr[2] = orderline.ProductSupplimentBySubProductSupplimentID.ProductID;
                                            dr[3] = (int)orderline.SubQuantity;
                                            dt.Rows.Add(dr);
                                            //if (subContractUpd != null)
                                            //{
                                            //    subContractUpd.ProdRecQty += finalQty;
                                            //    if (subContractUpd.OutProdDesc != null && subContractUpd.OutProdDesc != "")
                                            //        subContractUpd.OutProdDesc += "$" + LMID.ToString() + "#" + finalQty.ToString();
                                            //    else
                                            //        subContractUpd.OutProdDesc = LMID.ToString() + "#" + finalQty.ToString();
                                            //}
                                            inventories.Add(new Inventory(LMID, orderline.ProductSupplimentID, 0, finalQty, orderline.ProductSupplimentByProductSupplimentID.StorageUOM,
                                                orderline.BatchNo, location, stocktype, subStocktype, Globals.GetDate(), InventoryStatus.Received_QCZone.ToString(), this.CurrentWarehouseID,
                                                Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, Convert.ToInt64(Session["AuditID"]), orderline.LotNo, null));
                                            foreach (LMIDLink2 temp in ListLMIDLink2)
                                            {
                                                temp.LMIDParent = LMID;
                                                temp.ParentID = Convert.ToInt64(orderline.ProductSupplimentID);
                                                temp.ParentQty = finalQty;
                                                ListTotalLMIDLink2.Add(temp);
                                            }
                                            // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                                            ProductTransaction ProdTran2 = new ProductTransaction(0, LMID, finalQty, Globals.GetDate(), null, location, Convert.ToInt32(TransactionType.Stock_Received), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                            ProdTran2.OrderLineID = orderline.OrderLineID;
                                            ProductTrans.Add(ProdTran2);
                                            // --------------------------------- End Modify ----------------------------------- //
                                            //ProductTrans.Add(new ProductTransaction(0, LMID, finalQty, Globals.GetDate(), null, location, Convert.ToInt32(TransactionType.Stock_Received), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

                                            SubContractList.Add(subContractUpd);
                                        }
                                        else
                                        {
                                            isQtyEntered = false;
                                            gvrow.ForeColor = System.Drawing.Color.Red;
                                            break;
                                        }
                                    }
                                }
                            }
                        }

                        if (!isValid)
                        {
                            PopupMsg(ErrMsg);
                        }
                        else if (!isChecked && !isQtyEntered)
                        {
                            PopupMsg("Please select the items to be Received.");
                        }
                        else if (isChecked && !isQtyEntered)
                        {
                            PopupMsg("Please enter quantity confirmation.");
                        }
                        else
                        {
                            bool isSuccess = true;
                            try
                            {
                                TransManager.BeginTransaction();

                                OrderHeader orderheader1 = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(Request.QueryString["vikatakavi"])).Clone();
                                //QI.WS.WMSWebService WMSWebService = new QI.WS.WMSWebService();

                                Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Putaway));

                                DataSet ds = new DataSet();
                                ds.Tables.Add(dt);

                                if (orderheader1 != null)
                                {
                                    //OrderHeader.ListOrderHeader po = OrderHeader.GetOrderHeaders(orderheader.QNDBOrderNo, orderheader.WarehouseSupplimentID);
                                    //if (po.Count > 0)
                                    //{
                                    int IsbCnt = 1;
                                    if (orderheader1.ISMCounter.HasValue)
                                        IsbCnt = Convert.ToInt32(orderheader1.ISMCounter) + 1;
                                    int ret = 0;
                                    if (Convert.ToInt32(orderheader1.SubOrderType) == Convert.ToInt32(SubOrderType.PO))
                                    {
                                        PopupMsg("You have chosen invalid PO");
                                        return;
                                        //WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                                        //ret = ws.wsStockIn(ConfigurationManager.AppSettings["ISMPass"].ToString(), orderheader.CustomerReference, String.Format("{0}/{1}", orderheader.QNDBOrderNo, orderheader.OrderNo + "/" + IsbCnt.ToString()), "", Convert.ToDateTime(orderheader.OrderDate), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds);
                                    }
                                    else if (Convert.ToInt32(orderheader1.SubOrderType) == Convert.ToInt32(SubOrderType.ShipmentReturn))
                                    {
                                        bool isWMSSO = false;
                                        if (!String.IsNullOrEmpty(orderheader1.CourierID))
                                            if (orderheader1.CourierID == "1")
                                                isWMSSO = true;


                                        if (!isWMSSO)
                                        {
                                            WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

                                            int TempRet = 1;
                                            foreach (OrderLine order in orderlines)
                                            {
                                                TempRet = WMSWebService.wsShipReturn(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToDecimal(order.ShipNo), order.ProductSupplimentBySubProductSupplimentID.ProductID, order.OrderHeaderByOrderHeaderID.Remarks, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());
                                            }
                                            if (TempRet != 0)
                                                if (ret == 0)
                                                    ret = TempRet;
                                        }
                                    }

                                    if (ret == 0)
                                    {
                                        //OrderHeader.UpdateOrderHeaderISMCounter(orderheader.OrderHeaderID);

                                        DataSet dsGRSub = new DataSet();
                                        DataTable dtGRSub = new DataTable();
                                        dtGRSub.Columns.Add("ItemOfNoPO", typeof(Int64));
                                        dtGRSub.Columns.Add("MaterialCodeFG", typeof(Int64));
                                        dtGRSub.Columns.Add("MaterialCodeComponent", typeof(Int64));
                                        dtGRSub.Columns.Add("OrderLineID", typeof(Int64));
                                        dtGRSub.Columns.Add("PONo", typeof(Int64));
                                        dtGRSub.Columns.Add("QuantityFG", typeof(decimal));
                                        dtGRSub.Columns.Add("QuantityComponent", typeof(decimal));
                                        dtGRSub.Columns.Add("StorageLoc", typeof(string));

                                        foreach (Inventory inv in inventories)
                                        {
                                            Inventory.InsertInventory(inv);
                                            // added by raymond chiu on 2010-02-22 for SAP Integration
                                            OrderLine orderline = OrderLine.GetOrderLineByID(long.Parse(inv.OrderLineID.ToString()));
                                            SubContract subcontractprod = SubContract.GetSubContractOrderLineByID(Convert.ToInt64(orderline.ParentID));
                                            ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(orderline.SubProductSupplimentID));
                                            SubContractSubProduct.ListSubContractSubProduct subcontractsubprod = SubContractSubProduct.GetSubContractSubProductOrderLinesOrderLineID(Convert.ToInt64(orderline.ParentID));
                                            foreach (SubContractSubProduct subproduct in subcontractsubprod)
                                            {
                                                int Qtyper = 0;
                                                if (subproduct.SubProdReqQty == 0)
                                                    Qtyper = 0;
                                                else
                                                    Qtyper = Convert.ToInt32(subcontractprod.ProdReqQty) / Convert.ToInt32(subproduct.SubProdReqQty);
                                                ProductSuppliment subprod = ProductSuppliment.GetProductSupplimentByID(long.Parse(subproduct.SubProductID.ToString()));

                                                DataRow dr = dtGRSub.NewRow();
                                                dr["ItemOfNoPO"] = Convert.ToInt64(orderline.ItemNoOfPO);
                                                dr["MaterialCodeFG"] = Convert.ToInt64(prod.ProductID);
                                                dr["MaterialCodeComponent"] = Convert.ToInt64(subprod.ProductID);
                                                dr["OrderLineID"] = orderline.OrderLineID;
                                                dr["PONo"] = orderline.PONo;
                                                dr["QuantityFG"] = inv.ReservedQuantity;
                                                dr["QuantityComponent"] = inv.ReservedQuantity * Qtyper;
                                                dr["StorageLoc"] = orderline.StorageLoc;
                                                dtGRSub.Rows.Add(dr);


                                                //(new SOMSWebService.Service()).wsProcessGoodsReceiptForSubContract(long.Parse(orderline.PONo.ToString()),
                                                //    orderline.OrderHeaderID, orderline.OrderLineID, long.Parse(prod.ProductID.ToString()), prod.ProductSupplimentID,
                                                //    Convert.ToInt32(orderline.ItemNoOfPO), inv.ReservedQuantity, orderline.StorageLoc,
                                                //    long.Parse(subprod.ProductID.ToString()), subprod.ProductSupplimentID, (long)Globals.LoggedinUserID());

                                                //OrderLine.InsertSAP_GoodsReceive_SubContractPO("102", "A01", "R01", long.Parse(orderline.PONo.ToString()),
                                                //    orderline.OrderHeaderID, orderline.OrderLineID, long.Parse(prod.ProductID.ToString()), prod.ProductSupplimentID,
                                                //    Convert.ToInt32(orderline.ItemNoOfPO), inv.ReservedQuantity, orderline.StorageLoc,
                                                //    long.Parse(subprod.ProductID.ToString()), subprod.ProductSupplimentID, null);
                                            }
                                            //-----------------------------------------------------------------------------------

                                        }

                                        dsGRSub.Tables.Add(dtGRSub);

                                        foreach (OrderLine order in orderlines)
                                        {
                                            OrderLine.UpdateOrderLine(order);
                                        }

                                        foreach (OrderLine splitOrderline in splitOrderlines)
                                        {
                                            OrderLine.InsertOrderLine(splitOrderline.OrderHeaderID, splitOrderline.ProductSupplimentID, splitOrderline.SubProductSupplimentID, splitOrderline.Quantity, splitOrderline.SubQuantity, splitOrderline.PutAwayQuantity, splitOrderline.SUOM,
                                            splitOrderline.BatchNo, splitOrderline.LineInfo, splitOrderline.Status, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), splitOrderline.ParentID, splitOrderline.Remarks, splitOrderline.ShipNo, splitOrderline.QCQty, splitOrderline.LotNo,
                                            splitOrderline.Description, splitOrderline.LMID, splitOrderline.LMID1, splitOrderline.PONo, splitOrderline.ItemNoOfPO, splitOrderline.IsDelete, splitOrderline.ItemCat, splitOrderline.AccCategory, splitOrderline.StorageLoc);

                                        }

                                        foreach (Inventory invupdate in updateInvList)
                                        {
                                            Inventory.UpdateInventory(invupdate);
                                        }
                                        foreach (SubContract subitem in SubContractList)
                                        {
                                            SubContract.UpdateSubContractOrderLine1(subitem.OrderLineID, subitem.OrderHeaderID,
                                                subitem.PONo, subitem.ItemNoOfPO, subitem.ProductID, subitem.ProdReqQty, subitem.ProdRecQty,
                        subitem.OutProdDesc, subitem.CreateUser, subitem.CreateDate, subitem.UpdateUser, subitem.UpdateDate, subitem.IsActive);
                                        }
                                        foreach (LMIDLink2 temp in ListTotalLMIDLink2)
                                        {
                                            // insert data here
                                            LMIDLink2.InsertLMIDLink2(2, temp);
                                        }

                                        foreach (ProductTransaction trans in ProductTrans)
                                        {
                                            trans.TransactionNo = seq.SqnceNo;

                                            // Modified by Jay Chung(2011-3-28) for including OrderLineID in Product Transaction
                                            WMSServiceProxy.AddProductTransaction(trans, Convert.ToInt32(Globals.LoggedinUserID()));
                                            //ProductTransaction.InsertProductTransaction(trans);
                                        }

                                        seq.SqnceNo = seq.SqnceNo + 1;
                                        Sequenceno.UpdateSequenceno(seq);

                                        orderheader1.OrderDate = Convert.ToDateTime(((TextBox)rptHeader.Items[0].FindControl("txtOrderDate")).Text);
                                        string docref = ((TextBox)rptHeader.Items[0].FindControl("txtDocumentReference")).Text;
                                        string extref = ((TextBox)rptHeader.Items[0].FindControl("txtExternalReference")).Text;
                                        string frwdref = ((TextBox)rptHeader.Items[0].FindControl("txtForwardOrderRef")).Text;
                                        orderheader1.DocumentReference = docref;
                                        orderheader1.ExternalReference = extref;
                                        orderheader1.ForwardOrderRef = frwdref;
                                        orderheader1.ISMCounter = IsbCnt;

                                        if (OrderHeader.IsOrderCompleted(Convert.ToInt64(orderheader1.OrderHeaderID), OrderlineStatus.Received))
                                        {
                                            if (rptHeader.Items.Count > 0)
                                            {
                                                //  OrderHeader.UpdateOrderHeader(Convert.ToInt64(orderheader.OrderHeaderID), Convert.ToByte(OrderStatus.Received), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                                orderheader1.Status = Convert.ToByte(OrderStatus.Received);
                                                orderheader1.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                                orderheader1.UpatedDate = Globals.GetDate();
                                            }
                                        }

                                        OrderHeader.UpdateOrderHeader(orderheader1);
                                    }
                                    else
                                        isSuccess = false;
                                    //this.PopupMsg(ret.ToString());
                                    //}
                                    //else
                                    //    isSuccess = false;
                                }
                                else
                                    isSuccess = false;

                                if (isSuccess)
                                {
                                    /////  scope.Complete();
                                    TransManager.CommitTransaction();

                                }
                            }
                            catch (Exception ex)
                            {
                                isSuccess = false;
                                PopupMsg(ex.Message);
                                TransManager.RoleBackTransaction();
                            }
                            ///}

                            if (isSuccess)
                            {
                                // Response.Redirect("PO2Receive.aspx?flag=11");

                                btnReceive.Text = "Print Receive Note";
                                gvwOrderLine.Enabled = false;
                                panelOrder.Enabled = false;

                                //btnReceive.OnClientClick = String.Format(@"parent.GetParentModelPopup1('Receive Note','<iframe src=""Incoming/ReceiveNote.aspx?vikatakavi={0}"" width=""100%"" height=""500px"" title=""Receive Note"" ></iframe>""'); return false; ", Request.QueryString["vikatakavi"].ToString());
                                btnReceive.OnClientClick = String.Format(@"window.open('../Reports/ReceiveNote.aspx?vikatakavi={0}', 'ReceiveNote{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString());
                                btnReceive.Font.Bold = false;


                                btnPutawayList.Visible = true;
                                //btnPutawayList.OnClientClick = String.Format(@"parent.GetParentModelPopup1('Putaway List','<iframe src=""Incoming/PutawayReceive.aspx?vikatakavi={0}"" width=""100%"" height=""500px"" title=""Receive Note"" ></iframe>""'); return false; ", Request.QueryString["vikatakavi"].ToString());
                                btnPutawayList.OnClientClick = String.Format(@"window.open('../Reports/PutawayReceive.aspx?vikatakavi={0}', 'PutawayReceive{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString());

                                btnLMID.Visible = true;
                                //btnLMID.OnClientClick = String.Format(@"parent.GetParentModelPopup1('Putaway LMID','<iframe src=""Incoming/PutawayReceiveLMID.aspx?vikatakavi={0}"" width=""100%"" height=""500px"" title=""Receive Note"" ></iframe>""'); return false; ", Request.QueryString["vikatakavi"].ToString());
                                btnLMID.OnClientClick = String.Format(@"window.open('../Reports/PutawayReceiveLMID.aspx?vikatakavi={0}', 'PutawayReceiveLMID{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString());

                                PopupMsg("Goods have been successfully received.");
                            }
                            else
                            {
                                PopupMsg("Goods not received, Error received from ISM Service.");
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        PopupMsg(ex.Message);
                        TransManager.RoleBackTransaction();
                        return;
                    }

                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx?flag=111\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);
                    //this.DivOrderLine.Visible = false;
                }

            }

        }



        protected void btnReceive_Click(object sender, EventArgs e)
        {
            bool isChecked = false;
            bool isQtyEntered = false;
            bool isValid = true;
            string ErrMsg = "";

            DataTable dt = GetWStable();

            OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();
            Inventory.ListInventory inventories = new Inventory.ListInventory();
            Inventory.ListInventory updateInvList = new Inventory.ListInventory();
            ProductTransaction.ListProductTransaction ProductTrans = new ProductTransaction.ListProductTransaction();
            SubContract.ListSubContract SubContractList = new SubContract.ListSubContract();
            OrderLine.ListOrderLine splitOrderlines = new OrderLine.ListOrderLine();
            LMIDLink2.ListLMIDLink2 ListTotalLMIDLink2 = new LMIDLink2.ListLMIDLink2();

            if (gvwOrderLine.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {
                    if (gvrow.Enabled)
                    {
                        gvrow.ForeColor = System.Drawing.Color.Black;
                        if (((CheckBox)gvrow.FindControl("chkCheck")).Checked)
                        {
                            if (!isChecked)
                                isChecked = true;
                            if (((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value != "" && ((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value != "0")
                            {
                                if (!isQtyEntered)
                                    isQtyEntered = true;

                                Int64 Orderlineid = Convert.ToInt64(gvwOrderLine.DataKeys[gvrow.RowIndex].Value.ToString());

                                DropDownList ddlLoc = (DropDownList)gvrow.FindControl("ddlLocation");
                                HiddenField ddlUOM = (HiddenField)gvrow.FindControl("hdnDefaultUOM");

                                OrderLine orderline = OrderLine.GetOrderLineByID(Orderlineid);
                                if (orderline.Status != OrderlineStatus.Unloaded.ToString())
                                {
                                    WSTracking.InsertWSTracking(orderline.OrderLineID, orderline.ShipNo.ToString(), DateTime.Now, "ERROR", "Invaild Status for subcon goods receive",
                                        Globals.LoggedinUserID(), string.Format("orderline.Status checking fail: {0}", orderline.Status));

                                    isValid = false;
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "It has been unloaded by another user.";
                                    ErrMsg = "It has been unloaded by another user.";
                                    PopupMsg(ErrMsg);
                                    return;
                                }
                                //OrderLine orderline = orderline1.Clone();
                                int finalQty = 0;
                                int subQty = (int)orderline.SubQuantity;
                                orderline.SubQuantity = Convert.ToInt32(((HiddenField)gvrow.FindControl("hdnReceiveQty")).Value);
                                if (orderline.SubQuantity == null)
                                    finalQty = 0;
                                else
                                    finalQty = (int)orderline.SubQuantity;

                                if (subQty > finalQty)
                                {
                                    OrderLine splitOrderline = orderline.Clone();
                                    splitOrderline.PutAwayQuantity = 0;
                                    splitOrderline.QCQty = 0;
                                    splitOrderline.SubQuantity = subQty - finalQty;

                                    splitOrderlines.Add(splitOrderline);
                                }

                                if (String.IsNullOrEmpty(ddlUOM.Value) || ddlUOM.Value == "")
                                {
                                    isValid = false;
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "Please set UOM for this product before you process the transaction";

                                    ErrMsg = "Please set UOM before you process this transaction";
                                    break;
                                }

                                Int64 location = 0;

                                if (ddlLoc.Items.Count > 0)
                                {

                                    if (ddlLoc.SelectedValue == "")
                                    {
                                        isValid = false;
                                        ErrMsg = "No location found to putaway.";
                                    }
                                    else
                                    {
                                        getLocation(orderline.ProductSupplimentBySubProductSupplimentID, Convert.ToInt32(ddlUOM.Value), (int)orderline.SubQuantity, out finalQty, out location, Convert.ToInt64(ddlLoc.SelectedValue) == 0, Convert.ToInt64(ddlLoc.SelectedValue), out ErrMsg);
                                    }
                                }

                                if (location == -1)
                                {
                                    isValid = false;
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = ErrMsg;

                                    break;
                                }
                                OrderLine POOrderLine = OrderLine.GetOrderLineByID(Orderlineid);
                                Inventory.ListInventory POInventorylist = Inventory.GetInventoriesOrderlineID(long.Parse(POOrderLine.ParentID.ToString()));
                                Int32 sumReservedQty = 0;

                                List<string> LMIDlist = new List<string>();
                                foreach (var item in POInventorylist)
                                {
                                    if (item.ReservedQuantity <= 0)
                                        LMIDlist.Add(item.LMID);
                                    sumReservedQty = sumReservedQty + item.ReservedQuantity.Value;
                                }
                                POInventorylist.RemoveAll(x => LMIDlist.Contains(x.LMID));
                                //Added by Steven on 2011.11.08 to calculate the quantity of inventories.

                                SubContract subContractUpd = SubContract.GetSubContractOrderLineByID(long.Parse(POOrderLine.ParentID.ToString()));
                                subContractUpd.UpdateUser = Globals.LoggedinUserID();
                                LMIDLink2.ListLMIDLink2 ListLMIDLink2 = new LMIDLink2.ListLMIDLink2();

                                if ((int)orderline.SubQuantity < finalQty)
                                {
                                    isValid = false;
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "Receiving Quantity can not be more than unloaded quantity.";
                                    ErrMsg = "Receiving Quantity can not be more than unloaded quantity.";
                                    break;
                                }
                                else if (sumReservedQty < finalQty)
                                {
                                    isValid = false;
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "Quantity in Inventories is not enough.";
                                    ErrMsg = "Quantity in Inventories is not enough.";
                                    break;
                                } //Comparison between sum of reserved quantity and request quantity, added by Steven on 2011.11.08.
                                else
                                {
                                    orderline.SubQuantity = finalQty;
                                    Int32 ReqQty = finalQty;
                                    foreach (Inventory inv in POInventorylist)
                                    {
                                        if (ReqQty == 0)
                                            break;
                                        if (inv.ReservedQuantity >= ReqQty)
                                        {
                                            // added by raymond chiu on 2010-04-14 for used in SubContract_GoodsReceive_LMIDLink2
                                            LMIDLink2 LMIDLink2 = new LMIDLink2();
                                            LMIDLink2.OrderHeaderID = Convert.ToInt64(POOrderLine.OrderHeaderID);
                                            LMIDLink2.OrderLineID = POOrderLine.OrderLineID;
                                            LMIDLink2.PONo = POOrderLine.PONo;
                                            LMIDLink2.ItemNoOfPO = POOrderLine.ItemNoOfPO;
                                            LMIDLink2.LMIDChild = inv.LMID;
                                            LMIDLink2.ChildID = Convert.ToInt64(inv.ProductSupplimentID);
                                            LMIDLink2.ChildQty = ReqQty;
                                            LMIDLink2.LMIDParent = "";
                                            LMIDLink2.ParentID = 0;
                                            LMIDLink2.ParentQty = 0;
                                            ListLMIDLink2.Add(LMIDLink2);
                                            //----------------------------------------------------------------------
                                            inv.ReservedQuantity = inv.ReservedQuantity - ReqQty;
                                            inv.Updatedate = DateTime.Now;
                                            inv.UpdatedBy = Globals.LoggedinUserID();
                                            updateInvList.Add(inv);

                                            // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                                            ProductTransaction ProdTran = new ProductTransaction(0, inv.LMID, -1 * ReqQty, Globals.GetDate(), inv.LocationID, null, Convert.ToInt32(TransactionType.Stock_Issue), POOrderLine.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                            ProdTran.OrderLineID = POOrderLine.OrderLineID;
                                            ProductTrans.Add(ProdTran);
                                            // ------------------------------------------- End Modify ---------------------------- //
                                            //ProductTrans.Add(new ProductTransaction(0, inv.LMID, -1 * ReqQty, Globals.GetDate(), inv.LocationID, null, Convert.ToInt32(TransactionType.Stock_Issue), POOrderLine.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));
                                            if (subContractUpd != null)
                                            {
                                                subContractUpd.ProdRecQty += ReqQty;
                                                if (subContractUpd.OutProdDesc != null && subContractUpd.OutProdDesc != "")
                                                    subContractUpd.OutProdDesc += "$" + inv.LMID.ToString() + "#" + ReqQty.ToString();
                                                else
                                                    subContractUpd.OutProdDesc = inv.LMID.ToString() + "#" + ReqQty.ToString();
                                            }
                                            ReqQty = 0;
                                            break;
                                        }
                                        else
                                        {
                                            if (inv.ReservedQuantity > 0)
                                            {
                                                // added by raymond chiu on 2010-04-14 for used in SubContract_GoodsReceive_LMIDLink2
                                                LMIDLink2 LMIDLink2 = new LMIDLink2();
                                                LMIDLink2.OrderHeaderID = Convert.ToInt64(POOrderLine.OrderHeaderID);
                                                LMIDLink2.OrderLineID = POOrderLine.OrderLineID;
                                                LMIDLink2.PONo = POOrderLine.PONo;
                                                LMIDLink2.ItemNoOfPO = POOrderLine.ItemNoOfPO;
                                                LMIDLink2.LMIDChild = inv.LMID;
                                                LMIDLink2.ChildID = Convert.ToInt64(inv.ProductSupplimentID);
                                                LMIDLink2.ChildQty = Convert.ToInt32(inv.ReservedQuantity);
                                                LMIDLink2.LMIDParent = "";
                                                LMIDLink2.ParentID = 0;
                                                LMIDLink2.ParentQty = 0;
                                                ListLMIDLink2.Add(LMIDLink2);
                                                //----------------------------------------------------------------------

                                                // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                                                ProductTransaction ProdTran = new ProductTransaction(0, inv.LMID, -1 * inv.ReservedQuantity, Globals.GetDate(), inv.LocationID, null, Convert.ToInt32(TransactionType.Stock_Issue), POOrderLine.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                                ProdTran.OrderLineID = POOrderLine.OrderLineID;
                                                ProductTrans.Add(ProdTran);
                                                // --------------------------------------- End Modify --------------------------------------- //
                                                //ProductTrans.Add(new ProductTransaction(0, inv.LMID, -1 * inv.ReservedQuantity, Globals.GetDate(), inv.LocationID, null, Convert.ToInt32(TransactionType.Stock_Issue), POOrderLine.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));
                                                if (subContractUpd != null)
                                                {
                                                    subContractUpd.ProdRecQty += inv.ReservedQuantity;
                                                    if (subContractUpd.OutProdDesc != null && subContractUpd.OutProdDesc != "")
                                                        subContractUpd.OutProdDesc += "$" + inv.LMID.ToString() + "#" + inv.ReservedQuantity.ToString();
                                                    else
                                                        subContractUpd.OutProdDesc = inv.LMID.ToString() + "#" + inv.ReservedQuantity.ToString();
                                                }
                                                inv.Updatedate = DateTime.Now;
                                                inv.UpdatedBy = Globals.LoggedinUserID();
                                                ReqQty = (Int32)(ReqQty - inv.ReservedQuantity);
                                                inv.ReservedQuantity = 0;
                                                updateInvList.Add(inv);
                                                if (ReqQty == 0)
                                                    break;
                                            }
                                        }
                                        if (ReqQty == 0)
                                            break;
                                    }
                                    if (ReqQty != 0)
                                    {
                                        PopupMsg("Data Problem! Please call MIS!");
                                        return;
                                    }
                                }

                                DropDownList ddlStock = (DropDownList)gvrow.FindControl("ddlStockType");
                                DropDownList ddlSubStock = (DropDownList)gvrow.FindControl("ddlSubStockType");

                                int? stocktype = null, subStocktype = null;
                                if (ddlStock.SelectedValue != "")
                                    stocktype = Convert.ToInt32(ddlStock.SelectedValue);
                                if (ddlSubStock.Items.Count > 0)
                                    if (ddlSubStock.SelectedValue != "")
                                        subStocktype = Convert.ToInt32(ddlSubStock.SelectedValue);

                                orderline.Status = OrderlineStatus.Received.ToString();
                                orderline.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                orderline.UpdatedDate = Globals.GetDate();
                                orderline.BatchNo = ((TextBox)gvrow.FindControl("txtBatchNo")).Text;
                                orderline.LotNo = ((TextBox)gvrow.FindControl("txtLotNo")).Text;

                                if (!String.IsNullOrEmpty(((TextBox)gvrow.FindControl("txtExpiryDate")).Text))
                                    orderline.Description = ((TextBox)gvrow.FindControl("txtExpiryDate")).Text;

                                string LMID = Globals.GetUniqueKey();
                                orderline.LMID1 = LMID;
                                orderline.Remarks = ((HiddenField)gvrow.FindControl("hdnRemarks")).Value;
                                //Int32 ParentQty = 0;
                                //BOM tmpBom = BOM.GetBOMByID(long.Parse(orderline.SubProductSupplimentID.ToString()), long.Parse(orderline.ProductSupplimentID.ToString()));
                                //if (tmpBom != null)
                                //{
                                //    double checkvalue = Convert.ToInt32(finalQty) * 1000000 / tmpBom.Qty;
                                //    checkvalue = checkvalue * 0.000001;
                                //    double check = checkvalue - ((Int32)(Convert.ToInt32(finalQty) / tmpBom.Qty));
                                //    if (check != 0)
                                //    {
                                //        PopupMsg(orderline.ProductSupplimentBySubProductSupplimentID.DefaultLookUpText + " is incorrect in inputing sub quantity!Please correct");
                                //        return;
                                //    }
                                //    ParentQty = (Int32)(finalQty / tmpBom.Qty);
                                //}
                                //else
                                //{
                                //    ParentQty = (Int32)(finalQty);

                                //}

                                // ProductSupplimentID cannot be null due to it is subcontract.
                                orderline.SubProductSupplimentID = orderline.ProductSupplimentID;
                                orderline.ProductSupplimentBySubProductSupplimentID = orderline.ProductSupplimentByProductSupplimentID;
                                orderline.SubQuantity = finalQty;

                                orderlines.Add(orderline);

                                DataRow dr = dt.NewRow();
                                dr[0] = orderline.OrderHeaderByOrderHeaderID.QNDBOrderNo;
                                dr[1] = orderline.ProductSupplimentByProductSupplimentID.ProductID;
                                dr[2] = orderline.ProductSupplimentBySubProductSupplimentID.ProductID;
                                dr[3] = (int)orderline.SubQuantity;
                                dt.Rows.Add(dr);
                                //if (subContractUpd != null)
                                //{
                                //    subContractUpd.ProdRecQty += finalQty;
                                //    if (subContractUpd.OutProdDesc != null && subContractUpd.OutProdDesc != "")
                                //        subContractUpd.OutProdDesc += "$" + LMID.ToString() + "#" + finalQty.ToString();
                                //    else
                                //        subContractUpd.OutProdDesc = LMID.ToString() + "#" + finalQty.ToString();
                                //}
                                inventories.Add(new Inventory(LMID, orderline.ProductSupplimentID, 0, finalQty, orderline.ProductSupplimentByProductSupplimentID.StorageUOM,
                                    orderline.BatchNo, location, stocktype, subStocktype, Globals.GetDate(), InventoryStatus.Received_QCZone.ToString(), this.CurrentWarehouseID,
                                    Convert.ToInt32(User.Identity.Name), Globals.GetDate(), orderline.OrderLineID, Convert.ToInt64(Session["AuditID"]), orderline.LotNo, null));
                                foreach (LMIDLink2 temp in ListLMIDLink2)
                                {
                                    temp.LMIDParent = LMID;
                                    temp.ParentID = Convert.ToInt64(orderline.ProductSupplimentID);
                                    temp.ParentQty = finalQty;
                                    ListTotalLMIDLink2.Add(temp);
                                }

                                // Modified by Jay Chung(2011-3-11) for including OrderLineID in Product Transaction
                                ProductTransaction ProdTran2 = new ProductTransaction(0, LMID, finalQty, Globals.GetDate(), null, location, Convert.ToInt32(TransactionType.Stock_Received), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null);
                                ProdTran2.OrderLineID = orderline.OrderLineID;
                                ProductTrans.Add(ProdTran2);
                                // ---------------------------------- End Modify ---------------------------------- //
                                //ProductTrans.Add(new ProductTransaction(0, LMID, finalQty, Globals.GetDate(), null, location, Convert.ToInt32(TransactionType.Stock_Received), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));

                                SubContractList.Add(subContractUpd);
                            }
                            else
                            {
                                isQtyEntered = false;
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                break;
                            }
                        }
                    }
                }
            }

            if (!isValid)
            {
                PopupMsg(ErrMsg);
            }
            else if (!isChecked && !isQtyEntered)
            {
                PopupMsg("Please select the items to be Received.");
            }
            else if (isChecked && !isQtyEntered)
            {
                PopupMsg("Please enter quantity confirmation.");
            }
            else
            {
                bool isSuccess = true;
                try
                {
                    TransManager.BeginTransaction();

                    OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(Convert.ToInt64(Request.QueryString["vikatakavi"])).Clone();
                    //QI.WS.WMSWebService WMSWebService = new QI.WS.WMSWebService();

                    Sequenceno seq = Sequenceno.GetSequencenoByID(Convert.ToInt32(TransactionNos.Putaway));

                    DataSet ds = new DataSet();
                    ds.Tables.Add(dt);

                    if (orderheader != null)
                    {
                        //OrderHeader.ListOrderHeader po = OrderHeader.GetOrderHeaders(orderheader.QNDBOrderNo, orderheader.WarehouseSupplimentID);
                        //if (po.Count > 0)
                        //{
                        int IsbCnt = 1;
                        if (orderheader.ISMCounter.HasValue)
                            IsbCnt = Convert.ToInt32(orderheader.ISMCounter) + 1;
                        int ret = 0;
                        if (Convert.ToInt32(orderheader.SubOrderType) == Convert.ToInt32(SubOrderType.PO))
                        {
                            PopupMsg("You have chosen invalid PO");
                            return;
                            //WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                            //ret = ws.wsStockIn(ConfigurationManager.AppSettings["ISMPass"].ToString(), orderheader.CustomerReference, String.Format("{0}/{1}", orderheader.QNDBOrderNo, orderheader.OrderNo + "/" + IsbCnt.ToString()), "", Convert.ToDateTime(orderheader.OrderDate), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds);
                        }
                        else if (Convert.ToInt32(orderheader.SubOrderType) == Convert.ToInt32(SubOrderType.ShipmentReturn))
                        {
                            bool isWMSSO = false;
                            if (!String.IsNullOrEmpty(orderheader.CourierID))
                                if (orderheader.CourierID == "1")
                                    isWMSSO = true;
                            

                            if (!isWMSSO)
                            {
                                WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                                
                                int TempRet = 1;
                                foreach (OrderLine order in orderlines)
                                {
                                    TempRet = WMSWebService.wsShipReturn(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToDecimal(order.ShipNo), order.ProductSupplimentBySubProductSupplimentID.ProductID, order.OrderHeaderByOrderHeaderID.Remarks, Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName());
                                }
                                if (TempRet != 0)
                                    if (ret == 0)
                                        ret = TempRet;
                            }
                        }

                        if (ret == 0)
                        {
                            //OrderHeader.UpdateOrderHeaderISMCounter(orderheader.OrderHeaderID);

                            DataSet dsGRSub = new DataSet();
                            DataTable dtGRSub = new DataTable();
                            dtGRSub.Columns.Add("ItemOfNoPO", typeof(Int64));
                            dtGRSub.Columns.Add("MaterialCodeFG", typeof(string));
                            dtGRSub.Columns.Add("MaterialCodeComponent", typeof(string));
                            dtGRSub.Columns.Add("OrderLineID", typeof(Int64));
                            dtGRSub.Columns.Add("PONo", typeof(Int64));
                            dtGRSub.Columns.Add("QuantityFG", typeof(decimal));
                            dtGRSub.Columns.Add("QuantityComponent", typeof(decimal));
                            dtGRSub.Columns.Add("StorageLoc", typeof(string));

                            foreach (Inventory inv in inventories)
                            {
                                Inventory.InsertInventory(inv);
                                // added by raymond chiu on 2010-02-22 for SAP Integration
                                OrderLine orderline = OrderLine.GetOrderLineByID(long.Parse(inv.OrderLineID.ToString()));
                                SubContract subcontractprod = SubContract.GetSubContractOrderLineByID(Convert.ToInt64(orderline.ParentID));
                                ProductSuppliment prod = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(orderline.SubProductSupplimentID));
                                SubContractSubProduct.ListSubContractSubProduct subcontractsubprod = SubContractSubProduct.GetSubContractSubProductOrderLinesOrderLineID(Convert.ToInt64(orderline.ParentID));
                                foreach (SubContractSubProduct subproduct in subcontractsubprod)
                                {
                                    int Qtyper = 0;
                                    if (subproduct.SubProdReqQty == 0)
                                        Qtyper = 0;
                                    else
                                        Qtyper = Convert.ToInt32(subproduct.SubProdReqQty) / Convert.ToInt32(subcontractprod.ProdReqQty);
                                    ProductSuppliment subprod = ProductSuppliment.GetProductSupplimentByID(long.Parse(subproduct.SubProductID.ToString()));

                                    DataRow dr = dtGRSub.NewRow();
                                    dr["ItemOfNoPO"] = Convert.ToInt64(orderline.ItemNoOfPO);
                                    dr["MaterialCodeFG"] = prod.ProductID.ToString().Trim();
                                    dr["MaterialCodeComponent"] = subprod.ProductID.ToString().Trim();
                                    dr["OrderLineID"] = orderline.OrderLineID;
                                    dr["PONo"] = orderline.PONo;
                                    dr["QuantityFG"] = inv.ReservedQuantity;
                                    dr["QuantityComponent"] = inv.ReservedQuantity * Qtyper;
                                    dr["StorageLoc"] = orderline.StorageLoc;
                                    dtGRSub.Rows.Add(dr);


                                    //(new SOMSWebService.Service()).wsProcessGoodsReceiptForSubContract(long.Parse(orderline.PONo.ToString()),
                                    //    orderline.OrderHeaderID, orderline.OrderLineID, long.Parse(prod.ProductID.ToString()), prod.ProductSupplimentID,
                                    //    Convert.ToInt32(orderline.ItemNoOfPO), inv.ReservedQuantity, orderline.StorageLoc,
                                    //    long.Parse(subprod.ProductID.ToString()), subprod.ProductSupplimentID, (long)Globals.LoggedinUserID());

                                    //OrderLine.InsertSAP_GoodsReceive_SubContractPO("102", "A01", "R01", long.Parse(orderline.PONo.ToString()),
                                    //    orderline.OrderHeaderID, orderline.OrderLineID, long.Parse(prod.ProductID.ToString()), prod.ProductSupplimentID,
                                    //    Convert.ToInt32(orderline.ItemNoOfPO), inv.ReservedQuantity, orderline.StorageLoc,
                                    //    long.Parse(subprod.ProductID.ToString()), subprod.ProductSupplimentID, null);
                                }
                                //-----------------------------------------------------------------------------------

                            }

                            dsGRSub.Tables.Add(dtGRSub);
                            try
                            {
                                DataSet QNDS = new DataSet();
                                SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                                if (dsGRSub.Tables[0].Rows.Count > 0)
                                {
                                    QNDS = wsSoms.wsProcessGR(ConfigurationManager.AppSettings["SOMSPass"].ToString(), 101, dsGRSub, Convert.ToInt64(Globals.LoggedinUserID()));
                                    base.errorlogofSOMS(QNDS);
                                }
                            }
                            catch (Exception ex)
                            {
                                PopupMsg(ex.Message);
                                base.ExceptionError(ex);
                            }

                            foreach (OrderLine order in orderlines)
                            {
                                OrderLine.UpdateOrderLine(order);
                            }

                            foreach (OrderLine splitOrderline in splitOrderlines)
                            {
                                OrderLine.InsertOrderLine(splitOrderline.OrderHeaderID, splitOrderline.ProductSupplimentID, splitOrderline.SubProductSupplimentID, splitOrderline.Quantity, splitOrderline.SubQuantity, splitOrderline.PutAwayQuantity, splitOrderline.SUOM,
                                splitOrderline.BatchNo, splitOrderline.LineInfo, splitOrderline.Status, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), splitOrderline.ParentID, splitOrderline.Remarks, splitOrderline.ShipNo, splitOrderline.QCQty, splitOrderline.LotNo,
                                splitOrderline.Description, splitOrderline.LMID, splitOrderline.LMID1, splitOrderline.PONo, splitOrderline.ItemNoOfPO, splitOrderline.IsDelete, splitOrderline.ItemCat, splitOrderline.AccCategory, splitOrderline.StorageLoc);

                            }

                            foreach (Inventory invupdate in updateInvList)
                            {
                                Inventory.UpdateInventory(invupdate);
                            }
                            foreach (SubContract subitem in SubContractList)
                            {
                                SubContract.UpdateSubContractOrderLine1(subitem.OrderLineID, subitem.OrderHeaderID,
                                    subitem.PONo, subitem.ItemNoOfPO, subitem.ProductID, subitem.ProdReqQty, subitem.ProdRecQty,
            subitem.OutProdDesc, subitem.CreateUser, subitem.CreateDate, subitem.UpdateUser, subitem.UpdateDate, subitem.IsActive);
                            }
                            foreach (LMIDLink2 temp in ListTotalLMIDLink2)
                            {
                                // insert data here
                                LMIDLink2.InsertLMIDLink2(2, temp);
                            }

                            foreach (ProductTransaction trans in ProductTrans)
                            {
                                trans.TransactionNo = seq.SqnceNo;

                                // Modified by Jay Chung(2011-3-28) for including OrderLineID in Product Transaction
                                WMSServiceProxy.AddProductTransaction(trans, Convert.ToInt32(Globals.LoggedinUserID()));
                                //ProductTransaction.InsertProductTransaction(trans);
                            }

                            seq.SqnceNo = seq.SqnceNo + 1;
                            Sequenceno.UpdateSequenceno(seq);

                            orderheader.OrderDate = Convert.ToDateTime(((TextBox)rptHeader.Items[0].FindControl("txtOrderDate")).Text);
                            string docref = ((TextBox)rptHeader.Items[0].FindControl("txtDocumentReference")).Text;
                            string extref = ((TextBox)rptHeader.Items[0].FindControl("txtExternalReference")).Text;
                            string frwdref = ((TextBox)rptHeader.Items[0].FindControl("txtForwardOrderRef")).Text;
                            orderheader.DocumentReference = docref;
                            orderheader.ExternalReference = extref;
                            orderheader.ForwardOrderRef = frwdref;
                            orderheader.ISMCounter = IsbCnt;

                            if (OrderHeader.IsOrderCompleted(Convert.ToInt64(orderheader.OrderHeaderID), OrderlineStatus.Received))
                            {
                                if (rptHeader.Items.Count > 0)
                                {
                                    //  OrderHeader.UpdateOrderHeader(Convert.ToInt64(orderheader.OrderHeaderID), Convert.ToByte(OrderStatus.Received), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                    orderheader.Status = Convert.ToByte(OrderStatus.Received);
                                    orderheader.UpdatedBy = Convert.ToInt32(User.Identity.Name);
                                    orderheader.UpatedDate = Globals.GetDate();
                                }
                            }

                            OrderHeader.UpdateOrderHeader(orderheader);
                        }
                        else
                            isSuccess = false;
                        //this.PopupMsg(ret.ToString());
                        //}
                        //else
                        //    isSuccess = false;
                    }
                    else
                        isSuccess = false;

                    if (isSuccess)
                    {
                        /////  scope.Complete();
                        TransManager.CommitTransaction();

                    }
                }
                catch (Exception ex)
                {
                    isSuccess = false;
                    PopupMsg(ex.Message);
                    TransManager.RoleBackTransaction();
                }
                ///}

                if (isSuccess)
                {
                    // Response.Redirect("PO2Receive.aspx?flag=11");

                    btnReceive.Text = "Print Receive Note";
                    gvwOrderLine.Enabled = false;
                    panelOrder.Enabled = false;

                    //btnReceive.OnClientClick = String.Format(@"parent.GetParentModelPopup1('Receive Note','<iframe src=""Incoming/ReceiveNote.aspx?vikatakavi={0}"" width=""100%"" height=""500px"" title=""Receive Note"" ></iframe>""'); return false; ", Request.QueryString["vikatakavi"].ToString());
                    btnReceive.OnClientClick = String.Format(@"window.open('../Reports/ReceiveNote.aspx?vikatakavi={0}', 'ReceiveNote{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString());
                    btnReceive.Font.Bold = false;


                    btnPutawayList.Visible = true;
                    //btnPutawayList.OnClientClick = String.Format(@"parent.GetParentModelPopup1('Putaway List','<iframe src=""Incoming/PutawayReceive.aspx?vikatakavi={0}"" width=""100%"" height=""500px"" title=""Receive Note"" ></iframe>""'); return false; ", Request.QueryString["vikatakavi"].ToString());
                    btnPutawayList.OnClientClick = String.Format(@"window.open('../Reports/PutawayReceive.aspx?vikatakavi={0}', 'PutawayReceive{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString());

                    btnLMID.Visible = true;
                    //btnLMID.OnClientClick = String.Format(@"parent.GetParentModelPopup1('Putaway LMID','<iframe src=""Incoming/PutawayReceiveLMID.aspx?vikatakavi={0}"" width=""100%"" height=""500px"" title=""Receive Note"" ></iframe>""'); return false; ", Request.QueryString["vikatakavi"].ToString());
                    btnLMID.OnClientClick = String.Format(@"window.open('../Reports/PutawayReceiveLMID.aspx?vikatakavi={0}', 'PutawayReceiveLMID{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');return false;", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString());

                    PopupMsg("Goods have been successfully received.");
                }
                else
                {
                    PopupMsg("Goods not received, Error received from ISM Service.");
                }
            }



        }

        private DataTable GetWStable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("PONo");
            dt.Columns.Add("ProdCode");
            dt.Columns.Add("SubProdCode");
            dt.Columns.Add("SubProdQuantity");
            return dt;
        }

        private void getLocation(ProductSuppliment product, int UOM, int Qty, out int finalQty, out Int64 location, bool isAutoLocation, Int64 selectedLocation, out string ErrMsg)
        {
            decimal PL = 0;
            decimal PW = 0;
            decimal PH = 0;
            ErrMsg = "";
            int _productMultiple = 1;

            #region Select UOM and Product Multiple

            bool isUOMfound = false;
            if (product.UOM.HasValue)
            {
                if (product.UOM.ToString() == UOM.ToString())
                {
                    _productMultiple = 1;
                    isUOMfound = true;

                    PL = product.Length.HasValue ? (decimal)product.Length : 0;
                    PW = product.Width.HasValue ? (decimal)product.Width : 0;
                    PH = product.Height.HasValue ? (decimal)product.Height : 0;
                }

                if (product.SUOM1.HasValue)
                {
                    if (isUOMfound)
                        if (product.Factor1.HasValue)
                            _productMultiple = _productMultiple * Convert.ToInt32(product.Factor1);

                    if (product.SUOM1.ToString() == UOM.ToString())
                    {
                        isUOMfound = true;

                        PL = product.Length1.HasValue ? (decimal)product.Length1 : 0;
                        PW = product.Width1.HasValue ? (decimal)product.Width1 : 0;
                        PH = product.Height1.HasValue ? (decimal)product.Height1 : 0;
                    }


                    if (product.SUOM2.HasValue)
                    {
                        if (isUOMfound)
                            if (product.Factor2.HasValue)
                                _productMultiple = _productMultiple * Convert.ToInt32(product.Factor2);


                        if (product.SUOM2.ToString() == UOM.ToString())
                        {
                            isUOMfound = true;

                            PL = product.Length2.HasValue ? (decimal)product.Length2 : 0;
                            PW = product.Width2.HasValue ? (decimal)product.Width2 : 0;
                            PH = product.Height2.HasValue ? (decimal)product.Height2 : 0;
                        }

                        if (product.SUOM3.HasValue)
                        {
                            if (isUOMfound)
                                if (product.Factor3.HasValue)
                                    _productMultiple = _productMultiple * Convert.ToInt32(product.Factor3);

                            if (product.SUOM3.ToString() == UOM.ToString())
                            {
                                isUOMfound = true;

                                PL = product.Length3.HasValue ? (decimal)product.Length3 : 0;
                                PW = product.Width3.HasValue ? (decimal)product.Width3 : 0;
                                PH = product.Height3.HasValue ? (decimal)product.Height3 : 0;
                            }

                        }
                    }
                }
            }

            #endregion

            finalQty = _productMultiple * Qty;
            if (isAutoLocation)
            {
                location = Location.GetLocationWithSpecifiedSpace(Convert.ToInt32(Qty), PH, PW, PL, this.CurrentWarehouseID);
                if (location == -1)
                    ErrMsg = "Location is not available to place the product.";
            }
            else
            {
                Location _location = Location.GetLocationByID(selectedLocation);
                if (_location != null)
                {
                    if ((decimal)_location.Height < PH || (decimal)_location.Width < PW || (decimal)_location.Length < PL)
                    {
                        location = -1;
                        ErrMsg = "Product can not fit in the selected location.";
                    }
                    else if (_location.AvailSpaceDB < (PH * PW * PL * Qty))
                    {
                        location = -1;
                        ErrMsg = "Product can not fit in the selected location.";
                    }
                    else
                    {
                        location = selectedLocation;
                    }
                }
                else
                {
                    location = -1;
                    ErrMsg = "Selected Location not available.";
                }
            }

        }


        protected void btnAdd_Click(object sender, EventArgs e)
        {
            // Context.Response.Redirect("PO2Receive.aspx");
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (ddlSearch.SelectedValue == "Supplier")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, null, null, ddlSuppliers.SelectedValue, null, null, null, null, null, "Trans");
            else if (ddlSearch.SelectedValue == "PO No")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, txtSearch.Text, null, null, null, null, null, null, null, "Trans");
            else if (ddlSearch.SelectedValue == "Transaction ID")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, null, txtSearch.Text, null, null, null, null, null, null, "Trans");
            else if (ddlSearch.SelectedValue == "Document Ref")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, null, null, null, txtSearch.Text, null, null, null, null, "Trans");
            else if (ddlSearch.SelectedValue == "External Ref")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, null, null, null, null, txtSearch.Text, null, null, null, "Trans");
            else if (ddlSearch.SelectedValue == "AWB No")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, null, null, null, null, null, txtSearch.Text, null, null, "Trans");
            else if (ddlSearch.SelectedValue == "Batch No")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, null, null, null, null, null, null, txtSearch.Text, null, "Trans");
            else if (ddlSearch.SelectedValue == "Lot No")
                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), null, null, null, null, null, null, null, null, null, txtSearch.Text, "Trans");


            else if (ddlSearch.SelectedValue == "Receive Date")
            {
                DateTime fromDate = Convert.ToDateTime(txtSearch.Text);
                DateTime toDate = fromDate.AddDays(1).AddMinutes(-1);

                gvwOrderHeader.DataSource = OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.In_Storage_Location), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), fromDate, toDate, null, null, null, null, null, null, null, null, "Trans");
            }
            gvwOrderHeader.DataBind();

            if (gvwOrderHeader.Rows.Count > 0)
            {
                PanelGrid.Visible = true;

            }
            else
            {
                PanelGrid.Visible = false;
                PopupMsg("No records found.");
            }

            btnReceive.Visible = false;
            ChangeSearch();
        }

        protected void ddlSearch_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlSuppliers.SelectedValue = "";
            ChangeSearch();
        }

        private void ChangeSearch()
        {
            if (ddlSearch.SelectedValue == "Supplier")
            {
                ddlSuppliers.Visible = true;
                if (ddlSuppliers.Items.Count < 2)
                {
                    Supplier.ListSupplier suppliers = Supplier.GetSuppliers();
                    ddlSuppliers.DataSource = suppliers;
                    ddlSuppliers.DataBind();
                }
                txtSearch.Visible = false;
                imgOrderDate.Visible = false;
                cvOrderDate.Enabled = false;
                calOrderDate.Enabled = false;
                rfvSuppliers.Enabled = true;
                rfvSearch.Enabled = false;
                cvOrderDate.Enabled = false;

            }
            else if (ddlSearch.SelectedValue == "Receive Date")
            {
                ddlSuppliers.Visible = false;
                txtSearch.Visible = true;
                imgOrderDate.Visible = true;
                cvOrderDate.Enabled = true;
                calOrderDate.Enabled = true;
                rfvSuppliers.Enabled = false;
                rfvSearch.Enabled = true;
                cvOrderDate.Enabled = true;
            }
            else
            {

                txtSearch.Visible = true;
                rfvSearch.Enabled = true;
                ddlSuppliers.Visible = false;
                imgOrderDate.Visible = false;
                cvOrderDate.Enabled = false;
                calOrderDate.Enabled = false;
                rfvSuppliers.Enabled = false;
                cvOrderDate.Enabled = false;
            }
        }

        protected void gvwOrderHeader_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect("SubContractPOReceiveN.aspx?vikatakavi=" + gvwOrderHeader.DataKeys[gvwOrderHeader.SelectedIndex].Value.ToString(), true);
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

        // Added by Jay Chung(2011-3-15)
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
    }
}