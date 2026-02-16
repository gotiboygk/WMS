using System.Text;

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

using System.Web.Caching;



namespace QI.UI.Admin
{
    public partial class OutgoingDailyPickup : AdminBasePage
    {
        private QI.BLL.WMS.WarehouseSuppliment _currentWareHouse;
        private QI.BLL.WMS.WarehouseSuppliment CurrentWareHouse
        {
            get
            {
                if (_currentWareHouse == null)
                {
                    _currentWareHouse = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(this.CurrentWarehouseID);
                }

                return _currentWareHouse;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //lbltopic.Visible = false;
                //lbldate.Visible = false;
                //btnExport.Visible = false;
            }

            base.Page_Load(sender, e);
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            lbltopic.Visible = false;
            lbldate.Visible = false;
            btnExport.Visible = false;
            lbltot.Visible = false;
            DataGrid1.Visible = false;
            DataGrid2.Visible = false;

            DateTime dtFrom = Convert.ToDateTime(txtFromDate.Text);
            DateTime dtTo = Convert.ToDateTime(txtToDate.Text);

            if (ddlReport.SelectedValue == "Summary")
            {
                Session["ddlReport"] = ddlReport.SelectedValue;
                //Session["mydt"] = WSReport.OutgoingDailyPickup(dayfrom, dayto, Session("Userwarehouseid"), "2")
                Session["mydt"] = WMSQNDBServiceProxy.GetOutgoingReportStockist(dtFrom, dtTo, CurrentWareHouse.WarehouseID.Value, 2);

                DataGrid1.DataSource = Session["mydt"];
                Session["Export"] = Session["mydt"];

                lbldate.Visible = true;
                lbltopic.Visible = true;
                btnExport.Visible = true;

                DataGrid1.DataBind();
                //DataGrid1.DataBind();
                DataGrid1.Visible = true;
            }
            else
            {
                Session["ddlReport"] = ddlReport.SelectedValue;
                DataGrid2.PageIndex = 0;

                Session["mydt"] = WMSQNDBServiceProxy.GetOutgoingReportStockist(dtFrom, dtTo, CurrentWareHouse.WarehouseID.Value, 1);

                string tot;
                tot = ((DataSet)Session["mydt"]).Tables[0].Rows.Count.ToString();
                lbltot.Text = "Total Outgoing Shipment : " + "  " + tot;
                lbltot.Visible = true;
                DataGrid2.DataSource = Session["mydt"];
                Session["Export"] = Session["mydt"];

                lbldate.Visible = true;
                lbltopic.Visible = true;
                btnExport.Visible = true;
                DataGrid2.DataBind();

                //DataGrid2.DataBind();

                DataGrid2.Visible = true;

            }

        }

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

        //Private Sub btnExport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExport.Click
        //    'Response.ContentType = "application/vnd.ms-excel"
        //    'Response.Charset = ""
        //    'Me.EnableViewState = False
        //    'Dim sWriter As New System.IO.StringWriter
        //    'Dim htWriter As New System.Web.UI.HtmlTextWriter(sWriter)
        //    'Dim myExcel As DataSet = Session("Export")

        //    'Dim lblHeader1 As New Label
        //    'If Session("listreport") = "Summary" Then
        //    '    lblHeader1.Text = " Outgoing Daily Shipment " & Me.lbldate.Text & "<br>" & Me.lblcourier.Text & " <br> " & Me.lblcountry.Text & "<br> " & Me.lblprodcode.Text & "<br> " & Me.lblearntype.Text & " "
        //    '    lblHeader1.RenderControl(htWriter)
        //    'Else
        //    '    lblHeader1.Text = " Outgoing Daily Shipment " & Me.lbldate.Text & "<br>" & Me.lbltot.Text & ""
        //    '    lblHeader1.RenderControl(htWriter)
        //    'End If
        //    'Dim dgGrid As New DataGrid
        //    'dgGrid.DataSource = myExcel
        //    'dgGrid.DataBind()
        //    'dgGrid.RenderControl(htWriter)

        //    Dim lbl As New Label
        //    'lbl.Text = "<p>"
        //    'lbl.RenderControl(htWriter)


        //    'Dim x As String = sWriter.ToString
        //    'x = "<head><meta http-equiv='Content-Language' content='en-us'><meta http-equiv='Content-Type' content='text/html; charset=big5'></head>" + x

        //    'Response.Write(x)
        //    'Response.End()



