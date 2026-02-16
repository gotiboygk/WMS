<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    EnableEventValidation="false" CodeFile="PickPackedShipments.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_PickingPacked" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Picking</div>
    <p>
    </p>
    <asp:Button ID="btnRefreshProd" Style="display: none;" runat="server" CausesValidation="false"
        CssClass="xTextBox" Text="Refresh" OnClick="btnRefreshProd_Click" />

    <script language="javascript" type="text/javascript">
        function RefreshProd() {
            document.getElementById("ctl00_MainContent_btnRefreshProd").click();
        }
    </script>

    <p>
        Order Type
        <asp:DropDownList runat="server" ID="ddlPOType" onchange="HideAndSeek(this.value);"
            CssClass="xTextBox">
            <asp:ListItem Value="1">SO</asp:ListItem>
        </asp:DropDownList>
        &nbsp; <span id="spanBtn" style="display: none;">
            <asp:DropDownList ID="ddlCourier" DataSourceID="objCourier" DataTextField="Fullname"
                DataValueField="ID" EnableViewState="true" runat="server" CssClass="xTextBox"
                AppendDataBoundItems="true">
                <asp:ListItem Value="">All Couriers</asp:ListItem>
            </asp:DropDownList>
            <ajaxToolkit:ListSearchExtender ID="ListSearchExtender4" runat="server" TargetControlID="ddlCourier" />
            <asp:Button ID="btnSearchTransfer" Text="Search" CausesValidation="false" CssClass="xTextBox"
                runat="server" ToolTip="Search" OnClick="btnSearchTransfer_Click" />
        </span>&nbsp;
        <asp:Button ID="btnShowAll" Text="Show All" CausesValidation="false" CssClass="xTextBox"
            runat="server" ToolTip="Show All" OnClick="btnShowAll_Click" />
        <asp:ObjectDataSource ID="objCourier" runat="server" SelectMethod="GetCouriers" TypeName="QI.BLL.Inventory.Courier">
        </asp:ObjectDataSource>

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

            function Call_eventPick() {
                document.getElementById("ctl00_MainContent_btnConfirm").click();
            }

            function callConfirm() {
                parent.GetParentModelPopup1('Confirm Picklist', '<iframe src=\'Outgoing/ViewPickList2.aspx?chld_id=' + window.frameElement.id + '\' width=\'100%\' height=\'500px\' title=\'Confirm the picklist\' ></iframe>');
            }
        </script>

        <script language="javascript" type="text/javascript">
            function flipflop(src) {
                document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
                document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value = src;
            }

            function flipflop1(src) {
                document.getElementById("ctl00_MainContent_ddlProductCode1").value = src;
                document.getElementById("ctl00_MainContent_ddlProductName1").value = src;
            }
        </script>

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
                                <asp:DropDownList ID="ddlProductSupplimentProductSupplimentIDList" runat="server"
                                    DataTextField="ProductDesc" DataValueField="ProductSupplimentID" EnableViewState="false"
                                    CssClass="xTextBox" AppendDataBoundItems="true" onchange="flipflop(this.value);">
                                    <asp:ListItem Value="">Select Product(By Name)</asp:ListItem>
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
                                    runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />
                                <asp:DropDownList ID="ddlProductCode" runat="server" DataTextField="ProductID" DataValueField="ProductSupplimentID"
                                    EnableViewState="false" CssClass="xTextBox" AppendDataBoundItems="true" onchange="flipflop(this.value);">
                                    <asp:ListItem Value="">Select Product(By Code)</asp:ListItem>
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
                                <%-- <asp:Button ID="btnSearch"   OnClientClick="javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;"  Text="Select Product" runat="server" />&nbsp;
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
                                &nbsp; Process No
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
 <%--                               &nbsp; User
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
                                <asp:DropDownList ID="ddlCourier2" DataSourceID="objCourier" DataTextField="Fullname"
                                    DataValueField="ID" EnableViewState="true" runat="server" CssClass="xTextBox"
                                    AppendDataBoundItems="true">
                                    <asp:ListItem Value="">All Couriers</asp:ListItem>
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="lseCouriers2" runat="server" TargetControlID="ddlCourier2" />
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
                                &nbsp;
                                <asp:Button ID="btnGo" Text="Search" CausesValidation="false" CssClass="xTextBox"
                                    runat="server" ToolTip="Search The PO list" OnClick="btnGo_Click" />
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
                                        <asp:ListBox Width="200px" Height="80" Visible="false" CssClass="xTextBox" runat="server"
                                            ID="lstSearchValues"></asp:ListBox>
                                    </td>
                                    <td>
                                        <asp:Button Visible="false" ID="btnRemoveSearchByShip" Text="Remove From Search"
                                            CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Remove Selected Item from list"
                                            OnClick="btnBultSearchRomove_Click" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Button Visible="false" ID="btnSearchByShip" Text="Search By ShipNos" CausesValidation="false"
                                            CssClass="xTextBox" runat="server" ToolTip="Search The Packing list" OnClick="btnBultSearch_Click" />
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
                    <asp:DropDownList onchange="flipflop1(this.value);" ID="ddlProductName1" runat="server"
                        DataTextField="ProductDesc" DataValueField="ProductSupplimentID" EnableViewState="false"
                        CssClass="xTextBox" AppendDataBoundItems="true">
                        <asp:ListItem Value="">Select Product(By Name)</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlProductName1" />
                    <asp:DropDownList onchange="flipflop1(this.value);" ID="ddlProductCode1" runat="server"
                        DataTextField="ProductID" DataValueField="ProductSupplimentID" EnableViewState="false"
                        CssClass="xTextBox" AppendDataBoundItems="true">
                        <asp:ListItem Value="">Select Product(By Code)</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server" TargetControlID="ddlProductCode1" />
                    <%--<asp:Button ID="Button4"   OnClientClick="javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;"  Text="Select Product" runat="server" />&nbsp;
