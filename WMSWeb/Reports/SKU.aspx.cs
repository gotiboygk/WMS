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
using QI.WS;

namespace QI.UI.Admin
{
    public partial class Admin_SKU_Report : AdminBasePage
    {
        #region Private Memebers

        //private WMSWebService _wmsservice;
        //public WMSWebService WMSWebservice
        //{
        //    get
        //    {
        //        if (_wmsservice == null)
        //        {
        //            _wmsservice = new WMSWebService();
        //        }

        //        return _wmsservice;
        //    }
        //}

        #endregion

        #region Page Events

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //Product Binding
                var dataset = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();

                foreach (var item in dataset.Tables[0].AsEnumerable().Where(t => string.IsNullOrEmpty(t.Field<string>("DefaultLookUpText"))))
                {
                    item["DefaultLookUpText"] = "Not Available";
                }

                //Product Binding
                var products = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("ProductID") select product;
                var productname = from product in dataset.Tables[0].AsEnumerable() orderby product.Field<string>("DefaultLookUpText") select product;

                ddlProductSupplimentProductSupplimentIDList.DataSource = productname.AsDataView();
                ddlProductSupplimentProductSupplimentIDList.DataBind();

                ddlProductCode.DataSource = products.AsDataView();
                ddlProductCode.DataBind();

                //ddlProductSupplimentProductSupplimentIDList.Items.Insert(1, new ListItem("ALL", "ALL"));
                //ddlProductCode.Items.Insert(1, new ListItem("ALL", "ALL"));

            }

            base.Page_Load(sender, e);
        }

        #endregion

        #region Button Events

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DropDownList ddlTmp = ddlProductSupplimentProductSupplimentIDList;

            // Old Code for Reship Report (Copy from Reship Report)
            //var warehouse = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
            //if (!warehouse.WarehouseID.HasValue)
            //    PopupMsg(string.Format("Invaild warehouse {0}, this warehouse don't contain linkage to ISM warehouse. Please Check.", warehouse.DefaultLookUpText));

            if (ddlTmp.SelectedValue != "")
            {
                ListItem lt = ddlTmp.Items.FindByValue("");
                if (lt != null)
                    ddlTmp.Items.Remove(lt);

                GetDataFromWebservice((ddlTmp.SelectedValue!="ALL" ? ddlTmp.SelectedValue : ""));
                //GetDataFromWebservice(warehouse.WarehouseID.Value, ddlTmp.SelectedValue, Convert.ToDateTime(txtFromDate.Text), Convert.ToDateTime(txtToDate.Text));
            }

        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            GridViewExportUtil.Export("SKU", gvwSKU);
        }

        #endregion

        #region Get data from webservice

        private void GetDataFromWebservice(string productcode)
        {
            //if (productcode == string.Empty)
            //    return;

            //DataSet ds = WMSWebservice.wsGetReShipReport(ConfigurationManager.AppSettings["ISMPass"].ToString(), productcode, from, to, warehouseid);
            var qndb = WMSQNDBServiceProxy;

            DataSet ds =  qndb.GetSKUReport(productcode, this.CurrentWarehouseID);

            gvwSKU.DataSource = ds.Tables[0];
            gvwSKU.DataBind();

            if (gvwSKU.Rows.Count > 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "___strickfnc", "hideshow('');", true);
            }
     
        }

        #endregion

        #region Grid Events

        protected void gvwSKU_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwSKU_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwSKU_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void gvwSKU_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
            }
        }

        #endregion

        protected static QI.BLL.Inventory.WMSQNDBService WMSQNDBServiceProxy
        {
            get
            {
                QI.BLL.Inventory.WMSQNDBService proxy = null;

                if (HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    if (HttpContext.Current.Cache["WMSQNDBProxy" + HttpContext.Current.User.Identity.Name] != null)
                    {
                        proxy = (QI.BLL.Inventory.WMSQNDBService)HttpContext.Current.Cache["WMSQNDBProxy" + HttpContext.Current.User.Identity.Name];
                    }
                    else
                        HttpContext.Current.Response.Redirect("Login.aspx");
                }
                else
                    HttpContext.Current.Response.Redirect("Login.aspx");

                return proxy;
            }
        }
    }
}
