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
using System.Collections;

public partial class Incoming_BulkReshipment : AdminBasePageN
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack)
            return;

        ddlStorageType.DataSource = StorageType.GetStorageTypes();
        ddlStorageType.DataBind();
        ddlStorageType.Items.Insert(0, new ListItem("----- Select Storage Type -----", ""));

        ddlStockType.DataSource = StockType.GetStockTypes();
        ddlStockType.DataBind();
        ddlStockType.Items.Insert(0, new ListItem("----- Select Stock Type -----", ""));

        var activeWarehouseSupplimentList = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSuppliments();
        ddlWarehouses.DataSource = activeWarehouseSupplimentList;
        ddlWarehouses.DataBind();

        udpPanel.Visible = false;
        btnConfirm.Visible = false;

        //ddlLocation.Visible = false;
        ddlSubStockType.Visible = false;
        
    }

    private void GetReturnShipment()
    {
        int whid;
        WarehouseSuppliment whsupp;

        if (string.IsNullOrEmpty(ddlWarehouses.SelectedValue))
        {
            whsupp = WarehouseSuppliment.GetWarehouseSupplimentByID(WarehouseSuppID);
        }
        else
        {
            whid = Convert.ToInt32(ddlWarehouses.SelectedValue);
            whsupp = WarehouseSuppliment.GetWarehouseSupplimentByID(whid);
        }


        var result = WMSQNDBServiceProxy.wsGetReturnShipment(Globals.LoggedinUserID().Value, txtIRID.Text, whsupp.WarehouseID.Value, 0, string.Empty);

        if (result.Tables.Count > 0 && result.Tables[0].Rows.Count > 0)
        {
           // string tco = result.Tables[0].Rows[0].Field<string>("IRID");
            string inputTCO = txtIRID.Text;
            if (result.Tables[0].Columns.Contains("IRID"))
            {
                udpPanel.Visible = true;
                btnConfirm.Visible = true;
                gvwShipment.DataSource = result;
                gvwShipment.DataBind();
            }
            else
            {
                PopupMsg(string.Format(" IR ID. " + inputTCO + " is not available or delivered in the warehouse: {0}.", whsupp.DefaultLookUpText));
                //udpPanel.Visible = true;
                //btnConfirm.Visible = true;
                gvwShipment.DataSource = null;
                gvwShipment.DataBind();
            }
            
           

        }
        else
        {
            PopupMsg(string.Format("Shipment is not available or delivered in the warehouse: {0}.", whsupp.DefaultLookUpText));
            //udpPanel.Visible = false;
            //btnConfirm.Visible = false;
            gvwShipment.DataSource = null;
            gvwShipment.DataBind();
        }
    }

    protected void checkAll_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow row in gvwShipment.Rows)
        {
            CheckBox chk_all = (CheckBox)row.FindControl("chkChild");
            if (chk_all.Checked)
            {
                CheckBox chk_shipNo = (CheckBox)row.FindControl("chk_shipno");
                chk_shipNo.Checked = chk_all.Checked;
            }
        }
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

        if(string.IsNullOrEmpty(ddlLocation.SelectedValue)){
            lbl_location.InnerHtml = "Please select location no.";
            return;
        };
       

        var returnShipments = new List<ReturnShipment>();
        bool isShipNoChecked = false;
        foreach (GridViewRow row in gvwShipment.Rows)
        {
            CheckBox chk_shipNo = (CheckBox)row.FindControl("chk_shipno");

            if (chk_shipNo.Checked)
            {
                isShipNoChecked = isShipNoChecked ? true : chk_shipNo.Checked;
                Label irid = (Label)row.FindControl("lbl_IRID");
                Label qndbOrderNo = (Label)row.FindControl("lbl_orderNo");
                Label prodcode = (Label)row.FindControl("lbl_productCode");
                Label quantity = (Label)row.FindControl("lbl_qty");
                Label shipno = (Label)row.FindControl("lbl_shipNo");

                var prodsupp = ProductSuppliment.GetProductSupplimentByCode(prodcode.Text);

                var returnShipment = new ReturnShipment();
                returnShipment.AWB = txtAWB.Text;
                returnShipment.BatchNo = txtBatchNo.Text;
                returnShipment.CustomDescription = irid.Text;
                returnShipment.ExpiryDate = string.IsNullOrEmpty(txtExpiryDate.Text) ? (DateTime?)null : Convert.ToDateTime(txtExpiryDate.Text);
                returnShipment.LotNo = txtBatchNo.Text;
                returnShipment.ProductSupplimentID = prodsupp.ProductSupplimentID;
                returnShipment.QNDBOrderNo = qndbOrderNo.Text;
                returnShipment.Quantity = Convert.ToInt32(quantity.Text);
                returnShipment.Remarks = txtDocumentReference.Text;
                returnShipment.ShipNo = Convert.ToDecimal(shipno.Text);
                returnShipment.StockType = string.IsNullOrEmpty(ddlStockType.SelectedValue) ? 0 : Convert.ToInt32(ddlStockType.SelectedValue);
                returnShipment.LocationID = string.IsNullOrEmpty(ddlLocation.SelectedValue) ? 0 : Convert.ToInt32(ddlLocation.SelectedValue);
                returnShipment.StorageType = txtBatchNo.Text;
                if (!string.IsNullOrEmpty(ddlSubStockType.SelectedValue))
                    returnShipment.SubStockType = Convert.ToInt32(ddlSubStockType.SelectedValue);
                returnShipment.WarehouseSupplimentID = WarehouseSuppID;
                returnShipments.Add(returnShipment);
            }
        }

        if (!isShipNoChecked)
        {
            PopupMsg("Please select ship no.");
        }

        var result = WMSQNDBServiceProxy.wsProcessReturnShipmentBulk(Globals.LoggedinUserID().Value, returnShipments.ToArray());
        if (string.IsNullOrEmpty(result))
        {
            gvwShipment.DataSource = null;
            gvwShipment.DataBind();
            udpPanel.Visible = false;
            btnConfirm.Visible = false;
            lbl_location.InnerHtml = "";

            Session.Remove("Result");
            ResetAllValues();
            PopupMsg("Shipment updated successfully.");

        }
        else
        {
            PopupMsg(result);
        }

    }

    private void ResetAllValues()
    {
        txtAWB.Text = string.Empty;
        txtLotNo.Text = string.Empty;
        txtExternal.Text = string.Empty;
        txtDocumentReference.Text = string.Empty;
        ddlStorageType.SelectedIndex = 0;
        ddlStockType.SelectedIndex = 0;
        //ddlLocation.Visible = false;
    }

    protected void ddlStorageType_SelectedIndexChanged(object sender, EventArgs e)
    {
        ddlLocation.Visible = true;
        ddlLocation.Items.Clear();

        var storagetypeid = Convert.ToInt32(ddlStorageType.SelectedValue);
        var items = Location.GetLocationsStorageTypeID(storagetypeid, WarehouseSuppID);
        ddlLocation.DataSource = items;
        ddlLocation.DataBind();
        lbl_location.InnerHtml = "";

        if (items.Count == 0)
        {
            ddlLocation.Items.Add(new ListItem("---- Not Available ----", ""));
        }
    }

    public void PopupMsg(String Msg)
    {
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "pop", @"setTimeout(""popMsgDirect('" + Msg.Replace("'", "") + @"')"",10);", true);
    }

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
                _qndbproxy.UseDefaultCredentials = true;
            }
            return _qndbproxy;
        }
    }

}
