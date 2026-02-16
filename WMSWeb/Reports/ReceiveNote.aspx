<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ReceiveNote.aspx.cs" Inherits="QI.UI.Admin.Admin_Receive_note" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section1">Receive Note</div>
    <div id="divNonprint">
    
     Transaction No <asp:TextBox ID="txtTransaction" CssClass="xTextBox" runat="server" ></asp:TextBox> &nbsp;
        
              <asp:RequiredFieldValidator ID="rfvProduct" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtTransaction" Display="None" ErrorMessage="Select enter Transaction No." runat="server" />
             <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProduct"  TargetControlID="rfvProduct" HighlightCssClass="xError" />
           
           
      <asp:Button id="btnGo" Text="Search" CausesValidation="true" CssClass="xTextBox"
      runat="server" ToolTip="Search Receive Note" onclick="btnGo_Click" /> 
            
    <asp:Button ID="btnPrint" OnClientClick="javascript:printme();"  ToolTip="Received Goods List"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp;
        &nbsp;
 </div>
    <p></p>
    <div class="repHeader">
        <asp:Repeater ID="rptHeader" runat="server" EnableViewState="true" DataSourceID="objOrderHeader">
             <ItemTemplate>
                    <table style="border-collapse:collapse;"  cellpadding="4" cellspacing="4" border="0" width="100%" >
                      <tr>
                        <td >
                          <strong>Incoming Shipment : <font ><%# Eval("QNDBOrderNo") %>  </font> </strong>
                        </td>                     
                        <td >
                          <strong>Trans No : <font ><%# Eval("OrderNo") %>  </font> </strong>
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
          AutoGenerateColumns="False" 
          BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="100%"
          onrowdatabound="gvwOrderLine_RowDataBound" >
          <RowStyle Height="50px"  />
          <Columns>
             <asp:TemplateField HeaderText="SNo" >              
             <ItemStyle HorizontalAlign="center" />
               <ItemTemplate>
                     <%# Container.DataItemIndex + 1 %>
                </ItemTemplate>
            </asp:TemplateField>

<asp:TemplateField  SortExpression="SubProductSupplimentID">
<HeaderStyle HorizontalAlign="Left" />
<HeaderTemplate>
 <strong>Article/Item</strong>
</HeaderTemplate>
<ItemTemplate>
   <table height="50" cellpadding="4" cellspacing="0" border="0" width="100%">
     <tr>
       <td  width="50%">
         <strong>  <%#Eval("ProductSupplimentBySubProductSupplimentID.ProductID")%> </strong> <br /><br />
           <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>   <br /><br />
           <%# String.Format("{0:000000000000}", Convert.ToInt32(Eval("OrderLineID")))%>  
       </td>
       <td >
          <table cellpadding="0" cellspacing="0" border="0" width="100%">
            <tr>
              <td>
                 <asp:Literal runat="server" ID="ltlAdvised" ></asp:Literal>
              </td>
            </tr>
            <tr>
              <td>
                 <hr />
              </td>
            </tr>
            <tr>
              <td>
               <asp:Literal runat="server" ID="ltlReceived" ></asp:Literal>
              </td>
            </tr>
          </table>
       </td>
     </tr>
   </table>  
</ItemTemplate>
</asp:TemplateField>
</Columns>
<EmptyDataTemplate>
<strong>No Unloaded Goods to show.</strong>
</EmptyDataTemplate>
</asp:GridView> 
<asp:Label ID="lblInvalidNo" runat="server" ForeColor="Red"></asp:Label>
    
     <asp:ObjectDataSource ID="objOrderHeader" runat="server" 
            SelectMethod="GetOrderHeaderByID"  
            TypeName="QI.BLL.WMS.OrderHeader" > 
         <SelectParameters>
           <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" Type="Int64" />
         </SelectParameters>       
        </asp:ObjectDataSource> 
   
   <p></p>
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