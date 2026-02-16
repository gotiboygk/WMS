<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="StockRelease.aspx.cs" Inherits="QI.UI.Admin.Stock_Release" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <script language="javascript" type="text/javascript">
function Disable()
{
<%=Page.GetPostBackEventReference(btnUpload as Control)%>
document.getElementById('<%=btnUpload.ClientID%>') .disabled = true;
}
</script>
    
    
    <div class="Section1">Stock Release Report</div>
        <p></p>
    <TABLE id="Table1" width="750" align="center" border="0">
				<TR>
					<%--<TD align="center" bgColor="#000000" colSpan="4"><asp:label id="Label2" runat="server" ForeColor="White" Font-Bold="True" Font-Names="Verdana"> Stock Release Report</asp:label></TD>--%>
				</TR>
				<TR>
					<TD style="HEIGHT: 25px" width="25%" ><asp:label id="Label1" runat="server" >File Name :</asp:label></TD>
					<TD style="HEIGHT: 25px" ><asp:FileUpload   CssClass="xTextBox" Width="377px" ID="Fileup" runat="server" />
					<%--<INPUT id="Fileup" type="file" size="50" name="Fileup" runat="server">--%>&nbsp;
					&nbsp;<asp:Button ID="btnDownload" runat="server" OnClick="btnDownload_Click" Text="Download Template" />
					</TD>
				</TR>
				<TR>
					<TD style="HEIGHT: 26px" width="25%"><asp:label id="Label3" runat="server">Batch No. :</asp:label></TD>
					<TD style="HEIGHT: 26px" ><asp:dropdownlist id="cboCourier" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboCourier_SelectedIndexChanged"></asp:dropdownlist>&nbsp;-
						<asp:dropdownlist id="cboBatchNo" runat="server" AutoPostBack="True"></asp:dropdownlist>&nbsp;
						<asp:button id="btnView" runat="server" Width="80px" Text="View" OnClick="btnView_Click"></asp:button></TD>
				</TR>
				<TR>
					<TD width="25%" ></TD>
					<TD ><asp:button id="btnUpload" runat="server" Width="80px" Text="Upload" OnClientClick="Disable();" OnClick="btnUpload_Click"></asp:button>
					<asp:button id="btnExport" runat="server" Width="80px" Text="Export" Visible="False" OnClick="btnExport_Click"></asp:button></TD>
				</TR>
				<TR>
					<TD width="25%"></TD>
					<TD><asp:label id="lblErr_msg" runat="server" ForeColor="Red" Font-Bold="True" Font-Names="Verdana"
							Font-Size="X-Small" Visible="False"></asp:label></TD>
				</TR>
				<TR>
					<TD width="25%">
						<P>&nbsp;</P>
					</TD>
					<TD align="left"><asp:label id="lblTotal" runat="server" Visible="False"></asp:label></TD>
				</TR>
				
			</TABLE>

    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
                <asp:datagrid id="DataGrid1" runat="server"  CssClass="grid-view" OnItemDataBound="DataGrid1_ItemDataBound">
                <%--ForeColor="Black" Font-Names="Verdana" Font-Size="XX-Small"
					BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" BackColor="White" CellPadding="1" GridLines="Vertical">
					<SelectedItemStyle Font-Bold="True" ForeColor="White" BackColor="#000099"></SelectedItemStyle>
					<AlternatingItemStyle BackColor="#CCCCCC"></AlternatingItemStyle>
					<HeaderStyle Font-Bold="True" ForeColor="White" BackColor="Black"></HeaderStyle>
					<FooterStyle BackColor="#CCCCCC"></FooterStyle>
					<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999"></PagerStyle> --%>
			    </asp:datagrid>
      </ContentTemplate>
      
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
   
</asp:Content>