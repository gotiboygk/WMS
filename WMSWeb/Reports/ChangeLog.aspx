<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ChangeLog.aspx.cs" Inherits="QI.UI.Admin.Admin_ChangeLog_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section" align="center" style="text-align: center">Change&nbsp; Log</div>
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
    
    <asp:DropDownList ID = "ddlModuleModuleIDList"
                      DataSourceID="objModuleList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="ModuleID"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlModuleModuleIDList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All Module</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseModuleModuleIDList" runat="server" TargetControlID="ddlModuleModuleIDList" />

    <asp:ObjectDataSource ID="objModuleList" runat="server" 
    SelectMethod="GetModules"
    TypeName="QI.BLL.WMS.Module"></asp:ObjectDataSource>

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
      <asp:GridView ID="gvwChangeLog" runat="server" DataKeyNames="LogID" 
          AutoGenerateColumns="False" DataSourceID="objChangeLog" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwChangeLog_RowCreated" 
          OnRowCommand="gvwChangeLog_RowCommand"
          OnDataBound="gvwChangeLog_DataBound" >
          <Columns>
           
            
            <asp:TemplateField  HeaderText="Log Date" SortExpression="LogDate" >
                <ItemTemplate>
                    <asp:Label ID="lblLogDate" Text='<%# Eval("LogDate", "{0:dd/MM/yyyy HH:mm:ss}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtLogDate" runat="server" Text='<%# Bind("LogDate", "{0:dd/MM/yyyy HH:mm:ss}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgLogDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calLogDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtLogDate" PopupButtonID="imgLogDate" /> 
                    <asp:RegularExpressionValidator ID="revLogDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtLogDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLogDate" TargetControlID="revLogDate" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLogDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLogDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLogDate" TargetControlID="cvLogDate" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Module" SortExpression="ModuleID">
                <ItemTemplate>
                    <%#Eval("ModuleByModuleID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditModuleModuleIDList"
                      DataSourceID="objModuleList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="ModuleID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("ModuleID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseModuleModuleIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditModuleModuleIDList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="User" SortExpression="UserID">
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
            <asp:TemplateField  HeaderText="Submodule" SortExpression="Submodule" >
                <ItemTemplate>
                    <asp:Label ID="lblSubmodule" Text='<%# Eval("Submodule") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtSubmodule" ReadOnly="false" Text='<%# Bind("Submodule") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="100" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revSubmodule" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,100}$" ControlToValidate="txtSubmodule" Display="None" ErrorMessage=" Field is greater than 100 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSubmodule" TargetControlID="revSubmodule" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvSubmodule" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSubmodule" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSubmodule" TargetControlID="cvSubmodule" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Action" SortExpression="Action" >
                <ItemTemplate>
                    <asp:Label ID="lblAction" Text='<%# Eval("Action") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtAction" ReadOnly="false" Text='<%# Bind("Action") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revAction" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtAction" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAction" TargetControlID="revAction" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAction" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAction" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAction" TargetControlID="cvAction" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Description" SortExpression="Description" >
                <ItemTemplate>
                    <asp:Label ID="lblDescription" Text='<%# Eval("Description") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDescription" ReadOnly="false" Text='<%# Bind("Description") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDescription" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2147483647}$" ControlToValidate="txtDescription" Display="None" ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDescription" TargetControlID="revDescription" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDescription" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDescription" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDescription" TargetControlID="cvDescription" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No Change Log to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </ContentTemplate>
      <Triggers>
         <asp:AsyncPostBackTrigger ControlID="ddlModuleModuleIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlUserUserIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
     </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objChangeLog" runat="server" 
        InsertMethod="InsertChangeLog" 
        UpdateMethod="UpdateChangeLog" 
        DeleteMethod="DeleteChangeLog" 
        SelectMethod="GetChangeLogs" 
        SelectCountMethod="GetChangeLogsCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.ChangeLog" >
        <DeleteParameters>
            <asp:Parameter Name="logID" Type="Int64" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="logID" Type="Int64" />
            <asp:Parameter Name="logDate" Type="DateTime" />
            <asp:Parameter Name="moduleID" Type="Int32" />
            <asp:Parameter Name="userID" Type="Int32" />
            <asp:Parameter Name="submodule" Type="String" />
            <asp:Parameter Name="action" Type="String" />
            <asp:Parameter Name="description" Type="String" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>