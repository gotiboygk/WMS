using System;
using System.Configuration;
using System.Collections.Generic;
using System.Web.UI.WebControls;
using QI;
using QI.UI.Admin;
using QI.BLL.WMS;
using System.Web;
using System.Web.UI;
using Microsoft.Web.Services3.Security.Tokens;
using System.Data;
using Excel;
using System.Linq;

public partial class Stockiest_StockiestSearchBulk : AdminBasePage
{
    #region Page Load Events

    protected new void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(sender, e);

        //for disable button after click
        PostBackOptions optionsSearch = new PostBackOptions(btnSearch);
        btnSearch.OnClientClick = "disableButtonOnClick(this, '',''); ";
        btnSearch.OnClientClick += ClientScript.GetPostBackEventReference(optionsSearch);

        //for disable button after click
        PostBackOptions optionsSubmit = new PostBackOptions(btnUpdate);
        btnUpdate.OnClientClick = "disableButtonOnClick(this, '',''); ";
        btnUpdate.OnClientClick += ClientScript.GetPostBackEventReference(optionsSubmit);

        gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["StockistMaxPagingSize"]);
    }

    #endregion

    #region Button Click Events

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(ddlStatus.SelectedValue))
        {
            PopupMsg("Please select shipment status.");
            ddlStatus.Focus();
            return;
        }

        var qndb = WMSQNDBServiceProxy;
        var items = new List<QI.BLL.Inventory.ShipmentInfo>();

        //CR000288
        var dtoList = new System.Collections.Generic.List<SOMSWebService.SOListDisplayDTO>();

        foreach (GridViewRow row in gvwOrderHeader.Rows)
        {
            var chkCheck = row.FindControl("chkCheck") as CheckBox;

            if (chkCheck == null || !chkCheck.Checked)
                continue;

            var lblShipNo = row.FindControl("lblShipNo") as Label;
            var lblProdCode = row.FindControl("lblProdCode") as Label;

            if (lblShipNo.Text == string.Empty || lblProdCode.Text == string.Empty)
            {
                PopupMsg("No ship no or product code can be found from selected row(s)");
                return;
            }

            var stockiest = new QI.BLL.Inventory.ShipmentInfo();
            stockiest.ShipNo = Convert.ToDecimal(lblShipNo.Text);
            stockiest.ProdCode = lblProdCode.Text;
            stockiest.Quantity = 1;

            items.Add(stockiest);

            //CR000288
            var soListDisplaydto = new SOMSWebService.SOListDisplayDTO();
            soListDisplaydto.RowIndex = row.RowIndex;
            soListDisplaydto.ShipNo = lblShipNo.Text.Trim();
            dtoList.Add(soListDisplaydto); 
        }

        if (items.Count == 0)
        {
            PopupMsg("Please select item/s to be pickup.");
            return;
        }

        //START CR000288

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
        //END CR000288

        var msg = qndb.wsProcessStockiest(Globals.LoggedinUserID().Value, Globals.LoggedinUserName(), CurrentWarehouseID, txtLineInfo.Text.Trim(), Convert.ToInt32(ddlStatus.SelectedValue), items.ToArray());

        if (string.IsNullOrEmpty(msg))
        {

            if (ddlStatus.SelectedValue == "50")
            {
                PopupMsg("Shipment successfully Shipped to TCO");
            }
            else
            {
                PopupMsg("Shipment successfully picked up");
            }

            //Search();

            //James 18/03/2011 s
            gvwOrderHeader.DataSource = null;
            gvwOrderHeader.DataBind();
            divGridControl.Visible = false;
            //James 18/03/2011 e
        }
        else
            PopupMsg(msg);
    }

    #endregion

    #region Grid Events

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

    protected void gvwOrderHeader_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
    {
        var datasource = Session["Stockiest_StockiestSearchNew"] as System.Data.DataSet;

        if (datasource != null)
        {
            gvwOrderHeader.PageIndex = e.NewPageIndex;
            datasource.Tables[0].DefaultView.Sort = "shipno, prodcode";
            gvwOrderHeader.DataSource = datasource.Tables[0].DefaultView.ToTable();
            gvwOrderHeader.DataBind();
        }
    }

    #endregion

    #region Business Logic Handler

    protected void Search()
    {
        try//James 17/03/2011
        {
            //James 17/03/2011 s
            DataSet dsSearchCriteria = new DataSet();
            int SearchType = 0;
            int MaxUploadSize = 0;

            #region Search Criteria Checkbox

            if (SearchIRID.Checked)
            {
                if (string.IsNullOrEmpty(txtIRID.Text.Trim()))
                {
                    PopupMsg("Please enter the IRID");
                    return;
                }
                SearchType = 0;
            }
            //James 17/03/2011 s  
            else if (SearchIRIDList.Checked)
            {
                if (!FileUploadIRID.HasFile)
                {
                    PopupMsg("Please upload a IR ID list");
                    return;
                }
                else
                {
                    SearchType = 2;
                    MaxUploadSize = Convert.ToInt32(ConfigurationManager.AppSettings["StockistMaxIRIDSearchSize"]);
                    dsSearchCriteria = GetBatchSearchCriterias(FileUploadIRID, MaxUploadSize, "IRID");

                    //if search number greater than max upload search number, return.
                    if (dsSearchCriteria.Tables[0].Rows.Count > MaxUploadSize)
                        return;
                }
            }
            else if (SearchShipNoList.Checked)
            {
                if (!FileUploadShipNo.HasFile)
                {
                    PopupMsg("Please upload a ShipNo list");
                    return;
                }
                else
                {
                    SearchType = 1;
                    MaxUploadSize = Convert.ToInt32(ConfigurationManager.AppSettings["StockistMaxShipNoSearchSize"]);
                    dsSearchCriteria = GetBatchSearchCriterias(FileUploadShipNo, MaxUploadSize, "ShipNo");

                    //if search number greater than max upload search number, return.
                    if (dsSearchCriteria.Tables[0].Rows.Count > MaxUploadSize)
                        return;
                }
            }
            else
            {
                //add by chris ay
                //check if user select radio button or not
                PopupMsg("Please select search type and try again.");
                return;
            }

            #endregion
            //James 17/03/2011 e

            var warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

            //var wmsService = new QI.WS.WMSWebService();
            //var dsResult = wmsService.wsStockistPickUp_info(ConfigurationManager.AppSettings["ISMPass"].ToString(),
            //    Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), txtIRID.Text);

            var dsResult = WMSQNDBServiceProxy.wsStockistPickUp_info(warehouse.WarehouseID.Value, Globals.LoggedinUserID().Value, txtIRID.Text, SearchType, dsSearchCriteria);
            
            //START CR000288
            var InvalidShipmentList = this.CheckInvalidShipment(SearchType, txtIRID.Text.Trim(), dsSearchCriteria);
            List<int> InvalidShipmentIndex = new List<int>();

            foreach (string item in InvalidShipmentList)
            {
                for (int i = 0; i < dsResult.Tables[0].Rows.Count; i++)
                {
                    string shipno = dsResult.Tables[0].Rows[i]["shipno"].ToString();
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
            //END CR000288
            
            Session["Stockiest_StockiestSearchNew"] = dsResult;

            if (dsResult.Tables.Count > 0)
            {
                //James 17/03/2011 s
                var resultTable = dsResult.Tables[0];
                if (resultTable.Rows.Count == 0)
                {
                    PopupMsg("No records found");
                    return;
                }
                else if (resultTable.Columns[0].ColumnName == "ErrorMsg")
                {
                    PopupMsg(resultTable.Rows[0]["ErrorMsg"].ToString());
                    return;
                }//James 17/03/2011 e
                else
                {
                    dsResult.Tables[0].DefaultView.Sort = "shipno";
                    gvwOrderHeader.DataSource = dsResult.Tables[0].DefaultView.ToTable();
                }
            }
            else
            {
                PopupMsg("No records found");
                return;
            }
            gvwOrderHeader.DataBind();
            divGridControl.Visible = gvwOrderHeader.Rows.Count > 0;
        }
        catch (Exception ex)
        {
            PopupMsg(ex.Message);
        }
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
                _qndbproxy.wsProcessStockiestCompleted += new QI.BLL.Inventory.wsProcessStockiestCompletedEventHandler(_qndbproxy_wsProcessStockiestCompleted);
            }
            return _qndbproxy;
        }
    }

    void _qndbproxy_wsProcessStockiestCompleted(object sender, QI.BLL.Inventory.wsProcessStockiestCompletedEventArgs e)
    {
        if (e != null)
        {
            if (string.IsNullOrEmpty(e.Result))
            {
                if (ddlStatus.SelectedValue == "50")
                {
                    PopupMsg("Shipment successfully Shipped to TCO");
                }
                else
                {
                    PopupMsg("Shipment successfully picked up");
                }
            }
            else
            {
                PopupMsg(e.Result);
            }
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

    #region Search Criterias
    protected void btnDownloadIRID_Click(object sender, EventArgs e)
    {
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.ClearContent();
        Response.ContentType = "application/ms-excel";
        Response.AppendHeader("Content-Disposition", "attachment; filename=IRIDSearchTemplate.xls");
        Response.TransmitFile(Server.MapPath("~/Includes/Resources/IRIDSearchTemplate.xls"));
        Response.End();
    }

    protected void btnDownloadShipNo_Click(object sender, EventArgs e)
    {
        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.ClearHeaders();
        HttpContext.Current.Response.ClearContent();
        Response.ContentType = "application/ms-excel";
        Response.AppendHeader("Content-Disposition", "attachment; filename=ShipNoSearchTemplate.xls");
        Response.TransmitFile(Server.MapPath("~/Includes/Resources/ShipNoSearchTemplate.xls"));
        Response.End();
    }

    protected DataSet GetBatchSearchCriterias(FileUpload fileupload, int MaxUploadSize, string SearchType)
    {
        string ErrMsg = "";
        DataSet wb = null;
        DataTable dt = null;
        DataSet ds = null;
        try
        {
            ExcelDataReader excelReader = new ExcelDataReader(fileupload.FileContent, true);
            fileupload.FileContent.Close();
            wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
            dt = excelReader.WorkbookData.Tables[0];
            if (dt.Rows.Count > 0)
            {
                //add by chris ay
                //check if the excel file format is correct (shipno / wo shipno)
                if (SearchType == "ShipNo" && !dt.Columns.Contains("ShipNo"))
                {
                    ErrMsg = "Wrong data was upload. Please check and try again.";
                }

                //add by chris ay
                //check if the excel file format is correct (IRID / wo IRID)
                if (SearchType == "IRID" && !dt.Columns.Contains("IRID"))
                {
                    ErrMsg = "Wrong data was upload. Please check and try again.";
                }

                if (dt.Rows.Count > MaxUploadSize)
                {
                    ErrMsg = "The Maximum upload number for " + SearchType + " cannot exceed " + MaxUploadSize;
                }
                if (dt.Columns.Count < 1)
                {
                    ErrMsg = "Uploaded file is not in a specified format, please download the excel template, fill in the details and upload.";
                }
            }
            else
                ErrMsg = "please enter the details, before you upload.";

            ds = new DataSet();
            wb.Tables.RemoveAt(0);
            dt.Columns[0].ColumnName = "SearchValue";
            ds.Tables.Add(dt);
        }
        catch (Exception ex)
        {
            ErrMsg = ex.Message;
        }
        if (ErrMsg != "")
            PopupMsg(ErrMsg);

        return ds;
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

    private List<string> CheckInvalidShipment(int SearchType, string IRIDText, DataSet dsSearchCriteria)
    {
        OrderLine.ListOrderLine localOrders = new OrderLine.ListOrderLine();
        List<string> InvalidShipmentList = new List<string>();

        //0-IRID, 1-ShipNoList, 2-IRIDList
        if (SearchType == 0)
        {
            localOrders = this.GetOrderHeaderOrderLine(null, "", 0, 0, 0, 0, 0, IRIDText, (int)this.CurrentWarehouseID);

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
}
