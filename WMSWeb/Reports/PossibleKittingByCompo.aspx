<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="PossibleKittingByCompo.aspx.cs" Inherits="QI.UI.Admin.Reports_PossibleKitting_By_Components" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section1">Possible Kittings By Component</div>
<div id="divNonprint">
<table cellpadding="0" cellspacing="0" border="0" width="100%"><tr><td width="70px">Component Product &nbsp; </td><td><asp:DropDownList ID = "ddlProductName"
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
    </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList" runat="server" TargetControlID="ddlProductName" /> <asp:DropDownList ID = "ddlProductCode" onchange="flipflop(this.value);setTimeout('__doPostBack(\'ctl00$MainContent$ddlProductName\',\'\')', 0)" 
                      DataTextField="ProductID"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true"
                      AppendDataBoundItems="true"
                      runat="server"
                      CssClass="xTextBox" >
                      <asp:ListItem Value="">Search By Code</asp:ListItem>
    </asp:DropDownList>
    
    &nbsp;
       <asp:Button ID="btnPrint" OnClientClick="javascript:return printme();"  ToolTip="Print PO List"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp;
     <asp:Button id="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox" runat="server" 
     ToolTip="Export to Excel" onclick="btnExport_Click"  />


     <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" /> <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
    SelectMethod="GetProductSuppliments"
    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource> </td></tr></table>
  </div> 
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

 function printme() {
     document.getElementById("divNonprint").style.display = "none";
     window.print();
     document.getElementById("divNonprint").style.display = "inline";
     return false;
 }
</script>
<br />
<asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:GridView id="gvwBOM" runat="server" CssClass="grid-view" OnDataBound="gvwBOM_DataBound" OnRowCommand="gvwBOM_RowCommand" OnRowCreated="gvwBOM_RowCreated" CellSpacing="1" CellPadding="3" BorderWidth="0px" AutoGenerateColumns="False" DataKeyNames="ProductID" OnRowDataBound="gvwBOM_RowDataBound">
          <RowStyle HorizontalAlign="center" />
          <Columns>   
             <asp:TemplateField  HeaderText="S No." >
              <ItemTemplate>
                    <%# Container.DataItemIndex +1 %>  
              </ItemTemplate>
            </asp:TemplateField>           
            <asp:TemplateField  HeaderText="Finished Prod" SortExpression="AssemblyID">
             <ItemStyle HorizontalAlign="left" />
                <ItemTemplate>
                 <asp:Label runat="server" ID="lblProduct" Text='<%#Eval("ProductSupplimentByAssemblyID.DefaultLookUpText")%>'></asp:Label>
                </ItemTemplate>                
            </asp:TemplateField>     
            <asp:TemplateField  HeaderText="Finished ProdCode" SortExpression="AssemblyID">
             <ItemStyle HorizontalAlign="left" />
                <ItemTemplate>
                  <%#Eval("ProductSupplimentByAssemblyID.ProductID")%>
                </ItemTemplate>                
            </asp:TemplateField>   
            <asp:TemplateField  HeaderText="Component Prod" >
                <ItemTemplate>
                 
                </ItemTemplate>
            </asp:TemplateField>   
            <asp:TemplateField  HeaderText="Component ProdCode" >
                <ItemTemplate>
                 
                </ItemTemplate>
            </asp:TemplateField>  
            <asp:TemplateField  HeaderText="Component Stock" >
                <ItemTemplate>
                 
                </ItemTemplate>
            </asp:TemplateField> 
             <asp:TemplateField  HeaderText="Req. Qty / FG" >
                <ItemTemplate>
                  <%# Eval("Qty") %>
                </ItemTemplate>
            </asp:TemplateField> 
             <asp:TemplateField  HeaderText="Possible Kittings" >
                <ItemTemplate>
                   
                </ItemTemplate>
            </asp:TemplateField> 
          </Columns>
          <EmptyDataTemplate><strong>No records found.</strong></EmptyDataTemplate>
      </asp:GridView> 
</ContentTemplate>
 <Triggers>
     <asp:AsyncPostBackTrigger ControlID="ddlProductName" />
 </Triggers>
</asp:UpdatePanel>
</asp:Content>