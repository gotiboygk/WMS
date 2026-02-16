<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="ReceiveGoods.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_Receive_goods" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Receive Goods</div>
    <table cellpadding="0" cellspacing="0" border="0" width="100%">
        <tr>
            <td nowrap="nowrap">
                <table cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td>
                            Search By
                            <asp:DropDownList ID="ddlSearch" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSearch_SelectedIndexChanged">
                                <asp:ListItem>PO No</asp:ListItem>
                                <asp:ListItem>Transaction ID</asp:ListItem>
                                <asp:ListItem>Receive Date</asp:ListItem>
                                <asp:ListItem>Document Ref</asp:ListItem>
                                <asp:ListItem>External Ref</asp:ListItem>
                                <asp:ListItem>AWB No</asp:ListItem>
                                <asp:ListItem>Supplier</asp:ListItem>
                                <asp:ListItem>Batch No</asp:ListItem>
                                <asp:ListItem>Lot No</asp:ListItem>
                            </asp:DropDownList>
                            <asp:UpdatePanel ID="updPanelSearch" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:TextBox ID="txtSearch" runat="server"></asp:TextBox>
                                    <asp:Image Visible="false" ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                                    <ajaxToolkit:CalendarExtender Enabled="false" ID="calOrderDate" EnabledOnClient="true"
                                        EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtSearch"
                                        PopupButtonID="imgOrderDate" />
                                    <asp:RegularExpressionValidator ValidationGroup="vgsearch" ID="revOrderDate" EnableClientScript="true"
                                        SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtSearch"
                                        Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate"
                                        HighlightCssClass="xError" />
                                    <asp:CompareValidator Enabled="false" ValidationGroup="vgsearch" ID="cvOrderDate"
                                        EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSearch"
                                        Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date"
                                        runat="server" />
                                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate"
                                        HighlightCssClass="xError" />
                                    <asp:RequiredFieldValidator ValidationGroup="vgsearch" ID="rfvSearch" EnableClientScript="true"
                                        SetFocusOnError="true" ControlToValidate="txtSearch" Display="None" ErrorMessage="Please Enter Search Value"
                                        runat="server" />
                                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvDate" TargetControlID="rfvSearch"
                                        HighlightCssClass="xError" />
                                    <asp:DropDownList ID="ddlSuppliers" Visible="false" DataTextField="DefaultLookUpText"
                                        DataValueField="SupplierID" EnableViewState="true" runat="server" CssClass="xTextBox"
                                        AppendDataBoundItems="true">
                                        <asp:ListItem Value="">Select Supplier</asp:ListItem>
                                    </asp:DropDownList>
                                    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlSuppliers" />
                                    <asp:RequiredFieldValidator Enabled="false" ValidationGroup="vgsearch" ID="rfvSuppliers"
                                        runat="server" ErrorMessage="Please Select a Supplier" Display="None" ControlToValidate="ddlSuppliers"
                                        SetFocusOnError="true" EnableClientScript="true">
                                    </asp:RequiredFieldValidator>
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vrfvProducts" runat="server" TargetControlID="rfvSuppliers"
                                        HighlightCssClass="xError">
                                    </ajaxToolkit:ValidatorCalloutExtender>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlSearch" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td>
                            &nbsp;
                            <asp:Button OnClick="btnSearch_Click" ID="btnSearch" ValidationGroup="vgsearch" CssClass="xTextBox"
                                runat="server" Text="Search" />
                        </td>
                    </tr>
                </table>
                <table cellpadding="0" cellspacing="0" border="0" width="100%">
                    <tr>
                        <td colspan="2">
                            <br />
                            <asp:Panel runat="server" ID="PanelGrid" Visible="false" Style="overflow-y: scroll;height: 200px; width: 98%">
                                <asp:UpdatePanel ID="updPanelSearchResult" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" AutoGenerateColumns="False"
                                            BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated"
                                            OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
                                            OnSelectedIndexChanged="gvwOrderHeader_SelectedIndexChanged">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Actions">
                                                    <ItemTemplate>
                                                        <asp:Button ID="btnSelect" Visible='<%# this.IsInRole(QI.Modules.Unloaded_PO, QI.AccessLevel.ReadAccess) %>'
                                                            CommandName="Select" Text="Putaway" CssClass="xTextBox" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Trans ID" SortExpression="OrderNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderNo") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PO No" SortExpression="OrderNo">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblQNDBOrderNo" Text='<%# Eval("QNDBOrderNo") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Receive Date" SortExpression="OrderDate">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderDate", "{0:d}") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Doc No">
                                                    <ItemTemplate>
                                                        <%#Eval("DocumentReference")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Extn Ref No">
                                                    <ItemTemplate>
                                                        <%#Eval("ExternalReference")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="AWB No">
                                                    <ItemTemplate>
                                                        <%#Eval("ForwardOrderRef")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Supplier" SortExpression="CustomerReference">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCustomerReference" Text='<%# Convert.ToInt32(Eval("SubOrderType"))==Convert.ToInt32(QI.SubOrderType.StockTransferIn) ?  Eval("WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText") : Eval("SupplierBySupplierID.DefaultLookUpText") %>'
                                                            runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="BOM" SortExpression="IsBOM">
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
                                            <EmptyDataTemplate>
                                                <strong>Records not found</strong>
                                            </EmptyDataTemplate>
                                        </asp:GridView>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddlSearch" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <p>
    </p>
    <hr />
    <asp:Panel ID="panelOrder" runat="server" Visible="false">
        <asp:Repeater ID="rptHeader" runat="server" DataSourceID="objOrderHeader">
            <ItemTemplate>
                <table style="border-collapse: collapse;" cellpadding="4" cellspacing="4" border="0"
                    width="100%">
                    <tr>
                        <td>
                            <strong>Trans ID : </strong>
                        </td>
                        <td style="color: Red;">
                            <strong>
                                <%# Eval("OrderNo") %></strong>
                        </td>
                        <td>
                            <strong>Supplier :</strong>
                        </td>
                        <td>
                            <%# Convert.ToInt32(Eval("SubOrderType"))==Convert.ToInt32(QI.SubOrderType.StockTransferIn) ?  Eval("WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText") : Eval("SupplierBySupplierID.DefaultLookUpText") %>
                        </td>
                    </tr>
                    <tr valign="top">
                        <td>
                            <strong>Receiving Date </strong>
                        </td>
                        <td>
                            <asp:TextBox Text='<%# Eval("OrderDate", "{0:d}") %>' ID="txtOrderDate" runat="server"
                                Columns="10" CssClass="xTextBox" />
                            <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                            <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false"
                                CssClass="MyCalendar" runat="server" TargetControlID="txtOrderDate" PopupButtonID="imgOrderDate" />
                            <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,20}$" ControlToValidate="txtOrderDate" Display="None"
                                ErrorMessage=" Field is greater than 20 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtOrderDate" Operator="DataTypeCheck" Type="Date"
                                ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate"
                                HighlightCssClass="xError" />
                            <asp:RequiredFieldValidator ID="rfvDate" EnableClientScript="true" SetFocusOnError="true"
                                ControlToValidate="txtOrderDate" Display="None" ErrorMessage=" Please Enter Receiving Date"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvDate" TargetControlID="rfvDate"
                                HighlightCssClass="xError" />
                        </td>
                        <td>
                            <strong>Document Ref.</strong>
                        </td>
                        <td>
                            <asp:TextBox Text='<%# Eval("DocumentReference")%>' ID="txtDocumentReference" ReadOnly="false"
                                Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox"
                                runat="server" />
                            <asp:RegularExpressionValidator ID="revDocumentReference" EnableClientScript="true"
                                SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtDocumentReference"
                                Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDocumentReference" TargetControlID="revDocumentReference"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvDocumentReference" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtDocumentReference" Operator="DataTypeCheck"
                                Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDocumentReference" TargetControlID="cvDocumentReference"
                                HighlightCssClass="xError" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <strong>Custom Description</strong>
                        </td>
                        <td>
                            <asp:TextBox Text='<%# Eval("ExternalReference") %>' ID="txtExternalReference" ReadOnly="false"
                                Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox"
                                runat="server" />
                            <asp:RegularExpressionValidator ID="revExternalReference" EnableClientScript="true"
                                SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtExternalReference"
                                Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevExternalReference" TargetControlID="revExternalReference"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvExternalReference" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtExternalReference" Operator="DataTypeCheck"
                                Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvExternalReference" TargetControlID="cvExternalReference"
                                HighlightCssClass="xError" />
                        </td>
                        <td>
                            <strong>Air Way Bill No.</strong>
                        </td>
                        <td>
                            <asp:TextBox Text='<%# Eval("ForwardOrderRef")%>' ID="txtForwardOrderRef" ReadOnly="false"
                                Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox"
                                runat="server" />
                            <asp:RegularExpressionValidator ID="revForwardOrderRef" EnableClientScript="true"
                                SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtForwardOrderRef"
                                Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevForwardOrderRef" TargetControlID="revForwardOrderRef"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvForwardOrderRef" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtForwardOrderRef" Operator="DataTypeCheck"
                                Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvForwardOrderRef" TargetControlID="cvForwardOrderRef"
                                HighlightCssClass="xError" />
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
        </asp:Repeater>
        <p>
        </p>
        <asp:ObjectDataSource ID="objOrderHeader" runat="server" SelectMethod="GetOrderHeaderByID"
            TypeName="QI.BLL.WMS.OrderHeader">
            <SelectParameters>
                <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" Type="Int64" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" AutoGenerateColumns="False"
                    BorderWidth="0px" CellPadding="3" CellSpacing="1"
                    CssClass="grid-view" OnRowCreated="gvwOrderLine_RowCreated" OnRowCommand="gvwOrderLine_RowCommand"
                    OnDataBound="gvwOrderLine_DataBound" OnRowDataBound="gvwOrderLine_RowDataBound">
                    <RowStyle VerticalAlign="top" />
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <input id="chkAll" onclick="CheckAll(this);" type="checkbox" />
                            </HeaderTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <ItemTemplate>
                                <asp:CheckBox onclick="CheckChanged();" ID="chkCheck" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <table cellpadding="2" cellspacing="0" border="0" width="100%">
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnSplit" runat="server" CausesValidation="false" CssClass="xTextBox"
                                                Text="Remarks" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Button ID="btnSplit1" OnClientClick='<%# ViewShip(Eval("OrderLineID").ToString()) %>'
                                                runat="server" CausesValidation="false" CssClass="xTextBox" Text="Split" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <a class="PopInventory" href="<%# ViewShip1(Eval("OrderLineID").ToString()) %>">Barcode</a>
                                        </td>
                                    </tr>
                                </table>
                                <asp:HiddenField ID="hdnRemarks" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="SAP Item No." SortExpression="SAPItemNo">
                            <ItemTemplate>
                                <asp:Label ID="lblSAPItemNo" Text='<%# Eval("ItemNoOfPO") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                               <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Product Code" SortExpression="ProdCode">
                            <ItemTemplate>
                                <asp:Label ID="lblProdCode" Text='<%# Eval("ProductSupplimentBySubProductSupplimentID.ProductID") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Product" SortExpression="ProductSupplimentID">
                            <ItemTemplate>
                                <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                                    <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Qty" SortExpression="Quantity">
                            <ItemTemplate>
                                <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Sub Product" SortExpression="SubProductSupplimentID">
                            <ItemTemplate>
                                <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                                    <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Sub Qty" SortExpression="Quantity">
                            <ItemTemplate>
                                <asp:HiddenField ID="hdnQty" Value='<%# String.Format("{0}", Convert.ToInt32(Eval("SubQuantity")) - Convert.ToInt32(Eval("ReceivedQty"))) %>'
                                    runat="server" />
                                <asp:HiddenField ID="hdnUOMCount" Value='<%# Eval("ProductSupplimentBySubProductSupplimentID.ProductUOMList.Count") %>'
                                    runat="server" />
                                <asp:HiddenField ID="hdnDefaultUOM" Value='<%# Eval("ProductSupplimentBySubProductSupplimentID.StorageUOM") %>'
                                    runat="server" />
                                <asp:HiddenField ID="hdnReceiveQty" Value='<%# Eval("SubQuantity") %>' runat="server" />
                                <table cellpadding="0" cellspacing="0" border="0" width="100%">
                                    <asp:Repeater ID="rptUOM" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <td>
                                                    <%# Eval("DefaultLookUpText")%>(<%# Eval("UpdatedBy") %>)
                                                </td>
                                                <td align="right">
                                                    <asp:TextBox Text='<%# GetFactorQty() %>' ID="txtQuantity" onblur="calculate(this.id);"
                                                        ReadOnly="false" Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox"
                                                        runat="server" />
                                                    <asp:RangeValidator ID="rvQuantity" runat="server" ErrorMessage="Please enter a valid quantity." ControlToValidate="txtQuantity" Display="None" EnableClientScript="true" Type="Integer" MinimumValue="0" MaximumValue="2147483647" SetFocusOnError="true"></asp:RangeValidator>
                                                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrvQuantity" TargetControlID="rvQuantity" HighlightCssClass="xError" />
                                                    <asp:HiddenField ID="hdnFactor" Value='<%# Eval("UpdatedBy") %>' runat="server" />
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </table>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Storage Type<br>-------<br>Location">
                            <ItemTemplate>
                                <asp:UpdatePanel ID="updPanelLoc" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <!--<div>
                                            <asp:DropDownList ID="ddlStorageType1" DataTextField="DefaultLookUpText" DataValueField="StorageTypeID"
                                                AutoPostBack="True" EnableViewState="true" runat="server" CssClass="xTextBox"
                                                OnSelectedIndexChanged="ddlStorageType_SelectedIndexChanged">
                                            </asp:DropDownList>
                                            <br />
                                            <asp:DropDownList ID="ddlLocation1" Visible="false" DataTextField="DefaultLookUpTextWithSpace"
                                                DataValueField="LocationID" AutoPostBack="False" EnableViewState="true" runat="server"
                                                CssClass="xTextBox">
                                            </asp:DropDownList>
                                        </div>-->
                                        <div>
                                            <asp:DropDownList ID="ddlStorageType" DataTextField="DataText"
                                                DataValueField="DataValue" AutoPostBack="True" EnableViewState="true" runat="server"
                                                CssClass="xTextBox" OnSelectedIndexChanged="ddlStorageType_SelectedIndexChanged"
                                                AppendDataBoundItems="true">
                                                <asp:ListItem Value="">Select Here</asp:ListItem>
                                            </asp:DropDownList>
                                            <br />
                                            <asp:DropDownList ID="ddlLocation" Visible="false" DataTextField="DataText"
                                                DataValueField="DataValue" AutoPostBack="False" EnableViewState="true" runat="server"
                                                CssClass="xTextBox" AppendDataBoundItems="true">
                                            </asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Stock Type">
                            <ItemTemplate>
                                <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <!--<asp:DropDownList runat="server" ID="ddlStockType1" DataTextField="DefaultLookUpText"
                                            DataValueField="StockTypeId" AutoPostBack="True" EnableViewState="true" CssClass="xTextBox"
                                            OnSelectedIndexChanged="ddlStockType_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <br />
                                        <asp:DropDownList ID="ddlSubStockType1" Visible="false" DataTextField="DefaultLookUpText"
                                            DataValueField="StockTypeId" EnableViewState="true" runat="server" CssClass="xTextBox">
                                        </asp:DropDownList>-->
                                        <asp:DropDownList runat="server" ID="ddlStockType"
                                            DataTextField="DataText" DataValueField="DataValue" AutoPostBack="True"
                                            EnableViewState="true" CssClass="xTextBox" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlStockType_SelectedIndexChanged">
                                        </asp:DropDownList>
                                        <br />
                                        <asp:DropDownList ID="ddlSubStockType" Visible="false" DataTextField="DataText"
                                            DataValueField="DataValue" EnableViewState="true" runat="server" CssClass="xTextBox">
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Batch No">
                            <ItemTemplate>
                                <asp:TextBox ID="txtBatchNo" Text='<%# Eval("BatchNo") %>' MaxLength="30" Width="60px"
                                    CssClass="xTextBox" runat="server"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Lot No">
                            <ItemTemplate>
                                <asp:TextBox ID="txtLotNo" Text='<%# Eval("LotNo") %>' MaxLength="30" Width="60px"
                                    CssClass="xTextBox" runat="server"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Expiry Date">
                            <ItemTemplate>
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
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <strong></strong>
                    </EmptyDataTemplate>
                </asp:GridView>
