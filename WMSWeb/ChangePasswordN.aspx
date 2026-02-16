<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ChangePasswordN.aspx.cs" Inherits="ChangePasswordN" Async="true" %>

<%@ register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="ajaxToolkit" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="Includes/Styles/StyleSheet.css" rel="stylesheet" type="text/css" />
    <title>Welcome to Warehouse Management System</title>
    <style type="text/css">
        body 
        {
            font-family: Arial, Helvetica, sans-serif;
            font-size: smaller;
        }
        .style1
        {
            font-family: tahoma, Helvetica, sans-serif;
            font-size: smaller;
        }
        .style4
        {
            font-family: Arial, Helvetica, sans-serif;
            font-weight: bold;
            font-size: small;
        }
    </style>
    
    <script type="text/javascript">
        function disableButtonOnClick(oButton) {
            oButton.disabled = true;
        }
    </script>
</head>
<body topmargin="0" leftmargin="0">
    <form id="form1" runat="server">
    <table width="100%" border="0">
        <tr>
            <td colspan="3" valign="top" background="images/Login/design_02.gif">
                <asp:Image runat="server" ID="ImageLogo" ImageUrl="images/Login/design_01.gif" Width="797"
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
            <td width="1020" valign="top">

                <ajaxToolkit:ToolkitScriptManager runat="server" ID="ScriptMgr1" EnablePartialRendering="true"
                    EnableScriptGlobalization="true" EnableScriptLocalization="true" AllowCustomErrorsRedirect="False"
                    AsyncPostBackErrorMessage="Unspecified error." ScriptMode="Release" />
                <table width="100%" border="0">
                    <tr>
                        <td colspan="3" background="images/Login/design_10.gif" class="style4">
                            Please change your default password to new password.
                        </td>
                    </tr>
                    <tr>
                        <td width="20%">
                            <b>Name :</b></td>
                        <td width="80%">
                            <asp:Label ID="lblName" runat="server"></asp:Label>
                        </td>
                        <td class="style1">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            <b>Department :</b></td>
                        <td>
                            <asp:Label ID="lblDept" runat="server"></asp:Label>
                        </td>
                        <td class="style1">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td>
                            <b>Country Area :</b></td>
                        <td>
                            <asp:Label ID="lblCountry" runat="server"></asp:Label>
                        </td>
                        <td class="style1">
                            &nbsp;</td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:GridView ID="gvAccDetail" runat="server" AutoGenerateColumns="False"
                            BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view"
                            Width="80%" HeaderStyle-CssClass="header" AlternatingRowStyle-CssClass="alternate">
                                <Columns>
                                    <asp:BoundField DataField="AppType" HeaderText="Application Type" />
                                    <asp:BoundField DataField="APPSID" HeaderText="Login ID" />
                                </Columns>
                            </asp:GridView>
                        </td>
                        <td class="style1">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            New password:                             <br />
                            <asp:TextBox Width="150" ID="txtNewPassword" TextMode="Password" MaxLength="30" CssClass="xTextBox"
                                runat="server" />
                            <asp:RequiredFieldValidator ID="rfvNewPassword" EnableClientScript="true" SetFocusOnError="true"
                                ControlToValidate="txtNewPassword" Display="None" ErrorMessage=" Please enter new password"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvNewPassword" TargetControlID="rfvNewPassword"
                                HighlightCssClass="xError" />
                        </td>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            Confirm password:
                        </td>
                        <td class="style1">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        &nbsp;
            </td>
            <td colspan="2">
                <asp:TextBox Width="150" ID="txtConfirmPassword" TextMode="Password" MaxLength="30"
                    CssClass="xTextBox" runat="server" />
                <asp:RequiredFieldValidator ID="rfvConfirmPassword" EnableClientScript="true" SetFocusOnError="true"
                    ControlToValidate="txtConfirmPassword" Display="None" ErrorMessage=" Please enter confirm password"
                    runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvConfirmPassword" TargetControlID="rfvConfirmPassword"
                    HighlightCssClass="xError" />
                <asp:CompareValidator ID="CompareValidator1" runat="server" EnableClientScript="true"
                    SetFocusOnError="true" Display="None" ControlToCompare="txtNewPassword" ControlToValidate="txtConfirmPassword"
                    ErrorMessage="New password and confirm password are not matched"></asp:CompareValidator>
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1"
                    TargetControlID="CompareValidator1" HighlightCssClass="xError" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:Button ID="btnLogin" CausesValidation="true" Text="Save" CssClass="xTextBox"
                    runat="server" onclick="btnLogin_Click" OnClientClick="disableButtonOnClick(this);" UseSubmitBehavior="false" />
            </td>
            <td>
                &nbsp;
            </td>
        </tr>
    </table>
    </td> </tr>
    <tr>
        <td colspan="3" background="images/Login/design_18.gif">
            <div align="right">
                <img src="images/Login/design_16.gif" width="708" height="44" align="left" /><asp:Image
                    runat="server" ID="ImageLogo1" ImageUrl="images/Login/design_17.gif" Width="89"
                    Height="44" /><img src="images/Login/design_18.gif" width="3" height="44" /></div>
        </td>
    </tr>
    </table>
    </form>
</body>
</html>
