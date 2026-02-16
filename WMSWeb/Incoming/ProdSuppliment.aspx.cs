//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     
//
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_Prod_Suppliment : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session["Admin_Prod_Suppliment_Products"] = null;
                
            }
            base.Page_Load(sender, e);
        }

        protected void gvwProduct_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvwProduct.PageIndex = e.NewPageIndex;
            gvwProduct.DataSource = Session["Admin_Prod_Suppliment_Products"];
            gvwProduct.DataBind();
        }

        private DataTable createdatatable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add(new DataColumn("ProductSupplimentID", typeof(decimal)));
            dt.Columns.Add(new DataColumn("ProductID", typeof(string)));
            dt.Columns.Add(new DataColumn("DefaultLookUpText", typeof(string)));
            dt.Columns.Add(new DataColumn("isDefault", typeof(int)));
            return dt;
        }
        protected void gvwProduct_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            if (gvwProduct.SelectedIndex >= 0)
            {
                //hdnProdID.Value = DataBinder.Eval(gvwProduct.SelectedRow.DataItem, "ProductSupplimentID").ToString();
                hdnProdID.Value = gvwProduct.SelectedValue.ToString();
                //txtProdCode.Text = DataBinder.Eval(e.Row.DataItem, "ProductID").ToString();
                //txtProdName.Text = DataBinder.Eval(e.Row.DataItem, "DefaultLookUpText").ToString();
                ProductSuppliment product = ProductSuppliment.GetProductSupplimentByID(long.Parse(gvwProduct.SelectedValue.ToString()));
                txtProdCode.Text = product.ProductID.ToString();
                txtProdName.Text = product.DefaultLookUpText.ToString();
                if (Session["dt"] == null)
                {
                    DataTable dt = createdatatable();
                    DataRow dr = dt.NewRow();
                    dr["ProductSupplimentID"] = decimal.Parse(gvwProduct.SelectedValue.ToString());
                    dr["ProductID"]= product.ProductID.ToString();
                    dr["DefaultLookUpText"] = product.DefaultLookUpText.ToString();
                    dr["isDefault"] = 1;
                    dt.Rows.Add(dr);
                    DataSet ds = new DataSet();
                    ds.Tables.Add(dt);
                    Session["dt"] = ds;
                }
                else
                {
                    DataSet ds = ((DataSet)Session["dt"]);
                    DataTable dt = ds.Tables[0];
                    if (CheckDuplicate(dt, decimal.Parse(gvwProduct.SelectedValue.ToString())) == false)
                    {
                        for (int i = 0; i <= dt.Rows.Count - 1; i++)
                        {
                           dt.Rows[i]["isDefault"]=0;

                        }
                        DataRow dr = dt.NewRow();
                        dr["ProductSupplimentID"] = decimal.Parse(gvwProduct.SelectedValue.ToString());
                        dr["ProductID"] = product.ProductID.ToString();
                        dr["DefaultLookUpText"] = product.DefaultLookUpText.ToString();
                        dr["isDefault"] = 1;
                        dt.Rows.Add(dr);
                        DataSet ds1 = new DataSet();
                        ds1.Tables.Add(dt.Copy());
                        Session["dt"] = ds1;
                    }

                }

                if (Request.QueryString["ReturnUrl"] != null && Request.QueryString["ReturnUrl"] != "")
                {
                    Response.Redirect(Request.QueryString["ReturnUrl"] + "?RefreshProd=true&chld_id=" + Request.QueryString["chld_id"].ToString(), true);
                }
                else
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "call_parent_refresh", "CallChildAction('" + Request.QueryString["chld_id"].ToString() + "');", true);
                }
                //Response.Redirect(Session["url"].ToString());
            }
        }
        private Boolean CheckDuplicate(DataTable dt, decimal prodid)
        {
            for (int i = 0; i <= dt.Rows.Count - 1; i++)
            {
                DataRow dr=dt.Rows[i];
                if (dr["ProductSupplimentID"].ToString() == prodid.ToString())
                    return true;
            }
            return false;
        }
        protected void btnsearch_click(object sender, EventArgs e)
        {
            string productID, productDesc;

            if (this.txtProdCode.Text.Trim() == "")
                productID = "%";
            else
                productID = this.txtProdCode.Text.Trim() + "%";

            if (this.txtProdName.Text.Trim() == "")
                productDesc = "%";
            else
                productDesc = this.txtProdName.Text.Trim() + "%";

            ProductSuppliment.ListProductSuppliment products = ProductSuppliment.GetProductSupplimentsByFilter(productID, productDesc);
            Session["Admin_Prod_Suppliment_Products"] = products;
            gvwProduct.DataSource = products;
            gvwProduct.DataBind();
        }

        protected void gvwProduct_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwProduct_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwProduct_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }
        protected void gvwProduct_RowDataBound(object sender, GridViewRowEventArgs e)
        {
        }
    }
}