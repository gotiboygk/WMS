<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_Location_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section">
    Add a new Location</div>
    <p>Fields with <span class="compulsary">*</span> are required.</p>
<asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
<ContentTemplate>
<asp:DetailsView id="dtvLocation" runat="server" OnItemCommand="dtvLocation_ItemCommand" DefaultMode="Insert" CssClass="DetailsView" DataSourceID="objLocation" AutoGenerateRows="False" DataKeyNames="LocationID" OnItemInserting="dtvLocation_ItemInserting"><EmptyDataTemplate>
<strong>No  Locations to show.</strong>
</EmptyDataTemplate>
<Fields>
<asp:TemplateField  SortExpression="WarehouseID">

<EditItemTemplate>
<asp:DropDownList id="ddlEditWarehouseSupplimentWarehouseSupplimentIDList" runat="server" CssClass="xTextBox" DataSourceID="objWarehouseSupplimentList" AppendDataBoundItems="true" SelectedValue='<%# Bind("WarehouseID") %>' EnableViewState="true" DataValueField="WarehouseSupplID" DataTextField="DefaultLookUpText" __designer:wfdid="w1"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList> <asp:RequiredFieldValidator id="rfvWarehouseID" runat="server" ErrorMessage=" Please Select a Warehouse" Display="None" ControlToValidate="ddlEditWarehouseSupplimentWarehouseSupplimentIDList" SetFocusOnError="true" EnableClientScript="true" __designer:wfdid="w2"></asp:RequiredFieldValidator> <ajaxToolkit:ValidatorCalloutExtender id="vrfvWarehouseID" runat="server" HighlightCssClass="xError" TargetControlID="rfvWarehouseID" __designer:errorcontrol="'xError' could not be set on property 'HighlightCssClass'."></ajaxToolkit:ValidatorCalloutExtender> <ajaxToolkit:ListSearchExtender id="lseWarehouseSupplimentWarehouseSupplimentIDList" runat="server" TargetControlID="ddlEditWarehouseSupplimentWarehouseSupplimentIDList" QueryTimeout="2000" PromptCssClass="ListSearchExtenderPrompt" __designer:errorcontrol="'2000' could not be set on property 'QueryTimeout'."></ajaxToolkit:ListSearchExtender> 
</EditItemTemplate>
<ItemTemplate>
                    <%#Eval("WarehouseSupplimentByWarehouseID.DefaultLookUpText")%>
                
</ItemTemplate>
<HeaderTemplate>
    Warehouse  <span class="compulsary">*</span>
</HeaderTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Zone" SortExpression="Zone">
<HeaderTemplate>
    Zone  <span class="compulsary">*</span>
</HeaderTemplate>
<EditItemTemplate>
                    <asp:TextBox id="txtZone" ReadOnly="false" Text='<%# Bind("Zone") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                     <asp:RequiredFieldValidator ID="rfvZone" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtZone" Display="None"
                     ErrorMessage=" Please Enter The Zone" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvZone" 
                    TargetControlID="rfvZone" HighlightCssClass="xError" /> 
                    <asp:RegularExpressionValidator ID="revZone" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtZone" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevZone" TargetControlID="revZone" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvZone" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtZone" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvZone" TargetControlID="cvZone" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblZone" Text='<%# Eval("Zone") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField SortExpression="Aisle">
<HeaderTemplate>
    Aisle / Bay / Level start Position  <span class="compulsary">*</span>
</HeaderTemplate>
<EditItemTemplate>
                    <asp:TextBox id="txtAisle" ReadOnly="false" Text='<%# Bind("Aisle1") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="2" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvAisle" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtAisle" Display="None"
                     ErrorMessage=" Please Enter Starting Aisle" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvAisle" 
                    TargetControlID="rfvAisle" HighlightCssClass="xError" /> 
                    <asp:RegularExpressionValidator ID="revAisle" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2}$" ControlToValidate="txtAisle" Display="None" ErrorMessage=" Field is greater than 2 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAisle" TargetControlID="revAisle" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAisle" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAisle" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAisle" TargetControlID="cvAisle" HighlightCssClass="xError" />
                    /
                    <asp:TextBox id="txtBay" ReadOnly="false" Text='<%# Bind("Bay1") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="2" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvBay" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtBay" Display="None"
                     ErrorMessage=" Please Enter Starting Bay" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvBay" 
                    TargetControlID="rfvBay" HighlightCssClass="xError" /> 
                    <asp:RegularExpressionValidator ID="revBay" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2}$" ControlToValidate="txtBay" Display="None" ErrorMessage=" Field is greater than 2 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevBay" TargetControlID="revBay" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvBay" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtBay" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvBay" TargetControlID="cvBay" HighlightCssClass="xError" />
                    /
                     <asp:TextBox id="txtLevel" ReadOnly="false" Text='<%# Bind("Level1") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="2" CssClass="xTextBox" runat="server"/>
                     <asp:RequiredFieldValidator ID="rfvLevel" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtLevel" Display="None"
                     ErrorMessage=" Please Enter Starting Level" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvLevel" 
                    TargetControlID="rfvLevel" HighlightCssClass="xError" /> 
                    
                    <asp:RegularExpressionValidator ID="revLevel" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2}$" ControlToValidate="txtLevel" Display="None" ErrorMessage=" Field is greater than 2 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLevel" TargetControlID="revLevel" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLevel" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLevel" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLevel" TargetControlID="cvLevel" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblAisle" Text='<%# Eval("Aisle") %>' runat="server" ></asp:Label>
                     /
                    <asp:Label ID="lblBay" Text='<%# Eval("Bay") %>' runat="server" ></asp:Label>
                     /
                    <asp:Label ID="lblLevel" Text='<%# Eval("Level") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Aisle / Bay / Level End Position" SortExpression="Aisle">
