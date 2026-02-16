<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_StorageType_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new StorageType</div>
    <p>Fields with <span class="compulsary">*</span> are required.</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvStorageType" runat="server" DataKeyNames="StorageTypeID" 
          AutoGenerateRows="False" DataSourceID="objStorageType" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvStorageType_ItemCommand">
          <Fields>
            
            <asp:TemplateField   SortExpression="StorageType" >
                <HeaderTemplate>
                   Storage Type  <span class="compulsary">*</span>   
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblStorageTypeProperty" Text='<%# Eval("StorageTypeProperty") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtStorageTypeProperty" ReadOnly="false" Text='<%# Bind("StorageTypeProperty") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvProductTypeProperty" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtStorageTypeProperty" Display="None" ErrorMessage=" Please Enter Storage Type" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProductTypeProperty" TargetControlID="rfvProductTypeProperty" HighlightCssClass="xError" />                    
                    <asp:RegularExpressionValidator ID="revStorageTypeProperty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtStorageTypeProperty" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevStorageTypeProperty" TargetControlID="revStorageTypeProperty" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvStorageTypeProperty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtStorageTypeProperty" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvStorageTypeProperty" TargetControlID="cvStorageTypeProperty" HighlightCssClass="xError" />
                    <br />
                </EditItemTemplate>
            </asp:TemplateField>
           
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Storage Type to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objStorageType" runat="server" 
        InsertMethod="InsertStorageType" 
        OnInserted="objStorageType_Inserted"
        TypeName="QI.BLL.WMS.StorageType" >
        <InsertParameters>
            <asp:Parameter Name="storageTypeProperty" Type="String" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
        <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource>

</asp:Content>