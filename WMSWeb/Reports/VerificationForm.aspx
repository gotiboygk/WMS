<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="VerificationForm.aspx.cs" Inherits="QI.UI.Admin.Reports_VerificationForm" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="uc1" TagName="SearchControlVerify" Src="../Usercontrols/SearchControlVerify.ascx" %>
<%@ Register Assembly="Flan.Controls" Namespace="Flan.Controls" TagPrefix="cc1" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler)
        function endRequestHandler() {
            var btnAccpet = document.getElementById('<%= AcceptBtn.ClientID %>');
            var btnBan = document.getElementById('<%= BanBtn.ClientID %>');
            btnAccpet.disabled = false;
            btnBan.disabled = false;
        }
        function disableButtonOnClick(oButton, sButtonText, sCssClass) {
            var btnAccpet = document.getElementById('<%= AcceptBtn.ClientID %>');
            var btnBan = document.getElementById('<%= BanBtn.ClientID %>');
            btnAccpet.disabled = true;
            btnBan.disabled = true;
        }
    </script>

    <div class="Section1">
        Verification Form</div>
    <p>
    </p>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table id="Table1" cellspacing="1" cellpadding="1" width="750" align="center" border="0">
                <tr>
                    <td class="style1">
                        <tr>
                            <td style="height: 25px" valign="top">
                                <uc1:SearchControlVerify ID="SearchControl1" runat="server" OnSearchButtonClick="SearchBtn_Click"
                                    OnResetButtonClick="ResetBtn_Click"></uc1:SearchControlVerify>
                            </td>
                        </tr>
                        <asp:Panel ID="plGvResult" runat="server">
                            <tr>
                                <td>
                                    <asp:Table ID="DataGridTable" runat="server" BorderStyle="None" Width="480px" CellPadding="2"
                                        CellSpacing="2" BorderWidth="1px" GridLines="Horizontal">
                                        <asp:TableRow>
                                            <asp:TableCell Width="100px" HorizontalAlign="left">
                                                <asp:Button runat="server" Width="90px" ID="AcceptBtn" OnClick="VerificationBtn_Click"
                                                    Height="20px" Font-Size="XX-Small" Font-Names="Verdana" Text="APPROVE"></asp:Button>
                                            </asp:TableCell>
                                            <asp:TableCell Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="left">
                                                <asp:Button runat="server" Width="90px" ID="BanBtn" OnClick="VerificationBtn_Click"
                                                    Height="20px" Font-Size="XX-Small" Font-Names="Verdana" Text="DISAPPROVE"></asp:Button>
                                                Remark :
                                                <asp:DropDownList runat="server" Width="200px" Font-Size="XX-Small" Font-Names="Verdana"
                                                    ID="RemarkDDL">
                                                </asp:DropDownList>
                                            </asp:TableCell>
                                        </asp:TableRow>
                                    </asp:Table>
                                    <br />
                                    <asp:Button ID="btnExport" OnClick="btnExport_Click" runat="server" Width="80px"
                                        Text="Export" Visible="False" Style="text-align: center"></asp:Button>
                                </td>
                            </tr>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
            <table id="Table2" cellspacing="1" cellpadding="1" width="100%" align="center" border="0">
                <tr>
                    <td>
                        <table id="Table3" cellspacing="1" cellpadding="1" width="800" border="0" align="center">
                            <tr align="center">
                                <td>
                                    <asp:CheckBox ID="SelectAll" runat="server" Text="Select All" Font-Names="Verdana"
                                        Font-Size="X-Small" ForeColor="Red" Font-Bold="True"></asp:CheckBox>
                                </td>
                                <td align="right">
                                    <asp:Table ID="PageTable" runat="server" GridLines="None">
                                        <asp:TableRow Height="22px">
                                            <asp:TableCell>
                                                <asp:Label runat="server" Width="150px" ID="TotalLabel" Font-Size="XX-Small" Font-Names="Verdana"></asp:Label>
                                            </asp:TableCell>
                                            <asp:TableCell>
                                                <asp:Button runat="server" OnClick="PrevBtn_Click" Width="20px" ID="PrevBtn" Height="20px"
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
                                                <asp:Button runat="server" Width="35px" ID="GoBtn" OnClick="GoButton_Click" Height="20px"
                                                    Font-Size="XX-Small" Font-Names="Verdana" Text="GO"></asp:Button>
                                            </asp:TableCell>
                                            <asp:TableCell>
                                                <asp:Button runat="server" Width="20px" ID="NextBtn" OnClick="NextBtn_Click" Height="20px"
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
            <br />
            <table align="center">
                <tr align="center">
                    <td align="center">
                        <br />
                        <asp:GridView ID="gvResult" runat="server" AutoGenerateColumns="False" Style="font-size: xx-small;
                            font-family: Verdana" AllowPaging="True" PageSize="20" AllowSorting="True" Width="1200px"
                            OnPageIndexChanging="gvResult_PageIndexChanging" OnRowCommand="gvResult_RowCommand"
                            OnSorting="gvResult_Sorting">
                            <RowStyle Font-Size="X-Small" HorizontalAlign="Center" />
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="20px"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Center" Width="20px"></ItemStyle>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="Select" runat="server"></asp:CheckBox>
                                    </ItemTemplate>
                                    <FooterStyle Wrap="False"></FooterStyle>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Verification" />
                                <asp:BoundField DataField="VStatusID" Visible="False" />
                                <asp:BoundField DataField="VRemark" HeaderText="Remark" />
                                <asp:HyperLinkField DataNavigateUrlFields="ShipNo" DataNavigateUrlFormatString="/ShipmentDetail.aspx?ShipNo={0}"
                                    DataTextField="ShipNo" HeaderText="Ship #" SortExpression="ShipNo" Target="_blank"
                                    Visible="False" />
                                <asp:TemplateField HeaderText="Ship #" SortExpression="Shipno">
                                    <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                                    <ItemTemplate>
                                        <a href="javascript:GetReport('ShipmentDetail.aspx','ShipmentDetail', '<%# Eval("ShipNo") %>', '');">
                                            <asp:Label ID="lnkShip" runat="server" Text='<%# Eval("ShipNo") %>'></asp:Label></a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:HyperLinkField DataNavigateUrlFields="Email" DataNavigateUrlFormatString="mailto:{0}"
                                    HeaderText="TCO" SortExpression="TCO" Text="TCO" />
                                <asp:BoundField DataField="TCExt" HeaderText="TCExt" SortExpression="TCExt" />
                                <asp:TemplateField HeaderText="Order No" SortExpression="OrderNum">
                                    <HeaderStyle Wrap="False" HorizontalAlign="Center"></HeaderStyle>
                                    <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                                    <ItemTemplate>
                                        <a href="javascript:GetReport('OrderDetailsView.aspx','OrderDetailsView', '<%# Eval("OrderNum") %>', '<%# Eval("ItemNo") %>');">
                                            <asp:Label ID="lnkOrderNo" runat="server" Text='<%# Eval("OrderNum")%>'></asp:Label></a>
                                    </ItemTemplate>
                                    <FooterStyle Wrap="False"></FooterStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Item No" SortExpression="ItemNo">
                                    <HeaderStyle Wrap="False" HorizontalAlign="Center"></HeaderStyle>
                                    <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                                    <ItemTemplate>
                                        <asp:Label ID="lnkItemNo" runat="server" Text='<%# Eval("ItemNo") %>'>
                                        </asp:Label>
                                    </ItemTemplate>
                                    <FooterStyle Wrap="False"></FooterStyle>
                                </asp:TemplateField>
                                <asp:BoundField DataField="PaymentMode" HeaderText="PaymentMode" SortExpression="PaymentMode" />
                                <asp:BoundField DataField="ShipType" HeaderText="Type" SortExpression="ShipType" />
                                <asp:BoundField DataField="DateEarned" HeaderText="Issued Date" />
                                <asp:BoundField DataField="SCSDate" HeaderText="Scheduled Ship Date" />
                                <asp:BoundField DataField="Year" HeaderText="Year" SortExpression="Year" />
                                <asp:BoundField DataField="Week" HeaderText="Week" SortExpression="Week" />
                                <asp:HyperLinkField DataNavigateUrlFields="StatusIdentifier" DataNavigateUrlFormatString="../ShipmentHistory.aspx?ShipNo={0}"
                                    DataTextField="SStatusDesc" HeaderText="Ship Status" SortExpression="SStatusDesc"
                                    Target="_blank" Visible="False" />
                                <asp:TemplateField HeaderText="Ship Status" SortExpression="SStatusDesc">
                                    <HeaderStyle Width="70px"></HeaderStyle>
                                    <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                                    <ItemTemplate>
                                        <a href="javascript:GetReport('ShipmentHistoryView.aspx','ShipmentHistoryView', '<%# Eval("ShipNo") %>','');">
                                            <%# Eval("SStatusDesc")%></a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="SRemark" HeaderText="Remark" />
                                <asp:BoundField DataField="ProdCode" HeaderText="ProdCode" />
                                <asp:BoundField DataField="CountryName" HeaderText="Country" />
                                <asp:TemplateField HeaderText="Editable" Visible="False">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEditable" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Editable") %>'>
                                        </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <HeaderStyle ForeColor="Black" Height="20px" HorizontalAlign="Center" />
                            <AlternatingRowStyle BackColor="LightGray" />
                        </asp:GridView>
                        <br />
                    </td>
                </tr>
            </table>
            <table align="center">
                <tr align="center">
                    <td>
                        <asp:Label ID="lblError" runat="server" Style="font-size: small; font-family: Verdana;
                            color: #BB0000; font-weight: 700" Text="No Record Found!"></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExport" />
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

        function GetReport(src, title, para1, para2) {
            if (title == "OrderDetailsView")
                window.open(src + "?OrderNum=" + para1 + "&ItemNo=" + para2, title, 'height=400px,width=750px,scrollbars=yes, toolbar=no,location=no, resizable=1');
            else
                window.open(src + "?MyShipNo=" + para1, title, 'height=400px,width=750px,scrollbars=yes, toolbar=no,location=no, resizable=1');

            parent.count = 0;
            //parent.GetParentModelPopup1("Report : " + title ,"<iframe src='Reports/"+ src + ".aspx' width='100%' height='500px' title='" + title + "' ></iframe>");
        }

    </script>

</asp:Content>
