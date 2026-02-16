<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="PossibleKittings.aspx.cs" Inherits="QI.UI.Admin.Admin_WMS_SO" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section1">Possible Kitting</div>
<div id="divNonprint">
<table cellpadding="0" cellspacing="0" border="0" width="100%">
  <tr>
    <td width="70px">
      Finished Product &nbsp;
    </td>
    <td>
      <asp:DropDownList ID = "ddlProductName"
                      OnSelectedIndexChanged="ddlProduct_SelectedIndexChanged"
                      onchange="flipflop(this.value);" 
                      DataTextField="DefaultLookUpText"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true"
                      AutoPostBack="true"
                      AppendDataBoundItems="true"
                      runat="server"
                      CssClass="xTextBox">
                      <asp:ListItem Value="">Search Products(By Name)</asp:ListItem>
    </asp:DropDownList> 
    <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList" runat="server" TargetControlID="ddlProductName" />
    <asp:DropDownList ID = "ddlProductCode" onchange="flipflop(this.value);setTimeout('__doPostBack(\'ctl00$MainContent$ddlProductName\',\'\')', 0)" 
                      DataTextField="ProductID"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true"
                      AppendDataBoundItems="true"
                      runat="server"
                      CssClass="xTextBox" >
                      <asp:ListItem Value="">Search By Code</asp:ListItem>
    </asp:DropDownList> 
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
   <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
    SelectMethod="GetProductSuppliments"
    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>   
  
  &nbsp;
   <asp:Button ID="btnPrint" OnClientClick="javascript:return printme();"  ToolTip="Print PO List"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp;
     <asp:Button id="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox" runat="server" 
     ToolTip="Export to Excel" onclick="btnExport_Click"  />
     <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
      <ProgressTemplate>
        <img border="0" src="../Images/Global/ProgressIndicator.gif" />
      </ProgressTemplate>
   </asp:UpdateProgress>  
   
     
    </td> 
  </tr>
  <tr>
   <td colspan="2">&nbsp
  </td>
  </tr>
 </table>
 </div> 
 <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
  <ContentTemplate>  
  <asp:Label ForeColor="Red" runat="server" ID="lblMsg" ></asp:Label>
    <table cellpadding="0" id="tblBOM" cellspacing="0" border="0" width="100%">     
      <tr>
       <td colspan="2">
        <br />
            <asp:GridView ID="gvwInventoryCombo" runat="server"
                      AutoGenerateColumns="False" 
                       BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
                      OnRowCreated="gvwInventoryCombo_RowCreated" 
                      OnRowCommand="gvwInventoryCombo_RowCommand"
                      OnDataBound="gvwInventoryCombo_DataBound" 
                       onrowdatabound="gvwInventoryCombo_RowDataBound"   >
                      <Columns>                     
                      <asp:TemplateField  HeaderText="SNo" >
                        <ItemTemplate>
                          <%#  Container.DataItemIndex + 1 %>
                        </ItemTemplate>
                      </asp:TemplateField>  
                      <asp:TemplateField  HeaderText="Component Prod" >
                            <ItemTemplate>
                                <%# Eval("ProductSupplimentByProductID.ProductName").ToString() %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  HeaderText="Component ProdCode" >
                            <ItemTemplate>
                                <%#  Eval("ProductSupplimentByProductID.ProductID") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField  HeaderText="Finished Prod" >
                            <ItemTemplate>
                               <%# Eval("ProductSupplimentByAssemblyID.ProductName")%>
                            </ItemTemplate>
                        </asp:TemplateField> 
                        <asp:TemplateField  HeaderText="Finished ProdCode" >
                            <ItemTemplate>
                               <%#  Eval("ProductSupplimentByAssemblyID.ProductID") %>
                            </ItemTemplate>
                        </asp:TemplateField> 
                        <asp:TemplateField  HeaderText="Qty/Parent Prod" >
                            <ItemTemplate>
                               <%# Eval("Qty")%>
                            </ItemTemplate>                     
                        </asp:TemplateField>                   
                        <asp:TemplateField  HeaderText="Qty/Final Prod" >
                            <ItemTemplate>
                               <%# Eval("RootQty")%>
                            </ItemTemplate>                     
                        </asp:TemplateField>      
                        <asp:TemplateField  HeaderText="Level in BOM" >
                            <ItemTemplate>
                               <%# Eval("Level")%>
                            </ItemTemplate>                     
                        </asp:TemplateField>    
                        <asp:TemplateField  HeaderText="Available Qty" >
                            <ItemTemplate>
                            </ItemTemplate>                     
                        </asp:TemplateField>      
                         <asp:TemplateField  HeaderText="Possible Kittings" >
                            <ItemTemplate>
                            </ItemTemplate>                     
                        </asp:TemplateField>      
                      </Columns>
                      <EmptyDataTemplate><strong>No BOM products are available.</strong></EmptyDataTemplate>
                  </asp:GridView> 
                  <br /> 
                 
       </td>
      </tr>
      <tr>
        <td colspan="2">         
        </td>
      </tr>
      <tr>
        <td colspan="2">                 
             <asp:ImageMap visible="false" ID="impBOM" runat="server" OnClick="impBOM_Click"></asp:ImageMap>
        </td>
      </tr>
    </table>
 </ContentTemplate>
  <Triggers>
     <asp:AsyncPostBackTrigger ControlID="ddlProductName" />
 </Triggers>
</asp:UpdatePanel> 
<script language="javascript" type="text/javascript">
 function flipflop(src)
 {
    document.getElementById("ctl00_MainContent_ddlProductCode").value= src;
    document.getElementById("ctl00_MainContent_ddlProductName").value= src;
 }
 
  function flipflop1(src)
 {
    document.getElementById("ctl00_MainContent_ddlProductCode1").value= src;
    document.getElementById("ctl00_MainContent_ddlProductName1").value= src;
 } 
 
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   return false;
 }
</script>
</asp:Content>