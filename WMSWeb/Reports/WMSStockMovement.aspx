<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    EnableEventValidation="false" Async="true" Title="WMS Stock Movement" CodeFile="WMSStockMovement.aspx.cs"
    Inherits="Report_StockMovement" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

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
        function flipflop(src) {
            document.getElementById('<%= ddlProdName.ClientID %>').value = src;
            document.getElementById('<%= ddlProdCode.ClientID %>').value = src;
        }
    </script>

    <div class="Section1">
        WMS Stock Movement</div>
    <p>
    </p>
    <table cellpadding="2" cellspacing="2" border="0">
        <tr>
            <td>
                <asp:DropDownList ID="ddlProdName" runat="server" CssClass="xTextBox" EnableViewState="false"
                    onchange="flipflop(this.value);">
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="lseProdName" runat="server" TargetControlID="ddlProdName" />
                <%--<asp:DropDownList onchange="flipflop(this.value);" ID="ddlProductSupplimentProductSupplimentIDList"
                    DataTextField="DefaultLookUpText" DataValueField="ProductSupplimentID" EnableViewState="true"
                    runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                    <asp:ListItem Value="">Select Product (By Name)</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
                    runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />--%>
            </td>
            <td>
                <asp:DropDownList ID="ddlProdCode" runat="server" CssClass="xTextBox" EnableViewState="false"
                    onchange="flipflop(this.value);">
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="lseProdCode" runat="server" TargetControlID="ddlProdCode" />
                <asp:RequiredFieldValidator ID="rfvProduct" runat="server" EnableClientScript="true"
                    SetFocusOnError="true" ControlToValidate="ddlProdCode" Display="None" ErrorMessage="Select a Product."
                    ValidationGroup="Search"></asp:RequiredFieldValidator>
                <ajaxToolkit:ValidatorCalloutExtender ID="vrfvProduct" runat="server" TargetControlID="rfvProduct"
                    HighlightCssClass="xError" />
                <%--                <asp:DropDownList onchange="flipflop(this.value);" ID="ddlProductCode" DataTextField="ProductID"
                    DataValueField="ProductSupplimentID" EnableViewState="true" runat="server" CssClass="xTextBox"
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
                    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>--%>
            </td>
        </tr>
    </table>
    <br />
    <table cellpadding="2" cellspacing="2" border="0" width="100%">
        <tr>
            <td style="vertical-align: middle; white-space: nowrap">
                From
                <asp:TextBox ID="txtFromDate" runat="server" Columns="10" CssClass="xTextBox" />
                <asp:RequiredFieldValidator ID="rfvFromDate" EnableClientScript="true" SetFocusOnError="true"
                    ControlToValidate="txtFromDate" Display="None" ErrorMessage=" Enter Transaction Start Date"
                    runat="server" ValidationGroup="Search" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWidth" TargetControlID="rfvFromDate"
                    HighlightCssClass="xError" />
                <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false"
                    CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" PopupButtonID="imgOrderDate" />
                <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true"
                    ValidationExpression=".{1,20}$" ControlToValidate="txtFromDate" Display="None"
                    ErrorMessage=" Field is greater than 20 characters" runat="server" ValidationGroup="Search" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate"
                    HighlightCssClass="xError" />
                <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true"
                    Display="None" ControlToValidate="txtFromDate" Operator="DataTypeCheck" Type="Date"
                    ErrorMessage=" Please enter a valid Date datatype" runat="server" ValidationGroup="Search" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate"
                    HighlightCssClass="xError" />
                To
                <asp:TextBox ID="txtToDate" runat="server" Columns="10" CssClass="xTextBox" />
                <asp:RequiredFieldValidator ID="rfvToDate" EnableClientScript="true" SetFocusOnError="true"
                    ControlToValidate="txtToDate" Display="None" ErrorMessage=" Enter Transaction End Date"
                    runat="server" ValidationGroup="Search" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1"
                    TargetControlID="rfvToDate" HighlightCssClass="xError" />
                <asp:Image ID="imgShipmentDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                <ajaxToolkit:CalendarExtender ID="calShipmentDate" EnabledOnClient="true" EnableViewState="false"
                    CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" PopupButtonID="imgShipmentDate" />
                <asp:RegularExpressionValidator ID="revShipmentDate" EnableClientScript="true" SetFocusOnError="true"
                    ValidationExpression=".{1,20}$" ControlToValidate="txtToDate" Display="None"
                    ErrorMessage=" Field is greater than 20 characters" runat="server" ValidationGroup="Search" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipmentDate" TargetControlID="revShipmentDate"
                    HighlightCssClass="xError" />
                <asp:CompareValidator ID="cvShipmentDate" EnableClientScript="true" SetFocusOnError="true"
                    Display="None" ControlToValidate="txtToDate" Operator="DataTypeCheck" Type="Date"
                    ErrorMessage=" Please enter a valid Date datatype" runat="server" ValidationGroup="Search" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipmentDate" TargetControlID="cvShipmentDate"
                    HighlightCssClass="xError" />
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="xTextBox" ToolTip="Search The Product Movement"
                    OnClick="btnSearch_Click" ValidationGroup="Search" />
                <asp:Button ID="btnExport" runat="server" Text="Export to Excel" CausesValidation="false"
                    CssClass="xTextBox" ToolTip="Export The result to Excel" OnClick="btnExport_Click" />
            </td>
        </tr>
        <tr>
            <td>
            </td>
        </tr>
    </table>
    <asp:UpdateProgress ID="ugGrid" runat="server" AssociatedUpdatePanelID="udpSearch"
        DisplayAfter="0">
        <ProgressTemplate>
            <div>
                <img alt="" border="0" src="../Images/Global/ProgressIndicator.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel ID="udpSearch" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:GridView ID="gvwStockMovement" runat="server" CssClass="grid-view" OnRowDataBound="gvwStockMovement_RowDataBound"
                OnDataBound="gvwUser_DataBound" OnRowCommand="gvwUser_RowCommand" OnRowCreated="gvwUser_RowCreated"
                BorderWidth="0px" CellPadding="3" CellSpacing="1" AutoGenerateColumns="false">
                <Columns>
                    <asp:TemplateField HeaderText="S.No." ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <%# Container.DataItemIndex +1 %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Transaction Date">
                        <ItemTemplate>
                            <%# Eval("TransactionDate", "{0:d}")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="FullName" HeaderText="User" HeaderStyle-Wrap="false" />
                    <asp:BoundField DataField="TransactionNo" HeaderText="Transaction No" HeaderStyle-Wrap="false" />
                    <asp:BoundField DataField="ShipNo" HeaderText="Ship No" HeaderStyle-Wrap="false" />
                    <asp:BoundField DataField="ProductDesc" HeaderText="Product Desc" HeaderStyle-Wrap="false" />
                    <asp:BoundField DataField="ProductID" HeaderText="Product Code" HeaderStyle-Wrap="false" />
                    <asp:BoundField DataField="TransactionName" HeaderText="Transaction Name" HeaderStyle-Wrap="false" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" HeaderStyle-Wrap="false" />
                    <asp:BoundField DataField="FromLocation" HeaderText="From Location" HeaderStyle-Wrap="false" />
                    <asp:BoundField DataField="ToLocation" HeaderText="To Location" HeaderStyle-Wrap="false" />
                    <asp:TemplateField HeaderText="IsStockTake" HeaderStyle-Wrap="false">
                        <ItemTemplate>
                            <asp:CheckBox ID="ckbStockTake" runat="server" Enabled="false" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Remark" HeaderText="Remark" HeaderStyle-Wrap="false" />
                    <asp:BoundField DataField="OrderType" HeaderText="Order Type" HeaderStyle-Wrap="false" />
                    <asp:BoundField DataField="OrderNum" HeaderText="Order No" HeaderStyle-Wrap="false" />
                    <asp:BoundField DataField="ItemNo" HeaderText="Item No" HeaderStyle-Wrap="false" />
                </Columns>
                <EmptyDataTemplate>
                    <strong>No Stock Movement to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
            <asp:PostBackTrigger ControlID="btnExport" />
        </Triggers>
    </asp:UpdatePanel>
    <%--        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnGo" />
            <asp:PostBackTrigger ControlID="btnExport" />
        </Triggers>
    </asp:UpdatePanel>--%>
    <%--<ajaxToolkit:UpdatePanelAnimationExtender ID="updPanelSearchShipExt" runat="server"
        TargetControlID="updPanelSearchShip">
        <Animations>
                          <OnUpdating>
                                 <Sequence>
                                    <ScriptAction Script="parent.GetActionBlockerModelPopupON();" />
                                </Sequence>
                          </OnUpdating>
                          <OnUpdated>
                                 <Sequence>
                                    <ScriptAction Script="parent.GetActionBlockerModelPopupOFF();" />
                                </Sequence>
                           </OnUpdated>
        </Animations>
    </ajaxToolkit:UpdatePanelAnimationExtender>--%>
</asp:Content>
