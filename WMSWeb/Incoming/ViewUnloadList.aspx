<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ViewUnloadList.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_POView" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Unload List</div>  
      <div id="divNonprint">
    <asp:Button ID="btnPrint" OnClientClick="javascript:printme();"  ToolTip="Unloaded Goods list"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp;
    &nbsp;<asp:Button ID="btnClose" OnClientClick="parent.CloseParentModelPopup();" Text="Close" CssClass="xTextBox" runat="server" />
       </div>   
    <p></p>
   <strong>&nbsp;</strong>
    <br /><asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" 
          AutoGenerateColumns="False" DataSourceID="objOrderHeader"
          BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwOrderHeader_RowCreated" 
          OnRowCommand="gvwOrderHeader_RowCommand"
          OnDataBound="gvwOrderHeader_DataBound" >
          <RowStyle HorizontalAlign="center" />
          <Columns>
             <asp:TemplateField  HeaderText="Order No" SortExpression="OrderNo" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Recieved Date" SortExpression="OrderDate" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Order Type" SortExpression="OrderTypeID">
                <ItemTemplate>
                    <%#Eval("OrderTypeByOrderTypeID.DefaultLookUpText")%>
                </ItemTemplate>               
            </asp:TemplateField>           
                   
            <asp:TemplateField  HeaderText="Combo Prod" SortExpression="IsBOM" >
                <ItemTemplate>
                    <asp:CheckBox id="chkIsBOM"  Enabled="false" Checked='<%# Eval("IsBOM") %>' runat="server"/>
                </ItemTemplate>
            </asp:TemplateField>          
            <asp:TemplateField  HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    <%#Eval("OrderStatusByStatus.DefaultLookUpText")%>
                </ItemTemplate>              
            </asp:TemplateField>         
          </Columns>
      </asp:GridView> <asp:ObjectDataSource ID="objOrderHeader" runat="server" 
        SelectMethod="GetOrderHeaderByID"  
        TypeName="QI.BLL.WMS.OrderHeader" > 
     <SelectParameters>
       <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" Type="Int64" />
     </SelectParameters>       
    </asp:ObjectDataSource> 
    <br />
   
     <br />
    <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" 
          AutoGenerateColumns="False" 
          BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwOrderLine_RowCreated" 
          OnRowCommand="gvwOrderLine_RowCommand"
          OnDataBound="gvwOrderLine_DataBound" >
          <RowStyle HorizontalAlign="center" />
          <Columns>
<asp:TemplateField  HeaderText="Trans ID" SortExpression="BatchNo" ><ItemTemplate>
   <%# Eval("OrderHeaderByOrderHeaderID.OrderNo") %>
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Recieved Date" SortExpression="BatchNo" ><ItemTemplate>
<%# Eval("OrderHeaderByOrderHeaderID.OrderDate", "{0:d}") %>
</ItemTemplate>
</asp:TemplateField>  
<asp:TemplateField  HeaderText="Doc No" >
 <ItemTemplate>
      <%#Eval("OrderHeaderByOrderHeaderID.DocumentReference")%>                
</ItemTemplate>
</asp:TemplateField>
 <asp:TemplateField  HeaderText="Extn Ref No" >
 <ItemTemplate>
      <%#Eval("OrderHeaderByOrderHeaderID.ExternalReference")%>                
</ItemTemplate>
</asp:TemplateField> 
 <asp:TemplateField  HeaderText="AWB No" >
 <ItemTemplate>
      <%#Eval("OrderHeaderByOrderHeaderID.ForwardOrderRef")%>                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Prododuct" SortExpression="ProductSupplimentID">
<ItemStyle HorizontalAlign="left" />
<ItemTemplate>

                    <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>        
   <asp:TemplateField  HeaderText="Sub Product" SortExpression="SubProductSupplimentID">
   <ItemStyle HorizontalAlign="left" />
       <ItemTemplate>
                    <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Qty" SortExpression="Quantity" ><ItemTemplate>
                    <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server" ></asp:Label> <%#Eval("UnitOfMeasureBySUOM.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Status" SortExpression="Status"><ItemTemplate>
                    <%#Eval("Status")%>
                
</ItemTemplate>
</asp:TemplateField>

</Columns>
<EmptyDataTemplate>
<strong>No  Order Lines to show.</strong>
</EmptyDataTemplate>
</asp:GridView>
    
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