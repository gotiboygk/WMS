using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Script.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Web.Services3.Security.Tokens;
using QI;
using QI.BLL.Inventory;
using QI.BLL.WMS;
using QI.UI.Admin;

public partial class Incoming_LostInTransit : AdminBasePageN
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack)
            return;

        aceProduct.ServiceMethod = "wsGetProdList";
        //aceProduct.ServicePath = System.Configuration.ConfigurationManager.AppSettings["WMSQNDBWebService"];

        udpPanel.Visible = false;
        btnConfirm.Visible = false;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetReturnShipment();
    }

    protected void btnConfirm_Click(object sender, EventArgs e)
    {
        Page.Validate("Confirm");
        if (!Page.IsValid)
            return;

        var lostInTransits = new List<LostInTransit>();
        var dsShipment = Session["Result"] as DataSet;

        foreach (DataRow drwShipment in dsShipment.Tables[0].Rows)
        {
            var irid = drwShipment.Field<string>("IRID");
            var qndbOrderNo = drwShipment.Field<string>("OrderNo");
            var prodcode = drwShipment.Field<string>("ProdCode");
            var quantity = drwShipment.Field<int>("Quantity");
            var shipno = drwShipment.Field<decimal>("ShipNo");

            var prodsupp = ProductSuppliment.GetProductSupplimentByCode(prodcode);

            var lostInTransit = new LostInTransit();
            lostInTransit.AWB = txtAWB.Text;
            lostInTransit.CustomDescription = irid;
            lostInTransit.Remark = txtDocumentReference.Text;
            lostInTransit.ProductSupplimentID = prodsupp.ProductSupplimentID;
            lostInTransit.QNDBOrderNo = qndbOrderNo;
            lostInTransit.Quantity = quantity;
            lostInTransit.ShipNo = shipno;
            lostInTransit.WarehouseSupplimentID = WarehouseSuppID;
            lostInTransits.Add(lostInTransit);
        }

        string errorMessage;
        var result = WMSQNDBServiceProxy.wsProcessLostInTransit(Globals.LoggedinUserID().Value, lostInTransits.ToArray(), out errorMessage);

        if (string.IsNullOrEmpty(errorMessage))
        {
            gvwShipment.DataSource = null;
            gvwShipment.DataBind();
            udpPanel.Visible = false;
            btnConfirm.Visible = false;

            Session.Remove("Result");
            PopupMsg(result);
        }
        else
        {
            PopupMsg(errorMessage);
        }
    }

    #region Business Events Handler

    private void GetReturnShipment()
    {
        var whsupp = WarehouseSuppliment.GetWarehouseSupplimentByID(WarehouseSuppID);
        //var whid = Convert.ToInt32(ddlWarehouses.SelectedValue);
        var shipno = Convert.ToInt64(txtShipNo.Text);

        var result = WMSQNDBServiceProxy.wsGetReturnShipmentForLIT(Globals.LoggedinUserID().Value, txtIRID.Text, whsupp.WarehouseID.Value, shipno, GetProductCodeSelectedValue());

        Session["Result"] = result;

        gvwShipment.DataSource = result;
        gvwShipment.DataBind();

        if (result.Tables.Count > 0 && result.Tables[0].Rows.Count > 0)
        {
            udpPanel.Visible = true;
            btnConfirm.Visible = true;
        }
        else
        {
            PopupMsg("No record found!");
            udpPanel.Visible = false;
            btnConfirm.Visible = false;
        }
    }

    private bool IsShipmentValid(decimal shipno)
    {
        return true;
    }

    #endregion

    #region Grid Events

    protected void gvwShipment_RowDataBind(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        if (e.Row.DataItem != null)
        {
            var result = Session["Result"] as DataSet;

            var gvwShipmentDetail = e.Row.FindControl("gvwShipmentDetail") as GridView;
            gvwShipmentDetail.DataSource = result;
            gvwShipmentDetail.DataBind();
        }
    }

    protected void gvwShipment_DataBound(object sender, EventArgs e)
    {
        GridView_DataBound(sender, e);
    }

    protected void gvwShipment_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridView_RowCommand(sender, e);
    }

    protected void gvwShipment_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        GridView_RowCreated(sender, e);
    }

    #endregion

    #region Utility

    private QI.BLL.Inventory.WMSQNDBService _qndbproxy;
    private QI.BLL.Inventory.WMSQNDBService WMSQNDBServiceProxy
    {
        get
        {
            if (_qndbproxy == null)
            {
                _qndbproxy = new QI.BLL.Inventory.WMSQNDBService();
                _qndbproxy.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                _qndbproxy.SetPolicy("ClientPolicy");
            }
            return _qndbproxy;
        }
    }

    /// <summary>
    /// Page method for getting product list
    /// </summary>
    /// <param name="prefixText">User wording</param>
    /// <param name="count">Number of wording to fire the event</param>
    /// <returns>a result return by the webservice wsGetProdList</returns>
    [System.Web.Services.WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static string[] wsGetProdList(string prefixText, int count)
    {
        var service = new QI.BLL.Inventory.WMSQNDBService();
        service.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        service.SetPolicy("ClientPolicy");
        return service.wsGetProdList(prefixText, count);
    }

    private string GetProductCodeSelectedValue()
    {
        return txtProduct.Text.Length >= 10 ? txtProduct.Text.Substring(0, 10) : string.Empty;
    }

    #endregion
}
