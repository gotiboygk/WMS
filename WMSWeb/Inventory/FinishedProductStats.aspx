<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="FinishedProductStats.aspx.cs" Inherits="QI.UI.Admin.Admin_ProductSuppliment_Current_stock" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section">
    Product Statistics</div>
    <asp:Button id="btnShowAll" Text="Show All Stock (No ISM)" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Shows only available stock without ISM stock." OnClick="btnShowAll_Click" />
    &nbsp;
    <asp:Button id="btnExport" Text="Export to Excel" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Exports to Excel format" OnClick="btnExport_Click" />
 <br /><br />
 
<asp:GridView id="gvwProductSuppliment" runat="server" CssClass="grid-view" 
OnDataBound="gvwProductSuppliment_DataBound" OnRowCommand="gvwProductSuppliment_RowCommand" 
 EnableViewState="true"
CellSpacing="1" CellPadding="3" BorderWidth="0px" AutoGenerateColumns="False" 
DataKeyNames="ProductSupplimentID" OnRowDataBound="gvwProductSuppliment_RowDataBound">
       <Columns>
             <asp:TemplateField  HeaderText="SNo." >
               <ItemStyle HorizontalAlign="Right" />
                <ItemTemplate>
                  <asp:Literal  ID="lblSNo" runat="server" ></asp:Literal>
                </ItemTemplate>
             </asp:TemplateField>
             <asp:TemplateField  HeaderText="ProdCode" SortExpression="ProductID" >
                <ItemTemplate>
                     <asp:Label ID="lblProductID" Text='<%# Bind("ProductID") %>' runat="server" ></asp:Label> 
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="ProdDesc" SortExpression="ProductID" >
                <ItemTemplate>
                     <%# Eval("ProductName") %> 
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Current Stock">
                <ItemTemplate>
                   <asp:Label runat="server" ID="lblStock" Text="Label"></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="S/T In Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedStockINTR" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Unloaded Qty">
                <ItemTemplate>
                   <asp:Label runat="server" ID="lblReservedStockUnload" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="QC Zone Qty">
                <ItemTemplate>
                   <asp:Label runat="server" ID="lblReservedStockQC" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="SO Qty">
                <ItemTemplate>
                   <asp:Label runat="server" ID="lblReservedStockOG" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="S/T Out Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedStockST" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField> 
             <asp:TemplateField  HeaderText="Cust. pIck Hold Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblCustPick" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>           
            <asp:TemplateField  HeaderText="Total WMS Stock">
                <ItemTemplate>
                   <asp:Label runat="server" ID="lblTotalStock" Text="Label"></asp:Label> 
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Status" SortExpression="Status" >
                <ItemTemplate>
                    <asp:Label ID="lblStatus" Text='<%#  ((QI.AccountStatus)Convert.ToInt32(Eval("Status"))).ToString() %>' runat="server" />
                </ItemTemplate>
            </asp:TemplateField> 
           </Columns>
          <EmptyDataTemplate><strong>No record found for the selected product.</strong></EmptyDataTemplate>
      </asp:GridView>

</asp:Content>