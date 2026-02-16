using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QI;
using QI.UI.Admin;
using Microsoft.Web.Services3.Security.Tokens;
using System.Data;
using QI.BLL.WMS;

public partial class Admin_AdminReport_WarehouseMatrixProduct : AdminBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
       
        try
        {
            string CategoryID = Request.QueryString["ReportsCategoryID"].ToString();

            var somsService = new QI.BLL.SOMS.SOMSWebService();
            somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            somsService.SetPolicy("ClientPolicy");
            somsService.Timeout = 5 * 60 * 1000;

            DataSet resultDS = somsService.GetProductMatrix("", Convert.ToInt32(CategoryID));
            //Session["ProductMatrix"] = resultDS;

            int RowCount = resultDS.Tables[0].Rows.Count;
            lblTotalRecords.Text = "Total record(s): " + RowCount.ToString("N0");


            //this.gvwProductMatrix.PageSize = Convert.ToInt32(this.ddlItemsPerPage.SelectedValue);
            //this.gvwProductMatrix.DataSource = (DataSet)Session["ProductMatrix"]; //result;
            this.gvwProductMatrix.DataSource = resultDS;
            //this.gvwProductMatrix.PageIndex = 0;
            this.gvwProductMatrix.DataBind();
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "AdminReport-WarehouseMatrixProduct: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
            PopupMsg("Internal Error Occurred");
        }
    }

    protected void gvwProductMatrix_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }
    protected void gvwProductMatrix_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }
    protected void gvwProductMatrix_RowCreated(object sender, GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }
}
