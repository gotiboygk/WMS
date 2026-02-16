<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="PrintSOPickingList.aspx.cs" Inherits="QI.UI.Admin.Admin_Print_PickList_rpt" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section1">Pick list</div><p></p>

<div id="divNonprint">
 &nbsp;  Ship No. 
     <asp:TextBox ID="txtPONo"  CssClass="xTextBox" runat="server"></asp:TextBox>  
        
        <asp:RegularExpressionValidator ID="revHeight" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,15}$" ControlToValidate="txtPONo" Display="None" ErrorMessage=" Field is greater than 15 characters" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevHeight" TargetControlID="revHeight" HighlightCssClass="xError" />
        <asp:CompareValidator ID="cvHeight" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtPONo" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvHeight" TargetControlID="cvHeight" HighlightCssClass="xError" />
     Process No <asp:TextBox ID="txtBatchNo"  CssClass="xTextBox" runat="server"></asp:TextBox>  &nbsp;
     <asp:Button id="btnGo" Text="Search" CausesValidation="true" CssClass="xTextBox"
      runat="server" ToolTip="Search The PO list" onclick="btnGo_Click" />
      &nbsp; 
        <asp:Button id="btnShowCurrent" Text="Recent Picklist" CausesValidation="false" CssClass="xTextBox"
        runat="server" ToolTip="Shows recent picklist" onclick="btnShowCurrent_Click" />
      &nbsp; <asp:Button ID="btnPrint" OnClientClick="return printme();"  ToolTip="Print"  Text="Print" CssClass="xTextBox" runat="server"/>
 <br /><br />
  <asp:FileUpload   CssClass="xTextBox" ID="fuExcel" runat="server" /> &nbsp;
  <asp:Button ID="btnBulk" CssClass="xTextBox"  Text="Upload Ship Nos" runat="server" onclick="btnBulk_Click"></asp:Button>
   &nbsp;<asp:Button ID="btnDownload" CssClass="xTextBox"  Text="Download Search Template" runat="server" onclick="btnDownload_Click"></asp:Button>
<br /><br />
 </div>
<div class="repHeader">
<asp:GridView id="gvwInventory" runat="server" 
 CellSpacing="1" CellPadding="3" BorderWidth="1px" Width="100%"
  AutoGenerateColumns="False" DataKeyNames="LMID" onrowdatabound="gvwInventory_rowdatabind">
   <RowStyle HorizontalAlign="Left" />
          <Columns>           
            <asp:TemplateField  >
                <HeaderTemplate>
                   <table cellpadding="0" cellspacing="0" border="0" width="100%">                    
                     <tr>
                       <td style="width:10%">
                          <strong>SNo.</strong> 
                       </td>
                       <td align="left" style="width:50%">
                          <table cellpadding="0" cellspacing="0" border="0" width="100%">
                            <tr>
                              <td >
                                <strong>Article/Item</strong>
                              </td>
                              <td>
                                 AWB
                              </td>
                            </tr>                            
                            <tr>
                             <td width="50%">
                                St. Tp
                             </td>
                             <td width="50%"> 
                               Batch/LotNo
                             </td>
                            </tr>
                          </table>
                       </td>
                       <td style="width:20%">
                        <strong>Qty</strong>
                       </td>
                       <td style="width:20%">
                          <strong>Location</strong> 
                       </td>
                     </tr>
                   </table>
                </HeaderTemplate>
                <ItemTemplate>
                   <table cellpadding="0"  cellspacing="0" border="0" width="100%">                    
                     <tr height="50px" valign="top">
                       <td  style="width:10%" align="center">
                         <%# Container.DataItemIndex + 1 %>
                       </td>
                       <td style="width:50%">
                          <table cellpadding="2" cellspacing="0" border="0" width="100%">
                            <tr>
                              <td>
                                <strong><%#Eval("ProductSupplimentByProductSupplimentID.ProductID")%> </strong>
                              </td>
                              <td>
                                <%# Eval("Status").ToString().Contains("AWB:") ?  Eval("Status").ToString().Replace("AWB:","") : "" %>
                              </td>
                            </tr>
                            <tr>
                             <td colspan="2">
                                <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>  
                             </td>
                            </tr>
                            <tr>
                             <td width="50%">
                               <%# Eval("LocationByLocationID.StorageTypeByStorageTypeID.DefaultLookUpText")%>
                             </td>
                             <td width="50%">
                               <%# Eval("BatchNo") %> / <%# Eval("LotNo") %>
                             </td>
                            </tr>
                          </table>
                       </td>
                       <td style="width:20%">
                          <asp:Label ID="lblQuantity"  runat="server" ></asp:Label>
                       </td>
                       <td style="width:20%">
                          <%#Eval("LocationByLocationID.DefaultLookUpText")%>                          
                       </td>
                     </tr>
                   </table>
                  
                </ItemTemplate>
             </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No Picklist to show.</strong></EmptyDataTemplate>
      </asp:GridView> 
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