<HeaderTemplate>
    Aisle / Bay / Level End Position  <span class="compulsary">*</span>
</HeaderTemplate>
<EditItemTemplate>
                    <asp:TextBox id="txtAisle1" ReadOnly="false" Text='<%# Bind("Aisle2") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="2" CssClass="xTextBox" runat="server"/>
                     <asp:RequiredFieldValidator ID="rfvAisle1" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtAisle1" Display="None"
                     ErrorMessage=" Please Enter Ending Aisle" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvAisle1" 
                    TargetControlID="rfvAisle1" HighlightCssClass="xError" /> 
                    <asp:RegularExpressionValidator ID="revAisle1" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2}$" ControlToValidate="txtAisle1" Display="None" ErrorMessage=" Field is greater than 2 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAisle1" TargetControlID="revAisle1" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAisle1" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAisle1" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAisle1" TargetControlID="cvAisle1" HighlightCssClass="xError" />
                    /
                    <asp:TextBox id="txtBay1" ReadOnly="false" Text='<%# Bind("Bay2") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="2" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvBay1" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtBay1" Display="None"
                     ErrorMessage=" Please Enter Ending Bay" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvBay1" 
                    TargetControlID="rfvBay1" HighlightCssClass="xError" /> 
                    <asp:RegularExpressionValidator ID="revBay1" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2}$" ControlToValidate="txtBay1" Display="None" ErrorMessage=" Field is greater than 2 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevBay1" TargetControlID="revBay1" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvBay1" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtBay1" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvBay1" TargetControlID="cvBay1" HighlightCssClass="xError" />
                    /
                     <asp:TextBox id="txtLevel1" ReadOnly="false" Text='<%# Bind("Level2") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="2" CssClass="xTextBox" runat="server"/>
                     <asp:RequiredFieldValidator ID="rfvLevel1" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtLevel1" Display="None"
                     ErrorMessage=" Please Enter Ending Level" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvLevel1" 
                    TargetControlID="rfvLevel1" HighlightCssClass="xError" /> 
                    <asp:RegularExpressionValidator ID="revLevel1" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2}$" ControlToValidate="txtLevel1" Display="None" ErrorMessage=" Field is greater than 2 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLevel1" TargetControlID="revLevel1" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLevel1" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLevel1" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLevel1" TargetControlID="cvLevel1" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblAisle1" Text='<%# Eval("Aisle") %>' runat="server" ></asp:Label>
                     /
                    <asp:Label ID="lblBay1" Text='<%# Eval("Bay") %>' runat="server" ></asp:Label>
                     /
                    <asp:Label ID="lblLevel1" Text='<%# Eval("Level") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField SortExpression="Capacity">
<HeaderTemplate>
    Capacity  <span class="compulsary">*</span>
</HeaderTemplate>
<EditItemTemplate>
                    <asp:TextBox id="txtCapacity" ReadOnly="false" Text='<%# Bind("Capacity") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/> 
                    Units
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
<ItemTemplate>
                    <asp:Label ID="lblCapacity" Text='<%# Eval("Capacity") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Unit Of Measure" SortExpression="Units"><EditItemTemplate>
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
<ItemTemplate>
                    <%#Eval("UnitOfMeasureByUnits.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField SortExpression="Height">
<HeaderTemplate>
    Height  <span class="compulsary">*</span>
</HeaderTemplate>
<EditItemTemplate>
                    <asp:TextBox id="txtHeight" ReadOnly="false" Text='<%# Bind("Height") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/> 
                    M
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
<ItemTemplate>
                    <asp:Label ID="lblHeight" Text='<%# Eval("Height") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  SortExpression="Length">
<HeaderTemplate>
    Length  <span class="compulsary">*</span>
</HeaderTemplate>
<EditItemTemplate>
                    <asp:TextBox id="txtLength" ReadOnly="false" Text='<%# Bind("Length") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/> 
                    M
                    <asp:RequiredFieldValidator ID="rfvLength" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtLength" Display="None"
                     ErrorMessage=" Please Enter the Length" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvLength" 
                    TargetControlID="rfvLength" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revLength" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,9}$" ControlToValidate="txtLength" Display="None" ErrorMessage=" Field is greater than 9 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLength" TargetControlID="revLength" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLength" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLength" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLength" TargetControlID="cvLength" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblLength" Text='<%# Eval("Length") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  SortExpression="Width">
<HeaderTemplate>
    Width  <span class="compulsary">*</span>
