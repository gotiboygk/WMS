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
using Microsoft.Web.Services3.Security.Tokens;

public partial class UserControls_SearchControlVerify : System.Web.UI.UserControl
{
    #region Utility

    private QI.BLL.SOMS.SOMSWebService _qServer;
    private QI.BLL.SOMS.SOMSWebService SOMSWebService
    {
        get
        {
            if (_qServer == null)
            {
                _qServer = new QI.BLL.SOMS.SOMSWebService();
                _qServer.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
                _qServer.SetPolicy("ClientPolicy");
                _qServer.Timeout = 5 * 60 * 1000;
            }
            return _qServer;
        }
    }

    #endregion

    public event EventHandler ResetButtonClick;
    public event EventHandler SearchButtonClick;
    private void Page_PreRender(object sender, EventArgs e)
    {
        // this.SearchBtn.Attributes.Add("onClick", "return RangeCheck();");
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ResetBtn.Click += ResetButtonClick;
        SearchBtn.Click += SearchButtonClick;
        if (!Page.IsPostBack)
            Setup(this.Page);
    }

    public void Setup(Page pageSource)
    {
        SetupMainStatusDDL();
        SetupStatusDDL();
        SetupShipTypeDDL(pageSource);
        SetupProductDDL(pageSource, "%", "%");
        SetupCountryDDL(pageSource, "%", "%");
        SetUpPaymentModeDDL();
        SetUpOnlineDDL();

        chkdaterange.Attributes.Add("onclick", "InverseControl();");
        int indexOfDot = pageSource.Request.Url.AbsolutePath.LastIndexOf(".");
        int indexOfSlash = pageSource.Request.Url.AbsolutePath.LastIndexOf("/");
        string resource = pageSource.Request.Url.AbsolutePath.Substring(indexOfSlash + 1, indexOfDot - indexOfSlash - 1);

        if (string.Compare(resource, "ProcessShipments", true) == 0 || string.Compare(resource, "ShipmentHandle", true) == 0 || string.Compare(resource, "ProcessShipmentsOS", true) == 0)
        {
            this.MainStatusDDL.Enabled = false;
            this.StatusDDL.Enabled = false;
            this.chkpwv.Enabled = false;
        }
        else
        {
            this.MainStatusDDL.Enabled = true;
            this.StatusDDL.Enabled = true;
            if (string.Compare(resource, "VerificationForm", true) == 0)
                this.chkpwv.Enabled = true;


            if (string.Compare(resource, "ShipmentView", true) == 0)
                this.chkpwv.Enabled = false;


        }

        int i;
        for (i = 1; i <= 31; i++)
        {
            this.listdayfr.Items.Add(i.ToString());
            this.listdayto.Items.Add(i.ToString());
        }

        for (i = 1999; i <= DateTime.Now.Year; i++)
        {
            this.listyrfr.Items.Add(i.ToString());
            this.listyrto.Items.Add(i.ToString());
        }


        this.listmonto.Items.Add("January");
        this.listmonto.Items.Add("February");
        this.listmonto.Items.Add("March");
        this.listmonto.Items.Add("April");
        this.listmonto.Items.Add("May");
        this.listmonto.Items.Add("June");
        this.listmonto.Items.Add("July");
        this.listmonto.Items.Add("August");
        this.listmonto.Items.Add("September");
        this.listmonto.Items.Add("October");
        this.listmonto.Items.Add("November");
        this.listmonto.Items.Add("December");



        this.listmonfr.Items.Add("January");
        this.listmonfr.Items.Add("February");
        this.listmonfr.Items.Add("March");
        this.listmonfr.Items.Add("April");
        this.listmonfr.Items.Add("May");
        this.listmonfr.Items.Add("June");
        this.listmonfr.Items.Add("July");
        this.listmonfr.Items.Add("August");
        this.listmonfr.Items.Add("September");
        this.listmonfr.Items.Add("October");
        this.listmonfr.Items.Add("November");
        this.listmonfr.Items.Add("December");


        this.listdayfr.SelectedIndex = DateTime.Now.Day - 1;
        this.listmonfr.SelectedIndex = DateTime.Now.Month - 1;
        this.listyrfr.SelectedIndex = DateTime.Now.Year - 1999;
        this.listdayto.SelectedIndex = DateTime.Now.Day - 1;
        this.listmonto.SelectedIndex = DateTime.Now.Month - 1;
        this.listyrto.SelectedIndex = DateTime.Now.Year - 1999;

        this.listdayfr.Enabled = false;
        this.listmonfr.Enabled = false;
        this.listyrfr.Enabled = false;
        this.listdayto.Enabled = false;
        this.listmonto.Enabled = false;
        this.listyrto.Enabled = false;

    }

