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
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using QI;


namespace QI.UI.Admin
{
    public partial class Report_KPI4 : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                DateTime dt1 = Globals.GetDate().Date;
                DateTime dt2 = dt1.AddDays(1).AddMinutes(-1);
                gvwShipment.DataSource = QI.BLL.WMS.Shipment.GetShipmentsSearch(null, null, null,dt1 , dt2);
                gvwShipment.DataBind();
            }
            base.Page_Load(sender, e);
        }

        protected void gvwShipment_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwShipment_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwShipment_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            decimal? ShipNo = null;
            if (txtShipNo.Text != "")
            {
                ShipNo = Convert.ToDecimal(txtShipNo.Text);
            }

            DateTime? dt1 = null, dt2 = null;

            if (txtOrderDate1.Text != "" && txtOrderDate2.Text != "")
            {
                dt1 = Convert.ToDateTime(txtOrderDate1.Text);
                dt2 = Convert.ToDateTime(txtOrderDate2.Text).AddDays(1).AddMinutes(-1);
            }
            else if (txtOrderDate1.Text != "" )
            {
                dt1 = Convert.ToDateTime(txtOrderDate1.Text);
                dt2 = ((DateTime)dt1).AddDays(1).AddMinutes(-1);
            }
            else if (txtOrderDate2.Text != "")
            {
                dt1 = Convert.ToDateTime(txtOrderDate2.Text);
                dt2 = ((DateTime)dt1).AddDays(1).AddMinutes(-1);
            }

            Session["dsShipHistory"] = QI.BLL.WMS.Shipment.GetShipmentsSearch(ShipNo, txtOrderNo.Text, txtReceiptNo.Text, dt1, dt2);
            gvwShipment.DataSource = Session["dsShipHistory"];
            gvwShipment.DataBind();
        }

        protected void OnPageIndexChanging_gvwShipment(object sender, GridViewPageEventArgs e)
        {
            gvwShipment.PageIndex = e.NewPageIndex;
            gvwShipment.DataSource = Session["dsShipHistory"];
            gvwShipment.DataBind();
        }
        
}
}