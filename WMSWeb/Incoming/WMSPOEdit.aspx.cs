using System;
using System.Linq;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using QI.BLL.WMS;

namespace QI.UI.Admin
{
    public partial class Admin_Incoming_PO_Edit : AdminBasePage
    {
        BOM.ListBOM polist = new BOM.ListBOM();
        protected void Page_Load(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            if (!Page.IsPostBack)
            {
                //txtOrderDate.Text = Globals.GetDate().ToShortDateString();
                Session["POList"] = new BOM.ListBOM();
                Session["AddPO"] = null;
                this.divPOListEdit.Visible = false;
                //polist[0].ProductSupplimentByProductID.ProductID
                if (Request.QueryString["flag"] != null)
                {
                    if (Request.QueryString["flag"].ToString() == "11")
                    {
                        this.PopupMsg("PO (" + Request.QueryString["PONO"].ToString() + ") saved successfully.");
                        lblMsg.Text = "  PO (" + Request.QueryString["PONO"].ToString() + ") saved successfully.";
                    }
                }
                var products = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
                this.ddlProductSupplimentProductSupplimentIDList.DataSource = products;
                this.ddlProductSupplimentProductSupplimentIDList.DataBind();
                ddlProductCode.DataSource = products;
                ddlProductCode.DataBind();

            }
            base.Page_Load(sender, e);
        }
        private void GetDataFromWebservice(string ProductCode, string Supplier, DateTime from, DateTime to)
        {
            //DataSet ds = null;

            //WMSWebService wmsservice = new WMSWebService();

            //try
            //{
            //    ds = wmsservice.wsGetPO(ConfigurationManager.AppSettings["ISMPass"].ToString(), Supplier, from.ToString("yyyy-MM-dd"), to.ToString("yyyy-MM-dd"), ProductCode, Convert.ToInt32(OrderType.PO));
            //}
            //catch
            //{
            //}

            //if (ds != null)
            //{
            //    ds.Tables[0].DefaultView.Sort = "PONo ASC";
            //    Session["POListEdit"] = ds;
            //    gvPOEditList.DataSource = ds;
            //    gvPOEditList.DataBind();
            //}

            OrderHeader.ListOrderHeader orderHeaders = new OrderHeader.ListOrderHeader();
            OrderHeader.ListOrderHeader orderHeaders4Display = new OrderHeader.ListOrderHeader();

            orderHeaders.AddRange(OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(OrderType.PO),
                Convert.ToInt32(SubOrderType.WMS_PO), from, to, null, null, Supplier, null, null, null, "NoTran"));
            //orders.AddRange(OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.StockTransferIn), from, to, null, null, null, null, null, null));
            //orders.AddRange(OrderHeader.GetPOOrderHeaders(Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.ShipmentReturn), from, to, null, null, null, null, null, null, "NoTran"));
            orderHeaders.AddRange(OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(OrderType.ReturnPO),
                Convert.ToInt32(SubOrderType.ReturnPO), from, to, null, null, Supplier, null, null, null, "NoTran"));

            if (ddlProductSupplimentProductSupplimentIDList.SelectedValue != string.Empty)
            {
                foreach (var orderHeader in orderHeaders)
                {
                    if (orderHeader.OrderLinesByOrderHeaderID.Select(t => t.ProductSupplimentID).Contains(Convert.ToInt64(ddlProductSupplimentProductSupplimentIDList.SelectedValue)))
                        orderHeaders4Display.Add(orderHeader);
                }
            }

            gvwOrderHeader.DataSource = orderHeaders4Display;
            gvwOrderHeader.DataBind();

