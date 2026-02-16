<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ReplenishmentList.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_UnpackShipment" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Replenishment Requests</div>
 <p></p>
 <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
 
 
 <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" 
          AutoGenerateColumns="False" 
          BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwOrderHeader_RowCreated" 
          OnRowCommand="gvwOrderHeader_RowCommand"
          OnDataBound="gvwOrderHeader_DataBound" 
        onrowdatabound="gvwOrderHeader_RowDataBound" 
        onselectedindexchanged="gvwOrderHeader_SelectedIndexChanged" >
          <Columns>
           <asp:TemplateField  HeaderText="From Warehouse" SortExpression="CustomerReference" >
                <ItemTemplate>
                    <%# Eval("WarehouseSupplimentByToWarehouseSupplimentID.WarehouseName")%>
                </ItemTemplate>                
            </asp:TemplateField>  
             <asp:TemplateField  HeaderText="Order No" SortExpression="OrderNo" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Order Date" SortExpression="OrderDate" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Order Type" SortExpression="OrderTypeID">
                <ItemTemplate>
                    <%#Eval("OrderTypeBySubOrderTypeID.DefaultLookUpText")%>
                </ItemTemplate>               
            </asp:TemplateField>          
           
            <asp:TemplateField  HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    <%#Eval("OrderStatusByStatus.DefaultLookUpText")%>
                </ItemTemplate>              
            </asp:TemplateField>  
            <asp:TemplateField>
             <ItemTemplate>
               <asp:Literal runat="server" ID="ltlBreak">
                 </td><tr><td colspan="6">
               </asp:Literal>
                       <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" 
                          AutoGenerateColumns="False"  CssClass="grid" >
                           <RowStyle HorizontalAlign="center"  CssClass="row" />
                          <AlternatingRowStyle CssClass="altrow" />
                          <Columns>
                        <asp:TemplateField   HeaderText="SNo" >                                        
                          <ItemTemplate>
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
                                       <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');" >
                                           <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                                       </a>  
                                   </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField  HeaderText="Qty" SortExpression="Quantity" >
                                   <ItemTemplate>
                                      <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server" ></asp:Label>
                                   </ItemTemplate>
                                </asp:TemplateField>                               
                                <asp:TemplateField  HeaderText="Status" SortExpression="Status">
                                     <ItemTemplate>
                                         Pending                                                        
                                </ItemTemplate>
                                </asp:TemplateField>
                             </Columns>
                             <EmptyDataTemplate>
                                   <strong>Not Found.</strong>
                              </EmptyDataTemplate>
                       </asp:GridView> 
                   <br />
                   <asp:Button ID="btnUpdate" CssClass="xTextBox" CommandName="Select" Text="Dont Show Again" runat="server" />
                   &nbsp; <asp:Button ID="btnPrint" CssClass="xTextBox"  OnClientClick='<%# String.Format(@"getPop(""{0}"");", Eval("OrderHeaderID").ToString()) %>'  Text="Print" runat="server" />
             </ItemTemplate>
            </asp:TemplateField>       
          </Columns>
      </asp:GridView>
      
      <script language="javascript" type="text/javascript">
       function  getPop(src)
       {
         parent.GetParentModelPopup1('Replenishment','<iframe src=\'Replenishment/ReplenishmentView.aspx?vikatakavi=' + src + '\' width=\'100%\' height=\'500px\' title=\'Replenishment\' ></iframe>');
         return false;
       }
      </script>
</asp:Content>