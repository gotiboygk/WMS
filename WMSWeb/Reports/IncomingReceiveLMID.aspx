<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="IncomingReceiveLMID.aspx.cs" Inherits="QI.UI.Admin.Admin_Putaway_receive_lMID_v1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <p></p>    
    <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" 
          AutoGenerateColumns="False" DataSourceID="objOrderLine" 
        BorderStyle="None" BorderWidth="0" onrowdatabound="gvwOrderLine_RowDataBound">
          <RowStyle  Height="50px" HorizontalAlign="center" />
          <Columns>  
           <asp:TemplateField >
             <ItemTemplate> 
                <asp:Image  ID="imgBarcode1" BorderWidth="0" Width="150" Height="100" ImageUrl='<%# GetImagePath(Eval("LMID1")) %>' runat="server" />  
                <asp:Literal ID="ltlText" runat="server"></asp:Literal>
             </ItemTemplate>
           </asp:TemplateField>
</Columns>
<EmptyDataTemplate>
<strong>Please putaway before you print LMID Barcode.</strong>
</EmptyDataTemplate>
</asp:GridView> 
<asp:ObjectDataSource ID="objOrderLine" runat="server" 
        SelectMethod="GetOrderLineByID"
        TypeName="QI.BLL.WMS.OrderLine" >
       <SelectParameters>
         <asp:QueryStringParameter Name="orderLineID" QueryStringField="vikatakavi" />  
     </SelectParameters>   
    </asp:ObjectDataSource>

  <div id="divNonprint">
  <br />
    <asp:Button ID="btnPrint" OnClientClick="javascript:printme();"  ToolTip="Received Goods List"  Text="Print" CssClass="xTextBox" runat="server"/>
      &nbsp; &nbsp;      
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