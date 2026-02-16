<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="frmLogin" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Welcome to Warehouse Management System</title>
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
        function checkdefault() {
            try {
                parent.refreshme();
            }
            catch (e) {
            }
        }

        function checkloading() {
            try {
                if (parent.length > 0) {
                    parent.refreshme();
                }
            }
            catch (e) { }
        }
        setTimeout("checkloading();", 100);
             
    </script>

</head>
<body topmargin="0" leftmargin="0">
    <table width="100%" border="0">
        <tr>
            <td colspan="3" valign="top" background="images/Login/design_02.gif">
                <asp:Image runat="server" ID="imgLogo" ImageUrl="images/Login/design_01.gif" Width="797"
                    Height="88" align="top" border="0" />
            </td>
        </tr>
        <tr>
            <td width="194">
                <img src="images/Login/design_03.gif" width="192" height="507" />
            </td>
            <td width="1" valign="top">
                &nbsp;
            </td>
            <td width="1025" valign="top">
                <form id="form1" runat="server">
                <table width="100%" border="0">
                    <tr>
                        <td colspan="2">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <span class="style4">Welcome To Warehouse Management System</span>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" background="images/Login/design_10.gif">
                            <img src="images/Login/design_09.gif" width="64" height="24" align="top" />
                        </td>
                    </tr>
                    <tr>
                        <td width="34">
                            &nbsp;
                        </td>
                        <td width="958">
                            <span class="style1">User ID:</span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:TextBox Width="150" AutoCompleteType="None" autocomplete="off" ID="txtuserName"
                                MaxLength="30" CssClass="xTextBox" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <span class="style1">Password:</span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:TextBox Width="150" AutoCompleteType="None" autocomplete="off" ID="txtPassword"
                                TextMode="Password" MaxLength="30" CssClass="xTextBox" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Button ID="btnLogin" ValidationGroup="vg1" CausesValidation="true" Text="Login"
                                CssClass="xTextBox" runat="server" OnClick="btnLogin_Click" />
                        </td>
                    </tr>
                </table>
                </form>
            </td>
        </tr>
        <tr>
            <td colspan="3" background="images/Login/design_18.gif">
                <div align="right">
                    <img src="images/Login/design_16.gif" width="708" height="44" align="left" /><asp:Image
                        runat="server" ID="imgLogo1" ImageUrl="images/Login/design_17.gif" Width="89"
                        Height="44" /><img src="images/Login/design_18.gif" width="3" height="44" /></div>
            </td>
        </tr>
    </table>
</body>
</html>
