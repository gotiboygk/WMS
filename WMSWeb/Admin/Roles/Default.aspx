<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_Role_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Roles</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New Role" OnClick="btnAdd_Click" />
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
    <asp:DropDownList ID = "ddlRole"
                      DataTextField="DefaultLookUpText"
                      DataValueField="RoleID"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlRoles_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All Roles</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlRole" />

    <asp:DropDownList ID = "ddlUserUserIDList"
                      DataSourceID="objUserList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="UserID"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlUserUserIDList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All User</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseUserUserIDList" runat="server" TargetControlID="ddlUserUserIDList" />

    <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User" ></asp:ObjectDataSource>

    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:GridView ID="gvwRole" runat="server" DataKeyNames="RoleID" 
          AutoGenerateColumns="False" DataSourceID="objRole" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwRole_RowCreated" 
          OnRowCommand="gvwRole_RowCommand"
          OnDataBound="gvwRole_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"  Visible='<%# this.IsInRole(QI.Modules.Roles, QI.AccessLevel.UpdateAccess) %>'   CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"  Visible='<%# this.IsInRole(QI.Modules.Roles, QI.AccessLevel.DeleteAccess) %>'  OnClientClick="return window.confirm('Are you sure you want to delete the specified Role?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField  HeaderText="Name" SortExpression="Name" >
                <ItemTemplate>
                    <asp:Label ID="lblName" Text='<%# Eval("Name") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtName" ReadOnly="false" Text='<%# Bind("Name") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                     <span class="compulsary">*</span>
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
            <asp:TemplateField  HeaderText="User (UpdatedBy)" SortExpression="UpdatedBy">
                <ItemTemplate>
                    <%#Eval("UserByUpdatedBy.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <%#Eval("UserByUpdatedBy.DefaultLookUpText")%>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Updated Date" SortExpression="UpdatedDate" >
                <ItemTemplate>
                    <asp:Label ID="lblUpdatedDate" Text='<%# Eval("UpdatedDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:Label ID="lblUpdatedDate" Text='<%# Eval("UpdatedDate", "{0:d}") %>' runat="server"></asp:Label>
                </EditItemTemplate>
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No Roles to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </ContentTemplate>
      <Triggers>
         <asp:AsyncPostBackTrigger ControlID="ddlUserUserIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
     </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objRole" runat="server" 
        InsertMethod="InsertRole" 
        UpdateMethod="UpdateRole" 
        DeleteMethod="DeleteRole" 
        SelectMethod="GetRoles" 
        SelectCountMethod="GetRolesCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.Role"
        onselected="objRole_Selected" >
        <DeleteParameters>
            <asp:Parameter Name="roleID" Type="Int32" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="roleID" Type="Int32" />
            <asp:Parameter Name="name" Type="String" />
            <asp:Parameter Name="description" Type="String" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  /> 
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>