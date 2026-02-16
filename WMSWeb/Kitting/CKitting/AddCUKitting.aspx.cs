using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using QI.BLL.WMS;
using QI.UI.Admin;
using Microsoft.Web.Services3.Security.Tokens;
using QI;
using System.Collections.Generic;

public partial class Kitting_CKitting_AddCUKitting : AdminBasePage
{
    DataTable boms = new DataTable();

    #region Page Events

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.Cache["ProductList"] == null)
            WMSQNDBServiceProxy.wsGetProductSupplimentListAsync(Globals.LoggedinUserID().Value, "ProductList");
        else
            InitialProdDropDown((QI.BLL.Inventory.ProductInfo[])Page.Cache["ProductList"]);

        if (Page.IsPostBack)
            return;

        ddlBomLotID.Items.Insert(0, new ListItem("--- Select Custom Kit Item ---", ""));
    }

    #endregion

    #region Button Events

    protected void btnSave_Click(object sender, EventArgs e)
    {
        Page.Validate("Save");
        if (!Page.IsValid)
            return;

        //1. Get data from session. Give up if no data exist
        var UnCustomKits = Session["UnCustomKits"] as List<QI.BLL.WMS.CustomKit>;
        var unCustomKit = Session["UnCustomKit"] as CustomKit;

        if (unCustomKit == null)
        {
            lblMsg.Text = "No Components in this Custom List.";
            return;
        }

        var uservalue = Convert.ToInt32(txtQuantity.Text);
        var minvalue = unCustomKit.CustomKitItems.Min(t => t.InvQty);
        if (uservalue > minvalue)
        {
            PopupMsg("Insufficient inventory. Maximum " + minvalue + " items to be Un-kitted.");
            return;
        }

        foreach (var item in unCustomKit.CustomKitItems)
        {
            item.InvQty1 = item.Ratio * Convert.ToInt32(txtQuantity.Text);
        }
        unCustomKit.ProdSuppID = Convert.ToInt64(GetDropDownListValue(ddlProductCode));
        unCustomKit.TransID = Convert.ToInt64(GetDropDownListValue(ddlBomLotID));
        unCustomKit.Quantity = Convert.ToInt32(txtQuantity.Text);

        var bominfo = WMSServiceProxy.GetCustomBOMDetailsInfo(unCustomKit.TransID);
        if (bominfo.Tables.Count > 0 && bominfo.Tables[0].Rows.Count > 0)
            unCustomKit.BomLotID = (long)bominfo.Tables[0].Rows[0]["BomLotID"];

        if (UnCustomKits.Count(t => t.TransID == unCustomKit.TransID) > 0)
        {
            PopupMsg("This custom kit is already added into the list.");
            return;
        }

        UnCustomKits.Add(unCustomKit);

        var prodSuppliment = ProductSuppliment.GetProductSupplimentByID(unCustomKit.ProdSuppID);
        unCustomKit.ProdCode = prodSuppliment.ProductID;
        unCustomKit.ProdName = prodSuppliment.ProductDesc;

        Session["UnCustomKits"] = UnCustomKits;

        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_parent_refresh", "parent.CallChildAction('" + Request.QueryString["chld_id"].ToString() + "','Refresh');parent.CloseParentModelPopup();", true);
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Page.Validate("Search");
        if (!Page.IsValid)
            return;

        Session["UnCustomKit"] = null;
        GetBOMStructure();
    }

    #endregion

    #region Business Object Handler

    private void GetCustBOMLotList()
    {
        var items = WMSServiceProxy.wsGetOutstandingCustomKitBOM(Globals.LoggedinUserID().Value, CurrentWarehouseID, Convert.ToInt64(GetDropDownListValue(ddlProductName)));

        if (items == null || items.Tables.Count == 0 || items.Tables[0].Rows.Count == 0)
        {
            ddlBomLotID.Items.Clear();
            ddlBomLotID.Items.Insert(0, new ListItem("--- Not avaliable ---", ""));
            lblMsg.Text = "There is no Custom-Kitted Item of this product.";
            gvwInventoryCombo.DataBind();
        }
        else
        {
            var selectedValue = GetDropDownListValue(ddlBomLotID);
            ddlBomLotID.DataSource = items;
            ddlBomLotID.DataBind();
            if (ddlBomLotID.Items.FindByValue(selectedValue) != null)
                ddlBomLotID.SelectedValue = selectedValue;
        }
        //var dataset = WMSServiceProxy.GetCustomBOMLotIDByAssemblyID(CurrentWarehouseID, Convert.ToInt64(GetDropDownListValue(ddlProductName)), string.Empty);
        //if (dataset.Tables.Count > 0 && dataset.Tables[0].Rows.Count != 0)
        //{
        //    var selectedValue = GetDropDownListValue(ddlBomLotID);
        //    ddlBomLotID.DataSource = dataset;
        //    ddlBomLotID.DataTextField = "ID";
        //    ddlBomLotID.DataValueField = "TransID";
        //    ddlBomLotID.DataBind();
        //    if (ddlBomLotID.Items.FindByValue(selectedValue) != null)
        //        ddlBomLotID.SelectedValue = selectedValue;
        //}
        //else
        //{
        //    ddlBomLotID.Items.Clear();
        //    ddlBomLotID.Items.Insert(0, new ListItem("--- Select Custom Kit Item ---", ""));
        //    lblMsg.Text = "There is no Custom-Kitted Item of this product.";
        //    gvwInventoryCombo.DataBind();
        //}

    }

    private void GetBOMStructure()
    {
        lblMsg.Text = "";

        if (string.IsNullOrEmpty(ddlBomLotID.SelectedValue))
            return;

        DataSet dsCustBom = WMSServiceProxy.GetCustomBOMDetailsInfo(Convert.ToInt64(ddlBomLotID.SelectedValue));

        if (dsCustBom.Tables.Count > 0 && dsCustBom.Tables[0].Rows.Count > 0)
        {
            tblBOM.Visible = true;
            var unCustomKit = new CustomKit();
            unCustomKit.CustomKitItems = new List<CustomKitItem>();

            foreach (DataRow drwBOM in dsCustBom.Tables[0].Rows)
            {
                var unCustomKitItem = new CustomKitItem();
                unCustomKitItem.TransID = drwBOM.Field<long>("TransID");
                unCustomKitItem.BOMLotID = drwBOM.Field<long>("BOMLotID");
                unCustomKitItem.LMID = drwBOM.Field<string>("LMID");
                unCustomKitItem.Status = drwBOM.Field<string>("Status");
                unCustomKitItem.ComponentID = drwBOM.Field<string>("ComponentID");
                unCustomKitItem.ParentID = drwBOM.Field<string>("ParentID");
                unCustomKitItem.Ratio = drwBOM.Field<decimal>("Ratio");
                unCustomKitItem.Component = drwBOM.Field<string>("Component");
                unCustomKitItem.Parent = drwBOM.Field<string>("Parent");
                unCustomKitItem.FGQty = drwBOM.Field<int>("FGQty");
                unCustomKitItem.CQty = drwBOM.Field<int>("CQty");
                unCustomKitItem.InvQty = drwBOM.Field<int>("InvQty");
                unCustomKitItem.InvQty1 = unCustomKitItem.Ratio * unCustomKitItem.InvQty;
                unCustomKit.CustomKitItems.Add(unCustomKitItem);
            }

            Session["UnCustomKit"] = unCustomKit;
            gvwInventoryCombo.DataSource = unCustomKit.CustomKitItems;
            gvwInventoryCombo.DataBind();
        }
        else
        {
            gvwInventoryCombo.DataBind();
            tblBOM.Visible = false;
            lblMsg.Text = "Un-kitting proccess can not be allowed for this product. Product should have Components to un-kit the product.";
        }
    }

    private void InitialProdDropDown(QI.BLL.Inventory.ProductInfo[] items)
    {
        ddlProductName.DataSource = items.OrderBy(t => t.ProdName);
        ddlProductCode.DataSource = items.OrderBy(t => t.ProdCode);
        ddlProductName.DataTextField = "ProdName";
        ddlProductName.DataValueField = "ProdSuppID";
        ddlProductCode.DataTextField = "ProdCode";
        ddlProductCode.DataValueField = "ProdSuppID";
        ddlProductName.DataBind();
        ddlProductCode.DataBind();
        ddlProductName.Items.Insert(0, new ListItem("--Search By Product Name--", ""));
        ddlProductCode.Items.Insert(0, new ListItem("--Search By Product Code--", ""));
    }

    private void _qndbproxy_wsGetProductSupplimentListCompleted(object sender, QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventArgs e)
    {
        if (e.Result.Count() > 0)
        {
            InitialProdDropDown(e.Result);
            Page.Cache.Insert("ProductList", e.Result);
        }
    }

    #endregion

    #region DropDown Events

    protected void ddlProductName_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetCustBOMLotList();
    }

    protected void ddlProductCode_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetCustBOMLotList();
    }

    #endregion

    #region Grid Events

    protected void gvwInventoryCombo_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }

    protected void gvwInventoryCombo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }

    protected void gvwInventoryCombo_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }

    #endregion

    #region Utility

    // Added for CustKit by Paul on 20101203
    private QI.BLL.WMS.WMSService _wmsproxy;
    private QI.BLL.WMS.WMSService WMSServiceProxy
    {
        get
        {
            if (_wmsproxy == null)
            {
                _wmsproxy = new QI.BLL.WMS.WMSService();
                _wmsproxy.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                _wmsproxy.SetPolicy("ClientPolicy");
            }
            return _wmsproxy;
        }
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
                _qndbproxy.wsGetProductSupplimentListCompleted += new QI.BLL.Inventory.wsGetProductSupplimentListCompletedEventHandler(_qndbproxy_wsGetProductSupplimentListCompleted);
            }
            return _qndbproxy;
        }
    }

    private string wsError(string errorcode)
    {
        switch (errorcode)
        {
            case "100":
                return "Invalid Password";
            case "101":
                return "Invalid Warehouse";
            case "102":
                return "Invalid UserID";
            case "103":
                return "Invalid ShipStatus";
            case "104":
                return "Invalid ShipNo";
            case "105":
                return "No record found";
            case "106":
                return "Invalid TCType";
            case "107":
                return "Not Enough Stock";
            case "110":
                return "Webservice Error";
            default:
                return "Successful";
        }
    }

    #endregion
}
