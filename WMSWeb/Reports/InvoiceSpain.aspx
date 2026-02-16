<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="InvoiceSpain.aspx.cs" Inherits="QI.UI.Admin.Outgoing_Invoice_Spain" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">    
   <style type="text/css">
textarea {
  overflow: auto;
  border: none;
}
</style>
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
                        <td colspan="2">
                          <table cellpadding="0" cellspacing="0" border="0" width="100%" >
                            <tr>
                              <td>
                                <div runat="server" id="divquex" >
                            <asp:Image runat="server" ID="imgquex" ImageUrl="../Images/quex.png"  border="0" alt="logo" style="height: 65px; width: 185px" />   
                            </div>  
                             </td>
                              <td>
                               &nbsp;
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
                               <strong>Consigned To:</strong>&nbsp;
                             </td>
                             <td>
                                <asp:TextBox  TextMode="SingleLine"  Rows="10" runat="server" ID="txtName1" style=' font-size:14px;width:300px; border:none 0px white;' 
                                Text='<%# Convert.ToInt32(Eval("OrderHeaderByOrderHeaderID.SubOrderType")) == Convert.ToInt32(QI.SubOrderType.StockTransferOut) ? Eval("OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText").ToString() + "" : ""%> '   /><br />
                                <asp:TextBox TextMode="MultiLine"  Rows="8" runat="server" ID="txtName2" style=' font-size:14px;width:300px; border:0' Text='<%# GetAddress(Eval("OrderHeaderByOrderHeaderID.Address"))%>' />                                                                  
                             </td>
                           </tr>    
                           <tr>
                             <td colspan="2">&nbsp;</td>
                           </tr> 
                           <tr>
                             <td colspan="2">
                               <asp:TextBox TextMode="MultiLine" Text="Attn. Type here" Rows="4" runat="server" ID="TextBox1" style=' font-size:14px;width:300px; border:0'  />   
                             </td>
                           </tr>                     
                         </table>
                        </td>
                      </tr>  
                      <tr>
                        <td colspan="2" style="text-align:left;padding-left:3%">
                         <strong> <span><u>INVOICE</u></span></strong>
                        </td>                        
                      </tr>
                      <tr>
                        <td colspan="2" >
                          &nbsp;
                        </td>                        
                      </tr>
                      <tr>
                        <td colspan="2" >
                           <table cellpadding="0" cellspacing="0"  border="0"  width="100%" >
                             <tr>
                               <td colspan="2">
                                  IR ID  : <%# Eval("OrderHeaderByOrderHeaderID.CustomerReference")%> 
                               </td>
                             </tr>
                              <tr>
                               <td>
                                  Ship No : <%# Eval("ShipNo")%> 
                               </td>
                               <td align="right">
                                  Date: <%# QI.Globals.GetDate().ToString("dd MMMMMMMMM yyyy") %>&nbsp;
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
                                   <td style="width:5%">Item No.</td>
                                   <td  style="width:45%">Product</td>
                                   <td  style="width:10%">Quantity</td>
                                   <td  style='width:10%' nowrap='nowrap'>Value <br /> (USD)</td>                                                                      
                                   <td  style="width:10%">Shipping & Handling<br /> Cost (USD)</td>                                   
                                   <td  style="width:10%">Insurance <br />(USD)</td>
                                   <td  style="width:10%">Total CIF<br />(USD)</td>
                               </tr>
                               <tr>
                                 <td style="text-align:center">1</td>
                                 <td style="text-align:left">
                                   <%# Eval("ProductSupplimentBySubProductSupplimentID.ProductName")%>   <%# Eval("ProductSupplimentBySubProductSupplimentID.ProductID")%>
                                 </td>
                                 <td>
                                  <%# Eval("SubQuantity")%>
                                   <asp:HiddenField Value='<%# Eval("SubQuantity")%>' runat="server" ID="hdnQty" />
                                 </td>
                                 <td >
                                 <asp:TextBox  runat="server" onblur="calc()" ID="txtPrice" style=' font-size:14px;width:98%; border:none 0px white;' Text='<%# Eval("ProductSupplimentByProductSupplimentID.Price", "{0:f2}")%>' />                                     
                                 </td>
                                 <td style="text-align:right">
                                    <asp:TextBox  runat="server"  onblur="calc()"  ID="txtIns" style=' font-size:14px;width:98%; border:none 0px white;' Text="0.00" /> 
                                 </td>
                                 <td style="text-align:right">
                                   <asp:TextBox  runat="server" onblur="calc()" ID="txtShipCost" style=' font-size:14px;width:98%; border:none 0px white;' Text="0.00" /> 
                                 </td>
                                 <td style="text-align:right">
                                   <asp:TextBox  runat="server" onblur="calc()" ID="txtSubTot" style=' font-size:14px;width:98%; border:none 0px white;' Text='<%# String.Format("{0:f2}", Convert.ToDecimal(Eval("SubQuantity")) * Convert.ToDecimal(Eval("ProductSupplimentBySubProductSupplimentID.Price")))%>' /> 
                                 </td>
                               </tr>
                               <tr style="border:0px; border-color:White;">
                                 <td colspan="6">&nbsp;</td>
                                 <td>
                                   <asp:Label ID="lblTotal1" runat="server" Text='<%# String.Format("{0:f2}", Convert.ToDecimal(Eval("SubQuantity")) * Convert.ToDecimal(Eval("ProductSupplimentBySubProductSupplimentID.Price")))%>' ></asp:Label>
                                 </td>
                               </tr>
                             </table>                                                    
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
                         Total Value CIF(USD) : <asp:Label ID="lblTotal" runat="server" Text='<%# String.Format("{0:f2}", Convert.ToDecimal(Eval("SubQuantity")) * Convert.ToDecimal(Eval("ProductSupplimentBySubProductSupplimentID.Price")))%>' ></asp:Label>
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

function calc() {
  if (isNaN(document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtPrice").value))
      document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtPrice").value = "0.00";

  if (isNaN(document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtIns").value))
      document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtIns").value = "0.00";

  if(isNaN(document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtShipCost").value))
      document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtShipCost").value = "0.00";

  document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtSubTot").value = roundNumber((parseFloat(document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtPrice").value) * parseFloat(document.getElementById("ctl00_MainContent_rptHeader_ctl00_hdnQty").value)) + parseFloat(document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtShipCost").value) + parseFloat(document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtIns").value));
  document.getElementById("ctl00_MainContent_rptHeader_ctl00_lblTotal").innerHTML = roundNumber((parseFloat(document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtPrice").value) * parseFloat(document.getElementById("ctl00_MainContent_rptHeader_ctl00_hdnQty").value)) + parseFloat(document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtShipCost").value) + parseFloat(document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtIns").value));
  document.getElementById("ctl00_MainContent_rptHeader_ctl00_lblTotal1").innerHTML = roundNumber((parseFloat(document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtPrice").value) * parseFloat(document.getElementById("ctl00_MainContent_rptHeader_ctl00_hdnQty").value)) + parseFloat(document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtShipCost").value) + parseFloat(document.getElementById("ctl00_MainContent_rptHeader_ctl00_txtIns").value));
  
  
}
 </script>
</asp:Content>