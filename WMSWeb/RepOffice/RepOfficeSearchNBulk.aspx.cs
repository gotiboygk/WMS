using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.Linq;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using QI.UI.Admin;
using QI.WS;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using QI;
using System.Threading;
using Microsoft.Web.Services3.Security.Tokens;
using QI.BLL.WMS;

public partial class RepOffice_RepOfficeSearchNBulk : AdminBasePage
{
    #region Private Members

    private const string SOStatus = "Normal Outstanding";

    #endregion

    private QI.BLL.WMS.WarehouseSuppliment _currentWareHouse;
    private QI.BLL.WMS.WarehouseSuppliment CurrentWareHouse
    {
        get
        {
            if (_currentWareHouse == null)
            {
                _currentWareHouse = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                //_currentWareHouse = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(WarehouseSuppID);
            }

            return _currentWareHouse;
        }
    }

    private Dictionary<string, int> _inventoryQty;
    private Dictionary<string, int> InventoryQty
    {
        get
        {
            if (_inventoryQty == null)
                _inventoryQty = new Dictionary<string, int>();

            return _inventoryQty;
        }
    }

    #region Page Events

    protected void Page_Load(object sender, EventArgs e)
    {
        SetPage();
    }

    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
        SetFormDescription();

        udpIRIDSearch.Visible = (lstIRID.Items.Count > 0);
        udpShipSearch.Visible = (lstShipNo.Items.Count > 0);
        btnRemoveSearchByIRID.Visible = (lstIRID.Items.Count > 0);
        btnRemoveSearchByShip.Visible = (lstShipNo.Items.Count > 0);
        btnIRIDSearch.Visible = (lstIRID.Items.Count > 0);
        btnSSearch.Visible = (lstShipNo.Items.Count > 0);
    }

    #endregion

    #region Button Events

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            var dsShipmentInfo = Session["RepOfficeSearch_DataSource"] as DataSet;
            var dsAddShipmentInfo = Session["RepOfficeSearch_AdditionalDataSource"] as DataSet;

            if (dsShipmentInfo == null || dsShipmentInfo.Tables.Count == 0)
                return;

            if (dsAddShipmentInfo == null || dsAddShipmentInfo.Tables.Count == 0)
            {
                dsAddShipmentInfo = dsShipmentInfo.Clone();
                dsAddShipmentInfo.Tables[0].Clear();
                Session.Add("RepOfficeSearch_AdditionalDataSource", dsAddShipmentInfo);
            }

            foreach (GridViewRow dvRow in gvShipmentInfo.Rows)
            {
                var chkCheck = dvRow.FindControl("chkCheck") as CheckBox;
                var txtSerialNo = dvRow.FindControl("txtSerialNo") as TextBox;
                if (chkCheck == null || !chkCheck.Checked)
                    continue;

                var shipno = gvShipmentInfo.DataKeys[dvRow.RowIndex].Value;

                var shipment = (from rShipmentInfo in dsShipmentInfo.Tables[0].AsEnumerable()
                                where rShipmentInfo.Field<decimal>("ShipNo") == (decimal)gvShipmentInfo.DataKeys[dvRow.RowIndex].Value
                                select rShipmentInfo).FirstOrDefault();

                if (shipment == null)
                    continue;

                //search add shipment grid
                var ashipment = (from aShipmentInfo in dsAddShipmentInfo.Tables[0].AsEnumerable()
                                 where aShipmentInfo.Field<decimal>("ShipNo") == (decimal)gvShipmentInfo.DataKeys[dvRow.RowIndex].Value
                                 select aShipmentInfo).FirstOrDefault();

                if (ashipment != null)
                {
                    continue;
                }


                var ordernum = shipment.Field<string>("OrderNum");
                var itemno = shipment.Field<int>("ItemNo");
                var prodcode = shipment.Field<string>("ProdCode");
                var isreship = shipment.Field<bool>("IsReShip");

                var errorMessage = IsValidSerialNo(dsAddShipmentInfo, txtSerialNo.Text, ordernum, itemno, prodcode, isreship);
                if (errorMessage != string.Empty)
                {
                    dvRow.ForeColor = System.Drawing.Color.Red;
                    dvRow.ToolTip = errorMessage;
                    PopupMsg(errorMessage);
                    return;
                }

                shipment["IsSelected"] = true;
                shipment["SerialNo"] = txtSerialNo.Text;
                dsAddShipmentInfo.Tables[0].Rows.Add(shipment.ItemArray);
            }

            gvShipmentInfo.DataSource = dsShipmentInfo;
            gvShipmentInfo.DataBind();

            gvAddShipment.DataSource = dsAddShipmentInfo;
            gvAddShipment.DataBind();

            pFooter.Visible = dsAddShipmentInfo.Tables.Count > 0 && dsAddShipmentInfo.Tables[0].Rows.Count > 0;
        }
        catch (Exception ex)
        {

            throw;
        }
    }

    protected void btnPacked_Click(object sender, EventArgs e)
    {
        var shipments = new List<QI.BLL.Inventory.ShipmentInfo>();
        var dsAddShipmentInfo = Session["RepOfficeSearch_AdditionalDataSource"] as DataSet;
        if (dsAddShipmentInfo == null)
            return;

        var shiplist = string.Empty;
        var errMsg = string.Empty;

        //CR000288
        var dtoList = new System.Collections.Generic.List<SOMSWebService.SOListDisplayDTO>();

        try
        {
            foreach (GridViewRow dvRow in gvAddShipment.Rows)
            {
                var chkCheck = dvRow.FindControl("chkCheck1") as CheckBox;
                //var chkCustomKit = dvRow.FindControl("chkCustomKit") as CheckBox;
                var ddlBomLotID = dvRow.FindControl("ddlBomLotID") as DropDownList;
                var txtSerialNo = dvRow.FindControl("txtSerialNo") as TextBox;
                if (chkCheck == null || !chkCheck.Checked)
                    continue;

                var shipno = gvAddShipment.DataKeys[dvRow.RowIndex].Value;
                var drwShipment = (from rNewShipment in dsAddShipmentInfo.Tables[0].AsEnumerable()
                                   where rNewShipment.Field<decimal>("ShipNo") == (decimal)gvAddShipment.DataKeys[dvRow.RowIndex].Value
                                   select rNewShipment).FirstOrDefault();

                if (drwShipment == null)
                    continue;

                var shipment = new QI.BLL.Inventory.ShipmentInfo();
                shipment.ShipNo = Convert.ToDecimal(drwShipment["ShipNo"]);
                shipment.ProdCode = drwShipment["ProdCode"].ToString();
                shipment.Quantity = Convert.ToInt32(drwShipment["Quantity"]);
                shipment.SerialNo = drwShipment["SerialNo"].ToString();

                shiplist = string.IsNullOrEmpty(shiplist) ? shipment.ShipNo.ToString() : shiplist + "," + shipment.ShipNo.ToString();
                shipments.Add(shipment);


                //CR000288
                var soListDisplaydto = new SOMSWebService.SOListDisplayDTO();
                soListDisplaydto.RowIndex = dvRow.RowIndex;
                soListDisplaydto.ShipNo = shipno.ToString();
                dtoList.Add(soListDisplaydto); 
            }


            if (shipments.Count == 0)
            {
                PopupMsg("Please select Items to create outgoing slip.");
                return;
            }

            var datetimeInfo = new System.Globalization.DateTimeFormatInfo();
            datetimeInfo.ShortDatePattern = "dd/MM/yyyy";

            DateTime inputdate;

            try
            {
                inputdate = Convert.ToDateTime(txtOrderDate.Text, datetimeInfo);
            }
            catch (FormatException)
            {
                errMsg = "RepOffice - RepOfficeSearchNBulk UI error: invalid datetime value";
                WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", errMsg, 
                    Globals.LoggedinUserID().Value, string.Format("User Input: {0}", txtOrderDate.Text));
                PopupMsg("Date format is invalid.");
                return;
            }

            //START CR000288

            var somsws = new SOMSWebService.SOMSService();
            var solist = somsws.wsCheckAllowGIDeliveryOrder(ConfigurationManager.AppSettings["SOMSPass"].ToString(), dtoList.ToArray());

            if (solist.Where(t => t.IsError).Count() > 0)
            {
                foreach (var item in solist.Where(t => t.IsError))
                {
                    var row = gvAddShipment.Rows[item.RowIndex];
                    var chkCheck = row.FindControl("chkCheck1") as CheckBox;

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
            //END CR000288

            errMsg = WMSQNDBServiceProxy.wsProcessRepOffice(shipments.ToArray(), Globals.LoggedinUserID().Value, Globals.LoggedinUserName(), this.CurrentWarehouseID, txtRecpName.Text,
                txtRecpIRID.Text, inputdate, txtLineInfo.Text);
            //errMsg = WMSQNDBServiceProxy.wsProcessRepOffice(shipments.ToArray(), Globals.LoggedinUserID().Value, Globals.LoggedinUserName(), WarehouseSuppID, txtRecpName.Text,
            //    txtRecpIRID.Text, inputdate, txtLineInfo.Text);

            if (string.IsNullOrEmpty(errMsg))
            {
                System.Text.StringBuilder script = new System.Text.StringBuilder();
                script.Append(@"parent.GetParentModelPopup1('Outgoing Slip','<iframe src=\'RepOffice/OutgoingSlip.aspx?vikatakavi=");
                script.Append(shiplist);
                script.Append(@"\' width=\'100%\' height=\'500px\' title=\'Outgoing Slip\' ></iframe>');");
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "scrip_outgoinglist", script.ToString(), true);

                pFooter.Visible = false;
                dsAddShipmentInfo.Tables[0].Clear();
                gvAddShipment.DataSource = dsAddShipmentInfo;
                gvAddShipment.DataBind();
            }
            else
            {
                PopupMsg(errMsg);
                if (errMsg.IndexOf(":") > 0)
                {
                    int index = errMsg.IndexOf(":");

                    if (IsNumeric(errMsg.Substring(0, errMsg.IndexOf(":"))))
                    {
                        string no = errMsg.Substring(0, errMsg.IndexOf(":"));
                        foreach (GridViewRow dvRow in gvAddShipment.Rows)
                        {
                            var shipno = gvAddShipment.DataKeys[dvRow.RowIndex].Value.ToString();
                            if (shipno == errMsg.Substring(0, errMsg.IndexOf(":")))
                            {
                                dvRow.ForeColor = System.Drawing.Color.Red;
                                dvRow.ToolTip = errMsg;
                                return;
                            }

                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            errMsg = string.Format("RepOffice - RepOfficeSearchNBulk UI error: {0}", ex.Message);
            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", errMsg, Globals.LoggedinUserID().Value, ex.StackTrace);
            PopupMsg(errMsg);
        }

        return;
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

    protected void btnIRIDDownload_Click(object sender, EventArgs e)
    {
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.ClearContent();
        Response.ContentType = "application/ms-excel";
        Response.AppendHeader("Content-Disposition", "attachment; filename=IRIDSearchTemplate.xls");
        Response.TransmitFile(Server.MapPath("~/Includes/Resources/IRIDSearchTemplate.xls"));
        Response.End();
    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(fuExcel.FileName))
        {
            PopupMsg("No file is selected");
            return;
        }

        try
        {
            var excelReader = new Excel.ExcelDataReader(fuExcel.FileContent, true);
            fuExcel.FileContent.Close();
            var ds = excelReader.WorkbookData;    // get the first worksheet of the workbook   
            var dt = excelReader.WorkbookData.Tables[0];

            if (dt.Rows.Count > 0 && dt.Columns.Count == 1)
            {
                foreach (DataRow row in dt.Rows)
                {
                    if (row[0] == DBNull.Value)
                        continue;

                    if (Globals.IsNumeric(row[0]))
                        lstShipNo.Items.Add(new ListItem(row[0].ToString(), row[0].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "Invalid file", Globals.LoggedinUserID().Value, ex.Message);
            PopupMsg("Invalid file content / format to upload, please check");
        }
    }

    protected void btnIRIDUpload_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(fuIRIDExcel.FileName))
        {
            PopupMsg("No file is selected");
            return;
        }

        try
        {
            var excelReader = new Excel.ExcelDataReader(fuIRIDExcel.FileContent, true);
            fuIRIDExcel.FileContent.Close();
            var ds = excelReader.WorkbookData;    // get the first worksheet of the workbook   
            var dt = excelReader.WorkbookData.Tables[0];

            if (dt.Rows.Count > 0 && dt.Columns.Count == 1)
            {
                foreach (DataRow row in dt.Rows)
                {
                    if (row[0] == DBNull.Value)
                        continue;

                    lstIRID.Items.Add(new ListItem(row[0].ToString(), row[0].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", "Invalid file", Globals.LoggedinUserID().Value, ex.Message);
            PopupMsg("Invalid file content / format to upload, please check");
        }
    }

    protected void btnVSearch_Click(object sender, EventArgs e)
    {
        ViewState["Search"] = "btnVSearch";
        SearchByVariable();
    }

    protected void btnSSearch_Click(object sender, EventArgs e)
    {
        ViewState["Search"] = "btnSSearch";
        SearchByShipNo();
    }

    protected void btnIRIDSearch_Click(object sender, EventArgs e)
    {
        ViewState["Search"] = "btnPSearch";
        SearchByIRID();
    }

    protected void btnAddSearchByShip_Click(object sender, EventArgs e)
    {
        if (lstShipNo.Items.FindByValue(txtSShipNo.Text) != null)
            return;

        lstShipNo.Items.Add(new ListItem(txtSShipNo.Text.Trim(), txtSShipNo.Text.Trim()));
        btnAddSearchByShip.Visible = true;
        btnRemoveSearchByShip.Visible = true;
    }

    protected void btnAddSearchByIRID_Click(object sender, EventArgs e)
    {
        if (lstIRID.Items.FindByValue(txtSIRID.Text) != null)
            return;

        lstIRID.Items.Add(new ListItem(txtSIRID.Text.Trim(), txtSIRID.Text.Trim()));
        btnAddSearchByIRID.Visible = true;
        btnRemoveSearchByIRID.Visible = true;
    }

    protected void btnRemoveSearchByShip_Click(object sender, EventArgs e)
    {
        if (lstShipNo.SelectedIndex == -1)
            return;

        lstShipNo.Items.RemoveAt(lstShipNo.SelectedIndex);
    }

    protected void btnRemoveSearchByIRID_Click(object sender, EventArgs e)
    {
        if (lstIRID.SelectedIndex == -1)
            return;

        lstIRID.Items.RemoveAt(lstIRID.SelectedIndex);
    }

    //protected void chkCustomKit_CheckedChanged(object sender, EventArgs e)
    //{
    //    //var chkCustomKit = sender as CheckBox;

    //    ////get checkbox by events sender, 
    //    ////give up the process if the sender is change (suppose unknown exception)
    //    //if (chkCustomKit == null)
    //    //    return;

    //    ////Get current row by using existing contorls
    //    ////give up the process if the parent type is changed
    //    //var gvr = chkCustomKit.Parent.Parent as GridViewRow;
    //    //if (gvr == null)
    //    //    return;

    //    ////get custom kit dropdown by contorl id
    //    ////give up the process if the contorl id type is changed
    //    //var ddlBomLotID = gvr.FindControl("ddlBomLotID") as DropDownList;
    //    //if (ddlBomLotID == null)
    //    //    return;

    //    ////if the checkbox is not checked, remove all the dropdown items (to reduce the size of either session or viewstate)
    //    ////and hidden the contorl
    //    //if (!chkCustomKit.Checked)
    //    //{
    //    //    ddlBomLotID.Items.Clear();
    //    //    ddlBomLotID.Visible = false;
    //    //    return;
    //    //}

    //    ////get prodcode from the hidden value
    //    //var hdfProdCode = gvr.FindControl("hdfProdCode") as HiddenField;
    //    //if (hdfProdCode == null)
    //    //    return;

    //    ////else case (if contorl and require value are existed)
    //    //ddlBomLotID.Visible = true;
    //    //var prodSupp = ProductSuppliment.GetProductSupplimentByCode(hdfProdCode.Value);
    //    //if (prodSupp == null)
    //    //    return;

    //    ////get custom kit by prodsupplimentid (=assembly id) and bind it into dropdown list
    //    //var dtTemp = WMSServiceProxy.GetCustomKitFGTransDailySeqID(Globals.LoggedinUserID(), CurrentWareHouse.WarehouseSupplID, prodSupp.ProductSupplimentID);
    //    //if (dtTemp != null && dtTemp.Tables.Count > 0)
    //    //{
    //    //    ddlBomLotID.DataSource = new DataView(dtTemp.Tables[0], "AssemblyID='" + prodSupp.ProductSupplimentID.ToString() + "'", "ID", DataViewRowState.CurrentRows);
    //    //    ddlBomLotID.DataBind();
    //    //    ddlBomLotID.Items.Insert(0, new ListItem("Select Seq Lot", "0"));
    //    //}
    //    //else
    //    //{
    //    //    ddlBomLotID.Items.Insert(0, new ListItem("Not Available", "0"));
    //    //}
    //}

    #endregion

    #region Grid Events

    protected void gvAddShipment_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }

    protected void gvAddShipment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }

    protected void gvAddShipment_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }

    protected void gvAddShipment_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        var shipment = e.Row.DataItem as DataRowView;
        if (shipment == null)
            return;

        var hdfProdCode = e.Row.FindControl("hdfProdCode") as HiddenField;
        if (hdfProdCode == null)
            return;

        var prodcode = shipment.Row.Field<string>("ProdCode");
        hdfProdCode.Value = prodcode;
    }

    protected void gvAddShipment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        var datasource = Session["RepOfficeSearch_AdditionalDataSource"] as DataSet;

        if (datasource != null)
        {
            gvAddShipment.PageIndex = e.NewPageIndex;
            gvAddShipment.DataSource = datasource;
            gvAddShipment.DataBind();
        }
    }

    protected void gvShipmentInfo_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }

    protected void gvShipmentInfo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }

    protected void gvShipmentInfo_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }

    protected void gvShipmentInfo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        var shipment = e.Row.DataItem as DataRowView;
        if (shipment == null)
            return;

        var isSelected = shipment.Row["IsSelected"];
        var serialNo = shipment.Row["SerialNo"];
        var prodcode = shipment.Row["ProdCode"].ToString();
        var reqQty = Convert.ToInt32(shipment.Row["Quantity"]);
        var chkCheck = e.Row.FindControl("chkCheck") as CheckBox;
        var txtSerialNo = e.Row.FindControl("txtSerialNo") as TextBox;
        int dbQty = 0;

        if (InventoryQty.ContainsKey(prodcode))
        {
            dbQty = InventoryQty[prodcode];
        }
        else
        {
            dbQty = WMSQNDBServiceProxy.wsGetOutgoingStock(Globals.LoggedinUserID().Value, this.CurrentWarehouseID, prodcode, 12);
            //dbQty = WMSQNDBServiceProxy.wsGetOutgoingStock(Globals.LoggedinUserID().Value, WarehouseSuppID, prodcode, 12);
            InventoryQty.Add(prodcode, dbQty);
        }

        if (reqQty > dbQty)
        {
            chkCheck.Checked = false;
            chkCheck.Visible = false;
            return;
        }

        if (chkCheck == null || txtSerialNo == null)
            return;

        if (isSelected == DBNull.Value || !(bool)isSelected)
            return;

        chkCheck.Checked = false;
        chkCheck.Visible = false;
        txtSerialNo.Text = serialNo == DBNull.Value ? string.Empty : (string)serialNo;
        txtSerialNo.ReadOnly = true;
        e.Row.ForeColor = System.Drawing.Color.Green;
    }

    protected void gvShipmentInfo_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        var datasource = Session["RepOfficeSearch_DataSource"] as DataSet;

        if (datasource != null)
        {
            gvShipmentInfo.PageIndex = e.NewPageIndex;
            gvShipmentInfo.DataSource = datasource;
            gvShipmentInfo.DataBind();
        }
    }

    #endregion

    #region Business Logic Handler

    /// <summary>
    /// Is vaild serial no to process
    /// </summary>
    /// <param name="dsAddShipmentInfo">temp dataset for add shipment logic</param>
    /// <param name="serialno">serial no</param>
    /// <param name="orderno">order no</param>
    /// <param name="itemno">item no</param>
    /// <param name="prodcode">product code</param>
    /// <param name="isreship">isreship</param>
    /// <returns></returns>
    private string IsValidSerialNo(DataSet dsAddShipmentInfo, string serialno, string orderno, int itemno, string prodcode, bool isreship)
    {
        List<string> serialnos = Session["SerialNos"] as List<string>;
        if (serialnos == null)
            serialnos = new List<string>();

        //CR000369 - only check length
        if (serialno.Length > 20)
            return "Serial No cannot longer than 20 characters!!";


        //CR000369 - Commented for exclude validation
        //if (!WMSQNDBServiceProxy.wsGetSerialNumProduct(Globals.LoggedinUserID().Value, prodcode))
        //{
        //    if (serialnos.Contains(serialno.ToUpper()))
        //        return "Serial Number already exists!";

        //    return string.Empty;
        //}

        ////Example
        ////SN 26510A000000
        ////Description
        ////256 is a product code
        ////10 is the two last number of the production year
        ////A is the batch number (A - Z)
        ////000000 is the serial number (6 digits)
        //if (string.IsNullOrEmpty(serialno))
        //    return "Please enter Serial No.";

        //if (serialno.Length != 12)
        //    return "Serial No must be 12 characters!!";

        //if (!IsNumeric(serialno.Substring(3, 2)))
        //    return "Invalid Serial No.!";

        //if (!IsAlphabetic(serialno.Substring(5, 1)))
        //    return "Invalid Serial No.!";

        //if (!IsNumeric(serialno.Substring(6, 6)))
        //    return "Invalid Serial No.!";

        //var item = serialno.Substring(0, 3);
        //if (item != WMSQNDBServiceProxy.wsGetSerialNum(Globals.LoggedinUserID().Value).Substring(0, 3))
        //{
        //    return "Invalid Serial No.!";
        //}

        ////Ori
        ////if (isreship)
        ////{
        ////    if (WMSQNDBServiceProxy.wsCheckExSerailNumForReship(Globals.LoggedinUserID().Value, orderno, itemno, prodcode, serialno))
        ////    {
        ////        return "Serial Number already exists!";
        ////    }
        ////}
        ////else
        ////{
        ////    if (WMSQNDBServiceProxy.wsCheckSerialNum(Globals.LoggedinUserID().Value, serialno))
        ////    {
        ////        return "Serial Number already exists!";
        ////    }
        
        ////Not reship case, itself cannot do the shipment again.
        ////    if (WMSQNDBServiceProxy.wsCheckExSerailNum(Globals.LoggedinUserID().Value, orderno, itemno, prodcode, serialno))
        ////    {
        ////        return "Serial Number already exists!";
        ////    }
        ////}

        //////reason to check isReship, if SN table using the same SN not itself, cannot use, means isReship can use back itself SN,.
        ////// this checking is include in the scenario, because if the shipment isReship, it self old shipment dy in cancelled 101.
        ////if (!wsCheckValidSerialNumber(Globals.LoggedinUserID().Value, orderno, itemno, prodcode, serialno))
        ////    return "Serial Number already exists!";

        ////Not reship case, itself cannot do the shipment again.
        //if (!isreship)
        //{
        //    if (WMSQNDBServiceProxy.wsCheckExSerailNum(Globals.LoggedinUserID().Value, orderno, itemno, prodcode, serialno))
        //    {
        //        return "Serial Number already exists!";
        //    }
        //}


        ////check duplicated
        //if (dsAddShipmentInfo.Tables.Count > 0)
        //{
        //    var existingSerialNo = dsAddShipmentInfo.Tables[0].AsEnumerable().Where(t => t.Field<string>("SerialNo").ToUpper() == serialno.ToUpper());
        //    if (existingSerialNo.Count() > 0)
        //        return "Serial Number already exists!";
        //}

        //serialnos.Add(serialno.ToUpper());
        //Session["SerialNos"] = serialnos;

        return string.Empty;
    }

    private bool IsNumeric(string p)
    {
        var items = p.ToCharArray();

        foreach (var item in items)
        {
            if (char.IsNumber(item))
                continue;

            return false;
        }

        return true;
    }

    private bool IsAlphabetic(string p)
    {
        var items = p.ToCharArray();

        foreach (var item in items)
        {
            if (char.IsLetter(item))
                continue;

            return false;
        }

        return true;
    }

    private void GetDataFromWebservice()
    {
        //var wmsservice = new WMSWebService();

        if (!CurrentWareHouse.WarehouseID.HasValue)
            return;

        WMSWebService.wsGetShipmentInfoAsync(ConfigurationManager.AppSettings["ISMPass"].ToString(),
           string.Empty, string.Empty, 0, 0, 0, 0, 0, txtIRID.Text, SOStatus, CurrentWareHouse.WarehouseID.Value, string.Empty);
        //ISMService.wsGetShipmentInfoAsync(ConfigurationManager.AppSettings["ISMPass"].ToString(),
        //    string.Empty, string.Empty, 0, 0, 0, 0, 0, txtIRID.Text, SOStatus, CurrentWareHouse.WarehouseID.Value, string.Empty);
    }

    private void SearchByVariable()
    {
        var shipno = string.IsNullOrEmpty(txtShipNo.Text) ? 0 : Convert.ToDecimal(txtShipNo.Text);

        var result = WMSQNDBServiceProxy.wsGetShipmentInfo(Globals.LoggedinUserID().Value,
            string.Empty, string.Empty, 0, 0, 0, 0,
            shipno, txtIRID.Text, SOStatus, CurrentWareHouse.WarehouseID.Value, string.Empty, 1);

        //START CR000288 
        var InvalidShipmentList = this.CheckInvalidShipment(0, txtIRID.Text.Trim(), shipno, new DataSet());
        var finalResult = this.RemoveInvalidShipment(result, InvalidShipmentList);
        //END CR000288

        if (finalResult.Tables.Count > 0)
        {
            result.Tables[0].Columns.Add("IsSelected", typeof(bool));
            result.Tables[0].Columns.Add("SerialNo", typeof(string));
            Session.Add("RepOfficeSearch_DataSource", result);
            gvShipmentInfo.DataSource = result;
            gvShipmentInfo.DataBind();

            btnAdd.Visible = (gvShipmentInfo.Rows.Count > 0);
        }
    }

    private void SearchByShipNo()
    {
        var ds = new DataSet();
        var dt = new DataTable();
        dt.Columns.Add("SearchValue", typeof(string));
        foreach (ListItem item in lstShipNo.Items)
        {
            dt.Rows.Add(new object[] { item.Value });
        }
        ds.Tables.Add(dt);

        var result = WMSQNDBServiceProxy.wsGetShipmentInfo_bulk(Globals.LoggedinUserID().Value,
            1, ds, "Normal Outstanding", CurrentWareHouse.WarehouseID, 1);


        ////START CR000288 
        //foreach (ListItem item in lstShipNo.Items)
        //{
        //    var localOrders = this.GetOrderHeaderOrderLine(0, "", 0, 0, 0, 0, Convert.ToDecimal(item.Value), "", (int)CurrentWareHouse.WarehouseID);
        //    foreach (OrderLine orderline in localOrders)
        //    {
        //        for (int i = 0; i < result.Tables[0].Rows.Count; i++)
        //        {
        //            if (result.Tables[0].Rows[i]["ShipNo"].ToString() == orderline.ShipNo.ToString())
        //            {
        //                result.Tables[0].Rows[i].Delete();
        //            }

        //        }
        //    }
        //}
        ////END CR000288

        //START CR000288 
        var InvalidShipmentList = this.CheckInvalidShipment(1, "", 0, ds);
        var finalResult = this.RemoveInvalidShipment(result, InvalidShipmentList);
        //END CR000288


        if (finalResult.Tables.Count > 0)
        {
            result.Tables[0].Columns.Add("IsSelected", typeof(bool));
            result.Tables[0].Columns.Add("SerialNo", typeof(string));
            Session.Add("RepOfficeSearch_DataSource", result);
            gvShipmentInfo.DataSource = result;
            gvShipmentInfo.DataBind();

            btnAdd.Visible = (gvShipmentInfo.Rows.Count > 0);
        }
    }

    private void SearchByIRID()
    {
        var ds = new DataSet();
        var dt = new DataTable();
        dt.Columns.Add("SearchValue", typeof(string));
        foreach (ListItem item in lstIRID.Items)
        {
            dt.Rows.Add(new object[] { item.Value });
        }
        ds.Tables.Add(dt);

        var id = CurrentWareHouse.WarehouseID;
        WMSQNDBServiceProxy.UseDefaultCredentials = true;
        var result = WMSQNDBServiceProxy.wsGetShipmentInfo_bulk(Globals.LoggedinUserID().Value, 3, ds, "Normal Outstanding", id, 1);

        ////START CR000288 
        //foreach (ListItem item in lstIRID.Items)
        //{
        //    var localOrders = this.GetOrderHeaderOrderLine(0, "", 0, 0, 0, 0, 0, item.Value.ToString(), (int)CurrentWareHouse.WarehouseID);
        //    foreach (OrderLine orderline in localOrders)
        //    {
        //        for (int i = 0; i < result.Tables[0].Rows.Count; i++)
        //        {
        //            if (result.Tables[0].Rows[i]["ShipNo"].ToString() == orderline.ShipNo.ToString())
        //            {
        //                result.Tables[0].Rows[i].Delete();
        //            }

        //        }
        //    }
        //}
        ////END CR000288

        //START CR000288 
        var InvalidShipmentList = this.CheckInvalidShipment(2, "", 0, ds);
        var finalResult = this.RemoveInvalidShipment(result, InvalidShipmentList);
        //END CR000288

        if (finalResult.Tables.Count > 0)
        {
            result.Tables[0].Columns.Add("IsSelected", typeof(bool));
            result.Tables[0].Columns.Add("SerialNo", typeof(string));
            Session.Add("RepOfficeSearch_DataSource", result);
            gvShipmentInfo.DataSource = result;
            gvShipmentInfo.DataBind();

            btnAdd.Visible = (gvShipmentInfo.Rows.Count > 0);
        }
    }

    //private void InitialProdDropDown(QI.BLL.Inventory.ProductInfo[] items)
    //{
    //    ddlProdName.DataSource = items;
    //    //ddlBProdName.DataSource = items;
    //    ddlProdName.DataBind();
    //    //ddlBProdName.DataBind();

    //    ddlProdCode.DataSource = items.OrderBy(t => t.ProdCode);
    //    //ddlBProdCode.DataSource = items.OrderBy(t => t.ProdCode);
    //    ddlProdCode.DataBind();
    //    //ddlBProdCode.DataBind();


    //    ddlProdName.Items.Insert(0, new ListItem("--Search By Product Name--", ""));
    //    ddlProdCode.Items.Insert(0, new ListItem("--Search By Product Code--", ""));
    //    //ddlBProdName.Items.Insert(0, new ListItem("--Search By Product Name--", ""));
    //    //ddlBProdCode.Items.Insert(0, new ListItem("--Search By Product Code--", ""));
    //}

    private void _qndbproxy_wsGetProductSupplimentListCompleted(object sender, QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventArgs e)
    {
        if (e.Result.Count() > 0)
        {
            //InitialProdDropDown(e.Result);
            //Page.Cache.Insert("ProductList", e.Result);
        }
    }

    private void _qndbproxy_wsProcessRepOfficeCompleted(object sender, QI.BLL.Inventory.wsProcessRepOfficeCompletedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.Result))
        {
            var dsAddShipmentInfo = Session["RepOfficeSearch_AdditionalDataSource"] as DataSet;

            string script = String.Format(@"parent.GetParentModelPopup1('Outgoing Slip','<iframe src=\'RepOffice/OutgoingSlip.aspx?vikatakavi=" +
                e.UserState + @"\' width=\'100%\' height=\'500px\' title=\'Outgoing Slip\' ></iframe>');");
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "scrip_outgoinglist", script, true);

            pFooter.Visible = false;
            dsAddShipmentInfo.Tables[0].Clear();
            gvAddShipment.DataSource = dsAddShipmentInfo;
            gvAddShipment.DataBind();
            GetDataFromWebservice();
            return;
        }

        PopupMsg(e.Result);
    }

