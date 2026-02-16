<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    Async="true" CodeFile="StockTransactionReportFin.aspx.cs" Inherits="Reports_StockTransactionReport"
    Title="Stock Movement Report For Finance" %>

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
        Stock Movement Report For Finance</div>
    <div id="divNonprint">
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
        <br />
        <br />
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="xTextBox" ToolTip="Search Order list"
            OnClick="btnSearch_Click" />&nbsp;
        &nbsp;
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
                    <asp:BoundField DataField="Warehouse" HeaderText="SLOC" />
                    <asp:TemplateField HeaderText="Date">
                        <ItemTemplate>
                            <%# Eval("TransDate", "{0:d}")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Timestamp">
                        <ItemTemplate>
                            <%# Eval("TransDate", "{0:T}")%>
                        </ItemTemplate>
                    </asp:TemplateField>                    
                    <asp:BoundField DataField="ProdCode" HeaderText="Product Code" />
                    <asp:BoundField DataField="ProdName" HeaderText="Product Name" />
                    <asp:BoundField DataField="OrderType" HeaderText="Transaction Type" />
                    <asp:BoundField DataField="TransNo" HeaderText="Transaction Number" />
                    <asp:BoundField DataField="DocReference" HeaderText="Document Number" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />                   
                </Columns>
                <EmptyDataTemplate>
                    <strong>No record(s) is found!</strong>
                </EmptyDataTemplate>
            </asp:GridView>
            
            
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cpFooter" runat="Server">
</asp:Content>