        //    'add by mandy on 2007.06
        //    Response.Clear()
        //    Response.Charset = ""
        //    Dim tmptitle As String
        //    Dim tmpstring As String
        //    Dim tmpstring2 As String = ""
        //    Dim i As Integer
        //    tmpstring = Format(Now, "MM/dd/yyyy")
        //    For i = 1 To Len(tmpstring)
        //        If Mid(tmpstring, i, 1) <> "/" Then
        //            tmpstring2 = tmpstring2 + Mid(tmpstring, i, 1)
        //        End If
        //    Next
        //    tmptitle = "shipexport" + Session("tmp_courier") + tmpstring2 + ".xls"
        //    Response.ContentType = "application/vnd.ms-excel"
        //    Response.AddHeader("content-disposition", "attachment;filename=" & tmptitle & " ")

        //    Me.EnableViewState = False
        //    Dim sWriter As New System.IO.StringWriter
        //    Dim htWriter As New System.Web.UI.HtmlTextWriter(sWriter)
        //    Dim myExcel As DataSet = Session("Export")



        //    Dim lblHeader1 As New Label
        //    If Session("listreport") = "Summary" Then
        //        lblHeader1.Text = " Outgoing Daily Shipment " & Me.lbldate.Text & "<br>"
        //        lblHeader1.RenderControl(htWriter)

        //        dgExportSummary.Visible = True
        //        dgExportSummary.DataSource = myExcel
        //        dgExportSummary.DataBind()

        //        dgExportSummary.RenderControl(htWriter)
        //    Else
        //        lblHeader1.Text = " Outgoing Daily Shipment " & Me.lbldate.Text & "<br>" & Me.lbltot.Text & ""
        //        lblHeader1.RenderControl(htWriter)

        //        dgExportDetail.Visible = True
        //        dgExportDetail.DataSource = myExcel
        //        dgExportDetail.DataBind()

        //        dgExportDetail.RenderControl(htWriter)
        //    End If


        //    'Dim dgGrid As New DataGrid
        //    'dgGrid.DataSource = myExcel
        //    'dgGrid.DataBind()


        //    dgExportSummary.Visible = False
        //    dgExportDetail.Visible = False

        //    Dim strStyle As String
        //    strStyle = "<style>.text { mso-number-format:\@; } </style>"

        //    lbl.Text = "<p>"
        //    lbl.RenderControl(htWriter)


        //    Dim x As String = sWriter.ToString
        //    ' x = "<head><meta http-equiv='Content-Language' content='en-us'><meta http-equiv='Content-Type' content='text/html; charset=big5'></head>" + x

        //    'add by mandy on 2007.06

        //    x = "<head><meta http-equiv='Content-Language' content='en-us'>" & _
        //        "<meta http-equiv='Content-Type' content='text/html; charset=big5'>" & strStyle & "</head>" + x


        //    Response.Write(x)
        //    Response.End()

        //End Sub







        protected void DataGrid1_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            DataGrid1.PageIndex = e.NewPageIndex;
            DataGrid1.DataSource = Session["mydt"];
            DataGrid1.DataBind();
        }

        protected void DataGrid2_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            DataGrid2.PageIndex = e.NewPageIndex;
            DataGrid2.DataSource = Session["mydt"];
            DataGrid2.DataBind();
        }


        protected void btnExport_Click(object sender, EventArgs e)
        {
            var dataset = Session["Export"] as DataSet;
            if(dataset == null)
                return;

            if (ddlReport.SelectedValue == "Summary")
            {
                dvExportSummary.DataSource = dataset;
                dvExportSummary.DataBind();
                GridViewExportUtil.Export("Outgoing Pickup", dvExportSummary);
            }
            else
            {
                dvExportDetail.DataSource = dataset;
                dvExportDetail.DataBind();
                GridViewExportUtil.Export("Outgoing Pickup", dvExportDetail);
            }

            //if (ddlReport.SelectedValue == "Summary")
            //{
            //    if (DataGrid1.Rows.Count > 0)
            //        GridViewExportUtil.Export("Outgoing Pickup", DataGrid1);

            //}
            //else
            //    if (DataGrid2.Rows.Count > 0)
            //        GridViewExportUtil.Export("Outgoing Pickup", DataGrid2);


        }

        #region Grid events

        protected void DataGrid1_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void DataGrid1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void DataGrid1_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        protected void DataGrid2_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void DataGrid2_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void DataGrid2_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        #endregion

    }
}
