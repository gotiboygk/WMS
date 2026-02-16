<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="wsOutStandingPickup_Report.aspx.cs" Inherits="QI.UI.Admin.Admin_Inventory_StockMovement" Title="Stockist Outstanding Report" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
   <asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section1">Stockist Outstanding Report</div><p></p>
   
   <div id="divNonprint">
             
                IRID <asp:TextBox ID="txtIRID" runat="server"  Columns="8" 
                    CssClass="xTextBox" /> 
                 
                        
              Year From <asp:TextBox ID="txtYear" runat="server"  Columns="4" 
                    CssClass="xTextBox" /> 
                     <asp:RequiredFieldValidator ID="rfvYear" EnableClientScript="true" SetFocusOnError="true" 
                  ControlToValidate="txtYear" Display="None"  ErrorMessage=" Please enter Year" runat="server" /> 
                  <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvYear"  TargetControlID="rfvYear" 
                   HighlightCssClass="xError" /> 
                    <asp:CompareValidator ID="cvYearFrom" EnableClientScript="true" 
                 SetFocusOnError="true" Display="None" ControlToValidate="txtYear" Operator="DataTypeCheck" 
                 Type="Integer" ErrorMessage=" Please enter a valid Integer Value" runat="server" />
                  <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvYearFrom" TargetControlID="cvYearFrom" 
                  HighlightCssClass="xError" /> 
                  Week From <asp:TextBox ID="txtWeekFrom" runat="server"  Columns="2" 
                    CssClass="xTextBox" /> 
                    <asp:RequiredFieldValidator ID="rfvWeekFrom" EnableClientScript="true" SetFocusOnError="true" 
                  ControlToValidate="txtWeekFrom" Display="None"  ErrorMessage=" Please enter Week From" runat="server" /> 
                  <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWeekFrom"  TargetControlID="rfvWeekFrom" 
                   HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvWeekFrom" EnableClientScript="true" 
                 SetFocusOnError="true" Display="None" ControlToValidate="txtWeekFrom" Operator="DataTypeCheck" 
                 Type="Integer" ErrorMessage=" Please enter a valid Integer Value" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWeekFrom" TargetControlID="cvWeekFrom" 
                  HighlightCssClass="xError" /> 
                  Week To <asp:TextBox ID="txtToWeek" runat="server" Columns="2" CssClass="xTextBox" />
                  <asp:RequiredFieldValidator ID="rfvWeekTo" EnableClientScript="true" SetFocusOnError="true" 
                  ControlToValidate="txtToWeek" Display="None"  ErrorMessage=" Please enter Week To" runat="server" /> 
                  <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWeekTo"  TargetControlID="rfvWeekTo" 
                   HighlightCssClass="xError" />
                   <asp:CompareValidator ID="cvToWeek" EnableClientScript="true" 
                 SetFocusOnError="true" Display="None" ControlToValidate="txtToWeek" Operator="DataTypeCheck" 
                 Type="Integer" ErrorMessage=" Please enter a valid Integer Value" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvToWeek" TargetControlID="cvToWeek" 
                  HighlightCssClass="xError" /> 
     
     <asp:Button id="btnGo" Text="Search" CausesValidation="true" CssClass="xTextBox"
      runat="server" ToolTip="Search The Product Movement" onclick="btnGo_Click" /> 
      &nbsp;
      <asp:Button id="btnExport" Text="Export to Excel" CausesValidation="false" CssClass="xTextBox"
      runat="server" ToolTip="Export The result to Excel" onclick="btnExport_Click" style="display: none;"/> 
      &nbsp;
      <asp:Button ID="btnPrint" OnClientClick="return printme();"  ToolTip="Print"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp; 
  <br /><br />
  </div>
  
   <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>      
      
      <asp:GridView OnDataBound="gvwUser_DataBound" 
            OnRowCommand="gvwUser_RowCommand" 
            OnRowCreated="gvwUser_RowCreated" 
         ID="gvwStockMovement" runat="server" BorderWidth="0px" CellPadding="3" 
          CellSpacing="1" CssClass="grid-view" onrowdatabound="gvwStockMovement_RowDataBound" ><EmptyDataTemplate>
<strong>No outstanding shipment to show.</strong>
</EmptyDataTemplate>
<Columns>
    <asp:TemplateField  HeaderText="SNo" >
              <ItemTemplate>
                 <strong>
                    <%# Container.DataItemIndex +1 %>                
                  </strong>                         
              </ItemTemplate>
            </asp:TemplateField> 
</Columns>
</asp:GridView>

 </ContentTemplate>
        <Triggers>
          <asp:AsyncPostBackTrigger ControlID="btnGo" />  
          <asp:PostBackTrigger ControlID="btnExport" />      
        </Triggers>                   
    </asp:UpdatePanel>
     <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    
    
    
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
</script>
     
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