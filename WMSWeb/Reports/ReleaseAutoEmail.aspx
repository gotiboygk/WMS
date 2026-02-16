<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="ReleaseAutoEmail.aspx.cs" Inherits="QI.UI.Admin.ReleaseAutoEmail" %>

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
        Release Auto Email</div>
    <div id="Progressdiv" runat="server">
        <table id="Table1" cellspacing="1" cellpadding="1" width="750" align="center" border="0">
            <tr>
                <td align="center" bgcolor="#000000" colspan="2">
                    <asp:Label ID="Label1" runat="server" Font-Names="Verdana" ForeColor="White" Font-Bold="True"
                        Font-Size="Small">Release Automated Email </asp:Label><br>
                    <asp:Label ID="Label3" runat="server" Font-Names="Verdana" ForeColor="Yellow" Font-Bold="True"
                        Font-Size="XX-Small">Email send automatically at 02:00 am every day</asp:Label>
                </td>
            </tr>
            <tr>
                <td width="30%">
                    <asp:Label ID="Label2" runat="server">Date :</asp:Label>
                </td>
                <td style="height: 18px">
                    <asp:DropDownList ID="cboMon" runat="server" Enabled="false">
                    </asp:DropDownList>
                    <asp:DropDownList ID="cboDay" runat="server" Enabled="false">
                    </asp:DropDownList>
                    <asp:DropDownList ID="cboYr" runat="server" Enabled="false">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td width="30%">
                    <asp:RadioButton ID="rdoEmailType" runat="server" OnCheckedChanged="rdoEmailType_CheckedChanged"
                        GroupName="Type" Checked="True" AutoPostBack="True" Text="Automated Email Type ">
                    </asp:RadioButton>
                </td>
                <td>
                    <asp:DropDownList ID="cboEmailType" runat="server">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td valign="top" width="30%">
                    <asp:RadioButton ID="rdoShipNo" runat="server" OnCheckedChanged="rdoShipNo_CheckedChanged"
                        GroupName="Type" AutoPostBack="True" Text="ShipNo"></asp:RadioButton>
                </td>
                <td>
                    <asp:TextBox ID="txtShipNo" runat="server" Height="88px" TextMode="MultiLine"></asp:TextBox>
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
                    <asp:Label ID="lblmsg" runat="server" Font-Names="Verdana" ForeColor="Red" Font-Bold="True"
                        Font-Size="X-Small" Visible="False"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="30%">
                </td>
                <td>
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" Width="80px" Visible="False"
                        OnClick="btnUpdate_Click"></asp:Button>&nbsp;
                    <asp:Button ID="btnExport" runat="server" Text="Export" Width="80px" Visible="False"
                        OnClick="btnExport_Click"></asp:Button>
                </td>
            </tr>
        </table>
        <table id="Table2" cellspacing="1" cellpadding="1" width="750" align="center" border="0">
            <tr>
                <td width="30%">
                    <asp:CheckBox ID="SelectAll" runat="server" Font-Names="Verdana" ForeColor="Red"
                        Font-Bold="True" Font-Size="X-Small" AutoPostBack="True" Text="Delete All" Visible="False"
                        OnCheckedChanged="SelectAll_CheckedChanged"></asp:CheckBox>
                </td>
                <td align="right">
                    <asp:Label ID="lbltotal" runat="server" Font-Names="Verdana" ForeColor="Red" Font-Bold="True"
                        Font-Size="X-Small" Visible="False"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:DataGrid ID="dtgresult" runat="server" OnSortCommand="dtgresult_SortCommand"
                        OnPageIndexChanged="dtgresult_PageIndexChanged" Font-Names="Verdana" ForeColor="Black"
                        Font-Size="XX-Small" Width="100%" Visible="False" AllowSorting="True" GridLines="Vertical"
                        CellPadding="1" BackColor="White" BorderWidth="1px" BorderStyle="Solid" BorderColor="#999999"
                        AutoGenerateColumns="False" AllowPaging="True">
                        <FooterStyle BackColor="#CCCCCC"></FooterStyle>
                        <SelectedItemStyle Font-Bold="True" ForeColor="White" BackColor="#000099"></SelectedItemStyle>
                        <AlternatingItemStyle BackColor="#CCCCCC"></AlternatingItemStyle>
                        <HeaderStyle Font-Bold="True" ForeColor="White" BackColor="Black"></HeaderStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="20px"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Center" Width="20px"></ItemStyle>
                                <ItemTemplate>
                                    <asp:CheckBox ID="Select" runat="server"></asp:CheckBox>
                                </ItemTemplate>
                                <FooterStyle Wrap="False"></FooterStyle>
                            </asp:TemplateColumn>
                            <asp:BoundColumn DataField="ShipNo" SortExpression="ShipNo" HeaderText="ShipNo">
                            </asp:BoundColumn>
                            <asp:BoundColumn DataField="ShipType" HeaderText="ShipType"></asp:BoundColumn>
                            <asp:BoundColumn DataField="IRID" HeaderText="IR ID"></asp:BoundColumn>
                            <asp:BoundColumn DataField="IRName" HeaderText="IR Name"></asp:BoundColumn>
                            <asp:BoundColumn DataField="TCExt" HeaderText="TCExt"></asp:BoundColumn>
                            <asp:BoundColumn DataField="ProdCode" SortExpression="ProdCode" HeaderText="ProdCode">
                            </asp:BoundColumn>
                            <asp:BoundColumn DataField="ProdName" HeaderText="ProdName"></asp:BoundColumn>
                            <asp:BoundColumn DataField="Email" HeaderText="Email"></asp:BoundColumn>
                            <asp:BoundColumn DataField="EmailType" HeaderText="Email Type"></asp:BoundColumn>
                            <asp:BoundColumn DataField="Remark" HeaderText="Remark"></asp:BoundColumn>
                            <asp:BoundColumn DataField="Country" SortExpression="Country" HeaderText="Country">
                            </asp:BoundColumn>
                            <asp:BoundColumn DataField="Courier" HeaderText="Courier"></asp:BoundColumn>
                            <asp:BoundColumn DataField="AWB" HeaderText="AWB"></asp:BoundColumn>
                            <asp:BoundColumn Visible="False" DataField="ID" HeaderText="ID"></asp:BoundColumn>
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
