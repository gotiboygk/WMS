<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="SubContractPOIssueReceive.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_SubContractPOIssueReceive" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Incoming - Receiving</div>
    <asp:Button ID="btnAdd" Text="Back to list" CausesValidation="false" CssClass="xTextBox"
        runat="server" ToolTip="Back to list" OnClick="btnAdd_Click" />
    <p>
    </p>
    <strong>&nbsp; PO Header:</strong>
    <br />
    <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" AutoGenerateColumns="False"
        DataSourceID="objOrderHeader" BorderWidth="0px" CellPadding="3" CellSpacing="1"
        CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated" OnRowCommand="gvwOrderHeader_RowCommand"
        OnDataBound="gvwOrderHeader_DataBound">
        <Columns>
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
    </asp:GridView>
    <asp:ObjectDataSource ID="objOrderHeader" runat="server" SelectMethod="GetOrderHeaderByID"
        TypeName="QI.BLL.WMS.OrderHeader">
        <SelectParameters>
            <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" Type="Int64" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <br />
    <table cellpadding="0" cellspacing="0" border="0" width="100%">
        <tr valign="top">
            <td>
                Receiving Date
            </td>
            <td>
                <asp:TextBox ID="txtOrderDate" runat="server" Columns="10" CssClass="xTextBox" />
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
                Document Ref.
            </td>
            <td>
                <asp:TextBox ID="txtDocumentReference" ReadOnly="false" Columns="25" Rows="2" TextMode="MultiLine"
                    MaxLength="30" CssClass="xTextBox" runat="server" />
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
                Custom Description
            </td>
            <td>
                <asp:TextBox ID="txtExternalReference" ReadOnly="false" Columns="25" Rows="2" TextMode="MultiLine"
                    MaxLength="30" CssClass="xTextBox" runat="server" />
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
                Air Way Bill No.
            </td>
            <td>
                <asp:TextBox ID="txtForwardOrderRef" ReadOnly="false" Columns="25" Rows="2" TextMode="MultiLine"
                    MaxLength="30" CssClass="xTextBox" runat="server" />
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
    <br />
    <strong>&nbsp; PO Details:</strong>
    <br />

    <script language="javascript" type="text/javascript">
        function callManaulPick(productid, balqty, flag) {
            parent.GetParentModelPopup1('Manual Pick', '<iframe src=\'Incoming/SubContractPOIssueManualReceive.aspx?chld_id=' + window.frameElement.id + '&ProductID=' + productid + '&qty=' + balqty + '&Edit=' + flag + '\' width=\'100%\' height=\'500px\' title=\'Manual Pick\' ></iframe>');
        }
    </script>

    <div id="DivOrderLine" runat="server">
        <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" AutoGenerateColumns="False"
            DataSourceID="objOrderLine" BorderWidth="0px" CellPadding="3" CellSpacing="1"
            CssClass="grid-view" OnRowCreated="gvwOrderLine_RowCreated" OnRowCommand="gvwOrderLine_RowCommand"
            OnSelectedIndexChanged="gvwOrderLine_SelectedIndexChanged" OnDataBound="gvwOrderLine_DataBound"
            OnRowDataBound="gvwOrderLine_RowDataBound">
            <Columns>
                <asp:TemplateField>
                    <ItemTemplate>
                        <%--<a href="javascript:expandcollapse('div<%# Eval("OrderLineID") %>');"> >></a>--%>
                        <%--<a href="javascript:expandcollapse('div<%# Eval("OrderLineID") %>AltBom');"> >></a>--%>
                        <asp:HiddenField runat="server" ID="hdnOrderLineID" Value='<%# Eval("OrderLineID") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Select">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelect" runat="server" Checked="false" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField Visible="false" HeaderText="Pick">
                    <ItemTemplate>
                        <asp:Button ID="btnManualPick" runat="server" Text="Manaul Pick" OnClientClick='<%# "callManaulPick(" + Eval("SubProductSupplimentID") + " , " +  String.Format("{0}", (Convert.ToInt32(Eval("SubQuantity")) - Convert.ToInt32(Eval("ReceivedSubContractQty")))) + " , 0 ); return false;" %>'
                            CommandName="select" CommandArgument='<%# Eval("SubProductSupplimentID") %>'
                            CssClass="xTextBox" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:Button ID="btnView" Visible='<%# this.IsInRole(QI.Modules.SubContractPO_Issue, QI.AccessLevel.ReadAccess) %>'
                            ToolTip="View Received History" Text="History" CssClass="xTextBox" runat="server"
                            OnClientClick='<%# ViewShip(Eval("OrderLineID").ToString()) %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Product Code" SortExpression="ProductSupplimentID">
                    <ItemTemplate>
                        <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                            <%#Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
                        </a>
                    </ItemTemplate>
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
                <asp:TemplateField HeaderText="SubProduct Code" SortExpression="SubProductSupplimentID">
                    <ItemTemplate>
                        <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                            <%#Eval("ProductSupplimentBySubProductSupplimentID.ProductID")%>
                        </a>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Sub Product" SortExpression="SubProductSupplimentID">
                    <ItemTemplate>
                        <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                            <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                        </a>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Subproduct Qty<br>-------<br>Deducted Qty" SortExpression="Quantity">
                    <ItemTemplate>
                        <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server"></asp:Label>
                        <%#Eval("UnitOfMeasureBySUOM.DefaultLookUpText")%>
                        <br />
                        --------<br />
                        <asp:Label ID="lblRecQuantity" Text='<%# Eval("ReceivedSubContractQty") %>' runat="server"></asp:Label>
                        <%#Eval("UnitOfMeasureBySUOM.DefaultLookUpText")%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Qty to be<br>Deducted">
                    <ItemTemplate>
                        <asp:Label ID="lblBalQty" Text='<%# String.Format("{0}", Convert.ToInt32(Eval("SubQuantity")) - Convert.ToInt32(Eval("ReceivedSubContractQty"))) %>'
                            runat="server"></asp:Label>
                        <%#Eval("UnitOfMeasureBySUOM.DefaultLookUpText")%>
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
                <asp:TemplateField HeaderText="Qty to be<br>Deducted" SortExpression="Status">
                    <ItemTemplate>
                        <asp:HiddenField ID="hdnProdID" Value='<%# Eval("SubProductSupplimentID") %>' runat="server" />
                        <asp:HiddenField ID="hdnQty" Value='<%# String.Format("{0}", Convert.ToInt32(Eval("SubQuantity")) - Convert.ToInt32(Eval("ReceivedSubContractQty"))) %>'
                            runat="server" />
                        <asp:HiddenField ID="hdnUOMCount" Value='<%# Eval("ProductSupplimentBySubProductSupplimentID.ProductUOMList.Count") %>'
                            runat="server" />
                        <asp:HiddenField ID="hdnReceiveQty" Value="0" runat="server" />
                        <table cellpadding="0" cellspacing="0" border="0" width="100%">
                            <asp:Repeater ID="rptUOM" runat="server" OnItemDataBound="rptUOM_ItemDataBound">
                                <ItemTemplate>
                                    <tr>
                                        <td>
                                            <%# Eval("DefaultLookUpText")%>
                                            (<%# Eval("UpdatedBy") %>)
                                        </td>
                                        <td align="right">
                                            <asp:TextBox ID="txtQuantity" onblur="calculate(this.id);" ReadOnly="false" Columns="6"
                                                Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server" />
                                            <asp:HiddenField ID="hdnFactor" Value='<%# Eval("UpdatedBy") %>' runat="server" />
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </table>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <ItemTemplate>
                        <tr>
                            <td colspan="100%" align="center">
                                <div id="div<%# Eval("OrderLineID") %>" style="display: none; position: relative;
                                    left: 15px; overflow: auto; width: 97%">
                                    <asp:Panel Width="100%" ID="panelGrid" runat="server" Visible="true">
                                        <asp:GridView ID="gvwInventory" runat="server" CssClass="grid-view" OnRowCreated="gvwInventory_RowCreated"
                                            CellSpacing="1" CellPadding="3" BorderWidth="0px" AutoGenerateColumns="False"
                                            DataKeyNames="LMID" OnDataBound="gvwInventory_DataBound" OnRowCommand="gvwInventory_RowCommand"
                                            AllowSorting="false" AllowPaging="false">
                                            <Columns>
                                                <asp:TemplateField HeaderText="S.No">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Available Qty" SortExpression="Quantity">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server"></asp:Label>
                                                        <%#Eval("UnitOfMeasureByUOM.DefaultLookUpText")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Location" SortExpression="LocationID">
                                                    <ItemTemplate>
                                                        <%#Eval("LocationByLocationID.DefaultLookUpText")%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Pick Qty">
                                                    <ItemTemplate>
                                                        <asp:Label ID="txtQty" Text='<%# Eval("UpdatedBy") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <EmptyDataTemplate>
                                                <strong>No Inventory to show.</strong></EmptyDataTemplate>
                                        </asp:GridView>
                                        <br />
                                        <%--<asp:Button  ID="btnConfirm" CommandArgument='<%# Eval("SubProductSupplimentID") %>' CommandName="EditPicking" OnClientClick='<%# "callManaulPick(" + Eval("SubProductSupplimentID") + " , " +  String.Format("{0}", (Convert.ToInt32(Eval("SubQuantity")) - Convert.ToInt32(Eval("ReceivedSubContractQty")))) + " , 0 ); return false;" %>'  Text="Modify Manual Pick" runat="server" CssClass="xTextBox" />
                             &nbsp;
                             <asp:Button  ID="btnCancel"  CommandArgument='<%# Eval("SubProductSupplimentID") %>' CommandName="CancelPicking" Text="Remove Manual Pick" runat="server" CssClass="xTextBox" />--%>
                                    </asp:Panel>
                                </div>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <ItemTemplate>
                        <tr>
                            <td colspan="100%" align="center">
                                <div id="div<%# Eval("OrderLineID") %>AltBom" style="display: none; position: relative;
                                    left: 15px; overflow: auto; width: 97%">
                                    <asp:Panel Width="100%" ID="panelGrid1" runat="server" Visible="true">
                                        <asp:GridView ID="gvwComponent" runat="server" CssClass="grid-view" OnRowCreated="gvwComponent_RowCreated"
                                            CellSpacing="1" CellPadding="3" BorderWidth="0px" AutoGenerateColumns="False"
                                            OnDataBound="gvwComponent_DataBound" OnRowCommand="gvwComponent_RowCommand" OnRowDataBound="gvwComponent_RowDataBound"
                                            AllowSorting="false" AllowPaging="false">
                                            <Columns>
                                                <asp:TemplateField HeaderText="S.No">
                                                    <ItemTemplate>
                                                        <%# Container.DataItemIndex + 1 %>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Bom Product">
                                                    <ItemTemplate>
                                                        <asp:HiddenField runat="server" ID="hdnAssemblyID" Value='<%# Eval("ProductSupplimentByProductID.ProductSupplimentID") %>' />
                                                        <asp:Label runat="server" ID="hdnAssemblyText" Text='<%# Eval("ProductSupplimentByProductID.DefaultLookupText") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Alternative Bom Product">
                                                    <ItemTemplate>
                                                        <asp:DropDownList ID="ddlAltProduct" DataTextField="DefaultLookUpText" DataValueField="ProductID"
                                                            EnableViewState="true" runat="server" CssClass="xTextBox" Enabled="false" AppendDataBoundItems="true">
                                                            <asp:ListItem Value="">Select Alternative Product</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlAltProduct" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <EmptyDataTemplate>
                                                <strong>No Bom Product to show.</strong></EmptyDataTemplate>
                                        </asp:GridView>
                                        <br />
                                    </asp:Panel>
                                </div>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <strong>No Order Line to show.</strong>
            </EmptyDataTemplate>
        </asp:GridView>
        <asp:Button ID="btnRefresh" Style="display: none;" runat="server" CausesValidation="false"
            CssClass="xTextBox" Text="Refresh" OnClick="btnRefresh_Click" />
        <asp:ObjectDataSource ID="objOrderLine" runat="server" SelectMethod="GetOrderLinesOrderHeaderID"
            SelectCountMethod="GetOrderLinesOrderHeaderIDCount" TypeName="QI.BLL.WMS.OrderLine">
            <SelectParameters>
                <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" Type="Int64" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <br />
        <asp:Button ID="btnUnload" ToolTip="Items Unloaded" Text="Unload" CssClass="xTextBox"
            runat="server" OnClick="btnReceive_Click" OnClientClick="parent.GetActionBlockerModelPopupON();" />
    </div>

    <script language="javascript" type="text/javascript">
        function ViewShip(src) {
            parent.GetParentModelPopup1("Unload List", "<iframe src='Incoming/ViewReceive.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='Unload List' ></iframe>");
            return false;
        }
        function expandcollapse(src) {
            var element = document.getElementById(src);
            element.style.display = (element.style.display == "none") ? "block" : "none";
        }
        function disableButtonOnClick(oButton, sButtonText, sCssClass) {
            oButton.disabled = true;
        }
        function CallChildAction(src) {
            parent.CallChildAction(src, 'Refresh');
            parent.CloseParentModelPopup();
        }
        function Refresh() {
            document.getElementById("ctl00_MainContent_btnRefresh").click();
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
                        alert("You can not receive more than " + pendingQty + " Units.");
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
                            alert("You can not receive more than " + pendingQty + " Units.");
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
                            alert("You can not receive more than " + pendingQty + " Units.");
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
                            alert("You can not receive more than " + pendingQty + " Units.");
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
                            alert("You can not receive more than " + pendingQty + " Units.");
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
                            alert("You can not receive more than " + pendingQty + " Units.");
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
                            alert("You can not receive more than " + pendingQty + " Units.");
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
                            alert("You can not receive more than " + pendingQty + " Units.");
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
                            alert("You can not receive more than " + pendingQty + " Units.");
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
                            alert("You can not receive more than " + pendingQty + " Units.");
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

</asp:Content>
