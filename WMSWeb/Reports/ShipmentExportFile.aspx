<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ShipmentExportFile.aspx.cs" Inherits="QI.UI.Admin.Shipments_ExportFile"  %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="Flan.Controls" Namespace="Flan.Controls" TagPrefix="cc1" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section1">Shipments Export File</div><p></p>
<asp:UpdatePanel ID="UpdatePanel1" runat="server"><ContentTemplate>
<TABLE id="Table1" width="750" align="center" border="0">
				
				<TR>
					<TD align="center" colSpan="4"><asp:label id="Label2" runat="server" Font-Bold="True" Font-Names="Verdana"> Shipment Export File</asp:label></TD>
				</TR>
				<TR>
					<TD width="25%" style="HEIGHT: 16px"><asp:label id="Label1" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small">Courier :</asp:label></TD>
					<TD style="HEIGHT: 16px"><asp:dropdownlist id="cboCourier" runat="server" AutoPostBack="True" Width="80px" OnSelectedIndexChanged="cboCourier_SelectedIndexChanged"></asp:dropdownlist></TD>
				</TR>
				<TR>
					<TD width="25%"  style="HEIGHT: 15px"><asp:label id="Label5" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small"> Product :</asp:label></TD>
					<TD " style="HEIGHT: 15px"><asp:dropdownlist id="cboProduct" runat="server" Width="300px"></asp:dropdownlist></TD>
				</TR>
				<TR>
					<TD width="25%" style="HEIGHT: 16px"><asp:label id="Label4" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small"> Country :</asp:label></TD>
					<TD  style="HEIGHT: 16px"><asp:dropdownlist id="cboCountry" runat="server"></asp:dropdownlist></TD>
				</TR>
				<TR>
					<TD width="25%" ><asp:label id="lblYear" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small"> Year :</asp:label></TD>
					<TD ><asp:dropdownlist id="cboYr" runat="server"></asp:dropdownlist></TD>
				</TR>
				<TR>
					<TD width="25%" ><asp:label id="lblWeek" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small">Week :</asp:label></TD>
					<TD ><asp:dropdownlist id="cboFrWk" runat="server"></asp:dropdownlist><asp:label id="lblWeekTo" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small">To</asp:label><asp:dropdownlist id="cboToWk" runat="server"></asp:dropdownlist><asp:label id="lblErr_Wk" runat="server" ForeColor="Red" Font-Bold="True" Font-Names="Verdana"
							Font-Size="X-Small" Visible="False">Invalid week range !</asp:label></TD>
				</TR>
				<TR>
					<TD width="25%" ><asp:label id="lblDateFrom" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small">Date From :</asp:label></TD>
					<TD ><asp:dropdownlist id="cboFrMon" runat="server"></asp:dropdownlist><asp:dropdownlist id="cboFrDay" runat="server"></asp:dropdownlist><asp:dropdownlist id="cboFrYr" runat="server"></asp:dropdownlist></TD>
				</TR>
				<TR>
					<TD width="25%" ><asp:label id="lblDateTo" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small">Date To :</asp:label></TD>
					<TD ><asp:dropdownlist id="cboToMon" runat="server"></asp:dropdownlist><asp:dropdownlist id="cboToDay" runat="server"></asp:dropdownlist><asp:dropdownlist id="cboToYr" runat="server"></asp:dropdownlist></TD>
				</TR>
				<TR>
					<TD width="25%" ><asp:label id="lblExType" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small">Export Type :</asp:label></TD>
					<TD ><asp:dropdownlist id="cboExType" runat="server" AutoPostBack="True" OnSelectedIndexChanged="cboExType_SelectedIndexChanged">
							<asp:ListItem Value="52" Selected="True">NO AWB</asp:ListItem>
							<asp:ListItem Value="4">AWB</asp:ListItem>
						</asp:dropdownlist></TD>
				</TR>
				<TR>
					<TD width="25%" style="HEIGHT: 26px"></TD>
					<TD style="HEIGHT: 26px"><asp:button id="btnSubmit" runat="server" Text="Submit" Width="80px" OnClick="btnSubmit_Click"></asp:button>&nbsp;
						<asp:button id="btnReset" runat="server" Text="Reset" Width="80px" OnClick="btnReset_Click"></asp:button></TD>
				</TR>
				<TR>
					<TD width="25%"></TD>
					<TD><asp:label id="lblErr_msg" runat="server" ForeColor="Red" Font-Bold="True" Font-Names="Verdana"
							Font-Size="X-Small" Visible="False"></asp:label></TD>
				</TR>
				<TR>
					<TD width="25%"></TD>
					<TD align="right"><asp:label id="lblTotal" runat="server" Font-Names="Verdana" Font-Size="X-Small"></asp:label></TD>
				</TR>
				<TR>
					<TD width="25%"></TD>
					<TD align="left">
						<asp:button id="btnExport" runat="server" Visible="False" Text="Export to File" OnClick="btnExport_Click"></asp:button></TD>
				</TR>
				<TR>
					<TD colSpan="2"></TD>
				</TR>
			</TABLE>
			<asp:datagrid id="dgExp" runat="server" Font-Names="Verdana" ForeColor="Black" Font-Size="XX-Small"
				Visible="False" Width="100%" ShowFooter="True" GridLines="Vertical" BorderWidth="1px" BorderStyle="Solid"
				BorderColor="#999999" BackColor="White" CellPadding="3" PageSize="100" AllowPaging="True" OnPageIndexChanged="dgExp_PageIndexChanged">
				<FooterStyle Font-Size="X-Small" Wrap="False" HorizontalAlign="Left" VerticalAlign="Top" BackColor="#CCCCCC"></FooterStyle>
				<SelectedItemStyle Font-Bold="True" ForeColor="White" BackColor="#000099"></SelectedItemStyle>
				<AlternatingItemStyle BackColor="#CCCCCC"></AlternatingItemStyle>
				<HeaderStyle Font-Size="XX-Small" Font-Bold="True" Wrap="False" HorizontalAlign="Left" 
					VerticalAlign="Top" ></HeaderStyle>
				<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999" Mode="NumericPages"></PagerStyle>
			</asp:datagrid>
			<asp:panel id="Panel1" runat="server" Visible="False" Width="2313px" Height="199px">
				<asp:datagrid id="dgExport" runat="server" Font-Names="Verdana" ForeColor="Black" Font-Size="XX-Small"
					Width="100%" Visible="False" CellPadding="3" BackColor="White" BorderColor="#999999" BorderStyle="Solid"
					BorderWidth="1px" GridLines="Vertical" ShowFooter="True" AutoGenerateColumns="False">
					<SelectedItemStyle Font-Bold="True" ForeColor="White" BackColor="#000099"></SelectedItemStyle>
					<AlternatingItemStyle BackColor="#CCCCCC"></AlternatingItemStyle>
					<HeaderStyle Font-Size="XX-Small" Font-Bold="True" Wrap="False" HorizontalAlign="Left" ForeColor="White"
						VerticalAlign="Top" BackColor="Black"></HeaderStyle>
					<FooterStyle Font-Size="X-Small" Wrap="False" HorizontalAlign="Left" VerticalAlign="Top" BackColor="#CCCCCC"></FooterStyle>
					<Columns>
						<asp:BoundColumn DataField="Shipment No" HeaderText="Shipment No"></asp:BoundColumn>
						<asp:BoundColumn DataField="Type" HeaderText="Type"></asp:BoundColumn>
						<asp:BoundColumn DataField="year" HeaderText="Year"></asp:BoundColumn>
						<asp:BoundColumn DataField="TCO" HeaderText="TCO"></asp:BoundColumn>
						<asp:BoundColumn DataField="CC" HeaderText="CC"></asp:BoundColumn>
						<asp:BoundColumn DataField="FC" HeaderText="FC"></asp:BoundColumn>
						<asp:BoundColumn DataField="ext" HeaderText="Ext"></asp:BoundColumn>
						<asp:BoundColumn DataField="can#" HeaderText="CAN#"></asp:BoundColumn>
						<asp:BoundColumn DataField="REF#" HeaderText="Ref#"></asp:BoundColumn>
						<asp:BoundColumn DataField="Description" HeaderText="Description"></asp:BoundColumn>
						<asp:BoundColumn DataField="description2" HeaderText="description2"></asp:BoundColumn>
						<asp:BoundColumn DataField="product" HeaderText="Product"></asp:BoundColumn>
						<asp:BoundColumn DataField="origin" HeaderText="origin"></asp:BoundColumn>
						<asp:BoundColumn DataField="name" HeaderText="name"></asp:BoundColumn>
						<asp:BoundColumn DataField="Address 1" HeaderText="Address 1"></asp:BoundColumn>
						<asp:BoundColumn DataField="Address 2" HeaderText="Address 2"></asp:BoundColumn>
						<asp:BoundColumn DataField="state" HeaderText="state"></asp:BoundColumn>
						<asp:BoundColumn DataField="zipcode" HeaderText="zipcode"></asp:BoundColumn>
						<asp:BoundColumn DataField="country" HeaderText="country"></asp:BoundColumn>
						<asp:BoundColumn DataField="CourierCode" HeaderText="CourierCode"></asp:BoundColumn>
						<asp:BoundColumn DataField="home number" HeaderText="Home Number"></asp:BoundColumn>
						<asp:BoundColumn DataField="office_number" HeaderText="Office_number"></asp:BoundColumn>
						<asp:BoundColumn DataField="mobile number" HeaderText="Mobile Number"></asp:BoundColumn>
						<asp:BoundColumn DataField="E-mail address" HeaderText="E-mail Address"></asp:BoundColumn>
						<asp:BoundColumn DataField="3" HeaderText="3"></asp:BoundColumn>
						<asp:BoundColumn DataField="2" HeaderText="2"></asp:BoundColumn>
						<asp:BoundColumn DataField="1" HeaderText="1"></asp:BoundColumn>
						<asp:BoundColumn DataField="amount" HeaderText="Amount"></asp:BoundColumn>
						<asp:BoundColumn DataField="hs-code" HeaderText="HS-Code"></asp:BoundColumn>
						<asp:BoundColumn DataField="hs-code1" HeaderText="hs-code1"></asp:BoundColumn>
						<asp:BoundColumn DataField="hs-code2" HeaderText="hs-code2"></asp:BoundColumn>
						<asp:BoundColumn DataField="Airway Bill" HeaderText="Airway Bill"></asp:BoundColumn>
						<asp:BoundColumn DataField="date" HeaderText="Date "></asp:BoundColumn>
						<asp:BoundColumn DataField="pay mode" HeaderText="pay mode"></asp:BoundColumn>
						<asp:BoundColumn DataField="remark" HeaderText="remark"></asp:BoundColumn>
						<asp:BoundColumn HeaderText="status"></asp:BoundColumn>
						<asp:BoundColumn DataField="ordernum" HeaderText="ordernum"></asp:BoundColumn>
						<asp:BoundColumn DataField="itemno" HeaderText="itemno"></asp:BoundColumn>
						<asp:BoundColumn DataField="ExportData" HeaderText="ExportData"></asp:BoundColumn>
					</Columns>
					<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999"></PagerStyle>
				</asp:datagrid>
			</asp:panel><asp:panel id="Panel2" runat="server" Visible="False">
				<asp:datagrid id="dgExport2" runat="server" Font-Names="Verdana" ForeColor="Black" Font-Size="XX-Small"
					Width="100%" Visible="False" CellPadding="3" BackColor="White" BorderColor="#999999" BorderStyle="Solid"
					BorderWidth="1px" GridLines="Vertical" ShowFooter="True" AutoGenerateColumns="False">
					<SelectedItemStyle Font-Bold="True" ForeColor="White" BackColor="#000099"></SelectedItemStyle>
					<AlternatingItemStyle BackColor="#CCCCCC"></AlternatingItemStyle>
					<HeaderStyle Font-Size="XX-Small" Font-Bold="True" Wrap="False" HorizontalAlign="Left" ForeColor="White"
						VerticalAlign="Top" BackColor="Black"></HeaderStyle>
					<FooterStyle Font-Size="X-Small" Wrap="False" HorizontalAlign="Left" VerticalAlign="Top" BackColor="#CCCCCC"></FooterStyle>
					<Columns>
						<asp:BoundColumn DataField="Shipment No" HeaderText="Shipment No"></asp:BoundColumn>
						<asp:BoundColumn DataField="Type" HeaderText="Type"></asp:BoundColumn>
						<asp:BoundColumn DataField="year" HeaderText="Year"></asp:BoundColumn>
						<asp:BoundColumn DataField="TCO" HeaderText="TCO"></asp:BoundColumn>
						<asp:BoundColumn DataField="CC" HeaderText="CC"></asp:BoundColumn>
						<asp:BoundColumn DataField="FC" HeaderText="FC"></asp:BoundColumn>
						<asp:BoundColumn DataField="ext" HeaderText="Ext"></asp:BoundColumn>
						<asp:BoundColumn DataField="can#" HeaderText="CAN#"></asp:BoundColumn>
						<asp:BoundColumn DataField="REF#" HeaderText="Ref#"></asp:BoundColumn>
						<asp:BoundColumn DataField="Description" HeaderText="Description"></asp:BoundColumn>
						<asp:BoundColumn DataField="description2" HeaderText="description2"></asp:BoundColumn>
						<asp:BoundColumn DataField="product" HeaderText="Product"></asp:BoundColumn>
						<asp:BoundColumn DataField="origin" HeaderText="origin"></asp:BoundColumn>
						<asp:BoundColumn DataField="name" HeaderText="name"></asp:BoundColumn>
						<asp:BoundColumn DataField="Address 1" HeaderText="Address 1"></asp:BoundColumn>
						<asp:BoundColumn DataField="Address 2" HeaderText="Address 2"></asp:BoundColumn>
						<asp:BoundColumn DataField="state" HeaderText="state"></asp:BoundColumn>
						<asp:BoundColumn DataField="zipcode" HeaderText="zipcode"></asp:BoundColumn>
						<asp:BoundColumn DataField="country" HeaderText="country"></asp:BoundColumn>
						<asp:BoundColumn DataField="CourierCode" HeaderText="CourierCode"></asp:BoundColumn>
						<asp:BoundColumn DataField="home number" HeaderText="Home Number"></asp:BoundColumn>
						<asp:BoundColumn DataField="office_number" HeaderText="Office Number"></asp:BoundColumn>
						<asp:BoundColumn DataField="Mobile Number" HeaderText="Mobile Number"></asp:BoundColumn>
						<asp:BoundColumn DataField="E-mail address" HeaderText="E-mail Address"></asp:BoundColumn>
						<asp:BoundColumn DataField="3" HeaderText="3"></asp:BoundColumn>
						<asp:BoundColumn DataField="2" HeaderText="2"></asp:BoundColumn>
						<asp:BoundColumn DataField="1" HeaderText="1"></asp:BoundColumn>
						<asp:BoundColumn DataField="amount" HeaderText="Amount"></asp:BoundColumn>
						<asp:BoundColumn DataField="hs-code" HeaderText="HS-Code"></asp:BoundColumn>
						<asp:BoundColumn DataField="hs-code1" HeaderText="hs-code1"></asp:BoundColumn>
						<asp:BoundColumn DataField="hs-code2" HeaderText="hs-code2"></asp:BoundColumn>
						<asp:TemplateColumn HeaderText="Airway Bill">
							<ItemTemplate>
								<asp:TextBox id="AWBTB" Font-Names="Verdana" Font-Size="XX-Small" Width="150px" ReadOnly="True"
									Runat="server"></asp:TextBox>
								<asp:Label id=tempshipno Visible="False" Text='<%# DataBinder.Eval(Container.DataItem, "shipment no") %>' Runat="server">
								</asp:Label>
							</ItemTemplate>
						</asp:TemplateColumn>
						<asp:TemplateColumn HeaderText="Status Auto AWB">
							<ItemTemplate>
								<asp:TextBox id="statusawb" Font-Names="Verdana" Font-Size="XX-Small" Width="150px" BorderStyle="None"
									ReadOnly="True" Runat="server"></asp:TextBox>
							</ItemTemplate>
						</asp:TemplateColumn>
						<asp:TemplateColumn HeaderText="Sent Date (MM/DD/YYYY)">
							<ItemTemplate>
								<asp:Label id="tmpsenddate" runat="server" Visible="True"></asp:Label>
							</ItemTemplate>
						</asp:TemplateColumn>
						<asp:BoundColumn DataField="pay mode" HeaderText="Pay mode"></asp:BoundColumn>
						<asp:BoundColumn DataField="remark" HeaderText="remark"></asp:BoundColumn>
						<asp:BoundColumn HeaderText="status"></asp:BoundColumn>
						<asp:BoundColumn DataField="ordernum" HeaderText="ordernum"></asp:BoundColumn>
						<asp:BoundColumn DataField="itemno" HeaderText="itemno"></asp:BoundColumn>
						<asp:BoundColumn DataField="ExportData" HeaderText="ExportData"></asp:BoundColumn>
					</Columns>
					<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999"></PagerStyle>
				</asp:datagrid>
			</asp:panel>

	</ContentTemplate>
		<Triggers>
    <asp:PostBackTrigger ControlID="btnSubmit" />
   <asp:PostBackTrigger ControlID="btnReset" />
   <asp:PostBackTrigger ControlID="btnExport" />
   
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
