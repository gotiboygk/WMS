<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="POs.aspx.cs" Inherits="QI.UI.Admin.Reports_Incoming_PendingPOs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
  <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
<div class="Section1">Incoming Orders</div>
    
<div id="divNonprint">
    Order No. 
    <asp:TextBox ID="txtPONo"  CssClass="xTextBox" runat="server"></asp:TextBox>
    <asp:DropDownList runat="server" ID="ddlPOType" CssClass="xTextBox">
     <asp:ListItem Value="">Search By All</asp:ListItem>
     <asp:ListItem Value="11">WMS POs</asp:ListItem>
     <asp:ListItem Value="17">Other POs</asp:ListItem>
     <asp:ListItem Value="16">Shipment Return</asp:ListItem>
     <asp:ListItem Value="12">Stock Transfer In</asp:ListItem>
     <asp:ListItem Value="1">Normal POs</asp:ListItem>

   </asp:DropDownList> 
   
    From <asp:TextBox ID="txtFromDate" runat="server"  Columns="10" 
    CssClass="xTextBox" /> 

    <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
     <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false" 
     CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" PopupButtonID="imgOrderDate" />
      <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true" 
      ValidationExpression=".{1,20}$" ControlToValidate="txtFromDate" Display="None" 
      ErrorMessage=" Field is greater than 20 characters" runat="server" /> 
      <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate" 
      HighlightCssClass="xError" /> <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true"
       SetFocusOnError="true" Display="None" ControlToValidate="txtFromDate" Operator="DataTypeCheck" Type="Date"
        ErrorMessage=" Please enter a valid Date datatype" runat="server" /> 
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate" 
        HighlightCssClass="xError" />
         To <asp:TextBox ID="txtToDate" runat="server" Columns="10" CssClass="xTextBox" />
 
    <asp:Image ID="imgShipmentDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
     <ajaxToolkit:CalendarExtender ID="calShipmentDate" EnabledOnClient="true" EnableViewState="false" 
    CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" PopupButtonID="imgShipmentDate" /> <asp:RegularExpressionValidator ID="revShipmentDate" EnableClientScript="true" SetFocusOnError="true" 
     ValidationExpression=".{1,20}$" ControlToValidate="txtToDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipmentDate" TargetControlID="revShipmentDate" HighlightCssClass="xError" /> <asp:CompareValidator ID="cvShipmentDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtToDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipmentDate" TargetControlID="cvShipmentDate" HighlightCssClass="xError" /> 
     <asp:Button id="btnGo" Text="Search" CausesValidation="false" CssClass="xTextBox"
      runat="server" ToolTip="Search The PO list" onclick="btnGo_Click" />&nbsp;
      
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
     <br />
    <br />
    Vendor&nbsp;&nbsp;
    <asp:DropDownList runat="server" ID="ddlVendor" CssClass="xTextBox" 
        DataSourceID="objSupplierList" DataTextField="SupplierName" 
        DataValueField="SupplierID" AppendDataBoundItems="True">
        <asp:ListItem>All Vendor</asp:ListItem>
   </asp:DropDownList> 
   
    <asp:ObjectDataSource ID="objSupplierList" runat="server" 
        SelectMethod="GetSuppliers" TypeName="QI.BLL.Inventory.Supplier">
    </asp:ObjectDataSource>
   
  
    <br />
   
  
    <br />
             <asp:GridView ID="gvwOrderHeader" runat="server" AllowPaging="True" 
                 AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
                 CssClass="grid-view" OnDataBound="gvwOrderHeader_DataBound" 
                 onpageindexchanging="gvwOrderHeader_PageIndexChanging" 
                 OnRowCommand="gvwOrderHeader_RowCommand" 
                 OnRowCreated="gvwOrderHeader_RowCreated" 
                 onrowdatabound="gvwOrderHeader_RowDataBound" PageSize="50">
                 <RowStyle HorizontalAlign="center" />
                 <Columns>
                     <asp:TemplateField HeaderText="SNo">
                         <ItemTemplate>
                             <strong><%# Container.DataItemIndex +1 %> </strong>
                         </ItemTemplate>
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="Order No" SortExpression="OrderNo">
                         <ItemTemplate>
                             <asp:Label ID="lblOrderNo" runat="server" Text='<%# Eval("ORDER NO") %>'></asp:Label>
                         </ItemTemplate>
                         <ItemStyle HorizontalAlign="left" />
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="PO No" SortExpression="PONo">
                         <ItemTemplate>
                             <asp:Label ID="lblPONo" runat="server" Text='<%# Eval("PO NO") %>'></asp:Label>
                         </ItemTemplate>
                         <ItemStyle HorizontalAlign="left" />
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="Item No" SortExpression="PONo">
                         <ItemTemplate>
                             <asp:Label ID="lblItemNo" runat="server" Text='<%# Eval("ITEM NO") %>'></asp:Label>
                         </ItemTemplate>
                         <ItemStyle HorizontalAlign="left" />
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="Order Date" SortExpression="OrderDate">
                         <ItemTemplate>
                             <asp:Label ID="lblOrderDate" runat="server" 
                                 Text='<%# Eval("ORDER DATE", "{0:d}") %>'></asp:Label>
                         </ItemTemplate>
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="Order Type" SortExpression="OrderTypeID">
                         <ItemTemplate>
                             <asp:Label ID="lblOrderType" runat="server" Text='<%# Eval("ORDER TYPE") %>'></asp:Label>
                         </ItemTemplate>
                     </asp:TemplateField>
                     <asp:TemplateField AccessibleHeaderText="SUPPLIER" HeaderText="Supplier" 
                         SortExpression="Supplier">
                         <ItemTemplate>
                             <asp:Label ID="lblSupplier" runat="server" Text='<%# Eval("SUPPLIER") %>'></asp:Label>
                         </ItemTemplate>
                         <ItemStyle HorizontalAlign="Left" />
                     </asp:TemplateField>
                     <asp:TemplateField AccessibleHeaderText="LINE ITEM" HeaderText="Line Item" 
                         SortExpression="Line Item">
                         <ItemTemplate>
                             <asp:Label ID="lblLineItem" runat="server" Text='<%# Eval("LINE ITEM") %>'></asp:Label>
                         </ItemTemplate>
                         <ItemStyle HorizontalAlign="Left" />
                     </asp:TemplateField>
                     <asp:TemplateField AccessibleHeaderText="PROD CODE" HeaderText="Prod Code">
                         <ItemTemplate>
                             <asp:Label ID="lblProdCode" runat="server" Text='<%# Eval("PROD CODE") %>'></asp:Label>
                         </ItemTemplate>
                         <ItemStyle HorizontalAlign="left" />
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="Product">
                         <ItemTemplate>
                             <asp:Label ID="lblProdDesc" runat="server" Text='<%# Eval("PRODUCT") %>'></asp:Label>
                         </ItemTemplate>
                         <ItemStyle HorizontalAlign="left" />
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="Total" 
                         SortExpression="Total">
                         <ItemTemplate>
                             <asp:Label ID="lblTotal" runat="server" 
                                 Text='<%# Eval("TOTAL") %>'></asp:Label>
                         </ItemTemplate>
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="Received" SortExpression="Received">
                         <ItemTemplate>
                             <asp:Label ID="lblReceived" runat="server" Text='<%# Eval("RECEIVED") %>'></asp:Label>
                         </ItemTemplate>
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="Status" SortExpression="Status">
                         <ItemTemplate>
                             <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Status") %>'></asp:Label>
                         </ItemTemplate>
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="ChildID" Visible="False">
                         <ItemTemplate>
                             <asp:Label ID="lblChildID" runat="server" Text='<%# Eval("CHILDID") %>'></asp:Label>
                         </ItemTemplate>
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="SubOrderType" Visible="False">
                         <ItemTemplate>
                             <asp:Label ID="lblSubOrderType" runat="server" 
                                 Text='<%# Eval("SUBORDERTYPE") %>'></asp:Label>
                         </ItemTemplate>
                     </asp:TemplateField>
                     <asp:TemplateField HeaderText="Actions" SortExpression="Action">
                         <ItemTemplate>
                             <asp:LinkButton ID="lnkActions" runat="server" 
                                 Text='<%# CheckNull(Eval("CHILDID")) %>'></asp:LinkButton>
                         </ItemTemplate>
                     </asp:TemplateField>
                 </Columns>
                 <EmptyDataTemplate>
                     <strong>No POs available.</strong>
                 </EmptyDataTemplate>
             </asp:GridView>
   
  
</div>
    <br />
    <br />
        <asp:GridView ID="gvwPOReport" runat="server" PageSize="2"
        BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
        ondatabound="gvwPOReport_DataBound" onrowcommand="gvwPOReport_RowCommand" 
        onrowcreated="gvwPOReport_RowCreated" 
        >
        </asp:GridView>
        </asp:Content>