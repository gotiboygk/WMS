<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_ProductTransaction_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">ProductTransaction</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New ProductTransaction" OnClick="btnAdd_Click" />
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
    
    <asp:DropDownList ID = "ddlInventoryLMIDList"
                      DataSourceID="objInventoryList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="LMID"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlInventoryLMIDList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All Inventory</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseInventoryLMIDList" runat="server" TargetControlID="ddlInventoryLMIDList" />

    <asp:ObjectDataSource ID="objInventoryList" runat="server" 
    SelectMethod="GetInventories"
    TypeName="QI.BLL.WMS.Inventory"></asp:ObjectDataSource>

    <asp:DropDownList ID = "ddlLocationLocationIDList"
                      DataSourceID="objLocationList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="LocationID"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlLocationLocationIDList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All Location</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseLocationLocationIDList" runat="server" TargetControlID="ddlLocationLocationIDList" />

    <asp:ObjectDataSource ID="objLocationList" runat="server" 
    SelectMethod="GetLocations"
    TypeName="QI.BLL.WMS.Location"></asp:ObjectDataSource>

    
    <asp:DropDownList ID = "ddlOrderHeaderOrderHeaderIDList"
                      DataSourceID="objOrderHeaderList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="OrderHeaderID"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlOrderHeaderOrderHeaderIDList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All OrderHeader</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseOrderHeaderOrderHeaderIDList" runat="server" TargetControlID="ddlOrderHeaderOrderHeaderIDList" />

    <asp:ObjectDataSource ID="objOrderHeaderList" runat="server" 
    SelectMethod="GetOrderHeaders"
    TypeName="QI.BLL.WMS.OrderHeader"></asp:ObjectDataSource>

    <asp:DropDownList ID = "ddlTransactionTypeTransIDList"
                      DataSourceID="objTransactionTypeList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="TransID"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlTransactionTypeTransIDList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All TransactionType</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseTransactionTypeTransIDList" runat="server" TargetControlID="ddlTransactionTypeTransIDList" />

    <asp:ObjectDataSource ID="objTransactionTypeList" runat="server" 
    SelectMethod="GetTransactionTypes"
    TypeName="QI.BLL.WMS.TransactionType"></asp:ObjectDataSource>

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

    <asp:DropDownList ID = "ddlWarehouseSupplimentWarehouseSupplIDList"
                      DataSourceID="objWarehouseSupplimentList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="WarehouseSupplID"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlWarehouseSupplimentWarehouseSupplIDList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All WarehouseSupplement</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseWarehouseSupplimentWarehouseSupplIDList" runat="server" TargetControlID="ddlWarehouseSupplimentWarehouseSupplIDList" />

    <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" 
    SelectMethod="GetWarehouseSuppliments"
    TypeName="QI.BLL.WMS.WarehouseSuppliment"></asp:ObjectDataSource>

    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:GridView ID="gvwProductTransaction" runat="server" DataKeyNames="TransactionID" 
          AutoGenerateColumns="False" DataSourceID="objProductTransaction" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwProductTransaction_RowCreated" 
          OnRowCommand="gvwProductTransaction_RowCommand"
          OnDataBound="gvwProductTransaction_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"     CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"    OnClientClick="return window.confirm('Are you sure you want to delete the specified WMS_ProductTransaction?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField  HeaderText="Inventory (LMID)" SortExpression="LMID">
                <ItemTemplate>
                    <%#Eval("InventoryByLMID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditInventoryLMIDList"
                      DataSourceID="objInventoryList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="LMID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("LMID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseInventoryLMIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditInventoryLMIDList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Quantity" SortExpression="Quantity" >
                <ItemTemplate>
                    <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtQuantity" ReadOnly="false" Text='<%# Bind("Quantity") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revQuantity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtQuantity" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevQuantity" TargetControlID="revQuantity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvQuantity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtQuantity" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvQuantity" TargetControlID="cvQuantity" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Transaction Date" SortExpression="TransactionDate" >
                <ItemTemplate>
                    <asp:Label ID="lblTransactionDate" Text='<%# Eval("TransactionDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtTransactionDate" runat="server" Text='<%# Bind("TransactionDate", "{0:d}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgTransactionDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calTransactionDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtTransactionDate" PopupButtonID="imgTransactionDate" /> 
                    <asp:RegularExpressionValidator ID="revTransactionDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtTransactionDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevTransactionDate" TargetControlID="revTransactionDate" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvTransactionDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtTransactionDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvTransactionDate" TargetControlID="cvTransactionDate" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Location (FromLocation)" SortExpression="FromLocation">
                <ItemTemplate>
                    <%#Eval("LocationByFromLocation.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditLocationFromLocationList"
                      DataSourceID="objLocationList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="LocationID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("FromLocation") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseLocationFromLocationList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditLocationFromLocationList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Location (ToLocation)" SortExpression="ToLocation">
                <ItemTemplate>
                    <%#Eval("LocationByToLocation.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditLocationToLocationList"
                      DataSourceID="objLocationList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="LocationID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("ToLocation") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseLocationToLocationList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditLocationToLocationList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="TransactionType (TransTypeID)" SortExpression="TransTypeID">
                <ItemTemplate>
                    <%#Eval("TransactionTypeByTransTypeID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditTransactionTypeTransTypeIDList"
                      DataSourceID="objTransactionTypeList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="TransID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("TransTypeID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseTransactionTypeTransTypeIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditTransactionTypeTransTypeIDList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="OrderHeader (OrderHeaderID)" SortExpression="OrderHeaderID">
                <ItemTemplate>
                    <%#Eval("OrderHeaderByOrderHeaderID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditOrderHeaderOrderHeaderIDList"
                      DataSourceID="objOrderHeaderList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="OrderHeaderID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("OrderHeaderID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseOrderHeaderOrderHeaderIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditOrderHeaderOrderHeaderIDList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="WarehouseSuppliment (WarehouseSupplimentID)" SortExpression="WarehouseSupplimentID">
                <ItemTemplate>
                    <%#Eval("WarehouseSupplimentByWarehouseSupplimentID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditWarehouseSupplimentWarehouseSupplimentIDList"
                      DataSourceID="objWarehouseSupplimentList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="WarehouseSupplID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("WarehouseSupplimentID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseWarehouseSupplimentWarehouseSupplimentIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditWarehouseSupplimentWarehouseSupplimentIDList" />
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
          </Columns>
          <EmptyDataTemplate><strong>No  Product Transaction to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </ContentTemplate>
      <Triggers>
         <asp:AsyncPostBackTrigger ControlID="ddlInventoryLMIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlLocationLocationIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlOrderHeaderOrderHeaderIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlTransactionTypeTransIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlUserUserIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlWarehouseSupplimentWarehouseSupplIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
     </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objProductTransaction" runat="server" 
        InsertMethod="InsertProductTransaction" 
        UpdateMethod="UpdateProductTransaction" 
        DeleteMethod="DeleteProductTransaction" 
        SelectMethod="GetProductTransactions" 
        SelectCountMethod="GetProductTransactionsCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.ProductTransaction" >
        <DeleteParameters>
            <asp:Parameter Name="transactionID" Type="Int64" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="transactionID" Type="Int64" />
            <asp:Parameter Name="lMID" Type="String" />
            <asp:Parameter Name="quantity" Type="Int32" />
            <asp:Parameter Name="transactionDate" Type="DateTime" />
            <asp:Parameter Name="fromLocation" Type="Int64" />
            <asp:Parameter Name="toLocation" Type="Int64" />
            <asp:Parameter Name="transTypeID" Type="Int32" />
            <asp:Parameter Name="orderHeaderID" Type="Int64" />
            <asp:Parameter Name="warehouseSupplimentID" Type="Int64" />
            <asp:Parameter Name="updatedBy" Type="Int32" />
            <asp:Parameter Name="updatedDate" Type="DateTime" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>