<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_ValidCountry_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">ValidCountry</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New ValidCountry" OnClick="btnAdd_Click" />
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
      <asp:GridView ID="gvwValidCountry" runat="server" DataKeyNames="CountryCode" 
          AutoGenerateColumns="False" DataSourceID="objValidCountry" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwValidCountry_RowCreated" 
          OnRowCommand="gvwValidCountry_RowCommand"
          OnDataBound="gvwValidCountry_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"     CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"    OnClientClick="return window.confirm('Are you sure you want to delete the specified ValidCountry?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField  HeaderText="Country Name" SortExpression="CountryName" >
                <ItemTemplate>
                    <asp:Label ID="lblCountryName" Text='<%# Eval("CountryName") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtCountryName" ReadOnly="false" Text='<%# Bind("CountryName") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvCountryName" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtCountryName" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvCountryName" TargetControlID="rfvCountryName" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revCountryName" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtCountryName" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCountryName" TargetControlID="revCountryName" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCountryName" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCountryName" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCountryName" TargetControlID="cvCountryName" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Long Name" SortExpression="LongName" >
                <ItemTemplate>
                    <asp:Label ID="lblLongName" Text='<%# Eval("LongName") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtLongName" ReadOnly="false" Text='<%# Bind("LongName") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvLongName" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtLongName" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvLongName" TargetControlID="rfvLongName" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revLongName" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtLongName" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLongName" TargetControlID="revLongName" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLongName" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtLongName" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLongName" TargetControlID="cvLongName" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Short Name" SortExpression="ShortName" >
                <ItemTemplate>
                    <asp:Label ID="lblShortName" Text='<%# Eval("ShortName") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtShortName" ReadOnly="false" Text='<%# Bind("ShortName") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="8" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvShortName" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtShortName" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvShortName" TargetControlID="rfvShortName" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revShortName" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,8}$" ControlToValidate="txtShortName" Display="None" ErrorMessage=" Field is greater than 8 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShortName" TargetControlID="revShortName" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvShortName" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtShortName" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShortName" TargetControlID="cvShortName" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Country Group" SortExpression="CountryGroup" >
                <ItemTemplate>
                    <asp:Label ID="lblCountryGroup" Text='<%# Eval("CountryGroup") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtCountryGroup" ReadOnly="false" Text='<%# Bind("CountryGroup") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvCountryGroup" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtCountryGroup" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvCountryGroup" TargetControlID="rfvCountryGroup" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revCountryGroup" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtCountryGroup" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCountryGroup" TargetControlID="revCountryGroup" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCountryGroup" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCountryGroup" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCountryGroup" TargetControlID="cvCountryGroup" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Zip Code Flag" SortExpression="ZipCodeFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblZipCodeFlag" Text='<%# Eval("ZipCodeFlag") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtZipCodeFlag" ReadOnly="false" Text='<%# Bind("ZipCodeFlag") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="1" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvZipCodeFlag" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtZipCodeFlag" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvZipCodeFlag" TargetControlID="rfvZipCodeFlag" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revZipCodeFlag" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,1}$" ControlToValidate="txtZipCodeFlag" Display="None" ErrorMessage=" Field is greater than 1 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevZipCodeFlag" TargetControlID="revZipCodeFlag" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvZipCodeFlag" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtZipCodeFlag" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvZipCodeFlag" TargetControlID="cvZipCodeFlag" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Status Flag" SortExpression="StatusFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblStatusFlag" Text='<%# Eval("StatusFlag") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtStatusFlag" ReadOnly="false" Text='<%# Bind("StatusFlag") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="1" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvStatusFlag" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtStatusFlag" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvStatusFlag" TargetControlID="rfvStatusFlag" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revStatusFlag" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,1}$" ControlToValidate="txtStatusFlag" Display="None" ErrorMessage=" Field is greater than 1 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevStatusFlag" TargetControlID="revStatusFlag" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvStatusFlag" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtStatusFlag" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvStatusFlag" TargetControlID="cvStatusFlag" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Nationality" SortExpression="Nationality" >
                <ItemTemplate>
                    <asp:Label ID="lblNationality" Text='<%# Eval("Nationality") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtNationality" ReadOnly="false" Text='<%# Bind("Nationality") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvNationality" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtNationality" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvNationality" TargetControlID="rfvNationality" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revNationality" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtNationality" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevNationality" TargetControlID="revNationality" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvNationality" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtNationality" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvNationality" TargetControlID="cvNationality" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Ship Flag" SortExpression="ShipFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblShipFlag" Text='<%# Eval("ShipFlag") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtShipFlag" ReadOnly="false" Text='<%# Bind("ShipFlag") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvShipFlag" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtShipFlag" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvShipFlag" TargetControlID="rfvShipFlag" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revShipFlag" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtShipFlag" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipFlag" TargetControlID="revShipFlag" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvShipFlag" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtShipFlag" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipFlag" TargetControlID="cvShipFlag" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="I S O Code" SortExpression="ISOCode" >
                <ItemTemplate>
                    <asp:Label ID="lblISOCode" Text='<%# Eval("ISOCode") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtISOCode" ReadOnly="false" Text='<%# Bind("ISOCode") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvISOCode" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtISOCode" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvISOCode" TargetControlID="rfvISOCode" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revISOCode" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtISOCode" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevISOCode" TargetControlID="revISOCode" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvISOCode" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtISOCode" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvISOCode" TargetControlID="cvISOCode" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Phone Country Code" SortExpression="PhoneCountryCode" >
                <ItemTemplate>
                    <asp:Label ID="lblPhoneCountryCode" Text='<%# Eval("PhoneCountryCode") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtPhoneCountryCode" ReadOnly="false" Text='<%# Bind("PhoneCountryCode") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvPhoneCountryCode" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtPhoneCountryCode" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvPhoneCountryCode" TargetControlID="rfvPhoneCountryCode" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revPhoneCountryCode" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtPhoneCountryCode" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevPhoneCountryCode" TargetControlID="revPhoneCountryCode" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvPhoneCountryCode" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtPhoneCountryCode" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvPhoneCountryCode" TargetControlID="cvPhoneCountryCode" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="O P Flag" SortExpression="OPFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblOPFlag" Text='<%# Eval("OPFlag") %>' runat="server" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox id="chkOPFlag" Checked='<%# Bind("OPFlag") %>' runat="server"/>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="U T C Flag" SortExpression="UTCFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblUTCFlag" Text='<%# Eval("UTCFlag") %>' runat="server" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox id="chkUTCFlag" Checked='<%# Bind("UTCFlag") %>' runat="server"/>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Zone Flag" SortExpression="ZoneFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblZoneFlag" Text='<%# Eval("ZoneFlag") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtZoneFlag" ReadOnly="false" Text='<%# Bind("ZoneFlag") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revZoneFlag" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtZoneFlag" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevZoneFlag" TargetControlID="revZoneFlag" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvZoneFlag" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtZoneFlag" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvZoneFlag" TargetControlID="cvZoneFlag" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Com Cheque Flag" SortExpression="ComChequeFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblComChequeFlag" Text='<%# Eval("ComChequeFlag") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtComChequeFlag" ReadOnly="false" Text='<%# Bind("ComChequeFlag") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvComChequeFlag" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtComChequeFlag" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvComChequeFlag" TargetControlID="rfvComChequeFlag" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revComChequeFlag" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtComChequeFlag" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevComChequeFlag" TargetControlID="revComChequeFlag" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvComChequeFlag" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtComChequeFlag" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvComChequeFlag" TargetControlID="cvComChequeFlag" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Currency" SortExpression="Currency" >
                <ItemTemplate>
                    <asp:Label ID="lblCurrency" Text='<%# Eval("Currency") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtCurrency" ReadOnly="false" Text='<%# Bind("Currency") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvCurrency" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtCurrency" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvCurrency" TargetControlID="rfvCurrency" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revCurrency" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtCurrency" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCurrency" TargetControlID="revCurrency" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCurrency" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCurrency" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCurrency" TargetControlID="cvCurrency" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Is C C Allowed" SortExpression="IsCCAllowed" >
                <ItemTemplate>
                    <asp:Label ID="lblIsCCAllowed" Text='<%# Eval("IsCCAllowed") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtIsCCAllowed" ReadOnly="false" Text='<%# Bind("IsCCAllowed") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revIsCCAllowed" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtIsCCAllowed" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIsCCAllowed" TargetControlID="revIsCCAllowed" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIsCCAllowed" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIsCCAllowed" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIsCCAllowed" TargetControlID="cvIsCCAllowed" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No Valid Country to show.</strong></EmptyDataTemplate>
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
    <asp:ObjectDataSource ID="objValidCountry" runat="server" 
        InsertMethod="InsertValidCountry" 
        UpdateMethod="UpdateValidCountry" 
        DeleteMethod="DeleteValidCountry" 
        SelectMethod="GetValidCountries" 
        SelectCountMethod="GetValidCountriesCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.Inventory.ValidCountry" >
        <DeleteParameters>
            <asp:Parameter Name="countryCode" Type="String" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="countryCode" Type="String" />
            <asp:Parameter Name="countryName" Type="String" />
            <asp:Parameter Name="longName" Type="String" />
            <asp:Parameter Name="shortName" Type="String" />
            <asp:Parameter Name="countryGroup" Type="Byte" />
            <asp:Parameter Name="zipCodeFlag" Type="String" />
            <asp:Parameter Name="statusFlag" Type="String" />
            <asp:Parameter Name="nationality" Type="String" />
            <asp:Parameter Name="shipFlag" Type="Byte" />
            <asp:Parameter Name="iSOCode" Type="String" />
            <asp:Parameter Name="phoneCountryCode" Type="String" />
            <asp:Parameter Name="oPFlag" Type="Boolean" />
            <asp:Parameter Name="uTCFlag" Type="Boolean" />
            <asp:Parameter Name="zoneFlag" Type="Byte" />
            <asp:Parameter Name="comChequeFlag" Type="Byte" />
            <asp:Parameter Name="currency" Type="String" />
            <asp:Parameter Name="isCCAllowed" Type="Byte" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>