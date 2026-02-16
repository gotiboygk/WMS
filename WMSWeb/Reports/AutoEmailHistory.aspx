<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="AutoEmailHistory.aspx.cs" Inherits="QI.UI.Admin.AutoEmailHistory" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
function SubmitDisable()
{
<%=Page.GetPostBackEventReference(btnSearch as Control)%>
document.getElementById('<%=btnSearch.ClientID%>').value="Processing!";
document.getElementById('<%=btnSearch.ClientID%>').disabled = true;
document.getElementById('<%=Progressdiv.ClientID%>').disabled = true;

}

    </script>

    <div class="Section1">
        Auto Email History</div>
    <div id="Progressdiv" runat="server">
        <table id="Table1" cellspacing="1" cellpadding="1" width="750" align="center" border="0">
            <tr>
                <%--<TD align="center" bgColor="#000000" colSpan="2"><asp:label id="Label1" runat="server" Font-Size="Small" Font-Bold="True" ForeColor="White"
							Font-Names="Verdana">Automated Email History </asp:label></TD>--%>
            </tr>
            <tr>
                <td valign="top" width="30%">
                    <asp:RadioButton ID="rdoIR" runat="server" OnCheckedChanged="rdoIR_CheckedChanged"
                        Checked="True" Text="IR ID" AutoPostBack="True" GroupName="Type"></asp:RadioButton>
                </td>
                <td>
                    <asp:TextBox ID="txtIR" runat="server" TextMode="MultiLine" Height="88px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td width="30%">
                    <asp:RadioButton ID="rdoEmailType" runat="server" OnCheckedChanged="rdoEmailType_CheckedChanged"
                        Text="Automated Email Type" AutoPostBack="True" GroupName="Type"></asp:RadioButton>
                </td>
                <td>
                    <asp:DropDownList ID="cboMon" runat="server" Enabled="False">
                    </asp:DropDownList>
                    <asp:DropDownList ID="cboDay" runat="server" Enabled="False">
                    </asp:DropDownList>
                    <asp:DropDownList ID="cboYr" runat="server" Enabled="False">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td width="30%">
                </td>
                <td>
                    <asp:DropDownList ID="cboEmailType" runat="server" Enabled="False">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td width="30%">
                </td>
                <td>
                    <asp:Button ID="btnSearch" runat="server" Text="Search" Width="80px" OnClientClick="SubmitDisable();"
                        OnClick="btnSearch_Click"></asp:Button>&nbsp;
                    <asp:Button ID="btnReset" runat="server" Text="Reset" Width="80px" OnClick="btnReset_Click">
                    </asp:Button>
                </td>
            </tr>
            <tr>
                <td width="30%">
                </td>
                <td>
                    <asp:Label ID="lblmsg" runat="server" Font-Size="X-Small" Font-Bold="True" ForeColor="Red"
                        Font-Names="Verdana" Visible="False"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2" height="10">
                </td>
            </tr>
            <tr>
                <td align="center" colspan="2" height="10">
                    <asp:DataGrid ID="dgSummary" runat="server" OnItemDataBound="dgSummary_ItemDataBound"
                        Font-Size="XX-Small" ForeColor="Black" Font-Names="Verdana" Width="500px" Visible="False"
                        GridLines="Vertical" CellPadding="1" BackColor="White" BorderWidth="1px" BorderStyle="Solid"
                        BorderColor="#999999" AutoGenerateColumns="False" PageSize="100" ShowFooter="True">
                        <FooterStyle Font-Bold="True" BackColor="WhiteSmoke"></FooterStyle>
                        <SelectedItemStyle Font-Bold="True" ForeColor="White" BackColor="#000099"></SelectedItemStyle>
                        <AlternatingItemStyle BackColor="#CCCCCC"></AlternatingItemStyle>
                        <HeaderStyle Font-Bold="True" ForeColor="White" BackColor="Black"></HeaderStyle>
                        <Columns>
                            <asp:BoundColumn DataField="EmailDesc" HeaderText="Email Type" FooterText="Total">
                            </asp:BoundColumn>
                            <asp:BoundColumn DataField="Sent" HeaderText="Total (Sent)" DataFormatString="{0:N0}">
                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            </asp:BoundColumn>
                            <asp:BoundColumn DataField="Not Sent" HeaderText="Total (Not Sent)" DataFormatString="{0:N0}">
                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            </asp:BoundColumn>
                            <asp:BoundColumn DataField="Total" HeaderText="Total" DataFormatString="{0:N0}">
                                <ItemStyle HorizontalAlign="Right"></ItemStyle>
                                <FooterStyle HorizontalAlign="Right"></FooterStyle>
                            </asp:BoundColumn>
                        </Columns>
                        <PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999" Mode="NumericPages">
                        </PagerStyle>
                    </asp:DataGrid>
                </td>
            </tr>
        </table>
        <table id="Table2" cellspacing="1" cellpadding="1" width="750" align="center" border="0">
            <tr>
                <td align="right" colspan="2">
                    <asp:Label ID="lbltotal" runat="server" Font-Size="X-Small" Font-Bold="True" ForeColor="Red"
                        Font-Names="Verdana" Visible="False"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:DataGrid ID="dtgresult" runat="server" OnPageIndexChanged="dtgresult_PageIndexChanged"
                        Font-Size="XX-Small" ForeColor="Black" Font-Names="Verdana" Width="100%" Visible="False"
                        GridLines="Vertical" CellPadding="1" BackColor="White" BorderWidth="1px" BorderStyle="Solid"
                        BorderColor="#999999" AutoGenerateColumns="False" AllowPaging="True">
                        <FooterStyle BackColor="#CCCCCC"></FooterStyle>
                        <SelectedItemStyle Font-Bold="True" ForeColor="White" BackColor="#000099"></SelectedItemStyle>
                        <AlternatingItemStyle BackColor="#CCCCCC"></AlternatingItemStyle>
                        <HeaderStyle Font-Bold="True" ForeColor="White" BackColor="Black"></HeaderStyle>
                        <Columns>
                            <asp:BoundColumn DataField="ShipNo" HeaderText="ShipNo"></asp:BoundColumn>
                            <asp:BoundColumn DataField="EarnType" HeaderText="ShipType"></asp:BoundColumn>
                            <asp:BoundColumn DataField="TCO" HeaderText="IR ID"></asp:BoundColumn>
                            <asp:BoundColumn DataField="IR Name" HeaderText="IR Name"></asp:BoundColumn>
                            <asp:BoundColumn DataField="TCExt" HeaderText="TCExt"></asp:BoundColumn>
                            <asp:BoundColumn DataField="ProdCode" HeaderText="ProdCode"></asp:BoundColumn>
                            <asp:BoundColumn DataField="ProdName" HeaderText="ProdName"></asp:BoundColumn>
                            <asp:BoundColumn DataField="Email" HeaderText="Email"></asp:BoundColumn>
                            <asp:BoundColumn DataField="EmailDesc" HeaderText="Email Type"></asp:BoundColumn>
                            <asp:BoundColumn DataField="Remark" HeaderText="Remark"></asp:BoundColumn>
                            <asp:BoundColumn DataField="Courier" HeaderText="Courier"></asp:BoundColumn>
                            <asp:BoundColumn DataField="AWB" HeaderText="AWB"></asp:BoundColumn>
                            <asp:BoundColumn DataField="CreateDate" HeaderText="Date"></asp:BoundColumn>
                            <asp:BoundColumn DataField="SendFlag" HeaderText="Automated Email Send List ?"></asp:BoundColumn>
                            <asp:BoundColumn DataField="UpdateFlag" HeaderText="Sent ?"></asp:BoundColumn>
                            <asp:BoundColumn DataField="SendDate" HeaderText="Send Date"></asp:BoundColumn>
                        </Columns>
                        <PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999" Mode="NumericPages">
                        </PagerStyle>
                    </asp:DataGrid>
                </td>
            </tr>
        </table>
    </div>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    </script>
</asp:Content>
