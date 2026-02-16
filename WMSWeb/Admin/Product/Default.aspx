<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_Product_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Product</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New Product" OnClick="btnAdd_Click" />
    <p></p>
    <asp:Literal runat="server" ID="lblPageSizePicker">Items per page:</asp:Literal>
    <asp:DropDownList ID="ddlItemsPerPage" runat="server" CssClass="xTextBox" AutoPostBack="True"
       OnSelectedIndexChanged="ddlItemsPerPage_SelectedIndexChanged">
       <asp:ListItem Value="5">5</asp:ListItem>
       <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
       <asp:ListItem Value="25">25</asp:ListItem>
       <asp:ListItem Value="50">50</asp:ListItem>
       <asp:ListItem Value="100">100</asp:ListItem>
    </asp:DropDownList>
    
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:GridView ID="gvwProduct" runat="server" DataKeyNames="ProdCode" 
          AutoGenerateColumns="False" DataSourceID="objProduct" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwProduct_RowCreated" 
          OnRowCommand="gvwProduct_RowCommand"
          OnDataBound="gvwProduct_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"  Visible='<%# this.IsInRole(QI.Modules.New_Product, QI.AccessLevel.UpdateAccess) %>'   CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" /> <br />
                    <asp:Button ID="btnDelete"  Visible='<%# this.IsInRole(QI.Modules.New_Product, QI.AccessLevel.DeleteAccess) %>'  OnClientClick="return window.confirm('Are you sure you want to delete the specified Product?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Prod Code" SortExpression="ProdCode" >
                <ItemTemplate>
                    <asp:Label ID="lblProdCode" Text='<%# Eval("ProdCode") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>         
            <asp:TemplateField  HeaderText="Prod Name" SortExpression="ProdName" >
                <ItemTemplate>
                    <asp:Label ID="lblProdName" Text='<%# Eval("ProdName") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Mint Name" SortExpression="MintName" >
                <ItemTemplate>
                    <asp:Label ID="lblMintName" Text='<%# Eval("MintName") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>          
            <asp:TemplateField  HeaderText="Discontinued" SortExpression="Discontinued" >
                <ItemTemplate>
                    <asp:Label ID="lblDiscontinued" Text='<%# Eval("Discontinued") %>' runat="server" />
                </ItemTemplate>
            </asp:TemplateField>          
            <asp:TemplateField  HeaderText="Finish Desc" SortExpression="FinishDesc" >
                <ItemTemplate>
                    <asp:Label ID="lblFinishDesc" Text='<%# Eval("FinishDesc") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Gold Content" SortExpression="GoldContent" >
                <ItemTemplate>
                    <asp:Label ID="lblGoldContent" Text='<%# Eval("GoldContent") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Silver Content" SortExpression="SilverContent" >
                <ItemTemplate>
                    <asp:Label ID="lblSilverContent" Text='<%# Eval("SilverContent") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Platinum Content" SortExpression="PlatinumContent" >
                <ItemTemplate>
                    <asp:Label ID="lblPlatinumContent" Text='<%# Eval("PlatinumContent") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Denomination" SortExpression="Denomination" >
                <ItemTemplate>
                    <asp:Label ID="lblDenomination" Text='<%# Eval("Denomination") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Denom Unit" SortExpression="DenomUnit" >
                <ItemTemplate>
                    <asp:Label ID="lblDenomUnit" Text='<%# Eval("DenomUnit") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Mintage" SortExpression="Mintage" >
                <ItemTemplate>
                    <asp:Label ID="lblMintage" Text='<%# Eval("Mintage") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>          
            <asp:TemplateField  HeaderText="Unit Price" SortExpression="UnitPrice" >
                <ItemTemplate>
                    <asp:Label ID="lblUnitPrice" Text='<%# Eval("UnitPrice","{0:f}") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Minting Cost" SortExpression="MintingCost" >
                <ItemTemplate>
                    <asp:Label ID="lblMintingCost" Text='<%# Eval("MintingCost","{0:f}") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>               
            <asp:TemplateField  HeaderText="Prod Group" SortExpression="ProdGroup" >
                <ItemTemplate>
                    <asp:Label ID="lblProdGroup" Text='<%# Eval("ProdGroup") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Stock Alertlevel" SortExpression="StockAlertlevel" >
                <ItemTemplate>
                    <asp:Label ID="lblStockAlertlevel" Text='<%# Eval("StockAlertlevel") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Stock Alert Flag" SortExpression="StockAlertFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblStockAlertFlag" Text='<%# Eval("StockAlertFlag") %>' runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No Products to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </ContentTemplate>
      <Triggers>
         <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
     </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objProduct" runat="server" 
        InsertMethod="InsertProduct" 
        UpdateMethod="UpdateProduct" 
        DeleteMethod="DeleteProduct" 
        SelectMethod="GetProducts" 
        SelectCountMethod="GetProductsCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.Inventory.Product" >
        <DeleteParameters>
            <asp:Parameter Name="prodCode" Type="String" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="prodCode" Type="String" />
            <asp:Parameter Name="prodName" Type="String" />
            <asp:Parameter Name="mintName" Type="String" />
            <asp:Parameter Name="category" Type="String" />
            <asp:Parameter Name="discontinued" Type="Boolean" />
            <asp:Parameter Name="availability" Type="Int32" />
            <asp:Parameter Name="availCode" Type="String" />
            <asp:Parameter Name="finishDesc" Type="String" />
            <asp:Parameter Name="goldContent" Type="String" />
            <asp:Parameter Name="silverContent" Type="String" />
            <asp:Parameter Name="platinumContent" Type="String" />
            <asp:Parameter Name="denomination" Type="Decimal" />
            <asp:Parameter Name="denomUnit" Type="String" />
            <asp:Parameter Name="mintage" Type="Int64" />
            <asp:Parameter Name="designer" Type="String" />
            <asp:Parameter Name="issueDate" Type="DateTime" />
            <asp:Parameter Name="issueAuth" Type="String" />
            <asp:Parameter Name="endorseAuth" Type="String" />
            <asp:Parameter Name="prodTop" Type="String" />
            <asp:Parameter Name="prodSide" Type="String" />
            <asp:Parameter Name="availCV" Type="Boolean" />
            <asp:Parameter Name="availforOrder" Type="Boolean" />
            <asp:Parameter Name="prodImageSide" Type="String" />
            <asp:Parameter Name="prodImageTop" Type="String" />
            <asp:Parameter Name="prodThumbNail" Type="String" />
            <asp:Parameter Name="theme" Type="String" />
            <asp:Parameter Name="edge" Type="String" />
            <asp:Parameter Name="specialFlag" Type="Byte" />
            <asp:Parameter Name="availforCan" Type="Boolean" />
            <asp:Parameter Name="onPromo" Type="Byte" />
            <asp:Parameter Name="unitPrice" Type="Decimal" />
            <asp:Parameter Name="mintingCost" Type="Decimal" />
            <asp:Parameter Name="diameter" Type="String" />
            <asp:Parameter Name="weight" Type="String" />
            <asp:Parameter Name="alertFlag" Type="Boolean" />
            <asp:Parameter Name="alertLevel" Type="Int32" />
            <asp:Parameter Name="currentQuantity" Type="Int64" />
            <asp:Parameter Name="prodGroup" Type="String" />
            <asp:Parameter Name="stockAlertlevel" Type="Int32" />
            <asp:Parameter Name="stockAlertFlag" Type="Boolean" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>