<%--                <asp:ObjectDataSource ID="objOrderLine" runat="server" SelectMethod="GetOrderLinesOrderHeaderIDIgnoreCancel"
                    SelectCountMethod="GetOrderLinesOrderHeaderIDIgnoreCancelCount" TypeName="QI.BLL.WMS.OrderLine">
                    <SelectParameters>
                        <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" />
                    </SelectParameters>
                </asp:ObjectDataSource>--%>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnRefresh" />
            </Triggers>
        </asp:UpdatePanel>
        <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
            DynamicLayout="true">
            <ProgressTemplate>
                <img border="0" src="../Images/Global/ProgressIndicator.gif" />
            </ProgressTemplate>
        </asp:UpdateProgress>
        <br />
    </asp:Panel>
    <asp:Button ID="btnPrintLMIDBarcode" ToolTip="LMID Barcode" Text="LMID Barcode" CssClass="xTextBox"
        runat="server" />
    &nbsp;
    <asp:Button ID="btnPrint" ToolTip="Unload List" Text="Print Unload List" CssClass="xTextBox"
        runat="server" />
    &nbsp;
    <asp:Button ID="btnPutawayList" Visible="false" ToolTip="Putaway list" Text="Print Putaway List"
        CssClass="xTextBox" runat="server" />
    &nbsp;
    <asp:Button ID="btnReceive" Font-Bold="true" ToolTip="Items Received" TabIndex="0"
        Text="Putaway" CssClass="xTextBox" runat="server" OnClick="btnReceive_Click" />
    &nbsp;
    <asp:Button ID="btnLMID" Visible="false" ToolTip="Putaway LMID" Text="Print Putaway LMID"
        CssClass="xTextBox" runat="server" />
    <asp:Button ID="btnRefresh" Style="display: none;" runat="server" CausesValidation="false"
        CssClass="xTextBox" Text="Refresh" OnClick="btnRefresh_Click" />

    <script language="javascript" type="text/javascript">

        function CheckAll(checkAllBox) {
            //var frm = document.forms['aspnetForm'];         
            var ChkState = checkAllBox.checked;

            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1) {
                    if (!e.disabled) {
                        e.checked = ChkState;
                    }
                }
            }

        }

        function CheckChanged() {
            // var frm = document.forms['aspnetForm'];                             
            var boolAllChecked;
            boolAllChecked = true;

            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                    if (!e.disabled) {
                    if (e.checked == false) {
                        boolAllChecked = false;
                        break;
                    }
                }
            }

            if (boolAllChecked == false) {
                document.getElementById("chkAll").checked = false;
            }
            else {
                document.getElementById("chkAll").checked = true;

            }
        }

        function printme() {
            document.getElementById("divNonprint").style.display = "none";
            window.print();
            document.getElementById("divNonprint").style.display = "inline";
            return false;
        }

        function OrderSplit(src) {
            parent.GetParentModelPopup1("Split Orderline", "<iframe src='Incoming/SplitOrder.aspx?chld_id=" + window.frameElement.id + "&vikatakavi=" + src + "' width='100%' height='500px' title='PO received details' ></iframe>");
            return false;
        }

        function PrintBarcode(src) {
            //parent.GetParentModelPopup1("Print Barcode","<iframe src='Incoming/SplitOrder.aspx?&vikatakavi=" + src + "' width='100%' height='500px' title='PO received details' ></iframe>"); 
            window.open("../Reports/IncomingReceiveLMID.aspx?vikatakavi=" + src, src, "height=250px, width=220px,scrollbars=no, toolbar=no,location=no, resizable=0");

        }

        function openWindow(src) {
            window.open("../Reports/LineRemarks.aspx?client=" + src, src, "height=250px, width=220px,scrollbars=no, toolbar=no,location=no, resizable=0");
        }



        function calculate(src) {

            var tempCntlSrc = src.split("rptUOM");
            var count = document.getElementById(tempCntlSrc[0] + "hdnUOMCount").value;
            var pendingQty = document.getElementById(tempCntlSrc[0] + "hdnQty").value;


            var eventRaiser = 1;
            var Qty = 0;
            var factor = 1;
            var factor1 = 1;
            var factor2 = 1;
            var factor3 = 1;

            for (var k = 0; k < parseInt(count); k++) {
                if (src == tempCntlSrc[0] + "rptUOM_ctl0" + k + "_txtQuantity") {
                    eventRaiser = k;
                    Qty = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl0" + k + "_txtQuantity").value;
                    k = parseInt(count);
                }
            }


            if (isNaN(Qty)) {
                document.getElementById(src).value = "0";
                calculate(src);
                //document.getElementById(src).focus();
            }
            else if (Qty == "") {
                document.getElementById(src).value = "0";
                calculate(src);
                //document.getElementById(src).focus();
            }
            else {
                if (Qty == "")
                    Qty = 0;
                document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = 0;
                if (parseInt(count) == 1) {
                    if (parseInt(pendingQty) < parseInt(Qty)) {
                        alert("You can not receive more than " + pendingQty + " Unit/s.");
                        document.getElementById(src).focus();
                    }
                    else {
                        document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
                    }
                    //factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;          
                }

                if (parseInt(count) == 2) {
                    factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;
                    factor1 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_hdnFactor").value;

                    var qty1 = 0;
                    var qty2 = 0;
                    var qty3 = 0;
                    var qty4 = 0;

                    if (parseInt(eventRaiser) == 0) {
                        if (parseInt(factor1) * parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = pendingQty;
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(factor1) * parseInt(pendingQty);
                            alert("You can not receive more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();

                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(factor1) * parseInt(Qty);
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(factor1) * parseInt(Qty);
                        }
                    }
                    else {
                        if (parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor1));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = pendingQty;
                            alert("You can not receive more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();
                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty) / parseInt(factor1)); ;
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
                        }
                    }
                }

                if (parseInt(count) == 3) {
                    factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;
                    factor1 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_hdnFactor").value;
                    factor2 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_hdnFactor").value;

                    if (parseInt(eventRaiser) == 0) {
                        if (parseInt(factor2) * parseInt(factor1) * parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor1) * parseInt(factor2)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = pendingQty;
                            alert("You can not receive more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();

                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2));
                        }
                    }
                    else if (parseInt(eventRaiser) == 1) {
                        if (parseInt(factor2) * parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor1) * parseInt(factor2)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = pendingQty;
                            alert("You can not receive more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();
                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty) / parseInt(factor1));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor2));
                        }
                    }
                    else {
                        if (parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor1) * parseInt(factor2)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = pendingQty;
                            alert("You can not receive more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();

                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty) / (parseInt(factor1) * parseInt(factor2)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty) / parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
                        }
                    }

                }

                if (parseInt(count) == 4) {
                    factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;
                    factor1 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_hdnFactor").value;
                    factor2 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_hdnFactor").value;
                    factor3 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_hdnFactor").value;

                    if (parseInt(eventRaiser) == 0) {
                        if (parseInt(factor3) * parseInt(factor2) * parseInt(factor1) * parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor1) * parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                            alert("You can not receive more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();
                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2) * parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2) * parseInt(factor3));
                        }
                    }
                    else if (parseInt(eventRaiser) == 1) {
                        if (parseInt(factor3) * parseInt(factor2) * parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor1) * parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                            alert("You can not receive more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();
                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty) / parseInt(factor1));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor2) * parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor2) * parseInt(factor3));
                        }
                    }
                    else if (parseInt(eventRaiser) == 2) {
                        if (parseInt(factor3) * parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor1) * parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                            alert("You can not receive more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();

                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty) / (parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty) / parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor3));
                        }
                    }
                    else {
                        if (parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor1) * parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                            alert("You can not receive more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();

                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty) / (parseInt(factor1) * parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty) / (parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
                        }
                    }
                }

            }


        } 
    </script>

    <script language="javascript" type="text/javascript">
        function Refresh() {
            document.getElementById("ctl00_MainContent_btnRefresh").click();
        }
    </script>

</asp:Content>
