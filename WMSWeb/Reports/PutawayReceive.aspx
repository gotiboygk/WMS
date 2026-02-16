<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="PutawayReceive.aspx.cs" Inherits="QI.UI.Admin.Admin_Putaway_receive_list" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section1">Putaway List</div>
    <p></p>
    <div class="repHeader">
        <asp:Repeater ID="rptHeader" runat="server" DataSourceID="objOrderHeader">
             <ItemTemplate>
                    <table style="border-collapse:collapse;"  cellpadding="4" cellspacing="4" border="0" width="100%" >
                      <tr>
                        <td >
                          <strong>Incoming Shipment : <font ><%# Eval("QNDBOrderNo") %>  </font> </strong>
                        </td>
                         <td >
                          <strong>Trans ID : <font ><%# Eval("OrderNo") %>  </font> </strong>
                        </td>
                      </tr>
                      <tr>
                        <td colspan="2">
                          <strong>Supplier :</strong>  <%# Convert.ToInt32(Eval("SubOrderType"))==Convert.ToInt32(QI.SubOrderType.StockTransferIn) ?  Eval("WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText") : Eval("SupplierBySupplierID.DefaultLookUpText") %>
                        </td>
                      </tr>
                      <tr>
                        <td width="50%">
                          <strong>Receive Date : </strong> <%# Eval("OrderDate", "{0:d}") %> 
                        </td>
                        <td >
                          <strong>Document Ref. : </strong> <%# Eval("DocumentReference")%> 
                        </td>
                      </tr>
                      <tr>
                        <td width="50%">
                          <strong>External Ref. :</strong>  <%# Eval("ExternalReference") %> 
                        </td>
                        <td >
                          <strong>Air Way Bill No. : </strong> <%# Eval("ForwardOrderRef")%> 
                        </td>
                      </tr>
                    </table>           
                </ItemTemplate>  
         </asp:Repeater>
         
         <p></p>
    
    <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" 
          AutoGenerateColumns="False" DataSourceID="objOrderLine" 
          BorderWidth="1px" CellPadding="0" CellSpacing="0"
          onrowdatabound="gvwOrderLine_RowDataBound" Width="100%" >
          <RowStyle  Height="50px" HorizontalAlign="center" />
          <Columns>             
        <asp:TemplateField  HeaderText="Product" SortExpression="SubProductSupplimentID">
         <ItemStyle HorizontalAlign="Left" />
        <ItemTemplate>          
           &nbsp; <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>       
        </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField   HeaderText="Product Code" >
          <ItemTemplate>
             <%#Eval("ProductSupplimentBySubProductSupplimentID.ProductID")%>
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
<strong>No Unloaded Goods to show.</strong>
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
        SelectMethod="GetOrderLinesHeaderIDStatus"
        SelectCountMethod="GetOrderLinesHeaderIDStatusCount"  
        TypeName="QI.BLL.WMS.OrderLine" >
       <SelectParameters>
         <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" />    
          <asp:Parameter DefaultValue="Received" Name="status" Type="String" />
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