<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="ReturnShipment.aspx.cs" Inherits="Incoming_ReturnShipment" Title="Untitled Page" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxtoolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginRequestHandler)
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler)
        function beginRequestHandler() {
            if (window.opener && !window.opener.closed) {
                window.opener.location.reload();
            }
            parent.GetActionBlockerModelPopupON();
        }
        function endRequestHandler() {
            parent.GetActionBlockerModelPopupOFF();
        }
    </script>

    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
    <div class="Section">
        Returned Shipment</div>
    <div id="divNonprint">
        Ship No.
        <asp:TextBox ID="txtShipNo" runat="server" CssClass="xTextBox" MaxLength="7"></asp:TextBox>
        <asp:RequiredFieldValidator ID="rfvShipNo" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="txtShipNo" Display="None" ErrorMessage="Please Enter ShipNo"
            runat="server" ValidationGroup="Search" />
        <ajaxtoolkit:ValidatorCalloutExtender ID="vrfvShipNo" runat="server" TargetControlID="rfvShipNo"
            HighlightCssClass="xError" />
        <asp:CompareValidator ID="cvShipNo" runat="server" EnableClientScript="true" SetFocusOnError="true"
            Display="None" ControlToValidate="txtShipNo" Operator="DataTypeCheck" Type="Double"
            ErrorMessage=" Please enter a valid numeric value" />f
        <ajaxtoolkit:ValidatorCalloutExtender ID="vcecvShipNo" runat="server" TargetControlID="cvShipNo"
            HighlightCssClass="xError" />
        &nbsp; &nbsp; &nbsp; IR ID.
        <asp:TextBox ID="txtIRID" CssClass="xTextBox" runat="server" MaxLength="8"></asp:TextBox>
        &nbsp; &nbsp; &nbsp; From Storage Location
        <asp:DropDownList ID="ddlWarehouses" DataTextField="DefaultLookUpText"
            DataValueField="WarehouseSupplID" EnableViewState="true" runat="server" CssClass="xTextBox"
            TabIndex="0" AppendDataBoundItems="true">
            <asp:ListItem Value="">Select Warehouse</asp:ListItem>
        </asp:DropDownList>
        <asp:RequiredFieldValidator ID="rfvWarehouse" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="ddlWarehouses" Display="None" ErrorMessage=" Please Select Warehouse"
            runat="server" ValidationGroup="Search" />
        <ajaxtoolkit:ValidatorCalloutExtender runat="server" ID="vrfvWarehouse" TargetControlID="rfvWarehouse"
            HighlightCssClass="xError" />
        <ajaxtoolkit:ListSearchExtender ID="lseWarehouseSupplimentWarehouseSupplimentIDList"
            PromptCssClass="ListSearchExtenderPrompt" QueryTimeout="2000" runat="server"
            QueryPattern="Contains" TargetControlID="ddlWarehouses" />
        <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" SelectMethod="GetWarehouseSuppliments"
            TypeName="QI.BLL.WMS.WarehouseSuppliment"></asp:ObjectDataSource>
        <br />
        <br />
        <asp:Literal ID="ltlProduct" runat="server" Text="Product"></asp:Literal>
        <asp:TextBox ID="txtProduct" runat="server" CssClass="xTextBox" Width="70%"></asp:TextBox>
        <ajaxtoolkit:AutoCompleteExtender ID="aceProduct" runat="server" TargetControlID="txtProduct"
            MinimumPrefixLength="1" EnableCaching="true" CompletionSetCount="20" CompletionListItemCssClass="autocomplete_listItem"
            CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" DelimiterCharacters=";,:">
        </ajaxtoolkit:AutoCompleteExtender>
        &nbsp; &nbsp; &nbsp;
        <br />
        <br />
        <asp:Button ID="btnSearch" runat="server" CssClass="xTextBox" Text="Search" ToolTip="Search the return shipment"
            OnClick="btnSearch_Click" ValidationGroup="Search" />
        <br />
        <br />
    <asp:Label ID="lblMsg" ForeColor="Red" runat="server">Note: Shipment(s) can only be returned within the same plan (World Plan to World Plan, Local Plan to Local Plan)</asp:Label>
        <br />
        <br />
    </div>
    <div>
        <asp:UpdatePanel ID="udpMain" runat="server" RenderMode="Inline" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:GridView ID="gvwShipment" runat="server" BorderWidth="0px" CellPadding="3" CellSpacing="1"
                    CssClass="grid-view" AutoGenerateColumns="false" OnRowCreated="gvwShipment_RowCreated"
                    OnRowCommand="gvwShipment_RowCommand" OnDataBound="gvwShipment_DataBound" OnRowDataBound="gvwShipment_RowDataBind">
                    <RowStyle HorizontalAlign="center" />
                    <Columns>
                        <asp:TemplateField HeaderText="SNo">
                            <ItemTemplate>
                                <strong>
                                    <%# Container.DataItemIndex +1 %>
                                </strong>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="OrderNo" HeaderText="OrderNo" />
                        <asp:TemplateField HeaderText="Order Date" SortExpression="OrderDate">
                            <ItemTemplate>
                                <asp:Label ID="lblOrderDate" runat="server" Text='<%# Eval("OrderDate", "{0:d}") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="OrderType" HeaderText="OrderType" />
                        <asp:BoundField DataField="Combo" HeaderText="Combo?" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:Literal ID="ltlBreaker" Text="</td></tr><tr><td colspan='6'>" runat="server"></asp:Literal>
                                <asp:Panel Style="margin-left: 20px; margin-right: 20px; padding-top: 3px;" ID="pnlOrders"
                                    runat="server">
                                    <asp:GridView ID="gvwShipmentDetail" runat="server" CssClass="grid" AutoGenerateColumns="false">
                                        <RowStyle HorizontalAlign="center" CssClass="row" Wrap="false" />
                                        <AlternatingRowStyle CssClass="altrow" />
                                        <Columns>
                                            <asp:TemplateField HeaderText="SNo">
                                                <ItemTemplate>
                                                    <%# Container.DataItemIndex +1 %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="OrderNo" HeaderText="OrderNo" />
                                            <asp:BoundField DataField="IRID" HeaderText="IRID" />
                                            <asp:BoundField DataField="ShipNo" HeaderText="ShipNo" />
                                            <asp:BoundField DataField="Product" HeaderText="Product" />
                                            <asp:BoundField DataField="Quantity" HeaderText="Qty" />
                                            <asp:BoundField DataField="Product" HeaderText="Combo Prod" />
                                            <asp:BoundField DataField="Country" HeaderText="Country" />
                                            <asp:BoundField DataField="Status" HeaderText="Status" />
                                            <asp:BoundField DataField="Warehouse" HeaderText="Warehouse" />
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <asp:UpdatePanel ID="udpPanel" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                    <ContentTemplate>
                        <table cellpadding="4" cellspacing="4" border="0">
                            <tr>
                                <td>
                                    Remarks
                                </td>
                                <td>
                                    <asp:TextBox ID="txtDocumentReference" runat="server" Columns="50" Rows="2" TextMode="MultiLine"
                                        MaxLength="30" CssClass="xTextBox" />
                                    <asp:RequiredFieldValidator ID="rfvRemarks" runat="server" EnableClientScript="true"
                                        SetFocusOnError="true" ControlToValidate="txtDocumentReference" Display="None"
                                        ErrorMessage="Please Enter Remarks" ValidationGroup="Confirm" />
                                    <ajaxtoolkit:ValidatorCalloutExtender ID="vcerfvRemarks" runat="server" TargetControlID="rfvRemarks"
                                        HighlightCssClass="xError" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Storage Type
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="updPanelLoc" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <div>
                                                <asp:DropDownList ID="ddlStorageType" runat="server" CssClass="xTextBox" DataTextField="DefaultLookUpText"
                                                    DataValueField="StorageTypeID" AutoPostBack="True" OnSelectedIndexChanged="ddlStorageType_SelectedIndexChanged">
                                                </asp:DropDownList>
                                                <br />
                                                <asp:DropDownList ID="ddlLocation" runat="server" CssClass="xTextBox" DataTextField="DefaultLookUpTextWithSpace"
                                                    DataValueField="LocationID">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvStorageType" runat="server" EnableClientScript="true"
                                                    SetFocusOnError="true" ControlToValidate="ddlStorageType" Display="None" ErrorMessage=" Please Select Storage Type"
                                                    ValidationGroup="Confirm" />
                                                <ajaxtoolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1"
                                                    TargetControlID="rfvStorageType" HighlightCssClass="xError" />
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
                                            <asp:DropDownList ID="ddlStockType" runat="server" CssClass="xTextBox" DataTextField="DefaultLookUpText"
                                                DataValueField="StockTypeId" AutoPostBack="True">
                                            </asp:DropDownList>
                                            <br />
                                            <asp:DropDownList ID="ddlSubStockType" runat="server" CssClass="xTextBox">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfvStockType" runat="server" EnableClientScript="true"
                                                SetFocusOnError="true" ControlToValidate="ddlStockType" Display="None" ErrorMessage=" Please Select Stock Type"
                                                ValidationGroup="Confirm" />
                                            <ajaxtoolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="server"
                                                TargetControlID="rfvStockType" HighlightCssClass="xError" />
                                            <%--                                <asp:DropDownList runat="server" ID="ddlStockType" DataTextField="DefaultLookUpText"
                                        DataValueField="StockTypeId" AutoPostBack="True" EnableViewState="true" CssClass="xTextBox"
                                        OnSelectedIndexChanged="ddlStockType_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <br />
                                    <asp:DropDownList ID="ddlSubStockType" Visible="false" DataTextField="DefaultLookUpText"
                                        DataValueField="StockTypeId" EnableViewState="true" runat="server" CssClass="xTextBox">
                                    </asp:DropDownList>--%>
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
                                    <ajaxtoolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false"
                                        CssClass="MyCalendar" runat="server" TargetControlID="txtExpiryDate" PopupButtonID="imgOrderDate" />
                                    <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true"
                                        ValidationExpression=".{1,20}$" ControlToValidate="txtExpiryDate" Display="None"
                                        ErrorMessage=" Field is greater than 20 characters" runat="server" />
                                    <ajaxtoolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate"
                                        HighlightCssClass="xError" />
                                    <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true"
                                        Display="None" ControlToValidate="txtExpiryDate" Operator="DataTypeCheck" Type="Date"
                                        ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                                    <ajaxtoolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate"
                                        HighlightCssClass="xError" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Batch No
                                </td>
                                <td>
                                    <asp:TextBox ID="txtBatchNo" runat="server" MaxLength="30" Width="60px" CssClass="xTextBox"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Lot No
                                </td>
                                <td>
                                    <asp:TextBox ID="txtLotNo" runat="server" MaxLength="30" Width="60px" CssClass="xTextBox"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Custom Description
                                </td>
                                <td>
                                    <asp:TextBox ID="txtExternal" runat="server" MaxLength="30" Width="60px" CssClass="xTextBox"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    AWB
                                </td>
                                <td>
                                    <asp:TextBox ID="txtAWB" runat="server" MaxLength="50" Width="60px" CssClass="xTextBox"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="btnConfirm" EventName="Click" />
                    </Triggers>
                </asp:UpdatePanel>
                <asp:Button ID="btnConfirm" runat="server" CssClass="xTextBox" OnClientClick="return confirm('Do you want to return this shipment?');"
                    ToolTip="Confirm the returned shipment" Text="Confirm Return" OnClick="btnConfirm_Click"
                    ValidationGroup="Confirm" />
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cpFooter" runat="Server">
</asp:Content>
