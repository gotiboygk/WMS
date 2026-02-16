<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    EnableEventValidation="false" CodeFile="ShipmentAWB.aspx.cs" Inherits="QI.UI.Admin.ShipmentAWB" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Update AWB</div>
    <p>
    </p>
    <asp:Button ID="btnRefreshProd" Style="display: none;" runat="server" CausesValidation="false"
        CssClass="xTextBox" Text="Refresh" OnClick="btnRefreshProd_Click" />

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
                                <%--<asp:Button ID="btnSearch"   OnClientClick="javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;"  Text="Select Product" runat="server" />&nbsp;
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
                    <asp:DropDownList onchange="flipflop1(this.value);" ID="ddlProductName1" DataTextField="ProductDesc"
                        DataValueField="ProductSupplimentID" EnableViewState="false" runat="server" CssClass="xTextBox"
                        AppendDataBoundItems="true">
                        <asp:ListItem Value="">Select Product(By Name)</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlProductName1" />
                    <asp:DropDownList onchange="flipflop1(this.value);" ID="ddlProductCode1" DataTextField="ProductID"
                        DataValueField="ProductSupplimentID" EnableViewState="false" runat="server" CssClass="xTextBox"
                        AppendDataBoundItems="true">
                        <asp:ListItem Value="">Select Product(By Code)</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server" TargetControlID="ddlProductCode1" />
                    <%--<asp:Button ID="Button3"   OnClientClick="javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;"  Text="Select Product" runat="server" />&nbsp;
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
    <asp:FileUpload CssClass="xTextBox" ID="fuExcel" runat="server" />
    &nbsp;
    <asp:Button ID="btnUpdate" CssClass="xTextBox" Text="Update AWB" runat="server" OnClick="btnUpdate_Click">
    </asp:Button>
    &nbsp;<asp:Button ID="btnDownload" CssClass="xTextBox" Text="Download AWB Template"
        runat="server" OnClick="btnDownload_Click"></asp:Button>
    <br />
    <br />
    <asp:Panel Visible="false" ID="panelExcel" runat="server" Width="100%">
        <asp:GridView ID="gvwShinoStatus" runat="server" OnRowCreated="gvwOrderHeader_RowCreated"
            OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
            BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowDataBound="gvwShinoStatus_RowDataBound">
        </asp:GridView>
        <br />
        <br />
    </asp:Panel>
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Label runat="server" ID="lblMsg" ForeColor="Red"></asp:Label>
            <br />
            <br />
            <asp:Label ID="lblTotalShipments" runat="server" ForeColor="Black" Font-Bold="true"></asp:Label>
            <br />
            <br />
            <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" AutoGenerateColumns="False"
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
                            <asp:Button ID="btnView" Visible='<%# this.IsInRole(QI.Modules.Update_AWB, QI.AccessLevel.ReadAccess) %>'
                                ToolTip="View The Order Status" Text="View" CssClass="xTextBox" runat="server"
                                OnClientClick='<%# ViewShip(Eval("OrderHeaderID").ToString()) %>' />&nbsp;
                            <asp:Button ID="btnPrint" OnClientClick='<%# String.Format(@"return PrintingLabels(""{0}"");",Eval("OrderHeaderID").ToString()) %>'
                                ToolTip="Print Packing Labels" Text="Print DO" CssClass="xTextBox" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="CustomKit">
                        <ItemTemplate>
                            <asp:CheckBox ID="ckbCusKit" runat="server" Enabled="false" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Trans No" SortExpression="OrderNo">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.OrderNo") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ship No" SortExpression="IsBOM">
                        <ItemTemplate>
                            <%--<%#Convert.ToBoolean(Eval("OrderHeaderByOrderHeaderID.IsBOM")) ? Eval("OrderHeaderByOrderHeaderID.OrderNo").ToString() : Eval("ShipNo").ToString()%>--%>
                            <!-- Modified by Jay Chung(2011-2-9) for Ship Detail -->
                            <a class="PopInventory" onclick="javascript:GetReport('./Reports/ShipmentDetail.aspx','ShipmentDetail', '<%# Eval("ShipNo").ToString() %>');">
                                <%# Eval("ShipNo").ToString() %>
                            </a>
                            <asp:HiddenField ID="hdnOrderlineID" runat="server" Value='<%# Eval("OrderLineID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Received Date" SortExpression="OrderDate">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.OrderDate", "{0:d}") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product" SortExpression="OrderTypeID">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <span class="PopInventory" style="cursor: hand;" onclick="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                                <%# Eval("ProductSupplimentBySubProductSupplimentID.ProductName").ToString() + " (" + Eval("ProductSupplimentBySubProductSupplimentID.ProductID").ToString() + ")"%>
                            </span>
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
                    <asp:TemplateField HeaderText="Courier">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.CourierByCourierID.DefaultLookUpText")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Airway Bill No" SortExpression="IsBOM">
                        <ItemTemplate>
                            <asp:TextBox MaxLength="50" ID="txtAWB" CssClass="xTextBox" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <RowStyle HorizontalAlign="Center" />
                <EmptyDataTemplate>
                    <strong>No Orders to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchTransfer" />
            <asp:AsyncPostBackTrigger ControlID="btnGo" />
            <asp:AsyncPostBackTrigger ControlID="btnSearchByShip" />
            <asp:AsyncPostBackTrigger ControlID="btnSearchByProd" />
            <asp:AsyncPostBackTrigger ControlID="btnShowAll" />
            <asp:AsyncPostBackTrigger ControlID="btnConfirm" />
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
            <asp:Parameter Name="statusID" Type="Byte" DefaultValue="5" />
            <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />
            <asp:Parameter Name="orderTypeID" Type="Int32" DefaultValue="2" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <br />
    <asp:Button ID="btnConfirm" ToolTip="Update" Text="Save AWB details" CssClass="xTextBox"
        runat="server" OnClick="btnConfirm_Click" />&nbsp;
    <asp:Button ID="btnUnpack" Visible="false" CssClass="xTextBox" Text="Unpack" runat="server"
        OnClick="btnUnpack_Click" />&nbsp;
    <asp:Button ID="btnExport" ToolTip="Export to Excel" Text="Export to Excel" CssClass="xTextBox"
        runat="server" OnClick="btnExport_Click" />
    &nbsp;

    <script language="javascript" type="text/javascript">
        function ViewShip(src) {
            parent.GetParentModelPopup1("SO View", "<iframe src='Outgoing/SOPackingView.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='Sales Order' ></iframe>");
            return false;
        }

        function PrintingLabels(src) {
            parent.GetParentModelPopup1("Print Packing Labels", "<iframe src='Outgoing/PackingLabel.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='Print Packing Labels' ></iframe>");
            return false;
        }  
    </script>

    <script language="javascript" type="text/javascript">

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
