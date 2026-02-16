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
using QI;
using QI.BLL.WMS;
using QI.UI.Admin;
using Microsoft.Web.Services3.Security.Tokens;

public partial class Kitting_CKitting_AddCKitting : AdminBasePage
{
    private int MinQty
    {
        get
        {
            return (int)ViewState["MinQty"];
        }
        set
        {
            ViewState["MinQty"] = value;
        }
    }

    #region Page Events

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.Cache["ProductList"] == null)
            WMSQNDBServiceProxy.wsGetProductSupplimentListAsync(Globals.LoggedinUserID().Value, "ProductList");
        else
            InitialProdDropDown((QI.BLL.Inventory.ProductInfo[])Page.Cache["ProductList"]);

        if (Page.IsPostBack)
            return;

        MinQty = int.MaxValue;


        if (Request.QueryString["edit"] != null && Request.QueryString["edit"].ToString() != "")
        {
            var dsCustBom = Session["KittingListExtra"] as DataSet;
            if (dsCustBom == null)
                return;

            var dtCustBom = dsCustBom.Tables[Convert.ToInt32(Request.QueryString["edit"])];
            var prodsuppids = dtCustBom.TableName.Split('_');

            ddlProductCode.SelectedValue = prodsuppids.First();
            ddlProductName.SelectedValue = prodsuppids.First();

            Session["AddKittingExtra"] = dtCustBom;
            gvwInventoryCombo.DataSource = dtCustBom;
            gvwInventoryCombo.DataBind();
        }
    }

    #endregion

    #region Button Events

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        MinQty = int.MaxValue;
        Session["AddKittingExtra"] = null;
        GetBOMStructure();
        SetUpContorls();
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        //reset the value for calcucating again
        MinQty = int.MaxValue;

        var boms = Session["AddKittingExtra"] as DataTable;
        if (boms == null)
        {
            PopupMsg("Please select a valid finished good.");
            return;
        }

        if (string.IsNullOrEmpty(GetDropDownListValue(ddlProductName1)))
        {
            PopupMsg("Please select a component product for custom kitting.");
            return;
        }

        if (string.IsNullOrEmpty(txtComponentQty.Text))
        {
            PopupMsg("Please enter Component Quantity for each finished good.");
            return;
        }

        var pProduct = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(GetDropDownListValue(ddlProductName)));
        var cProduct = ProductSuppliment.GetProductSupplimentByID(Convert.ToInt64(GetDropDownListValue(ddlProductName1)));
        foreach (DataRow bomsRow in boms.Rows)
        {
            if (bomsRow["ProductID"].ToString() == cProduct.ProductSupplimentID.ToString())
            {
                bomsRow["Qty"] = Convert.ToInt32(txtComponentQty.Text);
                bomsRow["RootQty"] = Convert.ToInt32(txtComponentQty.Text);
                gvwInventoryCombo.DataSource = boms;
                gvwInventoryCombo.DataBind();
                return;
            }
        }

        if (!boms.Columns.Contains("Kit_fgQty"))
            boms.Columns.Add("Kit_fgQty", Type.GetType("System.Int32"));

        boms.Rows.Add(
            Convert.ToInt64(GetDropDownListValue(ddlProductName1)),
            Convert.ToInt64(GetDropDownListValue(ddlProductName)),
            Convert.ToInt32(txtComponentQty.Text),
            Convert.ToInt32(txtComponentQty.Text), 1, null, null,
            cProduct.ProductDesc,
            pProduct.ProductDesc,
            cProduct.ProductID,
            pProduct.ProductID);
        gvwInventoryCombo.DataSource = boms;
        gvwInventoryCombo.DataBind();
        btnSave.Visible = (gvwInventoryCombo.Rows.Count > 0);
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        Page.Validate("Save");
        if (!Page.IsValid)
            return;

        var dtBOM = Session["AddKittingExtra"] as DataTable;

        if (dtBOM == null)
        {
            SetUpContorls();
            lblMsg.Text = "No Components in this Custom List.";
            return;
        }

        if (Convert.ToInt32(txtComboQty.Text) > MinQty)
        {
            if (MinQty == 0)
                PopupMsg("Insufficient inventory, You can not kit this product.");
            else
                PopupMsg("Insufficient inventory. Maximum " + MinQty + " items to be kitted.");
            return;
        }

        // Update the Cached DataSet for going back the main page
        if (!dtBOM.Columns.Contains("Kit_fgQty"))
            dtBOM.Columns.Add("Kit_fgQty", Type.GetType("System.Int32"));

        dtBOM.Columns["Kit_fgQty"].Expression = txtComboQty.Text;

        var polist = (Session["KittingListExtra"] == null) ? new DataSet() : (DataSet)Session["KittingListExtra"];
        if (Request.QueryString["edit"] != null && Request.QueryString["edit"].ToString() != "")
            polist.Tables.RemoveAt(Convert.ToInt32(Request.QueryString["edit"]));

        try
        {
            DataTable bomClone = dtBOM.Copy();
            bomClone.TableName = dtBOM.Rows[0]["AssemblyID"].ToString() + "_" + dtBOM.Rows[0]["ProductID"].ToString();
            polist.Tables.Add(bomClone);
        }
        catch (System.Data.DuplicateNameException dne)
        {
            PopupMsg("This final goods is already used in this batch !");
            return;
        }

        Session["KittingListExtra"] = polist;
        Session["AddKittingExtra"] = null;
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_parent_refresh", "parent.CallChildAction('" + Request.QueryString["chld_id"].ToString() + "','Refresh');parent.CloseParentModelPopup();", true);
    }

    protected void btnClose_Click(object sender, EventArgs e)
    {
        Session["AddKittingExtra"] = null;
        ScriptManager.RegisterClientScriptBlock(this, GetType(), "call_parent_refresh", "parent.CloseParentModelPopup();", true);
    }

    #endregion

    #region Business Object Handler

    private void SetUpContorls()
    {
        //if (gvwInventoryCombo.Rows.Count > 0)
        //{
        //    ltlComponent.Visible = true;
        //    ddlProductName1.Visible = true;
        //    ddlProductCode1.Visible = true;
        //    ltlQtyFinishedGood.Visible = true;
        //    txtComponentQty.Visible = true;
        //    btnAdd.Visible = true;
        //    gvwInventoryCombo.Visible = true;
        //}
        //else
        //{
        //    ltlComponent.Visible = false;
        //    ddlProductName1.Visible = false;
        //    ddlProductCode1.Visible = false;
        //    ltlQtyFinishedGood.Visible = false;
        //    txtComponentQty.Visible = false;
        //    btnAdd.Visible = false;
        //    gvwInventoryCombo.Visible = false;
        //}
    }

    private void GetBOMStructure()
    {
        lblMsg.Text = "";
        DataSet dsCustBom = null;
        DataTable dtCustBom = null;

        if (string.IsNullOrEmpty(GetDropDownListValue(ddlProductName)))
        {
            Session["AddKittingExtra"] = null;
            gvwInventoryCombo.DataSource = dtCustBom;
            gvwInventoryCombo.DataBind();
            return;
        }

        dsCustBom = WMSServiceProxy.GetNormalBOMsByAssemblyID(Convert.ToInt64(GetDropDownListValue(ddlProductName)), string.Empty);
        dtCustBom = dsCustBom.Tables[0];

        if (dtCustBom.Rows.Count > 0)
        {
            Session["AddKittingExtra"] = dtCustBom;
            gvwInventoryCombo.DataSource = dtCustBom;
            gvwInventoryCombo.DataBind();
        }
        else
        {
            Session["AddKittingExtra"] = null;
            gvwInventoryCombo.DataBind();
            lblMsg.Text = "Kitting process is not allowed for this product, it should have components to be kitted.";
        }
    }

    private void InitialProdDropDown(QI.BLL.Inventory.ProductInfo[] items)
    {
        ddlProductName.DataSource = items.OrderBy(t => t.ProdName);
        ddlProductCode.DataSource = items.OrderBy(t => t.ProdCode);
        ddlProductName1.DataSource = items.OrderBy(t => t.ProdName);
        ddlProductCode1.DataSource = items.OrderBy(t => t.ProdCode);

        ddlProductName.DataTextField = "ProdName";
        ddlProductName.DataValueField = "ProdSuppID";
        ddlProductCode.DataTextField = "ProdCode";
        ddlProductCode.DataValueField = "ProdSuppID";
        ddlProductName1.DataTextField = "ProdName";
        ddlProductName1.DataValueField = "ProdSuppID";
        ddlProductCode1.DataTextField = "ProdCode";
        ddlProductCode1.DataValueField = "ProdSuppID";

        ddlProductName.DataBind();
        ddlProductCode.DataBind();
        ddlProductName1.DataBind();
        ddlProductCode1.DataBind();

        ddlProductName.Items.Insert(0, new ListItem("--Search By Product Name--", ""));
        ddlProductCode.Items.Insert(0, new ListItem("--Search By Product Code--", ""));
        ddlProductName1.Items.Insert(0, new ListItem("--Search By Product Name--", ""));
        ddlProductCode1.Items.Insert(0, new ListItem("--Search By Product Code--", ""));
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

    #region Grid Events

    protected void gvwInventoryCombo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        var dataitem = e.Row.DataItem as DataRowView;
        var rootQty = dataitem.Row.Field<int>("RootQty");
        var comboID = dataitem.Row.Field<string>("ComboID");
        var currentstock = WMSQNDBServiceProxy.wsGetOutgoingStock(Globals.LoggedinUserID().Value, CurrentWarehouseID, comboID, null);
        var kittedvalue = (currentstock / rootQty);

        if (rootQty > currentstock)
            e.Row.ForeColor = System.Drawing.Color.Red;

        if (MinQty > kittedvalue)
            MinQty = kittedvalue;

        e.Row.Cells[7].Text = currentstock.ToString();
        e.Row.Cells[8].Text = kittedvalue.ToString();

        if (MinQty == 0)
            lblMsg.Text = "Insufficient component quantity. You can not kit the finished good with the following combinations.";
        else
            lblMsg.Text = "Maximum " + MinQty.ToString() + " items to be kitted.";
    }

    protected void gvwInventoryCombo_DataBound(object sender, EventArgs e)
    {
        GridView_DataBound(sender, e);
    }

    protected void gvwInventoryCombo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        GridView_RowCommand(sender, e);
    }

    protected void gvwInventoryCombo_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        GridView_RowCreated(sender, e);
    }

    protected void gvwInventoryCombo_SelectedIndexChanged(object sender, EventArgs e)
    {
        //reset the value for calcucating again
        MinQty = int.MaxValue;

        var boms = Session["AddKittingExtra"] as DataTable;

        if (boms != null)
        {
            boms.Rows.RemoveAt(gvwInventoryCombo.SelectedIndex);
            gvwInventoryCombo.DataSource = boms;
            gvwInventoryCombo.DataBind();
            gvwInventoryCombo.SelectedIndex = -1;
            btnSave.Visible = (gvwInventoryCombo.Rows.Count > 0);
        }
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
