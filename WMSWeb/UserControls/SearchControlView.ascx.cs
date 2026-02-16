using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using QI;

public partial class UserControls_SearchControlView : System.Web.UI.UserControl
{
    //ProductShipments.ShipmentWS.ShipmentWS WSShipment =new ProductShipments.ShipmentWS.ShipmentWS();
    private void Page_PreRender(object sender, EventArgs e)
    {
        this.RangeRB.Attributes.Add("onClick", "SearchOptionChanged();");
        this.WeekRB.Attributes.Add("onClick", "SearchOptionChanged();");
        this.SearchBtn.Attributes.Add("onClick", "return RangeCheck();");
    }

    public event EventHandler ResetButtonClick;
    public event EventHandler SearchButtonClick;

    protected void Page_Load(object sender, EventArgs e)
    {
        ResetBtn.Click += ResetButtonClick;
        SearchBtn.Click += SearchButtonClick;

        if (!Page.IsPostBack)
            this.WeekRB.Checked = true;

        if (this.RangeRB.Checked == true)
        {
            this.WeekCalendar1.Enable = true;
            this.WeekCalendar2.Enable = true;
            this.WeekCalendar3.Enable = false;
        }
        else
        {
            this.WeekCalendar1.Enable = false;
            this.WeekCalendar2.Enable = false;
            this.WeekCalendar3.Enable = true;
        }
    }

    public void Setup(System.Web.UI.Page pageSource)
    {
        SetupStatusDDL();
        SetupShipTypeDDL(pageSource);
        SetupProductDDL(pageSource, "%", "%");
        SetupCountryDDL(pageSource, "%", "%");
        SetUpPaymentModeDDL();
        SetUpOnlineDDL();
    }

    public object[] GetAllParameters()
    {
        ArrayList param = new ArrayList();

        param.Add(this.ShipTypeDDL.SelectedValue);

        param.Add(this.StatusDDL.SelectedValue);

        param.Add(this.ProductDDL.SelectedValue);
        param.Add(this.CountryDDL.SelectedValue.Trim());

        if (this.SearchShipNoTB.Text == "")
            param.Add("%");
        else
        {
            decimal value;
            if (decimal.TryParse(this.SearchShipNoTB.Text, out value))
                param.Add(this.SearchShipNoTB.Text);
            else
                throw new Exception("Invaild ShipNo. Ship no must be numeric");
        }

        param.Add(this.WeekCalendar3.Week());
        param.Add(this.WeekCalendar3.Year());

        if (this.SearchTCOTB.Text != "")
            param.Add(this.SearchTCOTB.Text.ToString());
        else
            param.Add("%");


        if (this.SearchExtTB.Text != "")
            param.Add(this.SearchExtTB.Text.ToString());
        else
            param.Add("%");


        if (this.SearchAWBNoTB.Text != "")
            param.Add(this.SearchAWBNoTB.Text.ToString());
        else
            param.Add("%");


        param.Add(Convert.ToInt32(this.WeekCalendar1.Week(true)));
        param.Add(Convert.ToInt32(this.WeekCalendar1.Year(true)));
        param.Add(Convert.ToInt32(this.WeekCalendar2.Week(false)));
        param.Add(Convert.ToInt32(this.WeekCalendar2.Year(false)));

        param.Add(this.cboPaymentMode.SelectedValue);
        param.Add(this.cboOnline.SelectedValue);

        if (this.chkOS.Checked)
            param.Add(1);
        else
            param.Add(0);


        if (this.txtOrderNo.Text != "")
            param.Add(this.txtOrderNo.Text.Trim());
        else
            param.Add("%");


        if (this.txtItemNo.Text != "")
            param.Add(this.txtItemNo.Text.Trim());
        else
            param.Add("%");


        if (this.txtRefNo.Text != "")
            param.Add(this.txtRefNo.Text.Trim());
        else
            param.Add("%");


        //DataSet dtwarehouse = WSShipment.Chkstaffwarehouseid(Globals.LoggedinUserID().ToString());

        //Session["Userwarehouseid"] = dtwarehouse.Tables[0].Rows[0]["warehouseid"];
        Session["Userwarehouseid"] = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt64(Session["WarehouseID"].ToString())).WarehouseID.ToString();

        param.Add(Session["Userwarehouseid"]);

