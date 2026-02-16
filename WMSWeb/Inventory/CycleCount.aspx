<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="CycleCount.aspx.cs" Inherits="QI.UI.Admin.Admin_Inventory_CycleCount" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section">Stock Count</div><p></p>

<asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <div id="divPrint">
      <asp:GridView ID="gvwInventory" runat="server" DataKeyNames="productSupplimentID,UOM,LocationID" 
          AutoGenerateColumns="False" DataSourceID="objInventory" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwInventory_RowCreated" 
          OnRowCommand="gvwInventory_RowCommand"
          OnDataBound="gvwInventory_DataBound" >
          <Columns>
           <asp:TemplateField  HeaderText="S.No" >
                <ItemTemplate>
                   <%#Container.DataItemIndex+1 %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="ProductID" SortExpression="ProductSupplimentID">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Product Name" SortExpression="ProductSupplimentID">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditProductSupplimentProductSupplimentIDList"
                      DataSourceID="objProductSupplimentList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("ProductSupplimentID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditProductSupplimentProductSupplimentIDList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Qty" SortExpression="Quantity" >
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
            <asp:TemplateField  HeaderText="Res. Qty" SortExpression="ReservedQuantity" >
                <ItemTemplate>
                    <asp:Label ID="lblReservedQuantity" Text='<%# Eval("ReservedQuantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtReservedQuantity" ReadOnly="false" Text='<%# Bind("ReservedQuantity") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revReservedQuantity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtReservedQuantity" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevReservedQuantity" TargetControlID="revReservedQuantity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvReservedQuantity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtReservedQuantity" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvReservedQuantity" TargetControlID="cvReservedQuantity" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="Total Qty" SortExpression="ReservedQuantity" >
                <ItemTemplate>
                <asp:Label ID="lblTotalQuantity" Text='<%# Eval("TotalQuantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="UOM" SortExpression="UOM">
                <ItemTemplate>
                    <%#Eval("UnitOfMeasureByUOM.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditUnitOfMeasureUOMList"
                      DataSourceID="objUnitOfMeasureList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="UOMID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("UOM") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseUnitOfMeasureUOMList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditUnitOfMeasureUOMList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Batch No" SortExpression="BatchNo" >
                <ItemTemplate>
                    <asp:Label ID="lblBatchNo" Text='<%# Eval("BatchNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtBatchNo" ReadOnly="false" Text='<%# Bind("BatchNo") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revBatchNo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtBatchNo" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevBatchNo" TargetControlID="revBatchNo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvBatchNo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtBatchNo" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvBatchNo" TargetControlID="cvBatchNo" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Location" SortExpression="LocationID">
                <ItemTemplate>
                    <%#Eval("LocationByLocationID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditLocationLocationIDList"
                      DataSourceID="objLocationList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="LocationID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("LocationID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseLocationLocationIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditLocationLocationIDList" />
                </EditItemTemplate>
            </asp:TemplateField>            
            <asp:TemplateField  HeaderText="Physical Qty" >
                <ItemTemplate>
                    <asp:TextBox ID="txtQty" CssClass="xTextBox" runat="server" ></asp:TextBox>
                    <asp:RegularExpressionValidator ID="revFactor2" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtQty" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevFactor2" TargetControlID="revFactor2" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvFactor2" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtQty" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvFactor2" TargetControlID="cvFactor2" HighlightCssClass="xError" />
                </ItemTemplate>               
            </asp:TemplateField>            
          </Columns>
          <EmptyDataTemplate><strong>No Inventory to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </div>
      </ContentTemplate>     
    </asp:UpdatePanel> <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress> <asp:ObjectDataSource ID="objInventory" runat="server" 
        InsertMethod="InsertInventory" 
        UpdateMethod="UpdateInventory" 
        DeleteMethod="DeleteInventory" 
        SelectMethod="GetInventoriesWarehouseSupplimentID" 
        SelectCountMethod="GetInventoriesWarehouseSupplimentIDCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.Inventory" >
        
        <SelectParameters>
          <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplID" Type="Int64" />
          <asp:Parameter Type="Boolean" Name="CheckOnlyAvailableInventory"  DefaultValue="1"/>
        </SelectParameters>
    
        <DeleteParameters>
            <asp:Parameter Name="lMID" Type="String" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="lMID" Type="String" />
            <asp:Parameter Name="productSupplimentID" Type="Int64" />
            <asp:Parameter Name="quantity" Type="Int32" />
            <asp:Parameter Name="reservedQuantity" Type="Int32" />
            <asp:Parameter Name="uOM" Type="Int32" />
            <asp:Parameter Name="batchNo" Type="String" />
            <asp:Parameter Name="locationID" Type="Int64" />
            <asp:Parameter Name="stockTypeID" Type="Int32" />
            <asp:Parameter Name="subStockTypeID" Type="Int32" />
            <asp:Parameter Name="putawayDate" Type="DateTime" />
            <asp:Parameter Name="status" Type="String" />
            <asp:Parameter Name="warehouseSupplimentID" Type="Int64" />
            <asp:Parameter Name="updatedBy" Type="Int32" />
            <asp:Parameter Name="updatedate" Type="DateTime" />
        </UpdateParameters>
    </asp:ObjectDataSource>
    <br />
     <asp:Button id="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox" runat="server" 
     ToolTip="Export to Excel" onclick="btnExport_Click"  />&nbsp; <asp:Button id="btnCount" Text="Record Stock Count" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Record Stock Count" onclick="btnCount_Click"  />
</asp:Content>