#endregion

    #region Form Setting

    private void SetPage()
    {
        //var validCountries = Session["ValidCountries"] as QI.BLL.Inventory.ValidCountry.ListValidCountry;
        //if (validCountries == null)
        //{
        //    validCountries = QI.BLL.Inventory.ValidCountry.GetValidCountries();
        //    Session.Add("ValidCountries", validCountries);
        //}

        //ddlCountryCode.DataSource = validCountries;
        //ddlCountryCode.DataBind();

        //Get product dropdown list
        //if (Page.Cache["ProductList"] == null)
        //    WMSQNDBServiceProxy.wsGetProductSupplimentListAsync(Globals.LoggedinUserID().Value, "ProductList");
        //else
        //    InitialProdDropDown((QI.BLL.Inventory.ProductInfo[])Page.Cache["ProductList"]);

        if (Page.IsPostBack)
            return;

        btnAdd.Visible = false;
        pFooter.Visible = false;

        if (Session["RepOfficeSearch_DataSource"] != null)
            Session.Remove("RepOfficeSearch_DataSource");

        if (Session["RepOfficeSearch_AdditionalDataSource"] != null)
            Session.Remove("RepOfficeSearch_AdditionalDataSource");

        if (Session["SerialNos"] != null)
            Session.Remove("SerialNos");
    }

    private void SetFormDescription()
    {
        btnAdd.Text = "Add To List";
        btnAddSearchByIRID.Text = "Add";
        btnAddSearchByShip.Text = "Add";
        btnDownload.Text = "Download the search template";
        btnIRIDDownload.Text = "Download the search template";
        btnIRIDSearch.Text = "Search";
        btnRemoveSearchByIRID.Text = "Remove";
        btnRemoveSearchByShip.Text = "Remove";
        btnSSearch.Text = "Search";
        btnUpload.Text = "Upload";
        btnIRIDUpload.Text = "Upload";
        btnVSearch.Text = "Search";
    }

    #endregion

    #region Utility

    //private WMSWebService _ismService;
    //private WMSWebService ISMService
    //{
    //    get
    //    {
    //        if (_ismService == null)
    //        {
    //            _ismService = new WMSWebService();
    //        }

    //        return _ismService;
    //    }
    //}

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
                _qndbproxy.wsProcessRepOfficeCompleted += new QI.BLL.Inventory.wsProcessRepOfficeCompletedEventHandler(_qndbproxy_wsProcessRepOfficeCompleted);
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

    private OrderLine.ListOrderLine GetOrderHeaderOrderLine(long? productSupplimentID, string CountryCode, int YearFrom, int YearTo, int WeekFrom, int WeekTo, decimal ShipNo, string IRID, int CurrentWarehouseID) 
    {
        OrderLine.ListOrderLine localOrders = new OrderLine.ListOrderLine();

        localOrders.AddRange(OrderLine.GetSOList(productSupplimentID, Convert.ToInt32(QI.OrderType.SO), Convert.ToInt32(SubOrderType.SO), CountryCode, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, OrderlineStatus.Packing, CurrentWarehouseID));
        localOrders.AddRange(OrderLine.GetSOList(productSupplimentID, Convert.ToInt32(QI.OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), CountryCode, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, OrderlineStatus.Packing, CurrentWarehouseID));
        localOrders.AddRange(OrderLine.GetSOList(productSupplimentID, Convert.ToInt32(QI.OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), CountryCode, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, OrderlineStatus.Packing, CurrentWarehouseID));
        localOrders.AddRange(OrderLine.GetSOList(productSupplimentID, Convert.ToInt32(QI.OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), CountryCode, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, OrderlineStatus.Packing, CurrentWarehouseID));
        localOrders.AddRange(OrderLine.GetSOList(productSupplimentID, Convert.ToInt32(QI.OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), CountryCode, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, OrderlineStatus.Packing, CurrentWarehouseID));
        localOrders.AddRange(OrderLine.GetSOList(productSupplimentID, Convert.ToInt32(QI.OrderType.NES), Convert.ToInt32(SubOrderType.NES), CountryCode, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, OrderlineStatus.Packing, CurrentWarehouseID));

        localOrders.AddRange(OrderLine.GetSOList(productSupplimentID, Convert.ToInt32(QI.OrderType.SO), Convert.ToInt32(SubOrderType.SO), CountryCode, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, OrderlineStatus.Packed, CurrentWarehouseID));
        localOrders.AddRange(OrderLine.GetSOList(productSupplimentID, Convert.ToInt32(QI.OrderType.Y104), Convert.ToInt32(SubOrderType.Y104), CountryCode, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, OrderlineStatus.Packed, CurrentWarehouseID));
        localOrders.AddRange(OrderLine.GetSOList(productSupplimentID, Convert.ToInt32(QI.OrderType.Y105), Convert.ToInt32(SubOrderType.Y105), CountryCode, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, OrderlineStatus.Packed, CurrentWarehouseID));
        localOrders.AddRange(OrderLine.GetSOList(productSupplimentID, Convert.ToInt32(QI.OrderType.Y1F1), Convert.ToInt32(SubOrderType.Y1F1), CountryCode, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, OrderlineStatus.Packed, CurrentWarehouseID));
        localOrders.AddRange(OrderLine.GetSOList(productSupplimentID, Convert.ToInt32(QI.OrderType.Y1F2), Convert.ToInt32(SubOrderType.Y1F2), CountryCode, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, OrderlineStatus.Packed, CurrentWarehouseID));
        localOrders.AddRange(OrderLine.GetSOList(productSupplimentID, Convert.ToInt32(QI.OrderType.NES), Convert.ToInt32(SubOrderType.NES), CountryCode, YearFrom, YearTo, WeekFrom, WeekTo, ShipNo, IRID, OrderlineStatus.Packed, CurrentWarehouseID));


        return localOrders;

    }

    private List<string> CheckInvalidShipment(int SearchType, string IRIDText, decimal shipNoText, DataSet dsSearchCriteria)
    {
        OrderLine.ListOrderLine localOrders = new OrderLine.ListOrderLine();
        List<string> InvalidShipmentList = new List<string>();

        //0-variable, 1-ShipNoList, 2-IRIDList
        if (SearchType == 0)
        {
            localOrders = this.GetOrderHeaderOrderLine(null, "", 0, 0, 0, 0, shipNoText, IRIDText, (int)this.CurrentWarehouseID);

            foreach (OrderLine orderline in localOrders)
            {
                InvalidShipmentList.Add(orderline.ShipNo.ToString());
            }
        }
        else if (SearchType == 1)
        {
            for (int i = 0; i < dsSearchCriteria.Tables[0].Rows.Count; i++)
            {
                decimal shipno = Convert.ToDecimal(dsSearchCriteria.Tables[0].Rows[i][0].ToString());
                localOrders = this.GetOrderHeaderOrderLine(null, "", 0, 0, 0, 0, shipno, "", (int)this.CurrentWarehouseID);

                foreach (OrderLine orderline in localOrders)
                {
                    InvalidShipmentList.Add(orderline.ShipNo.ToString());
                }
            }
        }
        else if (SearchType == 2)
        {
            for (int i = 0; i < dsSearchCriteria.Tables[0].Rows.Count; i++)
            {
                string IRID = dsSearchCriteria.Tables[0].Rows[i][0].ToString();
                localOrders = this.GetOrderHeaderOrderLine(null, "", 0, 0, 0, 0, 0, IRID, (int)this.CurrentWarehouseID);

                foreach (OrderLine orderline in localOrders)
                {
                    InvalidShipmentList.Add(orderline.ShipNo.ToString());
                }
            }
        }

        return InvalidShipmentList;
    }

    private DataSet RemoveInvalidShipment(DataSet dsResult, List<string> InvalidShipmentList)
    {
        List<int> InvalidShipmentIndex = new List<int>();

        foreach (string item in InvalidShipmentList)
        {
            for (int i = 0; i < dsResult.Tables[0].Rows.Count; i++)
            {
                string shipno = dsResult.Tables[0].Rows[i]["ShipNo"].ToString();
                string invalidShipNo = item.ToString();

                if (shipno == invalidShipNo)
                {
                    InvalidShipmentIndex.Add(i);
                }
            }
        }

        foreach (int item in InvalidShipmentIndex)
        {
            dsResult.Tables[0].Rows[item].Delete();
        }

        return dsResult;
    }
}
