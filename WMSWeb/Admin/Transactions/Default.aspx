<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_Transaction_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Transactions</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New Transaction" OnClick="btnAdd_Click" />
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
      <asp:GridView ID="gvwTransaction" runat="server" DataKeyNames="TransactionID" 
          AutoGenerateColumns="False" DataSourceID="objTransaction" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwTransaction_RowCreated" 
          OnRowCommand="gvwTransaction_RowCommand"
          OnDataBound="gvwTransaction_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"     CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"    OnClientClick="return window.confirm('Are you sure you want to delete the specified Transaction?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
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
            <asp:TemplateField  HeaderText="Trans Type" SortExpression="TransType" >
                <ItemTemplate>
                    <asp:Label ID="lblTransType" Text='<%# Eval("TransType") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtTransType" ReadOnly="false" Text='<%# Bind("TransType") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvTransType" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtTransType" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvTransType" TargetControlID="rfvTransType" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revTransType" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtTransType" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevTransType" TargetControlID="revTransType" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvTransType" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtTransType" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvTransType" TargetControlID="cvTransType" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Ship No" SortExpression="ShipNo" >
                <ItemTemplate>
                    <asp:Label ID="lblShipNo" Text='<%# Eval("ShipNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtShipNo" ReadOnly="false" Text='<%# Bind("ShipNo") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="18" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revShipNo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtShipNo" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipNo" TargetControlID="revShipNo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvShipNo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtShipNo" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipNo" TargetControlID="cvShipNo" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Inv I D" SortExpression="InvID" >
                <ItemTemplate>
                    <asp:Label ID="lblInvID" Text='<%# Eval("InvID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtInvID" ReadOnly="false" Text='<%# Bind("InvID") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revInvID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtInvID" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevInvID" TargetControlID="revInvID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvInvID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtInvID" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvInvID" TargetControlID="cvInvID" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="D N I D" SortExpression="DNID" >
                <ItemTemplate>
                    <asp:Label ID="lblDNID" Text='<%# Eval("DNID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDNID" ReadOnly="false" Text='<%# Bind("DNID") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDNID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtDNID" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDNID" TargetControlID="revDNID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDNID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDNID" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDNID" TargetControlID="cvDNID" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="S S E I D" SortExpression="SSEID" >
                <ItemTemplate>
                    <asp:Label ID="lblSSEID" Text='<%# Eval("SSEID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtSSEID" ReadOnly="false" Text='<%# Bind("SSEID") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revSSEID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtSSEID" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSSEID" TargetControlID="revSSEID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvSSEID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSSEID" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSSEID" TargetControlID="cvSSEID" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Supplier I D" SortExpression="SupplierID" >
                <ItemTemplate>
                    <asp:Label ID="lblSupplierID" Text='<%# Eval("SupplierID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtSupplierID" ReadOnly="false" Text='<%# Bind("SupplierID") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="5" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revSupplierID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,5}$" ControlToValidate="txtSupplierID" Display="None" ErrorMessage=" Field is greater than 5 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSupplierID" TargetControlID="revSupplierID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvSupplierID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSupplierID" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSupplierID" TargetControlID="cvSupplierID" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="P O No" SortExpression="PONo" >
                <ItemTemplate>
                    <asp:Label ID="lblPONo" Text='<%# Eval("PONo") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtPONo" ReadOnly="false" Text='<%# Bind("PONo") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revPONo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtPONo" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevPONo" TargetControlID="revPONo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvPONo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtPONo" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvPONo" TargetControlID="cvPONo" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Master Lot No" SortExpression="MasterLotNo" >
                <ItemTemplate>
                    <asp:Label ID="lblMasterLotNo" Text='<%# Eval("MasterLotNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtMasterLotNo" ReadOnly="false" Text='<%# Bind("MasterLotNo") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revMasterLotNo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtMasterLotNo" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevMasterLotNo" TargetControlID="revMasterLotNo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvMasterLotNo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtMasterLotNo" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvMasterLotNo" TargetControlID="cvMasterLotNo" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Prod Code" SortExpression="ProdCode" >
                <ItemTemplate>
                    <asp:Label ID="lblProdCode" Text='<%# Eval("ProdCode") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtProdCode" ReadOnly="false" Text='<%# Bind("ProdCode") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="13" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvProdCode" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtProdCode" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProdCode" TargetControlID="rfvProdCode" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revProdCode" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,13}$" ControlToValidate="txtProdCode" Display="None" ErrorMessage=" Field is greater than 13 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevProdCode" TargetControlID="revProdCode" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvProdCode" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtProdCode" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvProdCode" TargetControlID="cvProdCode" HighlightCssClass="xError" />
                </EditItemTemplate>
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
            <asp:TemplateField  HeaderText="Prod Quantity" SortExpression="ProdQuantity" >
                <ItemTemplate>
                    <asp:Label ID="lblProdQuantity" Text='<%# Eval("ProdQuantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtProdQuantity" ReadOnly="false" Text='<%# Bind("ProdQuantity") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvProdQuantity" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtProdQuantity" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProdQuantity" TargetControlID="rfvProdQuantity" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revProdQuantity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtProdQuantity" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevProdQuantity" TargetControlID="revProdQuantity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvProdQuantity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtProdQuantity" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvProdQuantity" TargetControlID="cvProdQuantity" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Sub Prod Quantity" SortExpression="SubProdQuantity" >
                <ItemTemplate>
                    <asp:Label ID="lblSubProdQuantity" Text='<%# Eval("SubProdQuantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtSubProdQuantity" ReadOnly="false" Text='<%# Bind("SubProdQuantity") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvSubProdQuantity" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtSubProdQuantity" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvSubProdQuantity" TargetControlID="rfvSubProdQuantity" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revSubProdQuantity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtSubProdQuantity" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSubProdQuantity" TargetControlID="revSubProdQuantity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvSubProdQuantity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSubProdQuantity" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSubProdQuantity" TargetControlID="cvSubProdQuantity" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Trans Date" SortExpression="TransDate" >
                <ItemTemplate>
                    <asp:Label ID="lblTransDate" Text='<%# Eval("TransDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtTransDate" runat="server" Text='<%# Bind("TransDate", "{0:d}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:RequiredFieldValidator ID="rfvTransDate" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtTransDate" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvTransDate" TargetControlID="rfvTransDate" HighlightCssClass="xError" />
                    <asp:Image ID="imgTransDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calTransDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtTransDate" PopupButtonID="imgTransDate" /> 
                    <asp:RegularExpressionValidator ID="revTransDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtTransDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevTransDate" TargetControlID="revTransDate" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvTransDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtTransDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvTransDate" TargetControlID="cvTransDate" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Create Date" SortExpression="CreateDate" >
                <ItemTemplate>
                    <asp:Label ID="lblCreateDate" Text='<%# Eval("CreateDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtCreateDate" runat="server" Text='<%# Bind("CreateDate", "{0:d}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:RequiredFieldValidator ID="rfvCreateDate" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtCreateDate" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvCreateDate" TargetControlID="rfvCreateDate" HighlightCssClass="xError" />
                    <asp:Image ID="imgCreateDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calCreateDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtCreateDate" PopupButtonID="imgCreateDate" /> 
                    <asp:RegularExpressionValidator ID="revCreateDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtCreateDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCreateDate" TargetControlID="revCreateDate" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCreateDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCreateDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCreateDate" TargetControlID="cvCreateDate" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="User I D" SortExpression="UserID" >
                <ItemTemplate>
                    <asp:Label ID="lblUserID" Text='<%# Eval("UserID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtUserID" ReadOnly="false" Text='<%# Bind("UserID") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvUserID" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtUserID" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvUserID" TargetControlID="rfvUserID" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revUserID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtUserID" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevUserID" TargetControlID="revUserID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvUserID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtUserID" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvUserID" TargetControlID="cvUserID" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Is Active" SortExpression="IsActive" >
                <ItemTemplate>
                    <asp:Label ID="lblIsActive" Text='<%# Eval("IsActive") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtIsActive" ReadOnly="false" Text='<%# Bind("IsActive") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvIsActive" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtIsActive" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvIsActive" TargetControlID="rfvIsActive" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revIsActive" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtIsActive" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIsActive" TargetControlID="revIsActive" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIsActive" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIsActive" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIsActive" TargetControlID="cvIsActive" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Remark" SortExpression="Remark" >
                <ItemTemplate>
                    <asp:Label ID="lblRemark" Text='<%# Eval("Remark") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtRemark" ReadOnly="false" Text='<%# Bind("Remark") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="8000" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revRemark" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,8000}$" ControlToValidate="txtRemark" Display="None" ErrorMessage=" Field is greater than 8000 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevRemark" TargetControlID="revRemark" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvRemark" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtRemark" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvRemark" TargetControlID="cvRemark" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Available O B" SortExpression="AvailableOB" >
                <ItemTemplate>
                    <asp:Label ID="lblAvailableOB" Text='<%# Eval("AvailableOB") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtAvailableOB" ReadOnly="false" Text='<%# Bind("AvailableOB") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revAvailableOB" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtAvailableOB" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAvailableOB" TargetControlID="revAvailableOB" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAvailableOB" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAvailableOB" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAvailableOB" TargetControlID="cvAvailableOB" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Reserve O B" SortExpression="ReserveOB" >
                <ItemTemplate>
                    <asp:Label ID="lblReserveOB" Text='<%# Eval("ReserveOB") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtReserveOB" ReadOnly="false" Text='<%# Bind("ReserveOB") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revReserveOB" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtReserveOB" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevReserveOB" TargetControlID="revReserveOB" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvReserveOB" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtReserveOB" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvReserveOB" TargetControlID="cvReserveOB" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No Transactions to show.</strong></EmptyDataTemplate>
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
    <asp:ObjectDataSource ID="objTransaction" runat="server" 
        InsertMethod="InsertTransaction" 
        UpdateMethod="UpdateTransaction" 
        DeleteMethod="DeleteTransaction" 
        SelectMethod="GetTransactions" 
        SelectCountMethod="GetTransactionsCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.Inventory.Transaction" >
        <DeleteParameters>
            <asp:Parameter Name="transactionID" Type="Int64" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="transactionID" Type="Int64" />
            <asp:Parameter Name="warehouseID" Type="Int32" />
            <asp:Parameter Name="transType" Type="Int32" />
            <asp:Parameter Name="shipNo" Type="Decimal" />
            <asp:Parameter Name="invID" Type="Int64" />
            <asp:Parameter Name="dNID" Type="Int64" />
            <asp:Parameter Name="sSEID" Type="Int64" />
            <asp:Parameter Name="supplierID" Type="String" />
            <asp:Parameter Name="pONo" Type="Decimal" />
            <asp:Parameter Name="masterLotNo" Type="Int32" />
            <asp:Parameter Name="prodCode" Type="String" />
            <asp:Parameter Name="subProdCode" Type="String" />
            <asp:Parameter Name="prodQuantity" Type="Int64" />
            <asp:Parameter Name="subProdQuantity" Type="Decimal" />
            <asp:Parameter Name="transDate" Type="DateTime" />
            <asp:Parameter Name="createDate" Type="DateTime" />
            <asp:Parameter Name="userID" Type="String" />
            <asp:Parameter Name="isActive" Type="Byte" />
            <asp:Parameter Name="remark" Type="String" />
            <asp:Parameter Name="availableOB" Type="Int64" />
            <asp:Parameter Name="reserveOB" Type="Int64" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>