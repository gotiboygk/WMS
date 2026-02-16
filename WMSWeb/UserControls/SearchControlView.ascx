<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SearchControlView.ascx.cs" Inherits="UserControls_SearchControlView" %>
<%@ Register TagPrefix="uc1" TagName="WeekCalendar" Src="WeekCalendar.ascx" %>
<meta name="vs_showGrid" content="True">
<meta content="False" name="vs_snapToGrid">
<SCRIPT language="javaScript">
<!--
function ResetBtnClicked(controlName)
{
var c;
c = document.getElementById(controlName + "CountryDDL");
c.selectedIndex = 0;
c = document.getElementById(controlName + "ProductDDL");
c.selectedIndex = 0;
c = document.getElementById(controlName + "ShipTypeDDL");
c.selectedIndex = 0;
c = document.getElementById(controlName + "MainStatusDDL");
c.selectedIndex = 0;
c = document.getElementById(controlName + "StatusDDL");
c.selectedIndex = 0;
c = document.getElementById(controlName + "WeekCalendar1_YearDDL")
c.selectedIndex = 0;
c = document.getElementById(controlName + "WeekCalendar1_WeekDDL")
c.selectedIndex = 0;
c = document.getElementById(controlName + "WeekCalendar2_YearDDL")
c.selectedIndex = 0;
c = document.getElementById(controlName + "WeekCalendar2_WeekDDL")
c.selectedIndex = 0;
c = document.getElementById(controlName + "WeekCalendar3_YearDDL")
c.selectedIndex = 0;
c = document.getElementById(controlName + "WeekCalendar3_WeekDDL")
c.selectedIndex = 0;
c = document.getElementById(controlName + "SearchAWBNoTB")
c.value = "";
c = document.getElementById(controlName + "SearchExtTB")
c.value = "";
c = document.getElementById(controlName + "SearchShipNoTB")
c.value = "";
c = document.getElementById(controlName + "SearchTCOTB")
c.value = "";
c = document.getElementById(controlName + "cboPaymentMode");
c.selectedIndex = 0;
}
//-->
</SCRIPT>
<TABLE id="Table1" cellSpacing="1" cellPadding="1" width="750" border="0">
	<TR>
		<TD width="10%" >
			<asp:Label id="Label10" Font-Names="Verdana" Font-Size="XX-Small" runat="server" Font-Bold="True">Product :</asp:Label></TD>
		<TD  colSpan="3">
			<asp:dropdownlist id="ProductDDL" Font-Names="Verdana" Font-Size="XX-Small" runat="server"></asp:dropdownlist></TD>
	</TR>
	<TR>
		<TD  width="10%">
			<asp:Label id="Label11" Font-Names="Verdana" Font-Size="XX-Small" runat="server" Font-Bold="True">Ship Type :</asp:Label></TD>
		<TD  width="40%">
			<asp:dropdownlist id="ShipTypeDDL" Font-Names="Verdana" Font-Size="XX-Small" runat="server"></asp:dropdownlist></TD>
		<TD  width="10%">
			<asp:Label id="Label13" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Status :</asp:Label></TD>
		<TD  width="40%">
			<asp:dropdownlist id="StatusDDL" runat="server" Font-Size="XX-Small" Font-Names="Verdana"></asp:dropdownlist></TD>
	</TR>
	<TR>
		<TD width="10%" >
			<asp:Label id="Label12" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Country :</asp:Label></TD>
		<TD  width="40%">
			<asp:dropdownlist id="CountryDDL" runat="server" Font-Size="XX-Small" Font-Names="Verdana"></asp:dropdownlist></TD>
		<TD width="10%" >
			<asp:label id="Label3" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Ship No :</asp:label></TD>
		<TD  width="40%">
			<asp:textbox id="SearchShipNoTB" runat="server" Font-Size="XX-Small" Font-Names="Verdana" MaxLength="7"
				width="100px"></asp:textbox></TD>
	</TR>
	<TR>
		<TD width="10%" >
			<asp:radiobutton id="WeekRB" Font-Bold="True" Font-Size="XX-Small" Font-Names="Verdana" Runat="server"
				Text="Week :" GroupName="SearchOptions"></asp:radiobutton></TD>
		<TD  width="40%">
			<uc1:WeekCalendar id="WeekCalendar3" runat="server"></uc1:WeekCalendar></TD>
		<TD width="10%" >
			<asp:label id="Label6" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">AWB :</asp:label></TD>
		<TD  width="40%">
			<asp:textbox id="SearchAWBNoTB" runat="server" Font-Size="XX-Small" Font-Names="Verdana" Width="100px"></asp:textbox></TD>
	</TR>
	<TR>
		<TD width="10%"  rowspan="2">
			<asp:radiobutton id="RangeRB" Font-Bold="True" Font-Size="XX-Small" Font-Names="Verdana" Runat="server"
				Text="Range :" GroupName="SearchOptions"></asp:radiobutton></TD>
		<TD  rowspan="2" width="40%">
			<asp:label id="Label1" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
				Width="30px">From</asp:label>
			<uc1:WeekCalendar id="WeekCalendar1" runat="server"></uc1:WeekCalendar><BR>
			<asp:label id="Label2" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
				Width="30px">To</asp:label>
			<uc1:WeekCalendar id="WeekCalendar2" runat="server"></uc1:WeekCalendar>
		</TD>
		<TD width="10%" >
			<asp:label id="Label9" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
				Width="46px">Online / Offline :</asp:label></TD>
		<TD  width="40%">
			<asp:DropDownList id="cboOnline" runat="server" Font-Size="XX-Small" Font-Names="Verdana"></asp:DropDownList></TD>
	</TR>
	<TR>
		<TD width="10%" >
			<asp:label id="Label8" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Payment Mode :</asp:label></TD>
		<TD  width="40%">
			<asp:DropDownList id="cboPaymentMode" runat="server" Font-Size="XX-Small" Font-Names="Verdana"></asp:DropDownList></TD>
	</TR>
	<TR>
		<TD width="10%" >
			<asp:label id="Label4" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">IR ID :</asp:label></TD>
		<TD  width="40%">
			<asp:textbox id="SearchTCOTB" runat="server" Font-Size="XX-Small" Font-Names="Verdana" MaxLength="8"
				Width="100px"></asp:textbox></TD>
		<TD width="10%" >
			<asp:label id="Label14" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Order No :</asp:label></TD>
		<TD  width="40%">
			<asp:textbox id="txtOrderNo" runat="server" Font-Size="XX-Small" Font-Names="Verdana" MaxLength="10"
				Width="100px"></asp:textbox></TD>
	</TR>
	<TR>
		<TD width="10%"  style="HEIGHT: 2px">
			<asp:label id="Label5" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"> TCExt :</asp:label></TD>
		<TD  width="40%">
			<asp:textbox id="SearchExtTB" runat="server" Font-Size="XX-Small" Font-Names="Verdana" Width="100px"
				MaxLength="3"></asp:textbox></TD>
		<TD width="10%"  style="HEIGHT: 2px">
			<asp:label id="Label15" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Item No :</asp:label></TD>
		<TD  width="40%">
			<asp:textbox id="txtItemNo" runat="server" Font-Size="XX-Small" Font-Names="Verdana" MaxLength="5"
				Width="100px"></asp:textbox></TD>
	</TR>
	<TR>
		<TD style="HEIGHT: 2px" width="10%" >
			<asp:label id="Label16" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Reference No :</asp:label></TD>
		<TD width="40%" >
			<asp:textbox id="txtRefNo" runat="server" Font-Size="XX-Small" Font-Names="Verdana" MaxLength="20"
				Width="100px"></asp:textbox></TD>
		<TD style="HEIGHT: 2px" width="10%" >
			<asp:label id="Label7" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"> Outstanding ?</asp:label></TD>
		<TD width="40%" >
			<asp:CheckBox id="chkOS" runat="server" Font-Size="XX-Small" Font-Names="Verdana" AutoPostBack="True" OnCheckedChanged="chkOS_CheckedChanged"></asp:CheckBox></TD>
	</TR>
	<TR>
		<TD style="HEIGHT: 2px" width="10%"></TD>
		<TD width="40%" b></TD>
		<TD style="HEIGHT: 2px" width="10%" ></TD>
		<TD align="right" width="40%" >
			<asp:button id="SearchBtn" runat="server" Width="80px" Text="Search" ></asp:button>&nbsp;
			<asp:button id="ResetBtn" runat="server" Width="80px" Text="Reset"  ></asp:button></TD>
	</TR>
</TABLE>
