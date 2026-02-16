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
using System.Linq;

public partial class Stockiest_StockiestSearchNew : AdminBasePage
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

        gvwOrderHeader.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["MaxPagingSize"]);
    }

    #endregion

    #region Button Click Events

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Search();
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        try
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

                Search();
            }
            else
                PopupMsg(msg);
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, string.Empty, DateTime.Now, "ERROR", ex.Message, Globals.LoggedinUserID().Value,
                "Source: " + ex.Source + " | Message: " + ex.Message + " | Stack trace: " + ex.StackTrace);
            PopupMsg("Process cannot be completed. Please try again later.");
        }
    }

    //void qndb_wsProcessStockiestCompleted(object sender, QI.BLL.Inventory.wsProcessStockiestCompletedEventArgs e)
    //{
    //    if (e != null)
    //    {
    //        if (string.IsNullOrEmpty(e.Result))
    //        {
    //            PopupMsg(e.Result);
    //        }
    //    }
    //}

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
        if (string.IsNullOrEmpty(txtIRID.Text.Trim()))
        {
            PopupMsg("Please enter the IRID");
            return;
        }

        var warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

        //var wmsService = new QI.WS.WMSWebService();
        var dsResult = WMSWebService.wsStockistPickUp_info(ConfigurationManager.AppSettings["ISMPass"].ToString(),
            Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), txtIRID.Text);
        //var dsResult = wmsService.wsStockistPickUp_info(ConfigurationManager.AppSettings["ISMPass"].ToString(),
        //    Convert.ToInt32(warehouse.WarehouseID), Globals.LoggedinUserName(), txtIRID.Text);


        //START CR000288 
        var localOrders = this.GetOrderHeaderOrderLine(null, "", 0, 0, 0, 0, 0, txtIRID.Text, (int)CurrentWarehouseID);
        List<int> InvalidShipmentIndex = new List<int>();

        foreach (OrderLine orderline in localOrders)
        {
            for (int i = 0; i < dsResult.Tables[0].Rows.Count; i++)
            {
                string shipno = dsResult.Tables[0].Rows[i]["ShipNo"].ToString();
                string invalidShipNo = orderline.ShipNo.ToString();

                if ( shipno == invalidShipNo)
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
            dsResult.Tables[0].DefaultView.Sort = "shipno";
            gvwOrderHeader.DataSource = dsResult.Tables[0].DefaultView.ToTable();
        }

        gvwOrderHeader.DataBind();
        divGridControl.Visible = gvwOrderHeader.Rows.Count > 0;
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
            }
            return _qndbproxy;
        }
    }

    //protected static QI.BLL.Inventory.WMSQNDBService WMSQNDBServiceProxy
    //{
    //get
    //{
    //    QI.BLL.Inventory.WMSQNDBService proxy = null;

    //    if (HttpContext.Current.User.Identity.IsAuthenticated)
    //    {
    //        if (HttpContext.Current.Cache["WMSQNDBProxy" + HttpContext.Current.User.Identity.Name] != null)
    //        {
    //            proxy = (QI.BLL.Inventory.WMSQNDBService)HttpContext.Current.Cache["WMSQNDBProxy" + HttpContext.Current.User.Identity.Name];
    //        }
    //        else
    //            HttpContext.Current.Response.Redirect("Login.aspx");
    //    }
    //    else
    //        HttpContext.Current.Response.Redirect("Login.aspx");

    //    return proxy;
    //}
    //}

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
}