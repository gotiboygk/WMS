<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" Title="Shipment History"
    CodeFile="ShipmentHistoryView.aspx.cs" Inherits="QI.UI.Admin.Shipments_ShipmentHistory" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Shipments History</div>
    <p>
    </p>
    <table align="center">
        <tr align="center">
            <td align="center">
                <span class="style2">Shipment History</span><asp:GridView ID="gvResult" runat="server"
                    AutoGenerateColumns="False" Font-Names="Verdana" Font-Size="XX-Small" PageSize="20"
                    Width="257px" CssClass="style1" Style="text-align: center; font-size: small">
                    <Columns>
                        <asp:BoundField DataField="TransDate" HeaderText="Time" />
                        <asp:BoundField DataField="StatusDesc" HeaderText="Status" />
                        <asp:BoundField DataField="UserID" HeaderText="Staff" />
                        <asp:TemplateField HeaderText="Remark">
                            <ItemTemplate>
                                <asp:Label ID="lblRemark" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Remark") %>'>
                                </asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="300px" />
                            <ControlStyle Width="300px" />
                            <FooterStyle Width="300px" />
                            <HeaderStyle Width="300px" />
                        </asp:TemplateField>
                    </Columns>
                    <HeaderStyle Font-Names="Verdana" Font-Size="XX-Small" />
                    <AlternatingRowStyle BackColor="LightGray" />
                </asp:GridView>
            </td>
        </tr>
    </table>
</asp:Content>
