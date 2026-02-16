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


namespace QI.UI.Admin
{
    public partial class OutgoingDailyShipped : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                StaticDataManager sManager = new StaticDataManager();
                ddlCountry.DataSource = sManager.GetAllCountrys();
                ddlCountry.DataTextField = "CountryName";
                ddlCountry.DataValueField = "CountryCode";

                ddlCountry.DataBind();
                ddlCountry.Items.Insert(0, new ListItem("Choose a country", "%"));


                //StaticDataManager sManager = new StaticDataManager();
                ddlEarnType.DataSource = sManager.GetAllShipTypes();

                ddlEarnType.DataTextField = "Detail";
                ddlEarnType.DataValueField = "Type";
                ddlEarnType.DataBind();
                ddlEarnType.Items.Insert(0, new ListItem("All earn type", "%"));


                QI.BLL.Inventory.Courier.ListCourier courierlist = QI.BLL.Inventory.Courier.GetCouriers();
                foreach (var courier in courierlist)
                    ddlCourier.Items.Add(new ListItem(courier.Fullname, courier.ID));
                ddlCourier.Items.Insert(0, new ListItem("Select Courier", "%"));


                ddlProdcode.DataSource = QI.BLL.WMS.ProductSuppliment.GetProductSupplimentFilteredList();
                ddlProdcode.DataTextField = "ProductName";
                ddlProdcode.DataValueField = "ProductID";

                ddlProdcode.DataBind();
                ddlProdcode.Items.Insert(0, new ListItem("Choose a product", "%"));

                //ddlWareHouse.DataTextField = "WarehouseName";
                //ddlWareHouse.DataValueField = "WarehouseID";
                //ddlWareHouse.DataSource = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSuppliments();
                ////QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSuppliments()[0].WarehouseID 
                //ddlWareHouse.DataBind();

                //ddlWareHouse.DataTextField = "Warehousename";
                //ddlWareHouse.DataValueField = "WarehouseID";

                if (this.GetWHIDByUserId(Convert.ToInt32(Globals.LoggedinUserID())) > 0)
                {
                    this.ddlWareHouse.DataSource = WarehouseSuppliment.GetWarehouseSupplimentsAssigned2User(Convert.ToInt32(Globals.LoggedinUserID()));
                    this.ddlWareHouse.DataBind();
                    this.ddlWareHouse.Visible = true;
                }
                else
                {
                    ddlWareHouse.DataSource = WarehouseSuppliment.GetWarehouseSupplimentsAssigned2User(Convert.ToInt32(Globals.LoggedinUserID()));
                    ddlWareHouse.DataBind();

                    if (Session["WarehouseID"] != null)
                    {
                        string warehouseIDFrUser = QI.BLL.WMS.WarehouseSuppliment.GetWarehouseSupplimentByID(Convert.ToInt64(Session["WarehouseID"])).WarehouseID.ToString();
                        ListItem lt = ddlWareHouse.Items.FindByValue(warehouseIDFrUser);
                        if (lt != null)
                            lt.Selected = true;
                    }
                    ddlWareHouse.Enabled = false;
                }

