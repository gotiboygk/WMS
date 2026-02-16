<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="SOPackingView.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_SO_packing_View" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Sales Order Details</div>
    <p>
    </p>
    <div id="divNonprint">
        <asp:Button ID="btnClose" OnClientClick="parent.CloseParentModelPopup();" Text="Close"
            CssClass="xTextBox" runat="server" />
    </div>
    <strong>&nbsp; SO Header:</strong>
    <br />
    <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" AutoGenerateColumns="False"
        DataSourceID="objOrderHeader" BorderWidth="0px" CellPadding="3" CellSpacing="1"
        CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated" OnRowCommand="gvwOrderHeader_RowCommand"
        OnDataBound="gvwOrderHeader_DataBound">
        <RowStyle HorizontalAlign="center" />
        <Columns>
            <asp:TemplateField HeaderText="Order No" SortExpression="OrderNo">
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderNo") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Recieved Date" SortExpression="OrderDate">
                <ItemTemplate>
                    <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Order Type" SortExpression="OrderTypeID">
                <ItemTemplate>
                    <%#Eval("OrderTypeBySubOrderTypeID.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Combo Prod" SortExpression="IsBOM">
                <ItemTemplate>
                    <asp:CheckBox ID="chkIsBOM" Enabled="false" Checked='<%# Eval("IsBOM") %>' runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    <%#Eval("OrderStatusByStatus.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    <asp:ObjectDataSource ID="objOrderHeader" runat="server" SelectMethod="GetOrderHeaderByID"
        TypeName="QI.BLL.WMS.OrderHeader">
        <SelectParameters>
            <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" Type="Int64" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <p>
    </p>
    <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" AutoGenerateColumns="False"
        DataSourceID="objOrderLine" BorderWidth="0px" CellPadding="3" CellSpacing="1"
        CssClass="grid-view" OnRowCreated="gvwOrderLine_RowCreated" OnRowCommand="gvwOrderLine_RowCommand"
        OnDataBound="gvwOrderLine_DataBound">
        <Columns>
            <asp:TemplateField HeaderText="Order No">
                <ItemTemplate>
                    <%# Eval("OrderHeaderByOrderHeaderID.OrderNo")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Ship No" SortExpression="Quantity">
                <ItemTemplate>
                    <%# Eval("ShipNo") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product" SortExpression="SubProductSupplimentID">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                    <asp:HiddenField ID="hdnProdID" Value='<%# Eval("SubProductSupplimentID") %>' runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Qty" SortExpression="Quantity">
                <ItemTemplate>
                    <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText=" combo Prod" SortExpression="ProductSupplimentID">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Item No" SortExpression="Quantity">
                <ItemTemplate>
                    <%# Eval("PutAwayQuantity") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="UOM" SortExpression="SUOM">
                <ItemTemplate>
                    <%#Eval("UnitOfMeasureBySUOM.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    <asp:Label ID="lblStatus" Text='<%# Eval("Status") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <strong>No Goods to show.</strong>
        </EmptyDataTemplate>
    </asp:GridView>
    <asp:ObjectDataSource ID="objOrderLine" runat="server" SelectMethod="GetOrderLinesOrderHeaderID"
        TypeName="QI.BLL.WMS.OrderLine">
        <SelectParameters>
            <asp:QueryStringParameter QueryStringField="vikatakavi" Name="orderHeaderID" Type="Int64" />
        </SelectParameters>
    </asp:ObjectDataSource>
</asp:Content>
