<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    Async="true" CodeFile="UnPackShipmentN.aspx.cs" Inherits="Outgoing_UnPackShipmentN"
    Title="UnPack Shipment" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ctMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        function HideAndSeek(src) {
            if (src == "1") {
                document.getElementById("spanBtn").style.display = "none";
                document.getElementById("tblHide").style.display = "";
            }
            else {
                document.getElementById("tblHide").style.display = "none";
                document.getElementById("spanBtn").style.display = "inline";
            }
        }        
        function ScannerDetector() {
            var scannedValue = document.getElementById("ctl00_MainContent_txtAirwayBill").value;
            if (scannedValue.length > 8) {
                document.getElementById("ctl00_MainContent_txtAirwayBill").className = "xTextBox";
                document.getElementById("ctl00_MainContent_btnScanner").click();
            }
            else {
                setTimeout("ScannerDetector();", 500);
                document.getElementById("ctl00_MainContent_txtAirwayBill").className = "xError";
            }
        }
        function ViewShip(src) {
            parent.GetParentModelPopup1("SO View", "<iframe src='Outgoing/SOPackingView.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='Sales Order' ></iframe>");
            return false;
        }
        function StartWatcher() {
            setTimeout("ScannerDetector();document.getElementById('ctl00_MainContent_txtAirwayBill').focus();", 1000);
        }
        function CheckAll(checkAllBox) {
            var ChkState = checkAllBox.checked;
            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                    e.checked = ChkState;
            }
        }
        function CheckChanged() {
            var boolAllChecked;
            boolAllChecked = true;
            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                    if (e.checked == false) {
                    boolAllChecked = false;
                    break;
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
    </script>

    <div class="Section">
        Unpack Shipment</div>
    <p>
    </p>
    <p>
        Order Type
        <asp:DropDownList runat="server" ID="ddlPOType" onchange="HideAndSeek(this.value);"
            CssClass="xTextBox">
            <asp:ListItem Value="1">SO</asp:ListItem>
        </asp:DropDownList>
    </p>
    &nbsp;
    <asp:Button ID="btnShowAll" runat="server" Text="Show All" CausesValidation="false"
        CssClass="xTextBox" ToolTip="Show All" OnClick="btnShowAll_Click" />
    <br />
    <table id="tblHide" cellpadding="3" cellspacing="3" border="0" width="100%">
        <tr>
            <td colspan="2">
                <hr />
            </td>
        </tr>
        <tr>
            <td width="60px">
                Variable
                <br />
                Search
            </td>
            <td>
                <table cellpadding="4" cellspacing="3" border="0">
                    <tr>
                        <td>
                            Product<br />
                            <asp:TextBox ID="txtProduct" runat="server" CssClass="xTextBox" Width="503px"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="aceProduct" runat="server" TargetControlID="txtProduct"
                                MinimumPrefixLength="1" EnableCaching="true" CompletionSetCount="20" CompletionListItemCssClass="autocomplete_listItem"
                                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" DelimiterCharacters=";,:">
                            </ajaxToolkit:AutoCompleteExtender>
                            <ajaxToolkit:TextBoxWatermarkExtender ID="TBWE" runat="server"
                                TargetControlID="txtProduct"
                                WatermarkText="Enter Product name here"
                                WatermarkCssClass="xTextBox" />
                            <%-- 
                            <asp:DropDownList ID="ddlProdName" runat="server" EnableViewState="false" CssClass="xTextBox"
                                onchange="flipflop(this.value);">
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseProdName" runat="server" TargetControlID="ddlProdName" />
                            <asp:DropDownList ID="ddlProdCode" runat="server" EnableViewState="false" CssClass="xTextBox"
                                onchange="flipflop(this.value);">
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseProdCode" runat="server" TargetControlID="ddlProdCode" />
                            --%>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Year From
                            <asp:TextBox ID="txtYearFrom" runat="server" Columns="4" CssClass="xTextBox" />
                            <asp:CompareValidator ID="cvYearFrom" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtYearFrom" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvYearFrom" TargetControlID="cvYearFrom"
                                HighlightCssClass="xError" />
                            Week From
                            <asp:TextBox ID="txtWeekFrom" runat="server" Columns="2" CssClass="xTextBox" />
                            <asp:CompareValidator ID="cvWeekFrom" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtWeekFrom" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWeekFrom" TargetControlID="cvWeekFrom"
                                HighlightCssClass="xError" />
                            Year To
                            <asp:TextBox ID="txtYearTo" runat="server" Columns="4" CssClass="xTextBox" />
                            <asp:CompareValidator ID="cvYearTo" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtYearTo" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvYearTo" TargetControlID="cvYearTo"
                                HighlightCssClass="xError" />
                            Week To
                            <asp:TextBox ID="txtWeekTo" runat="server" Columns="2" CssClass="xTextBox" />
                            <asp:CompareValidator ID="cvWeekTo" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtWeekTo" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvToWeek" TargetControlID="cvWeekTo"
                                HighlightCssClass="xError" />
                            Ship No
                            <asp:TextBox ID="txtShipNo" runat="server" Columns="10" CssClass="xTextBox" />
                            <asp:CompareValidator ID="cvShipNo" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtShipNo" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipNo" TargetControlID="cvShipNo"
                                HighlightCssClass="xError" />
                        </td>
                    </tr>
                    <tr>
                        <td style="vertical-align: middle;">
                            Process No
                            <asp:TextBox ID="txtBatchNo" MaxLength="30" CssClass="xTextBox" runat="server"></asp:TextBox>
                            &nbsp;<span style="display: none"> LotNo
                                <asp:TextBox ID="txtLotNo" MaxLength="30" CssClass="xTextBox" runat="server"></asp:TextBox>
                            </span>Order Date
                            <asp:TextBox ID="txtOrderDate" runat="server" Columns="10" CssClass="xTextBox" />
                            <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                            <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false"
                                CssClass="MyCalendar" runat="server" TargetControlID="txtOrderDate" PopupButtonID="imgOrderDate" />
                            <asp:RegularExpressionValidator ValidationGroup="submit" ID="revOrderDate" EnableClientScript="true"
                                SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtOrderDate"
                                Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvOrderDate" ValidationGroup="submit" EnableClientScript="true"
                                SetFocusOnError="true" Display="None" ControlToValidate="txtOrderDate" Operator="DataTypeCheck"
                                Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate"
                                HighlightCssClass="xError" />
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:DropDownList ID="ddlCourier2" runat="server" DataTextField="Fullname" DataValueField="ID"
                                CssClass="xTextBox">
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseCouriers2" runat="server" TargetControlID="ddlCourier2" />
                            <asp:DropDownList ID="ddlValidCountryCountryCodeList" runat="server" DataTextField="DefaultLookUpText"
                                DataValueField="CountryCode" EnableViewState="true" CssClass="xTextBox" AppendDataBoundItems="true">
                                <asp:ListItem Value="">All Countries</asp:ListItem>
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseValidCountryCountryCodeList" runat="server"
                                TargetControlID="ddlValidCountryCountryCodeList" />
                            IRID
                            <asp:TextBox ID="txtIRID" runat="server" CssClass="xTextBox"></asp:TextBox>
                            &nbsp;
                            <asp:Button ID="btnVSearch" runat="server" Text="Search" CssClass="xTextBox" OnClick="btnVSearch_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <hr />
            </td>
        </tr>
        <tr>
            <td>
                Search By<br />
                Ship No
            </td>
            <td>
                <asp:TextBox ID="txtSearchValue" runat="server" CssClass="xTextBox"></asp:TextBox>
                <asp:Button ValidationGroup="vShip" CssClass="xTextBox" Text="Add to Bulk Search List"
                    runat="server" ID="btnAddSearchByShip" OnClick="btnAddSearch_Click" />
                <asp:FileUpload CssClass="xTextBox" ID="fuShipNoUpload" runat="server" />
                &nbsp;
                <asp:Button ID="Button1" CssClass="xTextBox" Text="Upload Ship Nos" runat="server"
                    OnClick="btnUpdateShipNo_Click"></asp:Button>
                &nbsp;<asp:Button ID="Button2" CssClass="xTextBox" Text="Download Search Template"
                    runat="server" OnClick="btnDownloadShip_Click"></asp:Button>
                <asp:RequiredFieldValidator ValidationGroup="vShip" ID="rfvSearchShip" EnableClientScript="true"
                    SetFocusOnError="true" ControlToValidate="txtSearchValue" Display="None" ErrorMessage=" Please Enter the Ship No"
                    runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvSearchShip" TargetControlID="rfvSearchShip"
                    HighlightCssClass="xError" />
                <asp:RegularExpressionValidator ValidationGroup="vShip" ID="revSearchShip" EnableClientScript="true"
                    SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtSearchValue"
                    Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSearchShip" TargetControlID="revSearchShip"
                    HighlightCssClass="xError" />
                <asp:CompareValidator ValidationGroup="vShip" ID="cvSearchShip" EnableClientScript="true"
                    SetFocusOnError="true" Display="None" ControlToValidate="txtSearchValue" Operator="DataTypeCheck"
                    Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSearchShip" TargetControlID="cvSearchShip"
                    HighlightCssClass="xError" />
                <br />
                <asp:UpdatePanel ID="updPanelSearchShip" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <table cellpadding="2" cellspacing="2" border="0">
                            <tr>
                                <td rowspan="2">
                                    <asp:ListBox Width="200px" Height="50px" Visible="false" CssClass="xTextBox" runat="server"
                                        ID="lstSearchValues"></asp:ListBox>
                                </td>
                                <td>
                                    <asp:Button Visible="false" ID="btnRemoveSearchByShip" Text="Remove From Search"
                                        CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Remove Selected Item from list"
                                        OnClick="btnBultSearchRomove_Click" Width="150px"/>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Button ID="btnSSearch" runat="server" Text="Search By ShipNos" CssClass="xTextBox"
                                        Visible="false" OnClick="btnSSearch_Click" Width="150px"/>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnAddSearchByShip" />
                    </Triggers>
                </asp:UpdatePanel>
                <ajaxToolkit:UpdatePanelAnimationExtender ID="updPanelSearchShipExt" runat="server"
                    TargetControlID="updPanelSearchShip">
                    <Animations>
                          <OnUpdating>
                                 <Sequence>
                                    <ScriptAction Script="parent.GetActionBlockerModelPopupON();" />
                                </Sequence>
                          </OnUpdating>
                          <OnUpdated>
                                 <Sequence>
                                    <ScriptAction Script="parent.GetActionBlockerModelPopupOFF();" />
                                </Sequence>
                           </OnUpdated>
                    </Animations>
                </ajaxToolkit:UpdatePanelAnimationExtender>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <hr />
            </td>
        </tr>
        <tr>
            <td>
                Search By<br />
                Product
            </td>
            <td>
            <asp:TextBox ID="txtSProduct" runat="server" CssClass="xTextBox" Width="500px"></asp:TextBox>
            <ajaxToolkit:AutoCompleteExtender ID="aceSProduct" runat="server" TargetControlID="txtSProduct"
                MinimumPrefixLength="1" EnableCaching="true" CompletionSetCount="20" CompletionListItemCssClass="autocomplete_listItem"
                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" DelimiterCharacters=";,:">
            </ajaxToolkit:AutoCompleteExtender>
            <ajaxToolkit:TextBoxWatermarkExtender ID="TBWE1" runat="server"
                TargetControlID="txtSProduct"
                WatermarkText="Enter Product name here"
                WatermarkCssClass="xTextBox" />            
            <%--
                <asp:DropDownList ID="ddlProdName1" runat="server" EnableViewState="false" CssClass="xTextBox"
                    onchange="flipflop1(this.value);">
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="lseProdName1" runat="server" TargetControlID="ddlProdName1" />
                <asp:DropDownList ID="ddlProdCode1" runat="server" EnableViewState="false" CssClass="xTextBox"
                    onchange="flipflop1(this.value);">
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="lseProdCode1" runat="server" TargetControlID="ddlProdCode1" />
             --%>
                <asp:Button CssClass="xTextBox" Text="Add to Bulk Search List" runat="server" ID="btnProductToSearchList"
                    OnClick="btnAddSearch_Click" />
                <br />
                <asp:UpdatePanel ID="updPanelSearchProd" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <table cellpadding="2" cellspacing="2" border="0">
                            <tr>
                                <td rowspan="2">
                                    <asp:ListBox Width="300px" Visible="false" CssClass="xTextBox" runat="server" 
                                        ID="lstProducts" Height="48px">
                                    </asp:ListBox>
                                </td>
                                <td>
                                    <asp:Button Visible="false" ID="btnRemoveSearchByProd" runat="server" Text="Remove From List"
                                        CausesValidation="false" CssClass="xTextBox" ToolTip="Remove Selected Item from list"
                                        OnClick="btnBultSearchRomove_Click" Width="150px" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Button ID="btnPSearch" runat="server" Text="Search By Products" CssClass="xTextBox"
                                        Visible="false" OnClick="btnPSearch_Click" Width="150px"/>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnProductToSearchList" />
                    </Triggers>
                </asp:UpdatePanel>
                <ajaxToolkit:UpdatePanelAnimationExtender ID="updPanelSearchProdExt" runat="server"
                    TargetControlID="updPanelSearchProd">
                    <Animations>
                          <OnUpdating>
                                 <Sequence>
                                    <ScriptAction Script="parent.GetActionBlockerModelPopupON();" />
                                </Sequence>
                          </OnUpdating>
                          <OnUpdated>
                                 <Sequence>
                                    <ScriptAction Script="parent.GetActionBlockerModelPopupOFF();" />
                                </Sequence>
                           </OnUpdated>
                    </Animations>
                </ajaxToolkit:UpdatePanelAnimationExtender>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <hr />
            </td>
        </tr>
    </table>
    <br />
    <br />
    <asp:FileUpload CssClass="xTextBox" ID="fuExcel" runat="server" />
    &nbsp;
    <asp:Button ID="btnCheckAWB" runat="server" CssClass="xTextBox" Text="Check AWB"
        OnClick="btnCheckAWB_Click"></asp:Button>
    &nbsp;<asp:Button ID="btnDownload" CssClass="xTextBox" Text="Download AWB Template"
        runat="server" OnClick="btnDownload_Click"></asp:Button>
    <br />
    <br />
    <asp:UpdatePanel ID="udpMain" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            Airway Bill No.
            <asp:TextBox runat="server" ID="txtAirwayBill"></asp:TextBox>
            &nbsp;
            <div style="display: none;">
                Product LMID
                <asp:TextBox runat="server" ID="txtLMID"></asp:TextBox></div>
            <asp:Button runat="server" ID="btnScanner" OnClick="btnScanner_Click" CssClass="xTextBox"
                Text="Check AWB No"></asp:Button>
            <asp:Label runat="server" ID="lblMsg" ForeColor="Red"></asp:Label>
            <br />
            <br />
            <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" AutoGenerateColumns="False"
                AllowPaging="true" PageSize="20" BorderWidth="0px" CellPadding="3" CellSpacing="1"
                CssClass="grid-view" OnRowCreated="gvwOrderLine_RowCreated" OnRowCommand="gvwOrderLine_RowCommand"
                OnDataBound="gvwOrderLine_DataBound" OnRowDataBound="gvwOrderLine_RowDataBound"
                OnPageIndexChanging="gvwOrderLine_PageIndexChanging">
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
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnView" Visible='<%# this.IsInRole(QI.Modules.Unpack, QI.AccessLevel.ReadAccess) %>'
                                ToolTip="View The Order Status" Text="View" CssClass="xTextBox" runat="server"
                                OnClientClick='<%# ViewShip(Eval("OrderHeaderID").ToString()) %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="TransNo" HeaderText="Trans No" />
                    <asp:TemplateField HeaderText="Ship No">
                        <ItemTemplate>
                            <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("ShipNo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Received Date" SortExpression="OrderDate">
                        <ItemTemplate>
                            <%# Eval("ReceivedDate", "{0:d}")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Product" HeaderText="Product" />
                    <asp:BoundField DataField="Qty" HeaderText="Quantity" />
                    <asp:BoundField DataField="Status" HeaderText="Status" />
                    <asp:BoundField DataField="Country" HeaderText="Country" />
                    <asp:BoundField DataField="Courier" HeaderText="Courier" />
                    <asp:TemplateField HeaderText="Airawy Bill No">
                        <ItemTemplate>
                            <asp:Label ID="lblAWBNo" runat="server" Text='<%# Eval("AWBNo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="IRID" HeaderText="IRID" />
                    <asp:BoundField DataField="Year" HeaderText="Year" />
                    <asp:BoundField DataField="Week" HeaderText="Week" />
                </Columns>
                <RowStyle HorizontalAlign="Center" />
                <EmptyDataTemplate>
                    <strong>No Orders to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnShowAll" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="btnVSearch" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="btnSSearch" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="btnPSearch" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="btnUnpack"/>
        </Triggers>
    </asp:UpdatePanel>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="updPnlExtender" runat="server" TargetControlID="udpMain">
        <Animations>
          <OnUpdating>
                 <Sequence>
                    <ScriptAction Script="parent.GetActionBlockerModelPopupON();" />
                </Sequence>
          </OnUpdating>
          <OnUpdated>
                 <Sequence>
                    <ScriptAction Script="parent.GetActionBlockerModelPopupOFF();" />
                </Sequence>
           </OnUpdated>
        </Animations>
    </ajaxToolkit:UpdatePanelAnimationExtender>
    &nbsp; &nbsp;
    <asp:Button ID="btnUnpack" runat="server" CssClass="xTextBox" ToolTip="Unpack Shipment"
        Text="Unpack" OnClick="btnUnpack_Click" />&nbsp;
    <asp:Button ID="btnExport" runat="server" CssClass="xTextBox" ToolTip="Export to Excel"
        Text="Export to Excel" OnClick="btnExport_Click" />&nbsp; 
</asp:Content>
<asp:Content ID="ctFooter" ContentPlaceHolderID="cpFooter" runat="Server">
</asp:Content>
