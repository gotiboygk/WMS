<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="ProductStats.aspx.cs" Inherits="QI.UI.Admin.Admin_ProductSuppliment_Current_stock" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Product Statistics</div>
    <asp:DropDownList ID="ddlProductSupplimentProductSupplimentIDList" onchange="flipflop(this.value);"
        DataTextField="DefaultLookUpText" DataValueField="ProductSupplimentID" AutoPostBack="False"
        EnableViewState="true" runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
        <asp:ListItem Value="">All Products(By Name)</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
        runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />
    <asp:DropDownList ID="ddlProductCode" DataTextField="ProductID" DataValueField="ProductSupplimentID"
        onchange="javascript:flipflop(this.value);" EnableViewState="true" runat="server"
        CssClass="xTextBox" AppendDataBoundItems="true">
        <asp:ListItem Value="">All Products(By Code)</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
    &nbsp;
    <br />
    <br />
    Batch No
    <asp:TextBox ID="txtBatchNo" runat="server"></asp:TextBox>
    <asp:DropDownList ID="ddlBatchNo" runat="server">
        <asp:ListItem Value="">Select Here</asp:ListItem>
    </asp:DropDownList>
    &nbsp; Lot No
    <asp:TextBox ID="txtLotNo" runat="server"></asp:TextBox>
    <asp:DropDownList ID="ddlLotNo" runat="server">
        <asp:ListItem Value="">Select Here</asp:ListItem>
    </asp:DropDownList>
    &nbsp;
    <asp:Button ID="btnAdd" Text="Search" CausesValidation="false" CssClass="xTextBox"
        runat="server" ToolTip="Search" OnClick="btnAdd_Click" />
    &nbsp;
    <asp:Button ID="btnShowALlSearch" Text="Search (No ISM)" CausesValidation="false"
        CssClass="xTextBox" runat="server" ToolTip="Search" OnClick="btnAdd_Click" />
    &nbsp;
    <asp:Button ID="btnShowAll" Text="Show All Stock (No ISM)" CausesValidation="false"
        CssClass="xTextBox" runat="server" ToolTip="Shows only available stock without ISM stock."
        OnClick="btnShowAll_Click" />
    &nbsp;
    <asp:Button ID="btnExport" Text="Export to Excel" CausesValidation="false" CssClass="xTextBox"
        runat="server" ToolTip="Exports to Excel format" OnClick="btnExport_Click" />
    <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" SelectMethod="GetProductSuppliments"
        TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>

    <script language="javascript" type="text/javascript">
        function flipflop(src) {
            document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value = src;
            document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
        }
    </script>

    <br />
    <br />
    <asp:GridView ID="gvwProductSuppliment" runat="server" CssClass="grid-view" OnDataBound="gvwProductSuppliment_DataBound"
        OnRowCommand="gvwProductSuppliment_RowCommand" OnRowCreated="gvwProductSuppliment_RowCreated"
        EnableViewState="true" CellSpacing="1" CellPadding="3" BorderWidth="0px" AutoGenerateColumns="False"
        DataKeyNames="ProductSupplimentID" OnRowDataBound="gvwProductSuppliment_RowDataBound">
        <Columns>
            <asp:TemplateField HeaderText="SNo.">
                <ItemTemplate>
                    <asp:Label ID="lblSNo" runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="ProdCode" SortExpression="ProductID">
                <ItemTemplate>
                    <asp:Label ID="lblProductID" Text='<%# Bind("ProductID") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="ProdDesc" SortExpression="ProductID">
                <ItemTemplate>
                    <%# Eval("ProductName") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Category" SortExpression="CategoryID">
                <ItemTemplate>
                    <%#Eval("CategoryByCategoryID.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product Type" SortExpression="ProductTypeID">
                <ItemTemplate>
                    <%#Eval("ProductTypeByProductTypeID.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Class Of Good" SortExpression="ClassID">
                <ItemTemplate>
                    <%#Eval("ClassOfGoodByClassID.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Current Stock">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblStock" Text="Label"></asp:Label>
                    (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="S/T In Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedStockINTR"></asp:Label>
                    (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Unloaded Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedStockUnload"></asp:Label>
                    (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="QC Zone Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedStockQC"></asp:Label>
                    (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="SubContract Qty<br>include in<br>Unloaded Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedSubContract"></asp:Label>
                    (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="SO Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedStockOG"></asp:Label>
                    (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="S/T Out Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedStockST"></asp:Label>
                    (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Cust. pIck Hold Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblCustPick"></asp:Label>
                    (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Total WMS Stock">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblTotalStock" Text="Label"></asp:Label>
                    (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>
            </asp:TemplateField>
            <%--<asp:TemplateField  HeaderText="Total ISM Stock">
                <HeaderTemplate>
                    ISM Stock
                </HeaderTemplate>
                <ItemTemplate>
                         <asp:Label Text="0" ID="lblISM" runat="server" ></asp:Label>  (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>               
            </asp:TemplateField>--%>
            <asp:TemplateField HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    <asp:Label ID="lblStatus" Text='<%#  ((QI.AccountStatus)Convert.ToInt32(Eval("Status"))).ToString() %>'
                        runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <strong>No record found for the selected product.</strong></EmptyDataTemplate>
    </asp:GridView>
    <br />
    <br />
    <asp:GridView ID="gvExport" runat="server" CssClass="grid-view" EnableViewState="false"
        AutoGenerateColumns="False" OnRowDataBound="gvExport_RowDataBound">
        <Columns>
            <asp:TemplateField HeaderText="SNo.">
                <ItemTemplate>
                    <%# Container.DataItemIndex + 1%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="ProductID" HeaderText="ProdCode" />
            <asp:BoundField DataField="ProductName" HeaderText="ProdDesc" />
            <asp:TemplateField HeaderText="Category" SortExpression="CategoryID">
                <ItemTemplate>
                    <%#Eval("CategoryByCategoryID.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product Type" SortExpression="ProductTypeID">
                <ItemTemplate>
                    <%#Eval("ProductTypeByProductTypeID.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Class Of Good" SortExpression="ClassID">
                <ItemTemplate>
                    <%#Eval("ClassOfGoodByClassID.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Current Stock">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblStock" Text="Label"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="S/T In Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedStockINTR"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Unloaded Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedStockUnload"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="QC Zone Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedStockQC"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="SubContract Qty<br>include in<br>Unloaded Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedSubContract"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="SO Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedStockOG"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="S/T Out Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedStockST"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Cust. pIck Hold Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblCustPick"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Total WMS Stock">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblTotalStock" Text="Label"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    <asp:Label ID="lblStatus" Text='<%#  ((QI.AccountStatus)Convert.ToInt32(Eval("Status"))).ToString() %>'
                        runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
