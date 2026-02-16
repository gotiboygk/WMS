<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="KPIReport1.aspx.cs" Inherits="QI.UI.Admin.Report_KPI1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section1">KPI Report - Under Shipment <asp:Literal ID="ltlHead" runat="server"></asp:Literal></div>
<br />
<div id="divNonprint">
 <asp:Button ID="Button1" OnClientClick="javascript:printme();"  ToolTip="Print"  Text="Print" 
  CssClass="xTextBox" runat="server"/>
</div>
<br />
<asp:GridView ID="gvwKPI1" runat="server" autogeneratecolumns="False" 
       width="100%"><Columns>
          <asp:TemplateField HeaderText="No of Shipments" SortExpression="FIELD_1">
<ItemTemplate>
 &nbsp; <asp:Label runat="server" Text='<%# Bind("FIELD_1") %>' id="Label1"></asp:Label>
</ItemTemplate>
</asp:TemplateField>
          <asp:TemplateField HeaderText="Status" SortExpression="FIELD_2">
<ItemTemplate>
  &nbsp; <asp:Label runat="server" Text='<%# Bind("FIELD_2") %>' id="Label2"></asp:Label>
</ItemTemplate>
</asp:TemplateField>
          <asp:TemplateField HeaderText="Description" SortExpression="FIELD_3">
<ItemTemplate>
&nbsp; <asp:Label runat="server" Text='<%# Bind("FIELD_3") %>' id="Label3"></asp:Label>
</ItemTemplate>
</asp:TemplateField>
</Columns>
</asp:GridView> 
 
<script language="javascript" type="text/javascript">
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   return false;
 }
 
 </script>
 
</asp:Content>