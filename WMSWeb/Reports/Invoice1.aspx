<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Invoice1.aspx.cs" Inherits="QI.UI.Admin.Outgoing_Invoice1" %>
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
                        <td colspan="2" align="center">
                           <span style="font-size:x-large;font-weight:bold;"><asp:Literal ID="ltlWarehouse" runat="server"></asp:Literal></span><br />
                            <asp:Literal ID="ltlAddress" runat="server"></asp:Literal> <br /><hr style="border:solid 0.5pt black;" />
                        </td>
                      </tr>
                      <tr>
                        <td colspan="2" style="text-align:right;padding-right:3%">
                         <strong> <span><u>INVOICE</u></span></strong>
                        </td>                        
                      </tr>
                      <tr style="height:30px">
                        <td colspan="2">&nbsp;</td>
                      </tr>
                      <tr>
                        <td colspan="2">
                          <table cellpadding="0" cellspacing="0" border="0" width="100%" >
                            <tr>
                              <td>
                                 <div runat="server" id="divquex" >
                            <asp:Image runat="server" ID="imgquex" ImageUrl="../Images/quex.png"  border="0" alt="logo" />
                            </div>  
                            </td>
                              <td>
                                <table cellpadding="0" cellspacing="0" border="0" width="100%" >
                                   <tr>
                                        <td style="text-align:right; width:95%">
                                          <strong>Invoice No : </strong> 
                                        </td>
                                        <td>
                                          <%# Eval("OrderHeaderByOrderHeaderID.QNDBOrderNo")%> 
                                        </td>
                                      </tr>
                                      <tr>
                                         <td style="text-align:right">
                                           <strong>Invoice Date : </strong> 
                                        </td>
                                        <td>
                                            <%# Eval("OrderHeaderByOrderHeaderID.OrderDate", "{0:d}")%> 
                                        </td>
                                      </tr>
                                      <tr>
                                        <td style="text-align:right">
                                          <strong>ShipNo : </strong>
                                        </td>
                                        <td>
                                           <%# Eval("ShipNo")%> 
                                        </td>
                                      </tr>
                                      <tr>
                                        <td style="text-align:right">
                                         <strong>Document Ref. : </strong>
                                        </td>
                                        <td>
                                           <%# Eval("OrderHeaderByOrderHeaderID.DocumentReference")%> 
                                        </td>
                                      </tr>
                                      <tr>
                                        <td style="text-align:right">
                                          <strong>Air Way Bill No. : </strong>
                                        </td>
                                        <td>
                                          <%# Eval("OrderHeaderByOrderHeaderID.ForwardOrderRef")%> 
                                        </td>                        
                                      </tr>
                                </table>
                              </td>
                            </tr>
                          </table>                          
                        </td>
                      </tr>
                      
                      <tr style="height:30px">
                        <td colspan="2">&nbsp;</td>
                      </tr>
                      <tr>
                        <td colspan="2">
                          <table cellpadding="0" cellspacing="0" border="0" >
                           <tr valign="top">
                             <td>
                               <strong>Customer :</strong>&nbsp;
                             </td>
                             <td>
                               <%# Convert.ToInt32(Eval("OrderHeaderByOrderHeaderID.SubOrderType")) == Convert.ToInt32(QI.SubOrderType.StockTransferOut) ? Eval("OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText").ToString() + "<br />" : ""%> 
                               <div> <%# System.Web.HttpUtility.HtmlDecode(Eval("OrderHeaderByOrderHeaderID.Address", "{0:d}"))%> </div>
                             </td>
                           </tr>                          
                         </table>
                        </td>
                      </tr>  
                      <tr style="height:40px">
                        <td colspan="2">&nbsp;</td>
                      </tr>
                       <tr>
                        <td colspan="2">
                             <table cellpadding='4' cellspacing='0' width='100%' border='1' style='border-collapse:collapse;'>
                               <tr style="font-weight:bold;text-align:center;">
                                   <td style="width:5%">SNo.</td>
                                   <td  style="width:25%">Product</td>
                                   <td  style="width:10%">Value<br />(USD)</td>
                                   <td  style="width:10%">Shipping & Handling<br /> Cost (USD)</td>
                                   <td  style="width:10%">Insurance<br />(USD))</td>
                                   <td  style="width:10%">Country of<br />Origin</td>
                                   <td  style="width:10%">Retail Price<br />(USD)</td>
                                   <td  style="width:10%">Quantity</td>
                                   <td  style="width:10%">Total CIF<br />(USD)</td>
                               </tr>
                               <tr>
                                 <td style="text-align:center">1</td>
                                 <td style="text-align:left">
                                   <%# Eval("ProductSupplimentBySubProductSupplimentID.ProductName")%> ( <%# Eval("ProductSupplimentBySubProductSupplimentID.ProductID")%>)
                                 </td>
                                 <td style="text-align:right">
                                   <%# Eval("ProductSupplimentBySubProductSupplimentID.Price", "{0:f2}")%>
                                 </td>
                                 <td style="text-align:right">
                                   0.00&nbsp;
                                 </td>
                                 <td style="text-align:right">
                                   0.00&nbsp;
                                 </td>
                                 <td style="text-align:right">
                                   <asp:Literal runat="server" ID="Literal1" >0.00</asp:Literal>&nbsp;
                                 </td>
                                 <td style="text-align:right">
                                   <%# Eval("ProductSupplimentBySubProductSupplimentID.Price", "{0:f2}")%>&nbsp;
                                 </td>
                                 <td style="text-align:center">
                                    <%# Eval("SubQuantity")%>
                                 </td>
                                 <td style="text-align:right">
                                   <%# String.Format("{0:f2}", Convert.ToDecimal(Eval("SubQuantity")) * Convert.ToDecimal(Eval("ProductSupplimentBySubProductSupplimentID.Price")))%>
                                 </td>
                               </tr>
                             </table>
                             <div style="text-align:right;">
                               <strong><u><%# String.Format("{0:f2}", Convert.ToDecimal(Eval("SubQuantity")) * Convert.ToDecimal(Eval("ProductSupplimentBySubProductSupplimentID.Price")))%></u></strong>&nbsp;&nbsp;
                             </div>                            
                        </td>
                      </tr> 
                       <tr style="height:20px">
                        <td colspan="2">&nbsp;</td>
                      </tr>
                       <tr >
                        <td colspan="2">&nbsp;
                          Total Pcs : <%# Eval("SubQuantity")%> 
                        </td>
                      </tr>
                       <tr >
                        <td colspan="2">&nbsp;
                         Total Weight :  <asp:Literal ID="ltlWeight" runat="server"></asp:Literal> Kg(s)
                        </td>
                      </tr>
                       <tr >
                        <td colspan="2">&nbsp;
                         Total Value CIF(USD) : <%# String.Format("{0:f2}", Convert.ToDecimal(Eval("SubQuantity")) * Convert.ToDecimal(Eval("ProductSupplimentBySubProductSupplimentID.Price")))%>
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
  <asp:GridView ID="gvwResult" runat="server" >
       </asp:GridView> 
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