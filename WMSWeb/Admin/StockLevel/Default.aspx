<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_StockLevel_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">StockLevel</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New StockLevel" OnClick="btnAdd_Click" />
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
    
    <asp:DropDownList ID = "ddlAlertTypeAlertTypeIDList"
                      DataSourceID="objAlertTypeList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="AlertTypeID"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlAlertTypeAlertTypeIDList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All AlertType</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseAlertTypeAlertTypeIDList" runat="server" TargetControlID="ddlAlertTypeAlertTypeIDList" />

    <asp:ObjectDataSource ID="objAlertTypeList" runat="server" 
    SelectMethod="GetAlertTypes"
    TypeName="QI.BLL.WMS.AlertType"></asp:ObjectDataSource>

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

    <asp:DropDownList ID = "ddlProductSupplimentProductSupplimentIDList"
                      DataSourceID="objProductSupplimentList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="ProductSupplimentID"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlProductSupplimentProductSupplimentIDList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All ProductSupplement</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList" runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />

    <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
    SelectMethod="GetProductSuppliments"
    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>

<br />

    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:GridView ID="gvwStockLevel" runat="server" DataKeyNames="ProductID, WarehouseID" 
          AutoGenerateColumns="False" DataSourceID="objStockLevel" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwStockLevel_RowCreated" 
          OnRowCommand="gvwStockLevel_RowCommand"
          OnDataBound="gvwStockLevel_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"  Visible='<%# this.IsInRole(QI.Modules.Stock_Level, QI.AccessLevel.UpdateAccess) %>'   CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"  Visible='<%# this.IsInRole(QI.Modules.Stock_Level, QI.AccessLevel.DeleteAccess) %>'  OnClientClick="return window.confirm('Are you sure you want to delete the specified WMS_StockLevel?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Product" SortExpression="ProductID">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:Label ID="lblProduct" Text='<%# Bind("ProductID") %>' style="display:none;" runat="server"></asp:Label>
                    <%#Eval("ProductSupplimentByProductID.DefaultLookUpText")%>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Warehouse" SortExpression="WarehouseID">
                <ItemTemplate>
                    <%#Eval("WarehouseSupplimentByWarehouseID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                 <asp:Label ID="lblWarehouse" Text='<%# Bind("WarehouseID") %>' style="display:none;" runat="server"></asp:Label>
                   <%#Eval("WarehouseSupplimentByWarehouseID.DefaultLookUpText")%>
                       
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Qty Level" SortExpression="QtyLevel" >
                <ItemTemplate>
                    <asp:Label ID="lblQtyLevel" Text='<%# Eval("QtyLevel") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtQtyLevel" ReadOnly="false" Text='<%# Bind("QtyLevel") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvQtyLevel" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtQtyLevel" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvQtyLevel" TargetControlID="rfvQtyLevel" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revQtyLevel" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtQtyLevel" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevQtyLevel" TargetControlID="revQtyLevel" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvQtyLevel" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtQtyLevel" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvQtyLevel" TargetControlID="cvQtyLevel" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Alert Type" SortExpression="AlertTypeID">
                <ItemTemplate>
                    <%#Eval("AlertTypeByAlertTypeID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditAlertTypeAlertTypeIDList"
                      DataSourceID="objAlertTypeList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="AlertTypeID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("AlertTypeID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseAlertTypeAlertTypeIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditAlertTypeAlertTypeIDList" />
                </EditItemTemplate>
            </asp:TemplateField>
              <asp:TemplateField  HeaderText="User" SortExpression="UpdatedBy">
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
          <EmptyDataTemplate><strong>No Stock Level to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </ContentTemplate>
      <Triggers>
         <asp:AsyncPostBackTrigger ControlID="ddlAlertTypeAlertTypeIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlWarehouseSupplimentWarehouseSupplIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlProductSupplimentProductSupplimentIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
     </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objStockLevel" runat="server" 
        InsertMethod="InsertStockLevel" 
        UpdateMethod="UpdateStockLevel" 
        DeleteMethod="DeleteStockLevel" 
        SelectMethod="GetStockLevels" 
        SelectCountMethod="GetStockLevelsCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.StockLevel" >
        <DeleteParameters>
            <asp:Parameter Name="productID" Type="Int64" />
            <asp:Parameter Name="warehouseID" Type="Int64" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="productID" Type="Int64" />
            <asp:Parameter Name="warehouseID" Type="Int64" />
            <asp:Parameter Name="qtyLevel" Type="Int32" />
            <asp:Parameter Name="alertTypeID" Type="Int32" />
             <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>