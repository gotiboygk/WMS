<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="StarterKitLanguage.aspx.cs" Inherits="QI.UI.Admin.StarterKitLanguage" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section1">Stock Release Report Starter Kit Language</div>
        <p></p>
    
				<TABLE id="Table8" style="WIDTH: 742px; HEIGHT: 112px" cellSpacing="1" cellPadding="1"
					width="742" border="0">
					
					<TR>
						<%--<TD align="center" bgColor="#000000" colSpan="4"><asp:label id="Label2" runat="server" Font-Bold="True" Font-Names="Verdana" ForeColor="White">Starter Kit Language</asp:label></TD>--%>
					</TR>
					<TR>
						<TD style="WIDTH: 199px; HEIGHT: 26px" width="199"><asp:label id="Label1" runat="server" Width="163px">IR ID:</asp:label></TD>
						<TD style="HEIGHT: 26px" ><asp:textbox id="TextBox1" CssClass="xTextBox" runat="server" Width="324px" Height="96px" TextMode="MultiLine"></asp:textbox>&nbsp;</TD>
					</TR>
					<TR>
						<TD style="WIDTH: 199px" width="199" ></TD>
						<TD ><asp:button id="btnSubmit" runat="server" Width="88px" Text="Submit" OnClick="btnSubmit_Click"></asp:button>&nbsp;
							<asp:button id="btnExport" runat="server" Text="Export to File" OnClick="btnExport_Click"></asp:button></TD>
					</TR>
					<TR>
						<TD style="WIDTH: 199px" width="199"></TD>
						<TD >
							<asp:label id="lblErr_msg" runat="server" Font-Bold="True" Font-Names="Verdana" ForeColor="Red"
								Font-Size="X-Small"></asp:label></TD>
					</TR>
				</TABLE>
		
		
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
                <asp:datagrid id="DataGrid1" runat="server" AutoGenerateColumns="False" CssClass="grid-view" Width="741px" PageSize="50" CellPadding="2">
               <%-- Font-Names="Verdana" ForeColor="Transparent" Font-Size="XX-Small"
				 BorderColor="White" BackColor="White" >
				<FooterStyle BackColor="#CCCCCC"></FooterStyle>
				<SelectedItemStyle Font-Bold="True" ForeColor="White" BackColor="#000099"></SelectedItemStyle>
				<AlternatingItemStyle BackColor="#CCCCCC"></AlternatingItemStyle>
				<HeaderStyle Font-Bold="True" ForeColor="White" BackColor="Black"></HeaderStyle>--%>
				<Columns>
					<asp:BoundColumn DataField="Ship #" HeaderText="Ship #"></asp:BoundColumn>
					<asp:BoundColumn DataField="TCO" HeaderText="TCO"></asp:BoundColumn>
					<asp:BoundColumn DataField="Status" HeaderText="Status"></asp:BoundColumn>
					<asp:BoundColumn DataField="Remark" HeaderText="Remark"></asp:BoundColumn>
					<asp:BoundColumn DataField="Prodcode" HeaderText="Prodcode"></asp:BoundColumn>
					<asp:BoundColumn DataField="Prodname" HeaderText="Prodname"></asp:BoundColumn>
					<asp:BoundColumn DataField="Language" HeaderText="Language"></asp:BoundColumn>
					<asp:BoundColumn DataField="Date" HeaderText="Date"></asp:BoundColumn>
				</Columns>
				<%--<PagerStyle HorizontalAlign="Center" ForeColor="Black" Mode="NumericPages"></PagerStyle>--%>
			</asp:datagrid>

      </ContentTemplate>
      
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
   
</asp:Content>