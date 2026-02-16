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

namespace QI.UI.Admin
{
    public partial class Shipments_ShipmentView : AdminBasePage
    {
        //ProductShipments.ShipmentWS.ShipmentWS WSShipment = new ProductShipments.ShipmentWS.ShipmentWS();
        private void Page_PreRender(object sender, EventArgs e)
        {
            if (!this.IsClientScriptBlockRegistered("SearchOption"))
                this.RegisterClientScriptBlock("SearchOption", this.SearchControl1.SearchOptionClientScript().ToString());


            if (!this.IsClientScriptBlockRegistered("Range Check"))
                this.RegisterClientScriptBlock("Range Check", this.SearchControl1.RangeValidateClientScript().ToString());

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Globals.LoggedinUserID().ToString() == "")
                this.Response.Redirect("../Login.aspx");

            if (!Page.IsPostBack)
            {
                //int lastSlash = this.Page.Request.Url.AbsolutePath.LastIndexOf("/");
                //string strURL;
                //strURL = Page.Request.Url.AbsolutePath.Substring(lastSlash + 1, Page.Request.Url.AbsolutePath.Length - lastSlash - 1);

                //bool IsValid = false;
                //WSShipment.ChkAccess(strURL, Globals.LoggedinUserID().ToString(), ref IsValid);

                //if (IsValid == false)
                //    Response.Redirect("../InvalidAccess.aspx");


                this.SearchControl1.Setup(this);
                ViewState["SortExpression"] = "ShipNo ASC";
                this.SetupUIElements(0);
                this.btnExport.Visible = false;
                this.PageTable.Visible = false;
            }
            this.DataGrid1.ItemCommand += new System.Web.UI.WebControls.DataGridCommandEventHandler(this.DataGrid1_ItemCommand);
            
        }
        
        
        private void FillDataGrid(Boolean applyFilter)
        {
            DataView dv = new DataView();

            QueryManager qServer = new QueryManager();

            if (applyFilter)
            {
                dv.Table = qServer.GetTransactionView(this.SearchControl1.GetAllParameters());

                this.ViewState["Filter"] = this.SearchControl1.GetAllParameters();
            }
            else
            {
                dv.Table = qServer.GetTransactionView((object[])this.ViewState["Filter"]);
            }

            dv.Sort = this.ViewState["SortExpression"].ToString();

            this.DataGrid1.DataSource = dv;

            this.DataGrid1.DataBind();
            this.DataGrid1.Visible = true;

            this.btnExport.Visible = true;
            this.PageTable.Visible = true;
            Session["Export"] = dv.Table;

            this.SetupUIElements(dv.Count);
        }

        private void SetupUIElements(int numberOfItem)
        {
            if (this.DataGrid1.CurrentPageIndex == 0)
                this.PrevBtn.Enabled = false;
            else
                this.PrevBtn.Enabled = true;


            if (this.DataGrid1.CurrentPageIndex == this.DataGrid1.PageCount - 1)
                this.NextBtn.Enabled = false;
            else
                this.NextBtn.Enabled = true;


            this.TotalLabel.Text = "Total Shipments: " + numberOfItem.ToString();
            this.PageNumTB.Text = (this.DataGrid1.CurrentPageIndex + 1).ToString();
            this.TotalPageLabel.Text = " of " + this.DataGrid1.PageCount.ToString();
        }

        protected void SearchBtn_Click(object sender, EventArgs e)
        {
            this.DataGrid1.CurrentPageIndex = 0;
            this.FillDataGrid(true);
            
        }

        protected void ResetBtn_Click(object sender, EventArgs e)
        {
            this.SearchControl1.ResetButton();
            this.SetupUIElements(0);
            this.btnExport.Visible = false;
            this.PageTable.Visible = false;
            this.DataGrid1.Visible = false;
        }

        protected void PageIndex_Changed(object source, DataGridPageChangedEventArgs e)
        {
            this.DataGrid1.CurrentPageIndex = e.NewPageIndex;
            this.FillDataGrid(false);
        }

