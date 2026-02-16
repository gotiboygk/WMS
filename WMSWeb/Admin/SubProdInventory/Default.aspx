<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_SubProdInventory_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">SubProdInventory</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New SubProdInventory" OnClick="btnAdd_Click" />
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
    
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:GridView ID="gvwSubProdInventory" runat="server" DataKeyNames="SubProdCode, WarehouseID" 
          AutoGenerateColumns="False" DataSourceID="objSubProdInventory" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwSubProdInventory_RowCreated" 
          OnRowCommand="gvwSubProdInventory_RowCommand"
          OnDataBound="gvwSubProdInventory_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"     CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"    OnClientClick="return window.confirm('Are you sure you want to delete the specified SubProdInventory?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Sub Prod Code" SortExpression="SubProdCode" >
                <ItemTemplate>
                    <asp:Label ID="lblSubProdCode" Text='<%# Eval("SubProdCode") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtSubProdCode" ReadOnly="false" Text='<%# Bind("SubProdCode") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="13" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvSubProdCode" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtSubProdCode" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvSubProdCode" TargetControlID="rfvSubProdCode" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revSubProdCode" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,13}$" ControlToValidate="txtSubProdCode" Display="None" ErrorMessage=" Field is greater than 13 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSubProdCode" TargetControlID="revSubProdCode" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvSubProdCode" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSubProdCode" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSubProdCode" TargetControlID="cvSubProdCode" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Warehouse I D" SortExpression="WarehouseID" >
                <ItemTemplate>
                    <asp:Label ID="lblWarehouseID" Text='<%# Eval("WarehouseID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtWarehouseID" ReadOnly="false" Text='<%# Bind("WarehouseID") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvWarehouseID" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtWarehouseID" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWarehouseID" TargetControlID="rfvWarehouseID" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revWarehouseID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtWarehouseID" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevWarehouseID" TargetControlID="revWarehouseID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvWarehouseID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtWarehouseID" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWarehouseID" TargetControlID="cvWarehouseID" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Current Quantity" SortExpression="CurrentQuantity" >
                <ItemTemplate>
                    <asp:Label ID="lblCurrentQuantity" Text='<%# Eval("CurrentQuantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtCurrentQuantity" ReadOnly="false" Text='<%# Bind("CurrentQuantity") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvCurrentQuantity" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtCurrentQuantity" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvCurrentQuantity" TargetControlID="rfvCurrentQuantity" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revCurrentQuantity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtCurrentQuantity" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCurrentQuantity" TargetControlID="revCurrentQuantity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCurrentQuantity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCurrentQuantity" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCurrentQuantity" TargetControlID="cvCurrentQuantity" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Reserve Quantity" SortExpression="ReserveQuantity" >
                <ItemTemplate>
                    <asp:Label ID="lblReserveQuantity" Text='<%# Eval("ReserveQuantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtReserveQuantity" ReadOnly="false" Text='<%# Bind("ReserveQuantity") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvReserveQuantity" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtReserveQuantity" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvReserveQuantity" TargetControlID="rfvReserveQuantity" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revReserveQuantity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtReserveQuantity" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevReserveQuantity" TargetControlID="revReserveQuantity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvReserveQuantity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtReserveQuantity" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvReserveQuantity" TargetControlID="cvReserveQuantity" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Defect Quantity" SortExpression="DefectQuantity" >
                <ItemTemplate>
                    <asp:Label ID="lblDefectQuantity" Text='<%# Eval("DefectQuantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDefectQuantity" ReadOnly="false" Text='<%# Bind("DefectQuantity") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDefectQuantity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtDefectQuantity" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDefectQuantity" TargetControlID="revDefectQuantity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDefectQuantity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDefectQuantity" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDefectQuantity" TargetControlID="cvDefectQuantity" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Repair Quantity" SortExpression="RepairQuantity" >
                <ItemTemplate>
                    <asp:Label ID="lblRepairQuantity" Text='<%# Eval("RepairQuantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtRepairQuantity" ReadOnly="false" Text='<%# Bind("RepairQuantity") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="18" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revRepairQuantity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtRepairQuantity" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevRepairQuantity" TargetControlID="revRepairQuantity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvRepairQuantity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtRepairQuantity" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvRepairQuantity" TargetControlID="cvRepairQuantity" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Measure Unit" SortExpression="MeasureUnit" >
                <ItemTemplate>
                    <asp:Label ID="lblMeasureUnit" Text='<%# Eval("MeasureUnit") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtMeasureUnit" ReadOnly="false" Text='<%# Bind("MeasureUnit") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revMeasureUnit" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtMeasureUnit" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevMeasureUnit" TargetControlID="revMeasureUnit" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvMeasureUnit" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtMeasureUnit" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvMeasureUnit" TargetControlID="cvMeasureUnit" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Date Created" SortExpression="DateCreated" >
                <ItemTemplate>
                    <asp:Label ID="lblDateCreated" Text='<%# Eval("DateCreated", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtDateCreated" runat="server" Text='<%# Bind("DateCreated", "{0:d}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgDateCreated" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calDateCreated" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtDateCreated" PopupButtonID="imgDateCreated" /> 
                    <asp:RegularExpressionValidator ID="revDateCreated" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtDateCreated" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDateCreated" TargetControlID="revDateCreated" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDateCreated" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDateCreated" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDateCreated" TargetControlID="cvDateCreated" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Pending Qty" SortExpression="PendingQty" >
                <ItemTemplate>
                    <asp:Label ID="lblPendingQty" Text='<%# Eval("PendingQty") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtPendingQty" ReadOnly="false" Text='<%# Bind("PendingQty") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revPendingQty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtPendingQty" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevPendingQty" TargetControlID="revPendingQty" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvPendingQty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtPendingQty" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvPendingQty" TargetControlID="cvPendingQty" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="R Pending Qty" SortExpression="RPendingQty" >
                <ItemTemplate>
                    <asp:Label ID="lblRPendingQty" Text='<%# Eval("RPendingQty") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtRPendingQty" ReadOnly="false" Text='<%# Bind("RPendingQty") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revRPendingQty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtRPendingQty" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevRPendingQty" TargetControlID="revRPendingQty" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvRPendingQty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtRPendingQty" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvRPendingQty" TargetControlID="cvRPendingQty" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No Sub Prod Inventory to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </ContentTemplate>
      <Triggers>
         <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
     </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objSubProdInventory" runat="server" 
        InsertMethod="InsertSubProdInventory" 
        UpdateMethod="UpdateSubProdInventory" 
        DeleteMethod="DeleteSubProdInventory" 
        SelectMethod="GetSubProdInventories" 
        SelectCountMethod="GetSubProdInventoriesCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.Inventory.SubProdInventory" >
        <DeleteParameters>
            <asp:Parameter Name="subProdCode" Type="String" />
            <asp:Parameter Name="warehouseID" Type="Int32" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="subProdCode" Type="String" />
            <asp:Parameter Name="warehouseID" Type="Int32" />
            <asp:Parameter Name="currentQuantity" Type="Decimal" />
            <asp:Parameter Name="reserveQuantity" Type="Decimal" />
            <asp:Parameter Name="defectQuantity" Type="Int64" />
            <asp:Parameter Name="repairQuantity" Type="Decimal" />
            <asp:Parameter Name="measureUnit" Type="String" />
            <asp:Parameter Name="dateCreated" Type="DateTime" />
            <asp:Parameter Name="pendingQty" Type="Decimal" />
            <asp:Parameter Name="rPendingQty" Type="Decimal" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>