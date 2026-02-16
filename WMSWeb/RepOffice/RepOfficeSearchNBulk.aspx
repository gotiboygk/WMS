<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    EnableEventValidation="false" CodeFile="RepOfficeSearchNBulk.aspx.cs" Inherits="RepOffice_RepOfficeSearchNBulk"
    Async="true" Title="Untitled Page" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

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
        function HideAndSeek(src) {
            if (src == "1") {
                document.getElementById("spanBtn").style.display = "none";
                document.getElementById("tblHide").style.display = "";
            }
            else {
                document.getElementById("spanBtn").style.display = "inline";
                document.getElementById("tblHide").style.display = "none";
            }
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
        function CheckAll1(checkAllBox) {
            var ChkState = checkAllBox.checked;
            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck1') != -1)
                    e.checked = ChkState;
            }
        }
        function CheckChanged1() {
            var boolAllChecked;
            boolAllChecked = true;
            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck1') != -1)
                    if (e.checked == false) {
                    boolAllChecked = false;
                    break;
                }
            }
            if (boolAllChecked == false) {
                document.getElementById("chkAll1").checked = false;
            }
            else {
                document.getElementById("chkAll1").checked = true;
            }
        }
        function ValidateVSearch() {
            var validated = Page_ClientValidate("VSearch");
            return validated;
        }
        function ValidateSubmit() {
            var validated = Page_ClientValidate("Packed");
            return validated;
        }
    </script>

    <div class="Section1">
        Outgoing Slip</div>
    <p>
    </p>
    <p>
        Order Type
        <asp:DropDownList ID="ddlPOType" runat="server" CssClass="xTextBox">
            <asp:ListItem Value="1">Rep Office</asp:ListItem>
        </asp:DropDownList>
        <br />
        <br />
        <br />
    </p>
    <hr />
    <table id="tblHide" cellpadding="0" cellspacing="3" border="0" width="100%">
        <tr>
            <td>
                Variable<br />
                search
            </td>
            <td>
                <table cellpadding="4" cellspacing="3" border="0">
                    <%--                    <tr>
                        <td>
                            <asp:DropDownList ID="ddlProdName" runat="server" CssClass="xTextBox" DataTextField="ProdName"
                                DataValueField="ProdCode" onchange="flipflop(this.value);" EnableViewState="false">
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddlProdCode" runat="server" CssClass="xTextBox" DataTextField="ProdCode"
                                DataValueField="ProdCode" onchange="flipflop(this.value);" EnableViewState="false">
                            </asp:DropDownList>
                        </td>
                    </tr>--%>
                    <tr>
                        <td>
                            <%--                            Year From
                            <asp:TextBox ID="txtfYear" runat="server" Columns="4" MaxLength="4" CssClass="xTextBox" />
                            <asp:CompareValidator ID="cvYearFrom" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtfYear" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer Value" runat="server" ValidationGroup="VSearch" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvYearFrom" TargetControlID="cvYearFrom"
                                HighlightCssClass="xError" />
                            Week From
                            <asp:TextBox ID="txtfWeek" runat="server" Columns="2" MaxLength="2" CssClass="xTextBox" />
                            <asp:CompareValidator ID="cvWeekFrom" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtfWeek" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer Value" runat="server" ValidationGroup="VSearch" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWeekFrom" TargetControlID="cvWeekFrom"
                                HighlightCssClass="xError" />
                            Year To
                            <asp:TextBox ID="txttYear" runat="server" Columns="4" MaxLength="4" CssClass="xTextBox" />
                            <asp:CompareValidator ID="cvYearTo" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txttYear" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer Value" runat="server" ValidationGroup="VSearch" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvYearTo" TargetControlID="cvYearTo"
                                HighlightCssClass="xError" />
                            Week To
                            <asp:TextBox ID="txttWeek" runat="server" Columns="2" MaxLength="2" CssClass="xTextBox" />
                            <asp:CompareValidator ID="cvToWeek" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txttWeek" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer Value" runat="server" ValidationGroup="VSearch" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvToWeek" TargetControlID="cvToWeek"
                                HighlightCssClass="xError" />--%>
                            Ship No
                            <asp:TextBox ID="txtShipNo" runat="server" Columns="10" MaxLength="10" CssClass="xTextBox" />
                            <asp:CompareValidator ID="cvShipNo" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtShipNo" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer Value" runat="server" ValidationGroup="VSearch" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipNo" TargetControlID="cvShipNo"
                                HighlightCssClass="xError" />
                            IRID
                            <asp:TextBox ID="txtIRID" runat="server" CssClass="xTextBox" MaxLength="8"></asp:TextBox>
                            &nbsp;&nbsp;
                            <asp:Button ID="btnVSearch" runat="server" OnClick="btnVSearch_Click" CssClass="xTextBox"
                                ValidationGroup="VSearch" ToolTip="Search the outstanding shipment" />
                        </td>
                    </tr>
                    <%--        <tr>
            <td>
                <asp:DropDownList ID="ddlCountryCode" runat="server" DataTextField="DefaultLookUpText"
                    DataValueField="CountryCode" EnableViewState="false" CssClass="xTextBox" AppendDataBoundItems="true">
                    <asp:ListItem Value="">All Countries</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="lseValidCountryCountryCodeList" runat="server"
                    TargetControlID="ddlCountryCode" />
            </td>
        </tr>--%>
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
                <table cellpadding="3" cellspacing="3" border="0">
                    <tr>
                        <td>
                            <asp:TextBox ID="txtSShipNo" runat="server" CssClass="xTextBox"></asp:TextBox>
                            <asp:Button ID="btnAddSearchByShip" runat="server" CssClass="xTextBox" OnClick="btnAddSearchByShip_Click" />
                            <asp:FileUpload ID="fuExcel" runat="server" CssClass="xTextBox" />
                            &nbsp;
                            <asp:Button ID="btnUpload" runat="server" CssClass="xTextBox" OnClick="btnUpload_Click" />
                            &nbsp;
                            <asp:Button ID="btnDownload" runat="server" CssClass="xTextBox" OnClick="btnDownload_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="udpShipSearchMain" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <table cellpadding="2" cellspacing="2" border="0">
                                        <tr>
                                            <td rowspan="2">
                                                <asp:UpdatePanel ID="udpShipSearch" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:ListBox ID="lstShipNo" runat="server" Width="200px" Height="80" CssClass="xTextBox">
                                                        </asp:ListBox>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="btnRemoveSearchByShip" EventName="Click" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </td>
                                            <td>
                                                <asp:Button ID="btnRemoveSearchByShip" runat="server" CssClass="xTextBox" OnClick="btnRemoveSearchByShip_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Button ID="btnSSearch" runat="server" CssClass="xTextBox" OnClick="btnSSearch_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnUpload" />
                                    <asp:AsyncPostBackTrigger ControlID="btnAddSearchByShip" EventName="Click" />
                                </Triggers>
                            </asp:UpdatePanel>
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
                IRID
            </td>
            <td>
                <table cellpadding="3" cellspacing="3" border="0">
                    <tr>
                        <td>
                            <asp:TextBox ID="txtSIRID" runat="server" CssClass="xTextBox"></asp:TextBox>
                            <asp:Button ID="btnAddSearchByIRID" runat="server" CssClass="xTextBox" OnClick="btnAddSearchByIRID_Click" />
                            <asp:FileUpload ID="fuIRIDExcel" runat="server" CssClass="xTextBox" />
                            &nbsp;
                            <asp:Button ID="btnIRIDUpload" runat="server" CssClass="xTextBox" OnClick="btnIRIDUpload_Click" />
                            &nbsp;
                            <asp:Button ID="btnIRIDDownload" runat="server" CssClass="xTextBox" OnClick="btnIRIDDownload_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="udpIRIDSearchMain" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <table cellpadding="2" cellspacing="2" border="0">
                                        <tr>
                                            <td rowspan="2">
                                                <asp:UpdatePanel ID="udpIRIDSearch" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:ListBox ID="lstIRID" runat="server" Width="200px" Height="80" CssClass="xTextBox">
                                                        </asp:ListBox>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="btnRemoveSearchByIRID" EventName="Click" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </td>
                                            <td>
                                                <asp:Button ID="btnRemoveSearchByIRID" runat="server" CssClass="xTextBox" OnClick="btnRemoveSearchByIRID_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Button ID="btnIRIDSearch" runat="server" CssClass="xTextBox" OnClick="btnIRIDSearch_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:PostBackTrigger ControlID="btnIRIDUpload" />
                                    <asp:AsyncPostBackTrigger ControlID="btnAddSearchByIRID" EventName="Click" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <%--<tr>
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
                            <asp:DropDownList ID="ddlBProdName" runat="server" CssClass="xTextBox" DataTextField="ProdName"
                                DataValueField="ProdCode" onchange="flipflop1(this.value);" EnableViewState="false">
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddlBProdCode" runat="server" CssClass="xTextBox" DataTextField="ProdCode"
                                DataValueField="ProdCode" onchange="flipflop1(this.value);" EnableViewState="false">
                            </asp:DropDownList>
                            <asp:Button ID="btnAddSearchByProd" runat="server" CssClass="xTextBox" OnClick="btnAddSearchByProd_Click" />
                            <ajaxToolkit:ListSearchExtender ID="lseBProdName" runat="server" TargetControlID="ddlBProdName" />
                            <ajaxToolkit:ListSearchExtender ID="lseBProdCode" runat="server" TargetControlID="ddlBProdCode" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:UpdatePanel ID="udpProductSearchMain" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <table cellpadding="2" cellspacing="2" border="0">
                                        <tr>
                                            <td rowspan="2">
                                                <asp:UpdatePanel ID="udpProductSearch" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:ListBox ID="lstProducts" runat="server" Width="300px" Height="80" CssClass="xTextBox">
                                                        </asp:ListBox>
                                                    </ContentTemplate>
                                                    <Triggers>
                                                        <asp:AsyncPostBackTrigger ControlID="btnRemoveSearchByProd" EventName="Click" />
                                                    </Triggers>
                                                </asp:UpdatePanel>
                                            </td>
                                            <td>
                                                <asp:Button ID="btnRemoveSearchByProd" runat="server" CssClass="xTextBox" OnClick="btnRemoveSearchByProd_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Button ID="btnPSearch" runat="server" CssClass="xTextBox" OnClick="btnPSearch_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="btnAddSearchByProd" EventName="Click" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
                <br />
            </td>
        </tr>--%>
    </table>
    <hr />
    <br />
    <br />
    <br />
    <asp:UpdatePanel ID="upMain" runat="server" RenderMode="Inline" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:GridView ID="gvShipmentInfo" runat="server" AutoGenerateColumns="false" DataKeyNames="ShipNo"
                AllowPaging="true" PageSize="100" BorderWidth="0px" CellPadding="3" CellSpacing="1"
                CssClass="grid-view" OnRowCreated="gvShipmentInfo_RowCreated" OnRowCommand="gvShipmentInfo_RowCommand"
                OnDataBound="gvShipmentInfo_DataBound" OnRowDataBound="gvShipmentInfo_RowDataBound"
                OnPageIndexChanging="gvShipmentInfo_PageIndexChanging">
                <Columns>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            <input id="chkAll" onclick="CheckAll(this);" type="checkbox" />
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                        <ItemTemplate>
                            <asp:CheckBox ID="chkCheck" runat="server" onclick="CheckChanged(this);" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="SNo.">
                        <ItemTemplate>
                            <%# Container.DataItemIndex + 1%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="ShipNo" HeaderText="Ship No" />
                    <asp:BoundField DataField="SubProductSupplimentDesc" HeaderText="Product" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                    <asp:TemplateField HeaderText="Serial No">
                        <ItemTemplate>
                            <asp:TextBox ID="txtSerialNo" runat="server"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="OrderNum" HeaderText="Order Num" />
                    <asp:BoundField DataField="ItemNo" HeaderText="Item No" />
                    <asp:BoundField DataField="IRID" HeaderText="IRID" />
                    <asp:BoundField DataField="IRName" HeaderText="IR Name" />
                    <asp:BoundField DataField="Year" HeaderText="Year" />
                    <asp:BoundField DataField="Week" HeaderText="Week" />
                    <asp:BoundField DataField="Addr1" HeaderText="Address 1" />
                    <asp:BoundField DataField="Addr2" HeaderText="Address 2" />
                    <asp:BoundField DataField="City" HeaderText="City" />
                    <asp:BoundField DataField="Country" HeaderText="Country" />
                    <asp:BoundField DataField="State" HeaderText="State" />
                    <asp:BoundField DataField="ZipCode" HeaderText="Zip Code" />
                </Columns>
                <EmptyDataTemplate>
                    <strong>No Orders to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
            <br />
            <br />
            <asp:Button ID="btnAdd" runat="server" OnClick="btnAdd_Click" CssClass="xTextBox" />
            <br />
            <br />
            <asp:Panel ID="pFooter" runat="server">
                <asp:GridView ID="gvAddShipment" runat="server" AutoGenerateColumns="false" DataKeyNames="ShipNo"
                    AllowPaging="true" PageSize="50" BorderWidth="0px" CellPadding="3" CellSpacing="1"
                    CssClass="grid-view" OnRowCreated="gvAddShipment_RowCreated" OnRowCommand="gvAddShipment_RowCommand"
                    OnDataBound="gvAddShipment_DataBound" OnRowDataBound="gvAddShipment_RowDataBound"
                    OnPageIndexChanging="gvAddShipment_PageIndexChanging">
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <input id="chkAll1" onclick="CheckAll1(this);" type="checkbox" />
                            </HeaderTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <ItemTemplate>
                                <asp:CheckBox ID="chkCheck1" runat="server" onclick="CheckChanged1(this);" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="SNo.">
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--                        <asp:TemplateField HeaderText="Custom Kit" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                            <ItemTemplate>
                                <asp:HiddenField ID="hdfProdCode" runat="server" />
                                <asp:CheckBox ID="chkCustomKit" runat="server" AutoPostBack="True" Checked="false"
                                    OnCheckedChanged="chkCustomKit_CheckedChanged" />
                                <asp:UpdatePanel ID="updPanelCustomKit" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlBomLotID" runat="server" DataTextField="ID" DataValueField="BOMLotID"
                                            Visible="false">
                                            <asp:ListItem Text="Kit Log ID" Value="0" />
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:BoundField DataField="OrderNum" HeaderText="Order Num" />
                        <asp:BoundField DataField="ShipNo" HeaderText="Ship No" />
                        <asp:BoundField DataField="SubProductSupplimentDesc" HeaderText="Product" />
                        <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                        <asp:BoundField DataField="SerialNo" HeaderText="Serial No" />
                        <asp:BoundField DataField="ItemNo" HeaderText="Item No" />
                        <asp:BoundField DataField="IRID" HeaderText="IRID" />
                        <asp:BoundField DataField="IRName" HeaderText="IR Name" />
                        <asp:BoundField DataField="Year" HeaderText="Year" />
                        <asp:BoundField DataField="Week" HeaderText="Week" />
                        <asp:BoundField DataField="Addr1" HeaderText="Address 1" />
                        <asp:BoundField DataField="Addr2" HeaderText="Address 2" />
                        <asp:BoundField DataField="City" HeaderText="City" />
                        <asp:BoundField DataField="Country" HeaderText="Country" />
                        <asp:BoundField DataField="State" HeaderText="State" />
                        <asp:BoundField DataField="ZipCode" HeaderText="Zip Code" />
                    </Columns>
                </asp:GridView>
                <br />
                <br />
                <table cellpadding="3" cellspacing="3" border="0">
                    <tr>
                        <td>
                            Recipient Name
                        </td>
                        <td>
                            <asp:TextBox ID="txtRecpName" MaxLength="30" runat="server" CssClass="xTextBox"></asp:TextBox>
                        </td>
                        <td>
                            Recipient IRID
                        </td>
                        <td>
                            <asp:TextBox ID="txtRecpIRID" MaxLength="8" runat="server" CssClass="xTextBox"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Pickup Date
                        </td>
                        <td colspan="3">
                            <asp:TextBox ID="txtOrderDate" runat="server" Columns="10" CssClass="xTextBox" />
                            <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                            <ajaxToolkit:CalendarExtender ID="calOrderDate" runat="server" EnabledOnClient="true"
                                EnableViewState="false" TargetControlID="txtOrderDate" PopupButtonID="imgOrderDate"
                                Format="dd/MM/yyyy" FirstDayOfWeek="Sunday" />
                            <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,20}$" ControlToValidate="txtOrderDate" Display="None"
                                ErrorMessage=" Field is greater than 20 characters" runat="server" ValidationGroup="Packed" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate"
                                HighlightCssClass="xError" />
