<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="PrintPicklist.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_Picklist" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section1">Goods Picklist</div><p></p><asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" 
          AutoGenerateColumns="False" DataSourceID="objOrderLine" 
          BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwOrderLine_RowCreated" 
          OnRowCommand="gvwOrderLine_RowCommand"
          OnDataBound="gvwOrderLine_DataBound"
          onselectedindexchanged="gvwOrderLine_SelectedIndexChanged" onrowdatabound="gvwOrderLine_RowDataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Order No" >
               <ItemTemplate>
                <%# Eval("OrderHeaderByOrderHeaderID.OrderNo")%>
               </ItemTemplate>
             </asp:TemplateField>
             <asp:TemplateField  HeaderText="Ship No" SortExpression="Quantity" ><ItemTemplate>
                   <%# Eval("BatchNo") %>
                </ItemTemplate>
                </asp:TemplateField> 
                <asp:TemplateField  HeaderText="Product" SortExpression="SubProductSupplimentID"><ItemTemplate>
                    <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                   <asp:HiddenField ID="hdnProdID" Value='<%# Eval("SubProductSupplimentID") %>' runat="server" />
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Qty" SortExpression="Quantity" ><ItemTemplate>
               <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server" ></asp:Label>
                            
            </ItemTemplate>
            </asp:TemplateField>
<asp:TemplateField  HeaderText=" combo Prod" SortExpression="ProductSupplimentID"><ItemTemplate>
                    <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Item No" SortExpression="Quantity" ><ItemTemplate>
                    <%# Eval("PutAwayQuantity") %>
                
</ItemTemplate>
</asp:TemplateField>

<asp:TemplateField  HeaderText="UOM" SortExpression="SUOM"><ItemTemplate>
                    <%#Eval("UnitOfMeasureBySUOM.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Location" SortExpression="Status" >
<ItemTemplate>
   
 </ItemTemplate>
 </asp:TemplateField>
</Columns>
<EmptyDataTemplate>
<strong>No Picking Goods to show.</strong>
</EmptyDataTemplate>
</asp:GridView> <asp:ObjectDataSource ID="objOrderLine" runat="server" 
        SelectMethod="GetOrderLines"
        SelectCountMethod="GetOrderLinesCount"  
        TypeName="QI.BLL.WMS.OrderLine" >
       <SelectParameters>
         <asp:Parameter Name="status" Type="String" DefaultValue="Packing" />
         <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />          
     </SelectParameters>   
    </asp:ObjectDataSource> <br /><div id="divNonprint">
    <asp:Button ID="btnPrint" OnClientClick="javascript:printme();"  ToolTip="Print Pick List"  Text="Print Picklist" CssClass="xTextBox" runat="server"/>&nbsp; </div>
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