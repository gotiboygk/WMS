<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="InvoiceLocal.aspx.cs" Inherits="QI.UI.Admin.Outgoing_Invoice" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">    
    <div id="divNonprint">
    <div class="Section">Invoice</div>    
    Search by Ship No <asp:TextBox ID="txtSearch" CssClass="xTextBox" runat="server"></asp:TextBox> 
    <asp:RegularExpressionValidator   ValidationGroup="vShip" ID="revSearchShip" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtSearch" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSearchShip" TargetControlID="revSearchShip" HighlightCssClass="xError" />
    <asp:CompareValidator   ValidationGroup="vShip" ID="cvSearchShip" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSearch" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSearchShip" TargetControlID="cvSearchShip" HighlightCssClass="xError" />
           
        &nbsp; Process No <asp:TextBox ID="txtBatch" CssClass="xTextBox" runat="server"></asp:TextBox>   
        &nbsp;        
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
<div runat="server" id="repHeader" class="repHeader">
       <table cellpadding="4" cellspacing="4" border="0" width="100%">
         <tr>
            <td colspan="2" align="right">
            <div runat="server" id="divquex" >
                            <asp:Image runat="server" ID="imgquex" ImageUrl="../Images/quex.png"  border="0" alt="logo" style="height: 65px; width: 185px" />   
                            </div>  
                                            
            </td>
          </tr>                      
          <tr style="height:30px;text-align:center;">
            <td colspan="2">
              <strong style="text-decoration:underline;">INVOICE</strong>
            </td>
          </tr>
          <tr>
            <td colspan="2" style="height:20px">&nbsp;</td>
          </tr>
          <tr>
            <td colspan="2">
               <table cellpadding="0" cellspacing="0" border="0" width="100%">
                 <tr>
                   <td rowspan="2">
                     <strong><asp:Literal ID="ltlWarehouse" runat="server"></asp:Literal></strong> <br />
                      <asp:Literal ID="ltlAddress" runat="server"></asp:Literal> <br />
                   </td>
                   <td colspan="2" style="text-align:right">
                       <strong> Date : </strong> <%= QI.Globals.GetDate().ToString("d") %>
                    </td>
                  </tr>
                  <tr>
                    <td colspan="2" style="text-align:right;">
                      <strong>Ref No :   </strong> <asp:Literal ID="ltlInv" runat="server"></asp:Literal>
                    </td>
                  </tr>          
               </table>
            </td>
          </tr>
          
       </table>
            <p></p>
            <table cellpadding='0' cellspacing='0' width='100%' border='1px' style='border-collapse:collapse;'>
                               <tr style='font-weight:bold;text-align:center;'>
                                   <td style='width:5%'>Item No.</td>
                                   <td  style='width:10%'>Product</td>
                                   <td style='width:25%'>Description</td>
                                   <td style='width:8%'>Custom Lot No</td>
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
                                         <td>
                                            <%# Eval("ProductSupplimentByProductSupplimentID.ProductName")%>
                                         </td>
                                        <td >
                                           <%# Eval("LotNo")%>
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
                                 <FooterTemplate>
                                   <tr style="text-align:center;">
                                      <td colspan="4"></td>
                                      <td><strong><asp:Literal ID="ltlTotalW" runat="server"></asp:Literal></strong></td>
                                      <td colspan="2"></td>
                                      <td><strong><asp:Literal ID="ltlTotal" runat="server"></asp:Literal></strong></td>
                                   </tr>
                                 </FooterTemplate>
                               </asp:Repeater>
                             </table>                               
   <p></p>
   
                       <table cellpadding="4" cellspacing="4" border="0" width="100%">
                         <tr>
                           <td>
                             <asp:Literal ID="ltlGndTot" runat="server"></asp:Literal>
                           </td>
                         </tr>
                         <tr>
                           <td>
                             <asp:Literal ID="ltlAmt" runat="server"></asp:Literal>
                           </td>
                         </tr>
                         <tr>
                        <td colspan="1" >
                          <br /><br /><br />
                        </td>
                      </tr>
                      <tr>
                        <td colspan="1" >
                          This is a computer generated invoice. No signature required.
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