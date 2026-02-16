<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_Role_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new Role</div>
    
    <p>Fields with <span class="compulsary">*</span> are required.</p>

    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
<asp:DetailsView id="dtvRole" runat="server" OnItemCommand="dtvRole_ItemCommand" 
DefaultMode="Insert" CssClass="DetailsView" DataSourceID="objRole" 
AutoGenerateRows="False" DataKeyNames="RoleID" 
OnItemInserting="dtvRole_ItemInserting">
          <Fields>
            
            <asp:TemplateField  SortExpression="Name" >
              <HeaderTemplate>
                 Name <span class="compulsary">*</span>
              </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblName" Text='<%# Eval("Name") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtName" ReadOnly="false" Text='<%# Bind("Name") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                     <asp:RequiredFieldValidator ID="rfvName" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtName" Display="None" ErrorMessage=" Please Role Name" runat="server" />
                     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvName" TargetControlID="rfvName" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revName" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtName" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevName" TargetControlID="revName" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvName" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtName" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvName" TargetControlID="cvName" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Description" SortExpression="Description" >
                <ItemTemplate>
                    <asp:Label ID="lblDescription" Text='<%# Eval("Description") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDescription" ReadOnly="false" Text='<%# Bind("Description") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="255" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDescription" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,255}$" ControlToValidate="txtDescription" Display="None" ErrorMessage=" Field is greater than 255 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDescription" TargetControlID="revDescription" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDescription" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDescription" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDescription" TargetControlID="cvDescription" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Roles to show.</strong></EmptyDataTemplate>
      </asp:DetailsView> 
</ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objRole" runat="server" 
        InsertMethod="InsertRole" 
        OnInserted="objRole_Inserted"
        TypeName="QI.BLL.WMS.Role" >
        <InsertParameters>
            <asp:Parameter Name="name" Type="String" />
            <asp:Parameter Name="description" Type="String" />
            <asp:Parameter Name="updatedBy" Type="Int32" />
            <asp:Parameter Name="updatedDate" Type="DateTime" />
        </InsertParameters>
    </asp:ObjectDataSource>
</asp:Content>