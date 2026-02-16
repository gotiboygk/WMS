<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="ShipmentView.aspx.cs" Inherits="QI.UI.Admin.Shipments_ShipmentView" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="uc1" TagName="SearchControlView" Src="../Usercontrols/SearchControlView.ascx" %>
<%@ Register Assembly="Flan.Controls" Namespace="Flan.Controls" TagPrefix="cc1" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section1">
        Shipments View</div>
    <p>
    </p>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table id="Table1" cellspacing="1" cellpadding="1" width="750" align="center" border="0">
                <tr>
                    <td>
                        <uc1:SearchControlView ID="SearchControl1" runat="server" OnResetButtonClick="ResetBtn_Click"
                            OnSearchButtonClick="SearchBtn_Click"></uc1:SearchControlView>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table id="Table2" cellspacing="1" cellpadding="1" width="100%" border="0">
                            <tr>
                                <td>
                                    <asp:Button ID="btnExport" OnClick="btnExport_Click" runat="server" Text="Export to Excel">
                                    </asp:Button>
                                </td>
                                <td align="right">
                                    <asp:Table ID="PageTable" runat="server" GridLines="None">
                                        <asp:TableRow Height="22px">
                                            <asp:TableCell>
                                                <asp:Label runat="server" Width="150px" ID="TotalLabel" Font-Size="XX-Small" Font-Names="Verdana"></asp:Label>
                                            </asp:TableCell>
                                            <asp:TableCell>
                                                <asp:Button runat="server" Width="20px" OnClick="PrevBtn_Click" ID="PrevBtn" Height="20px"
                                                    Font-Size="XX-Small" Font-Names="Verdana" Text="-"></asp:Button>
                                            </asp:TableCell>
                                            <asp:TableCell Width="30px" Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"
                                                Text="Page"></asp:TableCell>
                                            <asp:TableCell>
                                                <asp:TextBox runat="server" Width="50px" Font-Size="XX-Small" Font-Names="Verdana"
                                                    ID="PageNumTB"></asp:TextBox>
                                            </asp:TableCell>
                                            <asp:TableCell>
                                                <asp:Label runat="server" Width="60px" Font-Size="XX-Small" Font-Names="Verdana"
                                                    ID="TotalPageLabel"></asp:Label>
                                            </asp:TableCell>
                                            <asp:TableCell>
                                                <asp:Button runat="server" Width="35px" OnClick="GoButton_Click" ID="GoBtn" Height="20px"
                                                    Font-Size="XX-Small" Font-Names="Verdana" Text="GO"></asp:Button>
                                            </asp:TableCell>
                                            <asp:TableCell>
                                                <asp:Button runat="server" Width="20px" OnClick="NextBtn_Click" ID="NextBtn" Height="20px"
                                                    Font-Size="XX-Small" Font-Names="Verdana" Text="+"></asp:Button>
                                            </asp:TableCell>
                                        </asp:TableRow>
                                    </asp:Table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <asp:DataGrid ID="DataGrid1" runat="server" PageSize="20" Font-Names="Verdana" Width="900px"
                OnPageIndexChanged="PageIndex_Changed" OnSortCommand="SortButton_Clicked" OnItemCommand="DataGrid1_ItemCommand"
                AllowSorting="True" AutoGenerateColumns="False" AllowPaging="True" Font-Size="XX-Small"
                EnableViewState="true">
                <AlternatingItemStyle BackColor="LightGray"></AlternatingItemStyle>
                <ItemStyle Font-Size="X-Small" HorizontalAlign="Center"></ItemStyle>
                <HeaderStyle HorizontalAlign="Center" Height="20px" ForeColor="Black" BackColor="DarkGray">
                </HeaderStyle>
                <Columns>
                    <asp:TemplateColumn SortExpression="Shipno" HeaderText="Ship #">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                        <ItemTemplate>
                            <a href="javascript:GetReport('ShipmentDetail.aspx','ShipmentDetail', '<%# Eval("Shipno") %>');">
                                <%#Eval("Shipno") %></a>
                            <asp:Label ID="lnkShip" Visible="false" Text='<%# Eval("Shipno") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:BoundColumn DataField="warehouseid" HeaderText="Warehouse">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:HyperLinkColumn DataNavigateUrlField="Email" DataNavigateUrlFormatString="mailto:{0}"
                        DataTextField="TCO" SortExpression="TCO" HeaderText="IR ID ">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="80px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="80px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:HyperLinkColumn>
                    <asp:BoundColumn DataField="TCExt" SortExpression="TCExt" HeaderText="TCExt">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="70px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="60px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="OrderNum" SortExpression="OrderNum" HeaderText="OrderNo">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="70px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="60px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="ItemNo" HeaderText="Item No">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="CANNo" HeaderText="CAN No">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="ShipType" SortExpression="ShipType" HeaderText="Type">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="70px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="60px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="Year" SortExpression="Year" HeaderText="Year">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="70px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="80px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="Week" SortExpression="Week" HeaderText="Week">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="70px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="80px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundColumn>
                    <asp:TemplateColumn SortExpression="StatusDesc" HeaderText="Ship Status">
                        <HeaderStyle Width="70px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                        <ItemTemplate>
                            <a href="javascript:GetReport('ShipmentHistoryView.aspx','ShipmentHistoryView', '<%# Eval("Shipno") %>');">
                                <%#Eval("StatusDesc")%></a>
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:BoundColumn Visible="False" DataField="DateEarned" HeaderText="Issued Date">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="60px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn Visible="False" DataField="SCSDate" HeaderText="Scheduled Ship Date">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="60px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="Remark" HeaderText="Remark">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="100px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="100px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="ProdCode" HeaderText="ProdCode">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="60px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="ComboProdCode" HeaderText="ComboProdCode">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="100px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="ProdName" HeaderText="ProdName">
                        <HeaderStyle HorizontalAlign="Center" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:TemplateColumn HeaderText="Reserved">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                        <ItemTemplate>
                            <%--<asp:CheckBox id="chkReserved" Runat="server" AutoPostBack="true" Checked='<%# DataBinder.Eval(Container, "DataItem.Reserved") %>' Enabled=False >
							</asp:CheckBox>--%>
                            <asp:CheckBox ID="chkReserved" runat="server" AutoPostBack="true" Checked='<%# getbool(Eval("Reserved").ToString()) %>'
                                Enabled="False"></asp:CheckBox>
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:BoundColumn DataField="IsRepPickUp" HeaderText="Pick Up ">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="Stockistname" HeaderText="Stockist">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="CountryName" HeaderText="Country">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="100px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="100px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="AWB" HeaderText="AWB">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="120px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="120px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="ContactNo_Home" HeaderText="ContactNo_Home">
                        <ItemStyle Font-Size="XX-Small"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="ContactNo_Office" HeaderText="ContactNo_Office">
                        <ItemStyle Font-Size="XX-Small"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="ContactNo_Mobile" HeaderText="ContactNo_Mobile">
                        <ItemStyle Font-Size="XX-Small"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="RecipientName" HeaderText="RecipientName">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="PaymentMode" HeaderText="PaymentMode">
                        <HeaderStyle HorizontalAlign="Center" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="ReferenceNo" HeaderText="Reference No">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundColumn>
