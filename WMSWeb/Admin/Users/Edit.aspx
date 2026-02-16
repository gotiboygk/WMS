<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="Edit.aspx.cs" Inherits="QI.UI.Admin.Admin_User_Test" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Add a new User</div>
    <p>
        Fields with <span class="compulsary">*</span> are required.</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:DetailsView ID="dtvUser" runat="server" OnItemCommand="dtvUser_ItemCommand"
                DefaultMode="Edit" CssClass="DetailsView" DataSourceID="objUser" AutoGenerateRows="False"
                DataKeyNames="UserID" OnItemUpdating="dtvUser_ItemUpdating">
                <EmptyDataTemplate>
                    <strong>No Users to show.</strong>
                </EmptyDataTemplate>
                <Fields>
                    <asp:TemplateField HeaderText="User Name" SortExpression="UserName">
                        <HeaderTemplate>
                            User Name <span class="compulsary">*</span>
                        </HeaderTemplate>
                        <EditItemTemplate>
                            <asp:Label ID="lblUserName" Text='<%# Bind("UserName") %>' runat="server"></asp:Label>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblUserName" Text='<%# Eval("UserName") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="New Password" SortExpression="Password">
                        <EditItemTemplate>
                            <asp:Label Style="display: none;" ID="lblPassword" Text='<%# Bind("Password") %>'
                                runat="server"></asp:Label>
                            <asp:TextBox ID="txtPassword" TextMode="Password" ReadOnly="false" Columns="25" Rows="2"
                                MaxLength="30" CssClass="xTextBox" runat="server" />
                            <asp:RegularExpressionValidator ID="revPassword" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,30}$" ControlToValidate="txtPassword" Display="None"
                                ErrorMessage=" Field is greater than 30 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevPassword" TargetControlID="revPassword"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvPassword" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtPassword" Operator="DataTypeCheck" Type="String"
                                ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvPassword" TargetControlID="cvPassword"
                                HighlightCssClass="xError" />
                            <asp:Label ID="lbllabel1" runat="server" Text="Current Password:"></asp:Label>
                            <asp:Label ID="lblCurrentPassword" runat="server" Text='<%# getcurrentpassword(Eval("Password")) %>'></asp:Label>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblPassword" Text='<%# Eval("Password") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Full Name" SortExpression="FullName">
                        <HeaderTemplate>
                            Full Name <span class="compulsary">*</span>
                        </HeaderTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtFullName" ReadOnly="false" Text='<%# Bind("FullName") %>' Columns="25"
                                Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server" />
                            <asp:RequiredFieldValidator ID="rfvFullName" EnableClientScript="true" SetFocusOnError="true"
                                ControlToValidate="txtFullName" Display="None" ErrorMessage=" Please Enter Full Name"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvFullName" TargetControlID="rfvFullName"
                                HighlightCssClass="xError" />
                            <asp:RegularExpressionValidator ID="revFullName" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,60}$" ControlToValidate="txtFullName" Display="None"
                                ErrorMessage=" Field is greater than 60 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevFullName" TargetControlID="revFullName"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvFullName" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtFullName" Operator="DataTypeCheck" Type="String"
                                ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvFullName" TargetControlID="cvFullName"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblFullName" Text='<%# Eval("FullName") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="N R I C" SortExpression="NRIC">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtNRIC" ReadOnly="false" Text='<%# Bind("NRIC") %>' Columns="25"
                                Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server" />
                            <asp:RegularExpressionValidator ID="revNRIC" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,30}$" ControlToValidate="txtNRIC" Display="None" ErrorMessage=" Field is greater than 30 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevNRIC" TargetControlID="revNRIC"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvNRIC" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtNRIC" Operator="DataTypeCheck" Type="String"
                                ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvNRIC" TargetControlID="cvNRIC"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblNRIC" Text='<%# Eval("NRIC") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Designation" SortExpression="Designation">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtDesignation" ReadOnly="false" Text='<%# Bind("Designation") %>'
                                Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox"
                                runat="server" />
                            <asp:RegularExpressionValidator ID="revDesignation" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,60}$" ControlToValidate="txtDesignation" Display="None"
                                ErrorMessage=" Field is greater than 60 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDesignation" TargetControlID="revDesignation"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvDesignation" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtDesignation" Operator="DataTypeCheck" Type="String"
                                ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDesignation" TargetControlID="cvDesignation"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblDesignation" Text='<%# Eval("Designation") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Address" SortExpression="Address">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtAddress" ReadOnly="false" Text='<%# Bind("Address") %>' Columns="25"
                                Rows="2" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox" runat="server" />
                            <asp:RegularExpressionValidator ID="revAddress" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,2147483647}$" ControlToValidate="txtAddress" Display="None"
                                ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAddress" TargetControlID="revAddress"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvAddress" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtAddress" Operator="DataTypeCheck" Type="String"
                                ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAddress" TargetControlID="cvAddress"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblAddress" Text='<%# Eval("Address") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Contact No" SortExpression="ContactNo">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtContactNo" ReadOnly="false" Text='<%# Bind("ContactNo") %>' Columns="25"
                                Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server" />
                            <asp:RegularExpressionValidator ID="revContactNo" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,30}$" ControlToValidate="txtContactNo" Display="None"
                                ErrorMessage=" Field is greater than 30 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevContactNo" TargetControlID="revContactNo"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvContactNo" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtContactNo" Operator="DataTypeCheck" Type="String"
                                ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvContactNo" TargetControlID="cvContactNo"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblContactNo" Text='<%# Eval("ContactNo") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Email" SortExpression="Email">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEmail" ReadOnly="false" Text='<%# Bind("Email") %>' Columns="25"
                                Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server" />
                            <asp:RegularExpressionValidator ID="revValidEmail" runat="server" EnableClientScript="true"
                                SetFocusOnError="true" ControlToValidate="txtEmail" Display="None" ErrorMessage=" Enter a valid email address"
                                runat="server" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevValidEmail" TargetControlID="revValidEmail"
                                HighlightCssClass="xError" />
                            <asp:RegularExpressionValidator ID="revEmail" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,60}$" ControlToValidate="txtEmail" Display="None" ErrorMessage=" Field is greater than 60 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevEmail" TargetControlID="revEmail"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvEmail" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtEmail" Operator="DataTypeCheck" Type="String"
                                ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvEmail" TargetControlID="cvEmail"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblEmail" Text='<%# Eval("Email") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="D O B" SortExpression="DOB">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtDOB" runat="server" Text='<%# Bind("DOB", "{0:d}") %>' Columns="10"
                                CssClass="xTextBox" />
                            <asp:Image ID="imgDOB" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                            <ajaxToolkit:CalendarExtender ID="calDOB" EnabledOnClient="true" EnableViewState="false"
                                CssClass="MyCalendar" runat="server" TargetControlID="txtDOB" PopupButtonID="imgDOB" />
                            <asp:RegularExpressionValidator ID="revDOB" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,20}$" ControlToValidate="txtDOB" Display="None" ErrorMessage=" Field is greater than 20 characters"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDOB" TargetControlID="revDOB"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvDOB" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtDOB" Operator="DataTypeCheck" Type="Date"
                                ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDOB" TargetControlID="cvDOB"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblDOB" Text='<%# Eval("DOB", "{0:d}") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="DepartmentID" SortExpression="DepartmentID">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtDepartmentID" runat="server" Text='<%# Bind("DepartmentID") %>'
                                CssClass="xTextBox" MaxLength="4"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvDepartmentID" EnableClientScript="true" SetFocusOnError="true"
                                ControlToValidate="txtDepartmentID" Display="None" ErrorMessage=" Please Enter DepartmentID"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvDepartmentID" TargetControlID="rfvDepartmentID"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblDepartmentID" runat="server" Text='<%# Eval("DepartmentID") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="AccessLevelID" SortExpression="AccessLevelID">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtAccessLevelID" runat="server" CssClass="xTextBox" Text='<%# Bind("AccessLevelID") %>'
                                MaxLength="3"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvAccessLevelID" EnableClientScript="true" SetFocusOnError="true"
                                ControlToValidate="txtAccessLevelID" Display="None" ErrorMessage=" Please Enter AccessLevelID"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvAccessLevelID" TargetControlID="rfvAccessLevelID"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvAccessLevelID" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtAccessLevelID" Operator="DataTypeCheck"
                                Type="Integer" ErrorMessage=" Please enter a valid integer datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAccessLevelID" TargetControlID="cvAccessLevelID"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblAccessLevelID" runat="server" Text='<%# Eval("AccessLevelID") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status" SortExpression="Status">
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlEditAccountStatusStatusList" DataSourceID="objAccountStatusList"
                                DataTextField="DefaultLookUpText" DataValueField="Status" EnableViewState="true"
                                SelectedValue='<%# Bind("Status") %>' runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseAccountStatusStatusList" PromptCssClass="ListSearchExtenderPrompt"
                                QueryTimeout="2000" runat="server" TargetControlID="ddlEditAccountStatusStatusList" />
                        </EditItemTemplate>
                        <ItemTemplate>
                            <%#Eval("AccountStatusByStatus.DefaultLookUpText")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:CommandField ShowEditButton="True"></asp:CommandField>
                </Fields>
            </asp:DetailsView>
            <br />
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objUser" runat="server" OnUpdated="objUser_Updated" TypeName="QI.BLL.WMS.User"
        SelectMethod="GetUserByID" UpdateMethod="UpdateUser">
        <UpdateParameters>
            <asp:Parameter Name="userID" Type="Int32"></asp:Parameter>
            <asp:Parameter Name="userName" Type="String"></asp:Parameter>
            <asp:Parameter Name="fullName" Type="String"></asp:Parameter>
            <asp:Parameter Name="nRIC" Type="String"></asp:Parameter>
            <asp:Parameter Name="designation" Type="String"></asp:Parameter>
            <asp:Parameter Name="address" Type="String"></asp:Parameter>
            <asp:Parameter Name="contactNo" Type="String"></asp:Parameter>
            <asp:Parameter Name="email" Type="String"></asp:Parameter>
            <asp:Parameter Name="dOB" Type="DateTime"></asp:Parameter>
            <asp:Parameter Name="status" Type="String"></asp:Parameter>
            <asp:Parameter Name="password" Type="String"></asp:Parameter>
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate" />
            <asp:Parameter Name="DepartmentID" Type="String"></asp:Parameter>
            <asp:Parameter Name="AccessLevelID" Type="Int32"></asp:Parameter>
        </UpdateParameters>
        <SelectParameters>
            <asp:QueryStringParameter QueryStringField="vikatakavi" Name="userID" Type="Int32">
            </asp:QueryStringParameter>
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="objUserList" runat="server" SelectMethod="GetUsers" TypeName="QI.BLL.WMS.User">
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="objAccountStatusList" runat="server" SelectMethod="GetAccountStatuses"
        TypeName="QI.BLL.WMS.AccountStatus"></asp:ObjectDataSource>
</asp:Content>