                //// Make Control Invisible
                //////////////////////////////
                lbltopic.Visible = false;
                lblcourier.Visible = false;
                lblcountry.Visible = false;
                lblprodcode.Visible = false;
                lblearntype.Visible = false;
                lbldate.Visible = false;
                btnExport.Visible = false;

            }
            base.Page_Load(sender, e);
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            lbltopic.Visible = false;
            lbldate.Visible = false;
            lbltot.Visible = false;
            lblcourier.Visible = false;
            lblcountry.Visible = false;
            lblprodcode.Visible = false;
            lblearntype.Visible = false;
            DataGrid1.Visible = false;
            DataGrid2.Visible = false;
            btnExport.Visible = false;

            DateTime dtFrom = Convert.ToDateTime(txtFromDate.Text);
            DateTime dtTo = Convert.ToDateTime(txtToDate.Text);


            if (ddlReport.SelectedValue == "Summary")
            {
                Session["ddlReport"] = ddlReport.SelectedValue;
                //Session["mydt"] = WSReport.Outgoing(dayfrom, dayto, IIf(Me.listcourier.SelectedValue = "ALL", "%", Me.listcourier.SelectedValue), _
                //IIf(Me.listcountry.SelectedValue = "ALL", "%", Me.listcountry.SelectedValue), IIf(Me.listearntype.SelectedValue = "ALL", "%", Me.listearntype.SelectedValue), IIf(Me.listprodcode.SelectedValue = "ALL", "%", Me.listprodcode.SelectedValue), "1", Me.cbowarehouseid.SelectedValue)
                Session["mydt"] = WMSQNDBServiceProxy.GetOutgoingReport(dtFrom, dtTo,
                    (ddlEarnType.SelectedValue == "ALL" ? "%" : ddlEarnType.SelectedValue),
                    (ddlProdcode.SelectedValue == "ALL" ? "%" : ddlProdcode.SelectedValue),
                    (ddlCountry.SelectedValue == "ALL" ? "%" : ddlCountry.SelectedValue),
                    (ddlCourier.SelectedValue == "ALL" ? "%" : ddlCourier.SelectedValue),
                    "1",
                    Convert.ToInt32(ddlWareHouse.SelectedValue)
                    );

                DataGrid1.DataSource = Session["mydt"];
                Session["Export"] = Session["mydt"];

                lblcourier.Text = "Courier : " + ddlCourier.SelectedItem.Text + "";
                lblcountry.Text = "Country : " + ddlCountry.SelectedItem.Text + "";
                lblprodcode.Text = "Product Name : " + ddlProdcode.SelectedItem.Text + "";
                lblearntype.Text = "Earn Type : " + ddlEarnType.SelectedItem.Text + "";

                lbldate.Visible = true;
                lblcourier.Visible = true;
                lblcountry.Visible = true;
                lblprodcode.Visible = true;
                lblearntype.Visible = true;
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
                //Session["mydt"] = WSReport.Outgoing(dayfrom, dayto, IIf(Me.listcourier.SelectedValue = "ALL", "%", Me.listcourier.SelectedValue), _
                //             IIf(Me.listcountry.SelectedValue = "ALL", "%", Me.listcountry.SelectedValue), IIf(Me.listearntype.SelectedValue = "ALL", "%", Me.listearntype.SelectedValue), IIf(Me.listprodcode.SelectedValue = "ALL", "%", Me.listprodcode.SelectedValue), "2", Me.cbowarehouseid.SelectedValue)

                Session["mydt"] = WMSQNDBServiceProxy.GetOutgoingReport(dtFrom, dtTo,
                                        (ddlEarnType.SelectedValue == "ALL" ? "%" : ddlEarnType.SelectedValue),
                                        (ddlProdcode.SelectedValue == "ALL" ? "%" : ddlProdcode.SelectedValue),
                                        (ddlCountry.SelectedValue == "ALL" ? "%" : ddlCountry.SelectedValue),
                                        (ddlCourier.SelectedValue == "ALL" ? "%" : ddlCourier.SelectedValue),
                                        "2",
                                        Convert.ToInt32(ddlWareHouse.SelectedValue)
                                        );

                string tot;
                tot = ((DataSet)Session["mydt"]).Tables[0].Rows.Count.ToString();

                lbltot.Text = "Total Outgoing Shipment : " + "  " + tot;
                lbltot.Visible = true;
                DataGrid2.DataSource = Session["mydt"];
                Session["Export"] = Session["mydt"];

                lblcourier.Text = "Courier : " + ddlCourier.SelectedItem.Text + "";
                lblcountry.Text = "Country : " + ddlCountry.SelectedItem.Text + "";
                lblprodcode.Text = "Product Name : " + ddlProdcode.SelectedItem.Text + "";
                lblearntype.Text = "Earn Type : " + ddlEarnType.SelectedItem.Text + "";

                lbldate.Visible = true;
                lblcourier.Visible = false;
                lblcountry.Visible = false;
                lblprodcode.Visible = false;
                lblearntype.Visible = false;
                lbltopic.Visible = true;
                btnExport.Visible = true;
                DataGrid2.DataBind();

                //DataGrid2.DataBind();

                DataGrid2.Visible = true;

            }

        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            lbltopic.Visible = false;
            lblcourier.Visible = false;
            lblcountry.Visible = false;
            lblprodcode.Visible = false;
            lblearntype.Visible = false;
            lbldate.Visible = false;
            btnExport.Visible = false;
            lbltot.Visible = false;
            DataGrid1.Visible = false;
            DataGrid2.Visible = false;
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
        //        lblHeader1.Text = " Outgoing Daily Shipment " & Me.lbldate.Text & "<br>" & Me.lblcourier.Text & " <br> " & Me.lblcountry.Text & "<br> " & Me.lblprodcode.Text & "<br> " & Me.lblearntype.Text & " "
        //        lblHeader1.RenderControl(htWriter)
        //    Else
        //        lblHeader1.Text = " Outgoing Daily Shipment " & Me.lbldate.Text & "<br>" & Me.lbltot.Text & ""
        //        lblHeader1.RenderControl(htWriter)
        //    End If


        //    Dim dgGrid As New DataGrid
        //    dgGrid.DataSource = myExcel
        //    dgGrid.DataBind()


        //    Dim strStyle As String
        //    strStyle = "<style>.text { mso-number-format:\@; } </style>"
        //    For intTemp As Integer = 0 To myExcel.Tables(0).Rows.Count - 1
        //        dgGrid.Items(intTemp).Cells(7).Attributes.Add("class", "text")

        //    Next

        //    dgGrid.RenderControl(htWriter)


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


        //protected void DataGrid2_OnRowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    //GridViewRow currgvRow = (GridViewRow)((WebControl)e.CommandSource).Parent.Parent;
        //    GridViewRow currgvRow = DataGrid2.Rows[int.Parse(e.CommandArgument.ToString())];

        //    //DataGrid2.Rows[(int)e.CommandArgument]

        //    string tco;
        //    if (((LinkButton)e.CommandSource).ID == "TCO")
        //    {          
        //        //LinkButton lbltco = (LinkButton)e.Item.FindControl("TCO");
        //        LinkButton lbltco = (LinkButton)currgvRow.FindControl("TCO");
        //        tco = lbltco.Text;
        //        Session["tco"] = tco;
        //        Response.Write(PopUp("TcoDetail.aspx", 600, 400).ToString()); // Problem by Paul Tam on 201012 ???
        //    }

        //    //var courierlist = QI.BLL.Inventory.Courier.GetCouriers();
        //    //courierlist[0].TrackURL

        //    //QI.BLL.Inventory.Courier.GetCourierByID()


        //    if (((LinkButton)e.CommandSource).ID == "AWB")
        //    {
        //        //LinkButton lblAWB = (LinkButton)e.Item.FindControl("AWB");
        //        LinkButton lblAWB = (LinkButton)currgvRow.FindControl("AWB");
        //        string WebAddress;

        //       string url = QI.BLL.Inventory.Courier.GetCourierByID(currgvRow.Cells[10].Text.Trim()).TrackURL;

        //        WebAddress = url.Replace("<AWBHERE>", currgvRow.Cells[23].Text.Trim());

        //        StringBuilder jsString = new StringBuilder();
        //        jsString.Length = 0;
        //        jsString = jsString.Append("<script language=Javascript>");
        //        jsString = jsString.Append(System.Environment.NewLine);
        //        jsString = jsString.Append("window.open('" + WebAddress + "','','alwaysRaised,dependent,scrollbars,resizable,width=760,height=465,top=5,left=14');");
        //        jsString = jsString.Append("</script>");
        //        Response.Write(jsString.ToString());

        //    }
        //}

        protected void DataGrid2_OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lblTco = (LinkButton)e.Row.FindControl("TCO");
                //lblTco.Attributes.Add("onclick", @"parent.GetParentModelPopup1('TCO Details','<iframe src=\'TcoDetails.aspx?tco=" + lblTco.Text
                //    + @"\' width=\'100%\' height=\'500px\' title=\'TCO Details\' ></iframe>');");

                //lblTco.Attributes.Add("onclick", @"window.open('TcoDetails.aspx?tco=" + lblTco.Text + "', 600, 400);");
                lblTco.OnClientClick = "javascript:window.open('TcoDetails.aspx?tco=" + lblTco.Text + "', 600, 400);";


                LinkButton lblAWB = (LinkButton)e.Row.FindControl("AWB");
                //HyperLink hplAWB = (HyperLink)e.Row.FindControl("hplAWB");

                string WebAddress, url;

                if (QI.BLL.Inventory.Courier.GetCourierByID(e.Row.Cells[10].Text.Trim()) != null)
                {
                    url = QI.BLL.Inventory.Courier.GetCourierByID(e.Row.Cells[10].Text.Trim()).TrackURL;

                    if (url != null)
                    {
                        WebAddress = url.Replace("<AWBHERE>", e.Row.Cells[23].Text.Trim());

                        StringBuilder jsString = new StringBuilder();
                        jsString.Length = 0;
                        jsString = jsString.Append("<script language=Javascript>");
                        jsString = jsString.Append(System.Environment.NewLine);
                        jsString = jsString.Append("window.open('" + WebAddress + "','','alwaysRaised,dependent,scrollbars,resizable,width=760,height=465,top=5,left=14');");
                        jsString = jsString.Append("</script>");

                        lblAWB.OnClientClick = jsString.ToString();
                    }
                }
            }
        }

        protected void DataGrid2_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            DataGrid2.PageIndex = e.NewPageIndex;
            DataGrid2.DataSource = Session["mydt"];
            DataGrid2.DataBind();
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

        protected void btnExport_Click(object sender, EventArgs e)
        {
            DataSet dsExport = new DataSet();
            dsExport = (DataSet)Session["Export"];

            if (ddlReport.SelectedValue == "Summary")
            {
                if (DataGrid1.Rows.Count > 0)
                    //GridViewExportUtil.Export("Outgoing Shipment", DataGrid1);
                    GridViewExportUtil.Export("Outgoing Shipment", dsExport);
            }
            else
                if (DataGrid2.Rows.Count > 0)
                    //GridViewExportUtil.Export("Outgoing Shipment", DataGrid2);
                    GridViewExportUtil.Export("Outgoing Shipment", dsExport);

        }

        private int GetWHIDByUserId(object userID)
        {
            object whId = QI.BLL.WMS.User.GetUserByID((Int32)userID).ChangeWHID;
            return (Int32)whId;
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