<%--                    <asp:BoundColumn DataField="SerialNo" HeaderText="Serial #">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundColumn>--%>
                    <asp:BoundColumn DataField="PreCallStatus" HeaderText="PreCall Status">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="PreCallRefStatus" HeaderText="PreCall Referrer Status">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="IsValidAddress" HeaderText="Is Valid Address ?">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="IsShippingNo" HeaderText="Is Valid Shipping no ?">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundColumn>
                    <asp:BoundColumn DataField="IsMobileNo" HeaderText="Is Valid MobileNo ?">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundColumn>
                </Columns>
                <PagerStyle HorizontalAlign="Right" Mode="NumericPages"></PagerStyle>
            </asp:DataGrid>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExport" />
            <%-- <asp:PostBackTrigger ControlID="PrevBtn" />
    <asp:PostBackTrigger ControlID="NextBtn" />
    <asp:PostBackTrigger ControlID="GoBtn" />--%>
        </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" AssociatedUpdatePanelID="UpdatePanel1" runat="server"
        DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <div>
                <img border="0" src="../Images/Global/ProgressIndicator.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <cc1:UpdateProgressOverlayExtender ID="UpdateProgressOverlayExtender3" runat="server"
        CssClass="updateProgress" TargetControlID="udProgress" OverlayType="Browser" />

    <script language="javascript" type="text/javascript">

 function GetReport(src, title, myshipno) {
   
   window.open(src + '?MyShipNo=' + myshipno , title, 'height=400px,width=750px,scrollbars=yes, toolbar=no,location=no, resizable=1');
   parent.count = 0;
   //parent.GetParentModelPopup1("Report : " + title ,"<iframe src='Reports/"+ src + ".aspx' width='100%' height='500px' title='" + title + "' ></iframe>");

}

    </script>

</asp:Content>
