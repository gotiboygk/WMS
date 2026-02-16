<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="PutawayListIncoming.aspx.cs" Inherits="QI.UI.Admin.Admin_Print_LMID_putaway_incoming" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section1">Putaway List</div>
    <p></p>
    
    <script language="javascript">
		 function AddTHEAD(){
		     var table = document.getElementById("ctl00_MainContent_gvwOrderLine"); 
		     if(table != null)  {
		         var head = document.createElement("THEAD");
		         head.style.display = "table-header-group";
		         head.appendChild(table.rows[0]);
		         table.insertBefore(head, table.childNodes[0]); 
		       }
		    }
		    
		    window.onload = function() { AddTHEAD()};
		</script>
		
   
    
    <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="LMID" 
          AutoGenerateColumns="False" 
          BorderWidth="1px" CellPadding="0" CellSpacing="0"
          onrowdatabound="gvwOrderLine_RowDataBound" Width="100%" onrowcreated="gvwOrderLine_RowCreated" >
          <RowStyle  Height="50px" HorizontalAlign="center" />
          <Columns>             
        <asp:TemplateField  HeaderText="Product" SortExpression="SubProductSupplimentID">
         <ItemStyle HorizontalAlign="Left" />
        <ItemTemplate>          
           &nbsp; <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>       
        </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField   HeaderText="Product Code" >
          <ItemTemplate>
             <%#Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
          </ItemTemplate>
        </asp:TemplateField>
       <asp:TemplateField   HeaderText="Batch No" >
          <ItemTemplate>
             <%#Eval("BatchNo")%>
          </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField   HeaderText="Lot No" >
          <ItemTemplate>
             <%#Eval("LotNo")%>
          </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Location"  SortExpression="Status" >
        <ItemTemplate >
            <strong>
              <asp:Label ID="lblLocation" runat="server" ></asp:Label>
            </strong>           
         </ItemTemplate>
         </asp:TemplateField>
       <asp:TemplateField HeaderText="Qty">
         <ItemTemplate>
        
         </ItemTemplate>
       </asp:TemplateField>
       <asp:TemplateField HeaderText="S. Type">
         <ItemTemplate> 
            <asp:Label ID="lblStorageType" runat="server" >-</asp:Label>
         </ItemTemplate>
       </asp:TemplateField>
</Columns>
<EmptyDataTemplate>
<strong>No Putaway Goods to show.</strong>
</EmptyDataTemplate>
</asp:GridView> 
<br />
<div align="center">
  <asp:Label ID="lblTotal" runat="server" ></asp:Label>
</div>
<hr />
<br />
<strong>Printed: </strong><%= DateTime.Now.ToString() %>

<asp:ObjectDataSource ID="objOrderLine" runat="server" 
        SelectMethod="GetOrderLines"
        SelectCountMethod="GetOrderLinesCount"  
        TypeName="QI.BLL.WMS.OrderLine" >
       <SelectParameters>
         <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" />    
          <asp:Parameter DefaultValue="Putaw" Name="status" Type="String" />
           <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />     
     </SelectParameters>   
    </asp:ObjectDataSource>
    
     <asp:ObjectDataSource ID="objOrderHeader" runat="server" 
            SelectMethod="GetOrderHeaderByID"  
            TypeName="QI.BLL.WMS.OrderHeader" > 
         <SelectParameters>
           <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" Type="Int64" />          
         </SelectParameters>       
        </asp:ObjectDataSource> 
   
   <p></p>
  </div>
  <div id="divNonprint">
    <asp:Button ID="btnPrint" OnClientClick="javascript:printme();"  ToolTip="Received Goods List"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp;
        &nbsp;      
 </div>
 
    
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