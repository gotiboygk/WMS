<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_ProductTransaction_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new ProductTransaction</div>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvProductTransaction" runat="server" DataKeyNames="TransactionID" 
          AutoGenerateRows="False" DataSourceID="objProductTransaction" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvProductTransaction_ItemCommand">
          <Fields>
            <asp:TemplateField  HeaderText="Transaction I D" SortExpression="TransactionID" >
                <ItemTemplate>
                    <asp:Label ID="lblTransactionID" Text='<%# Eval("TransactionID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtTransactionID" ReadOnly="false" Text='<%# Bind("TransactionID") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvTransactionID" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtTransactionID" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvTransactionID" TargetControlID="rfvTransactionID" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revTransactionID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtTransactionID" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevTransactionID" TargetControlID="revTransactionID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvTransactionID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtTransactionID" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvTransactionID" TargetControlID="cvTransactionID" HighlightCssClass="xError" />
                </EditItemTemplate>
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
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No  Product Transaction to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objProductTransaction" runat="server" 
        InsertMethod="InsertProductTransaction" 
        OnInserted="objProductTransaction_Inserted"
        TypeName="QI.BLL.WMS.ProductTransaction" >
        <InsertParameters>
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
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
        <asp:ObjectDataSource ID="objInventoryList" runat="server" 
    SelectMethod="GetInventories"
    TypeName="QI.BLL.WMS.Inventory"></asp:ObjectDataSource>

        <asp:ObjectDataSource ID="objLocationList" runat="server" 
    SelectMethod="GetLocations"
    TypeName="QI.BLL.WMS.Location"></asp:ObjectDataSource>

    
        <asp:ObjectDataSource ID="objOrderHeaderList" runat="server" 
    SelectMethod="GetOrderHeaders"
    TypeName="QI.BLL.WMS.OrderHeader"></asp:ObjectDataSource>

        <asp:ObjectDataSource ID="objTransactionTypeList" runat="server" 
    SelectMethod="GetTransactionTypes"
    TypeName="QI.BLL.WMS.TransactionType"></asp:ObjectDataSource>

        <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource>

        <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" 
    SelectMethod="GetWarehouseSuppliments"
    TypeName="QI.BLL.WMS.WarehouseSuppliment"></asp:ObjectDataSource>

</asp:Content>