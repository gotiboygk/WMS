<%@ Page Language="C#" AutoEventWireup="true" CodeFile="VerifyToken.aspx.cs" Inherits="VerifyToken" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Verify Token Key</title>
    <style type="text/css">
        .style1
        {
            font-family: Arial, Helvetica, sans-serif;
            font-size: smaller;
        }
        .style3
        {
            font-family: Arial, Helvetica, sans-serif;
            font-size: x-small;
        }
        .style4
        {
            font-family: Arial, Helvetica, sans-serif;
            font-weight: bold;
            font-size: small;
        }
    </style>

    <script language="javascript" type="text/javascript">
        function EraseScreenInput() {
            var txtPassword = document.getElementById("<%= txtPassword.ClientID %>");
            var lblError = document.getElementById("<%= lblError.ClientID %>");

            txtPassword.innerText = "";
            lblError.innerText = "";
        }
    </script>

</head>
<body topmargin="0" leftmargin="0">
    <form id="Form1" method="post" runat="server">
    <table width="100%" border="0">
        <tr>
            <td valign="top" colspan="3" background="images/Login/design_02.gif">
                <img src="images/Login/design_01.gif" width="797" height="88" align="top" border="0" />
            </td>
        </tr>
        <tr>
            <td width="18%">
                <img src="images/Login/design_03.gif" width="192px" height="507" />
            </td>
            <td height="150" width="300px" valign="Top" align="left">
                <table border="0" cellspacing="2" cellpadding="0">
                    <tr>
                        <td style="height: 58px" height="58" colspan="2" align="center">
                            <div class="headline" align="center" style="font-family: Arial; font-weight: bold;
                                font-style: normal; font-size: large;">
                                Verify Token Key</div>
                        </td>
                    </tr>
                    <tr>
                        <td width="200" align="right" class="style3">
                            <div class="normal" align="right" style="font-family: Arial">
                                Security Code :</div>
                        </td>
                        <td width="55%" align="left" class="style4">
                            &nbsp;
                            <asp:TextBox ID="txtPassword" runat="server" DESIGNTIMEDRAGDROP="135" MaxLength="6"
                                TextMode="Password"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px" height="17" width="221" align="right">
                        </td>
                        <td height="17" width="55%" align="left">
                        </td>
                    </tr>
                    <tr>
                        <td width="100" align="right" class="style1">
                            <div align="right">
                            </div>
                        </td>
                        <td width="55%" align="left" class="style2">
                            &nbsp;
                            <asp:Button ID="btnsubmit" runat="server" Font-Bold="True" Font-Size="XX-Small" Font-Names="Verdana"
                                ForeColor="White" Width="65px" BackColor="#FF8000" Text="Submit" OnClick="btnsubmit_Click">
                            </asp:Button>&nbsp;&nbsp;
                            <asp:Button ID="btnclear" runat="server" Font-Bold="True" Font-Size="XX-Small" Font-Names="Verdana"
                                ForeColor="White" Width="65px" BackColor="#FF8000" Text="Clear" OnClientClick="EraseScreenInput(); return false;" />
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" align="left">
                            <asp:Label ID="lblError" runat="server" Font-Bold="True" Font-Size="XX-Small" Font-Names="Verdana"
                                ForeColor="Red" Width="484px" />
                        </td>
                    </tr>
                </table>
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
    </form>
</body>
</html>
