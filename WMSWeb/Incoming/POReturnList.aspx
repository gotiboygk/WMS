<%@ Page Language="C#" MasterPageFile="~/Template.master" Async="true" AutoEventWireup="true"
    CodeFile="POReturnList.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_POReturnList" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        function OnSubmit() {
            var validated = Page_ClientValidate("Submit");
            return validated;
        }
    </script>

    <div class="Section">
        Search Return PO</div>
    <p>
    </p>
    <asp:DropDownList ID="ddlProductName" runat="server" DataTextField="ProdName" DataValueField="prodSuppID"
        CssClass="xTextBox" onchange="flipflop(this.value);" EnableViewState="false">
        <asp:ListItem Value="">Select Product(By Name)</asp:ListItem>
    </asp:DropDownList>
    <asp:DropDownList ID="ddlProductCode" runat="server" DataTextField="ProdCode" DataValueField="prodSuppID"
        CssClass="xTextBox" onchange="flipflop(this.value);" EnableViewState="false">
        <asp:ListItem Value="">Select Product(By Code)</asp:ListItem>
    </asp:DropDownList>
    <br />
    <br />
    <asp:DropDownList ID="ddlSuppliers" DataSourceID="objSupplierList" DataTextField="DefaultLookUpText"
        DataValueField="SupplierID" EnableViewState="true" runat="server" CssClass="xTextBox"
        AppendDataBoundItems="true">
        <asp:ListItem Value="">Select Supplier</asp:ListItem>
    </asp:DropDownList>
    From
    <asp:TextBox ID="txtFromDate" runat="server" Columns="10" CssClass="xTextBox" />
    <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
    To
    <asp:TextBox ID="txtToDate" runat="server" Columns="10" CssClass="xTextBox" />
    <asp:Image ID="imgShipmentDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
    <br />
    <br />
    PO No
    <asp:TextBox ID="txtOrderNo" runat="server" CssClass="xTextBox"></asp:TextBox>
    <asp:Button ID="btnGo" runat="server" Text="Search" ToolTip="Search The PO list"
        CssClass="xTextBox" OnClientClick="return OnSubmit();" OnClick="btnGo_Click" />&nbsp;
    <asp:RequiredFieldValidator ID="rfvSuppliers" runat="server" ErrorMessage="Please Select a Supplier"
        Display="None" ControlToValidate="ddlSuppliers" SetFocusOnError="true" EnableClientScript="true"
        ValidationGroup="Submit"></asp:RequiredFieldValidator>
    <%--    <asp:RequiredFieldValidator ID="rfvFromDate" runat="server" EnableClientScript="true"
        SetFocusOnError="true" ControlToValidate="txtFromDate" Display="None" ErrorMessage=" Enter Transaction Start Date"
        ValidationGroup="Submit"></asp:RequiredFieldValidator>
    <asp:RequiredFieldValidator ID="rfvToDate" runat="server" EnableClientScript="true"
        SetFocusOnError="true" ControlToValidate="txtToDate" Display="None" ErrorMessage=" Enter Transaction End Date"
        ValidationGroup="Submit"></asp:RequiredFieldValidator>--%>
    <asp:RegularExpressionValidator ID="revShipmentDate" EnableClientScript="true" SetFocusOnError="true"
        ValidationExpression=".{1,20}$" ControlToValidate="txtToDate" Display="None"
        ErrorMessage=" Field is greater than 20 characters" runat="server" />
    <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true"
        ValidationExpression=".{1,20}$" ControlToValidate="txtFromDate" Display="None"
        ErrorMessage=" Field is greater than 20 characters" runat="server" />
    <asp:CompareValidator ID="cvShipmentDate" runat="server" EnableClientScript="true"
        SetFocusOnError="true" Display="None" ControlToValidate="txtToDate" Operator="DataTypeCheck"
        Type="Date" ErrorMessage=" Please enter a valid Date datatype"></asp:CompareValidator>
    <asp:CompareValidator ID="cvOrderDate" runat="server" EnableClientScript="true" SetFocusOnError="true"
        Display="None" ControlToValidate="txtFromDate" Operator="DataTypeCheck" Type="Date"
        ErrorMessage=" Please enter a valid Date datatype"></asp:CompareValidator>
    <ajaxToolkit:CalendarExtender ID="calOrderDate" runat="server" EnabledOnClient="true"
        EnableViewState="false" CssClass="MyCalendar" TargetControlID="txtFromDate" PopupButtonID="imgOrderDate">
    </ajaxToolkit:CalendarExtender>
    <ajaxToolkit:ListSearchExtender ID="lseProductName" runat="server" TargetControlID="ddlProductName">
    </ajaxToolkit:ListSearchExtender>
    <ajaxToolkit:ListSearchExtender ID="lseProductCode" runat="server" TargetControlID="ddlProductCode">
    </ajaxToolkit:ListSearchExtender>
    <ajaxToolkit:ListSearchExtender ID="lseSupplier" runat="server" TargetControlID="ddlSuppliers">
    </ajaxToolkit:ListSearchExtender>
    <ajaxToolkit:ValidatorCalloutExtender ID="vrfvProducts" runat="server" TargetControlID="rfvSuppliers"
        HighlightCssClass="xError">
    </ajaxToolkit:ValidatorCalloutExtender>
    <%--    <ajaxToolkit:ValidatorCalloutExtender ID="vrfvWidth" runat="server" TargetControlID="rfvFromDate"
        HighlightCssClass="xError">
    </ajaxToolkit:ValidatorCalloutExtender>
    <ajaxToolkit:ValidatorCalloutExtender ID="vrfvToDate" runat="server" TargetControlID="rfvToDate"
        HighlightCssClass="xError">
    </ajaxToolkit:ValidatorCalloutExtender>--%>
    <ajaxToolkit:ValidatorCalloutExtender ID="vcvOrderDate" runat="server" TargetControlID="cvOrderDate"
        HighlightCssClass="xError">
    </ajaxToolkit:ValidatorCalloutExtender>
    <ajaxToolkit:ValidatorCalloutExtender ID="vrevOrderDate" runat="server" TargetControlID="revOrderDate"
        HighlightCssClass="xError">
    </ajaxToolkit:ValidatorCalloutExtender>
    <ajaxToolkit:ValidatorCalloutExtender ID="vrevShipmentDate" runat="server" TargetControlID="revShipmentDate"
        HighlightCssClass="xError">
    </ajaxToolkit:ValidatorCalloutExtender>
    <ajaxToolkit:ValidatorCalloutExtender ID="vcvShipmentDate" runat="server" TargetControlID="cvShipmentDate"
        HighlightCssClass="xError">
    </ajaxToolkit:ValidatorCalloutExtender>
    <ajaxToolkit:CalendarExtender ID="calShipmentDate" EnabledOnClient="true" EnableViewState="false"
        CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" PopupButtonID="imgShipmentDate" />
    <asp:ObjectDataSource ID="objSupplierList" runat="server" SelectMethod="GetSuppliers"
        TypeName="QI.BLL.Inventory.Supplier"></asp:ObjectDataSource>
    <asp:Label ID="lblISMHeader" Visible="false" runat="server"><strong> ISM POs: </strong></asp:Label>
    <asp:GridView ID="gvwStockMovement" runat="server" OnDataBound="gvwUser_DataBound"
        OnRowCommand="gvwUser_RowCommand" OnRowCreated="gvwUser_RowCreated" BorderWidth="0px"
        CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowDataBound="gvwStockMovement_RowDataBound"
        OnSelectedIndexChanged="gvwStockMovement_SelectedIndexChanged">
        <EmptyDataTemplate>
            <strong>No ISM POs available.</strong>
        </EmptyDataTemplate>
        <Columns>
            <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <asp:Button ID="btnSelect" CausesValidation="false" CommandName="Select" Text="Return"
                        CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    <asp:GridView OnDataBound="gvwUser_DataBound" OnRowCommand="gvwUser_RowCommand" OnRowCreated="gvwUser_RowCreated"
        ID="gvwPO" runat="server" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view"
        OnRowDataBound="gvwPO_RowDataBound">
        <EmptyDataTemplate>
            <strong>No ISM POs available.</strong>
        </EmptyDataTemplate>
    </asp:GridView>
    <br />
    <br />
    <asp:Panel runat="server" ID="panalWMSPOS" Visible="true">
        <strong>WMS POs: </strong>
        <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" AutoGenerateColumns="False"
            BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated"
            OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
            OnSelectedIndexChanged="gvwOrderHeader_SelectedIndexChanged" OnRowDataBound="gvwOrderHeader_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:Button ID="btnSelect" Visible='<%# this.IsInRole(QI.Modules.Search_ReturnPO, QI.AccessLevel.ReadAccess) %>'
                            CommandName="Select" Text="Return" CausesValidation="false" CssClass="xTextBox"
                            runat="server" />
                        <%--<asp:Button ID="btnView"  Visible="false"  
         ToolTip="View Unloaded List" Text="View" CssClass="xTextBox" runat="server" OnClientClick='<%# ViewShip(Eval("OrderHeaderID").ToString()) %>'   />                   
     --%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Order No" SortExpression="OrderNo">
                    <ItemTemplate>
                        <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderHeaderByOrderHeaderID.OrderNo") %>'
                            runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Order Date" SortExpression="OrderDate">
                    <ItemTemplate>
                        <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderHeaderByOrderHeaderID.OrderDate", "{0:d}") %>'
                            runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ProdCode" SortExpression="ProductSupplimentID">
                    <ItemTemplate>
                        <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                            <%#Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
                            <br />
                            (<%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>) </a>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ProdQuantity" SortExpression="Quantity">
                    <ItemTemplate>
                        <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SubProdCode" SortExpression="SubProductSupplimentID">
                    <ItemTemplate>
                        <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                            <%#Eval("ProductSupplimentBySubProductSupplimentID.ProductID")%>
                            <br />
                            (<%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>) </a>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SubProdQuantity" SortExpression="Quantity">
                    <ItemTemplate>
                        <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Supplier" SortExpression="CustomerReference">
                    <ItemTemplate>
                        <asp:Label ID="lblCustomerReference" Text='<%# Convert.ToInt32(Eval("OrderHeaderByOrderHeaderID.SubOrderType"))==Convert.ToInt32(QI.SubOrderType.StockTransferIn) ?  Eval("OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText") : Eval("OrderHeaderByOrderHeaderID.SupplierBySupplierID.DefaultLookUpText") %>'
                            runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Doc ref" SortExpression="DocumentReference">
                    <ItemTemplate>
                        <asp:Label ID="lblDocRef" Text='<%# Eval("OrderHeaderByOrderHeaderID.DocumentReference") %>'
                            runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="AWB No" SortExpression="ForwardOrderRef">
                    <ItemTemplate>
                        <asp:Label ID="lblAwb" Text='<%# Eval("OrderHeaderByOrderHeaderID.ForwardOrderRef") %>'
                            runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Order Type" SortExpression="OrderTypeID">
                    <ItemTemplate>
                        <%#Eval("OrderHeaderByOrderHeaderID.OrderTypeBySubOrderTypeID.DefaultLookUpText")%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status" SortExpression="Status">
                    <ItemTemplate>
                        <%#Eval("OrderHeaderByOrderHeaderID.OrderStatusByStatus.DefaultLookUpText")%>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <strong>No Outstanding Return PO Records!</strong>
            </EmptyDataTemplate>
        </asp:GridView>
    </asp:Panel>

    <script language="javascript" type="text/javascript">
        function flipflop(src) {
            document.getElementById('<%= ddlProductName.ClientID %>').value = src;
            document.getElementById('<%= ddlProductCode.ClientID %>').value = src;
        }

        function ViewShip(src) {
            parent.GetParentModelPopup1("Unload List", "<iframe src='Incoming/ViewUnloadList.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='PO received details' ></iframe>");
            return false;
        }   
    </script>

</asp:Content>
