<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="StockRelocationReport.aspx.cs" Inherits="QI.UI.Admin.Admin_Print_LMID_putaway_incoming" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section1">Stock Relocation</div>
     <div id="divNonprint">
       Transaction No <asp:TextBox ID="txtTransaction" CssClass="xTextBox" runat="server" ></asp:TextBox> &nbsp;
       Date From <asp:TextBox ID="txtFromDate" runat="server" Text='<%# Bind("OrderDate", "{0:d}") %>' Columns="10" CssClass="xTextBox" /> 
             <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" /> 
             <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" PopupButtonID="imgOrderDate" /> 
             <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtFromDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> 
             <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate" HighlightCssClass="xError" />
              <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtFromDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
              <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate" HighlightCssClass="xError" />
          &nbsp; Date To    
             <asp:TextBox ID="txtDateTo" runat="server"  Columns="10" CssClass="xTextBox" /> 
             <asp:Image ID="imgOrderDate1" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" /> 
             <ajaxToolkit:CalendarExtender ID="calOrderDate1" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtDateTo" PopupButtonID="imgOrderDate1" /> 
             <asp:RegularExpressionValidator ID="revOrderDate1" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtDateTo" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> 
             <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate1" TargetControlID="revOrderDate1" HighlightCssClass="xError" />
              <asp:CompareValidator ID="cvOrderDate1" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDateTo" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
              <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate1" TargetControlID="cvOrderDate1" HighlightCssClass="xError" />
              
     <asp:Button id="btnGo" Text="Search" CausesValidation="true" CssClass="xTextBox"
      runat="server" ToolTip="Search The Putaway List" onclick="btnGo_Click" /> 
      <asp:Button id="btnExport" Text="Export to Excel" CausesValidation="false" CssClass="xTextBox"
      runat="server" ToolTip="Export The result to Excel" onclick="btnExport_Click" /> 
      &nbsp;&nbsp;
      <asp:Button ID="Button1" OnClientClick="return printme();"  ToolTip="Print"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp; 
  <p></p>
  </div>
    
    <script language="javascript">
		 function AddTHEAD(){
		     var table = document.getElementById("ctl00_MainContent_gvwOrderLine"); 
		     if(table != null)  {
		         var head = document.createElement("THEAD");
		         head.style.display = "table-header-group";
		         head.appendChild(table.rows[0]);
		         table.insertBefore(head, table.childNodes[0]); 
		       }
		    }
		    
		    window.onload = function() { AddTHEAD()};
		</script>
		
   
    
    <asp:GridView ID="gvwOrderLine" runat="server"  
          AutoGenerateColumns="False" 
          BorderWidth="1px" CellPadding="0" CellSpacing="0"
          onrowdatabound="gvwOrderLine_RowDataBound" Width="100%" onrowcreated="gvwOrderLine_RowCreated" >
          <RowStyle  Height="50px" HorizontalAlign="center" />
          <Columns> 
           <asp:TemplateField  HeaderText="Trans. Date" >
             <ItemStyle HorizontalAlign="Left" />
            <ItemTemplate>          
               &nbsp; <%#Eval("TransactionDate", "{0:d}")%>       
            </ItemTemplate>
            </asp:TemplateField>  
           <asp:TemplateField  HeaderText="Trans. No" >
             <ItemStyle HorizontalAlign="Left" />
            <ItemTemplate>          
               &nbsp; <%#Eval("OrderNo")%>       
            </ItemTemplate>
            </asp:TemplateField>
                  
        <asp:TemplateField  HeaderText="Product" SortExpression="SubProductSupplimentID">
         <ItemStyle HorizontalAlign="Left" />
        <ItemTemplate>          
           &nbsp; <%#Eval("ProdName")%>       
        </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField   HeaderText="Product Code" >
          <ItemTemplate>
             <%#Eval("ProductID")%>
          </ItemTemplate>
        </asp:TemplateField>
       <asp:TemplateField   HeaderText="Batch No" >
          <ItemTemplate>
             <%#Eval("BatchNo")%>
          </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField   HeaderText="Lot No" >
          <ItemTemplate>
             <%#Eval("LotNo")%>
          </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="From Location"  SortExpression="Status" >
        <ItemTemplate >
            <strong>
              <%#Eval("FromLoc")%>
            </strong>           
         </ItemTemplate>
         </asp:TemplateField>
        <asp:TemplateField HeaderText="To Location"  SortExpression="Status" >
        <ItemTemplate >
            <strong>
              <%#Eval("ToLoc")%>
            </strong>           
         </ItemTemplate>
         </asp:TemplateField>
       <asp:TemplateField HeaderText="Qty">
         <ItemTemplate>
            <%#Eval("Quantity")%>
         </ItemTemplate>
       </asp:TemplateField>
       <asp:TemplateField HeaderText="S. Type">
         <ItemTemplate> 
           <%#Eval("StorageType")%>
         </ItemTemplate>
       </asp:TemplateField>
       <asp:TemplateField HeaderText="User">
         <ItemTemplate> 
           <%#Eval("FullName")%>
         </ItemTemplate>
       </asp:TemplateField>
</Columns>
<EmptyDataTemplate>
<strong>No Stock Relocation Details to show.</strong>
</EmptyDataTemplate>
</asp:GridView> 
<br />
<div align="center">
  <asp:Label ID="lblTotal" runat="server" ></asp:Label>
</div>
<hr />
<br />
<strong>Printed: </strong><%= DateTime.Now.ToString() %>

 
    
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