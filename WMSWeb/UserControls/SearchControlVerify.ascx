<%@ Register TagPrefix="uc1" TagName="WeekCalendar" Src="WeekCalendar.ascx" %>
<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SearchControlVerify.ascx.cs"
    Inherits="UserControls_SearchControlVerify" %>
<meta content="True" name="vs_showGrid">
<meta content="False" name="vs_snapToGrid">

<script language="javaScript" type="text/javascript">
    function ResetBtnClicked(controlName) {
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
    function InverseControl(sender, args) {
        var checkbox = document.getElementById("<%= chkdaterange.ClientID %>");

        if (checkbox == null)
            return;

        document.getElementById("<%= listdayfr.ClientID %>").disabled = !checkbox.checked;
        document.getElementById("<%= listmonfr.ClientID %>").disabled = !checkbox.checked;
        document.getElementById("<%= listyrfr.ClientID %>").disabled = !checkbox.checked;
        document.getElementById("<%= listdayto.ClientID %>").disabled = !checkbox.checked;
        document.getElementById("<%= listmonto.ClientID %>").disabled = !checkbox.checked;
        document.getElementById("<%= listyrto.ClientID %>").disabled = !checkbox.checked;
    }
</script>

<table id="Table1" cellspacing="1" cellpadding="1" width="750" border="0">
    <tr>
        <td width="10%">
            <asp:Label ID="Label10" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Product :</asp:Label>
        </td>
        <td colspan="3">
            <asp:DropDownList ID="ProductDDL" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                AutoPostBack="True" OnSelectedIndexChanged="ProductDDL_SelectedIndexChanged">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td width="10%">
            <asp:Label ID="Label11" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Ship Type :</asp:Label>
        </td>
        <td width="40%">
            <asp:DropDownList ID="ShipTypeDDL" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
            </asp:DropDownList>
        </td>
        <td width="10%">
            <asp:Label ID="Label13" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Status :</asp:Label>
        </td>
        <td width="40%">
            <asp:DropDownList ID="StatusDDL" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td width="10%">
            <asp:Label ID="Label12" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Country :</asp:Label>
        </td>
        <td width="40%">
            <asp:DropDownList ID="CountryDDL" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                AutoPostBack="True" OnSelectedIndexChanged="CountryDDL_SelectedIndexChanged">
            </asp:DropDownList>
        </td>
        <td width="10%">
            <asp:Label ID="Label3" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Ship No :</asp:Label>
        </td>
        <td width="40%">
            <asp:TextBox ID="SearchShipNoTB" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                Width="100px" MaxLength="10"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td width="10%">
        </td>
        <td width="40%">
            <uc1:WeekCalendar ID="WeekCalendar3" runat="server"></uc1:WeekCalendar>
        </td>
        <td width="10%">
            <asp:Label ID="Label9" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                Width="46px">Online / Offline :</asp:Label>
        </td>
        <td width="40%">
            <asp:DropDownList ID="cboOnline" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td style="height: 41px" width="10%" rowspan="2">
            <%--<asp:CheckBox ID="chkdaterange" runat="server" AutoPostBack="True" OnCheckedChanged="chkdaterange_CheckedChanged">
            </asp:CheckBox>--%>
            <asp:CheckBox ID="chkdaterange" runat="server" />
        </td>
        <td style="height: 41px" width="40%" rowspan="2">
            <asp:Label ID="Label1" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                Width="30px">From</asp:Label><asp:DropDownList ID="listdayfr" runat="server" Font-Size="XX-Small"
                    Font-Names="Verdana">
                </asp:DropDownList>
            <asp:DropDownList ID="listmonfr" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
            </asp:DropDownList>
            <asp:DropDownList ID="listyrfr" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
            </asp:DropDownList>
            <br>
            <asp:Label ID="Label2" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                Width="30px">To</asp:Label><asp:DropDownList ID="listdayto" runat="server" Font-Size="XX-Small"
                    Font-Names="Verdana">
                </asp:DropDownList>
            <asp:DropDownList ID="listmonto" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
            </asp:DropDownList>
            <asp:DropDownList ID="listyrto" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
            </asp:DropDownList>
        </td>
        <td width="10%">
            <asp:Label ID="Label8" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Payment Mode :</asp:Label>
        </td>
        <td width="40%">
            <asp:DropDownList ID="cboPaymentMode" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td style="height: 14px" width="10%">
            <asp:Label ID="Label14" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Order No :</asp:Label>
        </td>
        <td style="height: 14px" width="40%">
            <asp:TextBox ID="txtOrderNo" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                MaxLength="10" Width="100px"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td style="height: 20px" width="10%">
            <asp:Label ID="Label4" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">IR ID :</asp:Label>
        </td>
        <td style="height: 20px" width="40%">
            <asp:TextBox ID="SearchTCOTB" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                MaxLength="8" Width="100px"></asp:TextBox>
        </td>
        <td style="height: 20px" width="10%">
            <asp:Label ID="Label18" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana">Previous Weeks under verification</asp:Label>
        </td>
        <td style="height: 20px" width="40%">
            <asp:CheckBox ID="chkpwv" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
            </asp:CheckBox>
        </td>
    </tr>
    <tr>
        <td style="height: 2px" width="10%">
        </td>
        <td width="40%">
        </td>
        <td style="height: 2px" width="10%">
            <asp:DropDownList ID="MainStatusDDL" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                AutoPostBack="True" Visible="False" OnSelectedIndexChanged="OnMainStatusDDL_Changed">
            </asp:DropDownList>
        </td>
        <td align="right" width="40%">
            <asp:Button ID="SearchBtn" runat="server" Text="Search" Width="80px"></asp:Button>&nbsp;
            <asp:Button ID="ResetBtn" runat="server" Text="Reset" Width="80px"></asp:Button>
        </td>
    </tr>
</table>
