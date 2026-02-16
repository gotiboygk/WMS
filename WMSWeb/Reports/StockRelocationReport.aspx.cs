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
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_Print_LMID_putaway_incoming : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            base.Page_Load(sender, e);
        }

        protected void gvwOrderLine_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwOrderLine_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwOrderLine_RowCreated11(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        int count = 0;
        protected void gvwOrderLine_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                count++;
                if (count == 10)
                {
                    e.Row.Style.Add("page-break-after", "always");
                    count = 0;
                }
            }
        }

        int total = 0;
        protected void gvwOrderLine_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int Qty = Convert.ToInt32((DataBinder.Eval(e.Row.DataItem, "Quantity")));
                total += Qty;
            }

            if (e.Row.RowType == DataControlRowType.Footer)
            {
                lblTotal.Text = "<strong>Total QTY. Pieces :</strong> " + total.ToString();
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwOrderLine.Rows.Count > 0)
            {
                GridViewExportUtil.Export("Stock Relocation", gvwOrderLine);
            }
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            if (txtFromDate.Text == "" && txtTransaction.Text == "" && txtDateTo.Text == "")
            {
                PopupMsg("Please enter Transaction No. and/or Transaction Dates");
            }
            else
            {
                DateTime? dt1 = null, dt2 =null;

                if (txtFromDate.Text != "")
                    dt1 = Convert.ToDateTime(txtFromDate.Text);

                if (txtDateTo.Text != "")
                    dt2 = Convert.ToDateTime(txtDateTo.Text);

                if (dt1.HasValue && !dt2.HasValue)
                    dt2 = new DateTime(dt1.Value.AddDays(1).Year, dt1.Value.AddDays(1).Month, dt1.Value.AddDays(1).Day);

                if (!dt1.HasValue && dt2.HasValue)
                    dt1 = new DateTime(dt2.Value.AddDays(-1).Year, dt2.Value.AddDays(-1).Month, dt2.Value.AddDays(-1).Day);

                GetTransaction(txtTransaction.Text, dt1, dt2 );
            }
        }

        private void GetTransaction(string transactionNo, DateTime? date1, DateTime? date2)
        {
//            string query = string.Format(@"SELECT     WMS_ProductTransaction.TransactionDate, WMS_ProductTransaction.Quantity, WMS_ProductTransaction.FromLocation, 
//                      WMS_ProductTransaction.ToLocation, WMS_ProductTransaction.TransTypeID, WMS_ProductTransaction.WarehouseSupplimentID, 
//                      WMS_ProductTransaction.UpdatedBy, WMS_StorageType.StorageType, WMS_Users.FullName, 
//                      RIGHT('00' + CAST(WMS_Locations.Zone AS Varchar(2)), 2) + '.' + RIGHT('00' + CAST(WMS_Locations.Aisle AS Varchar(2)), 2) 
//                      + '.' + RIGHT('00' + CAST(WMS_Locations.Bay AS Varchar(2)), 2) + '.' + RIGHT('00' + CAST(WMS_Locations.[Level] AS Varchar(2)), 2) AS ToLoc, 
//					  RIGHT('00' + CAST(WMS_Locations_1.Zone AS Varchar(2)), 2) + '.' + RIGHT('00' + CAST(WMS_Locations_1.Aisle AS Varchar(2)), 2) 
//                      + '.' + RIGHT('00' + CAST(WMS_Locations_1.Bay AS Varchar(2)), 2) + '.' + RIGHT('00' + CAST(WMS_Locations_1.[Level] AS Varchar(2)), 2) AS FromLoc, 
//                      WMS_Inventory.ProductSupplimentID, WMS_ProductSuppliment.ProductDesc as ProdName, WMS_ProductSuppliment.ProductID, WMS_OrderHeader.OrderNo, 
//                      WMS_Inventory.BatchNo, WMS_Inventory.LotNo, WMS_OrderHeader.OrderTypeID
//FROM         WMS_ProductSuppliment RIGHT OUTER JOIN
//                      WMS_StorageType INNER JOIN
//                      WMS_Locations ON WMS_StorageType.StorageTypeID = WMS_Locations.StorageTypeID RIGHT OUTER JOIN
//                      WMS_ProductTransaction LEFT OUTER JOIN
//                      WMS_Locations AS WMS_Locations_1 ON WMS_ProductTransaction.FromLocation = WMS_Locations_1.LocationID LEFT OUTER JOIN
//                      WMS_Inventory ON WMS_ProductTransaction.LMID = WMS_Inventory.LMID LEFT OUTER JOIN
//                      WMS_Users ON WMS_ProductTransaction.UpdatedBy = WMS_Users.UserID ON 
//                      WMS_Locations.LocationID = WMS_ProductTransaction.ToLocation LEFT OUTER JOIN
//                      WMS_OrderHeader ON WMS_ProductTransaction.OrderHeaderID = WMS_OrderHeader.OrderHeaderID ON 
//                      WMS_ProductSuppliment.ProductSupplimentID = WMS_Inventory.ProductSupplimentID 
//WHERE     (WMS_ProductTransaction.TransTypeID = {0}) AND (WMS_ProductTransaction.WarehouseSupplimentID = {1}){2}{3} Order By WMS_ProductTransaction.TransactionDate DESC", Convert.ToInt32(TransactionType.Relocation), this.CurrentWarehouseID, string.IsNullOrEmpty(transactionNo) ? "" : " AND (WMS_OrderHeader.OrderNo = '" + transactionNo.Replace("'", "") + "')",
//                      date1.HasValue && date2.HasValue ? " AND (WMS_ProductTransaction.TransactionDate>='" + date1.Value.ToString("yyyy-MM-dd") + "' AND WMS_ProductTransaction.TransactionDate< '" +  date2.Value.ToString("yyyy-MM-dd") + "')" : "");


            DataSet ds = QI.BLL.Inventory.Product.GetStockRelocTransaction(Convert.ToInt32(this.CurrentWarehouseID), transactionNo, date1, date2);

            if (ds != null)
            {
                if (ds.Tables.Count > 0)
                    btnExport.Visible = ds.Tables[0].Rows.Count != 0;
            }


            gvwOrderLine.DataSource = ds;
            gvwOrderLine.DataBind();    

        }

    }
}

