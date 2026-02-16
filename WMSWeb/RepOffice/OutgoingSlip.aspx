<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    Async="true" CodeFile="OutgoingSlip.aspx.cs" Inherits="QI.UI.Admin.RepOffice_OutgoingSlip" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div id="divNonprint">
        <div class="Section">
            Outgoing Slip</div>
        <asp:Button ID="Button1" OnClientClick="javascript:return printme();" ToolTip="Print Outgoing Slip"
            Width="60" Text="Print" CssClass="xTextBox" runat="server" />
        &nbsp;<asp:Button ID="btnClose" OnClientClick="parent.CloseParentModelPopup();" Text="Close"
            CssClass="xTextBox" runat="server" />
        <br />
    </div>
    <p>
    </p>
    <div>
        <table style="font-weight: bold;" cellpadding="0" cellspacing="0" border="0" width="100%">
            <tr>
                <td style="width: 70%; text-align: center;">
                    <h1>
                        <asp:Label ID="LblHeader" runat="server" Text="QNet"></asp:Label>
                    </h1>
                </td>
                <td>
                    <h2>
                        OUTGOING ISSUANCE SLIP</h2>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    ORS No: &nbsp;<span style="font-weight: normal;"><asp:Literal ID="ltlRISNO" runat="server"></asp:Literal></span>
                </td>
            </tr>
        </table>
        <p>
        </p>
        <p>
        </p>
        <table style="font-weight: bold;" cellpadding="0" cellspacing="0" border="1" width="100%">
            <tr style="height: 20px; vertical-align: top; padding-top: 2px;">
                <td rowspan="2" style="width: 15%">
                    &nbsp; REQUISITIONING DEPT: &nbsp;
                    <asp:Literal ID="litDepartment" runat="server"></asp:Literal>
                </td>
                <td style="width: 55%">
                    &nbsp; RECIPIENT NAME: &nbsp;<span style="font-weight: normal;"><asp:Literal ID="ltlRecName"
                        runat="server"></asp:Literal></span>
                </td>
                <td rowspan="2" style="width: 30%">
                    &nbsp; REQUISITION DATE: &nbsp;<span style="font-weight: normal;"><asp:Literal ID="ltlDate"
                        runat="server"></asp:Literal>
                    </span>
                </td>
            </tr>
            <tr style="height: 20px;">
                <td>
                    &nbsp; RECIPIENT IR ID# &nbsp;<span style="font-weight: normal;"><asp:Literal ID="ltlIRID"
                        runat="server"></asp:Literal></span>
                </td>
            </tr>
            <tr style="height: 20px;">
                <td colspan="2">
                    &nbsp; PURPOSE: &nbsp;<span style="font-weight: normal;">Customer Pickup</span>
                </td>
                <td>
                    &nbsp; EXPECTED PICKUP DATE: &nbsp;<span style="font-weight: normal;"><asp:Literal
                        ID="ltlPickDate" runat="server"></asp:Literal></span>
                </td>
            </tr>
            <tr style="height: 20px;">
                <td colspan="3">
                    &nbsp; REMARKS: &nbsp;<span style="font-weight: normal;"><asp:Literal ID="ltlRemarks"
                        runat="server"></asp:Literal></span>
                </td>
            </tr>
        </table>
        <table style="font-weight: bold;" cellpadding="0" cellspacing="0" border="1" width="100%">
            <tr style="height: 20px;">
                <td>
                    &nbsp; NO.
                </td>
                <td>
                    &nbsp; IRID
                </td>
                <td>
                    &nbsp; IR NAME
                </td>
                <td>
                    &nbsp; REDEMPTION NO./<br />
                    ORDER NO.
                </td>
                <td>
                    &nbsp; ITEM NO.
                </td>
                <td>
                    &nbsp; TYPE
                </td>
                <td>
                    &nbsp; COUNTRY
                </td>
                <td>
                    &nbsp; YEAR
                </td>
                <td>
                    &nbsp; WEEK
                </td>
                <td>
                    &nbsp; PDT CODE
                </td>
                <td>
                    &nbsp; DESCRIPTION
                </td>
                <td>
                    &nbsp; SHIPNO
                </td>
                <td>
                    &nbsp; QTY
                </td>
                <td>
                    &nbsp; SerialNum
                </td>
            </tr>
            <asp:Repeater ID="rptList" runat="server">
                <ItemTemplate>
                    <tr style="height: 20px; font-weight: normal;">
                        <td>
                            &nbsp;
                            <%# GetRowCount() %>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("TCO")%>
                        </td>
                        <td>
                            <%# Eval("IRName")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("QNDBOrderNo")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("Itemno")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("EarnType")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("CountryName")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("Year")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("Week")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("ProductID")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("ProductDesc")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("ShipNo")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("Quantity")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("SerialNum")%>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <table style="font-weight: bold; padding-top: 3px;" cellpadding="0" cellspacing="0"
            border="1" width="100%">
            <tr style="height: 40px;">
                <td style="width: 55%">
                    &nbsp; REQUESTED BY:
                </td>
                <td>
                    &nbsp; ISSUED BY:
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp; Name:
                    <asp:Literal ID="ltlUserName" runat="server"></asp:Literal>
                </td>
                <td>
                    &nbsp; Name:
                    <asp:Literal ID="ltlIssuedName" runat="server"></asp:Literal>
                    <br />
                    &nbsp; Date:
                    <asp:Literal ID="ltlIssuedDate" runat="server"></asp:Literal>
                </td>
            </tr>
            <tr style="height: 30px">
                <td rowspan="5">
                    &nbsp; APPROVED BY
                </td>
                <td>
                    &nbsp; STAFF/INCHARGE:
                </td>
            </tr>
            <tr style="height: 20px;">
                <td>
                    &nbsp; Name:
                </td>
            </tr>
            <tr style="height: 30px;">
                <td>
                    &nbsp; RECEIVED BY IR:
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp; NAME:
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp; ID#:
                </td>
            </tr>
        </table>
    </div>

    <script language="javascript" type="text/javascript">
        function printme() {
            document.getElementById("divNonprint").style.display = "none";
            window.print();
            document.getElementById("divNonprint").style.display = "inline";
            return false;
        }
    </script>

</asp:Content>
