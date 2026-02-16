<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_BOM_Default" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Bill of Material</div>
    <%--<asp:Button ID="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox"
        runat="server" ToolTip="Add New BOM" OnClick="btnAdd_Click" />--%>
    <p>
    </p>
    <asp:Literal runat="server" ID="lblPageSizePicker">Items per page:</asp:Literal>
    <asp:DropDownList ID="ddlItemsPerPage" runat="server" CssClass="xTextBox" AutoPostBack="True"
        OnSelectedIndexChanged="ddlItemsPerPage_SelectedIndexChanged">
        <asp:ListItem Value="5">5</asp:ListItem>
        <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
        <asp:ListItem Value="25">25</asp:ListItem>
        <asp:ListItem Value="50">50</asp:ListItem>
        <asp:ListItem Value="100">100</asp:ListItem>
    </asp:DropDownList>
    <asp:DropDownList ID="ddlProductSupplimentProductSupplimentIDList" onchange="flipflop(this.value);"
        DataTextField="DefaultLookUpText" DataValueField="ProductSupplimentID" AutoPostBack="True"
        EnableViewState="true" runat="server" CssClass="xTextBox" OnSelectedIndexChanged="ddlProductSupplimentProductSupplimentIDList_SelectedIndexChanged"
        AppendDataBoundItems="true">
        <asp:ListItem Value="0">All Products (By Name)</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
        runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />
    <%--<asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
    SelectMethod="GetProductSuppliments"
    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>--%>
    <asp:DropDownList ID="ddlProductCode" onchange="flipflop(this.value);setTimeout('__doPostBack(\'ctl00$MainContent$ddlProductSupplimentProductSupplimentIDList\',\'\')', 0)"
        DataTextField="ProductID" DataValueField="ProductSupplimentID" EnableViewState="true"
        AppendDataBoundItems="true" runat="server" CssClass="xTextBox">
        <asp:ListItem Value="0">All Products (By Code)</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
    <%-- <asp:Button ID="btnSearch"   OnClientClick="javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;"  Text="Select Product" runat="server" />&nbsp;
--%>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:GridView ID="gvwBOM" runat="server" DataKeyNames="ProductID" AutoGenerateColumns="False"
                DataSourceID="objBOM" AllowPaging="True" AllowSorting="True" BorderWidth="0px"
                CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwBOM_RowCreated"
                OnRowCommand="gvwBOM_RowCommand" OnDataBound="gvwBOM_DataBound" OnRowDataBound="gvwBOM_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnUpdate" Visible='<%# this.IsInRole(QI.Modules.Bill_of_Material, QI.AccessLevel.UpdateAccess) %>'
                                CommandName="Edit" Text="View" CssClass="xTextBox" runat="server" />
                            <asp:Button ID="btnDelete" Visible="false" OnClientClick="return window.confirm('Are you sure you want to delete the specified BOM Structure?');"
                                CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                            <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox"
                                runat="server" />
                            <asp:Button ID="btnCancel" Visible="false" CausesValidation="false" CommandName="Cancel"
                                Text="Cancel" CssClass="xTextBox" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="BOM Product" SortExpression="AssemblyID">
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblProduct" Text='<%# Eval("DefaultLookUpText")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="BOM Product Code">
                        <ItemTemplate>
                            <%# Eval("ProductSupplimentByProductID.ProductID")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <strong>No B O M to show.</strong></EmptyDataTemplate>
            </asp:GridView>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ddlProductSupplimentProductSupplimentIDList" />
            <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" alt="" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:Button ID="btnRefresh" Style="display: none;" runat="server" CausesValidation="false"
        CssClass="xTextBox" Text="Refresh" OnClick="btnRefresh_Click" />

    <script language="javascript" type="text/javascript">
        function RefreshProd() {
            document.getElementById("ctl00_MainContent_btnRefresh").click();
        }
        function disableButtonOnClick(oButton, sButtonText, sCssClass) {
            oButton.disabled = true;
        }
    </script>

    <asp:ObjectDataSource ID="objBOM" runat="server" InsertMethod="InsertBOM" UpdateMethod="UpdateBOM"
        DeleteMethod="DeleteBOM" SelectMethod="GetBOMs" SelectCountMethod="GetBOMsCount"
        OldValuesParameterFormatString="{0}" EnablePaging="true" SortParameterName="sortExpression"
        TypeName="QI.BLL.WMS.BOM">
        <DeleteParameters>
            <asp:Parameter Name="productID" Type="Int64" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="productID" Type="Int64" />
            <asp:Parameter Name="assemblyID" Type="Int64" />
            <asp:Parameter Name="qty" Type="Int32" />
            <asp:Parameter Name="level" Type="Int32" />
            <asp:Parameter Name="path" Type="String" />
        </UpdateParameters>
    </asp:ObjectDataSource>

    <script language="javascript" type="text/javascript">
        function flipflop(src) {
            document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
            document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value = src;
        }
  
    </script>

</asp:Content>
