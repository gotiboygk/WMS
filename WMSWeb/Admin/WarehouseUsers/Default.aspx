<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_WarehouseUser_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Warehouse User Roles</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New WarehouseUser" OnClick="btnAdd_Click" />
    <asp:Button id="btnBack" Text="Back" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Back To User List" OnClick="btnBack_Click" />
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
        
   
    <asp:ObjectDataSource ID="objRoleList" runat="server" 
    SelectMethod="GetRoles"
    TypeName="QI.BLL.WMS.Role"></asp:ObjectDataSource>

    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:GridView ID="gvwWarehouseUser" runat="server" DataKeyNames="WarehouseID, UserID" 
          AutoGenerateColumns="False" DataSourceID="objWarehouseUser" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwWarehouseUser_RowCreated" 
          OnRowCommand="gvwWarehouseUser_RowCommand"
          OnDataBound="gvwWarehouseUser_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"  Visible='<%# this.IsInRole(QI.Modules.Users, QI.AccessLevel.UpdateAccess) %>'   CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"  Visible='<%# this.IsInRole(QI.Modules.Users, QI.AccessLevel.DeleteAccess) %>'  OnClientClick="return window.confirm('Are you sure you want to delete the specified WMS_WarehouseUser?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="User" SortExpression="UserID">
                <ItemTemplate>
                    <%#Eval("UserByUserID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>                 
                   <%#Eval("UserByUserID.DefaultLookUpText")%>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Warehouse" SortExpression="WarehouseID">
                <ItemTemplate>
                    <%#Eval("WarehouseSupplimentByWarehouseID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                   <asp:Label style="display:none;" ID="lblWarehouse" Text='<%# Eval("warehouseID") %>' runat="server"></asp:Label>
                   <%#Eval("WarehouseSupplimentByWarehouseID.DefaultLookUpText")%>                    
                </EditItemTemplate>
            </asp:TemplateField>           
            <asp:TemplateField  HeaderText="Role " SortExpression="RoleID">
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
            <asp:TemplateField  HeaderText="Pop Msg Allowed?" SortExpression="IsPopMsgAllowed">
              <ItemStyle HorizontalAlign="Center" />
               <ItemTemplate>
                 <asp:CheckBox ID="chkIsPopMsgAllowed" Enabled="false" runat="server" Checked='<%# Eval("IsPopMsgAllowed") %>' />
              </ItemTemplate>
              <EditItemTemplate>
                 <asp:CheckBox ID="chkIsPopMsgAllowed" runat="server" Checked='<%# Bind("IsPopMsgAllowed") %>' />
              </EditItemTemplate>
             </asp:TemplateField>
            <asp:TemplateField  HeaderText="Updated By" SortExpression="UpdatedBy">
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
          <EmptyDataTemplate><strong>No Warehouse and Roles are assigned to show.</strong></EmptyDataTemplate>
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
    <asp:ObjectDataSource ID="objWarehouseUser" runat="server" 
        InsertMethod="InsertWarehouseUser" 
        UpdateMethod="UpdateWarehouseUser" 
        DeleteMethod="DeleteWarehouseUser" 
        SelectMethod="GetWarehouseUsersUserID" 
        SelectCountMethod="GetWarehouseUsersUserIDCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.WarehouseUser" >
        
            <SelectParameters>
                <asp:QueryStringParameter QueryStringField="vikatakavi" Name="userID" Type="Int32"></asp:QueryStringParameter>
            </SelectParameters>
        <DeleteParameters>
            <asp:Parameter Name="warehouseID" Type="Int64" />
            <asp:Parameter Name="userID" Type="Int32" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="warehouseID" Type="Int64" />
            <asp:QueryStringParameter QueryStringField="vikatakavi" Name="userID" Type="Int32"></asp:QueryStringParameter>
            <asp:Parameter Name="roleID" Type="Int32" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>