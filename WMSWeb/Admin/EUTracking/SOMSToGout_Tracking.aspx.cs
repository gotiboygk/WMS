using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using QI.BLL.WMS;
using Microsoft.Web.Services3.Security.Tokens;
using System.Configuration;

namespace QI.UI.Admin
{
    public partial class Admin_EUTracking_SOMSToGout_Tracking : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string orderNo = "";
            long shipNo = 0;
            string IRID = "";

            DateTime defaultDate = new DateTime(1990, 1, 1);
            DateTime creationDateFrom = defaultDate;
            DateTime creationDateTo = defaultDate;
            DateTime packingDateFrom = defaultDate;
            DateTime packingDateTo = defaultDate;

            try
            {
                if (txtOrderNo.Text != "")
                    orderNo = txtOrderNo.Text.Trim();
                if (txtShipNo.Text != "")
                    shipNo = Convert.ToInt64(txtShipNo.Text.Trim());
                if (txtIRID.Text != "")
                    IRID = txtIRID.Text.Trim();


                if (txtCreationDateFrom.Text != "" & txtCreationDateTo.Text != "")
                {
                    creationDateFrom = Convert.ToDateTime(txtCreationDateFrom.Text.ToString());
                    creationDateTo = Convert.ToDateTime(txtCreationDateTo.Text.ToString());
                }

                if (txtPackingDateFrom.Text != "" & txtPackingDateTo.Text != "")
                {
                    packingDateFrom = Convert.ToDateTime(txtPackingDateFrom.Text.ToString());
                    packingDateTo = Convert.ToDateTime(txtPackingDateTo.Text.ToString());
                }


                if (orderNo == "" && shipNo == 0 && IRID == "" && creationDateFrom == defaultDate && creationDateTo == defaultDate && packingDateFrom == defaultDate && packingDateTo == defaultDate)
                {
                    PopupMsg("Please enter / select one of the criteria.");
                    return;
                }

               
                var wmsService = new BLL.WMS.WMSService();
                wmsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                wmsService.SetPolicy("ClientPolicy");
                WMSService.Timeout = Convert.ToInt32(ConfigurationManager.AppSettings["TimeoutSize1"].ToString());//5 * 60 * 1000;

                DataSet ds = new DataSet();
                var sqlDR = wmsService.GetEUTackingLog_STG(orderNo, shipNo, IRID, creationDateFrom, creationDateTo, packingDateFrom, packingDateTo, Convert.ToInt32(Globals.LoggedinUserID()));

                Session["STGData"] = sqlDR;

                GridView1.PageIndex = 0;
                GridView1.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["SOMSToGoutSize"].ToString());
                GridView1.DataSource = sqlDR;
                GridView1.DataBind();
            }
            catch (Exception ex)
            {
                WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "EU STG Tracking module: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
                PopupMsg("Internal Error Occurred");
                return;
            }

        }
        protected void btnExport_Click(object sender, EventArgs e)
        {
            GridViewExportUtil.Export("EUTracking_SOMSToThirdParty_" + DateTime.Now.ToString("yyyy-MM-dd"), (DataSet)Session["STGData"]);
        }

        protected void GridView1_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.GridView1.PageIndex = e.NewPageIndex;
            this.GridView1.DataSource = Session["STGData"];
            this.GridView1.DataBind();
        }
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        protected void GridView1_RowCreated(object sender, GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
}
}