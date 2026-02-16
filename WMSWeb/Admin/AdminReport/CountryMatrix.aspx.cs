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

public partial class Admin_AdminReport_CountryMatrix : AdminBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!Page.IsPostBack)
        {
            this.Table1.Visible = false;
            this.lblCountry.Visible = false;
            this.ddlCountry.Visible = false;
            this.btnExport.Visible = false;

            var somsService = new QI.BLL.SOMS.SOMSWebService();
            somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            somsService.SetPolicy("ClientPolicy");
            somsService.Timeout = 5 * 60 * 1000;

            var userList = QI.BLL.WMS.User.GetUsers();
            var countryList = somsService.GetAllCountrys();
            Session["countryList"] = countryList;

            this.ddlUserID.DataSource = userList.OrderBy(a => a.UserName);
            this.ddlUserID.DataBind();
            this.ddlUserID.Items.Insert(0, new ListItem("--Select a username--", "0"));

            this.ddlUser.DataSource = userList.OrderBy(a => a.FullName);
            this.ddlUser.DataBind();
            this.ddlUser.Items.Insert(0, new ListItem("--Select a fullname--", "0"));

            this.ddlCountry.DataSource = countryList;
            this.ddlCountry.DataBind();
            this.ddlCountry.Items.Insert(0, new ListItem("--Select a country--", "0"));

            //this.lstCountry.DataSource = countryList;
            //this.lstCountry.DataBind();

            //lstCountry.DataSource = countryList;
            //lstCountry.DataBind();
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        try
        {
            this.lblName.Text = this.ddlUser.SelectedItem.Text;
            this.rdbType.Enabled = false;
            
            var somsService = new QI.BLL.SOMS.SOMSWebService();
            somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            somsService.SetPolicy("ClientPolicy");
            somsService.Timeout = 5 * 60 * 1000;

            DataSet resultDS = somsService.GetUserCountryAccess(Convert.ToInt32(this.ddlUserID.SelectedValue), this.ddlCountry.SelectedValue.ToString());
            Session["UserCountryAccess"] = resultDS;

            if (rdbType.SelectedValue == "1")
            {
                if (ddlUserID.SelectedIndex == 0 && ddlUser.SelectedIndex == 0)
                {
                    PopupMsg("Please select a user to search");
                }
                else
                {

                    this.btnExport.Visible = false;
                    this.Table1.Visible = true;
                    this.gvwCountryMatrix.Visible = false;

                    this.lstAccess.DataSource = resultDS;
                    this.lstAccess.DataBind();

                    DataSet countryList = (DataSet)Session["countryList"];
                    this.lstCountry.DataSource = countryList;
                    this.lstCountry.DataBind();


                    foreach (ListItem liAccess in lstAccess.Items)
                    {
                        //this.lstCountry.Items.Remove(liItems);
                        for (int i=0; i<lstCountry.Items.Count; i++) 
                        {
                            if (lstCountry.Items[i].Value.Trim() == liAccess.Value.Trim())
                            {
                                lstCountry.Items.RemoveAt(i);
                            }
                        }
                    }
                }
            }
            else if (rdbType.SelectedValue == "2")
            {
                //if (ddlUserID.SelectedIndex == 0 && ddlUser.SelectedIndex == 0 && ddlCountry.SelectedIndex == 0)
                //{
                //    PopupMsg("Please select a user or country to search");
                //}
                //else
                //{

                    this.Table1.Visible = false;
                    this.btnExport.Visible = true;
                    this.gvwCountryMatrix.Visible = true;
                    this.gvwCountryMatrix.DataSource = resultDS;
                    this.gvwCountryMatrix.DataBind();

                //}
            }
            
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "UserCountryMatrix-Search Failed: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
            PopupMsg("Searching user country access failed");
        }
    }
    protected void gvwCountryMatrix_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }
    protected void gvwCountryMatrix_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.gvwCountryMatrix.PageIndex = e.NewPageIndex;
        this.gvwCountryMatrix.DataSource = Session["UserCountryAccess"];
        this.gvwCountryMatrix.DataBind();
    }
    protected void gvwCountryMatrix_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }
    protected void gvwCountryMatrix_RowCreated(object sender, GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }
    protected void gvwCountryMatrix_Sorting(object sender, GridViewSortEventArgs e)
    {
        string sortingDirection = string.Empty;
        if (dir == SortDirection.Ascending)
        {
            dir = SortDirection.Descending;
            sortingDirection = "Desc";
        }
        else
        {
            dir = SortDirection.Ascending;
            sortingDirection = "Asc";
        }

        DataSet datasource = (DataSet)Session["UserCountryAccess"];

        DataView sortedView = new DataView(datasource.Tables[0]);
        sortedView.Sort = e.SortExpression + " " + sortingDirection;

        this.gvwCountryMatrix.PageIndex = 0;
        this.gvwCountryMatrix.DataSource = sortedView;
        this.gvwCountryMatrix.DataBind();
    }

    public SortDirection dir
    {
        get
        {
            if (ViewState["dirState"] == null)
            {
                ViewState["dirState"] = SortDirection.Ascending;
            }
            return (SortDirection)ViewState["dirState"];
        }
        set
        {
            ViewState["dirState"] = value;
        }
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.rdbType.SelectedIndex = 0;
        this.rdbType.Enabled = true;
        this.ddlUser.SelectedIndex = 0;
        this.ddlUserID.SelectedIndex = 0;
        this.ddlCountry.SelectedIndex = 0;

        this.gvwCountryMatrix.DataSource = null;
        this.gvwCountryMatrix.DataBind();
        this.gvwCountryMatrix.Visible = false;

        this.Table1.Visible = false;
        this.lblCountry.Visible = false;
        this.ddlCountry.Visible = false;
    }
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        try
        {
            if (lstCountry.SelectedIndex == -1)
            {
                PopupMsg("Please select an item in the country list");
            }
            else
            {
                List<ListItem> lstSelectedCountries = new List<ListItem>();

                foreach (ListItem liItems in lstCountry.Items)
                {
                    if (liItems.Selected == true)
                    {
                        lstSelectedCountries.Add(liItems);
                    }
                }

                foreach (ListItem liSelected in lstSelectedCountries)
                {
                    this.lstAccess.Items.Add(liSelected);
                    this.lstCountry.Items.Remove(liSelected);
                }
            }
        }
        catch (Exception ex)
        {
        }
    }
    protected void btnRemove_Click(object sender, EventArgs e)
    {
        if (lstAccess.SelectedIndex == -1)
        {
            PopupMsg("Please select an item in the access list");
        }
        else
        {
            List<ListItem> lstSelectedAccess = new List<ListItem>();

            foreach (ListItem liItems in lstAccess.Items)
            {
                if (liItems.Selected == true)
                {
                    lstSelectedAccess.Add(liItems);
                }
            }

            foreach (ListItem liSelected in lstSelectedAccess)
            {
                this.lstCountry.Items.Add(liSelected);
                this.lstAccess.Items.Remove(liSelected);
            }           
        }
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        try
        {
            //to convert the dataset to xml format
            System.Xml.XmlDocument xmlDoc = new System.Xml.XmlDocument();
            System.Xml.XmlNode xmlNodeRoot = default(System.Xml.XmlNode);

            xmlDoc.AppendChild(xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Root", ""));
            xmlNodeRoot = xmlDoc.FirstChild;

            //foreach (DataRow dr in ShipReturnTable.Tables[0].Rows)
            foreach (ListItem liItems in lstAccess.Items)
            {
                System.Xml.XmlNode xmlNewNode = default(System.Xml.XmlNode);
                xmlNewNode = xmlDoc.CreateNode(System.Xml.XmlNodeType.Element, "Country", "");
                //System.Xml.XmlAttribute xmlAttribute = default(System.Xml.XmlAttribute);
                //xmlAttribute = xmlDoc.CreateAttribute("remark");
                //xmlAttribute.Value = (String)dr["remark"];
                //xmlNewNode.Attributes.Append(xmlAttribute);

                xmlNewNode.InnerText = liItems.Value;
                xmlNodeRoot.AppendChild(xmlNewNode);

            }

            var somsService = new QI.BLL.SOMS.SOMSWebService();
            somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            somsService.SetPolicy("ClientPolicy");
            somsService.Timeout = 5 * 60 * 1000;

            string result = somsService.UpdateUserCountryAccess(xmlNodeRoot, Convert.ToInt32(this.ddlUserID.SelectedValue), Convert.ToInt32(Globals.LoggedinUserID().Value));

            if (result == "OK")
            {
                PopupMsg("User country access updated successful");
            }
            else
            {
                PopupMsg("User country access updated failed");
            }
        }
        catch(Exception ex)
        {
            WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "UserCountryMatrix-Update Failed: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
            PopupMsg("Update user country failed");
        }
    }
    protected void btnExport_Click(object sender, EventArgs e)
    {
        DataSet ds = (DataSet)Session["UserCountryAccess"];

        ds.Tables[0].Columns.Remove("UserID");
        ds.Tables[0].Columns.Remove("CountryID");

        GridViewExportUtil.Export("UserCountryAccess", ds);
    }
    protected void rdbType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (this.rdbType.SelectedValue == "1")
        {
            this.lblCountry.Visible = false;
            this.ddlCountry.Visible = false;
        }
        else if (this.rdbType.SelectedValue == "2")
        {
            this.lblCountry.Visible = true;
            this.ddlCountry.Visible = true;
        }
    }
}
