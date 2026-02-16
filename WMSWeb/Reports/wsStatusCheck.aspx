<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="wsStatusCheck.aspx.cs" Inherits="QI.UI.Admin.Admin_Inventory_StockMovement" Title="Status Check" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
   <asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section1">Shipment Status Report</div><p></p>
   
   <div id="divNonprint">
     Report Type 
     <asp:DropDownList ID="ddlRptType" runat="server" >
      <asp:ListItem Value="0" >Summary</asp:ListItem>
      <asp:ListItem Value="1" >Detailed</asp:ListItem>
     </asp:DropDownList>
     
     Check Type 
     <asp:DropDownList ID="ddlCheckType" runat="server" AutoPostBack="true" 
           onselectedindexchanged="ddlCheckType_SelectedIndexChanged" >
      <asp:ListItem Value="1" >IRID</asp:ListItem>
      <asp:ListItem Value="2" >Shipno</asp:ListItem>
     </asp:DropDownList>
     
     Status 
     <asp:DropDownList runat="server" ID="ddlStatus" >
         <asp:ListItem Value="0" >ALL</asp:ListItem>
         <asp:ListItem Value="1" >HOLD</asp:ListItem>
         <asp:ListItem Value="2" >Normal OS</asp:ListItem>
     </asp:DropDownList>
    <asp:Label ID="lblSearchType" runat="server" Text="IRID"/>
        
        <asp:TextBox ID="txtSearch" CssClass="xTextBox" runat="server"></asp:TextBox> 
        <asp:RegularExpressionValidator   ValidationGroup="vShip" ID="revSearchShip" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtSearch" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSearchShip" TargetControlID="revSearchShip" HighlightCssClass="xError" />
        <asp:CompareValidator   ValidationGroup="vShip" ID="cvSearchShip" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSearch" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSearchShip" TargetControlID="cvSearchShip" HighlightCssClass="xError" />
    
 
       <asp:TextBox ID="txtIRID" CssClass="xTextBox" runat="server"></asp:TextBox> 
    
     Bulk Ship Nos 
     <asp:FileUpload  CssClass="xTextBox"  ID="fuExcel" runat="server" /> &nbsp;
     
     <asp:Button ID="btnDownload" CssClass="xTextBox"  Text="Download Search Template" runat="server"
     onclick="btnDownload_Click"></asp:Button> 
     &nbsp;
     <asp:Button id="btnGo" Text="Search" CausesValidation="true" CssClass="xTextBox"
      runat="server" ToolTip="Search The Product Movement" onclick="btnGo_Click" /> 
      <asp:Button id="btnExport" Text="Export to Excel" CausesValidation="false" CssClass="xTextBox"
      runat="server" ToolTip="Export The result to Excel" onclick="btnExport_Click" /> 
      &nbsp;&nbsp;
      <asp:Button ID="btnPrint" OnClientClick="return printme();"  ToolTip="Print"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp; 
  <br /><br />
  </div>
   
      <asp:GridView OnDataBound="gvwUser_DataBound" 
            OnRowCommand="gvwUser_RowCommand" 
            OnRowCreated="gvwUser_RowCreated" EnableViewState="true"  
         ID="gvwStockMovement" runat="server" BorderWidth="0px" CellPadding="3" 
          CellSpacing="1" CssClass="grid-view" onrowdatabound="gvwStockMovement_RowDataBound" ><EmptyDataTemplate>
<strong>No Records found.</strong>
</EmptyDataTemplate>
<Columns>
    <asp:TemplateField  HeaderText="SNo" >
      <ItemTemplate>
         <strong>
            <%# Container.DataItemIndex +1 %>                
          </strong>                         
      </ItemTemplate>
    </asp:TemplateField> 
     <asp:TemplateField  HeaderText="Batch No" >
      <ItemTemplate>
         
      </ItemTemplate>
    </asp:TemplateField> 
</Columns>
</asp:GridView>

<script language="javascript" type="text/javascript">
 function flipflop(src)
 {   
     document.getElementById("ctl00_MainContent_ddlProductCode").value=src; 
     document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value=src;
 }
 
 function hideshow(src)
 {
   document.getElementById("ctl00_MainContent_btnExport").style.display=src;

}
function printme() {
    document.getElementById("divNonprint").style.display = "none";
    window.print();
    document.getElementById("divNonprint").style.display = "inline";
    return false;
}
</script>
     
<%-- <script language="javascript" type="text/javascript">


 </script>--%>
</asp:Content>