</HeaderTemplate>
<EditItemTemplate>
                    <asp:TextBox id="txtWidth" ReadOnly="false" Text='<%# Bind("Width") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/> 
                    M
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
<ItemTemplate>
                    <asp:Label ID="lblWidth" Text='<%# Eval("Width") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField SortExpression="LabelWidth">
<HeaderTemplate>
    Label Width  <span class="compulsary">*</span>
</HeaderTemplate>
<EditItemTemplate>
                    <asp:TextBox id="txtLabelWidth" ReadOnly="false" Text='<%# Bind("LabelWidth") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/> 
                    M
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
<ItemTemplate>
                    <asp:Label ID="lblLabelWidth" Text='<%# Eval("LabelWidth") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField SortExpression="LabelHeight">
<HeaderTemplate>
    Label Height  <span class="compulsary">*</span>
</HeaderTemplate>
<EditItemTemplate>
                    <asp:TextBox id="txtLabelHeight" ReadOnly="false" Text='<%# Bind("LabelHeight") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/>
                     <asp:RequiredFieldValidator ID="rfvLabelHeight" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtLabelHeight" Display="None"
                     ErrorMessage=" Please Enter the Label Height" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvLabelHeight" 
                    TargetControlID="rfvLabelHeight" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revLabelHeight" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,9}$" ControlToValidate="txtLabelHeight" Display="None" ErrorMessage=" Field is greater than 9 characters" runat="server" /> 
                    M
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLabelHeight" TargetControlID="revLabelHeight" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLabelHeight" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLabelHeight" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLabelHeight" TargetControlID="cvLabelHeight" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblLabelHeight" Text='<%# Eval("LabelHeight") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Label Length" SortExpression="LabelLength"><EditItemTemplate>
                    <asp:TextBox id="txtLabelLength" ReadOnly="false" Text='<%# Bind("LabelLength") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="9" CssClass="xTextBox" runat="server"/> 
                    M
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
<ItemTemplate>
                    <asp:Label ID="lblLabelLength" Text='<%# Eval("LabelLength") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField  SortExpression="BayType">
<HeaderTemplate>
    Bay Type  <span class="compulsary">*</span>
</HeaderTemplate><EditItemTemplate>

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
<ItemTemplate>
                    <asp:Label ID="lblBayType" Text='<%# Eval("BayType") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Status" SortExpression="Status"><EditItemTemplate>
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
<ItemTemplate>
                    <%#Eval("AccountStatusByStatus.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Storage Type" SortExpression="StorageTypeID">
 <HeaderTemplate>
                  Storage Type  <span class="compulsary">*</span>
               </HeaderTemplate>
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
<ItemTemplate>
                    <%#Eval("StorageTypeByStorageTypeID.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>
<asp:CommandField ShowInsertButton="True" InsertText="Update"></asp:CommandField>
</Fields>
</asp:DetailsView> 
</ContentTemplate>
</asp:UpdatePanel>
 <ajaxToolkit:updatepanelanimationextender ID="updPnlExtender" runat="server"
            TargetControlID="updPanel">
            <Animations>
                  <OnUpdating>
                         <Sequence>
                            <ScriptAction Script="parent.GetActionBlockerModelPopupON();" />
                        </Sequence>
                  </OnUpdating>
                  <OnUpdated>
                         <Sequence>
                            <ScriptAction Script="parent.GetActionBlockerModelPopupOFF();" />
                        </Sequence>
                   </OnUpdated>
            </Animations>
        </ajaxToolkit:updatepanelanimationextender>
 <asp:ObjectDataSource ID="objLocation" runat="server" 
        InsertMethod="InsertLocationWithRange" 
        OnInserted="objLocation_Inserted"
        TypeName="QI.BLL.WMS.Location" >
        <InsertParameters>
            <asp:Parameter Name="warehouseID" Type="Int64" />
            <asp:Parameter Name="zone" Type="String" />
            <asp:Parameter Name="aisle1" Type="String" />
            <asp:Parameter Name="bay1" Type="String" />
            <asp:Parameter Name="level1" Type="String" />
            <asp:Parameter Name="aisle2" Type="String" />
            <asp:Parameter Name="bay2" Type="String" />
            <asp:Parameter Name="level2" Type="String" />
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
        </InsertParameters>
    </asp:ObjectDataSource> <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" 
    SelectMethod="GetWarehouseSuppliments"
    TypeName="QI.BLL.WMS.WarehouseSuppliment"></asp:ObjectDataSource> <asp:ObjectDataSource ID="objStorageTypeList" runat="server" 
    SelectMethod="GetStorageTypes"
    TypeName="QI.BLL.WMS.StorageType"></asp:ObjectDataSource> <asp:ObjectDataSource ID="objUnitOfMeasureList" runat="server" 
    SelectMethod="GetUnitOfMeasures"
    TypeName="QI.BLL.WMS.UnitOfMeasure"></asp:ObjectDataSource> <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource> <asp:ObjectDataSource ID="objAccountStatusList" runat="server" 
    SelectMethod="GetAccountStatuses"
    TypeName="QI.BLL.WMS.AccountStatus"></asp:ObjectDataSource>

</asp:Content>