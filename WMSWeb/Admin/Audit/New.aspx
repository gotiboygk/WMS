<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_Audit_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new Audit</div>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvAudit" runat="server" DataKeyNames="AuditID" 
          AutoGenerateRows="False" DataSourceID="objAudit" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvAudit_ItemCommand">
          <Fields>
            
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
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Audit to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objAudit" runat="server" 
        InsertMethod="InsertAudit" 
        OnInserted="objAudit_Inserted"
        TypeName="QI.BLL.WMS.Audit" >
        <InsertParameters>
            <asp:Parameter Name="userID" Type="Int32" />
            <asp:Parameter Name="loginTime" Type="DateTime" />
            <asp:Parameter Name="logoutTime" Type="DateTime" />
            <asp:Parameter Name="iP" Type="String" />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
        <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource>

</asp:Content>