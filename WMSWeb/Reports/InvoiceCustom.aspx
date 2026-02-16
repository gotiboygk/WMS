<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="InvoiceCustom.aspx.cs" Inherits="QI.UI.Admin.Outgoing_Invoice_Custom" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">    
    <div id="divNonprint">
    <div class="Section">Invoice</div>    
    Search by Ship No <asp:TextBox ID="txtSearch" CssClass="xTextBox" runat="server"></asp:TextBox> 
    <asp:RegularExpressionValidator   ValidationGroup="vShip" ID="revSearchShip" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtSearch" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSearchShip" TargetControlID="revSearchShip" HighlightCssClass="xError" />
    <asp:CompareValidator   ValidationGroup="vShip" ID="cvSearchShip" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSearch" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSearchShip" TargetControlID="cvSearchShip" HighlightCssClass="xError" />
           
     &nbsp; Process No <asp:TextBox ID="txtBatch" CssClass="xTextBox" runat="server"></asp:TextBox>   &nbsp;        
<asp:Button ID="btnSearch" CssClass="xTextBox"  OnClick="btnSearch_Click" runat="server" Text="Search" />
<asp:Button ID="Button1" OnClientClick="javascript:return printme();"  ToolTip="Print Invoice"  Width="60" Text="Print" 
  CssClass="xTextBox" runat="server"/>
  &nbsp;
  <asp:Button ID="btnExport"  ToolTip="Export to Excel" OnClick="btnExport_Click" Width="60" Text="Export" 
  CssClass="xTextBox" runat="server"/>
 <br />
  <br />
  <asp:FileUpload   CssClass="xTextBox" ID="fuExcel" runat="server" /> &nbsp;
  <asp:Button ID="btnBulk" CssClass="xTextBox"  Text="Upload Ship Nos" runat="server" onclick="btnBulk_Click"></asp:Button>
   &nbsp;<asp:Button ID="btnDownload" CssClass="xTextBox"  Text="Download Search Template" runat="server" onclick="btnDownload_Click"></asp:Button>

</div><p></p>
<div class="repHeader">
        <asp:Repeater ID="rptHeader" runat="server" 
            onitemdatabound="rptHeader_ItemDataBound" >
             <ItemTemplate>
                    <asp:Literal ID="ltlBreak" runat="server"></asp:Literal>
                      <tr>
                        <td colspan="2" align="left">
                            <div runat="server" id="divquex" >
                            <asp:Image runat="server" ID="imgquex" ImageUrl="../Images/quex.png"  border="0" alt="logo" />
                            </div>  
                            </td>
                      </tr>  
                      <tr style="height:20px">
                        <td colspan="2">&nbsp;</td>
                      </tr>   
                      <tr >
                        <td colspan="2">
                          <strong>Consigned To:</strong>
                        </td>
                      </tr>                 
                      <tr >
                        <td colspan="2">
                             <asp:Literal ID="ltlWarehouse" runat="server"></asp:Literal><br />
                             <asp:Literal ID="ltlAddress" runat="server"></asp:Literal> 
                        </td>
                      </tr> 
                      <tr style="height:20px">
                        <td colspan="2">&nbsp;</td>
                      </tr> 
                      <tr >
                        <td colspan="2">
                          <asp:Literal ID="ltlContactNo" runat="server"></asp:Literal>
                        </td>
                      </tr> 
                      <tr >
                        <td colspan="2">
                          <asp:Literal ID="ltlContactPerson" runat="server"></asp:Literal>
                        </td>
                      </tr> 
                      <tr style="height:30px">
                        <td colspan="2">&nbsp;</td>
                      </tr>
                      <tr>
                        <td colspan="2" style="text-align:center; font-size:14px;">
                         <strong>COMMERCIAL INVOICE</strong>
                        </td>
                      </tr>                                                               
                      <tr style="height:20px">
                        <td colspan="2">&nbsp;</td>
                      </tr> 
                      <tr>
                        <td colspan="2" style="text-align:left;">
                          <strong>AWB No :   </strong> <%# Eval("OrderHeaderByOrderHeaderID.ForwardOrderRef")%> 
                        </td>
                      </tr> 
                      <tr>
                        <td style="text-align:left;">
                          <strong>Invoice No :   </strong> <%# Eval("OrderHeaderByOrderHeaderID.OrderNo")%> 
                        </td>
                        <td style="text-align:right">
                           <strong>Date : </strong> <%# Eval("OrderHeaderByOrderHeaderID.OrderDate", "{0:d}")%> &nbsp;
                        </td>
                      </tr>
                      <tr style="height:20px">
                        <td colspan="2">&nbsp;</td>
                      </tr>
                      
                       <tr>
                        <td colspan="2">
                             <table cellpadding='4' cellspacing='0' width='100%' border='1' style='border-collapse:collapse;'>
                               <tr style='font-weight:bold;text-align:center;'>
                                   <td style='width:5%'>Item No.</td>
                                   <td  style='width:20%'>Product</td>
                                   <td style='width:10%'>M'sian Lot No</td>
                                   <td style='width:33%'>Description</td>
                                   <td  style='width:8%'>Quantity</td>
                                   <td  style='width:8%' nowrap='nowrap'>Pcs/Units</td>
                                   <td style='width:8%'>Unit price  @USD</td>
                                   <td  style='width:8%'>CIF USD</td>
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
                                         <td style="text-align:center">
                                            <%# Eval("UpdatedBy")%>
                                         </td>
                                         <td style="text-align:center" nowrap="nowrap">
                                           <%# Eval("UnitOfMeasureByUOM.DefaultLookUpText")%>
                                         </td>
                                         <td style="text-align:center">
                                           <%# Eval("ProductSupplimentByProductSupplimentID.Price", "{0:f2}")%>
                                         </td>
                                         <td style="text-align:center">
                                           <asp:Literal ID="ltlTotal" runat="server"></asp:Literal>
                                         </td>
                                       </tr>                               
                                 </ItemTemplate>
                               </asp:Repeater>
                              
                               <tr style="text-align:center">
                                 <td colspan="2"></td>
                                 <td></td>
                                 <td></td>
                                 <td><strong><%# Eval("SubQuantity")%></strong></td>
                                 <td></td>
                                 <td></td>
                                 <td><strong><asp:Literal ID="ltlTotal" runat="server"></asp:Literal></strong></td>
                               </tr>
                             </table>                                                       
                        </td>
                      </tr> 
                      <tr>
                        <tr>
                         <td style="height:20px;"></td>
                        </tr>
                      </tr>
                      <tr>
                        <td colspan="2">
                           Total Quantity : <%# Eval("SubQuantity")%>                           
                        </td>
                      </tr>
                       <tr>
                        <td colspan="2">
                           USD : <asp:Literal ID="ltlTotal1" runat="server"></asp:Literal> only
                        </td>
                      </tr>
                      <tr>
                        <td colspan="2" >
                          <br /><br /><br />
                        </td>
                      </tr>
                      <tr>
                        <td colspan="2" >
                          This is a computer generated invoice. No signature required.
                        </td>
                      </tr>
                    </table>
                </ItemTemplate>  
         </asp:Repeater>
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