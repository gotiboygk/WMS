<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="ReleaseReserved.aspx.cs" Inherits="QI.UI.Admin.Release_Reserved" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">

        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginRequestHandler)
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler)
        function beginRequestHandler() {
            var btnSearch = document.getElementById('<%= btnSubmit.ClientID %>');
            btnSearch.disabled = true;

            var updateProgress1 = $get('<%= UpdateProgress1.ClientID %>');
            updateProgress1.style.display = '';
        }
        function endRequestHandler() {
            var btnSearch = document.getElementById('<%= btnSubmit.ClientID %>');
            btnSearch.disabled = false;

            var updateProgress1 = $get('<%= UpdateProgress1.ClientID %>');
            updateProgress1.style.display = (updateProgress1.style.display == '') ? 'none' : '';
        }
        function VSearch() {
            var validated = Page_ClientValidate("VSearch");
            return validated;
        }
        function CheckAll(oCheckBox) {
            var chkState = oCheckBox.checked;
            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                    e.checked = ChkState;
            }
        }
    </script>

    <div class="Section1">
        Release Reserved Shipment</div>
    <p>
    </p>
    <table id="Table1" width="750" align="center" border="0">
        <tr>
            <%--<TD align="center" bgColor="#000000" colSpan="2"><asp:label id="Label2" runat="server" ForeColor="White" Font-Bold="True" Font-Names="Verdana">Release Reserved Shipment</asp:label></TD>--%>
        </tr>
        <tr>
            <td width="25%">
                <asp:Label ID="Label1" runat="server">Date :</asp:Label>
            </td>
            <td>
                <asp:RadioButton ID="rboday" runat="server" GroupName="Grouptype" />
                <asp:DropDownList ID="cboYr" runat="server">
                </asp:DropDownList>
                <asp:DropDownList ID="cboMon" runat="server">
                </asp:DropDownList>
                <asp:DropDownList ID="cboDay" runat="server">
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td width="25%">
                <asp:Label ID="Label2" runat="server">IR ID :</asp:Label>
            </td>
            <td>
                <asp:RadioButton ID="rboIRID" runat="server" GroupName="GroupType" />
                <asp:TextBox ID="txtIRID" runat="server" CssClass="xTextBox" Text=""></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td width="25%">
                <asp:Label ID="Label3" runat="server">ShipNo :</asp:Label>
            </td>
            <td>
                <asp:RadioButton ID="rboShipNo" runat="server" GroupName="GroupType" />
                <asp:TextBox ID="txtShipNo" runat="server" CssClass="xTextBox" Text=""></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td width="25%" height="10">
            </td>
            <td height="10">
                <asp:Label ID="lblErrMsg" runat="server" ForeColor="Red" Font-Bold="True" Font-Names="Verdana"
                    Font-Size="X-Small"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="25%">
            </td>
            <td>
                <asp:Button ID="btnSubmit" runat="server" Width="80px" Text="Submit" OnClick="btnSubmit_Click">
                </asp:Button>&nbsp;
                <asp:Button ID="btnReset" runat="server" Width="80px" Text="Reset" OnClick="btnReset_Click">
                </asp:Button>
            </td>
        </tr>
    </table>
    <table id="Table2" width="750" align="center" border="0">
        <tr>
            <td width="100">
                <table id="Table3" width="700" border="0">
                    <tr>
                        <td width="130">
                            <asp:CheckBox ID="SelectAll" runat="server" ForeColor="Red" Font-Bold="True" Font-Names="Verdana"
                                Font-Size="X-Small" Text="Select All ?" Visible="False"></asp:CheckBox>
                        </td>
                        <td>
                            <asp:Button ID="btnUpdate" runat="server" Width="80px" Text="Update" OnClick="btnUpdate_Click">
                            </asp:Button>
                            <asp:Button ID="btnExport" runat="server" Width="80px" Text="Export" Visible="False"
                                OnClick="btnExport_Click"></asp:Button>
                        </td>
                        <td>
                            <asp:Label ID="lblTotal" runat="server" ForeColor="Red" Font-Bold="True" Font-Names="Verdana"
                                Font-Size="X-Small"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="updPanel"
                DisplayAfter="0">
                <ProgressTemplate>
                    <div>
                        <img alt="" border="0" src="../Images/Global/ProgressIndicator.gif" />
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
            <asp:DataGrid ID="dgDetails" runat="server" CssClass="grid-view" PageSize="30" AllowPaging="True"
                Visible="False" AutoGenerateColumns="False" OnPageIndexChanged="dgDetails_PageIndexChanged">
                <%--<FooterStyle BackColor="#CCCCCC"></FooterStyle>
							<SelectedItemStyle Font-Bold="True" ForeColor="White" BackColor="#000099"></SelectedItemStyle>
							<AlternatingItemStyle BackColor="#CCCCCC"></AlternatingItemStyle>
							<HeaderStyle Font-Bold="True" ForeColor="White" BackColor="Black"></HeaderStyle>--%>
                <Columns>
                    <asp:TemplateColumn>
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="20px"></HeaderStyle>
                        <ItemStyle HorizontalAlign="Center" Width="20px"></ItemStyle>
                        <ItemTemplate>
                            <asp:CheckBox ID="Select" runat="server"></asp:CheckBox>
                        </ItemTemplate>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:TemplateColumn>
                    <asp:BoundColumn DataField="ShipNo" HeaderText="Ship No"></asp:BoundColumn>
                    <asp:BoundColumn DataField="TCO" HeaderText="TCO"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Type" HeaderText="Type"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Orderno" HeaderText="Order No"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Itemno" HeaderText="Item No"></asp:BoundColumn>
                    <asp:BoundColumn DataField="ProductCode" HeaderText="Product Code"></asp:BoundColumn>
                    <asp:BoundColumn DataField="ProductName" HeaderText="Product Name"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Week" HeaderText="Week"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Year" HeaderText="Year"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Status" HeaderText="Status"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Remark" HeaderText="Remark"></asp:BoundColumn>
                    <asp:BoundColumn DataField="TransDate" HeaderText="Trans Date"></asp:BoundColumn>
                    <asp:BoundColumn DataField="RecipientName" HeaderText="Recipient Name"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Addr1" HeaderText="Addr1"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Addr2" HeaderText="Addr2"></asp:BoundColumn>
                    <asp:BoundColumn DataField="City" HeaderText="City"></asp:BoundColumn>
                    <asp:BoundColumn DataField="ZipCode" HeaderText="ZipCode"></asp:BoundColumn>
                    <asp:BoundColumn DataField="State" HeaderText="State"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Country" HeaderText="Country"></asp:BoundColumn>
                    <asp:BoundColumn DataField="ContactNo_Home" HeaderText="ContactNo_Home"></asp:BoundColumn>
                    <asp:BoundColumn DataField="ContactNo_Office" HeaderText="ContactNo_Office"></asp:BoundColumn>
                    <asp:BoundColumn DataField="ContactNo_Mobile" HeaderText="ContactNo_Mobile"></asp:BoundColumn>
                </Columns>
                <%--<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999" Mode="NumericPages"></PagerStyle>--%>
            </asp:DataGrid>
            <asp:DataGrid ID="dgDetails1" runat="server" Visible="False" CssClass="grid-view"
                AllowPaging="True" PageSize="30" AutoGenerateColumns="False" OnPageIndexChanged="dgDetails1_PageIndexChanged">
                <%--<FooterStyle BackColor="#CCCCCC"></FooterStyle>
							<SelectedItemStyle Font-Bold="True" ForeColor="White" BackColor="#000099"></SelectedItemStyle>
							<AlternatingItemStyle BackColor="#CCCCCC"></AlternatingItemStyle>
							<HeaderStyle Font-Bold="True" ForeColor="White" BackColor="Black"></HeaderStyle>--%>
                <Columns>
                    <asp:BoundColumn DataField="ShipNo" HeaderText="Ship No"></asp:BoundColumn>
                    <asp:BoundColumn DataField="TCO" HeaderText="TCO"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Type" HeaderText="Type"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Orderno" HeaderText="Order No"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Itemno" HeaderText="Item No"></asp:BoundColumn>
                    <asp:BoundColumn DataField="ProductCode" HeaderText="Product Code"></asp:BoundColumn>
                    <asp:BoundColumn DataField="ProductName" HeaderText="Product Name"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Week" HeaderText="Week"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Year" HeaderText="Year"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Status" HeaderText="Status"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Remark" HeaderText="Remark"></asp:BoundColumn>
                    <asp:BoundColumn DataField="TransDate" HeaderText="Trans Date"></asp:BoundColumn>
                    <asp:BoundColumn DataField="RecipientName" HeaderText="Recipient Name"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Addr1" HeaderText="Addr1"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Addr2" HeaderText="Addr2"></asp:BoundColumn>
                    <asp:BoundColumn DataField="City" HeaderText="City"></asp:BoundColumn>
                    <asp:BoundColumn DataField="ZipCode" HeaderText="ZipCode"></asp:BoundColumn>
                    <asp:BoundColumn DataField="State" HeaderText="State"></asp:BoundColumn>
                    <asp:BoundColumn DataField="Country" HeaderText="Country"></asp:BoundColumn>
                    <asp:BoundColumn DataField="ContactNo_Home" HeaderText="ContactNo_Home"></asp:BoundColumn>
                    <asp:BoundColumn DataField="ContactNo_Office" HeaderText="ContactNo_Office"></asp:BoundColumn>
                    <asp:BoundColumn DataField="ContactNo_Mobile" HeaderText="ContactNo_Mobile"></asp:BoundColumn>
                </Columns>
                <%--<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999" Mode="NumericPages"></PagerStyle>--%>
            </asp:DataGrid>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnUpdate" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
