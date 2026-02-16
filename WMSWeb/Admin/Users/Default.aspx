<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_User_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Users</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New User" OnClick="btnAdd_Click" />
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
    Created By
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
    Status
    <asp:DropDownList ID = "ddlAccountStatusStatusList"
                      DataSourceID="objAccountStatusList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="Status"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlAccountStatusStatusList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All Status</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseAccountStatusStatusList" runat="server" TargetControlID="ddlAccountStatusStatusList" />

    <asp:ObjectDataSource ID="objAccountStatusList" runat="server" 
    SelectMethod="GetAccountStatuses"
    TypeName="QI.BLL.WMS.AccountStatus"></asp:ObjectDataSource>

    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
<asp:GridView id="gvwUser" runat="server" CssClass="grid-view" DataSourceID="objUser" 
OnDataBound="gvwUser_DataBound" 
OnRowCommand="gvwUser_RowCommand" 
OnRowCreated="gvwUser_RowCreated" CellSpacing="1" CellPadding="3"
 BorderWidth="0px" AllowSorting="True" AllowPaging="True" AutoGenerateColumns="False" 
 DataKeyNames="UserID"><Columns>
<asp:TemplateField HeaderText="Actions"><ItemTemplate>
                    <asp:Button ID="btnUpdate"  Visible='<%# this.IsInRole(QI.Modules.New_Warehouse, QI.AccessLevel.UpdateAccess) %>'   CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"  Visible='<%# this.IsInRole(QI.Modules.New_Warehouse, QI.AccessLevel.DeleteAccess) %>'  OnClientClick="return window.confirm('Are you sure you want to delete the specified WMS_User?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnRoles" Visible="True" CommandName="Select" Text="Roles" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="User Name" SortExpression="UserName"><EditItemTemplate>
                    <asp:TextBox Enabled="false" id="txtUserName" ReadOnly="false" Text='<%# Bind("UserName") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revUserName" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtUserName" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevUserName" TargetControlID="revUserName" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvUserName" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtUserName" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvUserName" TargetControlID="cvUserName" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblUserName" Text='<%# Eval("UserName") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Full Name" SortExpression="FullName"><EditItemTemplate>
                    <asp:TextBox id="txtFullName" ReadOnly="false" Text='<%# Bind("FullName") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revFullName" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtFullName" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevFullName" TargetControlID="revFullName" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvFullName" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtFullName" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvFullName" TargetControlID="cvFullName" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblFullName" Text='<%# Eval("FullName") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="N R I C" SortExpression="NRIC"><EditItemTemplate>
                    <asp:TextBox id="txtNRIC" ReadOnly="false" Text='<%# Bind("NRIC") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revNRIC" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtNRIC" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevNRIC" TargetControlID="revNRIC" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvNRIC" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtNRIC" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvNRIC" TargetControlID="cvNRIC" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblNRIC" Text='<%# Eval("NRIC") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Designation" SortExpression="Designation"><EditItemTemplate>
                    <asp:TextBox id="txtDesignation" ReadOnly="false" Text='<%# Bind("Designation") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDesignation" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtDesignation" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDesignation" TargetControlID="revDesignation" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDesignation" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDesignation" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDesignation" TargetControlID="cvDesignation" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblDesignation" Text='<%# Eval("Designation") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Address" SortExpression="Address"><EditItemTemplate>
                    <asp:TextBox id="txtAddress" ReadOnly="false" Text='<%# Bind("Address") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revAddress" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2147483647}$" ControlToValidate="txtAddress" Display="None" ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAddress" TargetControlID="revAddress" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAddress" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAddress" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAddress" TargetControlID="cvAddress" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblAddress" Text='<%# Eval("Address") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Contact No" SortExpression="ContactNo"><EditItemTemplate>
                    <asp:TextBox id="txtContactNo" ReadOnly="false" Text='<%# Bind("ContactNo") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revContactNo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtContactNo" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevContactNo" TargetControlID="revContactNo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvContactNo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtContactNo" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvContactNo" TargetControlID="cvContactNo" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblContactNo" Text='<%# Eval("ContactNo") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Email" SortExpression="Email"><EditItemTemplate>
                    <asp:TextBox id="txtEmail" ReadOnly="false" Text='<%# Bind("Email") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revEmail" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtEmail" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevEmail" TargetControlID="revEmail" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvEmail" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtEmail" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvEmail" TargetControlID="cvEmail" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblEmail" Text='<%# Eval("Email") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="D O B" SortExpression="DOB"><EditItemTemplate>
                    <asp:TextBox ID="txtDOB" runat="server" Text='<%# Bind("DOB", "{0:d}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgDOB" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calDOB" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtDOB" PopupButtonID="imgDOB" /> 
                    <asp:RegularExpressionValidator ID="revDOB" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtDOB" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDOB" TargetControlID="revDOB" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDOB" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDOB" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDOB" TargetControlID="cvDOB" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblDOB" Text='<%# Eval("DOB", "{0:d}") %>' runat="server"></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Status" SortExpression="Status"><EditItemTemplate>
                    <asp:DropDownList ID="ddlEditAccountStatusStatusList"
                      DataSourceID="objAccountStatusList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="Status"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("Status") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseAccountStatusStatusList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditAccountStatusStatusList" />
                
</EditItemTemplate>
<ItemTemplate>
                    <%#Eval("AccountStatusByStatus.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>

</Columns>
<EmptyDataTemplate>
<strong>No Users to show.</strong>
</EmptyDataTemplate>
</asp:GridView> 
</ContentTemplate>
      <Triggers>
<asp:AsyncPostBackTrigger ControlID="ddlUserUserIDList"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="ddlAccountStatusStatusList"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage"></asp:AsyncPostBackTrigger>
</Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objUser" runat="server" 
        InsertMethod="InsertUser" 
        UpdateMethod="UpdateUser" 
        DeleteMethod="DeleteUser" 
        SelectMethod="GetUsers" 
        SelectCountMethod="GetUsersCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.User" >
        <DeleteParameters>
            <asp:Parameter Name="userID" Type="Int32" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="userID" Type="Int32" />
            <asp:Parameter Name="userName" Type="String" />
            <asp:Parameter Name="fullName" Type="String" />
            <asp:Parameter Name="nRIC" Type="String" />
            <asp:Parameter Name="designation" Type="String" />
            <asp:Parameter Name="address" Type="String" />
            <asp:Parameter Name="contactNo" Type="String" />
            <asp:Parameter Name="email" Type="String" />
            <asp:Parameter Name="dOB" Type="DateTime" />
            <asp:Parameter Name="status" Type="String" />
            <asp:Parameter Name="password" Type="String" />
            <asp:Parameter Name="updatedBy" Type="Int32" />
            <asp:Parameter Name="updatedDate" Type="DateTime" />
        </UpdateParameters>
    </asp:ObjectDataSource>
        
       

</asp:Content>