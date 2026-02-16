<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_Privilege_Default" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Privileges</div>
    <asp:Button ID="btnAdd" Text="Add/Update Privileges" CausesValidation="false" CssClass="xTextBox"
        runat="server" ToolTip="Add New Privilege" OnClick="btnAdd_Click" />
    <p>
    </p>
    <asp:Literal runat="server" ID="lblPageSizePicker">Items per page:</asp:Literal>
    <asp:DropDownList ID="ddlItemsPerPage" runat="server" CssClass="xTextBox" AutoPostBack="True"
        OnSelectedIndexChanged="ddlItemsPerPage_SelectedIndexChanged">
        <asp:ListItem Value="5">5</asp:ListItem>
        <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
        <asp:ListItem Value="25">25</asp:ListItem>
        <asp:ListItem Value="50">50</asp:ListItem>
        <asp:ListItem Value="100">100</asp:ListItem>
    </asp:DropDownList>
    <asp:DropDownList ID="ddlModuleModuleIDList" DataSourceID="objModuleList" DataTextField="DefaultLookUpText"
        DataValueField="ModuleID" AutoPostBack="True" EnableViewState="true" runat="server"
        CssClass="xTextBox" OnSelectedIndexChanged="ddlModuleModuleIDList_SelectedIndexChanged"
        AppendDataBoundItems="true">
        <asp:ListItem Value="0">All Module</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseModuleModuleIDList" runat="server" TargetControlID="ddlModuleModuleIDList" />
    <asp:ObjectDataSource ID="objModuleList" runat="server" SelectMethod="GetModules"
        TypeName="QI.BLL.WMS.Module"></asp:ObjectDataSource>
    <asp:DropDownList ID="ddlRoleRoleIDList" DataSourceID="objRoleList" DataTextField="DefaultLookUpText"
        DataValueField="RoleID" AutoPostBack="True" EnableViewState="true" runat="server"
        CssClass="xTextBox" OnSelectedIndexChanged="ddlRoleRoleIDList_SelectedIndexChanged"
        AppendDataBoundItems="true">
        <asp:ListItem Value="0">All Role</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseRoleRoleIDList" runat="server" TargetControlID="ddlRoleRoleIDList" />
    <asp:ObjectDataSource ID="objRoleList" runat="server" SelectMethod="GetRoles" TypeName="QI.BLL.WMS.Role">
    </asp:ObjectDataSource>
    <asp:DropDownList ID="ddlUserUserIDList" DataSourceID="objUserList" DataTextField="DefaultLookUpText"
        DataValueField="UserID" AutoPostBack="True" EnableViewState="true" runat="server"
        CssClass="xTextBox" OnSelectedIndexChanged="ddlUserUserIDList_SelectedIndexChanged"
        AppendDataBoundItems="true">
        <asp:ListItem Value="0">All User</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseUserUserIDList" runat="server" TargetControlID="ddlUserUserIDList" />
    <asp:ObjectDataSource ID="objUserList" runat="server" SelectMethod="GetUsers" TypeName="QI.BLL.WMS.User">
    </asp:ObjectDataSource>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:GridView ID="gvwPrivilege" runat="server" DataKeyNames="PrivilegeID" AutoGenerateColumns="False"
                DataSourceID="objPrivilege" AllowPaging="True" AllowSorting="True" BorderWidth="0px"
                CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwPrivilege_RowCreated"
                OnRowCommand="gvwPrivilege_RowCommand" OnDataBound="gvwPrivilege_DataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnUpdate" Visible='<%# this.IsInRole(QI.Modules.Privileges, QI.AccessLevel.UpdateAccess) %>'
                                CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                            <asp:Button ID="btnDelete" Visible='<%# this.IsInRole(QI.Modules.Privileges, QI.AccessLevel.DeleteAccess) %>'
                                OnClientClick="return window.confirm('Are you sure you want to delete the specified WMS_Privilege?');"
                                CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                            <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox"
                                runat="server" />
                            <asp:Button ID="btnCancel" Visible="false" CausesValidation="false" CommandName="Cancel"
                                Text="Cancel" CssClass="xTextBox" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Role" SortExpression="RoleID">
                        <ItemTemplate>
                            <%#Eval("RoleByRoleID.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:Label ID="lblRole" Style="display: none;" Text='<%#  Bind("RoleID") %>' runat="server" />
                            <%#Eval("RoleByRoleID.DefaultLookUpText")%>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Module " SortExpression="ModuleID">
                        <ItemTemplate>
                            <%#Eval("ModuleByModuleID.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <%#Eval("ModuleByModuleID.DefaultLookUpText")%>
                            <asp:Label ID="lblModule" Style="display: none;" Text='<%#  Bind("ModuleID") %>'
                                runat="server" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Read Access" SortExpression="ReadAccess">
                        <ItemTemplate>
                            <asp:Label ID="lblReadAccess" Text='<%# Eval("ReadAccess") %>' runat="server" />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:CheckBox ID="chkReadAccess" Checked='<%# Bind("ReadAccess") %>' runat="server" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Write Access" SortExpression="WriteAccess">
                        <ItemTemplate>
                            <asp:Label ID="lblWriteAccess" Text='<%# Eval("WriteAccess") %>' runat="server" />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:CheckBox ID="chkWriteAccess" Checked='<%# Bind("WriteAccess") %>' runat="server" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Delete Access" SortExpression="DeleteAccess">
                        <ItemTemplate>
                            <asp:Label ID="lblDeleteAccess" Text='<%# Eval("DeleteAccess") %>' runat="server" />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:CheckBox ID="chkDeleteAccess" Checked='<%# Bind("DeleteAccess") %>' runat="server" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Update Access" SortExpression="UpdateAccess">
                        <ItemTemplate>
                            <asp:Label ID="lblUpdateAccess" Text='<%# Eval("UpdateAccess") %>' runat="server" />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:CheckBox ID="chkUpdateAccess" Checked='<%# Bind("UpdateAccess") %>' runat="server" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" UpdatedBy" SortExpression="UpdatedBy">
                        <ItemTemplate>
                            <%#Eval("UserByUpdatedBy.DefaultLookUpText")%>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <%#Eval("UserByUpdatedBy.DefaultLookUpText")%>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Updated Date" SortExpression="UpdatedDate">
                        <ItemTemplate>
                            <asp:Label ID="lblUpdatedDate" Text='<%# Eval("UpdatedDate", "{0:d}") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:Label ID="lblUpdatedDate" Text='<%# Eval("UpdatedDate", "{0:d}") %>' runat="server"></asp:Label>
                        </EditItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <strong>No  Privileges to show.</strong></EmptyDataTemplate>
            </asp:GridView>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ddlModuleModuleIDList" />
            <asp:AsyncPostBackTrigger ControlID="ddlRoleRoleIDList" />
            <asp:AsyncPostBackTrigger ControlID="ddlUserUserIDList" />
            <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objPrivilege" runat="server" InsertMethod="InsertPrivilege"
        UpdateMethod="UpdatePrivilege" DeleteMethod="DeletePrivilege" SelectMethod="GetPrivileges"
        SelectCountMethod="GetPrivilegesCount" OldValuesParameterFormatString="{0}" EnablePaging="true"
        SortParameterName="sortExpression" TypeName="QI.BLL.WMS.Privilege">
        <DeleteParameters>
            <asp:Parameter Name="privilegeID" Type="Int64" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="privilegeID" Type="Int64" />
            <asp:Parameter Name="roleID" Type="Int32" />
            <asp:Parameter Name="moduleID" Type="Int32" />
            <asp:Parameter Name="readAccess" Type="Boolean" />
            <asp:Parameter Name="writeAccess" Type="Boolean" />
            <asp:Parameter Name="deleteAccess" Type="Boolean" />
            <asp:Parameter Name="updateAccess" Type="Boolean" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>
