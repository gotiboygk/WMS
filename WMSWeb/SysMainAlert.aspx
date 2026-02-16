<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SysMainAlert.aspx.cs" Inherits="frmSysMainAlert" %><html xmlns="http://www.w3.org/1999/xhtml">
<head>
<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
<title>Welcome to Warehouse Management System</title>

</head>

<body topmargin="0" leftmargin="0">
    <form id="form1" runat="server">
<table width="100%" border="0" >
  <tr>
    <td colspan="3" valign="top" background="images/Login/design_02.gif"><asp:Image runat="server" ID="ImageLogo" ImageUrl="images/Login/design_01.gif" width="797" height="88" align="top" border="0" /></td>
  </tr>
  <tr>
    <td width="194"><img src="images/Login/design_03.gif" width="192" height="507" /></td>
    <td width="1" valign="top">&nbsp;</td>
    <td valign="top">
		<FONT face="Verdana" size="2">To our colleagues,<br>
			<br>
			Our system will undergo regular maintenance on
        <asp:Label ID="lblweekday" runat="server" Text="" ForeColor="Red"></asp:Label>
&nbsp;from&nbsp;
			<asp:label id="lblStartTime" runat="server" ForeColor="Red"></asp:label>&nbsp;to
			<asp:label id="lblEndTime" runat="server" ForeColor="Red"></asp:label>&nbsp;(Hong Kong 
			Time). During this time, our online store and other sites may not be 
			accessible. We will endeavour to keep downtime to a minimum. We apologize for 
			any inconvenience this may cause.</FONT>
	</td>
  </tr>
  <tr>
    <td colspan="3" background="images/Login/design_18.gif"><div align="right"><img src="images/Login/design_16.gif" width="708" height="44" align="left" /><asp:Image runat="server" ID="ImageLogo1" ImageUrl="images/Login/design_17.gif" width="89" height="44" /><img src="images/Login/design_18.gif" width="3" height="44" /></div></td>
  </tr>
</table>
    </form>
</body>
</html>
