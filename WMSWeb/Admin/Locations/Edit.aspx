<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Edit.aspx.cs" Inherits="QI.UI.Admin.Admin_Location_Test" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Edit the Location</div>
    <p>Fields with <span class="compulsary">*</span> are required.</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvLocation" runat="server" DataKeyNames="LocationID" 
          AutoGenerateRows="False" DataSourceID="objLocation" 
          CssClass="DetailsView" DefaultMode="Edit" OnItemCommand="dtvLocation_ItemCommand">
          <Fields>
            
            <asp:TemplateField  HeaderText="Warehouse " SortExpression="WarehouseID" >
                <ItemTemplate>
                    <%#Eval("WarehouseSupplimentByWarehouseID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                  <%#Eval("WarehouseSupplimentByWarehouseID.DefaultLookUpText")%>
                  <asp:Label style="display:none;" ID="lblWarehouse" Text='<%# Bind("WarehouseID")  %>' runat="server" ></asp:Label>                   
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Zone" SortExpression="Zone" >
                <ItemTemplate>
                    <asp:Label ID="lblZone" Text='<%# Eval("Zone") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                   <asp:Label ID="lblZone" Text='<%# Bind("Zone") %>' runat="server" ></asp:Label>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Aisle / Bay / Level" SortExpression="Aisle" >
                <ItemTemplate>
                    <asp:Label ID="lblAisle" Text='<%# Eval("Aisle") %>' runat="server" ></asp:Label>
                     /
                    <asp:Label ID="lblBay" Text='<%# Eval("Bay") %>' runat="server" ></asp:Label>
                     /
                    <asp:Label ID="lblLevel" Text='<%# Eval("Level") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                   <asp:Label ID="lblAisle" Text='<%# Bind("Aisle") %>' runat="server" ></asp:Label>
                     /
                    <asp:Label ID="lblBay" Text='<%# Bind("Bay") %>' runat="server" ></asp:Label>
                     /
                    <asp:Label ID="lblLevel" Text='<%# Bind("Level") %>' runat="server" ></asp:Label>
                </EditItemTemplate>
            </asp:TemplateField>  
            <asp:TemplateField  HeaderText="Capacity" SortExpression="Capacity" >
            <HeaderTemplate>
              Capacity  <span class="compulsary">*</span>
            </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblCapacity" Text='<%# Eval("Capacity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtCapacity" ReadOnly="false" Text='<%# Bind("Capacity") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/> Units
                     <asp:RequiredFieldValidator ID="rfvCapacity" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtCapacity" Display="None"
                     ErrorMessage=" Please Enter Capacity" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvCapacity" 
                    TargetControlID="rfvCapacity" HighlightCssClass="xError" /> 
                    <asp:RegularExpressionValidator ID="revCapacity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtCapacity" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCapacity" TargetControlID="revCapacity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCapacity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCapacity" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCapacity" TargetControlID="cvCapacity" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Unit Of Measure " SortExpression="Units">
                <ItemTemplate>
                    <%#Eval("UnitOfMeasureByUnits.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditUnitOfMeasureUnitsList"
                      DataSourceID="objUnitOfMeasureList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="UOMID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("Units") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseUnitOfMeasureUnitsList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditUnitOfMeasureUnitsList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Height" SortExpression="Height" >
                <HeaderTemplate>
                  Height  <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblHeight" Text='<%# Eval("Height") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtHeight" ReadOnly="false" Text='<%# Bind("Height") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/> M
                     <asp:RequiredFieldValidator ID="rfvHeight" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtHeight" Display="None"
                     ErrorMessage=" Please Enter the Height" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvHeight" 
                    TargetControlID="rfvHeight" HighlightCssClass="xError" /> 
                    <asp:RegularExpressionValidator ID="revHeight" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,9}$" ControlToValidate="txtHeight" Display="None" ErrorMessage=" Field is greater than 9 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevHeight" TargetControlID="revHeight" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvHeight" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtHeight" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvHeight" TargetControlID="cvHeight" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Length" SortExpression="Length" >
              <HeaderTemplate>
                  Length  <span class="compulsary">*</span>
               </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblLength" Text='<%# Eval("Length") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtLength" ReadOnly="false" Text='<%# Bind("Length") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/> M
                    <asp:RequiredFieldValidator ID="rfvLength" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtLength" Display="None"
                     ErrorMessage=" Please Enter the Legnth" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvLength" 
                    TargetControlID="rfvLength" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revLength" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,9}$" ControlToValidate="txtLength" Display="None" ErrorMessage=" Field is greater than 9 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLength" TargetControlID="revLength" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLength" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLength" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLength" TargetControlID="cvLength" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  SortExpression="Width" >
            <HeaderTemplate>
              Width  <span class="compulsary">*</span>
            </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblWidth" Text='<%# Eval("Width") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtWidth" ReadOnly="false" Text='<%# Bind("Width") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/> M
                    <asp:RequiredFieldValidator ID="rfvWidth" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtWidth" Display="None"
                     ErrorMessage=" Please Enter the Width" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWidth" 
                    TargetControlID="rfvWidth" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revWidth" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,9}$" ControlToValidate="txtWidth" Display="None" ErrorMessage=" Field is greater than 9 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevWidth" TargetControlID="revWidth" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvWidth" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtWidth" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWidth" TargetControlID="cvWidth" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  SortExpression="LabelWidth" >
            <HeaderTemplate>
              Label Width  <span class="compulsary">*</span>
            </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblLabelWidth" Text='<%# Eval("LabelWidth") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtLabelWidth" ReadOnly="false" Text='<%# Bind("LabelWidth") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/> M
                     <asp:RequiredFieldValidator ID="rfvLabelWidth" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtLabelWidth" Display="None"
                     ErrorMessage=" Please Enter the Label Width" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvLabelWidth" 
                    TargetControlID="rfvLabelWidth" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revLabelWidth" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,9}$" ControlToValidate="txtLabelWidth" Display="None" ErrorMessage=" Field is greater than 9 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLabelWidth" TargetControlID="revLabelWidth" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLabelWidth" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLabelWidth" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLabelWidth" TargetControlID="cvLabelWidth" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Label Height" SortExpression="LabelHeight" >
            <HeaderTemplate>
              Label Height  <span class="compulsary">*</span>
            </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblLabelHeight" Text='<%# Eval("LabelHeight") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtLabelHeight" ReadOnly="false" Text='<%# Bind("LabelHeight") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/> M
                    <asp:RequiredFieldValidator ID="rfvLabelHeight" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtLabelHeight" Display="None"
                     ErrorMessage=" Please Enter the Label Height" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvLabelHeight" 
                    TargetControlID="rfvLabelHeight" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revLabelHeight" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,9}$" ControlToValidate="txtLabelHeight" Display="None" ErrorMessage=" Field is greater than 9 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLabelHeight" TargetControlID="revLabelHeight" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLabelHeight" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLabelHeight" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLabelHeight" TargetControlID="cvLabelHeight" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Label Length" SortExpression="LabelLength" >
              <HeaderTemplate>
               Label Length <span class="compulsary">*</span>
              </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblLabelLength" Text='<%# Eval("LabelLength") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtLabelLength" ReadOnly="false" Text='<%# Bind("LabelLength") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/> M
                    <asp:RequiredFieldValidator ID="rfvLabelLength" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtLabelLength" Display="None"
                     ErrorMessage=" Please Enter the Label Length" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvLabelLength" 
                    TargetControlID="rfvLabelLength" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revLabelLength" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,9}$" ControlToValidate="txtLabelLength" Display="None" ErrorMessage=" Field is greater than 9 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLabelLength" TargetControlID="revLabelLength" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLabelLength" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLabelLength" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLabelLength" TargetControlID="cvLabelLength" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Bay Type" SortExpression="BayType" >
            <HeaderTemplate>
              Bay Type  <span class="compulsary">*</span>
            </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblBayType" Text='<%# Eval("BayType") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                     <asp:DropDownList ID="ddlEditBayTypeList"                     
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("BayType") %>'
                      runat="server" 
                      CssClass="xTextBox">
                      <asp:ListItem >Rack</asp:ListItem>
                      <asp:ListItem >Shelf</asp:ListItem>
                      <asp:ListItem >Pallet</asp:ListItem>
                    </asp:DropDownList>                  
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField   HeaderText="Barcode" SortExpression="Barcode" >
                <ItemTemplate>
                    <asp:Label ID="lblBarcode" Text='<%# Eval("Barcode") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                   <asp:Label ID="lblBarcode" Text='<%# Bind("Barcode") %>' runat="server" ></asp:Label>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    <%#Eval("AccountStatusByStatus.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditAccountStatusStatusList"
                      DataSourceID="objAccountStatusList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="Status"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("Status") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true">
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseAccountStatusStatusList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditAccountStatusStatusList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Storage Type " SortExpression="StorageTypeID">
               <HeaderTemplate>
                  Storage Type  <span class="compulsary">*</span>
               </HeaderTemplate>
                <ItemTemplate>
                    <%#Eval("StorageTypeByStorageTypeID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditStorageTypeStorageTypeIDList"
                      DataSourceID="objStorageTypeList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="StorageTypeID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("StorageTypeID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseStorageTypeStorageTypeIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditStorageTypeStorageTypeIDList" />
                      
                         <asp:RequiredFieldValidator ID="rfvStorageType" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="ddlEditStorageTypeStorageTypeIDList" Display="None"
                     ErrorMessage="Select Storage Type" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvStorageType" 
                    TargetControlID="rfvStorageType" HighlightCssClass="xError" /> 
                
                </EditItemTemplate>
            </asp:TemplateField>           
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="True" ShowInsertButton="False" />
          </Fields>
          <EmptyDataTemplate><strong>No  Locations to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objLocation" runat="server" 
        UpdateMethod="UpdateLocation" 
        OnUpdated="objLocation_Updated"
        SelectMethod="GetLocationByID"
        TypeName="QI.BLL.WMS.Location" >
        <SelectParameters>
            <asp:QueryStringParameter Name="locationID" QueryStringField="vikatakavi" Type="Int64" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="locationID" Type="Int64" />
            <asp:Parameter Name="warehouseID" Type="Int64" />
            <asp:Parameter Name="zone" Type="String" />
            <asp:Parameter Name="aisle" Type="Int16" />
            <asp:Parameter Name="bay" Type="Int16" />
            <asp:Parameter Name="level" Type="Int16" />  
            <asp:Parameter Name="capacity" Type="Int32" />
            <asp:Parameter Name="units" Type="Int32" />
            <asp:Parameter Name="height" Type="Decimal" />
            <asp:Parameter Name="length" Type="Decimal" />
            <asp:Parameter Name="width" Type="Decimal" />
            <asp:Parameter Name="labelWidth" Type="Decimal" />
            <asp:Parameter Name="labelHeight" Type="Decimal" />
            <asp:Parameter Name="labelLength" Type="Decimal" />
            <asp:Parameter Name="bayType" Type="String" />
            <asp:Parameter Name="barcode" Type="String" />
            <asp:Parameter Name="status" Type="String" />
            <asp:Parameter Name="storageTypeID" Type="Int32" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
        </UpdateParameters>
    </asp:ObjectDataSource>
    
    
    <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" 
    SelectMethod="GetWarehouseSuppliments"
    TypeName="QI.BLL.WMS.WarehouseSuppliment"></asp:ObjectDataSource>
    
        <asp:ObjectDataSource ID="objStorageTypeList" runat="server" 
    SelectMethod="GetStorageTypes"
    TypeName="QI.BLL.WMS.StorageType"></asp:ObjectDataSource>

        <asp:ObjectDataSource ID="objUnitOfMeasureList" runat="server" 
    SelectMethod="GetUnitOfMeasures"
    TypeName="QI.BLL.WMS.UnitOfMeasure"></asp:ObjectDataSource>

        <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource>

        <asp:ObjectDataSource ID="objAccountStatusList" runat="server" 
    SelectMethod="GetAccountStatuses"
    TypeName="QI.BLL.WMS.AccountStatus"></asp:ObjectDataSource>

</asp:Content>