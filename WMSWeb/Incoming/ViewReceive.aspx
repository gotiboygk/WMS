<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ViewReceive.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_SOView" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Unload History</div>
    <div id="divNonprint">
    <asp:Button ID="btnPrint" OnClientClick="javascript:printme();"  ToolTip="Unloaded Goods list"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp;
        &nbsp;
     <asp:Button id="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox" runat="server" 
           ToolTip="Export to Excel" onclick="btnExport_Click"  />
           &nbsp;<asp:Button ID="btnClose" OnClientClick="parent.CloseParentModelPopup();" Text="Close" CssClass="xTextBox" runat="server" />
 </div>  
    <p></p>   
    <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" 
          AutoGenerateColumns="False" 
          BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwOrderLine_RowCreated" 
          OnRowCommand="gvwOrderLine_RowCommand"
          OnDataBound="gvwOrderLine_DataBound" >
          <RowStyle HorizontalAlign="center" />
          <Columns>
<asp:TemplateField  HeaderText="SNo" SortExpression="PutAwayQuantity" ><ItemTemplate>
 <%# Container.DataItemIndex +1 %>                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  HeaderText="Trans ID" ><ItemTemplate>
                    <%#Eval("OrderHeaderByOrderHeaderID.OrderNo")%>                
</ItemTemplate>
</asp:TemplateField>  
 <asp:TemplateField  HeaderText="Receive Date" >
 <ItemTemplate>
    <%#Eval("OrderHeaderByOrderHeaderID.OrderDate","{0:d}")%>                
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
<strong>No history found.</strong>
</EmptyDataTemplate>
</asp:GridView> <asp:ObjectDataSource ID="objOrderLine" runat="server" 
        SelectMethod="GetOrderLinesParentID"
        SelectCountMethod="GetOrderLinesParentIDCount"  
        TypeName="QI.BLL.WMS.OrderLine" >
       <SelectParameters>
       <asp:QueryStringParameter Name="orderLineID" QueryStringField="vikatakavi" Type="Int64" />
     </SelectParameters>   
    </asp:ObjectDataSource> 
    <br />
    <br />  
    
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