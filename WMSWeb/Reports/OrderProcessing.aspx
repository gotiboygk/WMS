<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="OrderProcessing.aspx.cs" Inherits="QI.UI.Admin.OrderProcessing_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section">History</div><p></p>

    Ship No. 
    <asp:TextBox ID="txtPONo"  CssClass="xTextBox" runat="server"></asp:TextBox>  
       <asp:RegularExpressionValidator ID="revHeight" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,15}$" ControlToValidate="txtPONo" Display="None" ErrorMessage=" Field is greater than 15 characters" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevHeight" TargetControlID="revHeight" HighlightCssClass="xError" />
        <asp:CompareValidator ID="cvHeight" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtPONo" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvHeight" TargetControlID="cvHeight" HighlightCssClass="xError" />
    
    <asp:Button ID="btnSearch" Text="Search" CssClass="xTextBox" runat="server" 
        onclick="btnSearch_Click" />
    <p></p>
    
     <asp:GridView ID="gvwChangeLog" runat="server" DataKeyNames="LogID" 
          AutoGenerateColumns="False"  AllowPaging="false" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwChangeLog_RowCreated" 
          OnRowCommand="gvwChangeLog_RowCommand"
          OnDataBound="gvwChangeLog_DataBound" >
          <Columns>
           
             <asp:TemplateField  HeaderText="Ship No" SortExpression="Submodule" >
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
            <asp:TemplateField  HeaderText="Date" SortExpression="LogDate" >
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
            <asp:TemplateField  HeaderText="Shipment Status" SortExpression="ModuleID">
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
          <EmptyDataTemplate><strong>No History to show.</strong></EmptyDataTemplate>
      </asp:GridView>
</asp:Content>

