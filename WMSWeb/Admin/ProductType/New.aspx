<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_ProductType_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new ProductType</div>
    <p>Fields with <span class="compulsary">*</span> are required.</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvProductType" runat="server" DataKeyNames="ProductTypeId" 
          AutoGenerateRows="False" DataSourceID="objProductType" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvProductType_ItemCommand">
          <Fields>
            
            <asp:TemplateField  HeaderText="Product Type" SortExpression="ProductType" >
            <HeaderTemplate>
              Product Type  <span class="compulsary">*</span>
            </HeaderTemplate>
            <ItemTemplate>
                    <asp:Label ID="lblProductTypeProperty" Text='<%# Eval("ProductTypeProperty") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtProductTypeProperty" ReadOnly="false" Text='<%# Bind("ProductTypeProperty") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                    
                     <asp:RequiredFieldValidator ID="rfvWareHouseID1" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtProductTypeProperty" Display="None" ErrorMessage=" Please enter product type" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1" TargetControlID="rfvWareHouseID1" HighlightCssClass="xError" />
                    
                    
                    <asp:RegularExpressionValidator ID="revProductTypeProperty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtProductTypeProperty" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevProductTypeProperty" TargetControlID="revProductTypeProperty" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvProductTypeProperty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtProductTypeProperty" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvProductTypeProperty" TargetControlID="cvProductTypeProperty" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Description" SortExpression="Description" >
             
                <ItemTemplate>
                    <asp:Label ID="lblDescription" Text='<%# Eval("Description") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDescription" ReadOnly="false" Text='<%# Bind("Description") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    
                    <asp:RegularExpressionValidator ID="revDescription" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtDescription" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDescription" TargetControlID="revDescription" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDescription" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDescription" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDescription" TargetControlID="cvDescription" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>  
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No  Product Type to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objProductType" runat="server" 
        InsertMethod="InsertProductType" 
        OnInserted="objProductType_Inserted"
        TypeName="QI.BLL.WMS.ProductType" >
        <InsertParameters>
            <asp:Parameter Name="productTypeProperty" Type="String" />
             <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
        <asp:ObjectDataSource ID="objProductTypeList" runat="server" 
    SelectMethod="GetProductTypes"
    TypeName="QI.BLL.WMS.ProductType"></asp:ObjectDataSource>

</asp:Content>