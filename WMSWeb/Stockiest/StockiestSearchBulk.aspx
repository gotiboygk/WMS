<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    Async="true" CodeFile="StockiestSearchBulk.aspx.cs" Inherits="Stockiest_StockiestSearchBulk"
    Title="Stockiest Search Bulk" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ctMain" ContentPlaceHolderID="MainContent" runat="Server">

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
        function resetTextBox() {
            var txtIRID = document.getElementById('<%= txtIRID.ClientID %>');
            txtIRID.value = "";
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

        function PrintMe() {
            document.getElementById("divNonprint").style.display = "none";
            window.print();
            document.getElementById("divNonprint").style.display = "inline";
            return false;
        }
    </script>

    <div class="Section">
        Outstanding Shipments</div>
    <p>
    </p>
    <table>
        <tr>
            <td>
                <asp:Label ID="lblSearchby" runat="server" Text="Search By"></asp:Label>
            </td>
            <td>
                <%--<asp:TextBox ID="TextBox1" runat="server" CssClass="xTextBox" MaxLength="8"></asp:TextBox>--%>
                <%--                        <asp:RequiredFieldValidator ID="rfvHeight" runat="server" EnableClientScript="true"
                    SetFocusOnError="true" ControlToValidate="txtIRID" Display="None" ValidationGroup="Search"
                    ErrorMessage=" Please enter the IRID." />
                <ajaxToolkit:ValidatorCalloutExtender ID="vrfvHeight" runat="server" TargetControlID="rfvHeight"
                    HighlightCssClass="xError" />--%>
                <br />
            </td>
        </tr>
        <tr>
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <asp:RadioButton ID="SearchIRID" runat="server" GroupName="SockiestSearch" Text="IR ID " />
            </td>
            <td>
                <asp:TextBox ID="txtIRID" runat="server" CssClass="xTextBox" MaxLength="8"></asp:TextBox>
                <%--                        <asp:RequiredFieldValidator ID="rfvHeight" runat="server" EnableClientScript="true"
                    SetFocusOnError="true" ControlToValidate="txtIRID" Display="None" ValidationGroup="Search"
                    ErrorMessage=" Please enter the IRID." />
                <ajaxToolkit:ValidatorCalloutExtender ID="vrfvHeight" runat="server" TargetControlID="rfvHeight"
                    HighlightCssClass="xError" />--%>
                <br />
            </td>
        </tr>
        <tr>
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <asp:RadioButton ID="SearchIRIDList" runat="server" GroupName="SockiestSearch" Text="Bulk IR ID"
                    onClick="resetTextBox();" />
            </td>
            <td>
                <asp:FileUpload ID="FileUploadIRID" CssClass="xTextBox" runat="server" />
                <asp:Button ID="Button2" runat="server" CssClass="xTextBox" OnClick="btnDownloadIRID_Click"
                    Text="Download Search Template" />
            </td>
        </tr>
        <tr>
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <asp:RadioButton ID="SearchShipNoList" runat="server" GroupName="SockiestSearch"
                    Text="Bulk Ship No" onClick="resetTextBox();" />
            </td>
            <td>
                <asp:FileUpload ID="FileUploadShipNo" CssClass="xTextBox" runat="server" />
                <asp:Button ID="Button3" runat="server" CssClass="xTextBox" OnClick="btnDownloadShipNo_Click"
                    Text="Download Search Template" />
            </td>
        </tr>
    </table>
    &nbsp;
    <asp:UpdatePanel ID="udpGrid" runat="server" RenderMode="Inline" UpdateMode="Conditional">
        <ContentTemplate>
            <table cellpadding="0" cellspacing="0" border="0" width="100%">
                <tr>
                    <td>
                        <%-- IR ID No
                        <asp:TextBox ID="txtIRID" runat="server" CssClass="xTextBox"></asp:TextBox>--%>
                        <%--                        <asp:RequiredFieldValidator ID="rfvHeight" runat="server" EnableClientScript="true"
                            SetFocusOnError="true" ControlToValidate="txtIRID" Display="None" ValidationGroup="Search"
                            ErrorMessage=" Please enter the IRID." />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vrfvHeight" runat="server" TargetControlID="rfvHeight"
                            HighlightCssClass="xError" />--%>
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="xTextBox" OnClick="btnSearch_Click"
                            ValidationGroup="Search" />
                    </td>
                </tr>
            </table>
            <br />
            <asp:GridView ID="gvwOrderHeader" runat="server" AutoGenerateColumns="False" BorderWidth="0px"
                CellPadding="3" CellSpacing="1" CssClass="grid-view" DataKeyNames="shipno,warehouseid"
                AllowPaging="True" OnRowCreated="gvwOrderHeader_RowCreated" OnRowCommand="gvwOrderHeader_RowCommand"
                OnDataBound="gvwOrderHeader_DataBound" 
                OnPageIndexChanging="gvwOrderHeader_PageIndexChanging">
                <Columns>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            <input id="chkAll" onclick="CheckAll(this);" type="checkbox" />
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                        <ItemTemplate>
                            <asp:CheckBox ID="chkCheck" runat="server" onclick="CheckChanged();" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="ShipNo">
                        <ItemTemplate>
                            <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("shipno") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product Code">
                        <ItemTemplate>
                            <asp:Label ID="lblProdCode" runat="server" Text='<%# Eval("prodcode") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product Name">
                        <ItemTemplate>
                            <asp:Label ID="lblProdName" runat="server" Text='<%# Eval("prodname") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="IR ID No">
                        <ItemTemplate>
                            <asp:Label ID="lblIRID" runat="server" Text='<%# Eval("tco") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                   
                   <asp:TemplateField HeaderText="IR Name">
                        <ItemTemplate>
                            <asp:Label ID="lblTCOName" runat="server" Text='<%# Eval("TCOName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Recipient Name">
                        <ItemTemplate>
                            <asp:Label ID="lblRecName" runat="server" Text='<%# Eval("RecipientName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    
                    <asp:TemplateField HeaderText="Order No">
                        <ItemTemplate>
                            <asp:Label ID="lblOrderNo" runat="server" Text='<%# Eval("ordernum") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Year">
                        <ItemTemplate>
                            <asp:Label ID="lblYear" runat="server" Text='<%# Eval("year") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Week">
                        <ItemTemplate>
                            <asp:Label ID="lblWeek" runat="server" Text='<%# Eval("week") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Item No">
                        <ItemTemplate>
                            <asp:Label ID="lblItemNo" runat="server" Text='<%# Eval("itemno") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Warehouse">
                        <ItemTemplate>
                            <asp:Label ID="lblWarehouseName" runat="server" Text='<%# Eval("Description") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <%--                    <asp:TemplateField HeaderText="Group">
                        <ItemTemplate>
                            <asp:Label ID="lblGroup" runat="server" Text='<%# Eval("Group") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <asp:Label ID="lblStatusDesc" runat="server" Text='<%# Eval("StatusDesc") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
            <br />
            <div id="divGridControl" runat="server" visible="false">
                <table cellpadding="3" cellspacing="3" border="0">
                    <tr>
                        <td>
                            Shipment Status
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="xTextBox">
                                <asp:ListItem Value="">Select Shipment Status</asp:ListItem>
                                <asp:ListItem Value="50">Shipped to TCO </asp:ListItem>
                                <asp:ListItem Value="53">Customer Pick Up </asp:ListItem>
                            </asp:DropDownList>
                            <%--                            <asp:RequiredFieldValidator ID="rfvStatus" ValidationGroup="submit" EnableClientScript="true"
                                SetFocusOnError="true" ControlToValidate="ddlStatus" Display="None" ErrorMessage="Please select shipment status."
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvStatus" TargetControlID="rfvStatus"
                                HighlightCssClass="xError" />--%>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Remarks
                        </td>
                        <td>
                            <asp:TextBox ID="txtLineInfo" runat="server" ReadOnly="false" Text='<%# Bind("LineInfo") %>'
                                Columns="55" Height="50px" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox" />
                            <%--                            <asp:RegularExpressionValidator ID="revLineInfo" runat="server" ValidationGroup="submit"
                                EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2147483647}$"
                                ControlToValidate="txtLineInfo" Display="None" ErrorMessage=" Field is greater than 2147483647 characters" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vrevLineInfo" runat="server" TargetControlID="revLineInfo"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvLineInfo" runat="server" ValidationGroup="submit" EnableClientScript="true"
                                SetFocusOnError="true" Display="None" ControlToValidate="txtLineInfo" Operator="DataTypeCheck"
                                Type="String" ErrorMessage=" Please enter a valid String datatype" />
                            <ajaxToolkit:ValidatorCalloutExtender ID="vcvLineInfo" runat="server" TargetControlID="cvLineInfo"
                                HighlightCssClass="xError" />--%>
                        </td>
                    </tr>
                </table>
                <br />
                <asp:Button ID="btnUpdate" runat="server" CssClass="xTextBox" ValidationGroup="submit"
                    Text="Confirm Update" ToolTip="Updates the shipments to Ship to TCO/Customer Pickup."
                    OnClick="btnUpdate_Click" />
            </div>
        </ContentTemplate>
        <Triggers>
            <%--<asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />--%>
            <asp:PostBackTrigger ControlID="btnSearch" />
        </Triggers>
    </asp:UpdatePanel>

    <script language="javascript" type="text/javascript">
        function disableButtonOnClick(oButton, sButtonText, sCssClass) {
            oButton.disabled = true;
        }        
    </script>

</asp:Content>
<asp:Content ID="ctFooter" ContentPlaceHolderID="cpFooter" runat="Server">
</asp:Content>
