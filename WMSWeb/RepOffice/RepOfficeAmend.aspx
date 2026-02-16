<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="RepOfficeAmend.aspx.cs" Inherits="QI.UI.Admin.RepOfficeAmend" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
function SubmitDisable()
{
<%=Page.GetPostBackEventReference(btnSubmit as Control)%>
document.getElementById('<%=Progressdiv.ClientID%>') .disabled = true;
document.getElementById('<%=btnSubmit.ClientID%>') .disabled = true;
}

function UpdateDisable()
{
<%=Page.GetPostBackEventReference(btnupdate as Control)%>
document.getElementById('<%=Progressdiv.ClientID%>') .disabled = true;
document.getElementById('<%=btnupdate.ClientID%>') .disabled = true;
}
    </script>

    <div class="Section1">
        Rep Office Shipment Handling</div>
    <p>
    </p>
    <div id="Progressdiv" runat="server">
        <table id="Table1" cellspacing="1" cellpadding="1" width="750" align="center" border="0">
            <tr>
                <%--<TD align="center" bgColor="#000000" colSpan="2"><asp:label id="Label1" runat="server" Font-Size="Small" Font-Bold="True" ForeColor="White"
							Font-Names="Verdana">Rep Office Shipment Handling </asp:label></TD>--%>
            </tr>
            <tr>
                <td width="25%">
                    <asp:Label ID="lblIR" runat="server">IR ID :</asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtIR" runat="server" MaxLength="10"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td width="25%">
                    <asp:Label ID="lblOIS" runat="server">OIS No. :</asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtOISNo" runat="server" MaxLength="20"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td width="25%">
                </td>
                <td>
                    <asp:DropDownList ID="listsearch" runat="server" Width="160px" Font-Bold="True" OnSelectedIndexChanged="listsearch_OnSelectedIndexChanged"
                        AutoPostBack="true">
                        <asp:ListItem Value="1" Selected="True">Release</asp:ListItem>
                        <asp:ListItem Value="2">Return</asp:ListItem>
                        <asp:ListItem Value="3">Reship</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td width="25%">
                    <asp:Label ID="lblShipAction" runat="server" Font-Bold="true" Text="Is this returned shipment for Change Product??"
                        Visible="false" />
                </td>
                <td>
                    <asp:DropDownList ID="ddlShipAction" runat="server" Visible="false" />
                </td>
            </tr>
            <tr>
                <td width="25%">
                </td>
                <td>
                    <asp:Button ID="btnSubmit" runat="server" Width="80px" Text="Submit" OnClientClick="SubmitDisable();"
                        OnClick="btnSubmit_Click"></asp:Button>&nbsp;
                    <asp:Button ID="btnReset" runat="server" Width="80px" Text="Reset" OnClick="btnReset_Click">
                    </asp:Button>&nbsp;
                    <asp:Button ID="btnupdate" runat="server" Width="80px" Text="Update" OnClientClick="UpdateDisable();"
                        Enabled="False" OnClick="btnUpdate_Click"></asp:Button>
                </td>
            </tr>
            <tr>
                <td width="25%">
                </td>
                <td>
                    <p>
                        <asp:Label ID="lblmsg" runat="server" Font-Size="X-Small" Font-Bold="True" ForeColor="Red"
                            Font-Names="Verdana"></asp:Label></p>
                </td>
            </tr>
        </table>
        <p>
            &nbsp;</p>
        <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <p>
                    <asp:DataGrid ID="dgresult" runat="server" CssClass="grid-view" AutoGenerateColumns="False">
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
                            <asp:BoundColumn DataField="Shipno" HeaderText="ShipNo"></asp:BoundColumn>
                            <asp:BoundColumn DataField="ordernum" HeaderText="Order No"></asp:BoundColumn>
                            <asp:BoundColumn DataField="ItemNo" HeaderText="Item No"></asp:BoundColumn>
                            <asp:BoundColumn DataField="Prodcode" HeaderText="Product"></asp:BoundColumn>
                            <asp:BoundColumn DataField="CountryName" HeaderText="Country"></asp:BoundColumn>
                            <asp:BoundColumn DataField="TCO" HeaderText="IR ID"></asp:BoundColumn>
                            <asp:BoundColumn DataField="IRName" HeaderText="IR Name"></asp:BoundColumn>
                            <asp:BoundColumn DataField="StatusDesc" HeaderText="Shipment Status"></asp:BoundColumn>
                            <asp:BoundColumn DataField="Remark" HeaderText="Remark"></asp:BoundColumn>
                            <asp:BoundColumn DataField="RSIDNo" HeaderText="OIS No."></asp:BoundColumn>
                            <asp:TemplateColumn HeaderText="Remark">
                                <HeaderStyle HorizontalAlign="Center" Width="150px"></HeaderStyle>
                                <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="150px">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtRemark" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                        Width="150px" MaxLength="255"></asp:TextBox>
                                </ItemTemplate>
                                <FooterStyle Wrap="False"></FooterStyle>
                            </asp:TemplateColumn>
                        </Columns>
                        <%--<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999"></PagerStyle>--%>
                    </asp:DataGrid></p>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
</asp:Content>
