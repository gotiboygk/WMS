<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReturnList.aspx.cs" Inherits="Reports_ReturnList" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    <TABLE id="Table1" style="WIDTH: 755px; HEIGHT: 184px" cellSpacing="1" cellPadding="1"
				width="755" align="center" border="0">
					<TR>
					<TD style="WIDTH: 542px; HEIGHT: 17px" align="center" bgColor="#000000" colSpan="2"><asp:label id="Label1" runat="server" Font-Bold="True" Font-Names="Verdana" ForeColor="White"> Return Shipment Report</asp:label></TD>
				</TR>
				<TR>
					<TD style="WIDTH: 78px" width="78" bgColor="#99cccc"><asp:label id="Label2" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small"
							Width="160px">Product Code :</asp:label></TD>
					<TD style="WIDTH: 377px" bgColor="#cccccc"><asp:dropdownlist id="listprodcode" runat="server"></asp:dropdownlist></TD>
				</TR>
				<TR>
					<TD style="WIDTH: 78px; HEIGHT: 15px" width="78" bgColor="#99cccc"><asp:label id="Label5" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small"
							Width="224px">Date From :</asp:label></TD>
					<TD style="WIDTH: 377px; HEIGHT: 15px" bgColor="#cccccc"><asp:dropdownlist id="listdayfr" runat="server"></asp:dropdownlist><asp:dropdownlist id="listmonfr" runat="server"></asp:dropdownlist><asp:dropdownlist id="listyearfr" runat="server"></asp:dropdownlist></TD>
				</TR>
				<TR>
					<TD style="WIDTH: 78px" width="78" bgColor="#99cccc"><asp:label id="Label6" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small">Date To : </asp:label></TD>
					<TD style="WIDTH: 377px" bgColor="#cccccc"><asp:dropdownlist id="listdayto" runat="server"></asp:dropdownlist><asp:dropdownlist id="listmonto" runat="server"></asp:dropdownlist><asp:dropdownlist id="listyearto" runat="server"></asp:dropdownlist></TD>
				</TR>
				<TR>
					<TD style="WIDTH: 78px" width="78" bgColor="#99cccc"></TD>
					<TD style="WIDTH: 377px" bgColor="#cccccc">
						<asp:radiobuttonlist id="rdoselection" runat="server" Font-Names="Verdana" Font-Bold="True" AutoPostBack="True"
							Font-Size="X-Small">
							<asp:ListItem Value="TOT" Selected="True">Total Return</asp:ListItem>
							<asp:ListItem Value="OS">Outstanding Return</asp:ListItem>
						</asp:radiobuttonlist></TD>
				</TR>
				<TR>
					<TD style="WIDTH: 78px" width="78" bgColor="#99cccc"></TD>
					<TD style="WIDTH: 377px" bgColor="#cccccc"><asp:button id="btnSubmit" 
                            runat="server" Width="80px" Text="Submit" onclick="btnSubmit_Click"></asp:button>&nbsp;
						<asp:button id="btnReset" runat="server" Width="80px" Text="Reset"></asp:button></TD>
				</TR>
				<TR>
					<TD style="WIDTH: 119px" width="119"></TD>
					<TD style="WIDTH: 377px" width="377"><asp:label id="lblmsg" runat="server" Font-Bold="True" Font-Names="Verdana" ForeColor="Red"
							Font-Size="X-Small"></asp:label></TD>
				</TR>
				<TR>
					<TD style="WIDTH: 119px" height="10"></TD>
					<TD colSpan="2" height="10"></TD>
				</TR>
			</TABLE>
<asp:label id="lblheader" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small"
				Visible="False"></asp:label><asp:label id="lbldate" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small"></asp:label>
				
				<br />
        <asp:GridView ID="gvwReturnList" AutoGenerateColumns="true" runat="server">
        </asp:GridView>
				
				<br />
				<asp:button id="btnExport" runat="server" Width="80px" 
            Text="Export" Visible="False" onclick="btnExport_Click"></asp:button>			
    </div>
    <asp:ObjectDataSource ID="objReturnList" runat="server"></asp:ObjectDataSource>
    </form>
</body>
</html>
