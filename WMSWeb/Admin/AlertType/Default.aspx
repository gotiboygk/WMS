<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_AlertType_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">AlertType</div>
    <asp:Button id="btnAdd" Text="Add New" Visible="false"
     CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New AlertType"
        OnClick="btnAdd_Click"  />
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
    &nbsp; Updated By 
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
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource>

 <asp:DropDownList ID = "ddlRoleRoleIDList"
                      DataSourceID="objRoleList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="RoleID"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlRoleRoleIDList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All Role</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlRoleRoleIDList" />

    <asp:ObjectDataSource ID="objRoleList" runat="server" 
    SelectMethod="GetRoles"
    TypeName="QI.BLL.WMS.Role"></asp:ObjectDataSource>


    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:GridView ID="gvwAlertType" runat="server" DataKeyNames="AlertTypeID" 
          AutoGenerateColumns="False" DataSourceID="objAlertType" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwAlertType_RowCreated" 
          OnRowCommand="gvwAlertType_RowCommand"
          OnDataBound="gvwAlertType_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"   Visible='<%# this.IsInRole(QI.Modules.Alert_Master, QI.AccessLevel.UpdateAccess) %>'  CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"   Visible="False"  OnClientClick="return window.confirm('Are you sure you want to delete the specified WMS_AlertType?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField  HeaderText="Alert Type" SortExpression="AlertType" >
                <ItemTemplate>
                    <asp:Label ID="lblAlertTypeProperty" Text='<%# Eval("AlertTypeProperty") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtAlertTypeProperty" ReadOnly="false" Text='<%# Bind("AlertTypeProperty") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvProductTypeProperty" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtAlertTypeProperty" Display="None" ErrorMessage=" Please Enter Alert Type" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProductTypeProperty" TargetControlID="rfvProductTypeProperty" HighlightCssClass="xError" />
                    
                    <asp:RegularExpressionValidator ID="revAlertTypeProperty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtAlertTypeProperty" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAlertTypeProperty" TargetControlID="revAlertTypeProperty" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAlertTypeProperty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAlertTypeProperty" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAlertTypeProperty" TargetControlID="cvAlertTypeProperty" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Message" SortExpression="Messege" >
                <ItemTemplate>
                    <asp:Label ID="lblMessege" Text='<%# Eval("Messege") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtMessege" ReadOnly="false" Text='<%# Bind("Messege") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox" runat="server"/>
                     <asp:RequiredFieldValidator ID="rfvMessege" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtMessege" Display="None" ErrorMessage=" Please Enter Alert Message" runat="server" />
                     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvMessege" TargetControlID="rfvMessege" HighlightCssClass="xError" />
                    
                    <asp:RegularExpressionValidator ID="revMessege" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2147483647}$" ControlToValidate="txtMessege" Display="None" ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevMessege" TargetControlID="revMessege" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvMessege" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtMessege" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvMessege" TargetControlID="cvMessege" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="Role" SortExpression="RoleID">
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
                    <ajaxToolkit:ListSearchExtender ID="lseRoleRoleIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditRoleRoleIDList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="flag" SortExpression="flag" >
                <ItemTemplate>
                   <%# ((QI.AlertTypeFlag)Convert.ToByte(Eval("Flag"))).ToString() %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlFlag"                    
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("Flag") %>'
                      runat="server" 
                      CssClass="xTextBox" > 
                      <asp:ListItem Value="1" >Email</asp:ListItem>
                    </asp:DropDownList>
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
          <EmptyDataTemplate><strong>No Alert Type to show.</strong></EmptyDataTemplate>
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
    <asp:ObjectDataSource ID="objAlertType" runat="server" 
        InsertMethod="InsertAlertType" 
        UpdateMethod="UpdateAlertType" 
        DeleteMethod="DeleteAlertType" 
        SelectMethod="GetAlertTypes" 
        SelectCountMethod="GetAlertTypesCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.AlertType" >
        <DeleteParameters>
            <asp:Parameter Name="alertTypeID" Type="Int32" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="alertTypeID" Type="Int32" />
            <asp:Parameter Name="alertTypeProperty" Type="String" />
            <asp:Parameter Name="messege" Type="String" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
            <asp:Parameter Name="roleID" Type="Int32" />
            <asp:Parameter Name="flag" Type="Byte" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>