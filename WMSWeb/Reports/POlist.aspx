<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="POlist.aspx.cs" Inherits="QI.UI.Admin.Reports_PO_List" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">

    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
    
    <div class="Section1">Purchase Orders</div>
     <asp:Button id="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox" runat="server" 
     ToolTip="Export to Excel" onclick="btnExport_Click"  />
     
    <div id="dlg" class="dialog" style="width: 100%">
          <div class="body">
               <div class="content">
                <asp:Panel CssClass="grid" ID="pnlCust" runat="server"> 
                  <asp:GridView Width="100%" AllowPaging="False" ID="gvwCombo" AutoGenerateColumns="False"
                    runat="server"  OnRowDataBound="gvwCombo_RowDataBind" >
                    <Columns>
                        <asp:TemplateField HeaderStyle-Font-Bold="true">
                        <ItemStyle HorizontalAlign="Left" />
                          <HeaderTemplate>
                            <table cellpadding="0" style="border-bottom-style:none;"  cellspacing="0" border="0" width="900">
                               <tr>
                                 <td width="50">&nbsp;</td>
                                 <td width="50">
                                   SNo
                                 </td>
                                 <td width="150">
                                    Order No
                                 </td>
                                 <td width="150">
                                    Order Date
                                 </td>
                                 <td width="100">
                                   Order type
                                 </td>
                                  <td width="300">
                                     Supplier
                                 </td>
                                 <td width="50">
                                   Is Combo?
                                 </td>
                                  <td width="100">
                                     Status
                                 </td>
                               </tr>
                             </table> 
                          </HeaderTemplate>
                            <ItemTemplate>                                              
                                 <asp:Panel CssClass="group" ID="pnlCustomer" runat="server">
                                     <span class="header" style="width:100%">
                                         <table  style="border-bottom-style:none;"  cellpadding="0" cellspacing="0" border="0" width="900">
                                           <tr>
                                             <td width="50">
                                                <asp:Image ID="imgCollapsible" CssClass="first" ImageUrl="~/Includes/Assets/img/plus.png"
                                        Style="margin-right: 5px;" runat="server" />
                                             </td>
                                             <td class="rownum" width="50">
                                               <%# Container.DataItemIndex + 1 %>
                                             </td>
                                             <td width="150">
                                                <%# Eval("OrderNo") %>
                                             </td>
                                             <td width="150">
                                                <%# Eval("OrderDate", "{0:d}") %>
                                             </td>
                                              <td width="100">
                                                 <%#Eval("OrderTypeBySubOrderTypeID.DefaultLookUpText")%>
                                              </td>
                                              <td width="300">
                                                 <%# Convert.ToInt32(Eval("SubOrderType"))==Convert.ToInt32(QI.SubOrderType.StockTransferIn) ?  Eval("WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText") : Eval("SupplierBySupplierID.DefaultLookUpText") %>
                                             </td>
                                             <td width="50">
                                               <asp:CheckBox id="chkIsBOM"  Enabled="false" Checked='<%# Eval("IsBOM") %>' runat="server"/>
                                             </td>
                                              <td width="100">
                                                  <%#Eval("OrderStatusByStatus.DefaultLookUpText")%>
                                             </td>
                                           </tr>
                                         </table>                                                                   
                                      </span>                                                                   
                                    </asp:Panel>                                                                       
                                     <asp:Panel Style="margin-left: 20px; margin-right: 20px; padding-top:3px; " ID="pnlOrders" runat="server">
                                     <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" 
                                          AutoGenerateColumns="False"  CssClass="grid" >
                                           <RowStyle HorizontalAlign="center"  CssClass="row" />
                                          <AlternatingRowStyle CssClass="altrow" />
                                          <Columns>
                                        <asp:TemplateField  HeaderText="SNo" SortExpression="PutAwayQuantity" ><ItemTemplate>
                                         <%# Container.DataItemIndex +1 %>                
                                          </ItemTemplate>
                                            </asp:TemplateField>
                                              <asp:TemplateField  HeaderText="Order No"  >
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBatchNo" Text='<%# Eval("OrderHeaderByOrderHeaderID.OrderNo") %>' runat="server" ></asp:Label>
                                              </ItemTemplate>
                                            </asp:TemplateField>
                                               <asp:TemplateField  HeaderText="Product" SortExpression="SubProductSupplimentID">
                                               <ItemStyle HorizontalAlign="left" />
                                                   <ItemTemplate>
                                                       <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                                                   </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField  HeaderText="Qty" SortExpression="Quantity" >
                                                   <ItemTemplate>
                                                      <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server" ></asp:Label>
                                                   </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField  HeaderText="Combo Prod" SortExpression="ProductSupplimentID">
                                                  <ItemStyle HorizontalAlign="left" />
                                                  <ItemTemplate>
                                                    <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>                        
                                                 </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField  HeaderText="UOM" SortExpression="SUOM"><ItemTemplate>
                                                     <%#Eval("UnitOfMeasureBySUOM.DefaultLookUpText")%>
                                                            
                                                </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField  HeaderText="Status" SortExpression="Status"><ItemTemplate>
                                                                <%#Eval("Status")%>
                                                            
                                                </ItemTemplate>
                                                </asp:TemplateField>

                                             </Columns>
                                             <EmptyDataTemplate>
                                                   <strong>No history found.</strong>
                                              </EmptyDataTemplate>
                                       </asp:GridView>                                    
                                  </asp:Panel>
                                <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server" TargetControlID="pnlOrders"
                                    CollapsedSize="0" Collapsed="False" ExpandControlID="pnlCustomer" CollapseControlID="pnlCustomer"
                                    AutoCollapse="False" AutoExpand="False" ScrollContents="false" ImageControlID="imgCollapsible"
                                    ExpandedImage="~/Includes/Assets/img/minus.png" CollapsedImage="~/Includes/Assets/img/plus.png"
                                    ExpandDirection="Vertical" />                                                 
                                </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView> 
            </asp:Panel>                                            
         </div>
       </div>           
    </div>  
    
    
</asp:Content>