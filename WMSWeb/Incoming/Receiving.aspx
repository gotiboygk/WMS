<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="Receiving.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_Receiving1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="Flan.Controls" Namespace="Flan.Controls" TagPrefix="cc1" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Incoming - Receiving</div>
    <asp:UpdatePanel runat="server" ID="UpdatePanel1">
        <ContentTemplate>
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
            <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" AutoGenerateColumns="False"
                DataSourceID="objOrderLine" BorderWidth="0px" CellPadding="3" CellSpacing="1"
                CssClass="grid-view" OnRowCreated="gvwOrderLine_RowCreated" OnRowCommand="gvwOrderLine_RowCommand"
                OnDataBound="gvwOrderLine_DataBound" OnRowDataBound="gvwOrderLine_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnView" Visible='<%# this.IsInRole(QI.Modules.Search_PO, QI.AccessLevel.ReadAccess) %>'
                                ToolTip="View Received History" Text="History" CssClass="xTextBox" runat="server"
                                OnClientClick='<%# ViewShip(Eval("OrderLineID").ToString()) %>' />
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
                    <asp:TemplateField HeaderText="Sub Product" SortExpression="SubProductSupplimentID">
                        <ItemTemplate>
                            <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                                <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                            </a>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Subproduct Qty<br>-------<br>Received Qty" SortExpression="Quantity">
                        <ItemTemplate>
                            <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server"></asp:Label>
                            <%#Eval("UnitOfMeasureBySUOM.DefaultLookUpText")%>
                            <br />
                            --------<br />
                            <asp:Label ID="lblRecQuantity" Text='<%# Eval("ReceivedQty") %>' runat="server"></asp:Label>
                            <%#Eval("UnitOfMeasureBySUOM.DefaultLookUpText")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Qty to be Received">
                        <ItemTemplate>
                            <%# String.Format("{0}", Convert.ToInt32(Eval("SubQuantity")) - Convert.ToInt32(Eval("ReceivedQty"))) %>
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
                    <asp:TemplateField HeaderText="Receiving Qty" SortExpression="Status">
                        <ItemTemplate>
                            <asp:HiddenField ID="hdnQty" Value='<%# String.Format("{0}", Convert.ToInt32(Eval("SubQuantity")) - Convert.ToInt32(Eval("ReceivedQty"))) %>'
                                runat="server" />
                            <asp:HiddenField ID="hdnUOMCount" Value='<%# Eval("ProductSupplimentBySubProductSupplimentID.ProductUOMList.Count") %>'
                                runat="server" />
                            <asp:HiddenField ID="hdnReceiveQty" Value="0" runat="server" />
                            <table cellpadding="0" cellspacing="0" border="0" width="100%">
                                <asp:Repeater ID="rptUOM" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <%# Eval("DefaultLookUpText")%>
                                                (<%# Eval("UpdatedBy") %>)
                                            </td>
                                            <td align="right">
                                                <asp:TextBox ID="txtQuantity" Text='<%# GetQuantity() %>' onblur="calculate(this.id);"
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
                </Columns>
                <EmptyDataTemplate>
                    <strong>No Order Line to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
            <asp:ObjectDataSource ID="objOrderLine" runat="server" SelectMethod="GetOrderLinesOrderHeaderID"
                SelectCountMethod="GetOrderLinesOrderHeaderIDCount" TypeName="QI.BLL.WMS.OrderLine">
                <SelectParameters>
                    <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" Type="Int64" />
                </SelectParameters>
            </asp:ObjectDataSource>
            <br />
            <asp:Button ID="btnUnload" OnClientClick="this.style.display ='none'; if (!Page_ClientValidate('')) { this.style.display ='inline'; return false;} if (!confirm('Are you sure you want to unload this record?')) { this.style.display ='inline'; return false;}"
                ToolTip="Items Unloaded" Text="Unload" CssClass="xTextBox" runat="server" OnClick="btnReceive_Click" />
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnUnload" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" AssociatedUpdatePanelID="UpdatePanel1" runat="server"
        DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <div>
                <img border="0" src="../Images/Global/ProgressIndicator.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <cc1:UpdateProgressOverlayExtender ID="UpdateProgressOverlayExtender3" runat="server"
        CssClass="updateProgress" TargetControlID="udProgress" OverlayType="Browser" />

    <script language="javascript" type="text/javascript">
        function ViewShip(src) {
            parent.GetParentModelPopup1("Unload List", "<iframe src='Incoming/ViewReceive.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='Unload List' ></iframe>");
            return false;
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
