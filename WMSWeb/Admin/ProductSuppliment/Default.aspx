<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_ProductSuppliment_Default" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Product Supplement</div>
    <%--<asp:Button ID="btnAdd" Text="Add New" Visible="true" CausesValidation="false" CssClass="xTextBox"
        runat="server" ToolTip="Add New ProductSuppliment" OnClick="btnAdd_Click" />--%>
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
    <asp:DropDownList ID="ddlCategoryCategoryIDList" DataSourceID="objCategoryList" DataTextField="DefaultLookUpText"
        DataValueField="CategoryID" AutoPostBack="True" EnableViewState="true" runat="server"
        CssClass="xTextBox" OnSelectedIndexChanged="ddlCategoryCategoryIDList_SelectedIndexChanged"
        AppendDataBoundItems="true">
        <asp:ListItem Value="0">All Category</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseCategoryCategoryIDList" runat="server" TargetControlID="ddlCategoryCategoryIDList" />
    <asp:ObjectDataSource ID="objCategoryList" runat="server" SelectMethod="GetCategories"
        TypeName="QI.BLL.WMS.Category"></asp:ObjectDataSource>
    <asp:DropDownList ID="ddlClassOfGoodClassIDList" DataSourceID="objClassOfGoodList"
        DataTextField="DefaultLookUpText" DataValueField="ClassID" AutoPostBack="True"
        EnableViewState="true" runat="server" CssClass="xTextBox" OnSelectedIndexChanged="ddlClassOfGoodClassIDList_SelectedIndexChanged"
        AppendDataBoundItems="true">
        <asp:ListItem Value="0">All ClassOfGood</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseClassOfGoodClassIDList" runat="server" TargetControlID="ddlClassOfGoodClassIDList" />
    <asp:ObjectDataSource ID="objClassOfGoodList" runat="server" SelectMethod="GetClassOfGoods"
        TypeName="QI.BLL.WMS.ClassOfGood"></asp:ObjectDataSource>
    <asp:DropDownList ID="ddlProductTypeProductTypeIdList" DataSourceID="objProductTypeList"
        DataTextField="DefaultLookUpText" DataValueField="ProductTypeId" AutoPostBack="True"
        EnableViewState="true" runat="server" CssClass="xTextBox" OnSelectedIndexChanged="ddlProductTypeProductTypeIdList_SelectedIndexChanged"
        AppendDataBoundItems="true">
        <asp:ListItem Value="0">All ProductType</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseProductTypeProductTypeIdList" runat="server"
        TargetControlID="ddlProductTypeProductTypeIdList" />
    <asp:ObjectDataSource ID="objProductTypeList" runat="server" SelectMethod="GetProductTypes"
        TypeName="QI.BLL.WMS.ProductType"></asp:ObjectDataSource>
    <asp:DropDownList ID="ddlValidCountryCountryCodeList" DataSourceID="objValidCountryList"
        DataTextField="DefaultLookUpText" DataValueField="CountryCode" AutoPostBack="True"
        EnableViewState="true" runat="server" CssClass="xTextBox" OnSelectedIndexChanged="ddlValidCountryCountryCodeList_SelectedIndexChanged"
        AppendDataBoundItems="true">
        <asp:ListItem Value="0">All Countries</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseValidCountryCountryCodeList" runat="server"
        TargetControlID="ddlValidCountryCountryCodeList" />
    <asp:ObjectDataSource ID="objValidCountryList" runat="server" SelectMethod="GetValidCountries"
        TypeName="QI.BLL.Inventory.ValidCountry"></asp:ObjectDataSource>
    <br />
    <br />
    <br />
    <asp:DropDownList ID="ddlProductSupplimentProductSupplimentIDList" DataTextField="DefaultLookUpText"
        DataValueField="ProductSupplimentID" AutoPostBack="True" EnableViewState="true"
        runat="server" CssClass="xTextBox" OnSelectedIndexChanged="ddlProductSupplimentProductSupplimentIDList_SelectedIndexChanged"
        AppendDataBoundItems="true">
        <asp:ListItem Value="0">All Products (By Name)</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
        runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />
    <asp:DropDownList ID="ddlProductCode" DataTextField="ProductID" DataValueField="ProductSupplimentID"
        EnableViewState="true" runat="server" CssClass="xTextBox" onchange="javascript:flipflop(this.value);setTimeout('__doPostBack(\'ctl00$MainContent$ddlProductSupplimentProductSupplimentIDList\',\'\')', 0)"
        AppendDataBoundItems="true">
        <asp:ListItem Value="0">All Products (By Code)</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
    <%--<asp:Button ID="btnSearch"   OnClientClick="javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;"  Text="Select Product" runat="server" />&nbsp;