    public object[] GetAllParameters()
    {
        ArrayList param = new ArrayList();
        DateTime DateFrom, DateTo;
        Boolean check = false;

        param.Add(this.ShipTypeDDL.SelectedValue);

        if (this.MainStatusDDL.SelectedIndex != 0)
            param.Add(this.MainStatusDDL.SelectedItem.Text);
        else
            param.Add("%");


        param.Add(this.StatusDDL.SelectedValue);

        param.Add(this.ProductDDL.SelectedValue);
        param.Add(this.CountryDDL.SelectedValue);

        if (this.SearchShipNoTB.Text == "")
            param.Add("%");
        else
            param.Add(this.SearchShipNoTB.Text);

        param.Add(this.WeekCalendar3.Week());
        param.Add(this.WeekCalendar3.Year());

        if (this.SearchTCOTB.Text != "")
            param.Add(this.SearchTCOTB.Text);
        else
            param.Add("%");


        param.Add(this.cboPaymentMode.SelectedValue);
        param.Add(this.cboOnline.SelectedValue);



        if (this.txtOrderNo.Text != "")
            param.Add(this.txtOrderNo.Text.Trim());
        else
            param.Add("%");

        if (this.chkpwv.Checked == true)
            param.Add(1);
        else
            param.Add("%");



        if (this.chkdaterange.Checked == true)
        {
            check = true;
            param.Add(check);
        }
        else
            param.Add(check);


        if (this.chkdaterange.Checked == true)
        {
            DateFrom = DateTime.ParseExact(this.listyrfr.SelectedItem.Text + "/" + (this.listmonfr.SelectedIndex + 1).ToString() + "/" + this.listdayfr.SelectedItem.Text, "yyyy/M/d", new System.Globalization.CultureInfo("en-US"));
            param.Add(DateFrom);
            DateTo = DateTime.ParseExact(this.listyrto.SelectedItem.Text + "/" + (this.listmonto.SelectedIndex + 1).ToString() + "/" + this.listdayto.SelectedItem.Text, "yyyy/M/d", new System.Globalization.CultureInfo("en-US"));
            param.Add(DateTo);
        }


        return param.ToArray();
    }

    protected void OnMainStatusDDL_Changed(object sender, EventArgs e)
    {
        SetupStatusDDL();
    }


    protected void SetupProductDDL(Page pageSource, string ProdCode, string CountryCode)
    {

        int indexOfDot = pageSource.Request.Url.AbsolutePath.LastIndexOf(".");
        int indexOfSlash = pageSource.Request.Url.AbsolutePath.LastIndexOf("/");
        string resource = pageSource.Request.Url.AbsolutePath.Substring(indexOfSlash + 1, indexOfDot - indexOfSlash - 1);


        QI.BLL.WMS.WarehouseSuppliment dtwarehouse = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt64(Session["WarehouseID"].ToString()));
        Session["Userwarehouseid"] = dtwarehouse.WarehouseID;


        if (string.Compare(resource, "ProcessShipmentsOS", true) == 0)
        {
            this.ProductDDL.DataSource = SOMSWebService.GetOSSearch(0, ProdCode, CountryCode);
            this.ProductDDL.DataTextField = "OSDesc";
            this.ProductDDL.DataValueField = "OSCode";
        }
        else
        {
            //this.ProductDDL.DataSource = SOMSWebService.GetAllProducts(Session["Userwarehouseid"].ToString());
            this.ProductDDL.DataSource = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
            this.ProductDDL.DataTextField = "ProductName";
            this.ProductDDL.DataValueField = "ProductID";
        }

