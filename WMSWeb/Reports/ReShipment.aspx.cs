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
    public partial class Admin_Inventory_Reports_ReShipment : AdminBasePage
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
            }

            base.Page_Load(sender, e);
        }

        private bool IsPageVaild()
        {
            bool result = false;

            if (string.IsNullOrEmpty(txtFromDate.Text.Trim()))
                PopupMsg("Data From cannot be null or empty");
            else if (string.IsNullOrEmpty(txtToDate.Text.Trim()))
                PopupMsg("Data From cannot be null or empty");
            else if (Convert.ToDateTime(txtFromDate.Text) > Convert.ToDateTime(txtToDate.Text))
                PopupMsg("Date From must be greater or equal to Date To");
            else
                result = true;

            return result;
        }

        #endregion

        #region Button Events

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (!IsPageVaild())
                return;

            DropDownList ddlTmp = ddlProductSupplimentProductSupplimentIDList;
            var warehouse = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
            if (!warehouse.WarehouseID.HasValue)
                PopupMsg(string.Format("Invaild warehouse {0}, this warehouse don't contain linkage to ISM warehouse. Please Check.", warehouse.DefaultLookUpText));

            if (ddlTmp.SelectedValue != "")
            {
                ListItem lt = ddlTmp.Items.FindByValue("");
                if (lt != null)
                    ddlTmp.Items.Remove(lt);

                GetDataFromWebservice(warehouse.WarehouseID.Value, ddlTmp.SelectedValue, Convert.ToDateTime(txtFromDate.Text), Convert.ToDateTime(txtToDate.Text));
            }

        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            GridViewExportUtil.Export("ReShip Report", gvwStockMovement);
        }

        #endregion

        #region Get data from webservice

        private void GetDataFromWebservice(int warehouseid, string productcode, DateTime from, DateTime to)
        {
            if (productcode == string.Empty)
                return;

            DataSet ds = WMSWebService.wsGetReShipReport(ConfigurationManager.AppSettings["ISMPass"].ToString(), productcode, from, to, warehouseid);
            //DataSet ds = WMSWebservice.wsGetReShipReport(ConfigurationManager.AppSettings["ISMPass"].ToString(), productcode, from, to, warehouseid);

            gvwStockMovement.DataSource = ds.Tables[0];
            gvwStockMovement.DataBind();

            if (gvwStockMovement.Rows.Count > 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "___strickfnc", "hideshow('');", true);
            }
        }

        #endregion

        #region Grid Events

        protected void gvwUser_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwUser_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwUser_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void gvwStockMovement_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
            }
        }

        #endregion
    }
}
