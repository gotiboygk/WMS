<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false"
    Async="true" AutoEventWireup="true" CodeFile="ShipmentReturn.aspx.cs" Inherits="QI.UI.Admin.Shipment_returns_Incoming" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
    <div class="Section">
        Returned Shipment</div>
    <div id="divNonprint">
        Ship No.
        <asp:TextBox ID="txtPONo" CssClass="xTextBox" runat="server"></asp:TextBox>
        <asp:RequiredFieldValidator ID="rfvHeight" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="txtPONo" Display="None" ErrorMessage=" Please enter the Ship No."
            runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvHeight" TargetControlID="rfvHeight"
            HighlightCssClass="xError" />
        <asp:RegularExpressionValidator ID="revHeight" EnableClientScript="true" SetFocusOnError="true"
            ValidationExpression=".{1,15}$" ControlToValidate="txtPONo" Display="None" ErrorMessage=" Field is greater than 15 characters"
            runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevHeight" TargetControlID="revHeight"
            HighlightCssClass="xError" />
        <asp:CompareValidator ID="cvHeight" EnableClientScript="true" SetFocusOnError="true"
            Display="None" ControlToValidate="txtPONo" Operator="DataTypeCheck" Type="Double"
            ErrorMessage=" Please enter a valid numeric value" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvHeight" TargetControlID="cvHeight"
            HighlightCssClass="xError" />
        &nbsp; &nbsp; &nbsp; IR ID.
        <asp:TextBox ID="txtIRID" CssClass="xTextBox" runat="server" MaxLength="8"></asp:TextBox>
        <%--<asp:RegularExpressionValidator ID="revIRIDpattern" runat="server" ControlToValidate="txtIRID"
            ErrorMessage="IR ID is Invalid" SetFocusOnError="true" Display="None" ValidationExpression="^([a-z][A-Z))([a-z][A-Z))([0-9])([0-9])([0-9])([0-9])([0-9])([0-9])"></asp:RegularExpressionValidator>--%>
        &nbsp; &nbsp; &nbsp;
        <asp:DropDownList ID="ddlProducts" onchange="flipflop(this.value);" DataTextField="ProductDesc"
            DataValueField="ProductSupplimentID" EnableViewState="false" runat="server" CssClass="xTextBox"
            AppendDataBoundItems="true">
            <asp:ListItem Value="0">All Products(By Name)</asp:ListItem>
        </asp:DropDownList>
        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProducts" />
        <asp:DropDownList ID="ddlProductCode" DataTextField="ProductID" DataValueField="ProductSupplimentID"
            onchange="javascript:flipflop(this.value);" EnableViewState="false" runat="server"
            CssClass="xTextBox" AppendDataBoundItems="true">
            <asp:ListItem Value="0">All Product(By Code)</asp:ListItem>
        </asp:DropDownList>
        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlProductCode" />
        <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" SelectMethod="GetProductSuppliments"
            TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>
        <asp:RequiredFieldValidator ID="rfvProduct" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="ddlProducts" Display="None" ErrorMessage=" Please select the Product"
            runat="server" Enabled="false" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProduct" TargetControlID="rfvProduct"
            HighlightCssClass="xError" Enabled="false" />
        <asp:CheckBox ID="chkISM" Visible="false" runat="server" Text="Check ISM ?" />
        <asp:Button ID="btnGo" Text="Search" CausesValidation="true" CssClass="xTextBox"
            runat="server" ToolTip="Search the return shipment" OnClick="btnGo_Click" />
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
            <asp:TemplateField HeaderText="Order No" SortExpression="OrderNo">
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderNo") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Order Date" SortExpression="OrderDate">
                <ItemTemplate>
                    <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Order Type" SortExpression="OrderTypeID">
                <ItemTemplate>
                    <%#Eval("OrderTypeBySubOrderTypeID.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Combo?" SortExpression="IsBOM">
                <ItemTemplate>
                    <asp:CheckBox ID="chkIsBOM" Enabled="false" Checked='<%# Eval("IsBOM") %>' runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    Shipped To TCO
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Literal ID="ltlBreaker" Text="</td></tr><tr><td colspan='6'>" runat="server"></asp:Literal>
                    <asp:Panel Style="margin-left: 20px; margin-right: 20px; padding-top: 3px;" ID="pnlOrders"
                        runat="server">
                        <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" AutoGenerateColumns="False"
                            CssClass="grid">
                            <RowStyle HorizontalAlign="center" CssClass="row" />
                            <AlternatingRowStyle CssClass="altrow" />
                            <Columns>
                                <asp:TemplateField HeaderText="SNo">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex +1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Order No">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBatchNo" Text='<%# Eval("OrderHeaderByOrderHeaderID.OrderNo") %>'
                                            runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="IRID">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIrID" Text='<%# Eval("OrderHeaderByOrderHeaderID.CustomerReference") %>'
                                            runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Ship No">
                                    <ItemTemplate>
                                        <asp:Label ID="lblShipNo" Text='<%# Eval("ShipNo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Product" SortExpression="SubProductSupplimentID">
                                    <ItemStyle HorizontalAlign="left" />
                                    <ItemTemplate>
                                        <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                                            <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Qty" SortExpression="Quantity">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Combo Prod" SortExpression="ProductSupplimentID">
                                    <ItemStyle HorizontalAlign="left" />
                                    <ItemTemplate>
                                        <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                                            <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Country" SortExpression="CountryCode">
                                    <ItemTemplate>
                                        <%# Eval("OrderHeaderByOrderHeaderID.ValidCountryByCountryCode.DefaultLookUpText")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status" SortExpression="Status">
                                    <ItemTemplate>
                                        Shipped To TCO
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Warehouse" SortExpression="Status">
                                    <ItemTemplate>
                                        <%# Eval("OrderHeaderByOrderHeaderID.WarehouseSupplimentByWarehouseSupplimentID.WarehouseName")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <strong>Not Found.</strong>
        </EmptyDataTemplate>
    </asp:GridView>
    <br />
    <br />
    <div id="divRemarks" visible="false" runat="server">
        <table cellpadding="4" cellspacing="4" border="0">
            <tr>
                <td>
                    Remarks
                </td>
                <td>
                    <asp:TextBox ID="txtDocumentReference" ReadOnly="false" Columns="50" Rows="2" TextMode="MultiLine"
                        MaxLength="30" CssClass="xTextBox" runat="server" />
                    <asp:RegularExpressionValidator ID="revDocumentReference" EnableClientScript="true"
                        SetFocusOnError="true" ValidationExpression=".{1,300}$" ControlToValidate="txtDocumentReference"
                        Display="None" ErrorMessage=" Field is greater than 300 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDocumentReference" TargetControlID="revDocumentReference"
                        HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDocumentReference" EnableClientScript="true" SetFocusOnError="true"
                        Display="None" ControlToValidate="txtDocumentReference" Operator="DataTypeCheck"
                        Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDocumentReference" TargetControlID="cvDocumentReference"
                        HighlightCssClass="xError" />
                </td>
            </tr>
            <tr>
                <td>
                    Storage Type
                </td>
                <td>
                    <asp:UpdatePanel ID="updPanelLoc" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div>
                                <asp:DropDownList ID="ddlStorageType" DataTextField="DefaultLookUpText" DataValueField="StorageTypeID"
                                    AutoPostBack="True" EnableViewState="true" runat="server" CssClass="xTextBox"
                                    OnSelectedIndexChanged="ddlStorageType_SelectedIndexChanged">
                                </asp:DropDownList>
                                &nbsp;&nbsp;
                                <asp:DropDownList ID="ddlLocation" Visible="false" DataTextField="DefaultLookUpTextWithSpace"
                                    DataValueField="LocationID" AutoPostBack="False" EnableViewState="true" runat="server"
                                    CssClass="xTextBox">
                                </asp:DropDownList>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td>
                    Stock Type
                </td>
                <td>
                    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:DropDownList runat="server" ID="ddlStockType" DataTextField="DefaultLookUpText"
                                DataValueField="StockTypeId" AutoPostBack="True" EnableViewState="true" CssClass="xTextBox"
                                OnSelectedIndexChanged="ddlStockType_SelectedIndexChanged">
                            </asp:DropDownList>
                            <br />
                            <asp:DropDownList ID="ddlSubStockType" Visible="false" DataTextField="DefaultLookUpText"
                                DataValueField="StockTypeId" EnableViewState="true" runat="server" CssClass="xTextBox">
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td>
                    Expiry Date
                </td>
                <td>
                    <asp:TextBox ID="txtExpiryDate" runat="server" Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false"
                        CssClass="MyCalendar" runat="server" TargetControlID="txtExpiryDate" PopupButtonID="imgOrderDate" />
                    <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true"
                        ValidationExpression=".{1,20}$" ControlToValidate="txtExpiryDate" Display="None"
                        ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate"
                        HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true"
                        Display="None" ControlToValidate="txtExpiryDate" Operator="DataTypeCheck" Type="Date"
                        ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate"
                        HighlightCssClass="xError" />
                </td>
            </tr>
            <tr>
                <td>
                    Batch No
                </td>
                <td>
                    <asp:TextBox ID="txtBatchNo" MaxLength="30" Width="60px" CssClass="xTextBox" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    Lot No
                </td>
                <td>
                    <asp:TextBox ID="txtLotNo" MaxLength="30" Width="60px" CssClass="xTextBox" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    Custom Description
                </td>
                <td>
                    <asp:TextBox ID="txtExternal" MaxLength="30" Width="60px" CssClass="xTextBox" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                    AWB
                </td>
                <td>
                    <asp:TextBox ID="txtAWB" MaxLength="50" Width="60px" CssClass="xTextBox" runat="server"></asp:TextBox>
                </td>
            </tr>
        </table>
        <asp:Button Visible="false" ID="btnConfirm" OnClientClick="return confirm('Do you want to return this shipment?');"
            Text="Confirm Return" CausesValidation="false" CssClass="xTextBox" runat="server"
            ToolTip="Confirm the returned shipment" OnClick="btnConfirm_Click" />
    </div>
    </div>
    <br />
    <br />

    <script language="javascript" type="text/javascript">
        function flipflop(src) {
            document.getElementById("ctl00_MainContent_ddlProducts").value = src;
            document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
        }
        function disableButtonOnClick(oButton, sButtonText, sCssClass) {
            oButton.disabled = true;
        }
    </script>

</asp:Content>
