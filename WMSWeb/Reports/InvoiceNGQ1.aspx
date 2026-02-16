<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="InvoiceNGQ1.aspx.cs" Inherits="QI.UI.Admin.Outgoing_Invoice_New_Consolidate" %>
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
<div runat="server" id="repHeader" class="repHeader">
       <table cellpadding="4" cellspacing="4" border="0" width="100%">
         <tr>
            <td colspan="2" align="left">
               <div runat="server" id="divquex" >
                            <asp:Image runat="server" ID="imgquex" ImageUrl="../Images/quex.png"  border="0" alt="logo" style="height: 65px; width: 185px" />   
                            </div>  
                            </td>
          </tr>                      
          <tr style="height:30px">
            <td colspan="2">&nbsp;</td>
          </tr>
          <tr>
            <td colspan="2" style="text-align:right;">
              <strong>Invoice No :   </strong> <asp:Literal ID="ltlInv" runat="server"></asp:Literal>
            </td>
          </tr>
          <tr>
            <td colspan="2" style="text-align:right">
               <strong>Date : </strong> <%= QI.Globals.GetDate().ToString("d") %>
            </td>
          </tr>
       </table>
            
            <table cellpadding='0' cellspacing='0' width='100%' border='1px' style='border-collapse:collapse;'>
                               <tr style='font-weight:bold;text-align:center;'>
                                   <td style='width:5%'>Item No.</td>
                                   <td style='width:20%'>Customer's Details</td>
                                   <td  style='width:7%'>Product</td>
                                   <td style='width:7%'>Custom Lot No</td>
                                   <td style='width:15%'>Description</td>
                                   <td style='width:7%'>C'try of Origin</td>
                                   <td style='width:7%'>Weight (kg)</td>
                                   <td style='width:7%'>Total (kg)</td>
                                   <td  style='width:7%'>Quantity</td>
                                   <td  style='width:7%' nowrap='nowrap'>Pcs/Units</td>
                                   <td style='width:7%'>Unit price  @USD</td>
                                   <td  style='width:7%'>CIF USD</td>
                               </tr>
                               <asp:Repeater ID="rptSub" runat="server"  onitemdatabound="rptSub_ItemDataBound" >
                                 <ItemTemplate>
                                     <tr style="text-align:center" >
                                         <td style="text-align:center"><%# Container.ItemIndex +1 %></td>
                                         <td style="text-align:left;padding-left:4px;">
                                           <%# Eval("Status")%>
                                         </td>
                                         <td style="text-align:left">
                                            <%# Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
                                         </td>
                                         <td >
                                           <%# Eval("LotNo")%>
                                         </td>
                                         <td>
                                            <%# Eval("ProductSupplimentByProductSupplimentID.ProductName")%>
                                         </td>
                                        
                                         <td>
                                            <%# Eval("ProductSupplimentByProductSupplimentID.CountryOfOrigin")%>
                                         </td>
                                         <td>
                                            <%# Eval("BatchNo")%>
                                         </td>
                                         <td>
                                            <asp:Literal ID="ltlTotalW" runat="server"></asp:Literal>
                                         </td>
                                         <td style="text-align:center">
                                            <%# Eval("UpdatedBy")%>
                                            <asp:HiddenField ID="hdnQty" runat="server" Value='<%# Eval("UpdatedBy")%>' />
                                         </td>
                                         <td style="text-align:center" nowrap="nowrap">
                                           <%# Eval("UnitOfMeasureByUOM.DefaultLookUpText")%>
                                         </td>
                                         <td style="text-align:center">
                                          <asp:TextBox onblur="javascript:calctop();" runat="server" ID="txtPrice" style=' font-size:14px;width:98%; border:none 0px white;' Text='<%# Eval("ProductSupplimentByProductSupplimentID.Price", "{0:f2}")%>' /> 
                                         </td>
                                         <td style="text-align:center">
                                           <asp:Label ID="ltlTotal" runat="server"></asp:Label>
                                         </td>
                                       </tr>                               
                                 </ItemTemplate>
                                 <FooterTemplate>
                                   <tr style="text-align:center;">
                                      <td colspan="8"></td>
                                      <td><strong><asp:Literal ID="ltlTotalW" runat="server"></asp:Literal></strong></td>
                                      <td colspan="2"></td>
                                      <td><strong><asp:Label ID="ltlTotal" runat="server"></asp:Label></strong></td>
                                   </tr>
                                 </FooterTemplate>
                               </asp:Repeater>
                             </table>                               
   <p></p>
   
    <table cellpadding='0' cellspacing='0' width='100%' border='1px' style='border-collapse:collapse;'>
    <tr>
      <td colspan="12" style="height:50px;text-align:center;">
         <strong>Summary</strong>      
      </td>
    </tr>
    <tr>
      <td colspan="12">
        <strong>Consigned to </strong>  
      </td>
    </tr>
    <tr>
      <td></td>
      <td colspan="11" style="padding-left:4px;">
       901,903 & 904 Jubilee Centre<br />
