<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="OutgoingDailyPickup.aspx.cs" Title="Outgoing Daily Pickup Report"
    Inherits="QI.UI.Admin.OutgoingDailyPickup" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginRequestHandler)
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler)
        function beginRequestHandler() {
            var btnSearch = document.getElementById('<%= btnSubmit.ClientID %>');
            btnSearch.disabled = true;

            var updateProgress1 = $get('<%= udProgress.ClientID %>');
            updateProgress1.style.display = '';

            if (window.opener && !window.opener.closed) {
                window.opener.location.reload();
            }
        }
        function endRequestHandler() {
            var btnSearch = document.getElementById('<%= btnSubmit.ClientID %>');
            btnSearch.disabled = false;

            var updateProgress1 = $get('<%= udProgress.ClientID %>');
            updateProgress1.style.display = (updateProgress1.style.display == '') ? 'none' : '';
        }

    </script>

    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
    <div class="Section1">
        Outgoing Daily Pickup Report</div>
    <div id="divNonprint">
        <table id="Table2" cellspacing="1" cellpadding="1" width="100%" border="0">
            <tr>
                <td style="width: 164px">
                    <asp:Label ID="Label8" runat="server" Font-Names="Verdana" Font-Bold="True" Font-Size="X-Small">Type of Report :</asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlReport" runat="server" Width="152px" CssClass="xTextBox">
                        <asp:ListItem Value="Summary" Selected="True">Summary Report</asp:ListItem>
                        <asp:ListItem Value="Details">Details Report</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td style="width: 164px; height: 14px">
                    <asp:Label ID="Label1" runat="server" Font-Names="Verdana" Font-Bold="True" Font-Size="X-Small">Date From : </asp:Label>
                </td>
                <td style="height: 14px">
                    &nbsp;<asp:TextBox ID="txtFromDate" runat="server" Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <asp:RequiredFieldValidator ID="rfvFromDate" EnableClientScript="true" SetFocusOnError="true"
                        ControlToValidate="txtFromDate" Display="None" ErrorMessage=" Please enter From Date"
                        runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvFromDate" TargetControlID="rfvFromDate"
                        HighlightCssClass="xError" />
                    <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false"
                        CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" PopupButtonID="imgOrderDate" />
                    <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true"
                        ValidationExpression=".{1,20}$" ControlToValidate="txtFromDate" Display="None"
                        ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate"
                        HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true"
                        Display="None" ControlToValidate="txtFromDate" Operator="DataTypeCheck" Type="Date"
                        ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate"
                        HighlightCssClass="xError" />
                </td>
            </tr>
            <tr>
                <td style="width: 164px">
                    <asp:Label ID="Label2" runat="server" Font-Names="Verdana" Font-Bold="True" Font-Size="X-Small">Date To : </asp:Label>
                </td>
                <td>
                    &nbsp;<asp:TextBox ID="txtToDate" runat="server" Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgShipmentDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <asp:RequiredFieldValidator ID="rfvToDate" EnableClientScript="true" SetFocusOnError="true"
                        ControlToValidate="txtToDate" Display="None" ErrorMessage=" Please enter To Date"
                        runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvToDate" TargetControlID="rfvToDate"
                        HighlightCssClass="xError" />
                    <ajaxToolkit:CalendarExtender ID="calShipmentDate" EnabledOnClient="true" EnableViewState="false"
                        CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" PopupButtonID="imgShipmentDate" />
                    <asp:RegularExpressionValidator ID="revShipmentDate" EnableClientScript="true" SetFocusOnError="true"
                        ValidationExpression=".{1,20}$" ControlToValidate="txtToDate" Display="None"
                        ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipmentDate" TargetControlID="revShipmentDate"
                        HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvShipmentDate" EnableClientScript="true" SetFocusOnError="true"
                        Display="None" ControlToValidate="txtToDate" Operator="DataTypeCheck" Type="Date"
                        ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipmentDate" TargetControlID="cvShipmentDate"
                        HighlightCssClass="xError" />
                </td>
            </tr>
            <tr>
                <td style="width: 164px">
                </td>
                <td>
                    <asp:Button ID="btnSubmit" runat="server" Width="80px" CssClass="xTextBox" Text="Submit"
                        OnClick="btnSubmit_Click"></asp:Button>&nbsp; &nbsp;
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Button ID="btnExport" runat="server" Width="80px" CssClass="xTextBox" Text="Export"
                                Visible="false" DESIGNTIMEDRAGDROP="474" OnClick="btnExport_Click"></asp:Button>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnExport" />
                            <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                        </Triggers>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
    </div>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true" AssociatedUpdatePanelID="udpMain">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" alt="ProgressIndicator" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel ID="udpMain" runat="server" RenderMode="Inline" UpdateMode="Conditional">
        <ContentTemplate>
            <table id="Table3" cellspacing="1" cellpadding="1" width="100%" border="0">
                <tr>
                    <td>
                        <asp:Label ID="lbltopic" runat="server" Font-Names="Verdana" Font-Bold="True" Font-Size="X-Small"
                            Width="224px">Outgoing Daily Shipment as of</asp:Label><asp:Label ID="lbldate" runat="server"
                                Font-Names="Verdana" Font-Bold="True" Font-Size="X-Small"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lbltot" runat="server" Font-Names="Verdana" Font-Bold="True" Font-Size="XX-Small"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="DataGrid1" runat="server" BorderStyle="Solid" BorderWidth="1px"
                            CellPadding="3" CssClass="grid-view" GridLines="Vertical" AllowPaging="True"
                            OnRowCommand="DataGrid1_RowCommand" OnDataBound="DataGrid1_DataBound" OnPageIndexChanging="DataGrid1_OnPageIndexChanging">
                            <AlternatingRowStyle CssClass="alternate" />
                            <HeaderStyle CssClass="header2" />
                            <RowStyle CssClass="normal" />
                            <FooterStyle BackColor="#CCCCCC"></FooterStyle>
                            <Columns>
                            </Columns>
                            <FooterStyle BackColor="#CCCCCC"></FooterStyle>
                            <PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999"></PagerStyle>
                        </asp:GridView>
                        <p>
                            <asp:GridView ID="dvExportSummary" runat="server" Font-Names="Verdana" Font-Size="X-Small"
                                Visible="False">
                            </asp:GridView>
                        </p>
                        <p>
                            &nbsp;</p>
                    </td>
                </tr>
                <tr>
                    <td>
                        <%--<asp:Panel ID="Panel1" runat="server" Width="747px">
                </asp:Panel>--%>
                        <asp:GridView ID="DataGrid2" runat="server" BorderStyle="Solid" BorderWidth="1px"
                            CellPadding="3" CssClass="grid-view" GridLines="Vertical" AllowPaging="True"
                            AutoGenerateColumns="false" PageSize="20" OnRowCommand="DataGrid2_RowCommand"
                            OnDataBound="DataGrid2_DataBound" OnPageIndexChanging="DataGrid2_OnPageIndexChanging">
                            <AlternatingRowStyle CssClass="alternate" />
                            <HeaderStyle CssClass="header2" />
                            <RowStyle CssClass="normal" />
                            <FooterStyle BackColor="#CCCCCC"></FooterStyle>
                            <Columns>
                                <asp:BoundField DataField="shipno" HeaderText="Shipment No."></asp:BoundField>
                                <asp:BoundField DataField="Ordernum" HeaderText="Order No."></asp:BoundField>
                                <asp:BoundField DataField="ReceiptNum" HeaderText="Receipt No."></asp:BoundField>
                                <asp:BoundField DataField="Year" HeaderText="Year"></asp:BoundField>
                                <asp:BoundField DataField="Week" HeaderText="Week"></asp:BoundField>
                                <asp:BoundField DataField="Product_Name" HeaderText="Product Name"></asp:BoundField>
                                <asp:BoundField DataField="Tco" HeaderText="IRID"></asp:BoundField>
                                <asp:BoundField DataField="TCO_Name" HeaderText="IRName"></asp:BoundField>
                                <asp:BoundField DataField="countryname" HeaderText="Country"></asp:BoundField>
                                <asp:BoundField DataField="Remark" HeaderText="Remark"></asp:BoundField>
                                <asp:BoundField DataField="StatusDesc" HeaderText="Status"></asp:BoundField>
                                <asp:BoundField DataField="transdate" HeaderText="Date of Delivery"></asp:BoundField>
                            </Columns>
                            <PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999"></PagerStyle>
                        </asp:GridView>
                        <asp:GridView ID="dvExportDetail" runat="server" AutoGenerateColumns="false" Visible="false">
                            <Columns>
                                <asp:BoundField DataField="shipno" HeaderText="Shipment No."></asp:BoundField>
                                <asp:BoundField DataField="Ordernum" HeaderText="Order No."></asp:BoundField>
                                <asp:BoundField DataField="ReceiptNum" HeaderText="Receipt No."></asp:BoundField>
                                <asp:BoundField DataField="Year" HeaderText="Year"></asp:BoundField>
                                <asp:BoundField DataField="Week" HeaderText="Week"></asp:BoundField>
                                <asp:BoundField DataField="Product_Name" HeaderText="Product Name"></asp:BoundField>
                                <asp:BoundField DataField="Tco" HeaderText="IRID"></asp:BoundField>
                                <asp:BoundField DataField="TCO_Name" HeaderText="IRName"></asp:BoundField>
                                <asp:BoundField DataField="countryname" HeaderText="Country"></asp:BoundField>
                                <asp:BoundField DataField="Remark" HeaderText="Remark"></asp:BoundField>
                                <asp:BoundField DataField="StatusDesc" HeaderText="Status"></asp:BoundField>
                                <asp:BoundField DataField="transdate" HeaderText="Date of Delivery"></asp:BoundField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
