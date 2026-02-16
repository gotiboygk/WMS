using System;
using System.Linq;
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
using System.IO;
using QI.WS;
using QI.BLL.WMS;
using QI;
using Microsoft.Web.Services3.Security.Tokens;
using System.Data.SqlTypes;

namespace QI.UI.Admin
{
    public partial class Admin_Incoming_POReturnList : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
            SetForm();

            if (Page.IsPostBack)
                return;

            btnGo.Visible = this.IsInRole(Modules.Search_PO, AccessLevel.WriteAccess);
            gvwPO.Visible = false;
            gvwStockMovement.Visible = false;
            lblISMHeader.Visible = false;
            //btnReceive.Visible = false;


            OrderHeader.ListOrderHeader orders = new OrderHeader.ListOrderHeader();

            //orders.AddRange(OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.StockTransferIn), null, null, null, null, null, null, null, null));
            orders.AddRange(OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.ShipmentReturn), null, null, null, null, null, null, null, null, "Trans"));

            OrderLine.ListOrderLine wmsorderlines = new OrderLine.ListOrderLine();

            foreach (OrderHeader order in orders)
            {
                wmsorderlines.AddRange(order.OrderLinesByOrderHeaderID);
            }
            gvwOrderHeader.DataSource = wmsorderlines;
            gvwOrderHeader.DataBind();

            panalWMSPOS.Visible = orders.Count > 0;

            if (Request.QueryString["flag"] != null)
            {
                if (Request.QueryString["flag"].ToString() == "11")
                {
                    PopupMsg("Item/s successfully returned.");
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popReceing", String.Format(@"setTimeout('parent.DeletAndCreateTab(""Putaway"",""Incoming/ReceiveGoods.aspx?flag=11&vikatakavi={0}"");',1000);", Request.QueryString["vikatakavi"].ToString()), true);
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "popPrintPickList", String.Format(@"parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx?flag=111\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>');"), true);
                    //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "getPOPunloadlist", String.Format(@"window.open('../Reports/UnloadList.aspx?vikatakavi={0}', 'UnloadList{1}', 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');", Request.QueryString["vikatakavi"].ToString(), Request.QueryString["vikatakavi"].ToString()), true);
                }
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwStockMovement.Rows.Count > 0)
            {
                // GridViewExportUtil.Export("Stock Count", gvwStockMovement);
            }
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            var orderno = txtOrderNo.Text.Trim();
            var supplier = GetDropDownListValue(ddlSuppliers);
            long? prodSuppID = string.IsNullOrEmpty(GetDropDownListValue(ddlProductCode)) ? (long?)null : Convert.ToInt64(GetDropDownListValue(ddlProductCode));
            DateTime dtFrom = string.IsNullOrEmpty(txtFromDate.Text) ? SqlDateTime.MinValue.Value : DateTime.Parse(txtFromDate.Text);
            DateTime dtTO = string.IsNullOrEmpty(txtToDate.Text) ? DateTime.Today.Date.AddDays(1) : DateTime.Parse(txtToDate.Text);


            GetDataFromWebservice(orderno, prodSuppID, supplier, dtFrom, dtTO);
        }

        private void GetDataFromWebservice(string orderno, long? prodSuppID, string supplier, DateTime from, DateTime to)
        {    // commented the wsGetPO by raymond chiu on 2010-03-11
            //DataSet ds = null;

            //WMSWebService wmsservice = new WMSWebService();

            //try
            //{
            //    ds = wmsservice.wsGetPO(ConfigurationManager.AppSettings["ISMPass"].ToString(), Supplier, from.ToString("yyyy-MM-dd"), to.ToString("yyyy-MM-dd"), ProductCode, Convert.ToInt32(OrderType.PO));
            //}
            //catch
            //{
            //}

            //gvwPO.Visible = false;
            ////btnReceive.Visible = false;
            //gvwStockMovement.Visible = true;
            //lblISMHeader.Visible = true;
            //if (ds != null)
            //{
            //    ds.Tables[0].DefaultView.Sort = "PONo ASC";
            //    gvwStockMovement.DataSource = ds.Tables[0];
            //    gvwStockMovement.DataBind();
            //}
            //PopupMsg(prodSuppID.Value.ToString());

            OrderHeader.ListOrderHeader orders = new OrderHeader.ListOrderHeader();

            var oheaders = OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(OrderType.ReturnPO),
                Convert.ToInt32(SubOrderType.ReturnPO), from, to, orderno, null, supplier, null, null, null, "Trans");

            if (oheaders != null)
                orders.AddRange(oheaders);

            OrderLine.ListOrderLine wmsorderlines = new OrderLine.ListOrderLine();

            foreach (OrderHeader order in orders)
            {
                if (prodSuppID.HasValue && order.OrderLinesByOrderHeaderID.Count(t => t.SubProductSupplimentID == prodSuppID.Value) == 0)
                    continue;

                foreach (OrderLine orderline in order.OrderLinesByOrderHeaderID)
                {
                    orderline.OrderHeaderByOrderHeaderID = order;
                    wmsorderlines.Add(orderline);
                }

            }
            gvwOrderHeader.DataSource = wmsorderlines;
            gvwOrderHeader.DataBind();

            panalWMSPOS.Visible = orders.Count > 0;
            if (orders.Count == 0 || wmsorderlines.Count == 0)
                PopupMsg("No Record Selected.");
        }

        protected void gvwUser_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        protected void gvwUser_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        string pono = "";
        protected void gvwStockMovement_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Button btn = (Button)e.Row.FindControl("btnSelect");
                btn.Visible = this.IsInRole(Modules.Search_PO, AccessLevel.WriteAccess);
                if (btn.Visible)
                {
                    if (pono == DataBinder.Eval(e.Row.DataItem, "PONo").ToString())
                        btn.Visible = false;
                    else
                        pono = DataBinder.Eval(e.Row.DataItem, "PONo").ToString();
                }

            }
        }
        protected void gvwStockMovement_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int selectedIndex = gvwStockMovement.SelectedIndex;
                GridViewRow gvrRow = gvwStockMovement.Rows[selectedIndex];
                bool isBOM = false;
                pono = gvrRow.Cells[1].Text;
                string ErrorMsg = "";


                OrderHeader.ListOrderHeader ordres = OrderHeader.GetOrderHeaders(pono, null);
                if (ordres.Count > 0)
                {
                    Response.Redirect("POReturnedN.aspx?vikatakavi=" + ordres[0].OrderHeaderID.ToString(), true);
                }

                // to hold different Main products
                Hashtable htName = new Hashtable();
                Hashtable htIndex = new Hashtable();
                int HashIndex = 0;

                List<WSPO> POs = new List<WSPO>();
                DataTable POtable = GetWSPODatatable();

                gvrRow = null;
                while (selectedIndex < gvwStockMovement.Rows.Count)
                {
                    DataRow dr = POtable.NewRow();
                    gvrRow = gvwStockMovement.Rows[selectedIndex];
                    selectedIndex += 1;
                    if (pono == gvrRow.Cells[1].Text)
                    {
                        if (gvrRow.Cells[5].Text != gvrRow.Cells[7].Text)
                        {
                            if (!isBOM)
                                isBOM = true;
                        }

                        if (htName.ContainsKey(gvrRow.Cells[5].Text))
                            htName[gvrRow.Cells[5].Text] = Convert.ToInt32(htName[gvrRow.Cells[5].Text]) + 1;
                        else
                        {
                            htName.Add(gvrRow.Cells[5].Text, 1);
                            HashIndex += 1;
                            htIndex.Add(HashIndex, gvrRow.Cells[5].Text);
                        }


                        POs.Add(new WSPO(Convert.ToDecimal(gvrRow.Cells[1].Text), Convert.ToDateTime(gvrRow.Cells[2].Text),
                             gvrRow.Cells[3].Text, gvrRow.Cells[4].Text, gvrRow.Cells[5].Text, Convert.ToInt32(gvrRow.Cells[6].Text),
                             gvrRow.Cells[7].Text, Convert.ToInt32(gvrRow.Cells[8].Text), gvrRow.Cells[9].Text));

                        if (isBOM)
                        {
                            if (gvrRow.Cells[5].Text != gvrRow.Cells[7].Text)
                            {

                                dr[0] = Convert.ToDecimal(gvrRow.Cells[1].Text);
                                dr[1] = Convert.ToDateTime(gvrRow.Cells[2].Text);
                                dr[2] = gvrRow.Cells[3].Text;
                                dr[3] = gvrRow.Cells[4].Text;
                                dr[4] = gvrRow.Cells[5].Text;
                                dr[5] = Convert.ToInt32(gvrRow.Cells[6].Text);
                                dr[6] = gvrRow.Cells[7].Text;
                                dr[7] = Convert.ToInt32(gvrRow.Cells[8].Text);
                                dr[8] = gvrRow.Cells[9].Text;
                                dr[9] = "0";
                                POtable.Rows.Add(dr);
                            }
                        }

                    }
                    else
                        selectedIndex = gvwStockMovement.Rows.Count;
                }

                bool isValidBOM = true;
                if (isBOM)
                {
                    //if (htName.Count != POs.Count)
                    //{
                    for (int k = 1; k <= htIndex.Count; k++)
                    {
                        if (Convert.ToInt32(htName[htIndex[k]]) > 0)
                        {
                            ProductSuppliment product = ProductSuppliment.GetProductSupplimentByCode(htIndex[k].ToString());
                            if (product != null)
                            {
                                BOM.ListBOM boms = BOM.GetBOMsAssemblyID(product.ProductSupplimentID);

                                if (boms.Count > 0)
                                {
                                    if (Convert.ToInt32(htName[htIndex[k]]) <= boms.Count)
                                    {
                                        DataRow[] bomRows = POtable.Select("ProdCode = '" + htIndex[k].ToString() + "'");
                                        if (bomRows.Length > 0)
                                        {
                                            isValidBOM = validateBOM(bomRows, boms, product.ProductSupplimentID, 1);

                                            if (!isValidBOM)
                                            {
                                                k = htIndex.Count + 1;
                                                ErrorMsg = "BOM structure not matched for the Product: " + product.ProductID;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        isValidBOM = false;
                                        k = htIndex.Count + 1;
                                        ErrorMsg = "BOM structure not matched for the Product: " + product.ProductID;
                                    }

                                }
                                else
                                {
                                    isValidBOM = false;
                                    k = htIndex.Count + 1;
                                    ErrorMsg = "Please Set BOM structure for the Product: " + product.ProductID;
                                }

                            }
                        }

                    }

                }

                if (isValidBOM)
                {
                    //btnReceive.Visible = true;
                    gvwPO.Visible = true;
                    gvwPO.DataSource = POs;
                    gvwPO.DataBind();
                    gvwStockMovement.Visible = false;
                    lblISMHeader.Visible = false;
                    CreateNewWMSOrder();
                }
                else
                {
                    this.PopupMsg(ErrorMsg);
                }
            }
            catch { }
        }

        int MaxBOMLevel = -1;
        private bool validateBOM(DataRow[] rows, BOM.ListBOM Boms, Int64 ParentID, int level)
        {
            if (MaxBOMLevel == -1)
                MaxBOMLevel = BOM.GetMaxBOMLevelByAssemblyID(ParentID);

            if (MaxBOMLevel < level)
                return false;

            bool isValidCombo = false;
            foreach (BOM bom in Boms)
            {
                if (bom.AssemblyID == ParentID && bom.Level == level)
                {
                    bool isProdExist = false;
                    bool isValid = false;
                    for (int k = 0; k < rows.Length; k++)
                    {
                        if (rows[k][9].ToString() == "0")
                        {
                            if (rows[k]["SubProdCode"].ToString() == bom.ProductSupplimentByProductID.ProductID)
                            {
                                if (Convert.ToInt32(rows[k]["SubProdQuantity"]) == (bom.RootQty * Convert.ToInt32(rows[k]["ProdQuantity"])))
                                {
                                    isValid = true;
                                    isProdExist = true;
                                    isValid = true;
                                    rows[k][9] = "1";
                                }
                                else
                                {
                                    isProdExist = true;
                                    isValid = false;
                                    k = rows.Length;
                                }
                            }
                        }
                    }

                    if (isProdExist && isValid)
                        isValidCombo = true;

                    if (isProdExist && !isValid)
                        isValidCombo = false;

                    if (!isProdExist && !isValid)
                        isValidCombo = validateBOM(rows, Boms, bom.ProductID, level + 1);

                    if (!isValidCombo)
                    {
                        break;
                    }
                }
            }

            return isValidCombo;
        }


        protected void gvwPO_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //string productcode = DataBinder.Eval(e.Row.DataItem, "SubProdCode").ToString();
                //ProductSuppliment product = ProductSuppliment.GetProductSupplimentByCode(productcode);
                //if (product != null)
                //{
                //    DropDownList ddl = (DropDownList)e.Row.FindControl("ddlProductUOM");
                //    ddl.DataSource = product.ProductUOMList;
                //    ddl.DataBind()
                //    if (ddl.Items.Count > 1)
                //        ddl.SelectedIndex = 1;

                //}
            }
        }

        protected void btnReceive_Click(object sender, EventArgs e)
        {

        }

        private void CreateNewWMSOrder()
        {
            string ErrorMsg = "";
            int selectedIndex = 0;
            GridViewRow gvrRow = gvwPO.Rows[selectedIndex];
            pono = gvrRow.Cells[0].Text;

            OrderHeader.ListOrderHeader ordres = OrderHeader.GetOrderHeaders(pono, null);
            if (ordres.Count > 0)
            {
                Response.Redirect("POReturnedN.aspx?vikatakavi=" + ordres[0].OrderHeaderID.ToString(), true);
            }
            else
            {

                OrderHeader order = new OrderHeader(0, gvrRow.Cells[0].Text, gvrRow.Cells[0].Text, DateTime.Parse(gvrRow.Cells[1].Text), null, Convert.ToInt32(OrderType.PO), null, gvrRow.Cells[2].Text, null, null, null, false, null, null, Convert.ToByte(OrderStatus.Pending), null, null, null, null, null, null, Convert.ToInt32(SubOrderType.PO), null, null, null, null);
                OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();

                ProductSuppliment productMain = null;
                ProductSuppliment productSub = null;
                gvrRow = null;
                while (selectedIndex < gvwPO.Rows.Count)
                {
                    gvrRow = gvwPO.Rows[selectedIndex];
                    selectedIndex += 1;
                    if (order.OrderNo == gvrRow.Cells[0].Text)
                    {
                        if (gvrRow.Cells[4].Text == gvrRow.Cells[6].Text)
                        {
                            productMain = ProductSuppliment.GetProductSupplimentByCode(gvrRow.Cells[4].Text);
                            productSub = productMain;
                        }
                        else
                        {
                            productMain = ProductSuppliment.GetProductSupplimentByCode(gvrRow.Cells[4].Text);
                            productSub = ProductSuppliment.GetProductSupplimentByCode(gvrRow.Cells[6].Text);

                            if (!((bool)order.IsBOM))
                                order.IsBOM = true;
                        }

                        if (productMain != null && productSub != null)
                        {
                            if (!productSub.StorageUOM.HasValue)
                            {
                                selectedIndex = gvwStockMovement.Rows.Count;
                                ErrorMsg = "Please set UOM for the Product : " + productSub.ProductID;
                                goto Stop;
                            }
                            orderlines.Add(new OrderLine(0, 0, productMain.ProductSupplimentID, productSub.ProductSupplimentID, Convert.ToInt32(gvrRow.Cells[5].Text), Convert.ToInt32(gvrRow.Cells[7].Text), null, productSub.StorageUOM, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null));
                        }
                    }
                    else
                        selectedIndex = gvwPO.Rows.Count;
                }
                order.OrderLines = orderlines;
                int OrderID = OrderHeader.InsertOrderHeader(order);

                Response.Redirect("POReturnedN.aspx?vikatakavi=" + OrderID.ToString(), true);

            Stop:
                {
                    if (ErrorMsg != "")
                        PopupMsg(ErrorMsg);
                }
            }
        }

        private DataTable GetWSPODatatable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("PONo");
            dt.Columns.Add("CreateDate");
            dt.Columns.Add("SupplierID");
            dt.Columns.Add("SupplierName");
            dt.Columns.Add("ProdCode");
            dt.Columns.Add("ProdQuantity");
            dt.Columns.Add("SubProdCode");
            dt.Columns.Add("SubProdQuantity");
            dt.Columns.Add("POStatus");
            dt.Columns.Add("IsProcessed");

            return dt;
        }

        public string ViewShip(string OrderlineID)
        {
            return String.Format(@"return ViewShip('{0}');", OrderlineID.ToString());
        }
        protected void gvwOrderHeader_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect("POReturnedN.aspx?vikatakavi=" + gvwOrderHeader.DataKeys[gvwOrderHeader.SelectedIndex].Value.ToString(), true);
        }

        Int64 OrderHeaderNo = 0;
        protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                OrderLine orderline = e.Row.DataItem as OrderLine;

                ((Button)e.Row.FindControl("btnSelect")).Visible = OrderHeaderNo != (long)orderline.OrderHeaderID;
                OrderHeaderNo = (long)orderline.OrderHeaderID;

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

        #endregion

        #region Business Logic Handler
        void _qndbproxy_wsGetProductSupplimentListCompleted(object sender, QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventArgs e)
        {
            ddlProductName.DataSource = e.Result;
            ddlProductCode.DataSource = e.Result.OrderBy(t => t.ProdCode);

            ddlProductName.DataBind();
            ddlProductCode.DataBind();

            ddlProductName.Items.Insert(0, new ListItem("Select Product(By Name)", ""));
            ddlProductCode.Items.Insert(0, new ListItem("Select Product(By Code)", ""));

            ddlProductName.SelectedValue = Request[ddlProductName.UniqueID];
            ddlProductCode.SelectedValue = Request[ddlProductCode.UniqueID];
        }
        #endregion

        #region Form Setting

        private void SetForm()
        {
            WMSQNDBServiceProxy.wsGetProductSupplimentListAsync(Globals.LoggedinUserID().Value);
        }

        #endregion

        #region Utility

        private QI.BLL.Inventory.WMSQNDBService _qndbproxy;
        private QI.BLL.Inventory.WMSQNDBService WMSQNDBServiceProxy
        {
            get
            {
                if (_qndbproxy == null)
                {
                    _qndbproxy = new QI.BLL.Inventory.WMSQNDBService();
                    _qndbproxy.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                    _qndbproxy.SetPolicy("ClientPolicy");
                    _qndbproxy.wsGetProductSupplimentListCompleted += new QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventHandler(_qndbproxy_wsGetProductSupplimentListCompleted);
                }
                return _qndbproxy;
            }
        }

        private string wsError(string errorcode)
        {
            switch (errorcode)
            {
                case "100":
                    return "Invalid Password";
                case "101":
                    return "Invalid Warehouse";
                case "102":
                    return "Invalid UserID";
                case "103":
                    return "Invalid ShipStatus";
                case "104":
                    return "Invalid ShipNo";
                case "105":
                    return "No record found";
                case "106":
                    return "Invalid TCType";
                case "107":
                    return "Not Enough Stock";
                case "110":
                    return "Webservice Error";
                default:
                    return "Successful";
            }
        }

        #endregion
    }
}