            panalWMSPOS.Visible = orderHeaders4Display.Count > 0;
            if (orderHeaders.Count == 0)
                lblMsg.Text = "No Outstanding POs";
        }
        protected void btnGo_Click(object sender, EventArgs e)
        {
            string productcode = "";
            string supplier = "";

            if (ddlProductCode.SelectedValue != "")
                productcode = ddlProductCode.SelectedValue;
            if (ddlProductSupplimentProductSupplimentIDList.SelectedValue != "")
                productcode = ddlProductSupplimentProductSupplimentIDList.SelectedValue;
            if (ddlSuppliers.SelectedValue != "")
                supplier = ddlSuppliers.SelectedValue;
            else
            {
                this.PopupMsg("Please select a supplier.");
                return;
            }


            DateTime dtFrom = new DateTime(1990, 01, 01);
            DateTime dtTO = Globals.GetDate();

            if (txtFromDate.Text != "")
                dtFrom = DateTime.Parse(txtFromDate.Text);

            if (txtToDate.Text != "")
                dtTO = DateTime.Parse(txtToDate.Text);

            GetDataFromWebservice(productcode, supplier, dtFrom, dtTO);

            divPOListEdit.Visible = false;
        }

        protected void gvwOrderHeader_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderHeader_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void gvwOrderHeader_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.ToString() == "Select")
            {
                Session["POEdit_OrderHeaderID"] = e.CommandArgument.ToString();
                OrderHeader ds = OrderHeader.GetOrderHeaderByID(long.Parse(e.CommandArgument.ToString()));
                OrderHeader.ListOrderHeader orderheaderlist = new OrderHeader.ListOrderHeader();
                orderheaderlist.Add(ds);
                Session["POListEdit"] = orderheaderlist;
                gvwOrderHeader.DataSource = orderheaderlist;
                gvwOrderHeader.DataBind();

                if (ds.SubOrderType == Convert.ToInt32(OrderType.ReturnPO))
                    this.ddlPOType.SelectedValue = "2";
                else
                    this.ddlPOType.SelectedValue = "1";

                ((Button)gvwOrderHeader.Rows[0].FindControl("btnSelect")).Enabled = false;

                divPOListEdit.Visible = true;

                OrderLine.ListOrderLine dspodetails = OrderLine.GetOrderLinesOrderHeaderID(long.Parse(e.CommandArgument.ToString()));
                POBOM.ListPOBOM polist = new POBOM.ListPOBOM();

                foreach (OrderLine temp in dspodetails)
                {
                    // Amend By Raymond Chiu on 2010-02-01
                    // To assign the child bom
                    if (temp.SubProductSupplimentID != temp.ProductSupplimentID)
                    {
                        POBOM poitem = new POBOM(Convert.ToInt64(temp.ProductSupplimentID), null, Convert.ToInt32(temp.Quantity), 1, 0, "", null, temp.PONo.ToString(), decimal.Parse(temp.ItemNoOfPO.ToString()));

                        ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(temp.ProductSupplimentID));
                        poitem.DefaultLookUpText = product.DefaultLookUpText.ToString() + " (" + product.ProductID.ToString() + ")";
                        poitem.ProductSupplimentByProductID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(temp.ProductSupplimentID));
                        polist.Add(poitem);

                        BOM.ListBOM boms;
                        //if (Session["ChildBom" + temp.ProductSupplimentID.ToString()] != null)
                        //{
                        //    boms = ((BOM.ListBOM)Session["ChildBom" + temp.ProductSupplimentID.ToString()]);
                        //}
                        //else
                        //{

                        boms = new BOM.ListBOM();

                        BOM poitemchildbom = new BOM(Convert.ToInt64(temp.SubProductSupplimentID), Convert.ToInt64(temp.ProductSupplimentID), Convert.ToInt32(temp.SubQuantity), Convert.ToInt32(temp.SubQuantity) / Convert.ToInt32(temp.Quantity), 1, "", null);
                        ProductSuppliment productchild = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(temp.SubProductSupplimentID));
                        poitemchildbom.DefaultLookUpText = productchild.DefaultLookUpText.ToString() + " (" + productchild.ProductID.ToString() + ")";
                        poitemchildbom.ProductSupplimentByProductID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(temp.SubProductSupplimentID));
                        poitemchildbom.ProductSupplimentByAssemblyID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(temp.ProductSupplimentID));
                        boms.Add(poitemchildbom);
                        Session["ChildBom" + temp.ProductSupplimentID.ToString() + "_" + temp.ItemNoOfPO.ToString()] = boms;
                        //}
                    }
                    else
                    {
                        POBOM poitem = new POBOM(Convert.ToInt64(temp.ProductSupplimentID), null, Convert.ToInt32(temp.Quantity), 1, 0, "", null, temp.PONo.ToString(), decimal.Parse(temp.ItemNoOfPO.ToString()));

                        ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(temp.ProductSupplimentID));
                        poitem.DefaultLookUpText = product.DefaultLookUpText.ToString() + " (" + product.ProductID.ToString() + ")";
                        poitem.ProductSupplimentByProductID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(temp.ProductSupplimentID));

                        polist.Add(poitem);

                    }
                }

                for (int i = 0; i <= polist.Count - 1; i++)
                {
                    if (Session["ChildBom" + ((POBOM)polist[i]).ProductID.ToString() + "_" + ((POBOM)polist[i]).ItemNoOfPO.ToString()] != null)
                    {
                        ((POBOM)polist[i]).ChildBOM = ((BOM.ListBOM)Session["ChildBom" + ((POBOM)polist[i]).ProductID.ToString() + "_" + ((POBOM)polist[i]).ItemNoOfPO.ToString()]);
                    }
                }

                //---------------------------------------------------------

                Session["POList"] = polist;

                if (Session["POList"] != null)
                {
                    POBOM.ListPOBOM dt = (POBOM.ListPOBOM)Session["POList"];
                    gvwCombo.DataSource = dt;
                    gvwCombo.DataBind();
                }
            }
        }

        int ComboQty = 0;
        protected void gvwCombo_RowDataBind(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                GridView ctrl = e.Row.FindControl("gvwComponent") as GridView;
                if (ctrl != null && e.Row.DataItem != null)
                {
                    BOM.ListBOM inv = (BOM.ListBOM)DataBinder.Eval(e.Row.DataItem, "ChildBOM");
                    if (inv.Count > 0)
                    {
                        ctrl.DataSource = inv;
                        ComboQty = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Qty"));
                        ctrl.DataBind();
                    }
                }
            }
        }

        public string GetjScript(int index)
        {
            return String.Format(@"javascript:parent.GetParentModelPopup1('Edit a PO Item','<iframe src=\'Incoming/WMSSPOLineEdit.aspx?chld_id='+ window.frameElement.id + '&edit={0}' +'\' width=\'100%\' height=\'500px\' title=\'Modify PO Product\' ></iframe>'); return false;", index);
        }

        protected void gvwComponent_RowDataBind(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.DataItem != null)
                {
                    BOM inv = (BOM)e.Row.DataItem as BOM;
                    e.Row.Cells[3].Text = String.Format("{0:f0}", inv.RootQty * ComboQty);
                }
            }
        }

        protected void gvwCombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["POList"] != null)
            {
                POBOM.ListPOBOM dt = (POBOM.ListPOBOM)Session["POList"];
                dt.RemoveAt(gvwCombo.SelectedIndex);
                gvwCombo.DataSource = dt;
                gvwCombo.DataBind();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            if (Session["POList"] != null)
            {
                POBOM.ListPOBOM dt = (POBOM.ListPOBOM)Session["POList"];
                gvwCombo.DataSource = dt;
                gvwCombo.DataBind();
            }
        }
        //Added by raymond chiu on 2010-01-25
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

        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            bool isValid = true;
            string errMsg = "";
            long orderheaderid;
            if (Session["POList"] != null)
            {
                POBOM.ListPOBOM polist = (POBOM.ListPOBOM)Session["POList"];
                if (polist.Count > 0)
                {
                    orderheaderid = long.Parse(Session["POEdit_OrderHeaderID"].ToString());
                    OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(orderheaderid);
                    OrderLine.ListOrderLine orderlinelist = OrderLine.GetOrderLinesOrderHeaderID(orderheaderid);

                    //OrderLine.ListOrderLine Addorderlines = new OrderLine.ListOrderLine();
                    OrderLine.ListOrderLine Editorderlines = new OrderLine.ListOrderLine();
                    OrderLine.ListOrderLine Deleteorderlines = new OrderLine.ListOrderLine();
                    OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();

                    foreach (POBOM item in polist)
                    {

                        if (!item.ProductSupplimentByProductID.StorageUOM.HasValue)
                        {
                            isValid = false;
                            errMsg = item.ProductSupplimentByProductID.DefaultLookUpText + " :- UOM  not configured. Please set UOM for all the products before you perform any transaction.";
                            goto stop;
                        }

                        orderlines.Add(new OrderLine(OrderLine.GetOrderLineID(orderheaderid, item.ItemNoOfPO), orderheaderid, item.ProductID, item.ProductID, item.Qty, item.Qty, null, item.ProductSupplimentByProductID.StorageUOM, null, null, null, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null, null, decimal.Parse(item.PONo.ToString()), item.ItemNoOfPO, null, null, null, null, null));
                    }

                    foreach (OrderLine temp in orderlinelist)
                    {
                        int j = 0; string ActionType1 = "";

                        foreach (OrderLine temp1 in orderlines)
                        {
                            j++;
                            if (temp.ItemNoOfPO == temp1.ItemNoOfPO)
                            {
                                ActionType1 = "Edit";
                                Editorderlines.Add(temp1);
                                break;
                            }
                        }

                        if (ActionType1 != "Edit")
                        {
                            if (j == polist.Count)
                            {
                                Deleteorderlines.Add(temp);
                            }
                        }

                    }


                    if (Deleteorderlines.Count != 0 || Editorderlines.Count != 0)
                    {
                        bool flag;
                        if (Editorderlines.Count > 0)
                        {
                            foreach (OrderLine temp1 in Editorderlines)
                            {
                                OrderLine order = OrderLine.GetOrderLineByID(long.Parse(temp1.OrderLineID.ToString()));
                                temp1.Status = order.Status;
                                temp1.PONo = order.PONo;
                                temp1.ItemNoOfPO = order.ItemNoOfPO;
                                temp1.IsDelete = order.IsDelete;
                                temp1.ItemCat = order.ItemCat;
                                temp1.AccCategory = order.AccCategory;
                                temp1.StorageLoc = order.StorageLoc;
                                temp1.UpdatedDate = DateTime.Now;
                                temp1.UpdatedBy = Globals.LoggedinUserID();
                                flag = OrderLine.UpdateOrderLine(temp1);
                            }
                        }
                        if (Deleteorderlines.Count > 0)
                        {
                            foreach (OrderLine temp2 in Deleteorderlines)
                                flag = OrderLine.DeleteOrderLineItems(temp2.OrderLineID, Globals.LoggedinUserID());
                        }

                        Session["POList"] = null;
                        divPOListEdit.Visible = false;
                        PopupMsg("PO Updated Successfully!");

                    }
                    else
                    {
                        errMsg = "Please add PO items before you save.";
                        isValid = false;
                    }
                }
                else
                {
                    //orderheaderid = long.Parse(Session["POEdit_OrderHeaderID"].ToString());
                    //OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(orderheaderid);
                    //OrderLine.ListOrderLine orderlinelist = OrderLine.GetOrderLinesOrderHeaderID(orderheaderid);
                    //foreach(OrderLine temp in orderlinelist)
                    //    OrderLine.DeleteOrderLineItems(temp.OrderLineID);

                    Session["POList"] = new BOM.ListBOM();
                    errMsg = "PO have no items. Invalid Save!";
                    isValid = false;
                }
            }
            else
            {
                if (this.CurrentWarehouseID == -1)
                    Response.Redirect("Default.aspx");

                //orderheaderid = long.Parse(Session["POEdit_OrderHeaderID"].ToString());
                //OrderHeader orderheader = OrderHeader.GetOrderHeaderByID(orderheaderid);
                //OrderLine.ListOrderLine orderlinelist = OrderLine.GetOrderLinesOrderHeaderID(orderheaderid);
                //foreach (OrderLine temp in orderlinelist)
                //    OrderLine.DeleteOrderLineItems(temp.OrderLineID);

                Session["POList"] = new BOM.ListBOM();
                errMsg = "PO have no items. Invalid Save!";
                isValid = false;
            }

        stop:
            {
                if (!isValid)
                {
                    if (errMsg != "")
                        PopupMsg(errMsg);
                }
            }
        }
    }
}