        this.ProductDDL.DataBind();
        this.ProductDDL.Items.Insert(0, new ListItem("Choose a product", "%"));
    }

    protected void SetupCountryDDL(Page pageSource, string ProdCode, string CountryCode)
    {

        int indexOfDot = pageSource.Request.Url.AbsolutePath.LastIndexOf(".");
        int indexOfSlash = pageSource.Request.Url.AbsolutePath.LastIndexOf("/");
        string resource = pageSource.Request.Url.AbsolutePath.Substring(indexOfSlash + 1, indexOfDot - indexOfSlash - 1);

        if (string.Compare(resource, "ProcessShipmentsOS", true) == 0)
        {
            this.CountryDDL.DataSource = SOMSWebService.GetOSSearch(1, ProdCode, CountryCode);
            this.CountryDDL.DataTextField = "OSDesc";
            this.CountryDDL.DataValueField = "OSCode";
        }
        else
        {
            this.CountryDDL.DataSource = SOMSWebService.GetAllCountrys();
            this.CountryDDL.DataTextField = "CountryName";
            this.CountryDDL.DataValueField = "CountryCode";
        }

        this.CountryDDL.DataBind();
        this.CountryDDL.Items.Insert(0, new ListItem("Choose a country", "%"));
    }

    protected void SetupMainStatusDDL()
    {
        this.MainStatusDDL.DataSource = SOMSWebService.GetUserStatusGroup(Session["UserID"].ToString());
        this.MainStatusDDL.DataTextField = "Group";
        this.MainStatusDDL.DataBind();
        this.MainStatusDDL.Items.Insert(0, "Select a status group");
    }

    protected void SetupStatusDDL()
    {
        string group;

        if (this.MainStatusDDL.SelectedIndex != 0)
            group = this.MainStatusDDL.SelectedItem.Text;
        else
            group = "%";

        this.StatusDDL.Items.Clear();
        this.StatusDDL.DataSource = SOMSWebService.GetUserGroupStatus(group);
        this.StatusDDL.DataTextField = "StatusDesc";
        this.StatusDDL.DataValueField = "StatusID";
        this.StatusDDL.DataBind();
        this.StatusDDL.Items.Insert(0, new ListItem("Select a status", "%"));
    }

    protected void SetupShipTypeDDL(Page pageSource)
    {

        int indexOfDot = pageSource.Request.Url.AbsolutePath.LastIndexOf(".");
        int indexOfSlash = pageSource.Request.Url.AbsolutePath.LastIndexOf("/");
        string resource = pageSource.Request.Url.AbsolutePath.Substring(indexOfSlash + 1, indexOfDot - indexOfSlash - 1);

        if (string.Compare(resource, "VerificationForm", true) == 0)
            this.ShipTypeDDL.DataSource = SOMSWebService.GetUserShipType(Session["UserID"].ToString());
        else
            this.ShipTypeDDL.DataSource = SOMSWebService.GetAllShipTypes();


        this.ShipTypeDDL.DataTextField = "Detail";
        this.ShipTypeDDL.DataValueField = "Type";
        this.ShipTypeDDL.DataBind();
        this.ShipTypeDDL.Items.Insert(0, new ListItem("All ship types", "%"));
    }

    protected void SetUpPaymentModeDDL()
    {
        cboPaymentMode.Items.Insert(0, new ListItem("ALL", "%"));
        cboPaymentMode.Items.Insert(1, new ListItem("AP", "AP"));
        cboPaymentMode.Items.Insert(2, new ListItem("BD", "BD"));
        cboPaymentMode.Items.Insert(3, new ListItem("CC", "CC"));
        cboPaymentMode.Items.Insert(4, new ListItem("CM", "CM"));
        cboPaymentMode.Items.Insert(5, new ListItem("MP", "MP"));
        cboPaymentMode.Items.Insert(6, new ListItem("PS", "PS"));
        cboPaymentMode.Items.Insert(7, new ListItem("QE", "QE"));
        cboPaymentMode.Items.Insert(8, new ListItem("FM", "FM"));
        cboPaymentMode.Items.Insert(9, new ListItem("CP", "CP"));


    }

    protected void SetUpOnlineDDL()
    {

        cboOnline.Items.Insert(0, new ListItem("ALL", "%"));
        cboOnline.Items.Insert(1, new ListItem("Offline", "Off"));
        cboOnline.Items.Insert(2, new ListItem("Online", "On"));

    }


    #region "Client Script"
    public string SearchOptionClientScript
    {
        get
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
            cs += "c = document.getElementById('" + this.WeekCalendar3.WeekClientID() + "');" + "\r\n";
            cs += "c.disabled = false;" + "\r\n";
            cs += "c = document.getElementById('" + this.WeekCalendar3.YearClientID() + "');" + "\r\n";
            cs += "c.disabled = false;" + "\r\n";
            cs += "}" + "\r\n";
            cs += "else" + "\r\n";
            cs += "{" + "\r\n";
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
    }

    public string RangeValidateClientScript
    {
        get
        {
            string cs;
            cs = "<SCRIPT language='JavaScript'>" + "\r\n";
            cs += "<!--" + "\r\n";
            cs += "function RangeCheck()" + "\r\n";
            cs += "{" + "\r\n";
            cs += " var rb = document.getElementById('" + this.ClientID + "_chkdaterange');" + "\r\n";
            cs += " var c;" + "\r\n";
            cs += " if (rb.checked == true)" + "\r\n";
            cs += " {" + "\r\n";
            cs += "     if (c.selectedIndex == 0)" + "\r\n";
            cs += "     {" + "\r\n";
            cs += "         sw = 1;" + "\r\n";
            cs += "     }" + "\r\n";
            cs += "     else" + "\r\n";
            cs += "     {" + "\r\n";
            cs += "         sw = c.options[c.selectedIndex].text" + "\r\n";
            cs += "     }" + "\r\n";
            cs += "     if (c.selectedIndex == 0)" + "\r\n";
            cs += "     {" + "\r\n";
            cs += "         sy = -10000;" + "\r\n";
            cs += "     }" + "\r\n";
            cs += "     else" + "\r\n";
            cs += "     {" + "\r\n";
            cs += "         sy = c.options[c.selectedIndex].text" + "\r\n";
            cs += "     }" + "\r\n";
            cs += "     if (c.selectedIndex == 0)" + "\r\n";
            cs += "     {" + "\r\n";
            cs += "         ew = 53;" + "\r\n";
            cs += "     }" + "\r\n";
            cs += "     else" + "\r\n";
            cs += "     {" + "\r\n";
            cs += "         ew = c.options[c.selectedIndex].text" + "\r\n";
            cs += "     }" + "\r\n";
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
    }
    #endregion


    public void ResetButton()
    {
        this.ShipTypeDDL.SelectedIndex = 0;
        SetupProductDDL(this.Page, "%", "%");
        SetupCountryDDL(this.Page, "%", "%");
        this.StatusDDL.SelectedIndex = 0;
        this.SearchTCOTB.Text = "";
        this.SearchShipNoTB.Text = "";
        this.WeekCalendar3.SetupWeekCalendar();
        this.cboOnline.SelectedIndex = 0;
        this.cboPaymentMode.SelectedIndex = 0;
        this.chkpwv.Checked = false;
        this.chkdaterange.Checked = false;
        this.listdayfr.SelectedIndex = DateTime.Now.Day - 1;
        this.listmonfr.SelectedIndex = DateTime.Now.Month - 1;
        this.listyrfr.SelectedIndex = DateTime.Now.Year - 1999;
        this.listdayto.SelectedIndex = DateTime.Now.Day - 1;
        this.listmonto.SelectedIndex = DateTime.Now.Month - 1;
        this.listyrto.SelectedIndex = DateTime.Now.Year - 1999;
        this.listdayfr.Enabled = false;
        this.listmonfr.Enabled = false;
        this.listyrfr.Enabled = false;
        this.listdayto.Enabled = false;
        this.listmonto.Enabled = false;
        this.listyrto.Enabled = false;
        this.txtOrderNo.Text = "";
    }

    protected void CountryDDL_SelectedIndexChanged(object sender, EventArgs e)
    {
        string ProdCode;
        ProdCode = this.ProductDDL.SelectedValue;
        this.ProductDDL.Items.Clear();
        SetupProductDDL(this.Page, ProdCode, this.CountryDDL.SelectedValue);

        int i;
        for (i = 0; i <= ProductDDL.Items.Count - 1; i++)
        {
            if (ProductDDL.Items[i].Value == ProdCode)
            {
                this.ProductDDL.SelectedValue = ProdCode;
                break;
            }
        }
    }

    protected void ProductDDL_SelectedIndexChanged(object sender, EventArgs e)
    {
        string CountryCode;
        CountryCode = this.CountryDDL.SelectedValue;
        this.CountryDDL.Items.Clear();
        SetupCountryDDL(this.Page, this.ProductDDL.SelectedValue, CountryCode);

        int i;
        for (i = 0; i <= CountryDDL.Items.Count - 1; i++)
        {
            if (CountryDDL.Items[i].Value == CountryCode)
            {
                this.CountryDDL.SelectedValue = CountryCode;
                break;
            }
        }

    }

    //protected void chkdaterange_CheckedChanged(object sender, EventArgs e)
    //{
    //    if (chkdaterange.Checked == true)
    //    {
    //        this.listdayfr.Enabled = true;
    //        this.listmonfr.Enabled = true;
    //        this.listyrfr.Enabled = true;
    //        this.listdayto.Enabled = true;
    //        this.listmonto.Enabled = true;
    //        this.listyrto.Enabled = true;
    //    }
    //    else
    //    {
    //        this.listdayfr.Enabled = false;
    //        this.listmonfr.Enabled = false;
    //        this.listyrfr.Enabled = false;
    //        this.listdayto.Enabled = false;
    //        this.listmonto.Enabled = false;
    //        this.listyrto.Enabled = false;
    //    }
    //}
}
