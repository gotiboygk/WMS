<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    Async="true" CodeFile="StockTransactionReport.aspx.cs" Inherits="Reports_StockTransactionReport"
    Title="SOMS Transaction Report" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginRequestHandler)
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler)
        function beginRequestHandler() {
            var btnSearch = document.getElementById('<%= btnSearch.ClientID %>');
            btnSearch.disabled = true;

            var updateProgress1 = $get('<%= ugGrid.ClientID %>');
            updateProgress1.style.display = '';
        }
        function endRequestHandler() {
            var btnSearch = document.getElementById('<%= btnSearch.ClientID %>');
            btnSearch.disabled = false;

            var updateProgress1 = $get('<%= ugGrid.ClientID %>');
            updateProgress1.style.display = (updateProgress1.style.display == '') ? 'none' : '';
        }
    </script>

    <div class="Section1">
        Stocks Transaction Report</div>
    <div id="divNonprint">
        Order No.
        <asp:TextBox ID="txtOrderNo" CssClass="xTextBox" runat="server" MaxLength="30"></asp:TextBox>
        Trans No.
        <asp:TextBox ID="txtTranNo" CssClass="xTextBox" runat="server" MaxLength="30"></asp:TextBox>
        Ship No.
        <asp:TextBox ID="txtShipNo" CssClass="xTextBox" runat="server" MaxLength="18"></asp:TextBox>
        <br />
        <br />
        Product
        <asp:DropDownList ID="ddlProduct" runat="server" CssClass="xTextBox" DataTextField="ProdCodeName"
            DataValueField="ProdSuppID">
        </asp:DropDownList>
        <ajaxToolkit:ListSearchExtender ID="lseProduct" runat="server" TargetControlID="ddlProduct"
            QueryPattern="Contains" />
        <br />
        <br />
        From
        <asp:TextBox ID="txtFromDate" runat="server" Columns="10" CssClass="xTextBox" />
        <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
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
        To
        <asp:TextBox ID="txtToDate" runat="server" Columns="10" CssClass="xTextBox" />
        <asp:Image ID="imgShipmentDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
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
        <br />
        <br />
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="xTextBox" ToolTip="Search Order list"
            OnClick="btnSearch_Click" />&nbsp;
        <asp:Button ID="btnPrint" runat="server" OnClientClick="javascript:printme();" ToolTip="Print Order List"
            Text="Print" CssClass="xTextBox" />&nbsp;
        <asp:Button ID="btnExport" runat="server" Text="Export To Excel" CausesValidation="false"
            CssClass="xTextBox" ToolTip="Export to Excel" OnClick="btnExport_Click" />
        <br />
        <br />
    </div>
    <asp:UpdateProgress ID="ugGrid" runat="server" AssociatedUpdatePanelID="udpMain"
        DisplayAfter="0">
        <ProgressTemplate>
            <div>
                <img alt="" border="0" src="../Images/Global/ProgressIndicator.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel ID="udpMain" runat="server">
        <ContentTemplate>
            <asp:GridView ID="gvStockTransaction" runat="server" AllowPaging="true" AllowSorting="false"
                AutoGenerateColumns="false" BorderWidth="0px" CellPadding="3" CellSpacing="1"
                CssClass="grid-view" OnPageIndexChanging="gvStockTransaction_PageIndexChanging"
                OnRowCreated="gvStockTransaction_RowCreated" OnRowCommand="gvStockTransaction_RowCommand"
                OnDataBound="gvStockTransaction_DataBound" OnRowDataBound="gvStockTransaction_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Transaction Date">
                        <ItemTemplate>
                            <%# Eval("TransDate", "{0:d}")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="TransName" HeaderText="Transaction Type" />
                    <asp:BoundField DataField="OrderType" HeaderText="Order Type" />
                    <asp:BoundField DataField="OrderNo" HeaderText="Order No" />
                    <asp:BoundField DataField="TransNo" HeaderText="Transaction No" />
                    <asp:BoundField DataField="Shipno" HeaderText="ShipNo" />
                    <asp:BoundField DataField="ProdCode" HeaderText="Product Code" />
                    <asp:BoundField DataField="ProdName" HeaderText="Product Name" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                    <asp:BoundField DataField="UpdatedBy" HeaderText="Updated By" />
                </Columns>
            </asp:GridView>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cpFooter" runat="Server">
</asp:Content>
