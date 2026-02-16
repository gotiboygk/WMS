
<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" Async="true" CodeFile="GLLOIS.aspx.cs" Inherits="Reports_GLLOIS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div id="divNonprint">
        <div class="Section">
            GLL Outgoing Slip</div>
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
    <table style="font-weight: bold;" cellpadding="0" cellspacing="0" border="0" width="100%">
          <%--  <tr>
                <td style="width: 100%; text-align: center;">
                    <h1>OUTGOING ISSUANCE SLIP</h1>
                </td>
            </tr>
             <tr>
                <td style="width: 100%; text-align: center">
   
                    <h1>Global Lifestyle Lanka (pvt) Ltd.</h1>
                </td>
            </tr>
             <tr>
                <td style="width: 100%; text-align: center;">
   
                    <h1>No. 403, Duplication Road, Colombo 03</h1>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
              
            </tr>--%>
              <tr>
                <td style="width: 100%; text-align: center;">
                    <h1>OUTGOING ISSUANCE SLIP</h1>
                    <h1>Global Lifestyle Lanka (pvt) Ltd.</h1>
                    <h1>No. 403, Duplication Road, Colombo 03</h1>
                </td>

            </tr>
            
        </table>
        <table style="font-weight: bold;" cellpadding="0" cellspacing="0" border="1" width="100%">
           
            
            <tr>
                <td style="width: 100%; text-align: center;">
   
                    <h2>
                        Requesting Department</br>
                        Global Lifestyle Warehouse</h2>
                </td>
            </tr>
          
        </table>
        <table style="font-weight: bold;" cellpadding="0" cellspacing="0" border="1" width="100%">
            <tr style="height: 20px;">
                <td>
                    &nbsp; Tracking No
                </td>
                <td>
                    &nbsp; BA ID
                </td>
                <td>
                    &nbsp; BA Name
                </td>
                <td>
                    &nbsp; Order No
                </td>
                <td>
                    &nbsp; Ship No
                </td>
                <td>
                    &nbsp; Product Name
                </td>
                <td>
                    &nbsp; QTY
                </td>
            </tr>
            <asp:Repeater ID="rptList" runat="server">
                <ItemTemplate>
                    <tr style="height: 20px; font-weight: normal;">
                        <td>
                            &nbsp;
                            <%# Eval("TrackingNo")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("IRID")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("IRName")%>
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
                            <%# Eval("ProdName")%>
                        </td>
                        <td>
                            &nbsp;
                            <%# Eval("QTY")%>
                        </td>
                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </table>
        <table style="font-weight: bold; padding-top: 3px;" cellpadding="0" cellspacing="0" border="1" width="100%">
            <tr style="height: 80px;">
                <%--<td style="width: 40%">&nbsp; Signature :</td>--%>
                <td rowspan="1" style="width: 40%">&nbsp; Signature :</td>
                <td rowspan="3" style="width: 25%" valign="top" >&nbsp; Logistic Officer : </td>
                <td rowspan="3" style="width: 35%" valign="top" >&nbsp; Special Remarks :</td>
            </tr>
            <tr style="height: 50px">
                <td rowspan="1" colspan ="1">&nbsp; Recipient Name :</td>
<%--                <td></td>
                <td></td>--%>
            </tr>
            <tr style="height: 30px">
                <td rowspan="1" colspan ="1">&nbsp; Date :</td>
<%--                <td></td>
                <td></td>--%>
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
