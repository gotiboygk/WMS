
<%@ Page Title="" Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ProductMatrixView.aspx.cs" Inherits="Admin_AdminReport_ProductMatrixView" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">

    <script language="javascript" type="text/javascript">

        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginRequestHandler)
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler)
        
    function flipflop(src) {
        document.getElementById('<%= ddlProductName.ClientID %>').value = src;
        document.getElementById('<%= ddlProduct.ClientID %>').value = src;
    }
    </script>
    
        <div id="divNonprint">
        <br />
        <br />
                <br />
&nbsp; Item per Page:                     
                  <asp:DropDownList ID="ddlItemsPerPage" runat="server" CssClass="xTextBox" 
                        AutoPostBack="True" 
                        onselectedindexchanged="ddlItemsPerPage_SelectedIndexChanged" >
                   <asp:ListItem Value="100">100</asp:ListItem>
                   <asp:ListItem Value="200">200</asp:ListItem>
                      <asp:ListItem>300</asp:ListItem>
                      <asp:ListItem>400</asp:ListItem>
                      <asp:ListItem>500</asp:ListItem>
                  </asp:DropDownList>               
            &nbsp;&nbsp;&nbsp; 
             
        
            &nbsp;
 
        
            <br />
&nbsp;
            <br />
&nbsp; Product ID:
        <asp:DropDownList ID="ddlProduct" runat="server" 
                DataTextField="ProdCode"
                DataValueField="ProdCode" 
                onchange="flipflop(this.value);">
        </asp:DropDownList>
            &nbsp; 
            Product Name: 
        <asp:DropDownList ID="ddlProductName" runat="server" 
                DataTextField="ProdName"
                DataValueField="ProdCode" 
                onchange="flipflop(this.value);">
        </asp:DropDownList>
            &nbsp;
            <br />
&nbsp;
            <br />
&nbsp; Product Category:
        <asp:DropDownList ID="ddlProductCategory" runat="server"
                DataTextField="CategoryDesc"
                DataValueField="CategoryID">
        </asp:DropDownList>
            &nbsp;&nbsp;&nbsp;
 
        
            <br />
            <br />
            &nbsp; 
             
        <asp:Button id="btnSearch" Text="Search" CausesValidation="False" CssClass="xTextBox"
      runat="server" onclick="btnSearch_Click" 
        meta:resourcekey="btnExportResource1" />
        

            &nbsp; <asp:Button id="btnReset" Text="Reset" CausesValidation="False" CssClass="xTextBox"
      runat="server" onclick="btnReset_Click" 
        meta:resourcekey="btnExportResource1" />
        

            &nbsp;
 
        <asp:Button id="btnExport" Text="Export to Excel" CausesValidation="False" CssClass="xTextBox"
      runat="server" onclick="btnExport_Click" 
        meta:resourcekey="btnExportResource1" />
        

            <br />
            <br />
<asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    
    <asp:Label ID="lblTotalRecords" runat="server" ForeColor="Black" Font-Bold="true"></asp:Label>
    
        <br />
    
    <asp:GridView ID="gvwProductMatrix" runat="server" AllowPaging="True" 
        AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
        CssClass="grid-view" ondatabound="gvwProductMatrix_DataBound" 
        onrowcommand="gvwProductMatrix_RowCommand" 
        onrowcreated="gvwProductMatrix_RowCreated"
        meta:resourcekey="gvwOSListResource1" 
        onpageindexchanging="gvwProductMatrix_PageIndexChanging"
        PagerSettings-Mode="NumericFirstLast" AllowSorting="True" OnSorting="gvwProductMatrix_Sorting">
        <PagerSettings Mode="NumericFirstLast" />
        <Columns>
             <asp:TemplateField HeaderText="No">
                 <ItemTemplate>
                     <strong><%# Container.DataItemIndex +1 %> </strong>
                 </ItemTemplate>
             </asp:TemplateField>
            <asp:TemplateField HeaderText="Product Code" meta:resourcekey="TemplateFieldResource2" SortExpression="Product Code">
                <ItemTemplate>
                    <asp:Label ID="lblProductCode" runat="server" Text='<%# Eval("Product Code") %>' meta:resourcekey="lblProductCodeResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="SOMS Product Name" meta:resourcekey="TemplateFieldResource3" SortExpression="SOMS Product Name">
                <ItemTemplate>
                    <asp:Label ID="lblSOMSProductName" runat="server" Text='<%# Eval("SOMS Product Name") %>' meta:resourcekey="lblSOMSProductNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
             <asp:TemplateField HeaderText="Estore Product Name" meta:resourcekey="TemplateFieldResource3" SortExpression="Estore Product Name">
                <ItemTemplate>
                    <asp:Label ID="lblEstoreProductName" runat="server" Text='<%# Eval("Estore Product Name") %>' meta:resourcekey="lblEstoreProductNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product Category" meta:resourcekey="TemplateFieldResource6" SortExpression="Product Category">
                <ItemTemplate>
                    <asp:Label ID="lblProductCategory" runat="server" Text='<%# Eval("Product Category") %>' meta:resourcekey="lblProductCategoryResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>

         <EmptyDataTemplate>
             <strong>No result.</strong>
         </EmptyDataTemplate>
    </asp:GridView>
   </ContentTemplate>  
         <Triggers>
                 <asp:AsyncPostBackTrigger ControlID="btnSearch" />
                 <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
        </Triggers>    
          
    </asp:UpdatePanel>
    
        <br />
        <br />
 </div>
 
  <ajaxToolkit:UpdatePanelAnimationExtender ID="updPnlExtender" runat="server" TargetControlID="updPanelGrid">
        <Animations>
                  <OnUpdating>
                         <Sequence>
                            <ScriptAction Script="parent.GetActionBlockerModelPopupON();" />
                        </Sequence>
                  </OnUpdating>
                  <OnUpdated>
                         <Sequence>
                            <ScriptAction Script="parent.GetActionBlockerModelPopupOFF();" />
                        </Sequence>
                   </OnUpdated>
        </Animations>
    </ajaxToolkit:UpdatePanelAnimationExtender>
 </asp:Content>

