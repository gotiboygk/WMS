<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_OrderStatus_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new OrderStatus</div>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvOrderStatus" runat="server" DataKeyNames="StatusID" 
          AutoGenerateRows="False" DataSourceID="objOrderStatus" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvOrderStatus_ItemCommand">
          <Fields>
            <asp:TemplateField  HeaderText="Status I D" SortExpression="StatusID" >
                <ItemTemplate>
                    <asp:Label ID="lblStatusID" Text='<%# Eval("StatusID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtStatusID" ReadOnly="false" Text='<%# Bind("StatusID") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvStatusID" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtStatusID" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvStatusID" TargetControlID="rfvStatusID" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revStatusID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtStatusID" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevStatusID" TargetControlID="revStatusID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvStatusID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtStatusID" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvStatusID" TargetControlID="cvStatusID" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Status" SortExpression="Status" >
                <ItemTemplate>
                    <asp:Label ID="lblStatus" Text='<%# Eval("Status") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtStatus" ReadOnly="false" Text='<%# Bind("Status") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="100" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvStatus" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtStatus" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvStatus" TargetControlID="rfvStatus" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revStatus" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,100}$" ControlToValidate="txtStatus" Display="None" ErrorMessage=" Field is greater than 100 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevStatus" TargetControlID="revStatus" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvStatus" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtStatus" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvStatus" TargetControlID="cvStatus" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Description" SortExpression="Description" >
                <ItemTemplate>
                    <asp:Label ID="lblDescription" Text='<%# Eval("Description") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDescription" ReadOnly="false" Text='<%# Bind("Description") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="250" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDescription" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,250}$" ControlToValidate="txtDescription" Display="None" ErrorMessage=" Field is greater than 250 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDescription" TargetControlID="revDescription" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDescription" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDescription" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDescription" TargetControlID="cvDescription" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Is Active" SortExpression="IsActive" >
                <ItemTemplate>
                    <asp:Label ID="lblIsActive" Text='<%# Eval("IsActive") %>' runat="server" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox id="chkIsActive" Checked='<%# Bind("IsActive") %>' runat="server"/>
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
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No  Order Statuss to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objOrderStatus" runat="server" 
        InsertMethod="InsertOrderStatus" 
        OnInserted="objOrderStatus_Inserted"
        TypeName="QI.BLL.WMS.OrderStatus" >
        <InsertParameters>
            <asp:Parameter Name="statusID" Type="Byte" />
            <asp:Parameter Name="status" Type="String" />
            <asp:Parameter Name="description" Type="String" />
            <asp:Parameter Name="isActive" Type="Boolean" />
            <asp:Parameter Name="updatedDate" Type="DateTime" />
            <asp:Parameter Name="updatedBy" Type="Int32" />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
        <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource>

</asp:Content>