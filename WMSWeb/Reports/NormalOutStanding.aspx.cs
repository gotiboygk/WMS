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
        if (!Page.IsPostBack)
            getShipments();
        base.Page_Load(sender, e);
    }

    private void getShipments()
    {
        DataSet ds = new DataSet();
        WarehouseSuppliment warehouse = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
        //WMSWebService wmsservice = new WMSWebService();
        //wmsservice.Timeout = 100000;
        WMSWebService.Timeout = 1000 * 60 * 3;
        ds = WMSWebService.wsGetShipmentInfo(ConfigurationManager.AppSettings["ISMPass"].ToString(), "", "", 0, 0, 0, 0, 0, "", "Normal Outstanding", Convert.ToInt32(warehouse.WarehouseID), string.Empty);
        //ds = wmsservice.wsGetShipmentInfo(ConfigurationManager.AppSettings["ISMPass"].ToString(), "", "", 0, 0, 0, 0, 0, "", "Normal Outstanding", Convert.ToInt32(warehouse.WarehouseID), string.Empty);
        gvwISMResult.Visible = false;
        lblMsg.Text = "";
        if (ds.Tables.Count > 0)
        {
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (ds.Tables[0].Columns.Count > 1)
                {
                    gvwISMResult.DataSource = ds;
                    gvwISMResult.Visible = true;
                }
                else
                    lblMsg.Text = "Webservice error: " + ds.Tables[0].Rows[0][0].ToString();
            }
            else
                lblMsg.Text = "Webservice: No shipments found.";
        }
        else
            lblMsg.Text = "Webservice: No shipments found.";

        if (gvwISMResult.Visible)
            gvwISMResult.DataBind();

        btnExport.Visible = gvwISMResult.Rows.Count > 0;
        btnPrint.Visible = gvwISMResult.Rows.Count > 0;

    }



    protected void btnExport_Click(object sender, EventArgs e)
    {
        GridViewExportUtil.Export("Shipments", gvwISMResult);
    }
}
