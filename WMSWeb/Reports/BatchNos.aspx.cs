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
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                OrderLine orderline = e.Row.DataItem as OrderLine;
                try
                {
                    string batchnos = string.Empty;
                    string shipno = orderline.ShipNo.ToString();
                    if (!string.IsNullOrEmpty(shipno))
                    {
                        DataSet ds = QI.BLL.Inventory.Product.GetShipmentInfo("select DESCRIPTION  from WMS_OrderLine WHERE SHIPNO=" + shipno.ToString());
                        if (ds != null)
                            if (ds.Tables.Count > 0)
                                if (ds.Tables[0].Rows.Count > 0)
                                    if (ds.Tables[0].Rows[0][0] != null && ds.Tables[0].Rows[0][0] != DBNull.Value)
                                    {
                                        string[] invlist = ds.Tables[0].Rows[0][0].ToString().Split('$');
                                        if (invlist.Length > 0)
                                        {
                                            foreach (string str in invlist)
                                            {
                                                string[] lmid = str.Split('#');
                                                if (lmid.Length > 0)
                                                {
                                                    DataSet ds1 = QI.BLL.Inventory.Product.GetShipmentInfo("select BatchNo from WMS_Inventory WHERE LMID='" + lmid[0] + "'");
                                                    if (ds1.Tables.Count > 0)
                                                        if (ds1.Tables[0].Rows.Count > 0)
                                                            if (ds1.Tables[0].Rows[0][0] != null && ds1.Tables[0].Rows[0][0] != DBNull.Value)
                                                            {
                                                                if (string.IsNullOrEmpty(batchnos))
                                                                    batchnos = ds1.Tables[0].Rows[0][0].ToString();
                                                                else
                                                                    batchnos = ", " + ds1.Tables[0].Rows[0][0].ToString();
                                                            }
                                                }
                                            }
                                        }
                                    }

                    }

                    ((Label)e.Row.FindControl("lblInvBatchNo")).Text = batchnos;
                }
                catch
                {
                }

            }
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {            
           OrderLine order = OrderLine.GetOrderLineByShipNo(Convert.ToDecimal(txtSearch.Text), null, Convert.ToInt32(ddlPOType.SelectedValue), null, this.CurrentWarehouseID);
            OrderLine.ListOrderLine orders = new OrderLine.ListOrderLine();
            if(order != null)
                orders.Add(order);

            gvwOrderHeader.DataSource = orders;
            gvwOrderHeader.DataBind();

        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderHeader.Rows.Count > 0)
            {

                GridViewExportUtil.Export("Outgoing List", gvwOrderHeader);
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