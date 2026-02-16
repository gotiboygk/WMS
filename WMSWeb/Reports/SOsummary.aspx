<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="SOsummary.aspx.cs" Inherits="QI.UI.Admin.Reports_Outgoing_SOs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
  <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
<div class="Section1">Outgoing Orders</div>
<div id="divNonprint">
    Transaction No. 
    <asp:TextBox ID="txtPONo"  CssClass="xTextBox" runat="server"></asp:TextBox>
    Process No  <asp:TextBox ID="txtBatchNo"  CssClass="xTextBox" runat="server"></asp:TextBox>
    <asp:DropDownList runat="server" ID="ddlPOType" CssClass="xTextBox">
     <asp:ListItem Value="">Search By ALL</asp:ListItem>
     <asp:ListItem Value="2">Normal SO</asp:ListItem>
     <asp:ListItem Value="14">Stock Transfer Out</asp:ListItem>
      <asp:ListItem Value="7">Rep Off pickup</asp:ListItem>
     <asp:ListItem Value="8">Stockiest Pickup</asp:ListItem>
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
     ValidationExpression=".{1,20}$" ControlToValidate="txtToDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipmentDate" TargetControlID="revShipmentDate" HighlightCssClass="xError" /> <asp:CompareValidator ID="cvShipmentDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtToDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipmentDate" TargetControlID="cvShipmentDate" HighlightCssClass="xError" /> <asp:Button id="btnGo" Text="Search" CausesValidation="false" CssClass="xTextBox"
      runat="server" ToolTip="Search The PO list" onclick="btnGo_Click" />&nbsp;
      
       <asp:Button ID="btnPrint" Visible="false" OnClientClick="javascript:printme();"  ToolTip="Print PO List"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp;
<script language="javascript" type="text/javascript">
 
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   return false;
 }
 </script>


    <asp:Button Visible="false" id="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox" runat="server" 
     ToolTip="Export to Excel" onclick="btnExport_Click"  />
     <br /><br />
</div>
<asp:GridView ID="gvwOrderHeader" runat="server" 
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
             <asp:TemplateField  HeaderText="Product"  ItemStyle-HorizontalAlign="Left">             
                <ItemTemplate>
                    <%# Eval("ProductID") %> 
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Product Code"  ItemStyle-HorizontalAlign="Left">  
                <ItemTemplate>
                    <%# Eval("ProdName") %>
                </ItemTemplate>   
            </asp:TemplateField> 
             <asp:TemplateField  HeaderText="No Of Shipments" ><ItemTemplate>
                 <%#Eval("CNT")%>                                                            
            </ItemTemplate>
            </asp:TemplateField>
          </Columns>
           <EmptyDataTemplate>
            <strong>Not Found.</strong>
            </EmptyDataTemplate>   
      </asp:GridView>   
   </asp:Content>