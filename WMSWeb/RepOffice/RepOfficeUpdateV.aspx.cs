using QI;
using System;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.UI;
using QI.WS;
using System.Configuration;
using Excel;
using System.Text;
using QI.BLL.WMS;
using System.Collections;
using System.Web;
using System.IO;
using System.Xml;
using OrderType = QI.OrderType;
using OrderStatus = QI.OrderStatus;
using TransactionType = QI.TransactionType;
using Microsoft.Web.Services3.Security.Tokens;
using System.Collections.Generic;

public partial class RepOffice_RepOfficeUpdateV : QI.UI.Admin.AdminBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //Server.ScriptTimeout = 1000;
        btnConfirm.Visible = this.IsInRole(Modules.RepOfficeOutgoingFormUpdateN, AccessLevel.WriteAccess);
        fuAttachment1.Attributes.Add("onchange", "return validateFileUpload(this);");
        fuAttachment1.Attributes.Add("onchange", "return validateFileUpload(this);");
        btnConfirm.Attributes.Add("onclick", "return validateFileUploads(document.getElementById('" + fuAttachment1.ClientID + "'),document.getElementById('" + fuAttachment2.ClientID + "'));");
        panelButtons.Visible = false;

        if (!Page.IsPostBack)
        {
            //Product Binding
            //ProductSuppliment.ListProductSuppliment products = ProductSuppliment.GetProductSuppliments();
            //var products = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
            //ddlProductSupplimentProductSupplimentIDList.DataSource = products;
            //ddlProductSupplimentProductSupplimentIDList.DataBind();
            //ddlProductCode.DataSource = products;
            //ddlProductCode.DataBind();
            //ddlProductName1.DataSource = products;
            //ddlProductName1.DataBind();
            //ddlProductCode1.DataSource = products;
            //ddlProductCode1.DataBind();
        }
        SetPage();

        base.Page_Load(sender, e);
        gvwOrderLine.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["MaxPagingSize"]);
    }


    private void SetPage()
    {
        var validCountries = Session["ValidCountries"] as QI.BLL.Inventory.ValidCountry.ListValidCountry;
        if (validCountries == null)
        {
            validCountries = QI.BLL.Inventory.ValidCountry.GetValidCountries();
            Session.Add("ValidCountries", validCountries);
        }

        if (Page.IsPostBack)
            return;

        //btnAdd.Visible = false;
        //pFooter.Visible = false;

        if (Session["RepOfficeSearch_DataSource"] != null)
            Session.Remove("RepOfficeSearch_DataSource");

        if (Session["RepOfficeSearch_AdditionalDataSource"] != null)
            Session.Remove("RepOfficeSearch_AdditionalDataSource");
    }

    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
        //panelButtons.Visible = gvwOrderHeader.Rows.Count > 0;
        panelButtons.Visible = gvwOrderLine.Rows.Count > 0;
    }

    private void showAll()
    {
        gvwOrderLine.DataSource = WMSQNDBServiceProxy.wsGetRepOfficeUpdateList(this.CurrentWarehouseID, Globals.LoggedinUserID(),
            string.Empty, string.Empty, null);
        gvwOrderLine.DataBind();

        //gvwOrderHeader.DataSource = OrderLine.GetSOList(null, Convert.ToInt32(OrderType.RepOfficeOutgoing), 
        //Convert.ToInt32(SubOrderType.RepOfficeOutgoing), "", 0, 0, 0, 0, 0, "", OrderlineStatus.Pending, this.CurrentWarehouseID, 
        //    (Byte)OrderStatus.Pending, null, true);
        //gvwOrderHeader.DataBind();
    }

    protected void btnShowAll_Click(object sender, EventArgs e)
    {
        ddlBatchNo.Items.Clear();
        ddlBatchNo.Items.Add(new ListItem("All ORS Nos", ""));
        showAll();
        panelButtons.Visible = gvwOrderLine.Rows.Count > 0;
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
        ////if (txtAirwayBill.Text != "" && txtLMID.Text != "")
        //if (txtAirwayBill.Text != "")
        //{
        //    bool isMatched = false;
        //    //bool isProdMatched = true;

        //    foreach (GridViewRow row in gvwOrderHeader.Rows)
        //    {
        //        CheckBox chk = (CheckBox)row.FindControl("chkCheck");
        //        Label lbl = (Label)row.FindControl("lblAWB");
        //        //TextBox txt = (TextBox)row.FindControl("txtProdLMID");
        //        lblMsg.Text = "";
        //        if (!chk.Checked && lbl.Text.Equals(txtAirwayBill.Text))
        //        {
        //            isMatched = true;
        //            chk.Checked = true;
        //            row.ForeColor = System.Drawing.Color.Green;
        //            /*
        //            Inventory inventory = Inventory.GetInventoryByID(txtLMID.Text);
        //            if (inventory != null)
        //            {
        //                int Qty = Convert.ToInt32(((Label)row.FindControl("lblQty")).Text);
        //                Int64 ProductID = Convert.ToInt32(((HiddenField)row.FindControl("hdnProdID")).Value);

        //                if (Convert.ToInt64(inventory.ProductSupplimentID) == ProductID)
        //                {
        //                    if ((int)inventory.ReservedQuantity >= Qty)
        //                    {
        //                        chk.Checked = true;
        //                        row.ForeColor = System.Drawing.Color.Green;
        //                        txt.Text = txtLMID.Text;
        //                        row.ToolTip = "Matched";
        //                        lblMsg.Text = "  Done.";
        //                    }
        //                    else
        //                    {
        //                        row.ForeColor = System.Drawing.Color.Red;
        //                        row.ToolTip = "Insufficient Inventory at specified location.";
        //                        lblMsg.Text = "Insufficient Inventory at specified location.";
        //                    }
        //                }
        //                else
        //                {
        //                    row.ForeColor = System.Drawing.Color.Red;
        //                    row.ToolTip = "Product Not Matched.";
        //                    lblMsg.Text = "Product Not Matched."; 

        //                }
        //            }
        //            else
        //            {
        //                row.ForeColor = System.Drawing.Color.Red;
        //                row.ToolTip = "Invalid LMID.";
        //                lblMsg.Text = "Invalid LMID.";
        //            }
        //             break;
        //            */

        //        }
        //        //else
        //        //    if(!chk.Checked)
        //        //        row.ForeColor = System.Drawing.Color.White;


        //    }
        //    if (!isMatched)
        //        lblMsg.Text = " Not Matched";
        //}
        //txtAirwayBill.Text = "";
        ////txtLMID.Text = "";

        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "refresh_scannerWatcher", "StartWatcher();", true);

    }
    //James 2011-04-18 Change for the UI update logic Start
    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        if (ddlShipTypeStatus.SelectedValue == "0" && string.IsNullOrEmpty(txtNewAWB.Text.Trim()))
        {
            PopupMsg("AWB No cannot be empty.");
            return;
        }
        if (string.IsNullOrEmpty(txtCustomer.Text.Trim()))
        {
            PopupMsg("Recipient Name cannot be empty.");
            return;
        }
        if (string.IsNullOrEmpty(txtLineInfo.Text.Trim()))
        {
            PopupMsg("Remarks cannot be empty.");
            return;
        }

        bool isSelected = false;
        bool isFailure = false;
        string ErrMsg = string.Empty;
        string IRID = Globals.GetDate().ToString("yyyyMMddHHmm_" + User.Identity.Name);

        var ShipmentList = new List<QI.BLL.WMS.ShipmentInfo>();

        foreach (GridViewRow row in gvwOrderLine.Rows)
        {
            if (((CheckBox)row.FindControl("chkCheck")).Checked && ((CheckBox)row.FindControl("chkCheck")).Enabled)
            {

                isSelected = true;

                var newShipment = new QI.BLL.WMS.ShipmentInfo();
                newShipment.ShipNo = Convert.ToDecimal(gvwOrderLine.DataKeys[row.RowIndex].Value);
                newShipment.SerialNo = row.RowIndex.ToString();
                ShipmentList.Add(newShipment);
            }
        }
        if (isSelected == false)
        {
            PopupMsg("Please select at least one record.");
            return;
        }

        //Upload Attachments
        var attchname = UploadAttachments(IRID);
        //Construct Parameters
        var Parameter = ConstructParameters(attchname, ShipmentList);
        //Call web service
        ErrMsg = WMSServiceProxy.wsRepOfficeUpdate(ref Parameter);

        var isSuccess = Parameter.isSuccess;
        isFailure = Parameter.isFailure;
        var rowCount = Parameter.RecordCount;

        foreach (GridViewRow row in gvwOrderLine.Rows)
        {
            if (gvwOrderLine.DataKeys[row.RowIndex].Value.ToString() == Parameter.ErrorRowID)
            {
                row.ToolTip = Parameter.ErrorRowMsg;
                row.ForeColor = System.Drawing.Color.Red;
            }
        }

        if (!ErrMsg.Equals(string.Empty))
        {
            PopupMsg(ErrMsg);
            return;
        }

        if (isSelected && rowCount > 0)
        {
            if (isSuccess)
            {
                if (isFailure)
                    PopupMsg("Some of the Outgoing slip(s) not updated, please check the error details");
                else
                    PopupMsg("Outgoing slip(s) updated successfully");

                gvwOrderLine.DataSource = null;
                gvwOrderLine.DataBind();
                txtCustIC.Text = "";
                txtCustomer.Text = "";
                txtLineInfo.Text = "";
                panelButtons.Visible = false;
                this.txtShipNo.Text = "";
                this.txtIRID.Text = "";

                ddlBatchNo.Items.Clear();
                ddlBatchNo.Items.Add(new ListItem("All ORS Nos", ""));

            }
            else if (isFailure)
            {

                if (rowCount == Parameter.cnt)
                {
                    PopupMsg("Outgoing slip(s) not updated, please check the error details");
                }
                else
                {
                    if (Parameter.cnt == -1)
                        PopupMsg("Some of the Outgoing slip(s) not updated, Webservice error.");
                    else
                        PopupMsg("Some of the Outgoing slip(s) not updated, please check the error details");
                }
            }


        }
        else
        {
            PopupMsg("Please select items to create outgoing slip");
        }


    }

    private RepOfficeUpdateParameter ConstructParameters(String attchname, List<QI.BLL.WMS.ShipmentInfo> ShipmentList)
    {
        var Parameter = new QI.BLL.WMS.RepOfficeUpdateParameter();

        Parameter.CurrentWarehouseID = this.CurrentWarehouseID;
        Parameter.ShipTypeStatus_SelectedValue = ddlShipTypeStatus.SelectedValue;
        Parameter.txtCustIC = txtCustIC.Text;
        Parameter.txtCustomer = txtCustomer.Text;
        Parameter.txtLineInfo = txtLineInfo.Text;
        Parameter.txtNewAWB = txtNewAWB.Text;
        Parameter.ShipTypeStatus = ddlShipTypeStatus.SelectedItem.Text;

        Parameter.ShipmentList = ShipmentList.ToArray();
        Parameter.AttachName = attchname;
        Parameter.LoggedinUserName = Globals.LoggedinUserName();
        Parameter.UserID = Globals.LoggedinUserID() == null ? int.MinValue : Convert.ToInt32(Globals.LoggedinUserID());
        return Parameter;
    }
    //James 2011-04-18 Change for the UI update logic End

    private String UploadAttachments(string IRID)
    {
        string attch1 = "", attch2 = "", attchname = null;

        AttchmentUpload(fuAttachment1, IRID + "_1", out attch1);
        AttchmentUpload(fuAttachment2, IRID + "_2", out attch2);

        if (attch1 != "" && attch2 != "")
        {
            if (attch1 != "")
                attchname = attch1;

            if (attch1 != "")
            {
                if (attchname != "")
                    attchname += "#" + attch2;
                else
                    attchname = attch2;
            }
        }
        return attchname;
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
            res = "No record found";
        else if (errcode == "104")
            res = "Invalid TCType";
        else if (errcode == "105")
            res = "Not Enough Stock";
        else if (errcode == "110")
            res = "Webservice Error";
        else if (errcode == "111")
            res = "Successful";

        return res;


    }

    private bool AttchmentUpload(FileUpload filUpload, string refFileName, out string outFileName)
    {

        bool ret = false;

        outFileName = "";

        // If file field isn’t empty
        if (filUpload.PostedFile != null)
        {
            try
            {
                // Check file size (mustn’t be 0)
                HttpPostedFile myFile = filUpload.PostedFile;
                int nFileLen = myFile.ContentLength;
                if (nFileLen == 0)
                {
                    return false;
                }

                string sFileExtension = Path.GetExtension(myFile.FileName).ToLower();


                string sFilename = refFileName + sFileExtension;

                if (sFilename != "")
                {
                    System.IO.File.Delete(Server.MapPath("~/Attachments/" + sFilename));
                }

                // Read file into a data stream
                byte[] myData = new Byte[nFileLen];
                myFile.InputStream.Read(myData, 0, nFileLen);

                //Save the stream to disk
                System.IO.FileStream newFile = new System.IO.FileStream(Server.MapPath("~/Attachments/" + sFilename), System.IO.FileMode.Create);
                newFile.Write(myData, 0, myData.Length);
                newFile.Close();

                outFileName = sFilename;
                ret = true;
            }
            catch (Exception ex)
            {
                PopupMsg(ex.Message);
                ret = false;
            }
        }

        return ret;
    }

    private DataSet GetShipDataset()
    {
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        dt.Columns.Add("ShipNo");
        dt.Columns.Add("ProdCode");
        dt.Columns.Add("AWB");
        ds.Tables.Add(dt);

        return ds;
    }


    #region Grid events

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

    protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
    {

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            var item = e.Row.DataItem as DataRowView;
            ListItem lt = ddlBatchNo.Items.FindByValue(item.Row.Field<string>("ORSNo"));
            if (lt == null)
            {
                ddlBatchNo.Items.Add(item.Row.Field<string>("ORSNo"));
            }

            var lblShipNo = e.Row.FindControl("lblShipNo") as Label;
            if (lblShipNo != null)
                lblShipNo.Text = item.Row.Field<decimal>("shipno").ToString();

            var lblAWB = e.Row.FindControl("lblAWB") as Label;
            if (lblAWB != null)
                lblAWB.Text = item.Row.Field<string>("ORSNo");

            //if (((Label)row.FindControl("lblShipNo")).Text != dr[0].ToString() && ((Label)row.FindControl("lblAWB")).Text != dr[1].ToString())
        }
    }

    //protected void gvwOrderHeader_DataBound(object sender, EventArgs e)
    //{
    //    this.GridView_DataBound(sender, e);
    //}

    //protected void gvwOrderHeader_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    this.GridView_RowCommand(sender, e);
    //}

    //protected void gvwOrderHeader_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    //{
    //    this.GridView_RowCreated(sender, e);
    //}

    //protected void gvwOrderHeader_RowDataBound(object sender, GridViewRowEventArgs e)
    //{

    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        OrderLine orderline = e.Row.DataItem as OrderLine;

    //        ListItem lt = ddlBatchNo.Items.FindByValue(orderline.BatchNo);
    //        if (lt == null)
    //        {
    //            ddlBatchNo.Items.Add(new ListItem(orderline.BatchNo));
    //        }

    //        var irname = e.Row.FindControl("lblIRName") as Label;
    //        if (orderline.ShipNo.HasValue)
    //            irname.Text = WMSQNDBServiceProxy.wsGetIRNameByShipNo(Globals.LoggedinUserID().Value, orderline.ShipNo.Value);
    //    }
    //}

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
        if (isBulkSearch)
        {
            var xmlDoc = new XmlDocument();
            var xmlNodeParent = xmlDoc.CreateNode(XmlNodeType.Element, "root", "");
            foreach (ListItem listitem in lstSearchValues.Items)
            {
                var xmlNode = xmlDoc.CreateNode(XmlNodeType.Element, "node", "");
                var xmlAttribute = xmlDoc.CreateAttribute("value");
                xmlAttribute.Value = listitem.Value;
                xmlNode.Attributes.Append(xmlAttribute);
                xmlNodeParent.AppendChild(xmlNode);
            }
            xmlDoc.AppendChild(xmlNodeParent);

            var ds = WMSQNDBServiceProxy.wsGetRepOfficeUpdateList(this.CurrentWarehouseID, Globals.LoggedinUserID(),
                        string.Empty, string.Empty, xmlDoc);
            gvwOrderLine.DataSource = ds;
            gvwOrderLine.DataBind();
            Session["dsGetRepOfficeUpdate"] = ds;
        }
        else
        {
            var xmlDoc = new XmlDocument();

            if (txtShipNo.Text.Trim() == string.Empty)
            {
                xmlDoc = null;
            }
            else
            {
                var xmlNodeParent = xmlDoc.CreateNode(XmlNodeType.Element, "root", "");
                var xmlNode = xmlDoc.CreateNode(XmlNodeType.Element, "node", "");
                var xmlAttribute = xmlDoc.CreateAttribute("value");
                xmlAttribute.Value = txtShipNo.Text.Trim();
                xmlNode.Attributes.Append(xmlAttribute);
                xmlNodeParent.AppendChild(xmlNode);
                xmlDoc.AppendChild(xmlNodeParent);
            }

            var orsno = ddlBatchNo.SelectedValue == string.Empty ? txtORSNo.Text.Trim() : ddlBatchNo.SelectedValue;
            var ds = WMSQNDBServiceProxy.wsGetRepOfficeUpdateList(this.CurrentWarehouseID, Globals.LoggedinUserID(),
                       txtIRID.Text.Trim(), orsno, xmlDoc);
            gvwOrderLine.DataSource = ds;
            gvwOrderLine.DataBind();
            Session["dsGetRepOfficeUpdate"] = ds;
        }

        //gvwOrderLine.DataBind();
        //ViewState["LastSearchBy"] = lastSearch;

        //bool call2Ws = true;

        //if (lastSearch.Equals("SearchByWMSSO"))
        //    call2Ws = false;

        //if (lastSearch.Equals("SearchByReship"))
        //    call2Ws = false;

        //if (call2Ws)
        //{
        //    #region Bulk Search

        //    int SearchType = 1;
        //    StringBuilder Searchlist = new StringBuilder();

        //    if (isSearchByShip)
        //    {
        //        SearchType = 1;
        //        foreach (ListItem lt in lstSearchValues.Items)
        //        {
        //            Searchlist.Append(lt.Value + ",");
        //        }
        //    }
        //    else
        //    {
        //        //SearchType = 2;
        //        //foreach (ListItem lt in lstProducts.Items)
        //        //{
        //        //    Searchlist.Append(lt.Value + ",");
        //        //}
        //    }

        //    if (isBulkSearch)
        //    {
        //        if (Searchlist.Length <= 0)
        //        {
        //            if (SearchType == 1)
        //                lblMsg.Text = "Please add list of ShipNos to search list before you search.";
        //            else
        //                lblMsg.Text = "Please add list of Products  to search list  before you search.";

        //            return;
        //        }
        //    }

        //    #endregion

        //    // Get Data from WMS
        //    SubOrderType subOrderType = SubOrderType.RepOfficeOutgoing;

        //    if (isBulkSearch)
        //    {
        //        gvwOrderLine.DataSource = WMSQNDBServiceProxy.wsGetRepOfficeUpdateList(this.CurrentWarehouseID, Globals.LoggedinUserID(),
        //                    string.Empty, string.Empty, null);
        //        gvwOrderLine.DataBind();

        //        //gvwOrderHeader.DataSource = OrderLine.GetSOList(SearchType, Convert.ToInt32(OrderType.RepOfficeOutgoing), 
        //        //Convert.ToInt32(subOrderType), Searchlist.ToString().Remove(Searchlist.ToString().LastIndexOf(","), 1), 
        //        //OrderlineStatus.Pending, this.CurrentWarehouseID, (Byte)OrderStatus.Pending, true);
        //        //ddlBatchNo.Items.Clear();
        //        //ddlBatchNo.Items.Add(new ListItem("All ORS Nos", ""));
        //        //gvwOrderHeader.DataBind();
        //    }
        //    else
        //    {
        //        Int64? ProductID = null;

        //        DateTime? orderdate = null;
        //        int? userid = null;

        //        //if (ddlUserUserIDList.SelectedValue != "")
        //        //    userid = Convert.ToInt32(ddlUserUserIDList.SelectedValue);


        //        string batchno = "";
        //        if (txtORSNo.Text != "")
        //            batchno = txtORSNo.Text;
        //        if (ddlBatchNo.SelectedValue != "")
        //            batchno = ddlBatchNo.SelectedValue;

        //        //gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.RepOfficeOutgoing), 
        //        //    Convert.ToInt32(subOrderType), 
        //        //    ddlValidCountryCountryCodeList.SelectedValue, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending, 
        //        //    this.CurrentWarehouseID, (Byte)OrderStatus.Pending, ddlCourier2.SelectedValue, 
        //        //    batchno, txtLotNo.Text, true, userid, orderdate);
        //        //gvwOrderHeader.DataSource = OrderLine.GetSOList(ProductID, Convert.ToInt32(OrderType.RepOfficeOutgoing),
        //        //    Convert.ToInt32(subOrderType),
        //        //    string.Empty, YearFrom, YearTo, WeekFrom, weekTo, shipno, txtIRID.Text, OrderlineStatus.Pending,
        //        //    this.CurrentWarehouseID, (Byte)OrderStatus.Pending, string.Empty,
        //        //    batchno, string.Empty, true, userid, orderdate);

        //        gvwOrderLine.DataSource = WMSQNDBServiceProxy.wsGetRepOfficeUpdateList(this.CurrentWarehouseID, Globals.LoggedinUserID(),
        //           txtIRID.Text, txtORSNo.Text.Trim(), null);
        //        gvwOrderLine.DataBind();

        //        ddlBatchNo.Items.Clear();
        //        ddlBatchNo.Items.Add(new ListItem("All ORS Nos", ""));
        //        gvwOrderLine.DataBind();
        //    }
        //}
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

            //if (lstProducts.Items.Count > 0)
            //{
            //    lstProducts.Visible = true;
            //    btnRemoveSearchByProd.Visible = true;
            //    btnSearchByProd.Visible = true;
            //}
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


        //if (lstProducts.Items.Count > 0)
        //{
        //    if (lstProducts.SelectedIndex > -1)
        //        lstProducts.Items.RemoveAt(lstProducts.SelectedIndex);
        //}

        //if (lstProducts.Items.Count == 0)
        //{
        //    lstProducts.Visible = false;
        //    btnRemoveSearchByProd.Visible = false;
        //    btnSearchByProd.Visible = false;
        //}
    }

    protected void gvwOrderLine_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        var dataset = Session["dsGetRepOfficeUpdate"] as DataSet;
        if (dataset == null)
            return;

        gvwOrderLine.PageIndex = e.NewPageIndex;
        gvwOrderLine.DataSource = dataset;
        gvwOrderLine.DataBind();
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
        else
        {
            showAll();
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
        if (gvwOrderLine.Rows.Count > 0)
        {
            GridViewExportUtil.Export("ShipmentList", gvwOrderLine);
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
                                foreach (GridViewRow row in gvwOrderLine.Rows)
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