<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_Category_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new Category</div>
    <p>Fields with <span class="compulsary">*</span> are required.</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvCategory" runat="server" DataKeyNames="CategoryID" 
          AutoGenerateRows="False" DataSourceID="objCategory" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvCategory_ItemCommand">
          <Fields>
            
            <asp:TemplateField  HeaderText="Category" SortExpression="Category" >
            <HeaderTemplate>
              Category  <span class="compulsary">*</span>
            </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblCategoryProperty" Text='<%# Eval("CategoryProperty") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtCategoryProperty" ReadOnly="false" Text='<%# Bind("CategoryProperty") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvCategory" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtCategoryProperty" Display="None" ErrorMessage=" Please Enter Category name" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvCategory" TargetControlID="rfvCategory" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revCategoryProperty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtCategoryProperty" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCategoryProperty" TargetControlID="revCategoryProperty" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCategoryProperty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCategoryProperty" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCategoryProperty" TargetControlID="cvCategoryProperty" HighlightCssClass="xError" />
                   <br />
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
          <EmptyDataTemplate><strong>No Category to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objCategory" runat="server" 
        InsertMethod="InsertCategory" 
        OnInserted="objCategory_Inserted"
        TypeName="QI.BLL.WMS.Category" >
        <InsertParameters>
            <asp:Parameter Name="categoryProperty" Type="String" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
        <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource>

</asp:Content>