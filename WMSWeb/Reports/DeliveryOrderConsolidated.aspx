<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="DeliveryOrderConsolidated.aspx.cs" Inherits="QI.UI.Admin.Outgoing_DeliveryOrderConsolidated" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">    
    <div id="divNonprint">
    <div class="Section">Delivery Order</div>    
      <asp:DropDownList ID = "ddlCourier"
                      DataSourceID="objCourier"
                      DataTextField="Fullname"
                      DataValueField="ID"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                     AppendDataBoundItems="true" >
                      <asp:ListItem Value="">All Couriers</asp:ListItem>
    </asp:DropDownList> 
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender4" runat="server" TargetControlID="ddlCourier" />    
    <asp:ObjectDataSource ID="objCourier" runat="server" 
        SelectMethod="GetCouriers"
        TypeName="QI.BLL.Inventory.Courier">
    </asp:ObjectDataSource>        
        &nbsp; Process No <asp:TextBox ID="txtBatch" CssClass="xTextBox" runat="server"></asp:TextBox>   
        &nbsp;        
<asp:Button ID="btnSearch" CssClass="xTextBox"  OnClick="btnSearch_Click" runat="server" Text="Search" />
<asp:Button ID="Button1" OnClientClick="javascript:return printme();"  ToolTip="Print Invoice"  Width="60" Text="Print" 
  CssClass="xTextBox" runat="server"/>
   
</div><p></p>
<div class="repHeader">
       <table cellpadding="0" cellspacing="0" border="1" width="100%" style="border-collapse:collapse;">
         <tr>
            <td rowspan="3" align="left">
                <div runat="server" id="divquex" >
                            <asp:Image runat="server" ID="imgquex" ImageUrl="../Images/quex.png"  border="0" alt="logo" />
                            </div>                             
            </td>
           <td rowspan="3" style="text-align:center;">
              <h1>DELIVERY ORDER</h1>
            </td>
            <td  style="height:20px;padding-left:3px;">
            <strong  style="padding-left:3px;">Courier</strong> 
            </td>
            <td style="padding-left:3px;">
               <%= ddlCourier.SelectedValue  %>
            </td>
          </tr>
          <tr>
              <td >
               <strong style="padding-left:3px;"> Date : </strong>
              </td>        
              <td style="padding-left:3px;">
                 <%= QI.Globals.GetDate().ToString("d") %>
              </td>
          </tr>
          <tr>
             <td >
              <strong style="padding-left:3px;">D/O :   </strong> </td>
             <td style="padding-left:3px;"> 
                 <asp:Literal ID="ltlInv" runat="server"></asp:Literal>
              </td>
          </tr>          
       </table>
            <p></p>
            <table cellpadding='0' cellspacing='0' width='100%' border='1px' style='border-collapse:collapse;'>
                               <tr style="text-align:center;">
                                <td colspan="5"><strong> PRODUCTS</strong></td>
                                
                                <td colspan="3"><strong>PACKING MATERIAL</strong></td>
                               </tr>
                               <tr style='font-weight:bold;text-align:center;height:20px;'>
                                   <td style='width:5%'> No.</td>
                                   <td  style='width:10%'>Product Code</td>
                                   <td style='width:8%'>Custom Lot No</td>
                                   <td style='width:25%'>Description</td>                                   
                                   <td  style='width:8%; border-right-style:solid;'>Qty</td>
                                   <td style='width:15%;text-align:center;' colspan="2">Custom Lot</td>
                                   <td  style='width:8%'>Qty</td>
                               </tr>
                               <asp:Repeater ID="rptSub" runat="server"  onitemdatabound="rptSub_ItemDataBound" >
                                 <ItemTemplate>
                                     <tr style="text-align:center" >
                                         <td style="text-align:center"><%# Container.ItemIndex +1 %></td>
                                         <td style="text-align:left">
                                            <%# Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
                                         </td>
                                          <td >
                                           <%# Eval("LotNo")%>
                                         </td>
                                         <td>
                                            <%# Eval("ProductSupplimentByProductSupplimentID.ProductName")%>
                                         </td>
                                       
                                         <td style="text-align:center; border-right-style:solid;">
                                            <%# Eval("UpdatedBy")%>
                                         </td>                                         
                                         <td style="text-align:center" nowrap="nowrap">
                                           &nbsp;
                                         </td>
                                         <td style="text-align:center">
                                           &nbsp;
                                         </td>
                                         <td style="text-align:center">
                                           &nbsp;
                                         </td>
                                       </tr>                               
                                 </ItemTemplate>
                                 <FooterTemplate>
                                   <tr style="text-align:center;">
                                      <td colspan="4"></td>
                                      <td><strong><asp:Literal ID="ltlTotal" runat="server"></asp:Literal></strong></td>                                      
                                      <td></td>
                                      <td>&nbsp;</td>
                                   </tr>
                                   <tr style="height:20px;">
                                    <td colspan="1"></td>
                                    <td style="text-align:center;"><u>REMARKS :</u> </td>
                                    <td colspan="6">&nbsp;
                                      Send to International (<asp:Literal ID="ltlTotal1" runat="server"></asp:Literal> packages)                             					
                                    </td>
                                   </tr>
                                 </FooterTemplate>
                               </asp:Repeater>
                             </table>                               
   <p></p>
   <table cellpadding="0" style="text-align:center;" cellspacing="0" border="0" width="100%">
     <tr>
       <td style="text-align:left;">
       
           
           <table cellpadding="0" style="text-align:center;border-collapse:collapse;" cellspacing="0" border="1" width="400px">
             <tr>
               <td colspan="4">TYPE OF SHIPMENT</td>
             </tr>
             <tr>
               <td style="width:25%">
               INDIVIDUAL
               </td>
               <td style="width:25%">
               &nbsp;
               </td>
               <td style="width:25%">
               BULK
               </td>
               <td style="width:25%">
               &nbsp;
               </td>
             </tr>
             <tr>
               <td>
               UPS
               </td>
               <td>
               &nbsp;
               </td>
               <td>
               AVANTI(DHL)
               </td>
               <td>
               &nbsp;
               </td>
             </tr>
             <tr>
               <td>
               NSG
               </td>
               <td>
               &nbsp;
               </td>
               <td>
               NSG
               </td>
               <td>
               &nbsp;
               </td>
             </tr>
           </table>
           </td>
       <td>
            <table cellpadding="0" style="text-align:center;" cellspacing="0" border="0" width="600">
              <tr style="height:60px;vertical-align:top;">
                <td>
                 ISSUED BY
                </td>
                <td>&nbsp;</td>
                <td>
                 VERIFIED BY
                </td>
                <td>&nbsp;</td>
                <td>
                 RECEIVED BY
                </td>
              </tr>
              <tr style="height:60px;vertical-align:bottom;">
                <td>
                  <hr style="border:0;width:50%" />
                  SIGN & NAME
                </td>
                <td>&nbsp;</td>
                <td>
                  <hr style="border:0;width:50%" />
                  SIGN & NAME
                </td>
                <td>&nbsp;</td>
                <td>
                  <hr style="border:0;width:50%" />
                  SIGN & NAME
                </td>
              </tr>
            </table>    
       </td>
     </tr>
   </table>
                      
   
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