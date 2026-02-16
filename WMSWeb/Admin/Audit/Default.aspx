<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_Audit_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Audit</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New Audit" OnClick="btnAdd_Click" />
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

    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:GridView ID="gvwAudit" runat="server" DataKeyNames="AuditID" 
          AutoGenerateColumns="False" DataSourceID="objAudit" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwAudit_RowCreated" 
          OnRowCommand="gvwAudit_RowCommand"
          OnDataBound="gvwAudit_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"    CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"   OnClientClick="return window.confirm('Are you sure you want to delete the specified WMS_Audit?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField  HeaderText="User (UserID)" SortExpression="UserID">
                <ItemTemplate>
                    <%#Eval("UserByUserID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditUserUserIDList"
                      DataSourceID="objUserList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="UserID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("UserID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseUserUserIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditUserUserIDList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Login Time" SortExpression="LoginTime" >
                <ItemTemplate>
                    <asp:Label ID="lblLoginTime" Text='<%# Eval("LoginTime", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtLoginTime" runat="server" Text='<%# Bind("LoginTime", "{0:d}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgLoginTime" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calLoginTime" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtLoginTime" PopupButtonID="imgLoginTime" /> 
                    <asp:RegularExpressionValidator ID="revLoginTime" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtLoginTime" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLoginTime" TargetControlID="revLoginTime" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLoginTime" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLoginTime" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLoginTime" TargetControlID="cvLoginTime" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Logout Time" SortExpression="LogoutTime" >
                <ItemTemplate>
                    <asp:Label ID="lblLogoutTime" Text='<%# Eval("LogoutTime", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtLogoutTime" runat="server" Text='<%# Bind("LogoutTime", "{0:d}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgLogoutTime" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calLogoutTime" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtLogoutTime" PopupButtonID="imgLogoutTime" /> 
                    <asp:RegularExpressionValidator ID="revLogoutTime" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtLogoutTime" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLogoutTime" TargetControlID="revLogoutTime" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLogoutTime" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLogoutTime" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLogoutTime" TargetControlID="cvLogoutTime" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="I P" SortExpression="IP" >
                <ItemTemplate>
                    <asp:Label ID="lblIP" Text='<%# Eval("IP") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtIP" ReadOnly="false" Text='<%# Bind("IP") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="15" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revIP" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,15}$" ControlToValidate="txtIP" Display="None" ErrorMessage=" Field is greater than 15 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIP" TargetControlID="revIP" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIP" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIP" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIP" TargetControlID="cvIP" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No Audit to show.</strong></EmptyDataTemplate>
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
    <asp:ObjectDataSource ID="objAudit" runat="server" 
        InsertMethod="InsertAudit" 
        UpdateMethod="UpdateAudit" 
        DeleteMethod="DeleteAudit" 
        SelectMethod="GetAudits" 
        SelectCountMethod="GetAuditsCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.Audit" >
        <DeleteParameters>
            <asp:Parameter Name="auditID" Type="Int32" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="auditID" Type="Int32" />
            <asp:Parameter Name="userID" Type="Int32" />
            <asp:Parameter Name="loginTime" Type="DateTime" />
            <asp:Parameter Name="logoutTime" Type="DateTime" />
            <asp:Parameter Name="iP" Type="String" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>