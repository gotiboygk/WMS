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
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Reports_Outgoing_SOs : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
        }

        protected void gvwOrderHeader_RowDataBind(object sender, GridViewRowEventArgs e)
        {
            
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            DateTime? FromDate= null, ToDate=null;
            if (txtFromDate.Text != "" && txtToDate.Text != "")
            {
                FromDate = DateTime.Parse(txtFromDate.Text);
                ToDate = DateTime.Parse(txtToDate.Text);
            }

//            string query = String.Format(@"SELECT     WMS_OrderLine.SubProductSupplimentID, COUNT(*) AS CNT, WMS_ProductSuppliment.ProductDesc as ProdName, WMS_ProductSuppliment.ProductID
//                             FROM         WMS_OrderHeader WITH (NOLOCK) INNER JOIN
//                                                  WMS_OrderLine WITH (NOLOCK) ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID INNER JOIN
//                                                  WMS_ProductSuppliment ON WMS_OrderLine.SubProductSupplimentID = WMS_ProductSuppliment.ProductSupplimentID 
//                                                   WHERE     (WMS_OrderHeader.WarehouseSupplimentID = {0}) AND (WMS_OrderHeader.OrderTypeID IN (2, 7, 8)) AND (WMS_OrderHeader.Status <> 10)
//                             {2} {3} {4} {1}", this.CurrentWarehouseID, " GROUP BY WMS_OrderLine.SubProductSupplimentID, WMS_ProductSuppliment.ProductDesc, WMS_ProductSuppliment.ProductID",
//                                                                     txtPONo.Text =="" ? "" : " AND  WMS_OrderHeader.OrderNo ='" + txtPONo.Text.Replace("'", "") + "'",
//                                                                     txtBatchNo.Text == "" ? "" : " AND  WMS_OrderLine.BatchNo='" + txtBatchNo.Text.Replace("'", "") + "'",
//                                                                     FromDate.HasValue && ToDate.HasValue ? String.Format(" AND  (WMS_OrderHeader.OrderDate BETWEEN  '{0:yyyy-MM-dd}' AND '{1:yyyy-MM-dd}')", FromDate.Value, ToDate.Value) : "");


            DataSet ds = QI.BLL.Inventory.Product.GetReportSOSummary(Convert.ToInt32(this.CurrentWarehouseID),
                txtPONo.Text.Trim(), txtBatchNo.Text.Trim(), FromDate, ToDate);
            if (ds != null)
            {
                if (ds.Tables.Count > 0)
                    btnExport.Visible = ds.Tables[0].Rows.Count != 0;
            }

            gvwOrderHeader.DataSource = ds;
            gvwOrderHeader.DataBind();
            btnExport.Visible = gvwOrderHeader.Rows.Count > 0;
            btnPrint.Visible = gvwOrderHeader.Rows.Count > 0;

        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderHeader.Rows.Count > 0)
            {

                GridViewExportUtil.Export("Outgoing Summary", gvwOrderHeader);
            }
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
    }
}