<%--                            <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtOrderDate" Operator="DataTypeCheck" Type="Date"
                                ErrorMessage=" Please enter a valid Date datatype" runat="server" ValidationGroup="Packed" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate"
                                HighlightCssClass="xError" />--%>
                            <asp:RequiredFieldValidator ID="rfvDate" EnableClientScript="true" SetFocusOnError="true"
                                ControlToValidate="txtOrderDate" Display="None" ErrorMessage=" Please enter Pickup date"
                                runat="server" ValidationGroup="Packed" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvDate" TargetControlID="rfvDate"
                                HighlightCssClass="xError" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Remarks
                        </td>
                        <td colspan="3">
                            <asp:TextBox ID="txtLineInfo" runat="server" ReadOnly="false" Text='<%# Bind("LineInfo") %>'
                                Columns="55" Height="50px" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revLineInfo" runat="server" EnableClientScript="true"
                                SetFocusOnError="true" ValidationExpression=".{1,2147483647}$" ControlToValidate="txtLineInfo"
                                Display="None" ErrorMessage=" Field is greater than 2147483647 characters" ValidationGroup="Packed"></asp:RegularExpressionValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLineInfo" TargetControlID="revLineInfo"
                                HighlightCssClass="xError">
                            </ajaxToolkit:ValidatorCalloutExtender>
                            <asp:CompareValidator ID="cvLineInfo" runat="server" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtLineInfo" Operator="DataTypeCheck" Type="String"
                                ErrorMessage=" Please enter a valid String datatype" ValidationGroup="Packed"></asp:CompareValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLineInfo" TargetControlID="cvLineInfo"
                                HighlightCssClass="xError" />
                            <asp:RequiredFieldValidator ID="rfvLineInfo" runat="server" ValidationGroup="Packed"
                                EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtLineInfo"
                                Display="None" ErrorMessage=" Please enter remarks"></asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvLineInfo" TargetControlID="rfvLineInfo"
                                HighlightCssClass="xError" />
                        </td>
                    </tr>
                </table>
                <br />
                <br />
                <asp:Button ID="btnPacked" runat="server" ToolTip="Creates Outgoing Slip" Text="Create Outgoing Slip"
                    CssClass="xTextBox" OnClick="btnPacked_Click" ValidationGroup="Packed" />
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnVSearch" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="btnSSearch" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="btnIRIDSearch" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
