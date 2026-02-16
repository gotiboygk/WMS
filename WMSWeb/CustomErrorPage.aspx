<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CustomErrorPage.aspx.cs"
    Inherits="CustomErrorPage" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Welcome to QEX Warehouse</title>
</head>
<body topmargin="0" leftmargin="0">
    <table width="100%" border="0">
        <tr>
            <td colspan="3" valign="top" background="images/Login/design_02.gif">
                <img src="images/Login/design_01.gif" width="797" height="88" align="top" border="0" />
            </td>
        </tr>
        <tr>
            <td width="194">
                <img src="images/Login/design_03.gif" width="192" height="507" />
            </td>
            <td width="1" valign="top">
                &nbsp;
            </td>
            <td valign="top">
                <font face="Verdana" color="red" size="2" style="font-family: Verdana">
                    <p>
                    </p>
                    We are sorry, but our server is temporarily unable to process your request. Please
                    retry later.
                    <br />
                    Sorry for the inconvenience. </font>
                <%--                <font face="Verdana" size="2">To our colleagues,<br>
                    <br>
                    Our system will undergo regular maintenance from&nbsp;
                    <asp:Label ID="lblStartDate" runat="server" Width="130px" ForeColor="Red"></asp:Label>&nbsp;to
                    <asp:Label ID="lblEndDate" runat="server" Width="130px" ForeColor="Red"></asp:Label>(Hong
                    Kong Time). During this time, our online store and other sites may not be accessible.
                    We will endeavour to keep downtime to a minimum. We apologize for any inconvenience
                    this may cause.</font>--%>
            </td>
        </tr>
        <tr>
            <td colspan="3" background="images/Login/design_18.gif">
                <div align="right">
                    <img src="images/Login/design_16.gif" width="708" height="44" align="left" /><img
                        src="images/Login/design_17.gif" width="89" height="44" /><img src="images/Login/design_18.gif"
                            width="3" height="44" /></div>
            </td>
        </tr>
    </table>
</body>
</html>
