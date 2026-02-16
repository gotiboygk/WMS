<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="UnloadList.aspx.cs" Inherits="QI.UI.Admin.Admin_Unload_list" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section1">Unload List</div><div class="repHeader"><p></p>
<script language="javascript">
		 function AddTHEAD(){
		     var table = document.getElementById("ctl00_MainContent_gvwInventory"); 
		     if(table != null)  {
		        var table1 = document.getElementById("tblHeader"); 
		         var head = document.createElement("THEAD");
		         head.style.display = "table-header-group";
		         head.appendChild(table1.rows[0]);
		         table.insertBefore(head, table.childNodes[0]); 
		       }
		    }
		    
		    window.onload = function() { AddTHEAD()};
		</script>
<table cellpadding="0" id="tblHeader"  cellspacing="0" width="100%" border="0" ><tr><td><asp:Repeater ID="rptHeader" runat="server" DataSourceID="objOrderHeader">
             <ItemTemplate>
                    <table style="border-collapse:collapse;"  cellpadding="4" cellspacing="4" border="0" width="100%" >
                      <tr>
                       <td >
                           <strong>Trans No : <font size="4px" ><%# Eval("OrderNo") %>  </font> </strong>
                        </td>
                        <td colspan="2">
                           <strong>Incoming Shipment :</strong>    <font size="4px" ><%# Eval("QNDBOrderNo") %>  </font>                        
                        </td>
                      </tr>
                      <tr>
                        <td colspan="2">
                          <strong>Supplier :  </strong> <%# Convert.ToInt32(Eval("SubOrderType"))==Convert.ToInt32(QI.SubOrderType.StockTransferIn) ?  Eval("WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText") : Eval("SupplierBySupplierID.DefaultLookUpText") %>
                        </td>
                      </tr>
                      <tr>
                        <td width="50%">
                          <strong>Receive Date :</strong>  <%# Eval("OrderDate", "{0:d}") %> 
                        </td>
                        <td >
                          <strong>Document Ref. :</strong>  <%# Eval("DocumentReference")%> 
                        </td>
                      </tr>
                      <tr>
                        <td width="50%">
                          <strong>External Ref. :</strong>  <%# Eval("ExternalReference") %> 
                        </td>
                        <td >
                          <strong>Air Way Bill No. : </strong>  <%# Eval("ForwardOrderRef")%>
                        </td>
                      </tr>
                    </table>           
                </ItemTemplate>  
         </asp:Repeater> <p></p><table cellpadding="0" style="border-collapse:collapse;" 
         cellspacing="0" border="1" width="100%" height="150" ><tr><td  valign="top">&nbsp;&nbsp; <strong>Comments :</strong> </td></tr></table><p></p><table cellpadding="0" style="border-collapse:collapse;"  cellspacing="0" height="30px" border="1" 
           width="100%" ><tr><td width="60%">&nbsp;<strong>Checked By :</strong> </td><td >&nbsp;<strong>Checked Date :</strong> </td></tr></table><p></p></td><br /></tr></table>
           
           <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" 
          AutoGenerateColumns="False" DataSourceID="objOrderLine"  ShowHeader="false"
          BorderWidth="1px" CellPadding="0" CellSpacing="0" Width="100%" 
          onrowdatabound="gvwOrderLine_RowDataBound" onrowcreated="gvwOrderLine_RowCreated" >
          <RowStyle VerticalAlign="top"   />
          <Columns>
               <asp:TemplateField  HeaderText="Product" SortExpression="ProductSupplimentID">
                <ItemTemplate>
                  <table cellpadding="4"  cellspacing="4" height="50px" border="0" width="100%">
                     <tr>
                       <td>
                          <%# Container.DataItemIndex + 1 %>
                       </td>
                       <td colspan="2">
                          <strong>
                             <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%> 
                          </strong>
                       </td>
                       <td>
                          <strong>
                            <asp:Label ID="lblSubQuantity" runat="server" ></asp:Label> 
                          </strong>
                       </td>
                     </tr>
                     <tr>
                       <td width="10%">
                       &nbsp;
                       </td>
                       <td  width="15%">
                         &nbsp;
                       </td>
                       <td width="35%">
                         <strong> Article/Item : <%#Eval("ProductSupplimentBySubProductSupplimentID.ProductID")%> </strong>       
                       </td>
                       <td width="40%" >
                         Target Location : <asp:Label ID="lblTargetLocation" runat="server" ></asp:Label>
                       </td>
                     </tr>
                     <tr>
                       <td>
                         &nbsp;
                       </td>
                       <td>
                        &nbsp;
                       </td>
                       <td>
                       BarCode Label :
                          <%# String.Format("{0:000000000000}", Convert.ToInt32(Eval("OrderLineID")))%>                          
                       </td>
                       <td>
                        Storage Location : ____________________
                       </td>
                     </tr>
                  </table>
                </ItemTemplate>
                </asp:TemplateField>

</Columns>
<EmptyDataTemplate>
<strong>No Unloaded Goods to show.</strong>
</EmptyDataTemplate>
</asp:GridView> <asp:ObjectDataSource ID="objOrderLine" runat="server" 
        SelectMethod="GetOrderLinesOrderHeaderID"
        SelectCountMethod="GetOrderLinesOrderHeaderIDCount"  
        TypeName="QI.BLL.WMS.OrderLine" >
       <SelectParameters>
         <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" />         
     </SelectParameters>   
    </asp:ObjectDataSource> <asp:ObjectDataSource ID="objOrderHeader" runat="server" 
            SelectMethod="GetOrderHeaderByID"  
            TypeName="QI.BLL.WMS.OrderHeader" > 
         <SelectParameters>
           <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" Type="Int64" />
         </SelectParameters>       
        </asp:ObjectDataSource> <p></p>
<hr />
<div align="center"><strong>** End of Document, Please sign on 1st page and return to Logistics ** </strong></div>
<hr />
</div><div id="divNonprint"><asp:Button ID="btnPrint" OnClientClick="javascript:printme();"  ToolTip="Received Goods List"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp; &nbsp; </div>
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