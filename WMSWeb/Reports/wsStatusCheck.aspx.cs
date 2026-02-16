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
using System.IO;
using QI.WS;
using QI.BLL.WMS;
using QI;
using Excel;

namespace QI.UI.Admin
{
    public partial class Admin_Inventory_StockMovement : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                txtSearch.Visible = false;
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwStockMovement.Rows.Count > 0)
            {
                GridViewExportUtil.Export("Status Check", gvwStockMovement);
            }
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            DataSet wb = new DataSet();
            DataSet ds1 = new DataSet();
            DataTable dt1 = new DataTable();
            var SingSearchValue = string.Empty;

            if (ddlCheckType.SelectedValue == "2")
            {
                dt1.Columns.Add("ShipNo");
                SingSearchValue = txtSearch.Text.Trim();
            }
            else
            {
                dt1.Columns.Add("IRID");
                SingSearchValue = txtIRID.Text.Trim();
            }


            string ErrMsg = "";
            if (!string.IsNullOrEmpty(SingSearchValue))
            {
                DataRow dr = dt1.NewRow();
                dr[0] = SingSearchValue;
                dt1.Rows.Add(dr);
            }
            else
            {
                try
                {
                    ExcelDataReader excelReader = new ExcelDataReader(fuExcel.FileContent, true);
                    fuExcel.FileContent.Close();
                    wb = excelReader.WorkbookData;    // get the first worksheet of the workbook   
                    DataTable dt = excelReader.WorkbookData.Tables[0];

                    int k = 0;

                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Columns.Count > 0)
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                if (dr[0] != DBNull.Value)
                                {
                                    if (ddlCheckType.SelectedValue == "2")
                                    {
                                        if (Globals.IsNumeric(dr[0]))
                                        {
                                            k += 1;
                                            DataRow dr1 = dt1.NewRow();
                                            dr1[0] = dr[0];
                                            dt1.Rows.Add(dr1);
                                        }
                                        else
                                        {
                                            ErrMsg = "Invalid data.";
                                        }
                                    }
                                    else
                                    {
                                        k += 1;
                                        DataRow dr1 = dt1.NewRow();
                                        dr1[0] = dr[0];
                                        dt1.Rows.Add(dr1);
                                    }
                                }
                            }


                        }
                        else
                            ErrMsg = "Uploaded file is not in a specified format, please download the excel template, fill in the details and upload.";
                    }
                    else
                        ErrMsg = "Please enter the details, before you upload.";
                }
                catch (Exception ex)
                {
                    // ErrMsg = "Incorrect format. Please check and upload again.";
                    ErrMsg = ex.Message;
                }
            }
            

            if (!string.IsNullOrEmpty(ErrMsg))
                PopupMsg(ErrMsg);
            else
            {
                WarehouseSuppliment house = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                DataSet ds = new DataSet();
                if (house != null)
                {
                    ds1.Tables.Add(dt1);  

                    //WMSWebService wmsservice = new WMSWebService();
                    var temp = WMSWebService.Timeout;
                    WMSWebService.Timeout = -1;
                    ds = WMSWebService.wsShipmentCheckStatus(ConfigurationManager.AppSettings["ISMPass"].ToString(), house.WarehouseID.Value, Globals.LoggedinUserName(), Convert.ToInt32(ddlRptType.SelectedValue), Convert.ToInt32(ddlCheckType.SelectedValue), Convert.ToInt32(ddlStatus.SelectedValue), ds1);
                    WMSWebService.Timeout = temp;
                }


                gvwStockMovement.DataSource = ds;
                gvwStockMovement.DataBind();
            }


           
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/ms-excel";
            Response.AppendHeader("Content-Disposition", "attachment; filename=ShipNoIRIDSearchTemplate.xls");
            Response.TransmitFile(Server.MapPath("~/Includes/Resources/ShipNoIRIDSearchTemplate.xls"));
            Response.End();
        }

       

        protected void gvwUser_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }
        protected void gvwUser_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void gvwStockMovement_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                try
                {
                    string batchnos = string.Empty;
                    string shipno = DataBinder.Eval(e.Row.DataItem, "ShipNo").ToString();
                    if (!string.IsNullOrEmpty(shipno))
                    {
                      DataSet ds = QI.BLL.Inventory.Product.GetShipmentInfo("select DESCRIPTION  from WMS_OrderLine WHERE SHIPNO=" + shipno.ToString());
                        if(ds != null)
                            if(ds.Tables.Count>0)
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
                                                                    batchnos =", " + ds1.Tables[0].Rows[0][0].ToString();
                                                            }
                                                }
                                            }
                                        }
                                    }

                    }

                    e.Row.Cells[1].Text = batchnos;
                }
                catch
                {
                }

            }
        }

        /// <summary>
        /// Check Type To change the UI dynamically
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void ddlCheckType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCheckType.SelectedValue == "2")
            {
                lblSearchType.Text = "Ship No";
                txtIRID.Visible = false;
                txtSearch.Visible = true;
                txtIRID.Text = string.Empty;
            }
            else
            {
                lblSearchType.Text = "IRID";
                txtIRID.Visible = true;
                txtSearch.Visible = false;
                txtSearch.Text = string.Empty;
            }
        }
}
}