--%>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:GridView ID="gvwProductSuppliment" runat="server" DataKeyNames="ProductSupplimentID"
                AutoGenerateColumns="False" DataSourceID="objProductSuppliment" AllowPaging="True"
                AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view"
                OnRowCreated="gvwProductSuppliment_RowCreated" OnRowCommand="gvwProductSuppliment_RowCommand"
                OnDataBound="gvwProductSuppliment_DataBound">
                <RowStyle VerticalAlign="Top" />
                <Columns>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnUpdate" CommandName="Edit" Text="View" CssClass="xTextBox" runat="server" /><br />
                            <asp:Button ID="btnDelete" Visible="false" OnClientClick="return window.confirm('Are you sure you want to delete the specified WMS_ProductSuppliment?');"
                                CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                            <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox"
                                runat="server" /><br />
                            <asp:Button ID="btnCancel" Visible="false" CausesValidation="false" CommandName="Cancel"
                                Text="Cancel" CssClass="xTextBox" runat="server" /><br />
                            <%--                            <asp:Button ID="btnStockMovement" Visible='<%# this.IsInRole(QI.Modules.Stock_Movement, QI.AccessLevel.ReadAccess) %>'
                                OnClientClick='<%# String.Format(@"javascript:parent.DeletAndCreateTab(""Stock Movement"",""Inventory/StockMovement.aspx?vikatakavi={0}"");", Eval("ProductID").ToString()) %>'
                                Text="Stock Movement" CssClass="xTextBox" runat="server" />--%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product I D" SortExpression="ProductID">
                        <ItemTemplate>
                            <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                                <%#Eval("ProductID")%>
                            </a>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtProductID" ReadOnly="false" Text='<%# Bind("ProductID") %>' Columns="25"
                                Rows="2" TextMode="MultiLine" MaxLength="13" CssClass="xTextBox" runat="server" />
                            <asp:RegularExpressionValidator ID="revProductID" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,13}$" ControlToValidate="txtProductID" Display="None"
                                ErrorMessage=" Field is greater than 13 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevProductID" TargetControlID="revProductID"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvProductID" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtProductID" Operator="DataTypeCheck" Type="String"
                                ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvProductID" TargetControlID="cvProductID"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product Name" SortExpression="ProductID">
                        <ItemTemplate>
                            <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                                <%#Eval("ProductName")%>
                            </a>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product Image">
                        <ItemTemplate>
                            <asp:Image Width="100" Height="100" ImageUrl='<%# @"~\ImageFetch.ashx?vikatakavi=" + Eval("ProductSupplimentID").ToString() %>'
                                ID="pImage" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Category (CategoryID)" SortExpression="CategoryID">
                        <ItemTemplate>
                            <%#Eval("CategoryByCategoryID.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditCategoryCategoryIDList" DataSourceID="objCategoryList"
                                DataTextField="DefaultLookUpText" DataValueField="CategoryID" EnableViewState="true"
                                SelectedValue='<%# Bind("CategoryID") %>' runat="server" CssClass="xTextBox"
                                AppendDataBoundItems="true">
                                <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseCategoryCategoryIDList" PromptCssClass="ListSearchExtenderPrompt"
                                QueryTimeout="2000" runat="server" TargetControlID="ddlEditCategoryCategoryIDList" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="ProductType (ProductTypeID)" SortExpression="ProductTypeID">
                        <ItemTemplate>
                            <%#Eval("ProductTypeByProductTypeID.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditProductTypeProductTypeIDList" DataSourceID="objProductTypeList"
                                DataTextField="DefaultLookUpText" DataValueField="ProductTypeId" EnableViewState="true"
                                SelectedValue='<%# Bind("ProductTypeID") %>' runat="server" CssClass="xTextBox"
                                AppendDataBoundItems="true">
                                <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseProductTypeProductTypeIDList" PromptCssClass="ListSearchExtenderPrompt"
                                QueryTimeout="2000" runat="server" TargetControlID="ddlEditProductTypeProductTypeIDList" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="ClassOfGood (ClassID)" SortExpression="ClassID">
                        <ItemTemplate>
                            <%#Eval("ClassOfGoodByClassID.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditClassOfGoodClassIDList" DataSourceID="objClassOfGoodList"
                                DataTextField="DefaultLookUpText" DataValueField="ClassID" EnableViewState="true"
                                SelectedValue='<%# Bind("ClassID") %>' runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                                <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseClassOfGoodClassIDList" PromptCssClass="ListSearchExtenderPrompt"
                                QueryTimeout="2000" runat="server" TargetControlID="ddlEditClassOfGoodClassIDList" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Country Of Origin" SortExpression="CountryOfOrigin">
                        <ItemTemplate>
                            <%#Eval("ValidCountryByCountryOfOrigin.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditValidCountryCountryOfOriginList" DataSourceID="objValidCountryList"
                                DataTextField="DefaultLookUpText" DataValueField="CountryCode" EnableViewState="true"
                                SelectedValue='<%# Bind("CountryOfOrigin") %>' runat="server" CssClass="xTextBox"
                                AppendDataBoundItems="true">
                                <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseValidCountryCountryOfOriginList" PromptCssClass="ListSearchExtenderPrompt"
                                QueryTimeout="2000" runat="server" TargetControlID="ddlEditValidCountryCountryOfOriginList" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Cycle Count (Days)" SortExpression="CycleCountDays">
                        <ItemTemplate>
                            <asp:Label ID="lblCycleCount" Text='<%# Eval("CycleCountDays") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Barcode" SortExpression="Barcode">
                        <ItemTemplate>
                            <asp:Label ID="lblBarcode" Text='<%# Eval("Barcode") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtBarcode" ReadOnly="false" Text='<%# Bind("Barcode") %>' Columns="25"
                                Rows="2" TextMode="MultiLine" MaxLength="12" CssClass="xTextBox" runat="server" />
                            <asp:RegularExpressionValidator ID="revBarcode" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,12}$" ControlToValidate="txtBarcode" Display="None"
                                ErrorMessage=" Field is greater than 12 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevBarcode" TargetControlID="revBarcode"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvBarcode" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtBarcode" Operator="DataTypeCheck" Type="String"
                                ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvBarcode" TargetControlID="cvBarcode"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="LastCountDate" SortExpression="LastCountDate">
                        <EditItemTemplate>
                            <asp:Label ID="lblLastCount" Checked='<%# Eval("LastCountDate", "{0:d}") %>' runat="server" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status" SortExpression="Status">
                        <ItemTemplate>
                            <asp:Label ID="lblStatus" Text='<%# Convert.ToBoolean(Eval("Status")) == true ? "Active" : "Inactive" %>'
                                runat="server" />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:CheckBox ID="chkStatus" Checked='<%# Bind("Status") %>' runat="server" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <strong>No Product Supplement to show.</strong></EmptyDataTemplate>
            </asp:GridView>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ddlCategoryCategoryIDList" />
            <asp:AsyncPostBackTrigger ControlID="ddlClassOfGoodClassIDList" />
            <asp:AsyncPostBackTrigger ControlID="ddlProductTypeProductTypeIdList" />
            <asp:AsyncPostBackTrigger ControlID="ddlProductSupplimentProductSupplimentIDList" />
            <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:Button ID="btnRefresh" Style="display: none;" runat="server" CausesValidation="false"
        CssClass="xTextBox" Text="Refresh" OnClick="btnRefresh_Click" />

    <script language="javascript" type="text/javascript">
        function RefreshProd() {
            document.getElementById("ctl00_MainContent_btnRefresh").click();
        }
    </script>

    <asp:ObjectDataSource ID="objProductSuppliment" runat="server" InsertMethod="InsertProductSuppliment"
        UpdateMethod="UpdateProductSuppliment" DeleteMethod="DeleteProductSuppliment"
        SelectMethod="GetProductSuppliments" SelectCountMethod="GetProductSupplimentsCount"
        OldValuesParameterFormatString="{0}" EnablePaging="true" SortParameterName="sortExpression"
        TypeName="QI.BLL.WMS.ProductSuppliment">
        <DeleteParameters>
            <asp:Parameter Name="productSupplimentID" Type="Int64" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="productSupplimentID" Type="Int64" />
            <asp:Parameter Name="productID" Type="String" />
            <asp:Parameter Name="categoryID" Type="Int32" />
            <asp:Parameter Name="productTypeID" Type="Int32" />
            <asp:Parameter Name="classID" Type="Int32" />
            <asp:Parameter Name="productImage" Type="String" />
            <asp:Parameter Name="uOM" Type="Int32" />
            <asp:Parameter Name="height" Type="Decimal" />
            <asp:Parameter Name="width" Type="Decimal" />
            <asp:Parameter Name="length" Type="Decimal" />
            <asp:Parameter Name="sUOM1" Type="Int32" />
            <asp:Parameter Name="sUOM2" Type="Int32" />
            <asp:Parameter Name="sUOM3" Type="Int32" />
            <asp:Parameter Name="factor1" Type="Int32" />
            <asp:Parameter Name="factor2" Type="Int32" />
            <asp:Parameter Name="factor3" Type="Int32" />
            <asp:Parameter Name="grossWeight" Type="Decimal" />
            <asp:Parameter Name="netWeight" Type="Decimal" />
            <asp:Parameter Name="countryOfOrigin" Type="Int32" />
            <asp:Parameter Name="barcode" Type="String" />
            <asp:Parameter Name="tariff" Type="Decimal" />
            <asp:Parameter Name="status" Type="Boolean" />
        </UpdateParameters>
    </asp:ObjectDataSource>

    <script language="javascript" type="text/javascript">
        function flipflop(src) {
            document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value = src;
            document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
        }
    </script>

</asp:Content>
