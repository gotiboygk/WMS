using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using QI.UI.Admin;
using Microsoft.Web.Services3.Security.Tokens;
using QI;
using QI.BLL.WMS;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Reports_VihaanReport : AdminBasePage
{

    private string departmentID = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            var products = ProductSuppliment.GetProductSupplimentFilteredList();

            ddlProducts.DataSource = products;
            ddlProducts.DataBind();
            ddlProductCode.DataSource = products;
            ddlProductCode.DataBind();

        }
        base.Page_Load(sender, e);

        User users = QI.BLL.WMS.User.GetUserByID(Convert.ToInt32(Globals.LoggedinUserID()));
        departmentID = users.DepartmentID;

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.SearchOSList();
    }

    private void SearchOSList()
    {
        try
        {

            if (departmentID.ToLower() == "idc" || departmentID.ToLower() == "acc" || departmentID.ToLower() == "rnf" || departmentID.ToLower() == "avc" || departmentID.ToLower() == "avr")
            {

                string prodCode = "";
                DateTime? fromDate = null; 
                DateTime? toDate = null;

                prodCode = ddlProductCode.SelectedItem.Text.Trim();

                if (prodCode == "All Product(By Code)")
                    prodCode = "";

               
                var warehouseSuppliObject = new WarehouseSuppliment();
                warehouseSuppliObject = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

                int warehouseID = Convert.ToInt32(warehouseSuppliObject.WarehouseID);

                var wmsService = new QI.BLL.WMS.WMSService();
                wmsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                wmsService.SetPolicy("ClientPolicy");
                WMSService.Timeout = 5 * 60 * 1000;

                DataSet result = null;

                if (departmentID.ToLower() == "idc")
                    result = wmsService.GetVihaanOSList(1, fromDate, toDate, prodCode, "I4", warehouseID, Convert.ToInt32(this.CurrentWarehouseID), Convert.ToInt32(Globals.LoggedinUserID()));
                else
                    result = wmsService.GetVihaanOSAllotment(fromDate, toDate, prodCode, warehouseID, 0, Convert.ToInt32(Globals.LoggedinUserID()));


                Session["OSData"] = result;
                this.gvwOSList.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["VihaanOSSize"]);


                if (departmentID.ToLower() == "idc")
                {
                    this.gvwOSList1.Visible = false;

                    this.gvwOSList.Visible = true;
                    this.btnPass.Visible = true;
                }
                else   //in acc or rnf
                {
                    this.gvwOSList1.AllowPaging = true;
                    this.gvwOSList1.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["VihaanOSSize"]);
                    this.gvwOSList1.Visible = true;

                    this.gvwOSList.Visible = false;
                    this.btnPass.Visible = false;
                }

                this.gvwOSList.DataSource = (DataSet)Session["OSData"]; //result;
                this.gvwOSList.PageIndex = 0;
                this.gvwOSList.DataBind();
               

                this.gvwOSList1.DataSource = (DataSet)Session["OSData"]; //result;
                this.gvwOSList1.PageIndex = 0;
                this.gvwOSList1.DataBind();
               

                if (departmentID.ToLower() == "idc")
                {
                    if (this.gvwOSList.Rows.Count > 0)
                        btnPass.Visible = true;
                    else
                        btnPass.Visible = false;
                }
            }
            else
            {
                PopupMsg("You do not have rights to process Vihaan Shipment List.");
            }
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "Vihaan Shipment List: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
            PopupMsg("Internal Error Occurred");
            return;
        }

    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        if (departmentID.ToLower() == "idc" || departmentID.ToLower() == "acc" || departmentID.ToLower() == "rnf" || departmentID.ToLower() == "avc" || departmentID.ToLower() == "avr")
        {
            DataSet ds = (DataSet)Session["OSData"];

            if (this.gvwOSList.Rows.Count > 0 && this.gvwOSList1.Rows.Count > 0)
            {

                if (departmentID.ToLower() == "rnf" || departmentID.ToLower() == "acc" || departmentID.ToLower() == "avc" || departmentID.ToLower() == "avr")
                {
                    this.gvwOSList1.AllowPaging = false;
                    this.gvwOSList1.DataSource = Session["OSData"];
                    this.gvwOSList1.DataBind();
                    GridViewExportUtil.Export("VihaanShipmentList", gvwOSList1);
                }
                else if (departmentID.ToLower() == "idc")
                    GridViewExportUtil.Export("VihaanShipmentList", ds);
            }
        }
        else
        {
            PopupMsg("You do not have rights to export Vihaan Shipment List.");
        }
    }
    protected void btnPass_Click(object sender, EventArgs e)
    {

        try
        {
            Boolean isError = false;

            List<OSAllotmentParameter> osListParameter = this.GetDataToInsert();

            if (osListParameter.Count > 0)
            {
                var wmsService = new QI.BLL.WMS.WMSService();
                wmsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                wmsService.SetPolicy("ClientPolicy");
                WMSService.Timeout = 5 * 60 * 1000;

                var result = wmsService.ProcessVihaanOSAllotment(osListParameter.ToArray(), Convert.ToInt32(Globals.LoggedinUserID()));

                if (result == "")
                    isError = true;
                else if (result == "Successful")
                    isError = false;


                if (isError)
                {
                    PopupMsg("INSERT Vihaan OS Allotment process failed.");
                }
                else
                {
                    PopupMsg("Shipment allotment passed successfully.");
                    //this.SearchOSList();
                    this.ResetData();
                }

            }
            else
            {
                PopupMsg("Please select items to pass allotment.");
                return;
            }
        }


        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "Vihaan Shipment List: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
            PopupMsg("Internal Error Occurred");
            return;
        }
    }

    private List<OSAllotmentParameter> GetDataToInsert()
    {
        bool is1Checked = false;
        var OSParameterList = new List<OSAllotmentParameter>();

        foreach (GridViewRow gvrow in gvwOSList.Rows)
        {
            if (((CheckBox)gvrow.FindControl("chkCheck")).Checked && ((CheckBox)gvrow.FindControl("chkCheck")).Enabled)
            {
                if (!is1Checked)
                    is1Checked = true;

                var warehouseSuppliObject = new WarehouseSuppliment();
                warehouseSuppliObject = WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);

                int warehouseID = Convert.ToInt32(warehouseSuppliObject.WarehouseID);

                var OSParameter = new OSAllotmentParameter();

                OSParameter.orderNo = (((Label)gvrow.FindControl("lblOrderNo")).Text).ToString();
                OSParameter.shipNo = Convert.ToInt64(((Label)gvrow.FindControl("lblShipNo")).Text);
                OSParameter.receiptDate = Convert.ToDateTime(((Label)gvrow.FindControl("lblReceiptDate")).Text);
                OSParameter.receiptNum = (((Label)gvrow.FindControl("lblReceiptNo")).Text).ToString();
                OSParameter.year = Convert.ToInt32(((Label)gvrow.FindControl("lblYear")).Text);
                OSParameter.week = Convert.ToInt32(((Label)gvrow.FindControl("lblWeek")).Text);
                OSParameter.prodCode = (((Label)gvrow.FindControl("lblProdCode")).Text).ToString();
                OSParameter.prodName = (((Label)gvrow.FindControl("lblProdName")).Text).ToString();
                OSParameter.availableQty = ((Label)gvrow.FindControl("lblAvailableQty")).Text == "" ? 0 : Convert.ToInt32(((Label)gvrow.FindControl("lblAvailableQty")).Text);
                OSParameter.fullPrice = Convert.ToDecimal(((Label)gvrow.FindControl("lblFullPrice")).Text);
                OSParameter.vat_5 = Convert.ToDecimal(((Label)gvrow.FindControl("lblVAT5")).Text);
                OSParameter.vat_5_5 = Convert.ToDecimal(((Label)gvrow.FindControl("lblVAT5_5")).Text);
                OSParameter.vat_14 = Convert.ToDecimal(((Label)gvrow.FindControl("lblVAT14")).Text);
                OSParameter.vat_14_5 = Convert.ToDecimal(((Label)gvrow.FindControl("lblVAT14_5")).Text);
                OSParameter.shipFee = Convert.ToDecimal(((Label)gvrow.FindControl("lblShipFee")).Text);
                OSParameter.paidAmount = Convert.ToDecimal(((Label)gvrow.FindControl("lblPaidAmount")).Text);
                OSParameter.octroi = Convert.ToDecimal(((Label)gvrow.FindControl("lblOctroi")).Text);
                OSParameter.currency = (((Label)gvrow.FindControl("lblCurrency")).Text).ToString();
                OSParameter.paymentMode = (((Label)gvrow.FindControl("lblPaymentMode")).Text).ToString();
                OSParameter.qty = Convert.ToInt32(((Label)gvrow.FindControl("lblQty")).Text);
                OSParameter.bv = Convert.ToDecimal(((Label)gvrow.FindControl("lblBV")).Text);
                OSParameter.evPoint = Convert.ToDecimal(((Label)gvrow.FindControl("lblEV")).Text);
                OSParameter.demandDraftValue = Convert.ToDecimal(((Label)gvrow.FindControl("lblDemandDraft")).Text);
                OSParameter.irid = (((Label)gvrow.FindControl("lblIRID")).Text).ToString();
                OSParameter.irName = (((Label)gvrow.FindControl("lblIRName")).Text).ToString();
                OSParameter.add1 = (((Label)gvrow.FindControl("lblAdd1")).Text).ToString();
                OSParameter.add2 = (((Label)gvrow.FindControl("lblAdd2")).Text).ToString();
                OSParameter.city = (((Label)gvrow.FindControl("lblCity")).Text).ToString();
                OSParameter.state = (((Label)gvrow.FindControl("lblState")).Text).ToString();
                OSParameter.zipCode = (((Label)gvrow.FindControl("lblZipCode")).Text).ToString();
                OSParameter.country = (((Label)gvrow.FindControl("lblCountry")).Text).ToString();
                OSParameter.contactHome = (((Label)gvrow.FindControl("lblContactHome")).Text).ToString();
                OSParameter.contactMobile = (((Label)gvrow.FindControl("lblContactMobile")).Text).ToString();
                OSParameter.email = (((Label)gvrow.FindControl("lblEmail")).Text).ToString();
                OSParameter.timeDeliery = ((Label)gvrow.FindControl("lblTimeDelivery")).Text == "" ? new DateTime(2000, 01, 01) : Convert.ToDateTime(((Label)gvrow.FindControl("lblTimeDelivery")).Text);
                OSParameter.datePassed = DateTime.Now;
                OSParameter.status = "Allotment";
                OSParameter.warehouseID = warehouseID;
                OSParameter.createdBy = Convert.ToInt32(Globals.LoggedinUserID());

                OSParameterList.Add(OSParameter);
            }
        }

        return OSParameterList;
    }
    protected void gvwOSList_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }
    protected void gvwOSList_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }
    protected void gvwOSList_RowCreated(object sender, GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }
   
    protected void gvwOSList_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.gvwOSList.PageIndex = e.NewPageIndex;
        this.gvwOSList.DataSource = Session["OSData"];
        this.gvwOSList.DataBind();
    }

    protected void gvwOSList_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox chkCheck = (CheckBox)e.Row.FindControl("chkCheck");
            Label lblAvailableQty = (Label)e.Row.FindControl("lblAvailableQty");
            Label lblQty = (Label)e.Row.FindControl("lblQty");

            if (Convert.ToInt32(lblAvailableQty.Text) < Convert.ToInt32(lblQty.Text))
                chkCheck.Visible = false;              

        }
    }
    protected void gvwOSList1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }
    protected void gvwOSList1_RowCreated(object sender, GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }
    protected void gvwOSList1_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }
    protected void gvwOSList1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.gvwOSList1.PageIndex = e.NewPageIndex;
        this.gvwOSList1.DataSource = Session["OSData"];
        this.gvwOSList1.DataBind();
    }

    private void ResetData()
    {
        Session["OSData"] = null;

        gvwOSList.DataSource = (DataSet)Session["OSData"];
        gvwOSList.DataBind();

        gvwOSList1.DataSource = (DataSet)Session["OSData"];
        gvwOSList1.DataBind();

        this.btnPass.Visible = false;
    }
}
