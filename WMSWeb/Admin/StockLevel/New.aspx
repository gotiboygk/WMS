<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_StockLevel_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new StockLevel</div>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvStockLevel" runat="server" DataKeyNames="ProductID, WarehouseID" 
          AutoGenerateRows="False" DataSourceID="objStockLevel" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvStockLevel_ItemCommand">
          <Fields>
            <asp:TemplateField  HeaderText="Product" SortExpression="ProductID">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditProductSupplimentProductIDList"
                      DataSourceID="objProductSupplimentList" onchange="javascript:flipflop(this.value);"
                      DataTextField="DefaultLookUpText"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("ProductID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Select Product By Name--</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditProductSupplimentProductIDList" />
                      
                      <asp:DropDownList ID="ddlProduct" onchange="javascript:flipflop(this.value);"
                      DataSourceID="objProductSupplimentList"
                      DataTextField="ProductID"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("ProductID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Select By Product Code --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlProduct" />
                      
                      
                      <asp:RequiredFieldValidator id="rfvProduct" runat="server" ErrorMessage="Please Select a Product" 
    Display="None" ControlToValidate="ddlProduct" SetFocusOnError="true" EnableClientScript="true">
    </asp:RequiredFieldValidator> <ajaxToolkit:ValidatorCalloutExtender id="vrfvProducts" runat="server" 
    TargetControlID="rfvProduct" HighlightCssClass="xError">
    </ajaxToolkit:ValidatorCalloutExtender>
                      
                      
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Warehouse" SortExpression="WarehouseID">
                <ItemTemplate>
                    <%#Eval("WarehouseSupplimentByWarehouseID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditWarehouseSupplimentWarehouseIDList"
                      DataSourceID="objWarehouseSupplimentList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="WarehouseSupplID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("WarehouseID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseWarehouseSupplimentWarehouseIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditWarehouseSupplimentWarehouseIDList" />
                      
                      <asp:RequiredFieldValidator id="rfvWarehouse" runat="server" ErrorMessage="Please Select a Warehouse" 
    Display="None" ControlToValidate="ddlEditWarehouseSupplimentWarehouseIDList" SetFocusOnError="true" EnableClientScript="true">
    </asp:RequiredFieldValidator> <ajaxToolkit:ValidatorCalloutExtender id="vrfvWarehouse" runat="server" 
    TargetControlID="rfvWarehouse" HighlightCssClass="xError">
    </ajaxToolkit:ValidatorCalloutExtender>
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
            <asp:TemplateField  HeaderText="AlertType" SortExpression="AlertTypeID">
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
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Stock Level to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objStockLevel" runat="server" 
        InsertMethod="InsertStockLevel" 
        OnInserted="objStockLevel_Inserted"
        TypeName="QI.BLL.WMS.StockLevel" >
        <InsertParameters>
            <asp:Parameter Name="productID" Type="Int64" />
            <asp:Parameter Name="warehouseID" Type="Int64" />
            <asp:Parameter Name="qtyLevel" Type="Int32" />
            <asp:Parameter Name="alertTypeID" Type="Int32" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
        <asp:ObjectDataSource ID="objAlertTypeList" runat="server" 
    SelectMethod="GetAlertTypes"
    TypeName="QI.BLL.WMS.AlertType"></asp:ObjectDataSource>

        <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" 
    SelectMethod="GetWarehouseSuppliments"
    TypeName="QI.BLL.WMS.WarehouseSuppliment"></asp:ObjectDataSource>

        <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
    SelectMethod="GetProductSuppliments"
    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>

     <script language="javascript" type="text/javascript">
         function flipflop(src)
         {
             document.getElementById("ctl00_MainContent_dtvStockLevel_ddlEditProductSupplimentProductIDList").value = src;
             document.getElementById("ctl00_MainContent_dtvStockLevel_ddlProduct").value = src;
         }
     </script>
</asp:Content>