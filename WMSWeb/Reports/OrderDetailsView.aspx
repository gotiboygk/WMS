<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Template.master"
    CodeFile="OrderDetailsView.aspx.cs" Inherits="QI.UI.Admin.Reports_OrderDetailsView" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Order Details</div>
    <table align="center">
        <tr>
            <td height="20px" align="center" width="100%">
                <p align="center">
                    <font face="Verdana" size="5"><strong>ORDER DETAILS</strong></font></p>
            </td>
        </tr>
        <tr>
            <td align="center">
                <p align="center">
                    <asp:GridView ID="gvOrder" runat="server" AutoGenerateColumns="False" Font-Names="Verdana"
                        Font-Size="X-Small" Width="100%">
                        <Columns>
                            <asp:BoundField DataField="OrderNo" HeaderText="Order No." />
                            <%--<asp:BoundField DataField="ItemNo" HeaderText="Item No" />--%>
                            <asp:BoundField DataField="OrderDate" DataFormatString="{0:dd-MMM-yyyy}" HeaderText="Order Date" />
                            <asp:BoundField DataField="TCO" HeaderText="IRID" ReadOnly="True" />
                            <asp:BoundField DataField="TCExt" HeaderText="TCExt" ReadOnly="True" />
                            <asp:BoundField DataField="ProdCode" HeaderText="ProdCode" ReadOnly="True" />
                            <%--<asp:BoundField DataField="ProdName" HeaderText="ProdName" ReadOnly="True" />--%>
                            <asp:BoundField DataField="FullPrice" HeaderText="Full Price" ReadOnly="True" />
                            <asp:BoundField DataField="PartialPrice" HeaderText="Partial Price" ReadOnly="True" />
                            <%--<asp:BoundField DataField="ShipFee" HeaderText="Ship Fee" />--%>
                        </Columns>
                        <FooterStyle BackColor="#FFCC99" />
                        <HeaderStyle BackColor="#006699" Font-Names="Verdana" Font-Size="X-Small" ForeColor="White"
                            HorizontalAlign="Center" />
                        <AlternatingRowStyle BackColor="#EEEEEE" />
                    </asp:GridView>
                    <br />
                    <asp:GridView ID="gvPaymentDetails" runat="server" AutoGenerateColumns="False" Font-Names="Verdana"
                        Font-Size="X-Small" Width="100%">
                        <Columns>
                            <asp:BoundField DataField="OrderNo" HeaderText="Order No." />
                            <asp:BoundField DataField="ReceiptNo" ReadOnly="True" HeaderText="Receipt No." />
                            <asp:BoundField DataField="ReceiptDate" HeaderText="Receipt Date" />
                            <asp:BoundField DataField="TCExt" ReadOnly="True" HeaderText="TCExt" />
                            <asp:BoundField DataField="ProdCode" HeaderText="ProdCode" />
                            <asp:BoundField DataField="PaymentMode" ReadOnly="True" HeaderText="Payment Mode" />
                            <asp:BoundField DataField="PaidStatus" SortExpression="PaidStatus" HeaderText="Payment Status" />
                            <asp:BoundField DataField="PayAccount" ReadOnly="True" HeaderText="Payment Account" />
                            <asp:BoundField DataField="PayAmount" ReadOnly="True" HeaderText="Payment Amount" />
                            <asp:BoundField DataField="Notes" ReadOnly="True" HeaderText="Payment Note" />
                            <asp:BoundField DataField="PayBank_Type" ReadOnly="True" HeaderText="Pay Bank Type" />
                        </Columns>
                        <FooterStyle BackColor="#FFCC99" />
                        <HeaderStyle BackColor="#006699" Font-Names="Verdana" Font-Size="X-Small" ForeColor="White"
                            HorizontalAlign="Center" />
                        <AlternatingRowStyle BackColor="#EEEEEE" />
                    </asp:GridView>
                </p>
            </td>
        </tr>
    </table>
</asp:Content>