        protected void SortButton_Clicked(object source, DataGridSortCommandEventArgs e)
        {
            int indexOfSpace = this.ViewState["SortExpression"].ToString().IndexOf(" ");
            string currentSort = this.ViewState["SortExpression"].ToString();

            if (String.Compare(e.SortExpression, currentSort.Substring(0, indexOfSpace), true) == 0)
                this.ViewState["SortExpression"] = e.SortExpression + " " + this.ReverseOrder(indexOfSpace, currentSort);
            else
                this.ViewState["SortExpression"] = e.SortExpression + " ASC";


            this.FillDataGrid(false);
        }

        private string ReverseOrder(int indexOfSpace, string currentSortExpression)
        {
            string order = currentSortExpression.Substring(indexOfSpace + 1);

            if (order == "ASC")
                return "DESC";
            else
                return "ASC";

        }

        protected void PrevBtn_Click(object sender, EventArgs e)
        {
            if (this.DataGrid1.CurrentPageIndex == 0)
                return;

            this.DataGrid1.CurrentPageIndex = this.DataGrid1.CurrentPageIndex - 1;
            this.FillDataGrid(false);
        }

        protected void NextBtn_Click(object sender, EventArgs e)
        {
            if (this.DataGrid1.CurrentPageIndex == this.DataGrid1.PageCount - 1)
                return;


            this.DataGrid1.CurrentPageIndex = this.DataGrid1.CurrentPageIndex + 1;
            this.FillDataGrid(false);
        }

        protected void GoButton_Click(object sender, EventArgs e)
        {
            if (this.PageNumTB.Text == "")
                return;


            int pageNum;
            try
            {
                pageNum = Convert.ToInt32(this.PageNumTB.Text);
                if (pageNum > this.DataGrid1.PageCount || pageNum < 0)
                    throw new Exception();

            }
            catch (Exception ex)
            {
                return;
            }


            this.DataGrid1.CurrentPageIndex = pageNum - 1;
            this.FillDataGrid(false);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.ClearContent();
            Response.ContentType = "application/vnd.ms-excel";
            Response.Charset = "";
            this.EnableViewState = false;
            System.IO.StringWriter sWriter = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htWriter = new System.Web.UI.HtmlTextWriter(sWriter);
            DataTable myExcel = (DataTable)Session["Export"];

            if (myExcel.Columns.Contains("StatusIdentifier"))
            {
                myExcel.Columns.Remove("StatusIdentifier");
                myExcel.Columns.Remove("DateEarned");
                myExcel.Columns.Remove("Editable");
                myExcel.Columns.Remove("LastModified");
            }


            DataGrid dgGrid = new DataGrid();
            dgGrid.DataSource = myExcel;
            dgGrid.DataBind();
            string strStyle;
            strStyle = "<style>.text { mso-number-format:\\@; } </style>";
            for (int intTemp = 0; intTemp <= myExcel.Rows.Count - 1; intTemp++)
            {
                dgGrid.Items[intTemp].Cells[7].Attributes.Add("class", "text");
            }

            dgGrid.RenderControl(htWriter);

            string x = sWriter.ToString();

            x = "<head><meta http-equiv='Content-Language' content='en-us'>" +
                "<meta http-equiv='Content-Type' content='text/html; charset=big5'>" + strStyle + "</head>" + x;

            Response.Write(x);
            Response.End();
        }

        //Protected Overrides Sub SavePageStateToPersistenceMedium(ByVal viewState As Object)
        //    Session("MyViewState") = viewState

        //End Sub

        //Protected Overrides Function LoadPageStateFromPersistenceMedium() As Object
        //    Return Session("MyViewState")
        //End Function

        protected void DataGrid1_ItemCommand(object source, DataGridCommandEventArgs e)
        {
            if (((LinkButton)e.CommandSource).ID == "lnkShip")
            {
                Session["MyShipNo"] = ((Label)e.Item.FindControl("lnkShip")).Text.Trim();
                //if (Session["MyShipNo"].ToString() != "")
                //    Response.Write(PopUp("ShipmentDetail.aspx", 750, 400).ToString());

            }
            if (((LinkButton)e.CommandSource).ID == "lnkstatus")
            {
                Session["MyShipNo"] = ((Label)e.Item.FindControl("lnkShip")).Text.Trim();
                //if (Session["MyShipNo"].ToString() != "")
                //    Response.Write(PopUp("ShipmentHistory.aspx", 750, 400).ToString());

            }
        }
        protected bool getbool(string reserved)
        {
            if (reserved == "True")
                return true;
            else
                return false;
        }
    }
}
