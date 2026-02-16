
<%@ Page Title="" Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="WarehouseMatrixProduct.aspx.cs" Inherits="Admin_AdminReport_WarehouseMatrixProduct" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
        <div id="divNonprint">
        <br />
        <br />
                <br />
            &nbsp;

    
    <asp:Label ID="lblTotalRecords" runat="server" ForeColor="Black" Font-Bold="true"></asp:Label>
    
        <br />
    
    <asp:GridView ID="gvwProductMatrix" runat="server" 
        AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
        CssClass="grid-view" ondatabound="gvwProductMatrix_DataBound" 
        onrowcommand="gvwProductMatrix_RowCommand" 
        onrowcreated="gvwProductMatrix_RowCreated"
        meta:resourcekey="gvwOSListResource1">

        <Columns>
             <asp:TemplateField HeaderText="No">
                 <ItemTemplate>
                     <strong><%# Container.DataItemIndex +1 %> </strong>
                 </ItemTemplate>
             </asp:TemplateField>
             <asp:TemplateField HeaderText="Product Category" 
                meta:resourcekey="TemplateFieldResource6">
                <ItemTemplate>
                    <asp:Label ID="lblProductCategory" runat="server" Text='<%# Eval("Product Category") %>' 
                        meta:resourcekey="lblProductCategoryResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product Code" meta:resourcekey="TemplateFieldResource2">
                <ItemTemplate>
                    <asp:Label ID="lblProductCode" runat="server" Text='<%# Eval("Product Code") %>' 
                        meta:resourcekey="lblProductCodeResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="SOMS Product Name" meta:resourcekey="TemplateFieldResource3">
                <ItemTemplate>
                    <asp:Label ID="lblSOMSProductName" runat="server" Text='<%# Eval("SOMS Product Name") %>' 
                        meta:resourcekey="lblSOMSProductNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
             <asp:TemplateField HeaderText="Estore Product Name" meta:resourcekey="TemplateFieldResource3">
                <ItemTemplate>
                    <asp:Label ID="lblEstoreProductName" runat="server" Text='<%# Eval("Estore Product Name") %>' 
                        meta:resourcekey="lblEstoreProductNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            
        </Columns>

         <EmptyDataTemplate>
             <strong>No result.</strong>
         </EmptyDataTemplate>
    </asp:GridView>
  
        <br />
        <br />
 </div>
 
 
 </asp:Content>

