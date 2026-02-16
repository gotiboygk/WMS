<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_WarehouseUser_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new WarehouseUser</div>
    <p>Fields with <span class="compulsary">*</span> are required.</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvWarehouseUser" runat="server" DataKeyNames="WarehouseID, UserID" 
          AutoGenerateRows="False" DataSourceID="objWarehouseUser" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvWarehouseUser_ItemCommand">
          <Fields>
              <asp:TemplateField  HeaderText="User" SortExpression="UserID">
                <HeaderTemplate>
                   User <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <%#Eval("UserByUserID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditUserUserIDList"
                      DataSourceID="objUserList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="UserID"
                      EnableViewState="true" 
                      Enabled="false"
                      SelectedValue='<%# Bind("UserID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseUserUserIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditUserUserIDList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Warehouse" SortExpression="WarehouseID">
               <HeaderTemplate>
                   Warehouse <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <%#Eval("WarehouseSupplimentByWarehouseID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditWarehouseSupplimentWarehouseIDList"
                      DataSourceID="objWarehouseSupplimentList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="WarehouseSupplID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("WarehouseID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvWarehouse" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="ddlEditWarehouseSupplimentWarehouseIDList" Display="None" ErrorMessage=" Please Select a Warehouse" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWarehouse" TargetControlID="rfvWarehouse" HighlightCssClass="xError" />
                    <ajaxToolkit:ListSearchExtender ID="lseWarehouseSupplimentWarehouseIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditWarehouseSupplimentWarehouseIDList" />
                </EditItemTemplate>
            </asp:TemplateField>           
            <asp:TemplateField  HeaderText="Role" SortExpression="RoleID">
                <HeaderTemplate>
                   Role <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <%#Eval("RoleByRoleID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditRoleRoleIDList"
                      DataSourceID="objRoleList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="RoleID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("RoleID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>                      
                    </asp:DropDownList>
                     <asp:RequiredFieldValidator ID="rfvRole" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="ddlEditRoleRoleIDList" Display="None" ErrorMessage=" Please select a role" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvRole" TargetControlID="rfvRole" HighlightCssClass="xError" />
                    <ajaxToolkit:ListSearchExtender ID="lseRoleRoleIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditRoleRoleIDList" />
                </EditItemTemplate>
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="Pop Msg Allowed ?" SortExpression="IsPopMsgAllowed">
              <EditItemTemplate>
                 <asp:CheckBox ID="chkIsPopMsgAllowed" runat="server" Checked='<%# Bind("IsPopMsgAllowed") %>' />
              </EditItemTemplate>
             </asp:TemplateField>
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Warehouse Users to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objWarehouseUser" runat="server" 
        InsertMethod="InsertWarehouseUser" 
        OnInserted="objWarehouseUser_Inserted"
        TypeName="QI.BLL.WMS.WarehouseUser" >
        <InsertParameters>
            <asp:Parameter Name="warehouseID" Type="Int64" />
            <asp:Parameter Name="userID" Type="Int32" />
            <asp:Parameter Name="roleID" Type="Int32" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  /> 
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
        <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUserByID"
    TypeName="QI.BLL.WMS.User">
    
     <SelectParameters>
                <asp:QueryStringParameter QueryStringField="vikatakavi" Name="userID" Type="Int32"></asp:QueryStringParameter>
            </SelectParameters>
    </asp:ObjectDataSource>

    
        <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" 
    SelectMethod="GetWarehouseSuppliments"
    TypeName="QI.BLL.WMS.WarehouseSuppliment"></asp:ObjectDataSource>

        <asp:ObjectDataSource ID="objRoleList" runat="server" 
    SelectMethod="GetRoles"
    TypeName="QI.BLL.WMS.Role"></asp:ObjectDataSource>

</asp:Content>