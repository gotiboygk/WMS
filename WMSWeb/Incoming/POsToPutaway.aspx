<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="POsToPutaway.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_PendingPOs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section">QC / Putaway</div>
<p></p>
Search by Transaction No <asp:TextBox ID="txtSearch" CssClass="xTextBox" runat="server"></asp:TextBox> 
<asp:Button ID="btnSearch" CssClass="xTextBox"  OnClick="btnSearch_Click" runat="server" Text="Search" />
<p></p>
<asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" 
          AutoGenerateColumns="False" DataSourceID="objOrderHeader" 
          BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwOrderHeader_RowCreated" 
          OnRowCommand="gvwOrderHeader_RowCommand"
          OnDataBound="gvwOrderHeader_DataBound"
           onselectedindexchanged="gvwOrderHeader_SelectedIndexChanged" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnSelect"    CommandName="Select" Text="Put Away" CssClass="xTextBox" runat="server" />                    
                </ItemTemplate>
             </asp:TemplateField>            
             <asp:TemplateField  HeaderText="Trans ID" SortExpression="OrderNo" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Trans Date" SortExpression="OrderDate" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Order Type" SortExpression="OrderTypeID">
                <ItemTemplate>
                    <%#Eval("OrderTypeByOrderTypeID.DefaultLookUpText")%>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    <%#Eval("OrderStatusByStatus.DefaultLookUpText")%>
                </ItemTemplate>              
            </asp:TemplateField> 
          </Columns>
         <EmptyDataTemplate>
<strong>No Goods Under QC to show.</strong>
</EmptyDataTemplate>  
      </asp:GridView> 
      <asp:ObjectDataSource ID="objOrderHeader" runat="server" 
        SelectMethod="GetOrderHeadersStatus" 
        TypeName="QI.BLL.WMS.OrderHeader" > 
     <SelectParameters>
        <asp:Parameter Name="statusID" Type="Byte" DefaultValue="9" /> 
        <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64"  />
     </SelectParameters>       
    </asp:ObjectDataSource> 
   

</asp:Content>