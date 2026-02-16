using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using QI.WS;
using QI.BLL;
using QI.BLL.WMS;
using QI.UI.Admin;

public partial class Reports_NormalOutStanding : AdminBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        base.Page_Load(sender, e);
    }

    protected void btnGo_Click(object sender, EventArgs e)
    {

        string query = string.Format(@"SELECT  cast(convert(varchar,WMS_OrderHeader.OrderDate,101) as smalldatetime) AS OrderDate , Count(*) AS ShipCount FROM        
                                      WMS_OrderLine INNER JOIN  WMS_OrderHeader ON WMS_OrderLine.OrderHeaderID = WMS_OrderHeader.OrderHeaderID
                                      WHERE  (WMS_OrderHeader.OrderDate BETWEEN '{0}' AND '{1}') AND WMS_OrderHeader.WarehouseSupplimentID={2} AND WMS_OrderHeader.OrderTypeID =2 {3} {4} 
                                      group by cast(convert(varchar,WMS_OrderHeader.OrderDate,101) as smalldatetime)
                                      order by cast(convert(varchar,WMS_OrderHeader.OrderDate,101) as smalldatetime) asc ",
                                                                          Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd"),
                                                                          Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd"),
                                                                          this.CurrentWarehouseID,
                                                                          ddlCourier.SelectedValue == "" ? "" : "AND WMS_OrderHeader.CourierID='" + ddlCourier.SelectedValue + "'",
                                                                          ddlValidCountryCountryCodeList.SelectedValue == "" ? "" : " AND WMS_OrderHeader.CountryCode='" + ddlValidCountryCountryCodeList.SelectedValue + "'");


        DataSet ds = QI.BLL.Inventory.Product.GetShipmentInfo(query);
        if (ds != null)
        {
            if (ds.Tables.Count > 0)
                btnExport.Visible = ds.Tables[0].Rows.Count != 0;
        }

        gvwShipmemnts.DataSource = ds;
        gvwShipmemnts.DataBind();
        btnExport.Visible = gvwShipmemnts.Rows.Count > 0;
        btnPrint.Visible = gvwShipmemnts.Rows.Count > 0;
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

    protected void btnExport_Click(object sender, EventArgs e)
    {
        GridViewExportUtil.Export("Shipments Summary", gvwShipmemnts);
    }
}
