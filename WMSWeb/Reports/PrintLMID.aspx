<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="PrintLMID.aspx.cs" Inherits="QI.UI.Admin.Admin_Print_LMID" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <p></p>    
    <asp:GridView ID="gvwOrderLine" runat="server"  onrowdatabound="gvwOrderLine_RowDataBound"
          AutoGenerateColumns="False"  BorderStyle="None" BorderWidth="0">
          <RowStyle  Height="50px" HorizontalAlign="center" />
          <Columns>  
           <asp:TemplateField >
             <ItemTemplate> 
                <asp:Image  ID="imgBarcode1" BorderWidth="0" Width="150" Height="100" ImageUrl='<%# GetImagePath(Eval("LMID")) %>' runat="server" />  
                <asp:Literal ID="ltlText" runat="server"></asp:Literal>
             </ItemTemplate>
           </asp:TemplateField>
</Columns>
<EmptyDataTemplate>
<strong>No Putaway LMIDs to show.</strong>
</EmptyDataTemplate>
</asp:GridView> 


  <div id="divNonprint">
  <br />
    <asp:Button ID="btnPrint" OnClientClick="javascript:printme();"  ToolTip="Received Goods List"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp;
        &nbsp;      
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