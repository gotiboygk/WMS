<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_AlertType_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section">Add a new AlertType</div><asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:DetailsView id="dtvAlertType" runat="server" DataKeyNames="AlertTypeID" AutoGenerateRows="False"
 DataSourceID="objAlertType" CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvAlertType_ItemCommand">

<EmptyDataTemplate>
<strong>No Alert Type to show.</strong>
</EmptyDataTemplate>
<Fields>
<asp:TemplateField HeaderText="Alert Type" SortExpression="AlertType">

  <HeaderTemplate>
              Alert Type  <span class="compulsary">*</span>
            </HeaderTemplate>
<EditItemTemplate>
                    <asp:TextBox id="txtAlertTypeProperty" ReadOnly="false" Text='<%# Bind("AlertTypeProperty") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvProductTypeProperty" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtAlertTypeProperty" Display="None" ErrorMessage=" Please Enter Alert Type" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProductTypeProperty" TargetControlID="rfvProductTypeProperty" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revAlertTypeProperty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtAlertTypeProperty" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAlertTypeProperty" TargetControlID="revAlertTypeProperty" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAlertTypeProperty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAlertTypeProperty" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAlertTypeProperty" TargetControlID="cvAlertTypeProperty" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblAlertTypeProperty" Text='<%# Eval("AlertTypeProperty") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Message" SortExpression="Messege"><EditItemTemplate>
                    <asp:TextBox id="txtMessege" ReadOnly="false" Text='<%# Bind("Messege") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revMessege" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2147483647}$" ControlToValidate="txtMessege" Display="None" ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevMessege" TargetControlID="revMessege" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvMessege" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtMessege" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvMessege" TargetControlID="cvMessege" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblMessege" Text='<%# Eval("Messege") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Role" SortExpression="RoleID"><EditItemTemplate>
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
<ItemTemplate>
                    <%#Eval("RoleByRoleID.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="flag" SortExpression="flag"><EditItemTemplate>
                     <asp:DropDownList ID="ddlFlag"                    
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("Flag") %>'
                      runat="server" 
                      CssClass="xTextBox" > 
                      <asp:ListItem Value="1" >Email</asp:ListItem>
                      <asp:ListItem Value="2" >Popup Msg On Logon</asp:ListItem>
                    </asp:DropDownList>
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblFlag" Text='<%# Eval("Flag") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
 <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
</Fields>
</asp:DetailsView> 
</ContentTemplate>
</asp:UpdatePanel> <asp:ObjectDataSource ID="objAlertType" runat="server" 
        InsertMethod="InsertAlertType" 
        OnInserted="objAlertType_Inserted"
        TypeName="QI.BLL.WMS.AlertType" >
        <InsertParameters>
            <asp:Parameter Name="alertTypeProperty" Type="String" />
            <asp:Parameter Name="messege" Type="String" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
            <asp:Parameter Name="roleID" Type="Int32" />
            <asp:Parameter Name="flag" Type="Byte" />
        </InsertParameters>
    </asp:ObjectDataSource> <asp:ObjectDataSource ID="objRoleList" runat="server" 
    SelectMethod="GetRoles"
    TypeName="QI.BLL.WMS.Role"></asp:ObjectDataSource>

</asp:Content>