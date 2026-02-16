<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="StockMovement.aspx.cs" Inherits="QI.UI.Admin.Admin_Inventory_StockMovement" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Stock Movement</div>
    <p>
    </p>
    <table cellpadding="2" cellspacing="0" border="0">
        <tr>
            <td>
                <asp:DropDownList onchange="flipflop(this.value);" ID="ddlProductSupplimentProductSupplimentIDList"
                    DataTextField="DefaultLookUpText" DataValueField="ProductID" EnableViewState="true"
                    runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                    <asp:ListItem Value="">Select Product (By Name)</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
                    runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />
            </td>
            <td>
                <asp:DropDownList onchange="flipflop(this.value);" ID="ddlProductCode" DataTextField="ProductID"
                    DataValueField="ProductID" EnableViewState="true" runat="server" CssClass="xTextBox"
                    AppendDataBoundItems="true">
                    <asp:ListItem Value="">Select Product (By Code)</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
                <asp:RequiredFieldValidator ID="rfvProduct" EnableClientScript="true" SetFocusOnError="true"
                    ControlToValidate="ddlProductCode" Display="None" ErrorMessage="Select a Product."
                    runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProduct" TargetControlID="rfvProduct"
                    HighlightCssClass="xError" />
                <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" SelectMethod="GetProductSuppliments"
                    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>
            </td>
            <td nowrap>
                From
                <asp:TextBox ID="txtFromDate" runat="server" Text='<%# Bind("OrderDate", "{0:d}") %>'
                    Columns="10" CssClass="xTextBox" />
                <asp:RequiredFieldValidator ID="rfvFromDate" EnableClientScript="true" SetFocusOnError="true"
                    ControlToValidate="txtFromDate" Display="None" ErrorMessage=" Enter Transaction Start Date"
                    runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWidth" TargetControlID="rfvFromDate"
                    HighlightCssClass="xError" />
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
                <asp:RequiredFieldValidator ID="rfvToDate" EnableClientScript="true" SetFocusOnError="true"
                    ControlToValidate="txtToDate" Display="None" ErrorMessage=" Enter Transaction End Date"
                    runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1"
                    TargetControlID="rfvToDate" HighlightCssClass="xError" />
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
                <asp:Button ID="btnGo" Text="Search" CausesValidation="true" CssClass="xTextBox"
                    runat="server" ToolTip="Search The Product Movement" OnClick="btnGo_Click" />
                <asp:Button ID="btnExport" Text="Export to Excel" CausesValidation="false" CssClass="xTextBox"
                    runat="server" ToolTip="Export The result to Excel" OnClick="btnExport_Click" />
            </td>
            <td>
            </td>
        </tr>
    </table>
    <asp:GridView ID="gvwStockMovement" runat="server" BorderWidth="0px" CellPadding="3"
        CellSpacing="1" CssClass="grid-view" OnDataBound="gvwUser_DataBound" OnRowCommand="gvwUser_RowCommand"
        OnRowCreated="gvwUser_RowCreated" OnRowDataBound="gvwStockMovement_RowDataBound">
        <EmptyDataTemplate>
            <strong>no stock movement to show.</strong>
        </EmptyDataTemplate>
    </asp:GridView>
    <%--<asp:GridView OnDataBound="gvwUser_DataBound" OnRowCommand="gvwUser_RowCommand" OnRowCreated="gvwUser_RowCreated"
        ID="gvwStockMovement" runat="server" BorderWidth="0px" CellPadding="3" CellSpacing="1"
        CssClass="grid-view" OnRowDataBound="gvwStockMovement_RowDataBound">
        <EmptyDataTemplate>
            <strong>No Stock Movement to show.</strong>
        </EmptyDataTemplate>
        <Columns>
            <asp:BoundField ItemStyle-HorizontalAlign="Center" HeaderText="Stock In/Out"></asp:BoundField>
        </Columns>
    </asp:GridView>--%>

    <script language="javascript" type="text/javascript">
        function flipflop(src) {

            document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
            document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value = src;
        }
    </script>

</asp:Content>
