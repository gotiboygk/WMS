<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="RepOfficeShipmentDownload.aspx.cs" Inherits="QI.UI.Admin.Shipments_RepOfficeShipmentDownload"  %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="Flan.Controls" Namespace="Flan.Controls" TagPrefix="cc1" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section1">RepOffice Download Shipment</div><p></p>
<asp:UpdatePanel ID="UpdatePanel1" runat="server"><ContentTemplate>
<TABLE id="Table1" cellSpacing="1" cellPadding="1" width="750" align="center" border="0">
				
				<TR>
					<TD align="center" colSpan="2"><asp:label id="Label1" runat="server" Font-Names="Verdana" Font-Bold="True"
							Font-Size="Small">Rep Office Download Shipment </asp:label></TD>
				</TR>
				<TR>
					<TD width="25%" ><asp:label id="lblIR" runat="server" Font-Names="Verdana" Font-Bold="True" Font-Size="X-Small">Order No. :</asp:label></TD>
					<TD><asp:textbox id="txtOrderNo" runat="server" MaxLength="10"></asp:textbox></TD>
				</TR>
				<TR>
					<TD width="25%" ><asp:label id="lblOIS" runat="server" Font-Names="Verdana" Font-Bold="True" Font-Size="X-Small">Receipt No. :</asp:label></TD>
					<TD ><asp:textbox id="txtReceiptNo" runat="server" MaxLength="10"></asp:textbox></TD>
				</TR>
				<TR>
					<TD width="25%" ></TD>
					<TD ><asp:button id="btnSearch" runat="server" Width="80px" Text="Search" OnClick="btnSearch_Click"></asp:button>&nbsp;
						<asp:button id="btnReset" runat="server" Width="80px" Text="Reset" OnClick="btnReset_Click"></asp:button>&nbsp;
						<asp:button id="btnConfirm" runat="server" Width="80px" Text="Confirm" Enabled="False" OnClick="btnupdate_Click"></asp:button></TD>
				</TR>
				<TR>
					<TD width="25%" ></TD>
					<TD >
						<P><asp:label id="lblmsg" runat="server" Font-Names="Verdana" ForeColor="Red" Font-Bold="True"
								Font-Size="X-Small"></asp:label></P>
					</TD>
				</TR>
			</TABLE>
			<P>
				<TABLE id="Table2" cellSpacing="0" cellPadding="0" width="400" align="center" border="0">
					<TR>
						<TD><asp:datagrid id="dgresult" runat="server" Font-Names="Verdana"  Font-Size="XX-Small"
								Width="760px" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" 
								CellPadding="3" GridLines="Vertical">
								<FooterStyle BackColor="#CCCCCC"></FooterStyle>
								<SelectedItemStyle Font-Bold="True" ForeColor="White" BackColor="#000099"></SelectedItemStyle>
								<AlternatingItemStyle BackColor="#CCCCCC"></AlternatingItemStyle>
								<HeaderStyle Font-Bold="True" ></HeaderStyle>
								<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999"></PagerStyle>
							</asp:datagrid></TD>
					</TR>
				</TABLE>
			</P>
			<P>&nbsp;</P>
		</ContentTemplate>
		<Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnSearch" />
   <asp:AsyncPostBackTrigger ControlID="btnReset" />
   <asp:AsyncPostBackTrigger ControlID="btnConfirm" />
</Triggers>
		
		</asp:UpdatePanel>
		<asp:UpdateProgress ID="udProgress" AssociatedUpdatePanelID="UpdatePanel1" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
                <ProgressTemplate>
                    <div>
                    <img border="0" src="../Images/Global/ProgressIndicator.gif" />
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
<cc1:UpdateProgressOverlayExtender ID="UpdateProgressOverlayExtender3" runat="server"
        CssClass="updateProgress" TargetControlID="udProgress" OverlayType="Browser" />
			
</asp:Content>
