<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false"
    Async="true" AutoEventWireup="true" CodeFile="SOlist.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_Picking_goods" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        function RefreshProd() {
            document.getElementById("ctl00_MainContent_btnRefreshProd").click();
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

        function Call_eventPick() {
            document.getElementById("ctl00_MainContent_btnPacked").click();
        }
        function Call_eventPack() {
            document.getElementById("ctl00_MainContent_btnPack4Pack").click();
        }

        function callPackConfirm() {
            parent.GetParentModelPopup1('Confirm Packlist', '<iframe src=\'Outgoing/ViewPackConfirmList.aspx?chld_id=' + window.frameElement.id + '\' width=\'100%\' height=\'500px\' title=\'Confirm the packlist\' ></iframe>');
        }
        function callConfirm() {
            parent.GetParentModelPopup1('Confirm Picklist', '<iframe src=\'Outgoing/ViewPickList.aspx?chld_id=' + window.frameElement.id + '\' width=\'100%\' height=\'500px\' title=\'Confirm the picklist\' ></iframe>');
        }
        function VSearch() {
            var validated = Page_ClientValidate("VSearch");
            return validated;
        }

        // Added by Jay Chung (2011-2-9)
        // Added by Jay Chung (2011-2-9)
        function GetReport(src, title, myshipno) {
            if (src == null) src = "";
            if (src != "") {
                parent.document.getElementById('patentModelpopupTitle').innerHTML = title;
                parent.document.getElementById('divParentModelPopContent').innerHTML = "<iframe src='" + src + "?MyShipNo=" + myshipno + "' width='100%' height='500px' title='" + title + "' ></iframe>";
                parent.GetParentModelPopup();
            }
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

        function getExcel() {
            document.getElementById('ctl00_MainContent_btnExport1').click();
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

        function GetQCForm(src) {
            document.getElementById("ctl00_MainContent_hdnOrderid").value = src;
            document.getElementById("ctl00_MainContent_btnGetQCform").click();
        }

        function checkBatchLotNo() {
            var errmsg = "";
            if (document.getElementById("ctl00_MainContent_txttxtBatchNo").value == "" && document.getElementById("ctl00_MainContent_txtLotNo").value == "") {
                return confirm("Do you want to proceed picking/Packing without Batchno and Lotno ? ");
            }
            else if (document.getElementById("ctl00_MainContent_txttxtBatchNo").value == "" || document.getElementById("ctl00_MainContent_txtLotNo").value == "") {
                if (document.getElementById("ctl00_MainContent_txttxtBatchNo").value == "")
                    return confirm("Do you want to proceed picking/Packing without Batchno? ");

                if (document.getElementById("ctl00_MainContent_txtLotNo").value == "")
                    return confirm("Do you want to proceed picking/Packing without Lotno? ");
            }
            else
                return true;
        }
    </script>

    <div class="Section">
        Picking Goods</div>
    <p>
    </p>
    <p>
        Order Type
        <asp:DropDownList runat="server" ID="ddlPOType" onchange="HideAndSeek(this.value);"
            CssClass="xTextBox">
            <asp:ListItem Value="1">SO</asp:ListItem>
        </asp:DropDownList>
        &nbsp; <span id="spanBtn" style="display: none;">
            <asp:Button ID="btnSearchTransfer" Text="Search" CausesValidation="false" CssClass="xTextBox"
                runat="server" ToolTip="Search" OnClick="btnSearchTransfer_Click" />
        </span>
        <asp:Button ID="btnRefreshProd" Style="display: none;" runat="server" CausesValidation="false"
            CssClass="xTextBox" Text="Refresh" OnClick="btnRefreshProd_Click" />
        <br />
        <br />
        <hr />
        <table id="tblHide" cellpadding="0" cellspacing="3" border="0" width="100%">
            <tr>
                <td>
                    Variable<br />
                    search
                </td>
                <td>
                    <table cellpadding="4" cellspacing="3" border="0">
                        <tr>
                            <td>
                                <asp:DropDownList ID="ddlProductSupplimentProductSupplimentIDList" runat="server"
                                    EnableViewState="false" DataTextField="ProductDesc" DataValueField="ProductSupplimentID"
                                    CssClass="xTextBox" onchange="flipflop(this.value);" AppendDataBoundItems="true">
                                    <asp:ListItem Value="">Select Product(By Name)</asp:ListItem>
                                </asp:DropDownList>
                                <asp:DropDownList onchange="flipflop(this.value);" ID="ddlProductCode" DataTextField="ProductID"
                                    EnableViewState="false" DataValueField="ProductSupplimentID" runat="server" CssClass="xTextBox"
                                    AppendDataBoundItems="true">
                                    <asp:ListItem Value="">Select Product(By Code)</asp:ListItem>
                                </asp:DropDownList>
                                <%-- <asp:Button ID="btnSearch"   OnClientClick="javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;"  Text="Select Product" runat="server" />&nbsp;
              --%>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Year From
                                <asp:TextBox ID="txtYearFrom" runat="server" Columns="4" CssClass="xTextBox" />
                                Week From
                                <asp:TextBox ID="txtWeekFrom" runat="server" Columns="2" CssClass="xTextBox" />
                                Year To
                                <asp:TextBox ID="txtYearTo" runat="server" Columns="4" CssClass="xTextBox" />
                                Week To
                                <asp:TextBox ID="txtToWeek" runat="server" Columns="2" CssClass="xTextBox" />
                                Ship No
                                <asp:TextBox ID="txtShipNo" runat="server" Columns="10" CssClass="xTextBox" />
                                <br />
                                Order No
                                <asp:TextBox ID="txtOrderNo" runat="server" Columns="20" CssClass="xTextBox" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:DropDownList ID="ddlValidCountryCountryCodeList" DataSourceID="objValidCountryList"
                                    DataTextField="DefaultLookUpText" DataValueField="CountryCode" runat="server"
                                    CssClass="xTextBox" AppendDataBoundItems="true">
                                    <asp:ListItem Value="">All Countries</asp:ListItem>
                                </asp:DropDownList>
                                IRID
                                <asp:TextBox ID="txtIRID" runat="server" CssClass="xTextBox"></asp:TextBox>
                                &nbsp;&nbsp;
                                <asp:Button ID="btnGo" runat="server" Text="Search" CssClass="xTextBox" ToolTip="Search The SO list"
                                    OnClientClick="return VSearch();" OnClick="btnGo_Click" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
            <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
                runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vcvWeekFrom" runat="server" TargetControlID="cvWeekFrom"
                HighlightCssClass="xError" />
            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvYearFrom" TargetControlID="cvYearFrom"
                HighlightCssClass="xError" />
            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvToWeek" TargetControlID="cvToWeek"
                HighlightCssClass="xError" />
            <ajaxToolkit:ValidatorCalloutExtender ID="vcvYearTo" runat="server" TargetControlID="cvYearTo"
                HighlightCssClass="xError" />
            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipNo" TargetControlID="cvShipNo"
                HighlightCssClass="xError" />
            <ajaxToolkit:ListSearchExtender ID="lseValidCountryCountryCodeList" runat="server"
                TargetControlID="ddlValidCountryCountryCodeList">
            </ajaxToolkit:ListSearchExtender>
            <asp:CompareValidator ID="cvWeekFrom" runat="server" EnableClientScript="true" SetFocusOnError="true"
                Display="None" ControlToValidate="txtWeekFrom" Operator="DataTypeCheck" Type="Integer"
                ErrorMessage=" Please enter a valid Integer Value" ValidationGroup="VSearch"></asp:CompareValidator>
            <asp:CompareValidator ID="cvYearFrom" runat="server" EnableClientScript="true" SetFocusOnError="true"
                Display="None" ControlToValidate="txtYearFrom" Operator="DataTypeCheck" Type="Integer"
                ErrorMessage=" Please enter a valid Integer Value" ValidationGroup="VSearch"></asp:CompareValidator>
            <asp:CompareValidator ID="cvToWeek" runat="server" EnableClientScript="true" SetFocusOnError="true"
                Display="None" ControlToValidate="txtToWeek" Operator="DataTypeCheck" Type="Integer"
                ErrorMessage=" Please enter a valid Integer Value" ValidationGroup="VSearch"></asp:CompareValidator>
            <asp:CompareValidator ID="cvYearTo" runat="server" EnableClientScript="true" SetFocusOnError="true"
                Display="None" ControlToValidate="txtYearTo" Operator="DataTypeCheck" Type="Integer"
                ErrorMessage=" Please enter a valid Integer Value" ValidationGroup="VSearch"></asp:CompareValidator>
            <asp:CompareValidator ID="cvShipNo" runat="server" EnableClientScript="true" SetFocusOnError="true"
                Display="None" ControlToValidate="txtShipNo" Operator="DataTypeCheck" Type="Integer"
                ErrorMessage=" Please enter a valid Integer Value" ValidationGroup="VSearch"></asp:CompareValidator>
            <asp:ObjectDataSource ID="objValidCountryList" runat="server" SelectMethod="GetValidCountries"
                TypeName="QI.BLL.Inventory.ValidCountry"></asp:ObjectDataSource>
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
                    <table cellpadding="3" cellspacing="3" border="0">
                        <tr>
                            <td colspan="2">
                                <asp:TextBox ID="txtSearchValue" runat="server" CssClass="xTextBox">
                                </asp:TextBox>
                                <asp:Button ValidationGroup="vShip" CssClass="xTextBox" Text="Add to Bulk Search List"
                                    runat="server" ID="btnAddSearchByShip" OnClick="btnAddSearch_Click" />
                                <asp:FileUpload CssClass="xTextBox" ID="fuExcel" runat="server" />
                                &nbsp;
                                <asp:Button ID="btnUpdate" CssClass="xTextBox" Text="Upload Ship Nos" runat="server"
                                    OnClick="btnUpdate_Click"></asp:Button>
                                &nbsp;<asp:Button ID="btnDownload" CssClass="xTextBox" Text="Download Search Template"
                                    runat="server" OnClick="btnDownload_Click"></asp:Button>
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
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="updPanelSearchShip" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <table cellpadding="2" cellspacing="2" border="0">
                                            <tr>
                                                <td rowspan="2">
                                                    <asp:ListBox Width="200px" Visible="false" Height="80" CssClass="xTextBox" runat="server"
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
                                                    <asp:Button Visible="false" ID="btnSearchByShip" Text="Search By Ship Nos" CausesValidation="false"
                                                        CssClass="xTextBox" runat="server" ToolTip="Search By Ship Nos" OnClick="btnBultSearch_Click" />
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
                    Product
                </td>
                <td>
                    <table cellpadding="3" cellspacing="3" border="0">
                        <tr>
                            <td>
                                <asp:DropDownList onchange="flipflop1(this.value);" ID="ddlProductName1" DataTextField="ProductDesc"
                                    EnableViewState="false" DataValueField="ProductSupplimentID" runat="server" CssClass="xTextBox"
                                    AppendDataBoundItems="true">
                                    <asp:ListItem Value="">Select Product(By Name)</asp:ListItem>
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlProductName1" />
                                <asp:DropDownList onchange="flipflop1(this.value);" ID="ddlProductCode1" DataTextField="ProductID"
                                    EnableViewState="false" DataValueField="ProductSupplimentID" runat="server" CssClass="xTextBox"
                                    AppendDataBoundItems="true">
                                    <asp:ListItem Value="">Select Product(By Code)</asp:ListItem>
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server" TargetControlID="ddlProductCode1" />
                                <%--<asp:Button ID="btnsearch2"   OnClientClick="javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;"  Text="Select Product" runat="server" />&nbsp;
                               --%>
                                <asp:Button CssClass="xTextBox" Text="Add to Bulk Search List" runat="server" ID="btnProductToSearchList"
                                    OnClick="btnAddSearch_Click" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="updPanelSearchProd" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <table cellpadding="2" cellspacing="2" border="0">
                                            <tr>
                                                <td rowspan="2">
                                                    <asp:ListBox Width="300px" Height="80" Visible="false" CssClass="xTextBox" runat="server"
                                                        ID="lstProducts"></asp:ListBox>
                                                </td>
                                                <td>
                                                    <asp:Button Visible="false" ID="btnRemoveSearchByProd" Text="Remove From Search"
                                                        CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Remove Selected Item from list"
                                                        OnClick="btnBultSearchRomove_Click" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Button Visible="false" ID="btnSearchByProd" Text="Search By Products" CausesValidation="false"
                                                        CssClass="xTextBox" runat="server" ToolTip="Search By Products" OnClick="btnBultSearch_Click" />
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
                    </table>
                    <br />
                </td>
            </tr>
        </table>
    </p>
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Label ID="lblPackingType" runat="server">Packing Type</asp:Label>
            <asp:DropDownList ID="ddlPackingType" AutoPostBack="True" OnSelectedIndexChanged="ddlPackingType_SelectedIndexChanged"
                CssClass="xTextBox" runat="server">
                <asp:ListItem Value="1">Individual</asp:ListItem>
                <asp:ListItem Value="2">Bulk</asp:ListItem>
            </asp:DropDownList>
            <asp:DropDownList Visible="False" ID="ddlBulkCourier" CssClass="xTextBox" runat="server">
                <asp:ListItem Value="">Select Courier</asp:ListItem>
            </asp:DropDownList>
            <br />
            <br />
            <asp:CheckBox ID="ckbCustomKitBatch" runat="server" />
            <asp:Label ID="lblCustomKitBatch" runat="server" Text="Custom Kit Batch"></asp:Label>
            <asp:DropDownList ID="ddlCustomKitBatch" runat="server" CssClass="xTextBox" DataTextField="OrderNo"
                DataValueField="OrderheaderID">
            </asp:DropDownList>
            <br />
            <br />
            <asp:Label runat="server" ID="lblMsg" ForeColor="Red"></asp:Label>
            <br />
            <br />
            <asp:Label ID="lblTotalShipments" runat="server" ForeColor="Black" Font-Bold="true"></asp:Label>
            <br />
            <br />
            <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="ShipNo" AutoGenerateColumns="False"
                AllowPaging="true" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view"
                OnRowCreated="gvwOrderLine_RowCreated" OnRowCommand="gvwOrderLine_RowCommand"
                OnDataBound="gvwOrderLine_DataBound" OnRowDataBound="gvwOrderLine_RowDataBound"
                OnSelectedIndexChanged="gvwOrderLine_SelectedIndexChanged" OnPageIndexChanging="gvwOrderLine_PageIndexChanging">
                <Columns>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            <input id='chkAll' onclick='CheckAll(this);' type='checkbox' />
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                        <ItemTemplate>
                            <asp:CheckBox onclick="CheckChanged();" ID="chkCheck" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions" Visible="false">
                        <ItemTemplate>
                            <asp:Button ID="btnDelete" Visible='<%# this.IsInRole(QI.Modules.Create_PO, QI.AccessLevel.DeleteAccess) %>'
                                OnClientClick="return window.confirm('Are you sure you want to delete the specified WMS SO?');"
                                CommandName="Select" Text="Delete" CssClass="xTextBox" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            SNo.
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%# Container.DataItemIndex + 1%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:HiddenField ID="hdnOrderType" runat="server" />
                            <asp:HiddenField ID="hdnShipNo" runat="server" Value='<%# Eval("ShipNo") %>' />
                            <asp:HiddenField ID="hdnProdID" runat="server" Value='<%# Eval("ProductSupplimentID") %>' />
                            <asp:HiddenField ID="hdnSubQuantity" runat="server" Value='<%# Eval("Quantity") %>' />
                            <%--<asp:HiddenField ID="hdnRemark" runat="server" Value='<%# Eval("Remark") %>' />--%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Custom Kit" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                        <ItemTemplate>
                            <asp:CheckBox ID="chkCustomKit" runat="server" AutoPostBack="True" Checked="false"
                                OnCheckedChanged="chkCustomKit_CheckedChanged" />
                            <asp:UpdatePanel ID="updPanelCustomKit" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlBomLotID" runat="server" DataTextField="OrderNo" DataValueField="OrderheaderID"
                                        Visible="false" CssClass="xTextBox">
                                        <asp:ListItem Text="Kit Log ID" Value="0" />
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="TransNo" HeaderText="Trans. No" />
                    <asp:BoundField DataField="ShipNo" HeaderText="Ship No" />
                    <asp:BoundField DataField="Product" HeaderText="Product" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                    <asp:BoundField DataField="ComboProd" HeaderText="Combo Prod" />
                    <asp:BoundField DataField="OrderNo" HeaderText="Order No" />
                    <asp:BoundField DataField="ItemNo" HeaderText="Item No" />
                    <asp:BoundField DataField="UOM" HeaderText="UOM" />
                    <asp:TemplateField HeaderText="Order Type">
                        <ItemTemplate>
                            <asp:Label ID="lblOrderType" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Ageing" HeaderText="Ageing" />
                    <asp:BoundField DataField="AvailableQty" HeaderText="Available Qty" />
                    <asp:BoundField DataField="IRID" HeaderText="IRID" />
                    <asp:BoundField DataField="Year" HeaderText="Year" />
                    <asp:BoundField DataField="Week" HeaderText="Week" />
                    <asp:BoundField DataField="CompanyName" HeaderText="Company Name" />
                    <asp:BoundField DataField="Address1" HeaderText="Address1" />
                    <asp:BoundField DataField="Address2" HeaderText="Address2" />
                    <asp:BoundField DataField="City" HeaderText="City" />
                    <asp:BoundField DataField="ZipCode" HeaderText="ZipCode" />
                    <asp:BoundField DataField="State" HeaderText="State" />
                    <asp:BoundField DataField="Country" HeaderText="Country" />
                    <asp:BoundField DataField="ContactNoHome" HeaderText="ContactNo Home" />
                    <asp:BoundField DataField="ContactNoOffice" HeaderText="ContactNo Office" />
                    <asp:BoundField DataField="ContactNoMobile" HeaderText="ContactNo Mobile" />
                    <asp:TemplateField HeaderText="Courier" SortExpression="Status">
                        <ItemTemplate>
                            <asp:DropDownList CssClass="xTextBox" AppendDataBoundItems="true" ID="ddlCourier"
                                runat="server">
                                <asp:ListItem Value="">Select Courier</asp:ListItem>
                            </asp:DropDownList>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Form" HeaderText="Form" />
                    <asp:BoundField DataField="SAPNo" HeaderText="SAPNo" />
                    <%--  <asp:TemplateField HeaderText="Form">
                        <ItemTemplate>
                            <span onclick='<%# "javascript:" + ViewShip(Eval("OrderLineID").ToString()) %>'>
                            </a> Form
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                </Columns>
                <EmptyDataTemplate>
                    <strong>No Goods to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
            <asp:Panel Visible="false" runat="server" ID="panelWSResult">
                <br />
                <span style="color: Red;">Below records are received from ISM service, Some among the
                    below are not recorded in WMS.
                    <br />
                    ** Make sure you have set UOM for all the products listed below. </span>
                <asp:GridView ID="gvwISMResult" AutoGenerateColumns="False" EnableViewState="false"
                    runat="server">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Order No">
                            <ItemTemplate>
                                <asp:Label ID="lblOrderNo" runat="server" Text='<%# Eval("OrderNum")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Ship No">
                            <ItemTemplate>
                                <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("ShipNo")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ProdCode">
                            <ItemTemplate>
                                <asp:Label ID="lblProdCode" runat="server" Text='<%# Eval("ProdCode")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ProdName">
                            <ItemTemplate>
                                <%# Eval("ProdName")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Quantity">
                            <ItemTemplate>
                                <asp:Label ID="lblQty" runat="server" Text='<%# Eval("Quantity")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ItemNo">
                            <ItemTemplate>
                                <asp:Label ID="lblItemNo" runat="server" Text='<%# Eval("ItemNo")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ComboProdCode">
                            <ItemTemplate>
                                <asp:Label ID="lblComboProdCode" runat="server" Text='<%# Eval("ComboProdCode")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Week">
                            <ItemTemplate>
                                <%# Eval("Week")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Year">
                            <ItemTemplate>
                                <%# Eval("Year")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ShipStatus">
                            <ItemTemplate>
                                <%# Eval("ShipStatus")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="IRID">
                            <ItemTemplate>
                                <%# Eval("IRID")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="IRName">
                            <ItemTemplate>
                                <%# Eval("IRName")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </asp:Panel>
            <br />
            <br />
            <asp:Panel runat="server" ID="panelButton">
                <table cellpadding="2" cellspacing="2" border="0">
                    <tr>
                        <td>
                            Process No
                            <asp:TextBox ReadOnly="true" ID="txtBatchNo" CssClass="xTextBox" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <span style="display: none">LotNo
                                <asp:TextBox ID="txtLotNo" CssClass="xTextBox" runat="server"></asp:TextBox></span>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <span style="color: Red">Note: Please notice that only the current displaying data will
                                allow to update. </span><span style="color: Red">Note: Please enter Process No to group
                                    the Shipment Picking/Packing. </span>
                        </td>
                    </tr>
                </table>
                <br />
                <asp:Button ID="btnPickConfirm" Visible="false" CommandArgument="Picking" ToolTip="Proceed Picking"
                    Text="Proceed Picking" CssClass="xTextBox" runat="server" OnClick="btnPackedConfirm_Click" />
                <asp:Button ID="btnPackConfirm" Visible="false" CommandArgument="Packing" ToolTip="Proceed Packing"
                    Text="Proceed Packing" CssClass="xTextBox" runat="server" OnClick="btnPackedConfirm_Click" />
                <asp:Button ID="btnPacked" ToolTip="Proceed Picking" Text="Proceed Picking" Style="display: none;"
                    CssClass="xTextBox" runat="server" OnClick="btnPacked_Click" />
                <asp:Button ID="btnPack4Pack" ToolTip="Proceed Packing" Text="Proceed Packing" Style="display: none;"
                    CssClass="xTextBox" runat="server" OnClick="btnPacked4Packing_Click" />
                <asp:Button ID="btnPrint" OnClientClick="javascript:parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>'); return false;"
                    ToolTip="Print or Export the Pick List" Text="Print/Export Picklist" CssClass="xTextBox"
                    runat="server" />&nbsp;
                <asp:Button ID="Button1" OnClientClick="javascript:parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList1.aspx\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>'); return false;"
                    ToolTip="Print or Export the Pick List" Text="Print/Export Picklist with LMID"
                    CssClass="xTextBox" runat="server" />&nbsp;
                <input type="button" id="btnExport" onclick="javascript:getExcel();" class="xTextBox"
                    value="Export to Excel" />
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchTransfer" />
            <asp:AsyncPostBackTrigger ControlID="btnGo" />
            <asp:AsyncPostBackTrigger ControlID="btnSearchByShip" />
            <asp:AsyncPostBackTrigger ControlID="btnSearchByProd" />
            <asp:AsyncPostBackTrigger ControlID="btnPacked" />
            <asp:AsyncPostBackTrigger ControlID="btnPackConfirm" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:Button ID="btnExport1" Style="display: none;" ToolTip="Export to Excel" Text="Export to Excel"
        CssClass="xTextBox" runat="server" OnClick="btnExport_Click" />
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
    <br />
    &nbsp;
    <asp:Button ID="btnGetQCform" runat="server" OnClick="btnGetQCform_Click" Style="display: none;" />
    <asp:HiddenField ID="hdnOrderid" runat="server" />
    <asp:GridView ID="gvExport" runat="server" EnableViewState="false" AutoGenerateColumns="false">
        <Columns>
            <asp:TemplateField HeaderText="SNo.">
                <ItemTemplate>
                    <%# Container.DataItemIndex + 1%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="ShipNo" HeaderText="Ship No" />
            <asp:BoundField DataField="Product" HeaderText="Product" />
            <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
            <asp:BoundField DataField="ComboProd" HeaderText="Combo Prod" />
            <asp:BoundField DataField="Ageing" HeaderText="Ageing" />
            <asp:BoundField DataField="AvailableQty" HeaderText="Available Qty" />
            <asp:BoundField DataField="IRID" HeaderText="IRID" />
            <asp:BoundField DataField="Year" HeaderText="Year" />
            <asp:BoundField DataField="Week" HeaderText="Week" />
            <asp:BoundField DataField="Address1" HeaderText="Address1" />
            <asp:BoundField DataField="Address2" HeaderText="Address2" />
            <asp:BoundField DataField="City" HeaderText="City" />
            <asp:BoundField DataField="ZipCode" HeaderText="ZipCode" />
            <asp:BoundField DataField="State" HeaderText="State" />
            <asp:BoundField DataField="Country" HeaderText="Country" />
        </Columns>
    </asp:GridView>
</asp:Content>
