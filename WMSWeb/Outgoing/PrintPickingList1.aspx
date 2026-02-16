<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="PrintPickingList1.aspx.cs" Inherits="QI.UI.Admin.Admin_Print_PickList_v2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section1">Pick list</div><p></p><asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional"><ContentTemplate>
<div id="divNonprint">
 &nbsp; <asp:Button ID="btnPrint" OnClientClick="return printme();"  ToolTip="Print"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp;
 <asp:Button ID="btnClose" OnClientClick="parent.CloseParentModelPopup();" Text="Close" CssClass="xTextBox" runat="server" />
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
                              <td colspan="2">
                                <strong>Article/Item</strong>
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
                              <td colspan="2">
                                <strong><%#Eval("ProductSupplimentByProductSupplimentID.ProductID")%> </strong>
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
                          <br />
                          <br />
                          <strong>LMID : </strong>
                          <%# Eval("LMID") %>
                          <br />
                          <asp:Image  ID="imgBarcode1" BorderWidth="0" Width="150" Height="100" ImageUrl='<%# GetImagePath(Eval("LMID")) %>' runat="server" />  
                       </td>
                     </tr>
                   </table>
                  
                </ItemTemplate>
             </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No Inventory to show.</strong></EmptyDataTemplate>
      </asp:GridView> 
</ContentTemplate>
</asp:UpdatePanel> <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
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