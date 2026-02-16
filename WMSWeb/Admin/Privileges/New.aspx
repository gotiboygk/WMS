<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_Privilege_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section">Add/Update Privileges</div><p></p>

<asp:DropDownList ID="ddlRoles"
      DataSourceID="objRoleList"
      DataTextField="DefaultLookUpText"
      DataValueField="RoleID"
      EnableViewState="true" 
      runat="server" 
      CssClass="xTextBox"
      AutoPostBack="True"
      OnSelectedIndexChanged="ddlRoles_SelectedIndexChanged"
      AppendDataBoundItems="true"> 
      <asp:ListItem Value="">-- Please Select a Role --</asp:ListItem>
    </asp:DropDownList> 
    <asp:RequiredFieldValidator ID="rfvRole" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="ddlRoles" Display="None" ErrorMessage=" Please Select a Role" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvName" TargetControlID="rfvRole" HighlightCssClass="xError" /> <ajaxToolkit:ListSearchExtender ID="lseRoleRoleIDList" 
      PromptCssClass="ListSearchExtenderPrompt" 
      QueryTimeout="2000"
      runat="server" 
      TargetControlID="ddlRoles" /> &nbsp;      
      <asp:DropDownList ID="ddlGroup"
      EnableViewState="true" 
      runat="server" 
      CssClass="xTextBox"
      AutoPostBack="True"
      OnSelectedIndexChanged="ddlGroup_SelectedIndexChanged"
      AppendDataBoundItems="true"> 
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
    
      
      <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:GridView id="gvwPrivilege" runat="server" CssClass="grid-view" 
OnDataBound="gvwPrivilege_DataBound" OnRowCreated="gvwPrivilege_RowCreated" 
CellSpacing="1" CellPadding="3" BorderWidth="0px" AllowSorting="True" AllowPaging="False" 
AutoGenerateColumns="False" DataKeyNames="ModuleID" OnRowDataBound="gvwPrivilege_RowDataBound"> 
          <RowStyle HorizontalAlign="Center" />         
          <Columns>   
            <asp:TemplateField  HeaderText="Module "  ItemStyle-HorizontalAlign="Left" SortExpression="ModuleID">
                <ItemTemplate>
                    <%#Eval("ModuleName")%>
                </ItemTemplate>               
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="Description"  ItemStyle-HorizontalAlign="Left" SortExpression="ModuleID">
                <ItemTemplate>
                    <%#Eval("Description")%>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Read Access" SortExpression="ReadAccess" >
                <ItemTemplate>
                    <asp:CheckBox ID="chkRead"  runat="server" />
                </ItemTemplate>             
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Write Access" SortExpression="WriteAccess" >
                <ItemTemplate>
                    <asp:CheckBox ID="chkWrite"  runat="server" />
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Delete Access" SortExpression="DeleteAccess" >
                <ItemTemplate>
                    <asp:CheckBox ID="chkDelete"  runat="server" />
                </ItemTemplate>              
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Update Access" SortExpression="UpdateAccess" >
                <ItemTemplate>
                    <asp:CheckBox ID="chkUpdate"  runat="server" />
                </ItemTemplate>               
            </asp:TemplateField>           
          </Columns>
          <EmptyDataTemplate><strong>No Modules to assign.</strong></EmptyDataTemplate>
      </asp:GridView> 
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ddlRoles"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="ddlGroup"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel> <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress> <br /><br />
    <asp:Button id="btnAdd" Text="Save" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add Privileges" onclick="btnAdd_Click" />
     <asp:Button id="btnBack" Text="Back" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Back to Privileges List" onclick="btnBack_Click" />
    
     <asp:ObjectDataSource ID="objRoleList" runat="server" 
    SelectMethod="GetRoles"
    TypeName="QI.BLL.WMS.Role"></asp:ObjectDataSource>

</asp:Content>