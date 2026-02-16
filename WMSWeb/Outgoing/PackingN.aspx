<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    EnableEventValidation="false" CodeFile="PackingN.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_packing_goods" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Packing Goods</div>
    <p>
    </p>
    <%-- 
    <asp:Button ID="btnRefreshProd" Style="display: none;" runat="server" CausesValidation="false"
        CssClass="xTextBox" Text="Refresh" OnClick="btnRefreshProd_Click" />--%>

    <script language="javascript" type="text/javascript">
        function RefreshProd() {
            document.getElementById("ctl00_MainContent_btnRefreshProd").click();
        }

        // Added by Jay Chung (2011-2-9)
        function GetReport(src, title, myshipno) {
            if (src == null) src = "";
            if (src != "") {
                parent.document.getElementById('patentModelpopupTitle').innerHTML = title;
                parent.document.getElementById('divParentModelPopContent').innerHTML = "<iframe src='" + src + "?MyShipNo=" + myshipno + "' width='100%' height='500px' title='" + title + "' ></iframe>";
                parent.GetParentModelPopup();
            }
        }
        function ScannerDetector() {
            var scannedValue = document.getElementById("ctl00_MainContent_txtScanner").value;
            if (scannedValue.length == 12) {
                document.getElementById("ctl00_MainContent_btnScanner").click();
            }
            else
                setTimeout("ScannerDetector();", 500);
        }

        setTimeout("ScannerDetector();", 1000);

        function callPost() {
            document.getElementById('ctl00_MainContent_btnPacked1').click();
            return false;
        }

        function CheckAll(checkAllBox) {
            //var frm = document.forms['aspnetForm'];         
            var ChkState = checkAllBox.checked;

            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                    e.checked = ChkState;

            }

        }

        function CheckChanged() {
            // var frm = document.forms['aspnetForm'];                             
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
        function flipflop(src) {
            document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
            document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value = src;
        }

        function flipflop1(src) {
            document.getElementById("ctl00_MainContent_ddlProductCode1").value = src;
            document.getElementById("ctl00_MainContent_ddlProductName1").value = src;
        }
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
    </script>

    <p>
        Order Type
        <asp:DropDownList runat="server" ID="ddlPOType" onchange="HideAndSeek(this.value);"
            CssClass="xTextBox">
            <asp:ListItem Value="1">SO</asp:ListItem>
        </asp:DropDownList>
        &nbsp; <span id="spanBtn" style="display: none;">
            <asp:Button ID="btnSearchTransfer" Text="Search" CausesValidation="false" CssClass="xTextBox"
                runat="server" ToolTip="Search" OnClick="btnSearchTransfer_Click" />
        </span>&nbsp;
        <asp:Button ID="btnShowAll" Text="Show All" CausesValidation="false" CssClass="xTextBox"
            runat="server" ToolTip="Show All" OnClick="btnShowAll_Click" />
        <br />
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
                            <asp:TextBox ID="txtProduct" runat="server" CssClass="xTextBox" Width="490px"></asp:TextBox>
                            <ajaxToolkit:AutoCompleteExtender ID="aceProduct" runat="server" TargetControlID="txtProduct"
                                MinimumPrefixLength="1" EnableCaching="true" CompletionSetCount="20" CompletionListItemCssClass="autocomplete_listItem"
                                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" DelimiterCharacters=";,:">
                            </ajaxToolkit:AutoCompleteExtender>
                            <ajaxToolkit:TextBoxWatermarkExtender runat="server" TargetControlID="txtProduct" WatermarkText="Enter product name here" WatermarkCssClass="xTextBox"></ajaxToolkit:TextBoxWatermarkExtender>
                            <%-- 
                                <asp:DropDownList onchange="flipflop(this.value);" ID="ddlProductSupplimentProductSupplimentIDList"
                                    DataTextField="DefaultLookUpText" DataValueField="ProductSupplimentID" EnableViewState="false"
                                    runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                                    <asp:ListItem Value="">Select Product(By Name)</asp:ListItem>
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
                                    runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />
                                <asp:DropDownList onchange="flipflop(this.value);" ID="ddlProductCode" DataTextField="ProductID"
                                    DataValueField="ProductSupplimentID" EnableViewState="false" runat="server" CssClass="xTextBox"
                                    AppendDataBoundItems="true">
                                    <asp:ListItem Value="">Select Product(By Code)</asp:ListItem>
                                </asp:DropDownList>
                             --%>
                             <%--
                                <asp:Button ID="btnSearch"   OnClientClick="javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;"  Text="Select Product" runat="server" />&nbsp;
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
                                <asp:TextBox ID="txtToWeek" runat="server" Columns="2" CssClass="xTextBox" />
                                <asp:CompareValidator ID="cvToWeek" EnableClientScript="true" SetFocusOnError="true"
                                    Display="None" ControlToValidate="txtToWeek" Operator="DataTypeCheck" Type="Integer"
                                    ErrorMessage=" Please enter a valid Integer Value" runat="server" />
                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvToWeek" TargetControlID="cvToWeek"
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
<%--                                &nbsp; User
                                <asp:DropDownList ID="ddlUserUserIDList" DataSourceID="objUserList" DataTextField="DefaultLookUpText"
                                    DataValueField="UserID" AutoPostBack="false" EnableViewState="true" runat="server"
                                    CssClass="xTextBox" AppendDataBoundItems="true">
                                    <asp:ListItem Value="">Select User</asp:ListItem>
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="lseUserUserIDList" runat="server" TargetControlID="ddlUserUserIDList" />
                                <asp:ObjectDataSource ID="objUserList" runat="server" SelectMethod="GetWarehouseUsersWarehouseID"
                                    TypeName="QI.BLL.WMS.WarehouseUser">
                                    <SelectParameters>
                                        <asp:SessionParameter Name="warehouseSupplID" SessionField="WarehouseID" />
                                    </SelectParameters>
                                </asp:ObjectDataSource>--%>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:DropDownList ID="ddlValidCountryCountryCodeList" DataSourceID="objValidCountryList"
                                    DataTextField="DefaultLookUpText" DataValueField="CountryCode" EnableViewState="true"
                                    runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                                    <asp:ListItem Value="">All Countries</asp:ListItem>
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="lseValidCountryCountryCodeList" runat="server"
                                    TargetControlID="ddlValidCountryCountryCodeList" />
                                <asp:ObjectDataSource ID="objValidCountryList" runat="server" SelectMethod="GetValidCountries"
                                    TypeName="QI.BLL.Inventory.ValidCountry"></asp:ObjectDataSource>
                                IRID
                                <asp:TextBox ID="txtIRID" runat="server" CssClass="xTextBox"></asp:TextBox>
                                <asp:Button ID="btnGo" Text="Search" CausesValidation="true" CssClass="xTextBox"
                                    runat="server" ToolTip="Search The SO list" OnClick="btnGo_Click" />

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
                     <%--<asp:TextBox ID="txtSearchValue" runat="server" CssClass="xTextBox">
                    </asp:TextBox>
                    <asp:Button ValidationGroup="vShip" CssClass="xTextBox" Text="Add to Bulk Search List"
                        runat="server" ID="btnAddSearchByShip" OnClick="btnAddSearch_Click" />--%>
                     <table cellpadding="2" cellspacing="3" border="0">
                        <tr>
                            <td>
                            <asp:Label ID="lblTips" runat="server" Text="&lt; Document path here &gt;" Font-Italic="true" ForeColor="DarkGray"></asp:Label>
                            <br />
                        <asp:FileUpload CssClass="xTextBox" ID="fuExcel" runat="server"/>
                            &nbsp;
                            <asp:Button ID="btnUpdate" CssClass="xTextBox" Text="Upload Ship Nos" runat="server"
                                     OnClick="btnUpdate_Click"></asp:Button>
                                     &nbsp;<asp:Button ID="btnDownload" CssClass="xTextBox" Text="Download Search Template"
                                    runat="server" OnClick="btnDownload_Click"></asp:Button>
                            </td>
                         </tr>
                         <tr>
                         <td>

                        <asp:UpdatePanel ID="updPanelSearchShip" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                            <table>
                                <tr>
                              <td>
                                  <asp:Label ID="lblInvalidShipNo" runat="server" ForeColor="Red"></asp:Label>
                              </td>
                        </tr>
                            </table>
                            </ContentTemplate>
                                <Triggers>
<%--                                    <asp:AsyncPostBackTrigger ControlID="btnSearchByShip" EventName="Click" />--%>
                                    <asp:AsyncPostBackTrigger ControlID="btnGo" EventName="Click" />
                                    <asp:AsyncPostBackTrigger ControlID="btnSearchByProd" EventName="Click" />
                                </Triggers>
                    </asp:UpdatePanel>

                    </td>
                    </tr>
                    </table>
                    <table cellpadding="3" cellspacing="3" border="0">

                    </table>

<%--                    <ajaxToolkit:UpdatePanelAnimationExtender ID="updPanelSearchShipExt" runat="server"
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
                    </ajaxToolkit:UpdatePanelAnimationExtender>--%>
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
                <asp:TextBox ID="txtSProduct" runat="server" CssClass="xTextBox" Width="490px"></asp:TextBox>
                <ajaxToolkit:AutoCompleteExtender ID="aceSProduct" runat="server" TargetControlID="txtSProduct"
                    MinimumPrefixLength="1" EnableCaching="true" CompletionSetCount="20" CompletionListItemCssClass="autocomplete_listItem"
                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" DelimiterCharacters=";,:">
                </ajaxToolkit:AutoCompleteExtender>
                <asp:RequiredFieldValidator ID="rfvSProduct" runat="server" ErrorMessage="Please Enter Prodcut" ControlToValidate="txtSProduct" Display="None" SetFocusOnError="true" EnableClientScript="true" ValidationGroup="VSearch2"></asp:RequiredFieldValidator>
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvSProduct" TargetControlID="rfvSProduct" HighlightCssClass="xError" />
                <ajaxToolkit:TextBoxWatermarkExtender ID="TBWESProduct" runat="server" TargetControlID="txtSProduct" WatermarkText="Enter Product name here" WatermarkCssClass="xTextBox"/>
                <%-- 
                    <asp:DropDownList onchange="flipflop1(this.value);" ID="ddlProductName1" DataTextField="DefaultLookUpText"
                        DataValueField="ProductSupplimentID" EnableViewState="false" runat="server" CssClass="xTextBox"
                        AppendDataBoundItems="true">
                        <asp:ListItem Value="">Select Product(By Name)</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlProductName1" />
                    <asp:DropDownList ID="ddlProductCode1" DataTextField="ProductID" DataValueField="ProductSupplimentID"
                        EnableViewState="false" runat="server" CssClass="xTextBox" AppendDataBoundItems="true"
                        onchange="flipflop1(this.value);">
                        <asp:ListItem Value="">Select Product(By Code)</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server" TargetControlID="ddlProductCode1" />
                --%>
                <%--
                    <asp:Button ID="Button1"   OnClientClick="javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;"  Text="Select Product" runat="server" />&nbsp;
                --%>
                    <asp:Button CssClass="xTextBox" Text="Add to Bulk Search List" runat="server" ID="btnProductToSearchList"
                        OnClick="btnAddSearch_Click" ValidationGroup="VSearch2" />
                    <br />
                    <asp:UpdatePanel ID="updPanelSearchProd" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table cellpadding="2" cellspacing="2" border="0">
                                <tr>
                                    <td rowspan="2">
                                        <asp:ListBox Width="300px" Height="80" Visible="false" CssClass="xTextBox" runat="server"
                                            ID="lstProducts"></asp:ListBox>
                                    </td>
                                    <td>
                                        <asp:Button Visible="false" ID="btnRemoveSearchByProd" Text="Remove From List" CausesValidation="false"
                                            CssClass="xTextBox" runat="server" 
                                            ToolTip="Remove Selected Item from list" OnClick="btnBultSearchRomove_Click" 
                                            ValidationGroup="VSearch2" Width="150px" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Button Visible="false" ID="btnSearchByProd" Text="Search By Products" CausesValidation="false"
                                            CssClass="xTextBox" runat="server" ToolTip="Search the packing list" 
                                            OnClick="btnBultSearch_Click" Width="150px" />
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
    </p>
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            Packing type
            <asp:DropDownList ID="ddlPackingType" AutoPostBack="True" OnSelectedIndexChanged="ddlPackingType_SelectedIndexChanged"
                CssClass="xTextBox" runat="server">
                <asp:ListItem Value="1">Individual</asp:ListItem>
                <asp:ListItem Value="2">Bulk</asp:ListItem>
            </asp:DropDownList>
            <asp:DropDownList Visible="False" ID="ddlBulkCourier" CssClass="xTextBox" runat="server">
                <asp:ListItem Value="">Select Courier</asp:ListItem>
            </asp:DropDownList>
            <span style="display: none">&nbsp; Barcode Scanner
                <asp:TextBox runat="server" ID="txtScanner"></asp:TextBox>
                <asp:Button Style="display: none;" runat="server" ID="btnScanner" OnClick="btnScanner_Click">
                </asp:Button></span>
            <br />
            <br />
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
            <br />
            <br />
            <asp:Label ID="lblTotalShipments" runat="server" ForeColor="Black" Font-Bold="true"></asp:Label>
            <br />
            <br />
            <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID,OrderHeaderID,ShipNo"
                AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1"
                CssClass="grid-view" OnRowCreated="gvwOrderLine_RowCreated" OnRowCommand="gvwOrderLine_RowCommand"
                OnDataBound="gvwOrderLine_DataBound" OnRowDataBound="gvwOrderLine_RowDataBound" AllowPaging="true" PageSize="10" OnPageIndexChanging="gvwOrderLine_PageIndexChanging">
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
                    <asp:TemplateField HeaderText="CustomKit">
                        <ItemTemplate>
                            <asp:CheckBox ID="ckbCusKit" runat="server" Enabled="false" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Trans No">
                        <ItemTemplate>
                            <%# Eval("OrderNo")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ship No" SortExpression="Quantity">
                        <ItemTemplate>
                            <!-- Modified by Jay Chung(2011-2-9) for Ship Detail -->
                            <a class="PopInventory" onclick="javascript:GetReport('./Reports/ShipmentDetail.aspx','ShipmentDetail', '<%# Eval("ShipNo") %>');">
                                <%# Eval("ShipNo") %>
                            </a>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product" SortExpression="SubProductSupplimentID">
                        <ItemTemplate>
                            <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                                <%#Eval("ProductSupplimentBySubProductSupplimentID")%>
                            </a>
                            <asp:HiddenField ID="hdnProdID" Value='<%# Eval("SubProductSupplimentID") %>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Qty" SortExpression="Quantity">
                        <ItemTemplate>
                            <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" combo Prod" SortExpression="ProductSupplimentID">
                        <ItemTemplate>
                            <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                                <%#Eval("ProductSupplimentByProductSupplimentID")%>
                            </a>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Item No" SortExpression="ItemNoOfPO">
                        <ItemTemplate>
                            <asp:Label ID="lblItemNo" runat="server" EnableViewState="false"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="UOM" SortExpression="SUOM">
                        <ItemTemplate>
                            <%#Eval("UOM")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ageing">
                        <ItemTemplate>
                            <%#  ((TimeSpan)(QI.Globals.GetDate().Date - Convert.ToDateTime(Eval("OrderDate")).Date)).Days.ToString()%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status" SortExpression="Status">
                        <ItemTemplate>
                            <asp:Label ID="lblStatus" Text='<%# Eval("Status") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Country">
                        <ItemTemplate>
                            <%#Eval("Country")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="IRID">
                        <ItemTemplate>
                            <%# Eval("IRID")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Year">
                        <ItemTemplate>
                            <%# Eval("Year")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Week">
                        <ItemTemplate>
                            <%# Eval("Week")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Courier" SortExpression="Status">
                        <ItemTemplate>
                            <asp:DropDownList CssClass="xTextBox" ID="ddlCourier" runat="server">
                                <asp:ListItem Value="">Select Courier</asp:ListItem>
                            </asp:DropDownList>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <strong>No Goods to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
            <br />
            <asp:Panel runat="server" ID="panelButton">
                <asp:Button ID="btnPacked" ToolTip="Packes the selected Items" Text="Pack Shipments"
                    CssClass="xTextBox" runat="server" OnClick="btnPacked_Click" />&nbsp;
                <!--<asp:Button ID="btnRevertShipment" ToolTip="Roll back the selected shipments" OnClientClick="return confirm('Do you want to unpack the selected shipments?');"
                    Text="Revert Shipments" CssClass="xTextBox" runat="server" OnClick="btnRevertShipments_Click" />&nbsp;-->
                <asp:Button ID="btnPrint" OnClientClick="javascript:parent.GetParentModelPopup1('Print Packing Labels','<iframe src=\'Outgoing/PackingLabelN.aspx\' width=\'100%\' height=\'500px\' title=\'Print Packing Labels\' ></iframe>'); return false;"
                    ToolTip="Print Packing Labels" Text="Print Packing Labels" CssClass="xTextBox"
                    runat="server" />&nbsp;
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchTransfer" />
            <asp:AsyncPostBackTrigger ControlID="btnGo" />
<%--            <asp:AsyncPostBackTrigger ControlID="btnSearchByShip" />--%>
            <asp:AsyncPostBackTrigger ControlID="btnSearchByProd" />
            <asp:AsyncPostBackTrigger ControlID="btnShowAll" />
        </Triggers>
    </asp:UpdatePanel>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="updPnlExtender" runat="server" TargetControlID="updPanelGrid">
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
    <asp:ObjectDataSource ID="objOrderLine" runat="server" SelectMethod="GetOrderLines"
        SelectCountMethod="GetOrderLinesCount" TypeName="QI.BLL.WMS.OrderLine">
        <SelectParameters>
            <asp:Parameter Name="status" Type="String" DefaultValue="Packing" />
            <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:Button ID="btnPacked1" runat="server" OnClick="btnPacked_Click" Style="display: none;" />
</asp:Content>
