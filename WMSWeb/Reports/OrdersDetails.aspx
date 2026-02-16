<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="OrdersDetails.aspx.cs" Inherits="QI.UI.Admin.Reports_Outgoing_DOs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
    <div class="Section1">
        Orders</div>
    <div id="divNonprint">
        QNDB Order No.
        <asp:TextBox ID="txtPONo" CssClass="xTextBox" runat="server"></asp:TextBox>
        Transaction No.
        <asp:TextBox ID="txtTransNo" CssClass="xTextBox" runat="server"></asp:TextBox>
        Process No
        <asp:TextBox ID="txtBatchNo" CssClass="xTextBox" runat="server"></asp:TextBox>
        <asp:DropDownList runat="server" ID="ddlPOType" CssClass="xTextBox">
            <asp:ListItem Value="">Search By ALL</asp:ListItem>
            <asp:ListItem Value="2">Normal SO</asp:ListItem>
            <asp:ListItem Value="14">Stock Transfer Out</asp:ListItem>
            <asp:ListItem Value="7">Rep Off pickup</asp:ListItem>
            <asp:ListItem Value="8">Stockiest Pickup</asp:ListItem>
            <asp:ListItem Value="1">Normal POs</asp:ListItem>
            <asp:ListItem Value="11">WMS POs</asp:ListItem>
            <asp:ListItem Value="25">Intercompany SO</asp:ListItem>
            <asp:ListItem Value="36">Non Estore</asp:ListItem>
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
        <asp:Button ID="btnGo" Text="Search" CausesValidation="false" CssClass="xTextBox"
            runat="server" ToolTip="Search Order list" OnClick="btnGo_Click" />&nbsp;
        <asp:Button ID="btnPrint" OnClientClick="javascript:printme();" ToolTip="Print Order List"
            Text="Print" CssClass="xTextBox" runat="server" />&nbsp;

        <script language="javascript" type="text/javascript">
 
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   return false;
 }
        </script>

        <asp:Button ID="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox"
            runat="server" ToolTip="Export to Excel" OnClick="btnExport_Click" />
        <br />
        <br />
    </div>
    <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" AutoGenerateColumns="False"
        BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated"
        OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
        OnRowDataBound="gvwOrderHeader_RowDataBind">
        <RowStyle HorizontalAlign="center" />
        <Columns>
            <asp:TemplateField HeaderText="SNo">
                <ItemTemplate>
                    <strong>
                        <%# Container.DataItemIndex +1 %>
                    </strong>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Tran No" SortExpression="OrderNo">
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderHeaderByOrderHeaderID.OrderNo") %>'
                        runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Order No" SortExpression="OrderNo">
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderHeaderByOrderHeaderID.QNDBOrderNo") %>'
                        runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Process No" SortExpression="ShipNo">
                <ItemTemplate>
                    <%#Eval("BatchNo")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Order Date" SortExpression="OrderDate">
                <ItemTemplate>
                    <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderHeaderByOrderHeaderID.OrderDate", "{0:d}") %>'
                        runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Order Type" SortExpression="OrderTypeID">
                <ItemTemplate>
                    <%#Eval("OrderHeaderByOrderHeaderID.OrderTypeBySubOrderTypeID.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="IRID/To Warehouse" SortExpression="CustomerReference">
                <ItemStyle HorizontalAlign="Left" />
                <ItemTemplate>
                    <%# Convert.ToInt32(Eval("OrderHeaderByOrderHeaderID.SubOrderType"))==Convert.ToInt32(QI.SubOrderType.StockTransferOut) ?  Eval("OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText") : "" %>
                    <%# Convert.ToInt32(Eval("OrderHeaderByOrderHeaderID.SubOrderType"))==Convert.ToInt32(QI.SubOrderType.StockTransferIn) ?  Eval("OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText") : "" %>
                    <%# Convert.ToInt32(Eval("OrderHeaderByOrderHeaderID.SubOrderType"))==Convert.ToInt32(QI.SubOrderType.SO) ?   Eval("OrderHeaderByOrderHeaderID.CustomerReference") : "" %>
                    <%# Convert.ToInt32(Eval("OrderHeaderByOrderHeaderID.SubOrderType"))==Convert.ToInt32(QI.SubOrderType.RepOfficeOutgoing) ?   Eval("OrderHeaderByOrderHeaderID.CustomerReference") : "" %>
                    <%# Convert.ToInt32(Eval("OrderHeaderByOrderHeaderID.SubOrderType"))==Convert.ToInt32(QI.SubOrderType.Stockiest) ?   Eval("OrderHeaderByOrderHeaderID.CustomerReference") : "" %>
                    <%# Convert.ToInt32(Eval("OrderHeaderByOrderHeaderID.SubOrderType"))==Convert.ToInt32(QI.SubOrderType.PO) ?   Eval("OrderHeaderByOrderHeaderID.SupplierBySupplierID.DefaultLookUpText") : "" %>
                    <%# Convert.ToInt32(Eval("OrderHeaderByOrderHeaderID.SubOrderType"))==Convert.ToInt32(QI.SubOrderType.WMS_PO) ?   Eval("OrderHeaderByOrderHeaderID.SupplierBySupplierID.DefaultLookUpText") : "" %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Combo?" SortExpression="IsBOM">
                <ItemTemplate>
                    <asp:CheckBox ID="chkIsBOM" Enabled="false" Checked='<%# Eval("OrderHeaderByOrderHeaderID.IsBOM") %>'
                        runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    <%#Eval("OrderHeaderByOrderHeaderID.OrderStatusByStatus.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product" SortExpression="SubProductSupplimentID">
                <ItemStyle HorizontalAlign="left" />
                <ItemTemplate>
                    <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product Code" SortExpression="SubProductSupplimentID">
                <ItemStyle HorizontalAlign="left" />
                <ItemTemplate>
                    <%#Eval("ProductSupplimentBySubProductSupplimentID.ProductID")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Qty" SortExpression="Quantity">
                <ItemTemplate>
                    <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server"></asp:Label>
                    <%#Eval("UnitOfMeasureBySUOM.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Combo Prod" SortExpression="ProductSupplimentID">
                <ItemStyle HorizontalAlign="left" />
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Combo Prod Code" SortExpression="SubProductSupplimentID">
                <ItemStyle HorizontalAlign="left" />
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="ShipNo" SortExpression="ShipNo">
                <ItemTemplate>
                    <%#Eval("ShipNo")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    <%#Eval("Status")%>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <strong>Not Found.</strong>
        </EmptyDataTemplate>
    </asp:GridView>
</asp:Content>
