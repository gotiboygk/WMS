<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_TransactionType_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new TransactionType</div>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvTransactionType" runat="server" DataKeyNames="TransID" 
          AutoGenerateRows="False" DataSourceID="objTransactionType" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvTransactionType_ItemCommand">
          <Fields>
            
            <asp:TemplateField  HeaderText="Transaction Name" SortExpression="TransactionName" >
                <ItemTemplate>
                    <asp:Label ID="lblTransactionName" Text='<%# Eval("TransactionName") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtTransactionName" ReadOnly="false" Text='<%# Bind("TransactionName") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revTransactionName" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtTransactionName" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevTransactionName" TargetControlID="revTransactionName" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvTransactionName" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtTransactionName" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvTransactionName" TargetControlID="cvTransactionName" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Description" SortExpression="Description" >
                <ItemTemplate>
                    <asp:Label ID="lblDescription" Text='<%# Eval("Description") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDescription" ReadOnly="false" Text='<%# Bind("Description") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="255" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDescription" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,255}$" ControlToValidate="txtDescription" Display="None" ErrorMessage=" Field is greater than 255 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDescription" TargetControlID="revDescription" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDescription" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDescription" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDescription" TargetControlID="cvDescription" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="User (UpdatedBy)" SortExpression="UpdatedBy">
                <ItemTemplate>
                    <%#Eval("UserByUpdatedBy.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditUserUpdatedByList"
                      DataSourceID="objUserList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="UserID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("UpdatedBy") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseUserUpdatedByList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditUserUpdatedByList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Updated Date" SortExpression="UpdatedDate" >
                <ItemTemplate>
                    <asp:Label ID="lblUpdatedDate" Text='<%# Eval("UpdatedDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtUpdatedDate" runat="server" Text='<%# Bind("UpdatedDate", "{0:d}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgUpdatedDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calUpdatedDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtUpdatedDate" PopupButtonID="imgUpdatedDate" /> 
                    <asp:RegularExpressionValidator ID="revUpdatedDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtUpdatedDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevUpdatedDate" TargetControlID="revUpdatedDate" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvUpdatedDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtUpdatedDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvUpdatedDate" TargetControlID="cvUpdatedDate" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Transaction Type to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objTransactionType" runat="server" 
        InsertMethod="InsertTransactionType" 
        OnInserted="objTransactionType_Inserted"
        TypeName="QI.BLL.WMS.TransactionType" >
        <InsertParameters>
            <asp:Parameter Name="transactionName" Type="String" />
            <asp:Parameter Name="description" Type="String" />
            <asp:Parameter Name="updatedBy" Type="Int32" />
            <asp:Parameter Name="updatedDate" Type="DateTime" />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
        <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource>

</asp:Content>