//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy.padire@gmail.com). 
//     Created: Tuesday October 13, 2009  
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
using QI.BLL.WMS;

namespace QI.UI.Admin
{

    public partial class OrderProcessing_Default : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
              
            }
            base.Page_Load(sender, e);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderHeader.Rows.Count > 0)
            {
                GridViewExportUtil.Export("Outgoing Slip", gvwOrderHeader);
            }
        }


        protected void btnGo_Click(object sender, EventArgs e)
        {


            if (txtFromDate.Text == "" && txtToDate.Text == "" && txtIRID.Text == "" && txtShipNo.Text == "")
            {
                PopupMsg("Please enter search deatils");
            }
            else
            {
                string whrdates="";

                if(txtFromDate.Text!="" || txtToDate.Text !="")
                {
                    if(txtFromDate.Text!="" && txtToDate.Text !="")
                        whrdates = string.Format(@" AND (WMS_OrderHeader.OrderDate Between '{0}' AND '{1}')", Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd"), Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd"));
                    else if(txtFromDate.Text!="" )
                        whrdates = string.Format(@" AND (WMS_OrderHeader.OrderDate='{0}')", Convert.ToDateTime(txtFromDate.Text).ToString("yyyy-MM-dd"));
                    else if(txtToDate.Text !="")
                        whrdates = string.Format(@" AND (WMS_OrderHeader.OrderDate='{0}')", Convert.ToDateTime(txtToDate.Text).ToString("yyyy-MM-dd"));
                }

                string query = String.Format(@"SELECT  WMS_OrderHeader.OrderNo, WMS_OrderHeader.QNDBOrderNo, WMS_OrderHeader.OrderDate, WMS_OrderHeader.OrderTypeID, 
                                          WMS_OrderHeader.CustomerReference, WMS_OrderHeader.WarehouseSupplimentID,  WMS_OrderHeader.UpdatedBy, 
                                          WMS_OrderLine.SubProductSupplimentID, WMS_OrderLine.SubQuantity, WMS_ProductSuppliment.ProductID, WMS_ProductSuppliment.ProductDesc as ProdName, 
                                          WMS_Users.FullName, WMS_OrderLine.BatchNo, WMS_OrderLine.ShipNo, WMS_OrderLine.LotNo, WMS_OrderLine.status
                    FROM         WMS_OrderHeader INNER JOIN
                                          WMS_OrderLine ON WMS_OrderHeader.OrderHeaderID = WMS_OrderLine.OrderHeaderID LEFT OUTER JOIN
                                          WMS_ProductSuppliment ON WMS_OrderLine.SubProductSupplimentID = WMS_ProductSuppliment.ProductSupplimentID LEFT OUTER JOIN
                                          WMS_Users ON WMS_OrderHeader.UpdatedBy = WMS_Users.UserID 
                    WHERE (WMS_OrderLine.status ='Pending' OR WMS_OrderLine.status ='Delivered') AND WMS_OrderHeader.OrderTypeID={0} {1} {2} {3}", Convert.ToInt32(OrderType.RepOfficeOutgoing),
                                                                                                                                              string.IsNullOrEmpty(txtIRID.Text) ? "" : " AND (WMS_OrderHeader.CustomerReference=@txtIRID)",
                                                                                                                                              string.IsNullOrEmpty(txtShipNo.Text) ? "" : " AND WMS_OrderLine.ShipNo=@txtShipNo ",
                                                                                                                                              whrdates);

                DataSet ds = QI.BLL.Inventory.Product.GetRepOfficeList(query, txtIRID.Text.Trim(), txtShipNo.Text.Trim());
                if (ds != null)
                {
                    if (ds.Tables.Count > 0)
                        btnExport.Visible = ds.Tables[0].Rows.Count != 0;
                }


                gvwOrderHeader.DataSource = ds;
                gvwOrderHeader.DataBind(); 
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
