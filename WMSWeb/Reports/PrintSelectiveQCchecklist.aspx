<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="PrintSelectiveQCchecklist.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_Print_QClist_v2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<script language="javascript">
 function AddTHEAD(){
     var table = document.getElementById("ctl00_MainContent_gvwOrderLine"); 
     if(table != null)  {
         var head = document.createElement("THEAD");
         head.style.display = "table-header-group";
         head.appendChild(table.rows[0]);
         table.insertBefore(head, table.childNodes[0]); 
       }
    }
    
    window.onload = function() { AddTHEAD()};
</script>
		
<div class="Section1">QC Pick list</div>
<div id="divNonprint">
Search by Transaction No <asp:TextBox ID="txtSearch" CssClass="xTextBox" runat="server"></asp:TextBox> 
<asp:Button ID="btnSearch"   ValidationGroup="vg11"  CssClass="xTextBox"  OnClick="btnSearch_Click" runat="server" Text="Search" />

<asp:RequiredFieldValidator  ValidationGroup="vg11"  ID="rfvClass" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtSearch" Display="None" ErrorMessage="Please enter Transaction No" runat="server" />
<ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvClass" TargetControlID="rfvClass" HighlightCssClass="xError" />

<asp:Button ID="Button1" OnClientClick="javascript:printme();"  ToolTip="Unloaded Goods list"  Text="Print" 
  CssClass="xTextBox" runat="server"/>&nbsp; &nbsp; 
<asp:Button Visible="false" id="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox" runat="server" 
 ToolTip="Export to Excel" onclick="btnExport_Click"  />

</div><p></p>
   <div class="repHeader">
  <table cellpadding="0" align="center" cellspacing="0" border="0" width="100%">
  <tr>
    <td>
      <strong>
        Transaction ID  : 
      </strong>
      <asp:Label ID="lblTransID" runat="server" ></asp:Label>      
    </td>
    <td colspan="40%" >&nbsp;</td>
    <td>
      <strong>
        Transaction Date  : 
      </strong>
        <asp:Label ID="lblDate" runat="server" ></asp:Label>  
    </td> 
  </tr> 
</table>
<p>
 <hr />
</p>
           
   <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" 
          AutoGenerateColumns="False" 
          BorderWidth="1px" CellPadding="3" CellSpacing="1" Width="100%"
          onrowdatabound="gvwOrderLine_RowDataBound">           
           <RowStyle HorizontalAlign="Left" />
          <Columns>           
            <asp:TemplateField  >
                <HeaderTemplate>
                   <table cellpadding="0" cellspacing="0" border="0" width="100%">                    
                     <tr align="left">
                       <td style="width:10%">
                          <strong>SNo.</strong> 
                       </td>
                       <td align="left" style="width:40%">
                          <table cellpadding="0" cellspacing="0" border="0" width="100%">
                            <tr>
                              <td align="left" >
                                <strong>Item Code</strong>
                              </td>
                              <td>
                                <strong>Batch</strong>
                              </td>
                            </tr>
                            <tr>
                             <td colspan="2">
                              Item Name
                             </td>
                            </tr>                            
                            <tr>
                             <td align="left" width="50%" >
                                Stock Type
                             </td>
                             <td align="left" width="50%"> 
                               LotNo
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
                       <td style="width:10%">
                       &nbsp;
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
                       <td style="width:40%">
                          <table cellpadding="2" cellspacing="0" border="0" width="100%">
                            <tr>
                              <td >
                                <strong><%#Eval("ProductSupplimentBySubProductSupplimentID.ProductID")%> </strong>
                              </td>
                              <td>
                                <%# Eval("BatchNo") %> 
                              </td>
                            </tr>
                            <tr>
                             <td colspan="2">
                                <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>  
                             </td>
                            </tr>
                            <tr>
                             <td width="50%">
                               <asp:Label ID="lblStorage" runat="server" ></asp:Label>
                             </td>
                             <td  width="50%" >
                                <%# Eval("LotNo") %>
                             </td>
                            </tr>
                          </table>
                       </td>
                       <td style="width:20%">
                          <asp:Label ID="lblQuantity"  runat="server" ></asp:Label>
                       </td>
                       <td style="width:20%">
                          <asp:Label ID="lblLocation" runat="server" ></asp:Label>
                       </td>
                       <td style="width:10%">
                         <a href='<%# "javascript:" + ViewShip(Eval("OrderLineID").ToString()) %>' >QC form</a>
                       </td>
                     </tr>
                   </table>                  
                </ItemTemplate>
             </asp:TemplateField>
</Columns>
<EmptyDataTemplate>
<strong>No Goods to show.</strong>
</EmptyDataTemplate>
</asp:GridView> 
</div>        
<br />
    <asp:Button ID="btnGetQCform" OnClick="btnGetQCform_Click" runat="server" style="display:none;" />
    <asp:HiddenField ID="hdnOrderid" runat="server" />
    
<script language="javascript" type="text/javascript">
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   return false;
 }
 
  function GetQCForm(src)
  {
    document.getElementById("ctl00_MainContent_hdnOrderid").value=src;
    document.getElementById("ctl00_MainContent_btnGetQCform").click();
  } 
 </script>
 
</asp:Content>