using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Microsoft.Web.Services3.Security.Tokens;
using QI.UI.Admin;
using QI.BLL.WMS;
using QI;

public partial class Reports_CreateGLLTemplate : AdminBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            this.btnGenerate.Visible = false;
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        this.rdbType.Enabled = false;

        int TemplateType = Convert.ToInt32(this.rdbType.SelectedValue);
        string IRID = this.txtIRID.Text.Trim();
        string OrderNo = this.txtOrderNo.Text.Trim();
        decimal ShipNo = (this.txtShipNo.Text.Trim() == "") ? 0 : Convert.ToDecimal(this.txtShipNo.Text.Trim());


        var somsService = new QI.BLL.SOMS.SOMSWebService();
        somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        somsService.SetPolicy("ClientPolicy");
        somsService.Timeout = 5 * 60 * 1000;

        DataSet resultDS = somsService.GetGLLForTemplate(TemplateType, IRID, OrderNo, ShipNo, Convert.ToInt32(this.CurrentWarehouseID));
        Session["GLLDocument"] = resultDS;

        //int RowCount = resultDS.Tables[0].Rows.Count;
        //lblTotalRecords.Text = "Total record(s): " + RowCount.ToString("N0");

        //this.gvwGLL.PageSize = Convert.ToInt32(this.ddlItemsPerPage.SelectedValue);
        this.gvwGLL.DataSource = resultDS;
        this.gvwGLL.PageIndex = 0;
        this.gvwGLL.DataBind();
        this.gvwGLL.Visible = true;

        if (resultDS.Tables[0].Rows.Count > 0)
        {
            this.btnGenerate.Visible = true;
        }
    }
    protected void gvwGLL_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }
    protected void gvwGLL_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        this.gvwGLL.PageIndex = e.NewPageIndex;
        this.gvwGLL.DataSource = Session["GLLDocument"];
        this.gvwGLL.DataBind();
    }
    protected void gvwGLL_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }
    protected void gvwGLL_RowCreated(object sender, GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }
  
    protected void gvwGLL_Sorting(object sender, GridViewSortEventArgs e)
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

        DataSet datasource = (DataSet)Session["GLLDocument"];

        DataView sortedView = new DataView(datasource.Tables[0]);
        sortedView.Sort = e.SortExpression + " " + sortingDirection;

        this.gvwGLL.PageIndex = 0;
        this.gvwGLL.DataSource = sortedView;
        this.gvwGLL.DataBind();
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

    protected void btnGenerate_Click(object sender, EventArgs e)
    {
        try
        {
            var somsService = new QI.BLL.SOMS.SOMSWebService();
            somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            somsService.SetPolicy("ClientPolicy");
            somsService.Timeout = 5 * 60 * 1000;

            bool isVerify = false;
            int userID = Convert.ToInt32(Session["UserID"].ToString());
            string courierName = "";

            List<QI.BLL.SOMS.GLLTemplate> GLLTemplateList = new List<QI.BLL.SOMS.GLLTemplate>();

            string trackingNo = "";
            trackingNo = Globals.GetDate().ToString("yyyyMMddHHmmsss") + Globals.LoggedinUserID().Value.ToString();

            foreach (GridViewRow gvrow in gvwGLL.Rows)
            {
                isVerify = false;

                gvrow.ForeColor = System.Drawing.Color.Black;
                gvrow.ToolTip = "";

                var chkCheck = gvrow.FindControl("chkCheck") as CheckBox;
                if (chkCheck == null || !chkCheck.Checked || !chkCheck.Visible)
                {
                    isVerify = true;
                    continue;
                }

                #region validation of multiple courier
                string courierNameRow = ((Label)gvrow.FindControl("lblCourierID")).Text;
                if (courierName == "")
                {
                    courierName = courierNameRow;
                    isVerify = true;
                }
                else
                {
                    if (courierName != courierNameRow)
                    {
                        isVerify = false;

                        gvrow.ForeColor = System.Drawing.Color.Red;
                        gvrow.ToolTip = "Multiple courier in the shipment(s) selection list is not allowed";
                        PopupMsg("Courier Validation Failed");
                        return;
                        //break;
                    }
                    else
                    {
                        isVerify = true;
                    }

                }
                #endregion


                QI.BLL.SOMS.GLLTemplate GLLTemplate = new QI.BLL.SOMS.GLLTemplate();

                GLLTemplate.TemplateType = Convert.ToInt32(rdbType.SelectedValue);
                GLLTemplate.TrackingNo = ((Label)gvrow.FindControl("lblTrackingNo")).Text;
                GLLTemplate.IRID = ((Label)gvrow.FindControl("lblIRID")).Text;
                GLLTemplate.IRName = ((Label)gvrow.FindControl("lblIRName")).Text;
                GLLTemplate.OrderNo = ((Label)gvrow.FindControl("lblOrderNo")).Text;
                GLLTemplate.ShipNo = ((Label)gvrow.FindControl("lblShipNo")).Text == "" ? 0 : Convert.ToInt32(((Label)gvrow.FindControl("lblShipNo")).Text);
                GLLTemplate.ComboProdCode = ((Label)gvrow.FindControl("lblComboProdCode")).Text;
                GLLTemplate.ProdCode = ((Label)gvrow.FindControl("lblProdCode")).Text;
                GLLTemplate.ProdName = ((Label)gvrow.FindControl("lblProdName")).Text;
                GLLTemplate.Quantity = ((Label)gvrow.FindControl("lblQuantity")).Text == "" ? 0 : Convert.ToInt32(((Label)gvrow.FindControl("lblQuantity")).Text);
                GLLTemplate.CourierID = ((Label)gvrow.FindControl("lblCourierID")).Text;
                GLLTemplate.UserID = Convert.ToInt32(Globals.LoggedinUserID().Value);
                GLLTemplate.OISID = trackingNo;

                GLLTemplateList.Add(GLLTemplate);


            }
            if (!isVerify)
            {
                PopupMsg("Error validation");
                return;
            }
            
            if (GLLTemplateList.Count > 0)
            {
                bool result = this.InsertGLLRecord(GLLTemplateList);

                if (!result)
                {
                    PopupMsg("Internal Error Occured.");
                }
                else
                {
                    PopupMsg("Template created successful.");
                    
                    System.Text.StringBuilder script = new System.Text.StringBuilder();

                    if (rdbType.SelectedValue == "1")
                    {
                        script.Append(@"parent.GetParentModelPopup1('GLL Outgoing Issuance Slip','<iframe src=\'Reports/GLLOIS.aspx?GLLID=" + trackingNo);
                        //script.Append(shiplist);
                        script.Append(@"\' width=\'100%\' height=\'500px\' title=\'GLL Outgoing Issuance Slip\' ></iframe>');");
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "scrip_outgoinglist", script.ToString(), true);
                    }
                    else if (rdbType.SelectedValue == "2")
                    {
                        script.Append(@"parent.GetParentModelPopup1('GLL Courier Template','<iframe src=\'Reports/GLLCourierTemplate.aspx?GLLID=" + trackingNo);
                        //script.Append(shiplist);
                        script.Append(@"\' width=\'100%\' height=\'500px\' title=\'GLL Courier Template\' ></iframe>');");
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "scrip_courierTemplate", script.ToString(), true);
                    }

                    this.gvwGLL.DataSource = null;
                    this.gvwGLL.DataBind();
                    this.gvwGLL.Visible = false;

                    this.rdbType.Enabled = true;
                    this.btnGenerate.Visible = false;
                }
            }

            //if (isVerify)
            //{
            //    List<QI.BLL.SOMS.GLLTemplate> GLLTemplateList = new List<QI.BLL.SOMS.GLLTemplate>();

            //    foreach (GridViewRow gvrow in gvwGLL.Rows)
            //    {

            //        QI.BLL.SOMS.GLLTemplate GLLTemplate = new QI.BLL.SOMS.GLLTemplate();

            //        GLLTemplate.TemplateType = 1;
            //        GLLTemplate.IRID = ((Label)gvrow.FindControl("lblIRID")).Text;
            //        GLLTemplate.IRName = ((Label)gvrow.FindControl("lblIRName")).Text;
            //        GLLTemplate.OrderNo = ((Label)gvrow.FindControl("lblOrderNo")).Text;
            //        GLLTemplate.ShipNo = ((Label)gvrow.FindControl("lblShipNo")).Text == "" ? 0 : Convert.ToInt32(((Label)gvrow.FindControl("lblShipNo")).Text);
            //        GLLTemplate.ComboProdCode = ((Label)gvrow.FindControl("lblComboProdCode")).Text;
            //        GLLTemplate.ProdCode = ((Label)gvrow.FindControl("lblProdCode")).Text;
            //        GLLTemplate.ProdName = ((Label)gvrow.FindControl("lblProdName")).Text;
            //        GLLTemplate.Quantity = ((Label)gvrow.FindControl("lblQuantity")).Text == "" ? 0 : Convert.ToInt32(((Label)gvrow.FindControl("lblQuantity")).Text);
            //        GLLTemplate.CourierID = ((Label)gvrow.FindControl("lblCourierID")).Text;
            //        GLLTemplate.UserID = Convert.ToInt32 (Globals.LoggedinUserID().Value);

            //        GLLTemplateList.Add(GLLTemplate);
            //    }

            //    if (GLLTemplateList.Count > 0)
            //    {
            //        this.InsertGLLRecord(GLLTemplateList);
            //    }

            //}

            return;
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "GLLTemplate-CreateOIS: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
            PopupMsg("Insert GLL record failed");
        }
    }

    private bool InsertGLLRecord(List<QI.BLL.SOMS.GLLTemplate> GLLTemplateList)
    {
        var somsService = new QI.BLL.SOMS.SOMSWebService();
        somsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
        somsService.SetPolicy("ClientPolicy");
        somsService.Timeout = 5 * 60 * 1000;

        string result = "";
        bool isSuccess = false;

        foreach (QI.BLL.SOMS.GLLTemplate item in GLLTemplateList)
        {
            result = "";

            result = somsService.InsertGLLTemplate(item);
            if (result != "OK")
            {
                isSuccess = false;
                throw new Exception("Insert GLL record failed");
            }
            else
                isSuccess = true;
        }

        return isSuccess;
    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        this.txtIRID.Text = "";
        this.txtOrderNo.Text = "";
        this.txtShipNo.Text = "";

        this.gvwGLL.DataSource = null;
        this.gvwGLL.DataBind();
        this.gvwGLL.Visible = false;
        this.rdbType.Enabled = true;
        this.btnGenerate.Visible = false;
    }

}