--%>
                    <asp:Button CssClass="xTextBox" Text="Add to Bulk Search List" runat="server" ID="btnProductToSearchList"
                        OnClick="btnAddSearch_Click" />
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
                                            CssClass="xTextBox" runat="server" ToolTip="Remove Selected Item from list" OnClick="btnBultSearchRomove_Click" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Button Visible="false" ID="btnSearchByProd" Text="Search By Products" CausesValidation="false"
                                            CssClass="xTextBox" runat="server" ToolTip="Search the packing list" OnClick="btnBultSearch_Click" />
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
    <br />
    <br />
    <asp:FileUpload CssClass="xTextBox" ID="fuExcel" runat="server" />
    &nbsp;
    <asp:Button ID="btnUpdate" CssClass="xTextBox" Text="Check AWB" runat="server" OnClick="btnUpdate_Click">
    </asp:Button>
    &nbsp;<asp:Button ID="btnDownload" CssClass="xTextBox" Text="Download AWB Template"
        runat="server" OnClick="btnDownload_Click"></asp:Button>
    <br />
    <br />
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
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
            <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderLineID" AutoGenerateColumns="False"
                BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated"
                OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
                OnRowDataBound="gvwOrderHeader_RowDataBound">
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
                            <asp:Button ID="btnView" Visible='<%# this.IsInRole(QI.Modules.SO_Picking, QI.AccessLevel.ReadAccess) %>'
                                ToolTip="View The Order Status" Text="View" CssClass="xTextBox" runat="server"
                                OnClientClick='<%# ViewShip(Eval("OrderHeaderID").ToString()) %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="CustomKit">
                        <ItemTemplate>
                            <asp:CheckBox ID="ckbCusKit" runat="server" Enabled="false" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Trans No" SortExpression="OrderNo">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.OrderNo")%>
                            <asp:HiddenField ID="hdnOrderType" runat="server" Value='<%# Eval("OrderHeaderByOrderHeaderID.OrderTypeID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ship No" SortExpression="IsBOM">
                        <ItemTemplate>
                            <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("ShipNo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Received Date" SortExpression="OrderDate">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.OrderDate", "{0:d}")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product" SortExpression="OrderTypeID">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:HiddenField ID="hdnProdID" runat="server" Value='<%# Eval("SubProductSupplimentID") %>' />
                            <span class="PopInventory" style="cursor: hand;" onclick="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                                <%# Eval("ProductSupplimentBySubProductSupplimentID.ProductName").ToString() + " (" + Eval("ProductSupplimentBySubProductSupplimentID.ProductID").ToString() + ")"%>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Qty">
                        <ItemTemplate>
                            <asp:Label ID="lblSubQuantity" runat="server" Text='<%# Eval("SubQuantity") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status" SortExpression="Status">
                        <ItemTemplate>
                            <%#Eval("OrderHeaderByOrderHeaderID.OrderStatusByStatus.DefaultLookUpText")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Country">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.ValidCountryByCountryCode.DefaultLookUpText")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Courier">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.CourierByCourierID.DefaultLookUpText")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Airway Bill No" SortExpression="IsBOM">
                        <ItemTemplate>
                            <asp:Label ID="lblAWB" runat="server" Text='<%# Eval("OrderHeaderByOrderHeaderID.ForwardOrderRef") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="IRID">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.CustomerReference")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Year">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.OrderYear")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Week">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.OrderWeek")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="LMID" Visible="false">
                        <ItemTemplate>
                            <asp:TextBox CssClass="xTextBox" ID="txtProdLMID" runat="server"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <RowStyle HorizontalAlign="Center" />
                <EmptyDataTemplate>
                    <strong>No Orders to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
            <br />
            <asp:Button ID="btnConfirm" ToolTip="Confirm Shipment" Text="Confirm Shipment" Style="display: none;"
                CssClass="xTextBox" runat="server" OnClick="btnConfirm_Click" />
            &nbsp;
            <asp:Button ID="btnConfirmPick" CssClass="xTextBox" Text="Proceed Picking" runat="server"
                OnClick="btnConfirmPick_Click" />
            &nbsp;
            <input type="button" id="Button3" onclick="javascript:getExcel();" class="xTextBox"
                value="Export to Excel" />
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchTransfer" />
            <asp:AsyncPostBackTrigger ControlID="btnGo" />
            <asp:AsyncPostBackTrigger ControlID="btnSearchByShip" />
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
    <asp:ObjectDataSource ID="objOrderHeader" runat="server" SelectMethod="GetOrderHeadersStatus"
        TypeName="QI.BLL.WMS.OrderHeader">
        <SelectParameters>
            <asp:Parameter Name="statusID" Type="Byte" DefaultValue="2" />
            <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />
            <asp:Parameter Name="orderTypeID" Type="Int32" DefaultValue="2" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:Button ID="btnExport" Style="display: none;" ToolTip="Export to Excel" Text="Export to Excel"
        CssClass="xTextBox" runat="server" OnClick="btnExport_Click" />

    <script language="javascript" type="text/javascript">
        function ViewShip(src) {
            parent.GetParentModelPopup1("SO View", "<iframe src='Outgoing/SOPackingView.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='Sales Order' ></iframe>");
            return false;
        }

        function getExcel() {
            document.getElementById('ctl00_MainContent_btnExport').click();
            return false;
        }   
    </script>

    <script language="javascript" type="text/javascript">

        function ScannerDetector() {
            var scannedValue = document.getElementById("ctl00_MainContent_txtAirwayBill").value;
            if (scannedValue.length > 8) {
                document.getElementById("ctl00_MainContent_txtAirwayBill").className = "xTextBox";
                /*
                var scannedValue1 = document.getElementById("ctl00_MainContent_txtLMID").value;
                if(scannedValue1.length == 12)
                { 
                document.getElementById("ctl00_MainContent_btnScanner").click();
                }
                else
                {
                setTimeout("ScannerDetector();",500);
                if(document.getElementById("ctl00_MainContent_txtLMID").className != "xError")
                document.getElementById("ctl00_MainContent_txtLMID").focus();
            
          document.getElementById("ctl00_MainContent_txtLMID").className= "xError"; 
             
       }
                */
                document.getElementById("ctl00_MainContent_btnScanner").click();
            }
            else {
                setTimeout("ScannerDetector();", 500);
                document.getElementById("ctl00_MainContent_txtAirwayBill").className = "xError";
                //document.getElementById("ctl00_MainContent_txtLMID").className= "xTextBox";        
            }
        }

        function StartWatcher() {
            setTimeout("ScannerDetector();document.getElementById('ctl00_MainContent_txtAirwayBill').focus();", 1000);
        }

        setTimeout("ScannerDetector();document.getElementById('ctl00_MainContent_txtAirwayBill').focus();", 1000);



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
    </script>

</asp:Content>
