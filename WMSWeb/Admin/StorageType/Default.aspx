<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_StorageType_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">StorageType</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New StorageType" OnClick="btnAdd_Click" />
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
      <asp:GridView ID="gvwStorageType" runat="server" DataKeyNames="StorageTypeID" 
          AutoGenerateColumns="False" DataSourceID="objStorageType" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwStorageType_RowCreated" 
          OnRowCommand="gvwStorageType_RowCommand"
          OnDataBound="gvwStorageType_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"  Visible='<%# this.IsInRole(QI.Modules.Storage_Type, QI.AccessLevel.UpdateAccess) %>'   CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"  Visible='<%# this.IsInRole(QI.Modules.Storage_Type, QI.AccessLevel.DeleteAccess) %>'  OnClientClick="return window.confirm('Are you sure you want to delete the specified WMS_StorageType?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField  HeaderText="Storage Type" SortExpression="StorageType" >
                <ItemTemplate>
                    <asp:Label ID="lblStorageTypeProperty" Text='<%# Eval("StorageTypeProperty") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtStorageTypeProperty" ReadOnly="false" Text='<%# Bind("StorageTypeProperty") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                     <span class="compulsary">*</span>
                     <asp:RequiredFieldValidator ID="rfvProductTypeProperty" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtStorageTypeProperty" Display="None" ErrorMessage=" Please Enter Storage Type" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProductTypeProperty" TargetControlID="rfvProductTypeProperty" HighlightCssClass="xError" />                    
                    <asp:RegularExpressionValidator ID="revStorageTypeProperty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtStorageTypeProperty" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevStorageTypeProperty" TargetControlID="revStorageTypeProperty" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvStorageTypeProperty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtStorageTypeProperty" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvStorageTypeProperty" TargetControlID="cvStorageTypeProperty" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="User (UpdatedBy)" SortExpression="UpdatedBy">
                <ItemTemplate>
                    <%#Eval("UserByUpdatedBy.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <%#Eval("UserByUpdatedBy.DefaultLookUpText")%>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Updated Date" SortExpression="UpdatedDate" >
                <ItemTemplate>
                    <asp:Label ID="lblUpdatedDate" Text='<%# Eval("UpdatedDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                   <asp:Label ID="lblUpdatedDate" Text='<%# Eval("UpdatedDate", "{0:d}") %>' runat="server"></asp:Label>
                </EditItemTemplate>
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No Storage Type to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </ContentTemplate>
      <Triggers>
         <asp:AsyncPostBackTrigger ControlID="ddlUserUserIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
     </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objStorageType" runat="server" 
        InsertMethod="InsertStorageType" 
        UpdateMethod="UpdateStorageType" 
        DeleteMethod="DeleteStorageType" 
        SelectMethod="GetStorageTypes" 
        SelectCountMethod="GetStorageTypesCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.StorageType" >
        <DeleteParameters>
            <asp:Parameter Name="storageTypeID" Type="Int32" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="storageTypeID" Type="Int32" />
            <asp:Parameter Name="storageTypeProperty" Type="String" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>