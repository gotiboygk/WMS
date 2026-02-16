<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="PreCall.aspx.cs" Inherits="QI.UI.Admin.PreCall" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section1">PreCall Report</div>
        <p></p>
    <TABLE id="Table1" cellSpacing="1" cellPadding="1" width="750" align="center" border="0">
				<TR>
					<%--<TD align="center" bgColor="#000000" colSpan="2"><asp:label id="Label3" runat="server" Font-Names="Verdana" Font-Bold="True" ForeColor="White">PreCall Report</asp:label></TD>--%>
				</TR>
				<TR>
					<TD style="WIDTH: 20%" align="right" ><asp:label id="Label4" runat="server" Width="300px"  >Type of Report :</asp:label></TD>
					<TD ><asp:dropdownlist id="cboType" runat="server">
							<asp:ListItem Value="Summary" Selected="True">Summary</asp:ListItem>
							<asp:ListItem Value="Detail">Detail</asp:ListItem>
						</asp:dropdownlist>
					</TD>
				</TR>
				<TR>
					<TD style="WIDTH: 20%; HEIGHT: 14px"  align="right"><asp:label id="Label1" runat="server" Width="300px" >CRF Update Date From : </asp:label></TD>
					<TD style="HEIGHT: 14px" ><asp:dropdownlist id="cboDayFrom" runat="server"></asp:dropdownlist>
					<asp:dropdownlist id="cboMonFrom" runat="server"></asp:dropdownlist>
					<asp:dropdownlist id="cboYrFrom" runat="server"></asp:dropdownlist></TD>
				</TR>
				<TR>
					<TD style="WIDTH: 20%"  align="right"><asp:label id="Label2" runat="server" Width="300px">CRF Update Date To : </asp:label></TD>
					<TD ><asp:dropdownlist id="cboDayTo" runat="server"></asp:dropdownlist>
					<asp:dropdownlist id="cboMonTo" runat="server"></asp:dropdownlist>
					<asp:dropdownlist id="cboYrTo" runat="server"></asp:dropdownlist></TD>
				</TR>
				<TR>
					<TD style="WIDTH: 30%"></TD>
					<TD>
						<asp:label id="lblMsg" runat="server" ForeColor="Red" Font-Bold="True" Font-Names="Verdana"
							Font-Size="X-Small"></asp:label>&nbsp;</TD>
				</TR>
				<TR>
					<TD style="WIDTH: 30%"></TD>
					<TD><asp:button id="btnSubmit" runat="server" Width="80px" Text="Submit" OnClick="btnSubmit_Click"></asp:button>&nbsp;
						<asp:button id="btnReset" runat="server" Width="80px" Text="Reset" OnClick="btnReset_Click"></asp:button>&nbsp;
						<asp:button id="btnExport" runat="server" Width="80px" Text="Export" DESIGNTIMEDRAGDROP="474" OnClick="btnExport_Click"></asp:button></TD>
				</TR>
				<TR>
					<TD style="WIDTH: 30%"></TD>
					<TD>&nbsp;</TD>
				</TR>
				<TR>
					<TD style="WIDTH: 30%"></TD>
					<TD>
						<asp:label id="lblTotal" runat="server" ForeColor="Blue" Font-Bold="True" Font-Names="Verdana"
							Font-Size="X-Small"></asp:label>
					</TD>
				</TR>
			</TABLE>
			

    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
                <TABLE id="Table2" cellSpacing="1" cellPadding="1" width="750" align="center" border="0">
				<TR align="center">
					<TD>
						<asp:datagrid id="dgDetails" runat="server" CssClass="grid-view" 
							 Visible="False" PageSize="20" AllowPaging="True" OnPageIndexChanged="dgDetails_PageIndexChanged">
							<%--<FooterStyle BackColor="#CCCCCC"></FooterStyle>
							<SelectedItemStyle Font-Bold="True" ForeColor="White" BackColor="#000099"></SelectedItemStyle>
							<AlternatingItemStyle BackColor="#CCCCCC"></AlternatingItemStyle>
							<HeaderStyle Font-Bold="True" ForeColor="White" BackColor="Black"></HeaderStyle>
							<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999" Mode="NumericPages"></PagerStyle>--%>
						</asp:datagrid>
					</TD>
				</TR>
			</TABLE>
      </ContentTemplate>
      
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
   
</asp:Content>