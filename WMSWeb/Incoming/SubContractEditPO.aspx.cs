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
using QI.WS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_Incoming_SubContract_PO_Edit : AdminBasePage
    {
        BOM.ListBOM polist = new BOM.ListBOM();
        protected void Page_Load(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            if (!Page.IsPostBack)
            {
                
                //txtOrderDate.Text = Globals.GetDate().ToShortDateString();
                Session["dt"] = null;
                if (Request.QueryString["refresh"] == null)
                {
                    Session["POList"] = new BOM.ListBOM();
                }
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
                if (Request.QueryString["refresh"] != null)
                {
                    Refreshdata();
                }
                var products=QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProductSupplimentProductSupplimentIDList.DataSource=products;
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

            OrderHeader.ListOrderHeader orders = new OrderHeader.ListOrderHeader();

            orders.AddRange(OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.SubContractPO), from, to, null, null, Supplier, null, null, null,null,null, "NoTran"));
            //orders.AddRange(OrderHeader.GetOrderHeaders(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.StockTransferIn), from, to, null, null, null, null, null, null));
            //orders.AddRange(OrderHeader.GetOrderHeadersSubContract(this.CurrentWarehouseID, Convert.ToByte(OrderStatus.Pending), Convert.ToInt32(OrderType.PO), Convert.ToInt32(SubOrderType.ShipmentReturn), from, to, null, null, null, null, null, null,null,null, "NoTran"));

            gvwOrderHeader.DataSource = orders;
            gvwOrderHeader.DataBind();

            panalWMSPOS.Visible = orders.Count > 0;
            if (orders.Count == 0)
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

        private void Refreshdata()
        {
            panalWMSPOS.Visible = true;
            OrderHeader.ListOrderHeader orderheaderlist = new OrderHeader.ListOrderHeader();
            orderheaderlist = (OrderHeader.ListOrderHeader)Session["POListEdit"];
            gvwOrderHeader.DataSource = orderheaderlist;
            gvwOrderHeader.DataBind();
            ((Button)gvwOrderHeader.Rows[0].FindControl("btnSelect")).Enabled = false;
            divPOListEdit.Visible = true;
            //if (Session["POList"] != null)
            //{
            //    lblMsg.Text = "";
            POBOM.ListPOBOM dt = (POBOM.ListPOBOM)Session["POList"];
            gvwCombo.DataSource = dt;
            gvwCombo.DataBind();
            //}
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

                ((Button)gvwOrderHeader.Rows[0].FindControl("btnSelect")).Enabled = false;

                divPOListEdit.Visible = true;

                OrderLine.ListOrderLine dspodetails = OrderLine.GetOrderLinesOrderHeaderID(long.Parse(e.CommandArgument.ToString()));
                POBOM.ListPOBOM polist = new POBOM.ListPOBOM();

                foreach (OrderLine temp in dspodetails)
                {
                    // Amend By Raymond Chiu on 2010-02-01
                    // To assign the child bom
                    BOM.ListBOM boms;
                    boms = new BOM.ListBOM();
                    
                    // get altpobom
                    ALTPOBOM.ListALTPOBOM altpobom1 = SubContractSubProduct.GetAltBomByOrderlineID(temp.OrderLineID);
                    BOM.ListBOM bomlist = SubContract.GetBOMsPOLevel1(long.Parse(temp.OrderLineID.ToString()));
                    ALTORDBOM.ListALTORDBOM altordbom1 = new ALTORDBOM.ListALTORDBOM();
                    foreach (BOM oBom in bomlist)
                    {
                        BOM poitemchildbom = new BOM(Convert.ToInt64(oBom.ProductID), Convert.ToInt64(temp.ProductSupplimentID), Convert.ToInt32(temp.Quantity) * oBom.Qty, oBom.Qty, 1, "", null);
                        ProductSuppliment productchild = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(oBom.ProductID));
                        poitemchildbom.DefaultLookUpText = productchild.DefaultLookUpText.ToString() + " (" + productchild.ProductID.ToString() + ")";
                        poitemchildbom.ProductSupplimentByProductID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(oBom.ProductID));
                        poitemchildbom.ProductSupplimentByAssemblyID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(temp.ProductSupplimentID));
                        boms.Add(poitemchildbom);
                        foreach (ALTPOBOM altpobom2 in altpobom1)
                        {
                            if (altpobom2.ProductID == oBom.ProductID)
                            {
                                ALTORDBOM altordbom2 = new ALTORDBOM();
                                altordbom2.ProductID = oBom.ProductID;
                                altordbom2.AssemblyID = oBom.AssemblyID;
                                altordbom2.Qty = oBom.Qty;
                                altordbom2.RootQty = oBom.RootQty;
                                altordbom2.Level = oBom.Level;
                                altordbom2.Path = oBom.Path;
                                altordbom2.UpdatedDate = oBom.UpdatedDate;
                                altordbom2.AltQty = altpobom2.AltQty;
                                altordbom2.DefaultLookUpText = poitemchildbom.DefaultLookUpText;
                                altordbom2.ProductSupplimentByAssemblyID = poitemchildbom.ProductSupplimentByAssemblyID;
                                altordbom2.ProductSupplimentByProductID = poitemchildbom.ProductSupplimentByProductID;
                                if (altpobom2.AltProductID != null)
                                {
                                    altordbom2.ProductSupplimentByAltProductID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(altpobom2.AltProductID));
                                    altordbom2.AltProductID = altpobom2.AltProductID;
                                }
                                else
                                {
                                    altordbom2.AltProductID = oBom.ProductID;
                                    altordbom2.ProductSupplimentByAltProductID = poitemchildbom.ProductSupplimentByProductID;
                                }
                                    altordbom1.Add(altordbom2);
                            }
                        }
                    }
                    Session["ChildBom" + temp.ProductSupplimentID.ToString() + "_" + temp.ItemNoOfPO.ToString()] = boms;
                    
                    POBOM poitem = new POBOM(Convert.ToInt64(temp.ProductSupplimentID), null, Convert.ToInt32(temp.Quantity), 1, 0, "", null, temp.PONo.ToString(), decimal.Parse(temp.ItemNoOfPO.ToString()));
                    ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(temp.ProductSupplimentID));
                    poitem.DefaultLookUpText = product.DefaultLookUpText.ToString() + " (" + product.ProductID.ToString() + ")";
                    poitem.ProductSupplimentByProductID = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(temp.ProductSupplimentID));
                    poitem.AltBOM = altpobom1;
                    poitem.AltOrdBOM = altordbom1;
                    polist.Add(poitem);

                }

                for (int i = 0; i <= polist.Count - 1; i++)
                {
                    if (Session["ChildBom" + ((POBOM)polist[i]).ProductID.ToString() + "_" + ((POBOM)polist[i]).ItemNoOfPO.ToString()] != null)
                    {
                        ((POBOM)polist[i]).ChildBOM = ((BOM.ListBOM)Session["ChildBom" + ((POBOM)polist[i]).ProductID.ToString() + "_" + ((POBOM)polist[i]).ItemNoOfPO.ToString()]);
                    }
                }

                //for (int i = 0; i <= polist.Count - 1; i++)
                //{
                //    long orderheaderid=long.Parse(e.CommandArgument.ToString());
                //    long orderlineid=OrderLine.GetOrderLineID(orderheaderid, ((POBOM)polist[i]).ItemNoOfPO);
                //    ((POBOM)polist[i]).AltBOM = SubContractSubProduct.GetAltBomByOrderlineID(orderlineid);
                //}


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
                    ALTORDBOM.ListALTORDBOM inv = (ALTORDBOM.ListALTORDBOM)DataBinder.Eval(e.Row.DataItem, "AltOrdBOM");
                    if (inv.Count > 0)
                    {
                        ctrl.DataSource = inv;
                        ComboQty = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "Qty"));
                        ctrl.DataBind();
                    }
                }
            }
        }

        public string GetjScript(int index, object PONo, object ItemNoOfPO)
        {
            long orderlineid=OrderLine.GetOrderLineIDByPONo(PONo.ToString(),decimal.Parse(ItemNoOfPO.ToString()));
            return String.Format(@"javascript:parent.GetParentModelPopup1('Edit a PO Item','<iframe src=\'Incoming/SubContractEditPOLine.aspx?chld_id='+ window.frameElement.id + '&edit={0}&orderlineid={1}' +'\' width=\'100%\' height=\'500px\' title=\'Modify PO Product\' ></iframe>'); return false;", index, orderlineid);
        }

        protected void gvwComponent_RowDataBind(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.DataItem != null)
                {
                    ALTORDBOM inv = (ALTORDBOM)e.Row.DataItem as ALTORDBOM;
                    e.Row.Cells[5].Text = String.Format("{0:f0}", inv.Qty * inv.AltQty * ComboQty);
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

                        orderlines.Add(new OrderLine(OrderLine.GetOrderLineID(orderheaderid, item.ItemNoOfPO), orderheaderid, item.ProductID, item.ProductID, item.Qty, item.Qty, null, item.ProductSupplimentByProductID.StorageUOM, null, null, null, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null, null, null, null, null, null, null, null, Convert.ToInt64(item.PONo), item.ItemNoOfPO, null, null, null, null,null));
                        
                    }


                    foreach (OrderLine temp in orderlinelist)
                    {
                        int j = 0; string ActionType1 = "";

                        foreach (OrderLine item in orderlines)
                        {
                            j++;
                            if (temp.ItemNoOfPO == item.ItemNoOfPO)
                            {
                                ActionType1 = "Edit";
                                Editorderlines.Add(item);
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
                        //if (Addorderlines.Count > 0)
                        //{
                        //    foreach (OrderLine temp in Addorderlines)
                        //    {
                        //        OrderLine.InsertOrderLine(orderheaderid, temp.ProductSupplimentID,
                        //            temp.SubProductSupplimentID, temp.Quantity, temp.SubQuantity,
                        //            temp.PutAwayQuantity, temp.SUOM, temp.BatchNo, temp.LineInfo, temp.Status, temp.UpdatedBy, temp.UpdatedDate,
                        //            temp.ParentID, temp.Remarks, temp.ShipNo, temp.QCQty, temp.LotNo, temp.Description, temp.LMID, temp.LMID1);
                        //    }
                        //}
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
                                temp1.UpdatedBy = Globals.LoggedinUserID();
                                temp1.UpdatedDate = DateTime.Now;
                                flag = OrderLine.UpdateOrderLine(temp1);
                            }
                        }
                        if (Deleteorderlines.Count > 0)
                        {
                            foreach (OrderLine temp2 in Deleteorderlines)
                                flag = OrderLine.DeleteOrderLineItems(temp2.OrderLineID, Globals.LoggedinUserID());
                        }

                        OrderLine.ListOrderLine orders = OrderLine.GetOrderLinesOrderHeaderID(orderheaderid);
                        //SubContract.DeleteSubContractOrderHeaderID(orderheaderid);
                        foreach (OrderLine temp in orders)
                        {
                            string PONo = "";
                            if (temp.PONo != null)
                                PONo = temp.PONo.ToString();
                            SubContract.UpdateSubContractOrderLine1(temp.OrderLineID, temp.OrderHeaderID, temp.PONo.ToString(),
                                temp.ItemNoOfPO, temp.ProductSupplimentID, temp.Quantity, 0, "", Globals.LoggedinUserID(),
                                DateTime.Now, Globals.LoggedinUserID(), DateTime.Now, 1);
                            BOM.ListBOM bomlist = SubContract.GetBOMsPOLevel1(long.Parse(temp.OrderLineID.ToString()));
                            POBOM.ListPOBOM polist4altbom = (POBOM.ListPOBOM)Session["POList"];
                            ALTPOBOM.ListALTPOBOM altpobom1 = new ALTPOBOM.ListALTPOBOM();
                            foreach (POBOM poitem in polist4altbom)
                            {
                                if (poitem.PONo == PONo && poitem.ItemNoOfPO == temp.ItemNoOfPO)
                                {
                                    altpobom1 = poitem.AltBOM;
                                    break;
                                }
                            }


                            foreach (BOM oBom in bomlist)
                            {
                                foreach (ALTPOBOM altpobom2 in altpobom1)
                                {
                                    if (oBom.ProductID == altpobom2.ProductID)
                                    {
                                        SubContractSubProduct.UpdateSubContractSubProductOrderLine1(temp.OrderLineID, temp.OrderHeaderID, temp.PONo.ToString(),
                                        temp.ItemNoOfPO, oBom.ProductID, temp.Quantity * oBom.Qty * altpobom2.AltQty, 0, "", Globals.LoggedinUserID(),
                                        DateTime.Now, Globals.LoggedinUserID(), DateTime.Now, 1, altpobom2.AltProductID, altpobom2.AltQty);
                                    }
                                }
                            }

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
                    Session["POList"] = new BOM.ListBOM();
                    errMsg = "PO have no items. Invalid Save!";
                    isValid = false;
                }
            }
            else
            {
                if (this.CurrentWarehouseID == -1)
                    Response.Redirect("Default.aspx");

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
