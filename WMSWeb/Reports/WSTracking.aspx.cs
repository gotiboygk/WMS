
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
using QI.BLL.WMS;

namespace QI.UI.Admin
{
    public partial class Admin_WSTracking_Default : AdminBasePage
    {
        public static string objDataSourceSelect;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
               
                gvwWSTracking.PageSize = 100;
               
            }
            else
            {
                
            }
            base.Page_Load(sender, e);
        }

        protected void gvwWSTracking_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }
        
        protected void gvwWSTracking_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        
        protected void gvwWSTracking_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        
        
        private void FillGridView(string filter)
        {
            this.gvwWSTracking.PageIndex = 0;
            if (filter == "0")
            {
                this.objWSTracking.SelectParameters.Clear();
            }
            this.objWSTracking.SelectMethod = objDataSourceSelect;
            this.objWSTracking.SelectCountMethod = objDataSourceSelect + "Count";
            this.gvwWSTracking.DataBind();
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            OrderLine orderline = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtSearch.Text), null, Convert.ToInt32(QI.OrderType.SO), null, this.CurrentWarehouseID);
            if (orderline != null)
            {
               gvwWSTracking.DataSource = WSTracking.GetWSTrackingsOrderlineID(orderline.OrderLineID);
               
            }
            gvwWSTracking.DataBind();
        }
    }
}