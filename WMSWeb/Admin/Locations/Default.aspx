<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_Location_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Locations</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New Location" OnClick="btnAdd_Click" />
    <asp:Button id="btnPrint" Text="Print Location Barcode" OnClientClick="javascript:parent.GetParentModelPopup1('Print Locations','<iframe src=\'Admin/Locations/PrintBarcode.aspx\' width=\'100%\' height=\'500px\' title=\'Print Location Barcode\' ></iframe>'); return false;"  CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Print Barcodes" />
    <p></p>
    <table cellpadding="5" cellspacing="5" border="0" width="">
      <tr>
        <td>
             <asp:Literal runat="server" ID="lblPageSizePicker">Items per page:</asp:Literal>
            <asp:DropDownList ID="ddlItemsPerPage" runat="server" CssClass="xTextBox" AutoPostBack="True"
               OnSelectedIndexChanged="ddlItemsPerPage_SelectedIndexChanged">
               <asp:ListItem Value="5">5</asp:ListItem>
               <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
               <asp:ListItem Value="25">25</asp:ListItem>
               <asp:ListItem Value="50">50</asp:ListItem>
               <asp:ListItem Value="100">100</asp:ListItem>
            </asp:DropDownList>    
        </td>
        <td>
                <asp:DropDownList ID = "ddlStorageTypeStorageTypeIDList"
                              DataSourceID="objStorageTypeList"
                              DataTextField="DefaultLookUpText"
                              DataValueField="StorageTypeID"
                              AutoPostBack="True"
                              EnableViewState="true"
                              runat="server"
                              CssClass="xTextBox"
                              OnSelectedIndexChanged="ddlStorageTypeStorageTypeIDList_SelectedIndexChanged"
                              AppendDataBoundItems="true" >
                              <asp:ListItem Value="0">All StorageType</asp:ListItem>
            </asp:DropDownList>
            <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlStorageTypeStorageTypeIDList" />

            <asp:ObjectDataSource ID="objStorageTypeList" runat="server" 
            SelectMethod="GetStorageTypes"
            TypeName="QI.BLL.WMS.StorageType"></asp:ObjectDataSource>

         <asp:ObjectDataSource ID="objLocationList" runat="server" 
            SelectMethod="GetLocationsWarehouseID"
            TypeName="QI.BLL.WMS.Location">
            <SelectParameters>
              <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplID" Type="Int64" />
            </SelectParameters>
            </asp:ObjectDataSource>    
    

        </td>
        <td>
           <asp:DropDownList ID = "ddlAccountStatusStatusList"
                      DataSourceID="objAccountStatusList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="Status"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlAccountStatusStatusList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All AccountStatus</asp:ListItem>
            </asp:DropDownList>
            <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server" TargetControlID="ddlAccountStatusStatusList" />

            <asp:ObjectDataSource ID="objAccountStatusList" runat="server" 
            SelectMethod="GetAccountStatuses"
            TypeName="QI.BLL.WMS.AccountStatus"></asp:ObjectDataSource>

        </td>        
      </tr>
      <tr>
        <td>
               <asp:DropDownList ID = "ddlLocationFrom"
                      DataSourceID="objLocationList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="LocationID"
                      AutoPostBack="False"
                      EnableViewState="true"
                      runat="server"                     
                      CssClass="xTextBox"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="">From Location</asp:ListItem>
                </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="lseLocationLocationIDList" runat="server" 
                 TargetControlID="ddlLocationFrom" /> 
                 <asp:RequiredFieldValidator  ValidationGroup="vg1" ID="rfvFrom" EnableClientScript="true" SetFocusOnError="true" 
                                ControlToValidate="ddlLocationFrom" Display="None"
                                 ErrorMessage=" Select Starting Location" runat="server" />
                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvFrom" 
                                TargetControlID="rfvFrom" HighlightCssClass="xError" /> 
                    
        </td>
        <td>
           <asp:DropDownList ID = "ddlLocationTo"
                      DataSourceID="objLocationList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="LocationID"
                      AutoPostBack="False"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">To Location</asp:ListItem>
            </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" 
             TargetControlID="ddlLocationTo" /> 
              <asp:RequiredFieldValidator  ValidationGroup="vg1" ID="rfvTo" EnableClientScript="true" SetFocusOnError="true" 
                            ControlToValidate="ddlLocationTo" Display="None"
                             ErrorMessage=" Select End Location" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvTo" 
                            TargetControlID="rfvTo" HighlightCssClass="xError" /> 
                 &nbsp;
        </td>
        <td>
            <asp:Button id="btnGenerate"  ValidationGroup="vg1" Text="Get Locations" CausesValidation="true" CssClass="xTextBox" runat="server" ToolTip="Get Locations" onclick="btnGenerate_Click" />    
        </td>        
      </tr>
    </table>
   
    
   
    
      

    
     
     
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:GridView ID="gvwLocation" runat="server" DataKeyNames="LocationID" 
          AutoGenerateColumns="False" DataSourceID="objLocation" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwLocation_RowCreated" 
          OnRowCommand="gvwLocation_RowCommand"
          OnDataBound="gvwLocation_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"  Visible='<%# this.IsInRole(QI.Modules.Storage_Locations, QI.AccessLevel.UpdateAccess) %>'   CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"  Visible='<%# this.IsInRole(QI.Modules.Storage_Locations, QI.AccessLevel.DeleteAccess) %>'  OnClientClick="return window.confirm('Are you sure you want to delete the specified WMS_Location?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField  HeaderText="Warehouse" SortExpression="WarehouseID" >
                <ItemTemplate>
                    <%#Eval("WarehouseSupplimentByWarehouseID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtWarehouseID" ReadOnly="false" Text='<%# Bind("WarehouseID") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revWarehouseID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtWarehouseID" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevWarehouseID" TargetControlID="revWarehouseID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvWarehouseID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtWarehouseID" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWarehouseID" TargetControlID="cvWarehouseID" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Zone" SortExpression="Zone" >
                <ItemTemplate>
                    <asp:Label ID="lblZone" Text='<%# Eval("Zone") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtZone" ReadOnly="false" Text='<%# Bind("Zone") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revZone" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtZone" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevZone" TargetControlID="revZone" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvZone" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtZone" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvZone" TargetControlID="cvZone" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Aisle" SortExpression="Aisle" >
                <ItemTemplate>
                    <asp:Label ID="lblAisle" Text='<%# Eval("Aisle") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtAisle" ReadOnly="false" Text='<%# Bind("Aisle") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="5" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revAisle" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,5}$" ControlToValidate="txtAisle" Display="None" ErrorMessage=" Field is greater than 5 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAisle" TargetControlID="revAisle" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAisle" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAisle" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAisle" TargetControlID="cvAisle" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Bay" SortExpression="Bay" >
                <ItemTemplate>
                    <asp:Label ID="lblBay" Text='<%# Eval("Bay") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtBay" ReadOnly="false" Text='<%# Bind("Bay") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="5" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revBay" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,5}$" ControlToValidate="txtBay" Display="None" ErrorMessage=" Field is greater than 5 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevBay" TargetControlID="revBay" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvBay" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtBay" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvBay" TargetControlID="cvBay" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Level" SortExpression="Level" >
                <ItemTemplate>
                    <asp:Label ID="lblLevel" Text='<%# Eval("Level") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtLevel" ReadOnly="false" Text='<%# Bind("Level") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="5" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revLevel" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,5}$" ControlToValidate="txtLevel" Display="None" ErrorMessage=" Field is greater than 5 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLevel" TargetControlID="revLevel" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLevel" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLevel" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLevel" TargetControlID="cvLevel" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Capacity" SortExpression="Capacity" >
                <ItemTemplate>
                    <asp:Label ID="lblCapacity" Text='<%# Eval("Capacity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtCapacity" ReadOnly="false" Text='<%# Bind("Capacity") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revCapacity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtCapacity" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCapacity" TargetControlID="revCapacity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCapacity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCapacity" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCapacity" TargetControlID="cvCapacity" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="UnitOfMeasure (Units)" SortExpression="Units">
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
                <ItemTemplate>
                    <asp:Label ID="lblHeight" Text='<%# Eval("Height") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtHeight" ReadOnly="false" Text='<%# Bind("Height") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revHeight" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,9}$" ControlToValidate="txtHeight" Display="None" ErrorMessage=" Field is greater than 9 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevHeight" TargetControlID="revHeight" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvHeight" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtHeight" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvHeight" TargetControlID="cvHeight" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Length" SortExpression="Length" >
                <ItemTemplate>
                    <asp:Label ID="lblLength" Text='<%# Eval("Length") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtLength" ReadOnly="false" Text='<%# Bind("Length") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revLength" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,9}$" ControlToValidate="txtLength" Display="None" ErrorMessage=" Field is greater than 9 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLength" TargetControlID="revLength" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLength" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLength" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLength" TargetControlID="cvLength" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Width" SortExpression="Width" >
                <ItemTemplate>
                    <asp:Label ID="lblWidth" Text='<%# Eval("Width") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtWidth" ReadOnly="false" Text='<%# Bind("Width") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revWidth" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,9}$" ControlToValidate="txtWidth" Display="None" ErrorMessage=" Field is greater than 9 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevWidth" TargetControlID="revWidth" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvWidth" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtWidth" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWidth" TargetControlID="cvWidth" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField  HeaderText="Bay Type" SortExpression="BayType" >
                <ItemTemplate>
                    <asp:Label ID="lblBayType" Text='<%# Eval("BayType") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtBayType" ReadOnly="false" Text='<%# Bind("BayType") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revBayType" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtBayType" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevBayType" TargetControlID="revBayType" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvBayType" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtBayType" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvBayType" TargetControlID="cvBayType" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Barcode" SortExpression="Barcode" >
                <ItemTemplate>
                    <asp:Label ID="lblBarcode" Text='<%# Eval("Barcode") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtBarcode" ReadOnly="false" Text='<%# Bind("Barcode") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="12" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revBarcode" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,12}$" ControlToValidate="txtBarcode" Display="None" ErrorMessage=" Field is greater than 12 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevBarcode" TargetControlID="revBarcode" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvBarcode" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtBarcode" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvBarcode" TargetControlID="cvBarcode" HighlightCssClass="xError" />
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
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseAccountStatusStatusList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditAccountStatusStatusList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Storage Type" SortExpression="StorageTypeID">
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
          <EmptyDataTemplate><strong>No  Locations to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </ContentTemplate>
      <Triggers>
         <asp:AsyncPostBackTrigger ControlID="ddlStorageTypeStorageTypeIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlAccountStatusStatusList" />
         <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
     </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objLocation" runat="server" 
        InsertMethod="InsertLocation" 
        UpdateMethod="UpdateLocation" 
        DeleteMethod="DeleteLocation" 
        SelectMethod="GetLocationsWarehouseID" 
        SelectCountMethod="GetLocationsWarehouseIDCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.Location" >
          <SelectParameters>
          <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplID" Type="Int64" />          
        </SelectParameters>
        <DeleteParameters>
            <asp:Parameter Name="locationID" Type="Int64" />
        </DeleteParameters>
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
            <asp:Parameter Name="updatedBy" Type="Int32" />
            <asp:Parameter Name="updatedDate" Type="DateTime" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>