18 Fenwick Street<br />
Wanchai, Hong Kong<br />

      </td>
    </tr>
                               <tr style='font-weight:bold;text-align:center;'>
                                   <td style='width:5%'>Item No.</td>
                                   <td  style='width:7%'>Product</td>
                                   <td style='width:7%'>Custom Lot No</td>
                                   <td style='width:15%'>Description</td>
                                   <td style='width:7%'>C'try of Origin</td>
                                   <td style='width:7%'>Weight (kg)</td>
                                   <td style='width:7%'>Total (kg)</td>
                                   <td  style='width:7%'>Quantity</td>
                                   <td  style='width:7%' nowrap='nowrap'>Pcs/Units</td>
                                   <td style='width:7%'>Unit price  @USD</td>
                                   <td  style='width:7%'>CIF USD</td>
                               </tr>
                               <asp:Repeater ID="rptSumm" runat="server"  onitemdatabound="rptSub_ItemDataBound" >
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
                                        
                                         <td>
                                            <%# Eval("ProductSupplimentByProductSupplimentID.CountryOfOrigin")%>
                                         </td>
                                         <td>
                                            <%# Eval("BatchNo")%>
                                         </td>
                                         <td>
                                            <asp:Literal ID="ltlTotalW" runat="server"></asp:Literal>
                                         </td>
                                         <td style="text-align:center">
                                             <%# Eval("UpdatedBy")%>
                                             <asp:HiddenField ID="hdnQty" runat="server" Value='<%# Eval("UpdatedBy")%>' />
                                         </td>
                                         <td style="text-align:center" nowrap="nowrap">
                                           <%# Eval("UnitOfMeasureByUOM.DefaultLookUpText")%>
                                         </td>
                                         <td style="text-align:center">
                                            <asp:TextBox onblur="javascript:calcBtm();"  runat="server" ID="txtPrice" style=' font-size:14px;width:98%; border:none 0px white;' Text='<%# Eval("ProductSupplimentByProductSupplimentID.Price", "{0:f2}")%>' /> 
                                         </td>
                                         <td style="text-align:center">
                                           <asp:Label ID="ltlTotal" runat="server"></asp:Label>
                                         </td>
                                       </tr>                               
                                 </ItemTemplate>
                                 <FooterTemplate>
                                   <tr style="text-align:center;">
                                      <td colspan="7"></td>
                                      <td><strong><asp:Literal ID="ltlTotalW" runat="server"></asp:Literal></strong></td>
                                      <td colspan="2"></td>
                                      <td><strong><asp:Label ID="ltlTotal" runat="server"></asp:Label></strong></td>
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
                             <asp:Label ID="ltlAmt" runat="server"></asp:Label >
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
  <asp:HiddenField runat="server" ID="hdnTopRows" Value="0"  />
  <asp:HiddenField runat="server" ID="hdnBtmRows" Value="0"  />
  <script language="javascript" type="text/javascript">
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   return false;}

function calctop() {
    var cnt = document.getElementById("ctl00_MainContent_hdnTopRows").value;
   var tot = 0.00;
    for (var k = 0; k < cnt; k++) {
        var temp = "0", cntlName = "";
        if (k < 10)
            cntlName = "ctl00_MainContent_rptSub_ctl" + temp + k;
         else
             cntlName = "ctl00_MainContent_rptSub_ctl" + k ;
            
         if(isNaN(document.getElementById(cntlName+ "_txtPrice").value))
           document.getElementById(cntlName+ "_txtPrice").value="0.00";
           
           var cntlValue = parseFloat(document.getElementById(cntlName+ "_txtPrice").value);
           var cntlQtyValue = parseInt(document.getElementById(cntlName+ "_hdnQty").value);

           document.getElementById(cntlName + "_ltlTotal").innerHTML = roundNumber(cntlValue * cntlQtyValue);
           tot +=   roundNumber(cntlValue*cntlQtyValue);
    }
    
    document.getElementById("sublistTotal").innerHTML = roundNumber(tot);
}

function calcBtm() {
 var cnt = document.getElementById("ctl00_MainContent_hdnTopRows").value;
    var tot = 0.00;
    for (var k = 0; k < cnt; k++) {
        var temp = "0", cntlName = "";
        if (k < 10)
            cntlName = "ctl00_MainContent_rptSumm_ctl" + temp + k;
         else
             cntlName = "ctl00_MainContent_rptSumm_ctl" + k ;
            
         if(isNaN(document.getElementById(cntlName+ "_txtPrice").value))
           document.getElementById(cntlName+ "_txtPrice").value="0.00";
           
           var cntlValue = parseFloat(document.getElementById(cntlName+ "_txtPrice").value);
           var cntlQtyValue = parseInt(document.getElementById(cntlName+ "_hdnQty").value);

           document.getElementById(cntlName + "_ltlTotal").innerHTML = roundNumber(cntlValue * cntlQtyValue);
           tot +=   roundNumber(cntlValue*cntlQtyValue);
    }

    document.getElementById("sumlistTotal").innerHTML = roundNumber(tot);
    document.getElementById("ctl00_MainContent_ltlAmt").innerHTML = "USD: " + roundNumber(tot) + " only";
     
}
 </script>
 
</asp:Content>