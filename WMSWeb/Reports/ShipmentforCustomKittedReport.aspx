<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="ShipmentforCustomKittedReport.aspx.cs" Inherits="Reports_ShipmentforCustomKittedReport"
    Title="Shipment for Custom Kitted Product Report" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" runat="server" ContentPlaceHolderID="MainContent">
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
    <div class="Section1">
        Shipment for Custom Kitted Product Report</div>
    <div id="divNonprint">
        <%--        Trans ID.
        <asp:TextBox ID="txtTransNo" CssClass="xTextBox" runat="server"></asp:TextBox>--%>
        ShipNo.
        <asp:TextBox ID="txtShipNo" CssClass="xTextBox" runat="server"></asp:TextBox>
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
        <asp:Button ID="btnGo" Text="Search" CausesValidation="false" CssClass="xTextBox"
            runat="server" ToolTip="Search The PO list" OnClick="btnGo_Click" />&nbsp;
        <asp:Button ID="btnPrint" OnClientClick="javascript:printme();" ToolTip="Print PO List"
            Text="Print" CssClass="xTextBox" runat="server" />&nbsp;

        <script language="javascript" type="text/javascript">

            function printme() {
                document.getElementById("divNonprint").style.display = "none";
                window.print();
                document.getElementById("divNonprint").style.display = "inline";
                return false;
            }
        </script>

        <asp:Button ID="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox"
            runat="server" ToolTip="Export to Excel" OnClick="btnExport_Click" />
        <br />
        <br />
    </div>
    <asp:GridView ID="gvwCustomKitFGTrans" runat="server" DataKeyNames="SAPDocNo" AutoGenerateColumns="False"
        BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwCustomKitFGTrans_RowCreated"
        OnRowCommand="gvwCustomKitFGTrans_RowCommand" OnDataBound="gvwCustomKitFGTrans_DataBound"
        OnRowDataBound="gvwCustomKitFGTrans_RowDataBind">
        <RowStyle HorizontalAlign="center" />
        <Columns>
            <asp:TemplateField HeaderText="SNo">
                <ItemTemplate>
                    <strong>
                        <%# Container.DataItemIndex +1 %>
                    </strong>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Transaction Date" SortExpression="UpdatedDate">
                <ItemTemplate>
                    <asp:Label ID="lblTransDate" Text='<%# Eval("UpdatedDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="ShipNo" SortExpression="ShipNo">
                <ItemTemplate>
                    <asp:Label ID="lblShipNo" Text='<%# Eval("ShipNo") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="SAP Doc No" SortExpression="SAPDocNo">
                <ItemTemplate>
                    <asp:Label ID="lblSAPDocNo" Text='<%# Eval("SAPDocNo") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="SAP Delivery Order No" SortExpression="SAPDocNo">
                <ItemTemplate>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product Name" SortExpression="ProductDesc">
                <ItemTemplate>
                    <asp:Label ID="lblProductName" Text='<%# Eval("ProductDesc") + " - " + Eval("ProductID") %>'
                        runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Quantity" SortExpression="Quantity">
                <ItemTemplate>
                    <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <strong>Not Found.</strong>
        </EmptyDataTemplate>
    </asp:GridView>
    <br />
    <br />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cpFooter" runat="Server">
</asp:Content>
