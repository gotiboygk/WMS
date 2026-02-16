<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ViewPackConfirmList.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_PickView" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section">Shipment Packlist Confirmation</div><p></p>
<asp:GridView ID="gvwOrderHeader" runat="server" 
          AutoGenerateColumns="False" 
          BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwOrderHeader_RowCreated" 
          OnRowCommand="gvwOrderHeader_RowCommand"
          OnDataBound="gvwOrderHeader_DataBound" >
          <RowStyle HorizontalAlign="center" />
          <Columns>
             <asp:TemplateField  HeaderText="SNo."  >
                <ItemTemplate>
                    <%# Container.DataItemIndex + 1 %>
                </ItemTemplate>               
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="Product"  >
                <ItemTemplate>
                    <%# Eval("Product")%>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Total Qty"  >
                <ItemTemplate>
                    <%# Eval("Quantity")%>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Order Type" SortExpression="OrderTypeID">
                <ItemTemplate>
                   <%# Eval("OrderType")%>
                </ItemTemplate>               
            </asp:TemplateField> 
          </Columns>
      </asp:GridView> <br /><br /><div id="divNonprint">
      <asp:Button ID="btnGenerate"  ToolTip="Confirm the packing list"  Text="Confirm Picklist" CssClass="xTextBox" runat="server"  />&nbsp; <asp:Button ID="btnPrint"  ToolTip="Print the proposed picklist"  Text="Print" CssClass="xTextBox" runat="server" 
        OnClientClick="return printme();"   />&nbsp; </div>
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