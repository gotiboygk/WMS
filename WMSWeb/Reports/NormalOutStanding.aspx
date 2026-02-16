<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="NormalOutStanding.aspx.cs" Inherits="Reports_NormalOutStanding" Title="Normal Outstanding shipments" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    
    <div id="divNonprint">
    <div class="Section1">Normal Outstanding shipments</div>
     <p>
       <asp:Button ID="btnPrint" OnClientClick="javascript:return printme();"  ToolTip="Print Shipments"  Width="60" Text="Print" 
          CssClass="xTextBox" runat="server"/>
          &nbsp;
          <asp:Button ID="btnExport"  ToolTip="Export to Excel" OnClick="btnExport_Click" Width="60" Text="Export" 
          CssClass="xTextBox" runat="server"/>
     </p>  
    </div>
       
      <asp:GridView ID="gvwISMResult" AutoGenerateColumns="False"   EnableViewState="true" runat="server">
      <Columns>
        <asp:TemplateField>
            <ItemTemplate>
                <%# Container.DataItemIndex + 1%>
            </ItemTemplate>
        </asp:TemplateField>  
      <asp:TemplateField HeaderText="Order No" >
        <ItemTemplate>
        <asp:Label ID="lblOrderNo" runat="server"  Text='<%# Eval("OrderNum")%>'></asp:Label>
        </ItemTemplate>
     </asp:TemplateField>
      <asp:TemplateField HeaderText="Ship No" >
        <ItemTemplate>
          <asp:Label ID="lblShipNo" runat="server"  Text='<%# Eval("ShipNo")%>'></asp:Label>
        </ItemTemplate>
     </asp:TemplateField>
      <asp:TemplateField HeaderText="ProdCode" >
        <ItemTemplate>
        <asp:Label ID="lblProdCode" runat="server"  Text='<%# Eval("ProdCode")%>'></asp:Label>
        </ItemTemplate>
     </asp:TemplateField>
      <asp:TemplateField HeaderText="ProdName" >
        <ItemTemplate>
          <%# Eval("ProdName")%>
        </ItemTemplate>
     </asp:TemplateField>
        <asp:TemplateField HeaderText="Quantity" >
        <ItemTemplate>
           <asp:Label ID="lblQty" runat="server"  Text='<%# Eval("Quantity")%>'></asp:Label>
        </ItemTemplate>
     </asp:TemplateField>
      <asp:TemplateField HeaderText="ItemNo" >
        <ItemTemplate>
          <asp:Label ID="lblItemNo" runat="server"  Text='<%# Eval("ItemNo")%>'></asp:Label>
        </ItemTemplate>
     </asp:TemplateField>
        <asp:TemplateField HeaderText="ComboProdCode" >
        <ItemTemplate>
          <asp:Label ID="lblComboProdCode" runat="server"  Text='<%# Eval("ComboProdCode")%>'></asp:Label>
        </ItemTemplate>
     </asp:TemplateField>
      <asp:TemplateField HeaderText="Week" >
            <ItemTemplate>
              <%# Eval("Week")%>
            </ItemTemplate>
         </asp:TemplateField>
      <asp:TemplateField HeaderText="Year" >
        <ItemTemplate>
          <%# Eval("Year")%>
        </ItemTemplate>
     </asp:TemplateField>
     <asp:TemplateField HeaderText="ShipStatus" >
        <ItemTemplate>
          <%# Eval("ShipStatus")%>
        </ItemTemplate>
     </asp:TemplateField>
        <asp:TemplateField HeaderText="IRID" >
        <ItemTemplate>
          <%# Eval("IRID")%>
        </ItemTemplate>
     </asp:TemplateField>
        <asp:TemplateField HeaderText="IRName" >
        <ItemTemplate>
          <%# Eval("IRName")%>
        </ItemTemplate>
     </asp:TemplateField>  
     <asp:TemplateField HeaderText="SiteCore number" >
            <ItemTemplate>
                <asp:Label ID="lblSiteCoreNum" runat="server"  Text='<%# Eval("SiteCoreNum")%>'></asp:Label>
            </ItemTemplate>
        </asp:TemplateField>         
      </Columns>
   </asp:GridView>   
   <asp:Label ID="lblMsg" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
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

