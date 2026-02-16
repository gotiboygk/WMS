<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    Async="true" CodeFile="OrdersDetailN.aspx.cs" Inherits="Reports_OrdersDetailN"
    Title="Orders" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javaScript" type="text/javascript">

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
        function VSearch() {
            var validated = Page_ClientValidate("VSearch");
            return validated;
        }
        function printme() {
            document.getElementById("divNonprint").style.display = "none";
            window.print();
            document.getElementById("divNonprint").style.display = "inline";
            return false;
        }
    </script>

    <div class="Section1">
        Orders</div>
    <div id="divNonprint">
        QNDB Order No.
        <asp:TextBox ID="txtOrderNo" CssClass="xTextBox" runat="server" MaxLength="30"></asp:TextBox>
        Transaction No.
        <asp:TextBox ID="txtTransNo" CssClass="xTextBox" runat="server" MaxLength="30"></asp:TextBox>
        Process No
        <asp:TextBox ID="txtBatchNo" CssClass="xTextBox" runat="server" MaxLength="255"></asp:TextBox>
        Ship No.
        <asp:TextBox ID="txtShipNo" CssClass="xTextBox" runat="server" MaxLength="18"></asp:TextBox>
        IRID
        <asp:TextBox ID="txtIRID" CssClass="xTextBox" runat="server" MaxLength="8"></asp:TextBox>
        <br />
        <asp:DropDownList ID="ddlPOType" runat="server" CssClass="xTextBox">
            <asp:ListItem Value="">Search By ALL</asp:ListItem>
            <asp:ListItem Value="2">Normal SO</asp:ListItem>
            <asp:ListItem Value="14">Stock Transfer Out</asp:ListItem>
            <asp:ListItem Value="7">Rep Off pickup</asp:ListItem>
            <asp:ListItem Value="8">Stockiest Pickup</asp:ListItem>
            <asp:ListItem Value="1">Normal POs</asp:ListItem>
            <asp:ListItem Value="11">WMS POs</asp:ListItem>
            <asp:ListItem Value="17">SubContract POs</asp:ListItem>
            <asp:ListItem Value="18">Return POs</asp:ListItem>
            <asp:ListItem Value="19">Stock Receive W/O Refs</asp:ListItem>
            <asp:ListItem Value="20">Stock_Scrapping</asp:ListItem>
            <asp:ListItem Value="22">Free Of Charge</asp:ListItem>
            <asp:ListItem Value="24">Employee Order SO</asp:ListItem>
            <asp:ListItem Value="25">Intercompany SO</asp:ListItem>
            <asp:ListItem Value="36">Non Estore SO</asp:ListItem>
            <asp:ListItem Value="38">Lost In Transit</asp:ListItem>
        </asp:DropDownList>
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
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="xTextBox" ToolTip="Search Order list"
            OnClick="btnSearch_Click" />&nbsp;
        <asp:Button ID="btnPrint" runat="server" OnClientClick="javascript:printme();" ToolTip="Print Order List"
            Text="Print" CssClass="xTextBox" />&nbsp;
        <asp:Button ID="btnExport" runat="server" Text="Export To Excel" CausesValidation="false"
            CssClass="xTextBox" ToolTip="Export to Excel" OnClick="btnExport_Click" />
        <br />
        <br />
    </div>
    <div>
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
                <asp:GridView ID="gvGrid" runat="server" AllowPaging="true" PageSize="50" AutoGenerateColumns="false"
                    BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnDataBound="gvGrid_DataBound"
                    OnRowCommand="gvGrid_RowCommand" OnRowCreated="gvGrid_RowCreated" OnPageIndexChanging="gvGrid_PageIndexChanging"
                    OnRowDataBound="gvGrid_RowDataBound" EnableViewState="false">
                    <RowStyle HorizontalAlign="center" Wrap="false" />
                    <Columns>
                        <asp:TemplateField HeaderText="SNo">
                            <ItemTemplate>
                                <strong>
                                    <%# Container.DataItemIndex +1 %>
                                </strong>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="OrderNo" HeaderText="Transaction No" />
                        <asp:BoundField DataField="QNDBOrderNo" HeaderText="Order No" />    
                        <asp:BoundField DataField="PONo" HeaderText="PO No" />
                        <asp:BoundField DataField="ItemNo" HeaderText="Item No" />                    
                        <asp:BoundField DataField="DocReference" HeaderText="Document Ref." />
                        <asp:BoundField DataField="BatchNo" HeaderText="Process No" />
                        <asp:BoundField DataField="OrderDate" HeaderText="OrderDate" DataFormatString="{0:d}" />
                        <asp:TemplateField HeaderText="Order Type">
                            <ItemTemplate>
                                <asp:Label ID="lblOrderType" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="IRID" HeaderText="IRID / Warehouse" />
                        <asp:CheckBoxField DataField="IsBOM" HeaderText="Combo" />
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <asp:Label ID="lblLineStatus" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="ProdDesc" HeaderText="Product" />
                        <asp:BoundField DataField="ProdCode" HeaderText="Product Code" />
                        <asp:BoundField DataField="Qty" HeaderText="Qty" />
                        <asp:BoundField DataField="SProdDesc" HeaderText="Combo Prod" />
                        <asp:BoundField DataField="SProdCode" HeaderText="Combo Prod Code" />
                        <asp:BoundField DataField="ShipNo" HeaderText="Ship No" />
                        <%-- <asp:BoundField DataField="LineStatus" HeaderText="Status" />--%>
                        <asp:TemplateField HeaderText="Deleted in SAP">
                            <ItemTemplate>
                                <asp:Label ID="lblIsDelete" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>                        
                        <asp:BoundField DataField="LineItem" HeaderText="Line Item" />
                    </Columns>
                    <EmptyDataTemplate>
                        No Record(s) Found.
                    </EmptyDataTemplate>
                </asp:GridView>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="gvGrid" EventName="PageIndexChanging" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>
