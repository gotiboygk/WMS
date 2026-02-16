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
using QI.BLL.Inventory;
using System.Transactions;
using System.Text;
using QI.WS;
using QI.BLL.WMS;
using QI;
using Excel;
using System.Net.Mail;
using Excel;

namespace QI.UI.Admin
{
    public partial class Admin_Outgoing_UnpackShipment : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Server.ScriptTimeout = 1000;
            btnUnpack.Visible = this.IsInRole(Modules.Unpack, AccessLevel.WriteAccess);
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
            }
            base.Page_Load(sender, e);
        }

        private void showAll()
        {
            OrderLine.ListOrderLine orders = new OrderLine.ListOrderLine();
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null));
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.SO), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, null));

            //SAP Sales Order Y105 - pack and ready to ship
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null));
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, null));


            //SAP Sales Order NES - pack and ready to ship
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null));
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.NES), Convert.ToInt32(SubOrderType.NES), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, null));

            //SAP Sales Order Y104 - pack and ready to ship
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null));
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, null));

            //SAP Sales Order Y1F1 - pack and ready to ship
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null));
            orders.AddRange(OrderLine.GetSOList(null, Convert.ToInt32(OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, null)); 
            
            gvwOrderHeader.DataSource = orders;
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

                OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();

                if (isBulkSearch)
                {
                    orderlines.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID,(Byte)OrderStatus.Ready_to_ship, null));
                    orderlines.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID,(Byte)OrderStatus.Packed, null));

                    orderlines.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, null));
                    orderlines.AddRange(OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, null));
                }
                else
                {
                    Int64? ProductID = null;
                    //if (ddlProductCode.SelectedValue != "")
                    //    ProductID = Convert.ToInt64(ddlProductCode.SelectedValue);
                    if (!string.IsNullOrEmpty(Request[ddlProductCode.UniqueID]))
                        ProductID = Convert.ToInt64(Request[ddlProductCode.UniqueID]);

                    DateTime? orderdate = null;
                    int? userid = null;

                    //if (ddlUserUserIDList.SelectedValue != "")
                    //    userid = Convert.ToInt32(ddlUserUserIDList.SelectedValue);

                    if (txtOrderDate.Text != "")
                        orderdate = Convert.ToDateTime(txtOrderDate.Text);

                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID,(Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue,txtBatchNo.Text, txtLotNo.Text, null, userid, orderdate));
                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(subOrderType), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, null, userid, orderdate));

                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, null, userid, orderdate));
                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, ddlCourier2.SelectedValue, txtBatchNo.Text, txtLotNo.Text, null, userid, orderdate));
                 
                }
                gvwOrderHeader.DataSource = orderlines;
                gvwOrderHeader.DataBind();
            }
            else
            {
                OrderLine.ListOrderLine orderlines = new OrderLine.ListOrderLine();

                Int64? ProductID = null;
                if (lastSearch != "SearchByReship")
                {
                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue));
                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, ddlCourier.SelectedValue));

                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue));
                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.StockTransferOut), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, ddlCourier.SelectedValue));
                }
                else
                {
                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue));
                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.SO), Convert.ToInt32(SubOrderType.ReShipment), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, ddlCourier.SelectedValue));

                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.ReShipment), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Ready_to_ship, ddlCourier.SelectedValue));
                    orderlines.AddRange(OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.Y105), Convert.ToInt32(SubOrderType.ReShipment), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Packed, this.CurrentWarehouseID, (Byte)OrderStatus.Packed, ddlCourier.SelectedValue));
                }

                gvwOrderHeader.DataSource = orderlines;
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
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[5].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[6].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((Label)row.Cells[7].Controls[1]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[8].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((DataBoundLiteralControl)row.Cells[9].Controls[0]).Text + "</td>");
                    excelbld.Append("<td>" + ((Label)row.Cells[10].Controls[1]).Text + "</td>");
                    excelbld.Append("<td>" + row.Cells[11].Text + "</td>");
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



        #region Unpack shipments 

        protected void btnUnpack_Click(object sender, EventArgs e)
        {
            bool is1Checked = false;
            string ErrMsg = "";
            bool breakall = false;

            DataSet dsGIReverse = new DataSet();
            DataTable dtGIReverse = new DataTable();
            dtGIReverse.Columns.Add("OrderLineID", typeof(Int64)); 

            if (gvwOrderHeader.Rows.Count > 0)
            {
                //WMSWebService ws = new WMSWebService();
                WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                Inventory.ListInventory inventoryList = new Inventory.ListInventory();

                ProductTransaction.ListProductTransaction ProductTrans = new ProductTransaction.ListProductTransaction();

                if (warehouse != null)
                {
                    foreach (GridViewRow gvrow in gvwOrderHeader.Rows)
                    {
                        bool isValidTrans = false;
                        inventoryList.Clear();


                        if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
                        {
                            if (!is1Checked)
                                is1Checked = true;

                            bool isAllSuccess = true;
                            OrderLine orderline = OrderLine.GetOrderLineByID(Convert.ToInt64(((HiddenField)gvrow.FindControl("hdnOrderlineID")).Value));
                            if (orderline != null)
                            {

                                if (orderline.Status == OrderlineStatus.Reverted.ToString())
                                {
                                    ((CheckBox)gvrow.FindControl("chkCheck")).Visible = false;
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = "ShipNo #" + orderline.ShipNo.ToString() + " already unpacked.";
                                    ErrMsg = "ShipNo #" + orderline.ShipNo.ToString() + " already unpacked.";
                                    PopupMsg(ErrMsg);
                                    return;
                                }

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
                                                            ProductTrans.Add(new ProductTransaction(0, LMID_AND_Qty.GetValue(0).ToString(), Convert.ToInt32(LMID_AND_Qty.GetValue(1)), Globals.GetDate(), inventory.LocationID, null, Convert.ToInt32(TransactionType.UnPackShipment), orderline.OrderHeaderID, this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), null));
                            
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
                            }
                            else
                                isAllSuccess = false;


                            if (isAllSuccess)
                            {
                                if ((int)orderline.OrderHeaderByOrderHeaderID.SubOrderType != Convert.ToInt32(SubOrderType.StockTransferOut))
                                {
                                    DataSet ds = new DataSet();
                                    DataTable dt = new DataTable();
                                    dt.Columns.Add("ShipNo");
                                    dt.Columns.Add("ProdCode");
                                    dt.Columns.Add("Remark");
                                    DataRow dr = dt.NewRow();
                                    dr[0] = orderline.ShipNo;
                                    dr[1] = orderline.ProductSupplimentBySubProductSupplimentID.ProductID;
                                    dr[2] = "";

                                    dt.Rows.Add(dr);
                                    ds.Tables.Add(dt);


                                    DataSet dsResult = WMSWebService.wsShipUnPack(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds);
                                    //DataSet dsResult = ws.wsShipUnPack(ConfigurationManager.AppSettings["ISMPass"].ToString(), Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), ds);
                                    
                                    if (dsResult.Tables.Count > 0)
                                    {
                                        if (dsResult.Tables[0].Columns.Count == 3)
                                        {
                                            if (Convert.ToInt32(dsResult.Tables[0].Rows[0][2]) == 111)
                                                isValidTrans = true;
                                            else
                                            {
                                                ErrMsg = "Webservice : " + WsUnpackErrMsg(dsResult.Tables[0].Rows[0][2].ToString());
                                            }

                                        }
                                        else
                                            ErrMsg = "Invalid dataset returned by webservice.";
                                    }
                                    else
                                        ErrMsg = "Invalid dataset returned by webservice.";
                                }
                                else
                                {
                                    isValidTrans = true;
                                }

                                if (isValidTrans)
                                {
                                    foreach (Inventory inv in inventoryList)
                                    {

                                        Inventory.InsertInventory(Globals.GetUniqueKey(), inv.ProductSupplimentID, inv.UpdatedBy.Value, 0, inv.UOM, inv.BatchNo, inv.LocationID, inv.StockTypeID, inv.SubStockTypeID, inv.PutawayDate, InventoryStatus.Unpacked.ToString(), this.CurrentWarehouseID, Convert.ToInt32(User.Identity.Name), Globals.GetDate(), inv.OrderLineID, inv.AuditID, inv.LotNo, inv.ExpiryDate);
                                        Inventory.UpdateInventory(inv.LMID, 0, -inv.UpdatedBy.Value, Convert.ToInt32(User.Identity.Name), Globals.GetDate());

                                    }
                                    foreach (ProductTransaction trans in ProductTrans)
                                    {
                                        ProductTransaction.InsertProductTransaction(trans);
                                    }
                                    // Commented by raymond Chiu on 2010-02-26
                                    //OrderHeader.DeleteOrderHeader((long)orderline.OrderHeaderID);

                                    OrderLine.UpdateOrderLine(orderline.OrderLineID, OrderlineStatus.Reverted.ToString(), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                    OrderHeader.UpdateOrderHeader(orderline.OrderHeaderID.Value, Convert.ToByte(QI.OrderStatus.Cancelled), Convert.ToInt32(User.Identity.Name), Globals.GetDate());
                                    DataRow dr = dtGIReverse.NewRow();
                                    dr["OrderLineID"] = orderline.OrderLineID;
                                    dtGIReverse.Rows.Add(dr);
                                    //OrderLine.InsertSAP_ReverseGoodsIssue(long.Parse(orderline.OrderHeaderID.ToString()), long.Parse(orderline.OrderLineID.ToString()));
                                    //(new SOMSWebService.Service()).wsProcessReverseGoodIssue(orderline.OrderHeaderID, orderline.OrderLineID, (long)Globals.LoggedinUserID());

                                    //gvrow.Enabled = false;
                                    ((CheckBox)gvrow.FindControl("chkCheck")).Enabled = false;
                                     gvrow.Visible = false;
                                    ((Label)gvrow.FindControl("lblStatus")).Text = "Normal Outstanding";
                                    
                                    gvrow.ToolTip = "Shipment Unpacked.";
                                    gvrow.ForeColor = System.Drawing.Color.Green;
                                }
                                else
                                {
                                    gvrow.ForeColor = System.Drawing.Color.Red;
                                    gvrow.ToolTip = ErrMsg;

                                    breakall = true;
                                    break;
                                }
                            }
                            else
                            {
                                ErrMsg = "Invalid shipment details.";
                                gvrow.ForeColor = System.Drawing.Color.Red;
                                gvrow.ToolTip = ErrMsg;

                                breakall = true;
                                break;
                            }

                        }
                    }
                    dsGIReverse.Tables.Add(dtGIReverse);
                    try
                    {
                        //commment by chris.au-yeung by requested
                        //DataSet QNDS = new DataSet();
                        //SOMSWebService.SOMSService wsSoms = new SOMSWebService.SOMSService();
                        //if (dsGIReverse.Tables[0].Rows.Count > 0)
                        //{
                        //    QNDS = wsSoms.wsProcessGIReverse(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dsGIReverse, Convert.ToInt64(Globals.LoggedinUserID()));
                        //    base.errorlogofSOMS(QNDS);
                        //}
                    }
                    catch (Exception ex)
                    {
                        PopupMsg(ex.Message);
                        base.ExceptionError(ex);
                    }



                    if (breakall)
                    {
                        PopupMsg(ErrMsg);
                    }
                    else if (!is1Checked)
                    {
                        PopupMsg("Please select items to be packed.");
                    }
                    else
                    {
                        PopupMsg("Shipment(s) unpacked successfully.");
                    }
                }
            }

            HideAndSeek();
        }


        private string WsUnpackErrMsg(string errcode)
        {
            string res = "";

            if (errcode == "100")
                res = "Invalid Password";
            else if (errcode == "101")
                res = "Invalid ShipNo";
            else if (errcode == "102")
                res = "Different Product Code";
            else if (errcode == "103")
                res = "Invalid status";
            else if (errcode == "104")
                res = "Different warehouse";
            else if (errcode == "105")
                res = "Invalid ShipOutDetail (empty or >100)";
            else if (errcode == "106")
                res = "Duplicate ShipNo";
            else if (errcode == "110")
                res = "Webservice Error";

            return res;
        }
        

        #endregion 
    }
}