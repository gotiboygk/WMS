<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="BatchNos.aspx.cs" Inherits="QI.UI.Admin.Reports_Outgoing_SOs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
  <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
<div class="Section1">Outgoing Orders - Inventory Batch No</div>
<div id="divNonprint">
    Ship No <asp:TextBox ID="txtSearch" CssClass="xTextBox" runat="server"></asp:TextBox> 
            <asp:RequiredFieldValidator ID="rfvWarehouseFrom" EnableClientScript="true" SetFocusOnError="true" 
                  ControlToValidate="txtSearch" Display="None"  ErrorMessage=" Please Enter ShipNo" runat="server" /> 
                  <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWarehouseFrom"  TargetControlID="rfvWarehouseFrom" 
                   HighlightCssClass="xError" /> 
    <asp:RegularExpressionValidator   ValidationGroup="vShip" ID="revSearchShip" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtSearch" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSearchShip" TargetControlID="revSearchShip" HighlightCssClass="xError" />
    <asp:CompareValidator   ValidationGroup="vShip" ID="cvSearchShip" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSearch" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSearchShip" TargetControlID="cvSearchShip" HighlightCssClass="xError" />
    
    <asp:DropDownList runat="server" ID="ddlPOType" CssClass="xTextBox">
      <asp:ListItem Value="2">Normal SO</asp:ListItem>
     <asp:ListItem Value="14">Stock Transfer Out</asp:ListItem>
      <asp:ListItem Value="7">Rep Off pickup</asp:ListItem>
     <asp:ListItem Value="8">Stockiest Pickup</asp:ListItem>
   </asp:DropDownList> 
   
    <asp:Button id="btnGo" Text="Search" CausesValidation="false" CssClass="xTextBox"
      runat="server" ToolTip="Search the Shipment" onclick="btnGo_Click" />&nbsp;
      
       <asp:Button ID="btnPrint" OnClientClick="javascript:printme();"  ToolTip="Print PO List"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp;
<script language="javascript" type="text/javascript">
 
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   return false;
 }
 </script>


    <asp:Button id="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox" runat="server" 
     ToolTip="Export to Excel" onclick="btnExport_Click"  />
     <br /><br />
</div>
<asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" 
          AutoGenerateColumns="False"  
          BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwOrderHeader_RowCreated" 
          OnRowCommand="gvwOrderHeader_RowCommand"
          OnDataBound="gvwOrderHeader_DataBound"
          OnRowDataBound="gvwOrderHeader_RowDataBind"  >
           <RowStyle HorizontalAlign="center" />
          <Columns> 
              <asp:TemplateField  HeaderText="SNo" >
              <ItemTemplate>
                 <strong>
                    <%# Container.DataItemIndex +1 %>                
                  </strong>                         
              </ItemTemplate>
            </asp:TemplateField>                  
             <asp:TemplateField  HeaderText="Tran No" SortExpression="OrderNo" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderHeaderByOrderHeaderID.OrderNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="Process No" SortExpression="ShipNo"><ItemTemplate>
                 <%#Eval("BatchNo")%>                                                            
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Order Date" SortExpression="OrderDate" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderHeaderByOrderHeaderID.OrderDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Order Type" SortExpression="OrderTypeID">
                <ItemTemplate>
                    <%#Eval("OrderHeaderByOrderHeaderID.OrderTypeBySubOrderTypeID.DefaultLookUpText")%>
                </ItemTemplate>               
            </asp:TemplateField>           
            <asp:TemplateField  HeaderText="IRID/To Warehouse" SortExpression="CustomerReference" >         
            <ItemStyle HorizontalAlign="Left" />
                <ItemTemplate>
                    <asp:Label ID="lblCustomerReference" Text='<%# Convert.ToInt32(Eval("OrderHeaderByOrderHeaderID.SubOrderType"))==Convert.ToInt32(QI.SubOrderType.StockTransferOut) ?  Eval("OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText") : Eval("OrderHeaderByOrderHeaderID.CustomerReference") %>' runat="server" ></asp:Label>
                </ItemTemplate>                
            </asp:TemplateField>           
            <asp:TemplateField  HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    <%#Eval("OrderHeaderByOrderHeaderID.OrderStatusByStatus.DefaultLookUpText")%>
                </ItemTemplate>              
            </asp:TemplateField>  
           <asp:TemplateField  HeaderText="Product" SortExpression="SubProductSupplimentID">
               <ItemStyle HorizontalAlign="left" />
                   <ItemTemplate>
                       <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                   </ItemTemplate>
                </asp:TemplateField>
               <asp:TemplateField  HeaderText="Prod Code" SortExpression="SubProductSupplimentID" >
               <ItemStyle HorizontalAlign="left" />
                 <ItemTemplate>
                     <%# Eval("ProductSupplimentBySubProductSupplimentID.ProductID") %>
                 </ItemTemplate>
               </asp:TemplateField>        
               <asp:TemplateField  HeaderText="Qty" SortExpression="Quantity" >
                   <ItemTemplate>
                      <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server" ></asp:Label>
                   </ItemTemplate>
               </asp:TemplateField>
               <asp:TemplateField  HeaderText="ShipNo" SortExpression="ShipNo"><ItemTemplate>
                 <%#Eval("ShipNo")%>                                                            
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Batch No" ><ItemTemplate>
               <strong><asp:Label ID="lblInvBatchNo" runat="server" ></asp:Label> </strong>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Status" SortExpression="Status">
                 <ItemTemplate>
                      <%#Eval("Status")%>                        
            </ItemTemplate>
            </asp:TemplateField>
          </Columns>
           <EmptyDataTemplate>
            <strong>Not Found.</strong>
            </EmptyDataTemplate>   
      </asp:GridView>   
   </asp:Content>