using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Web.Services3.Security.Tokens;
using QI;
using QI.UI.Admin;
using System.Web.Script.Services;
using QI.BLL.WMS;
using System.Configuration;
using QI.BLL.Inventory;

public partial class Inventory_CurrentStockReport : AdminBasePage
{
    #region Private Members

    [System.Web.Services.WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static string[] wsGetProdList(string prefixText, int count)
    {
        var service = new QI.BLL.Inventory.WMSQNDBService();
        service.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        service.SetPolicy("ClientPolicy");
        return service.wsGetProdList(prefixText, count);
    }

    public static string objDataSourceSelect;

    #endregion

    #region Page Load Events

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack)
            return;

        aceProduct.ServiceMethod = "wsGetProdList";

        objDataSourceSelect = "GetCurrentStockReport";

        gvResult.PageSize = Convert.ToInt32(ConfigurationManager.AppSettings["CurrentStockReportPageSize"]);
    }

    #endregion

    #region Button Events

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string errorMsg;

        var prodsuppid = GetProductID(out errorMsg);

        if (!string.IsNullOrEmpty(errorMsg)) 
        {
            PopupMsg(errorMsg);
            return;
        }

        gvResult.PageIndex = 0;
        gvResult.DataSourceID = "objCurrentStock";
        objCurrentStock.SelectParameters.Clear();
        objCurrentStock.SelectParameters.Add("userid", Globals.LoggedinUserID().Value.ToString());
        objCurrentStock.SelectParameters.Add("whsuppid", CurrentWarehouseID.ToString());
        objCurrentStock.SelectParameters.Add("batchno", txtBatchNo.Text.Trim());
        objCurrentStock.SelectParameters.Add("lotno", txtLotNo.Text.Trim());
        objCurrentStock.SelectParameters.Add("prodsuppid", prodsuppid.ToString());
        FillGridView("0");
    }

    private long GetProductID(out string Msg) 
    {
        long productID = 0;

        var productCode = Validation.GetProductCode(txtProduct.Text.Trim());
        if (Globals.IsNumeric(productCode))
        {
            //To get the productSupplID
            productID = ProductSuppliment.GetProductSupplimentByCode(productCode).ProductSupplimentID;
        }
        else if (!string.IsNullOrEmpty(productCode))
        {
            Msg = productCode;
            return productID;
        }

        Msg = string.Empty;
        return productID;
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        string errorMsg;

        var prodsuppid = GetProductID(out errorMsg);

        if (!string.IsNullOrEmpty(errorMsg)) 
        {
            PopupMsg(errorMsg);
            return;
        }

        var datasource = CurrentStockReport.GetCurrentStockReport(Globals.LoggedinUserID().Value, CurrentWarehouseID, txtBatchNo.Text.Trim(), txtLotNo.Text.Trim(), prodsuppid, 0, Int32.MaxValue);
        if (datasource == null)
            return;

        GridViewExportUtil.Export("Current Stock Report", datasource);
    }

    #endregion

    #region Grid Events

    protected void gvResult_DataBound(object sender, EventArgs e)
    {
        GridView_DataBound(sender, e);
    }

    protected void gvResult_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridView_RowCommand(sender, e);
    }

    protected void gvResult_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        GridView_RowCreated(sender, e);
    }
    #endregion
    
    protected void gvResult_PageIndexChanged(object sender, EventArgs e)
    {

        this.objCurrentStock.SelectMethod = objDataSourceSelect;
        this.objCurrentStock.SelectCountMethod = objDataSourceSelect + "Count";        
    }

    protected void gvResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        //gvResult.PageIndex = e.NewPageIndex;
    }

    private void FillGridView(string filter)
    {
        //this.gvResult.PageIndex = 0;
        if (filter == "0")
        {
            //this.objInventory.SelectParameters.Clear();
        }
        this.objCurrentStock.SelectMethod = objDataSourceSelect;
        this.objCurrentStock.SelectCountMethod = objDataSourceSelect + "Count";
        this.gvResult.DataBind();
    }
}
