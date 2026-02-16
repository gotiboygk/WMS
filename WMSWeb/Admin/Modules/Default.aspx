<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_Module_Default" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Modules</div>
    <asp:Button ID="btnAdd" Visible="false" Text="Add New" CausesValidation="false" CssClass="xTextBox"
        runat="server" ToolTip="Add New Module" OnClick="btnAdd_Click" />
    <p>
    </p>
    <asp:DropDownList ID="ddlGroup" EnableViewState="true" runat="server" CssClass="xTextBox"
        AutoPostBack="True" OnSelectedIndexChanged="ddlGroup_SelectedIndexChanged" AppendDataBoundItems="true">
        <asp:ListItem Value="">-- Please Select a Group --</asp:ListItem>
        <asp:ListItem Value="1">Administration - General</asp:ListItem>
        <asp:ListItem Value="2">Administration - Warehouse Management</asp:ListItem>
        <asp:ListItem Value="3">Administration - Product Management-</asp:ListItem>
        <asp:ListItem Value="4">Inventory</asp:ListItem>
        <asp:ListItem Value="5">Incoming </asp:ListItem>
        <asp:ListItem Value="6">QC </asp:ListItem>
        <asp:ListItem Value="7">SO-Outgoing </asp:ListItem>
        <asp:ListItem Value="13">Stock Transfer</asp:ListItem>
        <asp:ListItem Value="14">Documents</asp:ListItem>
        <asp:ListItem Value="10">Order Processing </asp:ListItem>
        <asp:ListItem Value="11">Rep Office - Pickup</asp:ListItem>
        <asp:ListItem Value="12">Stockiest Pickup</asp:ListItem>
        <asp:ListItem Value="15">Replenishment</asp:ListItem>
        <asp:ListItem Value="16">SubContract</asp:ListItem>
        <asp:ListItem Value="8">Kitting</asp:ListItem>
        <asp:ListItem Value="9">Reports</asp:ListItem>
    </asp:DropDownList>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:GridView ID="gvwModule" runat="server" DataKeyNames="ModuleID" AutoGenerateColumns="False"
                AllowPaging="false" DataSourceID="objModule" AllowSorting="false" BorderWidth="0px"
                CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwModule_RowCreated"
                OnRowCommand="gvwModule_RowCommand" OnDataBound="gvwModule_DataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnUpdate" CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                            <asp:Button ID="btnDelete" Style="display: none;" OnClientClick="return window.confirm('Are you sure you want to delete the specified WMS_Module?');"
                                CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                            <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox"
                                runat="server" />
                            <asp:Button ID="btnCancel" Visible="false" CausesValidation="false" CommandName="Cancel"
                                Text="Cancel" CssClass="xTextBox" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Module Name" SortExpression="ModuleName">
                        <ItemTemplate>
                            <asp:Label ID="lblModuleName" Text='<%# Eval("ModuleName") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtModuleName" ReadOnly="true" Text='<%# Bind("ModuleName") %>'
                                Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox"
                                runat="server" />
                            <asp:RegularExpressionValidator ID="revModuleName" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,60}$" ControlToValidate="txtModuleName" Display="None"
                                ErrorMessage=" Field is greater than 60 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevModuleName" TargetControlID="revModuleName"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvModuleName" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtModuleName" Operator="DataTypeCheck" Type="String"
                                ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvModuleName" TargetControlID="cvModuleName"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Description" SortExpression="Description">
                        <ItemTemplate>
                            <asp:Label ID="lblDescription" Text='<%# Eval("Description") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:Label ID="lblGroupID" Style="display: none;" Text='<%# Bind("GroupID") %>' runat="server"></asp:Label>
                            <asp:TextBox ID="txtDescription" ReadOnly="false" Text='<%# Bind("Description") %>'
                                Columns="25" Rows="2" Height="30px" TextMode="MultiLine" MaxLength="500" CssClass="xTextBox"
                                runat="server" />
                            <asp:RegularExpressionValidator ID="revDescription" EnableClientScript="true" SetFocusOnError="true"
                                ValidationExpression=".{1,500}$" ControlToValidate="txtDescription" Display="None"
                                ErrorMessage=" Field is greater than 500 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDescription" TargetControlID="revDescription"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvDescription" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtDescription" Operator="DataTypeCheck" Type="String"
                                ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDescription" TargetControlID="cvDescription"
                                HighlightCssClass="xError" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Updated By" SortExpression="UpdatedBy">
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
                    <strong>No Modules to show.</strong></EmptyDataTemplate>
            </asp:GridView>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ddlGroup" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objModule" runat="server" InsertMethod="InsertModule" UpdateMethod="UpdateModule"
        DeleteMethod="DeleteModule" SelectMethod="GetModules" SelectCountMethod="GetModulesCount"
        OldValuesParameterFormatString="{0}" EnablePaging="true" SortParameterName="sortExpression"
        TypeName="QI.BLL.WMS.Module" OnSelecting="objModule_Selecting">
        <DeleteParameters>
            <asp:Parameter Name="moduleID" Type="Int32" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="moduleID" Type="Int32" />
            <asp:Parameter Name="moduleName" Type="String" />
            <asp:Parameter Name="description" Type="String" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>