        param.Add(Globals.LoggedinUserID().ToString());
        return param.ToArray();
    }

    protected void OnMainStatusDDL_Changed(object sender, EventArgs e)
    {
        SetupStatusDDL();
    }

    #region "Functions for setting up dropdownlist"
    protected void SetupProductDDL(System.Web.UI.Page pageSource, string ProdCode, string CountryCode)
    {
        //ProductShipments.ShipmentWS.ShipmentWS WSShipemnt = new ProductShipments.ShipmentWS.ShipmentWS();
        //change by mandy on 2007.02
        //DataSet dtwarehouse = WSShipemnt.Chkstaffwarehouseid(Globals.LoggedinUserID().ToString());
        //Session["Userwarehouseid"] = dtwarehouse.Tables[0].Rows[0]["warehouseid"];
        Session["Userwarehouseid"] = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt64(Session["WarehouseID"].ToString())).WarehouseID.ToString();

        //StaticDataManager sManager = new StaticDataManager();
        //this.ProductDDL.DataSource = sManager.GetAllProducts(Session["Userwarehouseid"].ToString());
        //this.ProductDDL.DataTextField = "ViewProdDesc";
        //this.ProductDDL.DataValueField = "ProdCode";
        this.ProductDDL.DataSource = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
        this.ProductDDL.DataTextField = "ProductName";
        this.ProductDDL.DataValueField = "ProductID";

        this.ProductDDL.DataBind();
        this.ProductDDL.Items.Insert(0, new ListItem("Choose a product", "%"));
    }

    protected void SetupCountryDDL(System.Web.UI.Page pageSource, string ProdCode, string CountryCode)
    {

        StaticDataManager sManager = new StaticDataManager();
        this.CountryDDL.DataSource = sManager.GetAllCountrys();
        this.CountryDDL.DataTextField = "CountryName";
        this.CountryDDL.DataValueField = "CountryCode";


        this.CountryDDL.DataBind();
        this.CountryDDL.Items.Insert(0, new ListItem("Choose a country", "%"));
    }

    protected void SetupStatusDDL()
    {
        string group;
        QueryManager qManager = new QueryManager();
        group = "%";

        this.StatusDDL.Items.Clear();
        this.StatusDDL.DataSource = qManager.GetUserGroupStatus(group);
        this.StatusDDL.DataTextField = "StatusDesc";
        this.StatusDDL.DataValueField = "StatusID";
        this.StatusDDL.DataBind();
        this.StatusDDL.Items.Insert(0, new ListItem("Select a status", "%"));
    }

    protected void SetupShipTypeDDL(System.Web.UI.Page pageSource)
    {
        StaticDataManager sManager = new StaticDataManager();
        this.ShipTypeDDL.DataSource = sManager.GetAllShipTypes();

        this.ShipTypeDDL.DataTextField = "Detail";
        this.ShipTypeDDL.DataValueField = "Type";
        this.ShipTypeDDL.DataBind();
        this.ShipTypeDDL.Items.Insert(0, new ListItem("All ship types", "%"));
    }

    protected void SetUpPaymentModeDDL()
    {
        ListItem MyListItem = new ListItem();
        MyListItem.Text = "ALL";
        MyListItem.Value = "%";
        cboPaymentMode.Items.Insert(0, MyListItem);
        MyListItem = new ListItem();
        MyListItem.Text = "AP";
        MyListItem.Value = "AP";
        cboPaymentMode.Items.Insert(1, MyListItem);
        MyListItem = new ListItem();
        MyListItem.Text = "BD";
        MyListItem.Value = "BD";
        cboPaymentMode.Items.Insert(2, MyListItem);
        MyListItem = new ListItem();
        MyListItem.Text = "CC";
        MyListItem.Value = "CC";
        cboPaymentMode.Items.Insert(3, MyListItem);
        MyListItem = new ListItem();
        MyListItem.Text = "CM";
        MyListItem.Value = "CM";
        cboPaymentMode.Items.Insert(4, MyListItem);
        MyListItem = new ListItem();
        MyListItem.Text = "MP";
        MyListItem.Value = "MP";
        cboPaymentMode.Items.Insert(5, MyListItem);
        MyListItem = new ListItem();
        MyListItem.Text = "PS";
        MyListItem.Value = "PS";
        cboPaymentMode.Items.Insert(6, MyListItem);
        MyListItem = new ListItem();
        MyListItem.Text = "QE";
        MyListItem.Value = "QE";
        cboPaymentMode.Items.Insert(7, MyListItem);

        MyListItem = new ListItem();
        MyListItem.Text = "FM";
        MyListItem.Value = "FM";
        cboPaymentMode.Items.Insert(8, MyListItem);
        MyListItem = new ListItem();
        MyListItem.Text = "CP";
        MyListItem.Value = "CP";
        cboPaymentMode.Items.Insert(9, MyListItem);
    }

    protected void SetUpOnlineDDL()
    {

        ListItem MyListItem = new ListItem();
        MyListItem.Text = "ALL";
        MyListItem.Value = "%";
        cboOnline.Items.Insert(0, MyListItem);
        MyListItem = new ListItem();
        MyListItem.Text = "Offline";
        MyListItem.Value = "Off";
        cboOnline.Items.Insert(1, MyListItem);
        MyListItem = new ListItem();
        MyListItem.Text = "Online";
        MyListItem.Value = "On";
        cboOnline.Items.Insert(2, MyListItem);

    }
    #endregion

    #region "Client Script"
    public string SearchOptionClientScript()
    {
        string cs;
        cs = "<SCRIPT language='JavaScript'>";
        cs += "<!--" + "\r\n";
        cs += "function SearchOptionChanged()" + "\r\n";
        cs += "{" + "\r\n";
        cs += "var rb = document.getElementById('" + this.ClientID + "_WeekRB');" + "\r\n";
        cs += "var c;" + "\r\n";
        cs += "if (rb.checked == true)" + "\r\n";
        cs += "{" + "\r\n";
        cs += "c = document.getElementById('" + this.WeekCalendar1.WeekClientID() + "');" + "\r\n";
        cs += "c.disabled = true;" + "\r\n";
        cs += "c = document.getElementById('" + this.WeekCalendar1.YearClientID() + "');" + "\r\n";
        cs += "c.disabled = true;" + "\r\n";
        cs += "c = document.getElementById('" + this.WeekCalendar2.WeekClientID() + "');" + "\r\n";
        cs += "c.disabled = true;" + "\r\n";
        cs += "c = document.getElementById('" + this.WeekCalendar2.YearClientID() + "');" + "\r\n";
        cs += "c.disabled = true;" + "\r\n";
        cs += "c = document.getElementById('" + this.WeekCalendar3.WeekClientID() + "');" + "\r\n";
        cs += "c.disabled = false;" + "\r\n";
        cs += "c = document.getElementById('" + this.WeekCalendar3.YearClientID() + "');" + "\r\n";
        cs += "c.disabled = false;" + "\r\n";
        cs += "}" + "\r\n";
        cs += "else" + "\r\n";
        cs += "{" + "\r\n";
        cs += "c = document.getElementById('" + this.WeekCalendar1.WeekClientID() + "');" + "\r\n";
        cs += "c.disabled = false;" + "\r\n";
        cs += "c = document.getElementById('" + this.WeekCalendar1.YearClientID() + "');" + "\r\n";
        cs += "c.disabled = false;" + "\r\n";
        cs += "c = document.getElementById('" + this.WeekCalendar2.WeekClientID() + "');" + "\r\n";
        cs += "c.disabled = false;" + "\r\n";
        cs += "c = document.getElementById('" + this.WeekCalendar2.YearClientID() + "');" + "\r\n";
        cs += "c.disabled = false;" + "\r\n";
        cs += "c = document.getElementById('" + this.WeekCalendar3.WeekClientID() + "');" + "\r\n";
        cs += "c.disabled = true;" + "\r\n";
        cs += "c = document.getElementById('" + this.WeekCalendar3.YearClientID() + "');" + "\r\n";
        cs += "c.disabled = true;" + "\r\n";
        cs += "}" + "\r\n";
        cs += "}" + "\r\n";
        cs += "//-->" + "\r\n";
        cs += "</SCRIPT>" + "\r\n";

        return cs;
    }

    public string RangeValidateClientScript()
    {
        string cs;
        cs = "<SCRIPT language='JavaScript'>" + "\r\n";
        cs += "<!--" + "\r\n";
        cs += "function RangeCheck()" + "\r\n";
        cs += "{" + "\r\n";
        cs += " var rb = document.getElementById('" + this.ClientID + "_RangeRB');" + "\r\n";
        cs += " var c;" + "\r\n";
        cs += " if (rb.checked == true)" + "\r\n";
        cs += " {" + "\r\n";
        cs += "     c = document.getElementById('" + this.WeekCalendar1.WeekClientID() + "');" + "\r\n";
        cs += "     var sw;" + "\r\n";
        cs += "     if (c.selectedIndex == 0)" + "\r\n";
        cs += "     {" + "\r\n";
        cs += "         sw = 1;" + "\r\n";
        cs += "     }" + "\r\n";
        cs += "     else" + "\r\n";
        cs += "     {" + "\r\n";
        cs += "         sw = c.options[c.selectedIndex].text" + "\r\n";
        cs += "     }" + "\r\n";
        cs += "     c = document.getElementById('" + this.WeekCalendar1.YearClientID() + "');" + "\r\n";
        cs += "     var sy;" + "\r\n";
        cs += "     if (c.selectedIndex == 0)" + "\r\n";
        cs += "     {" + "\r\n";
        cs += "         sy = -10000;" + "\r\n";
        cs += "     }" + "\r\n";
        cs += "     else" + "\r\n";
        cs += "     {" + "\r\n";
        cs += "         sy = c.options[c.selectedIndex].text" + "\r\n";
        cs += "     }" + "\r\n";
        cs += "     c = document.getElementById('" + this.WeekCalendar2.WeekClientID() + "');" + "\r\n";
        cs += "     var ew;" + "\r\n";
        cs += "     if (c.selectedIndex == 0)" + "\r\n";
        cs += "     {" + "\r\n";
        cs += "         ew = 53;" + "\r\n";
        cs += "     }" + "\r\n";
        cs += "     else" + "\r\n";
        cs += "     {" + "\r\n";
        cs += "         ew = c.options[c.selectedIndex].text" + "\r\n";
        cs += "     }" + "\r\n";
        cs += "     c = document.getElementById('" + this.WeekCalendar2.YearClientID() + "');" + "\r\n";
        cs += "     var ey;" + "\r\n";
        cs += "     if (c.selectedIndex == 0)" + "\r\n";
        cs += "     {" + "\r\n";
        cs += "         ey = 10000;" + "\r\n";
        cs += "     }" + "\r\n";
        cs += "     else" + "\r\n";
        cs += "     {" + "\r\n";
        cs += "         ey = c.options[c.selectedIndex].text" + "\r\n";
        cs += "     }" + "\r\n";
        cs += "     if (sy > ey)" + "\r\n";
        cs += "     {" + "\r\n";
        cs += "         alert('Range is not in correct format');" + "\r\n";
        cs += "         return false;" + "\r\n";
        cs += "     }" + "\r\n";
        cs += "     else if (sy == ey && (sw*1) > (ew*1))" + "\r\n";
        cs += "     {" + "\r\n";
        cs += "         alert('Range is not in correct format');" + "\r\n";
        cs += "         return false;" + "\r\n";
        cs += "     }" + "\r\n";
        cs += " }" + "\r\n";
        cs += " return true;" + "\r\n";
        cs += "}" + "\r\n";
        cs += "//-->" + "\r\n";
        cs += "</SCRIPT>" + "\r\n";

        return cs;
    }
    #endregion

    public void ResetButton()
    {
        this.ShipTypeDDL.SelectedIndex = 0;
        SetupProductDDL(this.Page, "%", "%");
        SetupCountryDDL(this.Page, "%", "%");
        this.StatusDDL.SelectedIndex = 0;
        this.SearchTCOTB.Text = "";
        this.SearchExtTB.Text = "";
        this.SearchShipNoTB.Text = "";
        this.SearchAWBNoTB.Text = "";
        this.WeekCalendar1.SetupWeekCalendar();
        this.WeekCalendar2.SetupWeekCalendar();
        this.WeekCalendar3.SetupWeekCalendar();
        this.cboOnline.SelectedIndex = 0;
        this.cboPaymentMode.SelectedIndex = 0;
        this.chkOS.Checked = false;
    }

    protected void chkOS_CheckedChanged(object sender, EventArgs e)
    {
        if (chkOS.Checked)
        {
            StatusDDL.SelectedIndex = 0;
            StatusDDL.Enabled = false;
        }
        else
            StatusDDL.Enabled = true;
    }
}
