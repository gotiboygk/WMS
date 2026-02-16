<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="UnloadSheet.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_UnloadSheet" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section1">Unloaded List</div>
<p>  
</p>
<div id="divNonprint">
    <asp:Button ID="btnPrint" OnClientClick="javascript:printme();"  ToolTip="Unloaded Goods list"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp;
        &nbsp;
     <asp:Button id="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox" runat="server" 
           ToolTip="Export to Excel" onclick="btnExport_Click"  />
 </div>
 <p></p>
<asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" 
          AutoGenerateColumns="False" DataSourceID="objOrderLine" 
          BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwOrderLine_RowCreated" 
          OnRowCommand="gvwOrderLine_RowCommand"
          OnDataBound="gvwOrderLine_DataBound" onrowdatabound="gvwOrderLine_RowDataBound">
          <Columns>
             <asp:TemplateField  HeaderText="PO No." ><ItemTemplate>
                    <%#Eval("OrderHeaderByOrderHeaderID.OrderNo")%>
                
</ItemTemplate>
</asp:TemplateField> 
<asp:TemplateField  HeaderText="Receive Date" >
 <ItemTemplate>
    <%#Eval("OrderHeaderByOrderHeaderID.OrderDate","{0:d}")%>                
</ItemTemplate>
</asp:TemplateField> 
 <asp:TemplateField  HeaderText="Doc No" >
 <ItemTemplate>
      <%#Eval("OrderHeaderByOrderHeaderID.DocumentReference")%>                
</ItemTemplate>
</asp:TemplateField>
 <asp:TemplateField  HeaderText="Extn Ref No" >
 <ItemTemplate>
      <%#Eval("OrderHeaderByOrderHeaderID.ExternalReference")%>                
</ItemTemplate>
</asp:TemplateField> 
 <asp:TemplateField  HeaderText="AWB No" >
 <ItemTemplate>
      <%#Eval("OrderHeaderByOrderHeaderID.ForwardOrderRef")%>                
</ItemTemplate>
</asp:TemplateField> 
<asp:TemplateField  HeaderText="Product" SortExpression="ProductSupplimentID"><ItemTemplate>
    <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>     
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Product Code" SortExpression="ProductSupplimentID"><ItemTemplate>
    <%#Eval("ProductSupplimentByProductSupplimentID.ProductID")%>     
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Qty" SortExpression="Quantity" ><ItemTemplate>
  <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server" ></asp:Label>
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Sub Product" SortExpression="SubProductSupplimentID"><ItemTemplate>
   <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>      
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Sub ProductCode" SortExpression="SubProductSupplimentID"><ItemTemplate>
   <%#Eval("ProductSupplimentBySubProductSupplimentID.ProductID")%>      
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Sub prod Qty" SortExpression="Quantity" >
<ItemStyle HorizontalAlign="center" />
<ItemTemplate>
                    <%# Eval("SubQuantity") %>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="UOM">
 <ItemTemplate>
    <%#Eval("UnitOfMeasureBySUOM.DefaultLookUpText")%>
 </ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Status" SortExpression="Status" >
<ItemTemplate>
   <%# Eval("Status") %>
 </ItemTemplate>
 </asp:TemplateField>
</Columns>
<EmptyDataTemplate>
<strong>No Goods to show.</strong>
</EmptyDataTemplate>
</asp:GridView> 
 <br />
 <asp:ObjectDataSource ID="objOrderLine" runat="server" 
        SelectMethod="GetOrderLines"
        SelectCountMethod="GetOrderLinesCount"  
        TypeName="QI.BLL.WMS.OrderLine" >
       <SelectParameters>        
         <asp:Parameter Name="status" Type="String" DefaultValue="Unloaded" />
         <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />          
     </SelectParameters>   
    </asp:ObjectDataSource>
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