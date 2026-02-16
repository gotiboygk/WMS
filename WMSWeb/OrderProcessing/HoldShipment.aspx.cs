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
using Microsoft.Web.Services3.Security.Tokens;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_Picking_goods : AdminBasePage
    {
        private const int MAXROWS = System.Int32.MaxValue / 2;

        QI.BLL.Inventory.Courier.ListCourier courierlist = null;

        protected void Page_Load(object sender, EventArgs e)
        {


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

                gvwOrderLine.DataBind();
                panelButton.Visible = gvwOrderLine.Rows.Count != 0;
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

            bool is1Checked = false, isStatusselected = true;
            Hashtable ht = new Hashtable();

            DataTable dt = new DataTable();
            dt.Columns.Add("ShipNo");
            dt.Columns.Add("StatusID");
            dt.Columns.Add("Remark");


            if (gvwOrderLine.Rows.Count > 0)
            {
                foreach (GridViewRow gvrow in gvwOrderLine.Rows)
                {

                    gvrow.ForeColor = System.Drawing.Color.Black;
                    if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                    {
                        if (!is1Checked)
                            is1Checked = true;

                        DropDownList ddlStatus = (DropDownList)gvrow.FindControl("ddlStatus");
                        if (ddlStatus.SelectedValue != "")
                        {
                            decimal ShipNo = Convert.ToDecimal(((HiddenField)gvrow.FindControl("hdnShipNo")).Value);
                            DataRow dr = dt.NewRow();
                            dr[0] = ShipNo;
                            dr[1] = ddlStatus.SelectedValue;
                            dr[2] = ((TextBox)gvrow.FindControl("txtLineInfo")).Text;
                            dt.Rows.Add(dr);

                            ht.Add(ShipNo, gvrow.RowIndex);
                        }
                        else
                        {
                            isStatusselected = false;
                            gvrow.ForeColor = System.Drawing.Color.Red;
                            gvrow.ToolTip = "Please select Shipment Hold Status";
                            break;
                        }
                    }
                }


                if (!is1Checked)
                {
                    PopupMsg("Please select shipment to be held.");
                }
                else if (!isStatusselected)
                    PopupMsg("Please select Shipment Hold Status.");
                else if (is1Checked)
                {
                    WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                    //WMSWebService wmsservice = new WMSWebService();

                    DataSet ds = new DataSet();
                    ds.Tables.Add(dt);

                    DataSet dsResult = WMSWebService.wsHoldShipment(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName(), ds);
                    //DataSet dsResult = wmsservice.wsHoldShipment(ConfigurationManager.AppSettings["ISMPass"].ToString(), Globals.LoggedinUserName(), ds);

                    if (dsResult.Tables.Count > 0)
                    {
                        if (dsResult.Tables[0].Columns.Count >= 2)
                        {
                            bool allTransfered = false;

                            if (dsResult.Tables[0].Rows.Count > 0)
                            {
                                if (dsResult.Tables[0].Rows.Count == 1 && ht.Count > 0)
                                {
                                    if (dsResult.Tables[0].Rows[0][1].ToString() == "108")
                                        allTransfered = true;
                                    else
                                    {
                                        allTransfered = false;
                                    }
                                }

                                if (!allTransfered)
                                {
                                    if (dsResult.Tables[0].Columns.Count == 2)
                                    {
                                        foreach (DataRow dr in dsResult.Tables[0].Rows)
                                        {
                                            decimal shipno = Convert.ToDecimal(dr[0]);
                                            GridViewRow gvwrow = gvwOrderLine.Rows[Convert.ToInt32(ht[shipno])];
                                            if (dr[1].ToString() == "108")
                                            {
                                                gvwrow.ToolTip = "Shipment has put on hold";
                                                gvwrow.ForeColor = System.Drawing.Color.Green;
                                                ((DropDownList)gvwrow.FindControl("ddlStatus")).Enabled = false;
                                                ((CheckBox)gvwrow.FindControl("chkCheck")).Enabled = false;
                                                ((TextBox)gvwrow.FindControl("txtLineInfo")).Enabled = false;

                                                OrderLine orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID);

                                                if (orderline != null)
                                                {
                                                    if (!OrderLine.UpdateOrderLine(orderline.OrderLineID, ((TextBox)gvwrow.FindControl("txtLineInfo")).Text, OrderlineStatus.OnHold.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate()))
                                                    {
                                                        ChangeLog.InsertChangeLog(Globals.GetDate(),
                                                        Convert.ToInt32(Modules.HoldShipment), Convert.ToInt32(User.Identity.Name), shipno.ToString(), Actions.Update.ToString(),
                                                        String.Format("ShipNo # {0}  has been put on hold by {1}. {2}", shipno, Globals.LoggedinUserName(), ((TextBox)gvwrow.FindControl("txtLineInfo")).Text != "" ? "" : "Remarks : " + ((TextBox)gvwrow.FindControl("txtLineInfo")).Text));
                                                    }
                                                }
                                                else
                                                {
                                                    ChangeLog.InsertChangeLog(Globals.GetDate(),
                                                       Convert.ToInt32(Modules.HoldShipment), Convert.ToInt32(User.Identity.Name), shipno.ToString(), Actions.Update.ToString(),
                                                       String.Format("ShipNo # {0}  has been put on hold by {1}. {2}", shipno, Globals.LoggedinUserName(), ((TextBox)gvwrow.FindControl("txtLineInfo")).Text != "" ? "" : "Remarks : " + ((TextBox)gvwrow.FindControl("txtLineInfo")).Text));
                                                }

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
                                        decimal shipno = Convert.ToDecimal(item.Key);
                                        GridViewRow gvwrow = gvwOrderLine.Rows[Convert.ToInt32(ht[shipno])];

                                        gvwrow.ToolTip = "Shipment has put on hold";
                                        gvwrow.ForeColor = System.Drawing.Color.Green;
                                        ((DropDownList)gvwrow.FindControl("ddlStatus")).Enabled = false;
                                        ((CheckBox)gvwrow.FindControl("chkCheck")).Enabled = false;
                                        ((TextBox)gvwrow.FindControl("txtLineInfo")).Enabled = false;

                                        OrderLine orderline = OrderLine.GetOrderLineByShipNo(shipno, null, Convert.ToInt32(OrderType.SO), null, this.CurrentWarehouseID);

                                        if (orderline != null)
                                        {
                                            if (!OrderLine.UpdateOrderLine(orderline.OrderLineID, ((TextBox)gvwrow.FindControl("txtLineInfo")).Text, OrderlineStatus.OnHold.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate()))
                                            {
                                                ChangeLog.InsertChangeLog(Globals.GetDate(),
                                                Convert.ToInt32(Modules.HoldShipment), Convert.ToInt32(User.Identity.Name), shipno.ToString(), Actions.Update.ToString(),
                                                String.Format("ShipNo # {0}  has been put on hold by {1}. {2}", shipno, Globals.LoggedinUserName(), ((TextBox)gvwrow.FindControl("txtLineInfo")).Text != "" ? "" : "Remarks : " + ((TextBox)gvwrow.FindControl("txtLineInfo")).Text));
                                            }
                                        }
                                        else
                                        {
                                            ChangeLog.InsertChangeLog(Globals.GetDate(),
                                               Convert.ToInt32(Modules.HoldShipment), Convert.ToInt32(User.Identity.Name), shipno.ToString(), Actions.Update.ToString(),
                                               String.Format("ShipNo # {0}  has been put on hold by {1}. {2}", shipno, Globals.LoggedinUserName(), ((TextBox)gvwrow.FindControl("txtLineInfo")).Text != "" ? "" : "Remarks : " + ((TextBox)gvwrow.FindControl("txtLineInfo")).Text));
                                        }

                                    }
                                }
                                PopupMsg("Selected Shipment/s have been put to hold.");
                            }
                        }
                    }
                }
            }
        }


        //string orderno = "";
        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (lastSearch == "SearchByWMSSO")
                    e.Row.Cells[14].Text = "To Warehouse";
                else
                    e.Row.Cells[14].Text = "IRID";
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int CurrentQty = Inventory.GetCurrentAvailableProductStock(Convert.ToInt64(DataBinder.Eval(e.Row.DataItem, "SubProductSupplimentID")), this.CurrentWarehouseID, false);
                //if (CurrentQty == 0)
                //{
                //    ((CheckBox)e.Row.FindControl("chkCheck")).Visible = false;
                //}
                e.Row.Cells[13].Text = CurrentQty.ToString();

                OrderLine orderline = e.Row.DataItem as OrderLine;

                string AddressDescription = null;
                if (orderline.OrderHeaderByOrderHeaderID != null)
                {
                    AddressDescription = orderline.OrderHeaderByOrderHeaderID.Address;
                    if (lastSearch == "SearchByWMSSO")
                    {
                        if (orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID != null)
                        {
                            e.Row.Cells[14].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText;
                            AddressDescription = null;
                            e.Row.Cells[17].Text = orderline.OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.Address;
                        }
                        else
                            e.Row.Cells[14].Text = orderline.OrderHeaderByOrderHeaderID.CustomerReference;
                    }
                    else
                        e.Row.Cells[14].Text = orderline.OrderHeaderByOrderHeaderID.CustomerReference;

                    e.Row.Cells[15].Text = orderline.OrderHeaderByOrderHeaderID.OrderYear.ToString();
                    e.Row.Cells[16].Text = orderline.OrderHeaderByOrderHeaderID.OrderWeek.ToString();
                    e.Row.Cells[12].Text = ((TimeSpan)(Globals.GetDate().Date - ((DateTime)orderline.OrderHeaderByOrderHeaderID.OrderDate).Date)).Days.ToString();

                    ((HiddenField)e.Row.FindControl("hdnOrderType")).Value = orderline.OrderHeaderByOrderHeaderID.SubOrderType.ToString();

                }
                else
                {
                    AddressDescription = orderline.Description;
                    e.Row.Cells[14].Text = orderline.LMID1;
                    e.Row.Cells[15].Text = orderline.BatchNo;
                    e.Row.Cells[16].Text = orderline.LineInfo;
                    ((HiddenField)e.Row.FindControl("hdnOrderType")).Value = ((int)SubOrderType.SO).ToString();
                }

                if (!String.IsNullOrEmpty(AddressDescription))
                {
                    string[] stringSeparators = new string[] { "&lt;br&gt;" };
                    string[] address = AddressDescription.Split(stringSeparators, StringSplitOptions.None);

                    if (address.Length == 7)
                    {
                        e.Row.Cells[17].Text = address.GetValue(1).ToString().Replace("Address1: ", "");
                        e.Row.Cells[18].Text = address.GetValue(2).ToString().Replace("Address2: ", "");
                        e.Row.Cells[19].Text = address.GetValue(3).ToString().Replace("City: ", "");
                        e.Row.Cells[20].Text = address.GetValue(4).ToString().Replace("ZipCode: ", "");
                        e.Row.Cells[21].Text = address.GetValue(5).ToString().Replace("State: ", "");
                        e.Row.Cells[22].Text = address.GetValue(6).ToString().Replace("Country: ", "");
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

                    WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                    //WMSWebService wmsservice = new WMSWebService();

                    int? warehosueid = null;
                    var currentUser = QI.BLL.WMS.User.GetUserByID(Globals.LoggedinUserID().Value);
                    var allowMultiWarehouse = ConfigurationManager.AppSettings["IsAllowMultiWarehouse"].ToString();

                    //var allowMultiWarehouse = ConfigurationManager.AppSettings["OrderProcessDept"].ToString().Split(';');
                    //allowMultiWarehouse.Count(t => t == currentUser.DepartmentID) > 0

                    if (allowMultiWarehouse == "Y" && Convert.ToBoolean(currentUser.OPMultiWH))
                    {
                        if (!isBulkSearch)
                            ds = WMSQNDBServiceProxy.wsGetShipmentInfo(Globals.LoggedinUserID().Value, productcode, "", YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, Status, warehosueid, txtOrderNo.Text, 0);
                        else
                            ds = WMSQNDBServiceProxy.wsGetShipmentInfo_bulk(Globals.LoggedinUserID().Value, SearchType, inputds, Status, warehosueid, 0);
                    }
                    else
                    {
                        if (!isBulkSearch)
                            ds = WMSWebService.wsGetShipmentInfo(ConfigurationManager.AppSettings["ISMPass"].ToString(), productcode, "", YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, Status, Convert.ToInt32(warehouse.WarehouseID), txtOrderNo.Text);
                            //ds = wmsservice.wsGetShipmentInfo(ConfigurationManager.AppSettings["ISMPass"].ToString(), productcode, "", YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, Status, Convert.ToInt32(warehouse.WarehouseID), txtOrderNo.Text);
                        else
                            ds = WMSWebService.wsGetShipmentInfo_bulk(ConfigurationManager.AppSettings["ISMPass"].ToString(), SearchType, inputds, Status, Convert.ToInt32(warehouse.WarehouseID));
                            //ds = wmsservice.wsGetShipmentInfo_bulk(ConfigurationManager.AppSettings["ISMPass"].ToString(), SearchType, inputds, Status, Convert.ToInt32(warehouse.WarehouseID));
                    }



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
                                                orderline.OrderNoFromWS = dr["OrderNum"].ToString();
                                                orderlineDS.Add(orderline);
                                                orderIndex = +1;
                                            }
                                            else
                                            {
                                                // ret = OrderLine.InsertQNDBSO2WMS(dr["OrderNum"].ToString(), Globals.GetDate(), null, productSub.ProductSupplimentID, null, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, OrderlineStatus.Pending.ToString(), Convert.ToDecimal(dr["ShipNo"]), this.CurrentWarehouseID, Convert.ToInt16(dr["Year"]), Convert.ToInt16(dr["Week"]), Convert.ToInt32(SubOrderType.SO), countryCode, IRID, HttpUtility.HtmlEncode(address.ToString()));
                                                OrderLine orderline = new OrderLine(orderIndex, 1, null, productSub.ProductSupplimentID, null, Qty, Convert.ToInt32(dr["ItemNo"]), productSub.StorageUOM, Convert.ToInt16(dr["Year"]).ToString(), Convert.ToInt16(dr["Week"]).ToString(), OrderlineStatus.Pending.ToString(), null, null, null, dr["OrderNum"].ToString(), Convert.ToDecimal(dr["ShipNo"]), 0, null, HttpUtility.HtmlEncode(address.ToString()), countryCode, IRID, null, null, null, null, null, null, null);
                                                orderline.ProductSupplimentBySubProductSupplimentID = productSub;
                                                orderline.OrderNoFromWS = dr["OrderNum"].ToString();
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
                    //gvwOrderLine.DataBind();
                    localOrders.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Picking, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Picking, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Picking, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Picking, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Picking, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Picking, this.CurrentWarehouseID));

                    localOrders.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packing, this.CurrentWarehouseID));
                }
                else
                {
                    Int64? ProductID = null;
                    if (ddlProductCode.SelectedValue != "")
                        ProductID = Convert.ToInt64(ddlProductCode.SelectedValue);

                    //var orderlines = new OrderLine.ListOrderLine();
                    //orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID));
                    //orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID));
                    //orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID));
                    //orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID));
                    //orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID));
                    //orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID));
                    //gvwOrderLine.DataSource = orderlines;
                    //gvwOrderLine.DataBind();

                    localOrders.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.NES), Convert.ToInt32(OrderType.NES), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(OrderType.Y104), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(OrderType.Y105), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(OrderType.Y1F1), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(OrderType.Y1F2), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, this.CurrentWarehouseID));

                    localOrders.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.NES), Convert.ToInt32(OrderType.NES), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(OrderType.Y104), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(OrderType.Y105), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(OrderType.Y1F1), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, this.CurrentWarehouseID));
                    localOrders.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y1F2), Convert.ToInt32(OrderType.Y1F2), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packing, this.CurrentWarehouseID));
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
                    gvwOrderLine.DataSource = OrderLine.GetSOList(productid, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Pending, this.CurrentWarehouseID);
                else
                    gvwOrderLine.DataSource = OrderLine.GetSOList(productid, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Pending, this.CurrentWarehouseID);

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
                }
                return _qndbproxy;
            }
        }


        private string WsError(string errcode)
        {
            string res = "";

            if (errcode == "100")
                res = "Invalid Password";
            else if (errcode == "101")
                res = "IInvalid UserID";
            else if (errcode == "102")
                res = "Invalid warehouse";
            else if (errcode == "103")
                res = "No record found";
            else if (errcode == "104")
                res = "Invalid Ship Status";
            else if (errcode == "105")
                res = "Invalid ShipOutDetail (empty or >100)";
            else if (errcode == "106")
                res = "Duplicate ShipNo";
            else if (errcode == "107")
                res = "Webservice Error";
            else if (errcode == "108")
                res = "Successful";

            return res;

        }

        #endregion
    }
}