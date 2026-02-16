<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" Async="true" CodeFile="GLLCourierTemplate.aspx.cs" Inherits="Reports_GLLCourierTemplate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div id="divNonprint">
        <div class="Section">
            GLL Courier Template</div>
        <asp:Button ID="btnPrint" OnClientClick="javascript:return printme();" ToolTip="Print Outgoing Slip"
            Width="60" Text="Print" CssClass="xTextBox" runat="server" />
        &nbsp;<asp:Button ID="btnClose" OnClientClick="parent.CloseParentModelPopup();" Text="Close"
            CssClass="xTextBox" runat="server" />
        <br />
    </div>
    <p style="text-align:right; font-weight: bold">
       OISID: <span style="font-weight: bold;"><asp:Literal ID="ltlOISID" runat="server"></asp:Literal></span>
    </p>
    <div>
     <table style="font-weight: bold;" cellpadding="0" cellspacing="0" border="1" width="100%">
            <tr>
                <td style="width: 100%; text-align: center; font-weight: bold;">
                    <h2><span style="font-weight: bold;"><asp:Literal ID="ltlCourierCompanyName" runat="server"></asp:Literal></span></h2>
                </td>
            </tr>
            <tr>
                <td style="width: 100%; text-align: center; font-weight: bold;">
                     <h2><span style="font-weight: bold;"><asp:Literal ID="ltlCourierAddress" runat="server"></asp:Literal></span></h2>
                </td>
            </tr>
            <tr>
                <td style="width: 100%; text-align: center; font-weight: bold;">
                    <h2>Tel: <span style="font-weight: bold;"><asp:Literal ID="ltlCourierTelNo" runat="server"></asp:Literal></span></h2>
                </td>
            </tr>
        </table>
        
        <table style="font-weight: bold; padding-top: 3px;" cellpadding="0" cellspacing="0" border="1" width="100%">
            <tr style="height: 40px;">
                <td rowspan="1" colspan="1" style="width: 60%">&nbsp; Purchase Date : <span style="font-weight: normal;">
                    <asp:Literal ID="ltlPurchaseDate" runat="server"></asp:Literal></span>
                </td>
                <td rowspan="1" colspan="1" style="width: 40%">&nbsp; Tracking No : 
                        <span style="font-weight: normal;"><asp:Literal ID="ltlTrackingNo" runat="server"></asp:Literal></span>
                        <br /> &nbsp; Consignee(Receiver) :
                        <span style="font-weight: normal;"><asp:Literal ID="ltlCourier" runat="server"></asp:Literal></span>
                        </td>
               
            </tr>
            <tr style="height: 40px">
                <td rowspan="4" colspan ="1">&nbsp; <h2>&nbsp;GLOBAL LIFESTYLE LANKA (PVT) LTD</h2> 
                                                    <h2>&nbsp;Address : No. 403, Duplication Road, Colombo 03</h2>
                                                    <h2>&nbsp;Tel : 0112595695</h2>&nbsp; </td>
                <td rowspan="1" colspan ="1" valign="top" >&nbsp; Recipient Name : <span style="font-weight: normal;"><asp:Literal ID="ltlRecipientName" runat="server"></asp:Literal></span>
                </td>
           
            </tr>
            <tr style="height: 40px">
                <%--<td rowspan="1" colspan ="1">&nbsp; 2 :</td>--%>
                <td rowspan="1" colspan ="1" valign="top" >&nbsp; Address 1 : <span style="font-weight: normal;">
                    <asp:Literal ID="ltlIRAddress1" runat="server"></asp:Literal></span>
                </td>
            </tr>
            <tr style="height: 40px">
               <%-- <td rowspan="1" colspan ="1">&nbsp; 3 :</td>--%>
                <td rowspan="1" colspan ="1" valign="top" >&nbsp; Address 2 : <span style="font-weight: normal;">
                    <asp:Literal ID="ltlIRAddress2" runat="server"></asp:Literal></span>
                </td>
            </tr>
             <tr style="height: 10px">
                <%--<td rowspan="1" colspan ="1">&nbsp; 4 :</td>--%>
                <td rowspan="1" colspan ="1">&nbsp; City : <span style="font-weight: normal;">
                    <asp:Literal ID="ltlIRCity"
                        runat="server"></asp:Literal></span>
                 </td>
            </tr>
        </table>
        <table style="font-weight: bold;" cellpadding="0" cellspacing="0" border="1" width="100%">
            <tr style="height: 20px;">
                <td>
                    &nbsp; BA ID
                </td>
                <td>
                    &nbsp; Order No
                </td>
                <td>
                    &nbsp; Shipment No.
                </td>
                <td>
                    &nbsp; Product Code
                </td>
                <td>
                    &nbsp; Combo Code
                </td>
                <td>
                    &nbsp; Product Name
                </td>
            </tr>
            <asp:Repeater ID="rptList" runat="server">
                <ItemTemplate>
                    <tr style="height: 20px; font-weight: normal;">
                        <td>
                            &nbsp;
                            <%# Eval("IRID")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("OrderNo")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("ShipNo")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("ProdCode")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("ComboProdCode")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("ProdName")%>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <table style="font-weight: bold; padding-top: 3px;" cellpadding="0" cellspacing="0" border="1" width="100%">
            <tr style="height: 30px;">
                <td rowspan="2" colspan="2" style="width: 50%" valign="top" >&nbsp; Full Name :</td>
                <td rowspan="1" style="width: 15%">&nbsp; Tel No : </td>
                <td rowspan="1" style="width: 35%">&nbsp; <span style="font-weight: normal;">
                    <asp:Literal ID="ltlIRTelNo" runat="server"></asp:Literal></span>
                </td>
            </tr>
            <tr style="height: 30px">
                <%--<td rowspan="1" colspan ="1">&nbsp; 1 :</td>--%>
                <td rowspan="1" colspan ="1">&nbsp; Mobile No :</td>
                <td rowspan="1" colspan ="1">&nbsp; <span style="font-weight: normal;">
                    <asp:Literal ID="ltlIRMobile" runat="server"></asp:Literal></span>
                </td>
            </tr>
            <tr style="height: 80px">
                <td rowspan="1" colspan ="1" style="width: 20%" valign="top" >&nbsp; Time / Date :</td>
                <td rowspan="1" colspan ="1" style="width: 30%" valign="top" >&nbsp; Signature :</td>
                <td rowspan="1" colspan ="2" valign="top" >&nbsp; Company Stamp / NIC No :</td>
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
