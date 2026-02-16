//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     2011.08.31    Steven              Add paging for the gridview.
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
using System.IO;
using QI.BLL.WMS;
using QI.WS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_ProductSuppliment_Current_stock : AdminBasePage
    {
        //WMSWebService ws = new WMSWebService();
        WarehouseSuppliment warehouse = null;
        bool isISM = false ;
        bool onlyInventory = false;

        int pageIndex; //Indicate current the page index
        int groupCountPerPage; //The count of groups that contains in each page
        int totalPages; //The count of total pages
        int totalGroups; //The count of total groups

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["pageIndex4FinishedStats"] != null)
                pageIndex = Convert.ToInt32(Session["pageIndex4FinishedStats"]);
            else
                pageIndex = 1;
            groupCountPerPage = Convert.ToInt32(ConfigurationManager.AppSettings["FinishProductStatsSize"].ToString());
            totalGroups = WMSServiceProxy.GetProductSuppliments4CurrentStockByPagingCount();
            totalPages = totalGroups / groupCountPerPage + 1;

            if (!Page.IsPostBack)
            {
                if (Request.QueryString["pageIndex"] != null)
                {
                    //Some validation about the query string.
                    if (Request.QueryString["pageIndex"].ToString() == "prevPages")
                    {
                        pageIndex -= 5;
                    }
                    else if (Request.QueryString["pageIndex"].ToString() == "nextPages")
                    {
                        pageIndex += 5;
                    }
                    else if (int.TryParse(Request.QueryString["pageIndex"].ToString(), out pageIndex))
                    {
                        //pageIndex = Convert.ToInt32(Request.QueryString["pageIndex"]);
                    }
                    else
                    {
                        PopupMsg("Invalid page index.");
                        return;
                    }

                    if (pageIndex > totalPages || pageIndex < 1)
                    {
                        PopupMsg("Invalid page index.");
                        return;
                    }
                    getDataFromWebService();
                }
            }
        }

        #region DataBound
        protected void gvwProductSuppliment_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwProductSuppliment_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwProductSuppliment_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        int k = 0, pcount =0, allcount=0;
        long pid = 0;

        protected void gvwProductSuppliment_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Attributes.Add("class", "header");
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                allcount += 1;  //allcount as the count of all records
                k += 1;      //k as the no of record in group
                FinishedProductStatsModel product = e.Row.DataItem as FinishedProductStatsModel;
                
                if (product.Price2.Value != pid)    //Group header
                {
                    pcount += 1;    //pcount as the count of group
                    k = 0;      //k as the no of record in group
                    pid = Convert.ToInt64(product.Price2.Value);

                    ((Literal)e.Row.FindControl("lblSNo")).Text = pcount.ToString();
                    e.Row.Attributes.Add("style", "font-weight:bold;");
                }
                else
                {
                    ((Literal)e.Row.FindControl("lblSNo")).Text = pcount.ToString() + "." + k.ToString();      
                }

                e.Row.Attributes.Add("class", allcount % 2 == 0 ? "normal" : "alternate");                 
                ((Label)e.Row.FindControl("lblStock")).Text = product.NonReservedQty.ToString();
                ((Label)e.Row.FindControl("lblReservedStockUnload")).Text = product.UnloadedQty.ToString();
                ((Label)e.Row.FindControl("lblReservedStockQC")).Text = product.QCZoneQty.ToString();
                ((Label)e.Row.FindControl("lblReservedStockOG")).Text =  string.Format("{0:f0}" ,product.OutgoingQty); //+ product.Price3.Value
                ((Label)e.Row.FindControl("lblReservedStockST")).Text = product.Price5.Value.ToString("f0");
                ((Label)e.Row.FindControl("lblReservedStockINTR")).Text = product.Price4.Value.ToString("f0");
                ((Label)e.Row.FindControl("lblCustPick")).Text = product.Price3.Value.ToString("f0");
                ((Label)e.Row.FindControl("lblTotalStock")).Text = String.Format("{0}", product.UnloadedQty + product.QCZoneQty + product.OutgoingQty + product.NonReservedQty + product.Price4.Value + product.Price5.Value);         
            }
        }        
        #endregion

        #region Search function

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            pageIndex = 1;
            var totalRecords = WMSServiceProxy.GetProductSuppliments4CurrentStockByPagingCount();
            totalPages = totalRecords / groupCountPerPage + 1;
            getDataFromWebService();
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        // Call the webservice functions and get data have been paged.
        private void getDataFromWebService()
        {
            // 0 -> productSupplement                       
            // 1 -> lotno
            // 2 -> batchno

            isISM = false;
            onlyInventory = true;
            groupCountPerPage = Convert.ToInt32(ConfigurationManager.AppSettings["FinishProductStatsSize"].ToString());
            
            gvwProductSuppliment.DataSource = WMSServiceProxy.GetProductSuppliments4CurrentStockByPaging(
                this.CurrentWarehouseID, "Finished2ComponentReport", 0, 100, pageIndex, groupCountPerPage);
            //pcount should be the total count of the records.
            pcount = (pageIndex - 1) * groupCountPerPage;
            gvwProductSuppliment.DataBind();
   
            lblNav.Text = showPageNav();
            Session["pageIndex4FinishedStats"] = pageIndex;
            txtPageIndex.Visible = true;
            btnGoto.Visible = true;
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            //Set groupCountPerPage to totalGroups to get all the records
            var data = WMSServiceProxy.GetProductSuppliments4CurrentStockByPaging(this.CurrentWarehouseID, "Finished2ComponentReport", 0, 100, 1, totalGroups);
            gvwProductSuppliment.DataSource = data;
            gvwProductSuppliment.DataBind();

            if (gvwProductSuppliment.Rows.Count > 0)
            {
                GridViewExportUtil.Export("Inventory", gvwProductSuppliment);
            }
        }

        #endregion

        #region Utility
        //Set the start index and end index to construct page navigation.
        public string showPageNav()
        {
            string strPageNav = "";
            int startIndex = 0, endIndex = 0;

            //If not at the first 4 page
            if (pageIndex >= 5)
            {
                startIndex = pageIndex - 4;
            }
            else
            {
                startIndex = 1;
            }

            //If not at the last 4 page
            if (pageIndex <= totalPages - 4)
            {
                endIndex = pageIndex + 4;
            }
            else
            {
                endIndex = totalPages;
            }
            strPageNav = constructPageNav(startIndex, endIndex);
            
            return strPageNav.ToString();
        }

        //Construct the links in the page navigation.
        public string constructPageNav(int startIndex, int endIndex)
        {
            System.Text.StringBuilder strPageNav = new System.Text.StringBuilder();

            //If not at the first 4 page
            if (startIndex != 1)
                strPageNav.Append("<a href='FinishedProductStatsN.aspx?pageIndex=prevPages'>...</a>   ");

            for (int i = startIndex; i <= endIndex; i++)
            {
                if (i == pageIndex)
                    strPageNav.Append("<span style='color: Black;'>" + i + "</span>   ");
                else
                    strPageNav.Append("<a href='FinishedProductStatsN.aspx?pageIndex=" + i + "'>" + i + "</a>   ");
            }

            //If not at the last 4 page
            if (endIndex != totalPages)
                strPageNav.Append("<a href='FinishedProductStatsN.aspx?pageIndex=nextPages'>...</a>");

            strPageNav.Append("     Total pages: " + totalPages);

            return strPageNav.ToString();
        }

        protected static WMSService WMSServiceProxy
        {
            get
            {
                WMSService proxy = null;

                if (HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    if (HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name] != null)
                    {
                        proxy = (WMSService)HttpContext.Current.Cache["WMSProxy" + HttpContext.Current.User.Identity.Name];
                    }
                    else
                        HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");
                }
                else
                    HttpContext.Current.Response.Redirect("../" + HttpContext.Current.Request.ApplicationPath + "/Login.aspx");

                return proxy;
            }
        }
        #endregion

        protected void btnGoto_Click(object sender, EventArgs e)
        {
            if (Int32.TryParse(txtPageIndex.Text.ToString(), out pageIndex))
            {
            }
            else
            {
                PopupMsg("Invalid page index.");
                return;
            }

            var totalRecords = WMSServiceProxy.GetProductSuppliments4CurrentStockByPagingCount();

            totalPages = totalRecords / 5 + 1;

            if (pageIndex > totalPages || pageIndex < 1)
            {
                PopupMsg("Invalid page index.");
                return;
            }
            getDataFromWebService();
        }
}
}