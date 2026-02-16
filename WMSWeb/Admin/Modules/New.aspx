<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_Module_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new Module</div>
    <p></p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvModule" runat="server" DataKeyNames="ModuleID" 
          AutoGenerateRows="False" DataSourceID="objModule" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvModule_ItemCommand">
          <Fields>
            <asp:TemplateField  HeaderText="Module I D" SortExpression="ModuleID" >
                <ItemTemplate>
                    <asp:Label ID="lblModuleID" Text='<%# Eval("ModuleID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtModuleID" ReadOnly="false" Text='<%# Bind("ModuleID") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvModuleID" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtModuleID" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvModuleID" TargetControlID="rfvModuleID" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revModuleID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtModuleID" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevModuleID" TargetControlID="revModuleID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvModuleID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtModuleID" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvModuleID" TargetControlID="cvModuleID" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Module Name" SortExpression="ModuleName" >
                <ItemTemplate>
                    <asp:Label ID="lblModuleName" Text='<%# Eval("ModuleName") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtModuleName" ReadOnly="false" Text='<%# Bind("ModuleName") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revModuleName" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtModuleName" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevModuleName" TargetControlID="revModuleName" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvModuleName" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtModuleName" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvModuleName" TargetControlID="cvModuleName" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>           
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No  Modules to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objModule" runat="server" 
        InsertMethod="InsertModule" 
        OnInserted="objModule_Inserted"
        TypeName="QI.BLL.WMS.Module" >
        <InsertParameters>
            <asp:Parameter Name="moduleID" Type="Int32" />
            <asp:Parameter Name="moduleName" Type="String" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  /> 
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
        <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource>

</asp:Content>