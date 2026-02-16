<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_Product_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section">Add a new Product</div>
<p>Fields with <span class="compulsary">*</span> are required.</p>

<asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:DetailsView id="dtvProduct" runat="server" OnItemCommand="dtvProduct_ItemCommand" DefaultMode="Insert" CssClass="DetailsView" DataSourceID="objProduct" AutoGenerateRows="False" DataKeyNames="ProdCode, WarehouseID" OnItemInserting="dtvProduct_ItemInserting">
          <Fields>
            <asp:TemplateField  HeaderText="Prod Code" SortExpression="ProdCode" >
                <HeaderTemplate>
                  Product Code  <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblProdCode" Text='<%# Eval("ProdCode") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtProdCode" ReadOnly="false" Text='<%# Bind("ProdCode") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="13" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvProdCode" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtProdCode" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProdCode" TargetControlID="rfvProdCode" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revProdCode" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,13}$" ControlToValidate="txtProdCode" Display="None" ErrorMessage=" Field is greater than 13 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevProdCode" TargetControlID="revProdCode" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvProdCode" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtProdCode" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvProdCode" TargetControlID="cvProdCode" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>          
            <asp:TemplateField  HeaderText="Prod Name" SortExpression="ProdName" >
            <HeaderTemplate>
                  Product Name  <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblProdName" Text='<%# Eval("ProdName") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtProdName" ReadOnly="false" Text='<%# Bind("ProdName") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="100" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvProdName" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtProdName" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProdName" TargetControlID="rfvProdName" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revProdName" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,100}$" ControlToValidate="txtProdName" Display="None" ErrorMessage=" Field is greater than 100 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevProdName" TargetControlID="revProdName" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvProdName" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtProdName" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvProdName" TargetControlID="cvProdName" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Mint Name" SortExpression="MintName" >
                <ItemTemplate>
                    <asp:Label ID="lblMintName" Text='<%# Eval("MintName") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtMintName" ReadOnly="false" Text='<%# Bind("MintName") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revMintName" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtMintName" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevMintName" TargetControlID="revMintName" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvMintName" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtMintName" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvMintName" TargetControlID="cvMintName" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>          
            <asp:TemplateField  HeaderText="Discontinued" SortExpression="Discontinued" >
                <ItemTemplate>
                    <asp:Label ID="lblDiscontinued" Text='<%# Eval("Discontinued") %>' runat="server" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox id="chkDiscontinued" Checked='<%# Bind("Discontinued") %>' runat="server"/>
                </EditItemTemplate>
            </asp:TemplateField>        
            <asp:TemplateField  HeaderText="Finish Desc" SortExpression="FinishDesc" >
                <ItemTemplate>
                    <asp:Label ID="lblFinishDesc" Text='<%# Eval("FinishDesc") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtFinishDesc" ReadOnly="false" Text='<%# Bind("FinishDesc") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="500" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revFinishDesc" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,500}$" ControlToValidate="txtFinishDesc" Display="None" ErrorMessage=" Field is greater than 500 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevFinishDesc" TargetControlID="revFinishDesc" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvFinishDesc" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtFinishDesc" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvFinishDesc" TargetControlID="cvFinishDesc" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Gold Content" SortExpression="GoldContent" >
                <HeaderTemplate>
                  Gold Content  <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblGoldContent" Text='<%# Eval("GoldContent") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtGoldContent" ReadOnly="false" Text='<%# Bind("GoldContent") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvGoldContent" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtGoldContent" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvGoldContent" TargetControlID="rfvGoldContent" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revGoldContent" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtGoldContent" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevGoldContent" TargetControlID="revGoldContent" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvGoldContent" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtGoldContent" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvGoldContent" TargetControlID="cvGoldContent" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Silver Content" SortExpression="SilverContent" >
            <HeaderTemplate>
                  Silver Content  <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblSilverContent" Text='<%# Eval("SilverContent") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtSilverContent" ReadOnly="false" Text='<%# Bind("SilverContent") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="100" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvSilverContent" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtSilverContent" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvSilverContent" TargetControlID="rfvSilverContent" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revSilverContent" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,100}$" ControlToValidate="txtSilverContent" Display="None" ErrorMessage=" Field is greater than 100 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSilverContent" TargetControlID="revSilverContent" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvSilverContent" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSilverContent" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSilverContent" TargetControlID="cvSilverContent" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Platinum Content" SortExpression="PlatinumContent" >
            <HeaderTemplate>
                  Platinum Content  <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblPlatinumContent" Text='<%# Eval("PlatinumContent") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtPlatinumContent" ReadOnly="false" Text='<%# Bind("PlatinumContent") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvPlatinumContent" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtPlatinumContent" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvPlatinumContent" TargetControlID="rfvPlatinumContent" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revPlatinumContent" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtPlatinumContent" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevPlatinumContent" TargetControlID="revPlatinumContent" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvPlatinumContent" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtPlatinumContent" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvPlatinumContent" TargetControlID="cvPlatinumContent" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Denomination" SortExpression="Denomination" >
                <ItemTemplate>
                    <asp:Label ID="lblDenomination" Text='<%# Eval("Denomination") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDenomination" ReadOnly="false" Text='<%# Bind("Denomination") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="18" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDenomination" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtDenomination" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDenomination" TargetControlID="revDenomination" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDenomination" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDenomination" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDenomination" TargetControlID="cvDenomination" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Denom Unit" SortExpression="DenomUnit" >
                <ItemTemplate>
                    <asp:Label ID="lblDenomUnit" Text='<%# Eval("DenomUnit") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDenomUnit" ReadOnly="false" Text='<%# Bind("DenomUnit") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="100" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDenomUnit" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,100}$" ControlToValidate="txtDenomUnit" Display="None" ErrorMessage=" Field is greater than 100 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDenomUnit" TargetControlID="revDenomUnit" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDenomUnit" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDenomUnit" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDenomUnit" TargetControlID="cvDenomUnit" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Mintage" SortExpression="Mintage" >
            <HeaderTemplate>
                  Mintage  <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblMintage" Text='<%# Eval("Mintage") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtMintage" ReadOnly="false" Text='<%# Bind("Mintage") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="19" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvMintage" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtMintage" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvMintage" TargetControlID="rfvMintage" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revMintage" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,19}$" ControlToValidate="txtMintage" Display="None" ErrorMessage=" Field is greater than 19 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevMintage" TargetControlID="revMintage" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvMintage" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtMintage" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvMintage" TargetControlID="cvMintage" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Designer" SortExpression="Designer" >
                <ItemTemplate>
                    <asp:Label ID="lblDesigner" Text='<%# Eval("Designer") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDesigner" ReadOnly="false" Text='<%# Bind("Designer") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="150" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDesigner" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,150}$" ControlToValidate="txtDesigner" Display="None" ErrorMessage=" Field is greater than 150 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDesigner" TargetControlID="revDesigner" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDesigner" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDesigner" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDesigner" TargetControlID="cvDesigner" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Issue Date" SortExpression="IssueDate" >
                <ItemTemplate>
                    <asp:Label ID="lblIssueDate" Text='<%# Eval("IssueDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtIssueDate" runat="server" Text='<%# Bind("IssueDate", "{0:d}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgIssueDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calIssueDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtIssueDate" PopupButtonID="imgIssueDate" /> 
                    <asp:RegularExpressionValidator ID="revIssueDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtIssueDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIssueDate" TargetControlID="revIssueDate" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIssueDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIssueDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIssueDate" TargetControlID="cvIssueDate" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Issue Auth" SortExpression="IssueAuth" >
                <ItemTemplate>
                    <asp:Label ID="lblIssueAuth" Text='<%# Eval("IssueAuth") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtIssueAuth" ReadOnly="false" Text='<%# Bind("IssueAuth") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="200" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revIssueAuth" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,200}$" ControlToValidate="txtIssueAuth" Display="None" ErrorMessage=" Field is greater than 200 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIssueAuth" TargetControlID="revIssueAuth" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIssueAuth" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIssueAuth" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIssueAuth" TargetControlID="cvIssueAuth" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Endorse Auth" SortExpression="EndorseAuth" >
                <ItemTemplate>
                    <asp:Label ID="lblEndorseAuth" Text='<%# Eval("EndorseAuth") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtEndorseAuth" ReadOnly="false" Text='<%# Bind("EndorseAuth") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="200" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revEndorseAuth" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,200}$" ControlToValidate="txtEndorseAuth" Display="None" ErrorMessage=" Field is greater than 200 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevEndorseAuth" TargetControlID="revEndorseAuth" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvEndorseAuth" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtEndorseAuth" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvEndorseAuth" TargetControlID="cvEndorseAuth" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>          
            <asp:TemplateField  HeaderText="Avail C V" SortExpression="AvailCV" >
                <ItemTemplate>
                    <asp:Label ID="lblAvailCV" Text='<%# Eval("AvailCV") %>' runat="server" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox id="chkAvailCV" Checked='<%# Bind("AvailCV") %>' runat="server"/>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Availfor Order" SortExpression="AvailforOrder" >
                <ItemTemplate>
                    <asp:Label ID="lblAvailforOrder" Text='<%# Eval("AvailforOrder") %>' runat="server" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox id="chkAvailforOrder" Checked='<%# Bind("AvailforOrder") %>' runat="server"/>
                </EditItemTemplate>
            </asp:TemplateField>           
            <asp:TemplateField  HeaderText="Special Flag" SortExpression="SpecialFlag" >
            <HeaderTemplate>
                  Speacial Flag  <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblSpecialFlag" Text='<%# Eval("SpecialFlag") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtSpecialFlag" ReadOnly="false" Text='<%# Bind("SpecialFlag") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvSpecialFlag" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtSpecialFlag" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvSpecialFlag" TargetControlID="rfvSpecialFlag" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revSpecialFlag" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtSpecialFlag" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSpecialFlag" TargetControlID="revSpecialFlag" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvSpecialFlag" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSpecialFlag" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSpecialFlag" TargetControlID="cvSpecialFlag" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Availfor Can" SortExpression="AvailforCan" >
                <ItemTemplate>
                    <asp:Label ID="lblAvailforCan" Text='<%# Eval("AvailforCan") %>' runat="server" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox id="chkAvailforCan" Checked='<%# Bind("AvailforCan") %>' runat="server"/>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="On Promo" SortExpression="OnPromo" >
                <ItemTemplate>
                    <asp:Label ID="lblOnPromo" Text='<%# Eval("OnPromo") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtOnPromo" ReadOnly="false" Text='<%# Bind("OnPromo") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revOnPromo" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtOnPromo" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOnPromo" TargetControlID="revOnPromo" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvOnPromo" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtOnPromo" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOnPromo" TargetControlID="cvOnPromo" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Unit Price" SortExpression="UnitPrice" >
                <ItemTemplate>
                    <asp:Label ID="lblUnitPrice" Text='<%# Eval("UnitPrice") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtUnitPrice" ReadOnly="false" Text='<%# Bind("UnitPrice") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="18" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revUnitPrice" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtUnitPrice" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevUnitPrice" TargetControlID="revUnitPrice" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvUnitPrice" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtUnitPrice" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvUnitPrice" TargetControlID="cvUnitPrice" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Minting Cost" SortExpression="MintingCost" >
                <ItemTemplate>
                    <asp:Label ID="lblMintingCost" Text='<%# Eval("MintingCost") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtMintingCost" ReadOnly="false" Text='<%# Bind("MintingCost") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="18" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revMintingCost" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtMintingCost" Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevMintingCost" TargetControlID="revMintingCost" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvMintingCost" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtMintingCost" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvMintingCost" TargetControlID="cvMintingCost" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Diameter" SortExpression="Diameter" >
                <ItemTemplate>
                    <asp:Label ID="lblDiameter" Text='<%# Eval("Diameter") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDiameter" ReadOnly="false" Text='<%# Bind("Diameter") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDiameter" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtDiameter" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDiameter" TargetControlID="revDiameter" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDiameter" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDiameter" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDiameter" TargetControlID="cvDiameter" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
           
            <asp:TemplateField  HeaderText="Alert Flag" SortExpression="AlertFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblAlertFlag" Text='<%# Eval("AlertFlag") %>' runat="server" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox id="chkAlertFlag" Checked='<%# Bind("AlertFlag") %>' runat="server"/>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Alert Level" SortExpression="AlertLevel" >
              <HeaderTemplate>
                  Alert Level  <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblAlertLevel" Text='<%# Eval("AlertLevel") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtAlertLevel" ReadOnly="false" Text='<%# Bind("AlertLevel") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvAlertLevel" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtAlertLevel" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvAlertLevel" TargetControlID="rfvAlertLevel" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revAlertLevel" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtAlertLevel" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAlertLevel" TargetControlID="revAlertLevel" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAlertLevel" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAlertLevel" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAlertLevel" TargetControlID="cvAlertLevel" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>         
            <asp:TemplateField  HeaderText="Prod Group" SortExpression="ProdGroup" >
                <ItemTemplate>
                    <asp:Label ID="lblProdGroup" Text='<%# Eval("ProdGroup") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtProdGroup" ReadOnly="false" Text='<%# Bind("ProdGroup") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revProdGroup" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtProdGroup" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevProdGroup" TargetControlID="revProdGroup" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvProdGroup" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtProdGroup" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvProdGroup" TargetControlID="cvProdGroup" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Stock Alertlevel" SortExpression="StockAlertlevel" >
              <HeaderTemplate>
                  Stock Alert Level  <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblStockAlertlevel" Text='<%# Eval("StockAlertlevel") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtStockAlertlevel" ReadOnly="false" Text='<%# Bind("StockAlertlevel") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvStockAlertlevel" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtStockAlertlevel" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvStockAlertlevel" TargetControlID="rfvStockAlertlevel" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revStockAlertlevel" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtStockAlertlevel" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevStockAlertlevel" TargetControlID="revStockAlertlevel" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvStockAlertlevel" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtStockAlertlevel" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvStockAlertlevel" TargetControlID="cvStockAlertlevel" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Stock Alert Flag" SortExpression="StockAlertFlag" >
                <ItemTemplate>
                    <asp:Label ID="lblStockAlertFlag" Text='<%# Eval("StockAlertFlag") %>' runat="server" />
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:CheckBox id="chkStockAlertFlag" Checked='<%# Bind("StockAlertFlag") %>' runat="server"/>
                </EditItemTemplate>
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="Field 1" SortExpression="ProdImageSide" >
                <ItemTemplate>
                    <asp:Label ID="lblProdImageSide" Text='<%# Eval("ProdImageSide") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtProdImageSide" ReadOnly="false" Text='<%# Bind("ProdImageSide") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="200" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revProdImageSide" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,200}$" ControlToValidate="txtProdImageSide" Display="None" ErrorMessage=" Field is greater than 200 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevProdImageSide" TargetControlID="revProdImageSide" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvProdImageSide" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtProdImageSide" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvProdImageSide" TargetControlID="cvProdImageSide" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Field 2" SortExpression="ProdImageTop" >
                <ItemTemplate>
                    <asp:Label ID="lblProdImageTop" Text='<%# Eval("ProdImageTop") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtProdImageTop" ReadOnly="false" Text='<%# Bind("ProdImageTop") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="200" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revProdImageTop" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,200}$" ControlToValidate="txtProdImageTop" Display="None" ErrorMessage=" Field is greater than 200 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevProdImageTop" TargetControlID="revProdImageTop" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvProdImageTop" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtProdImageTop" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvProdImageTop" TargetControlID="cvProdImageTop" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Field 3" SortExpression="ProdThumbNail" >
                <ItemTemplate>
                    <asp:Label ID="lblProdThumbNail" Text='<%# Eval("ProdThumbNail") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtProdThumbNail" ReadOnly="false" Text='<%# Bind("ProdThumbNail") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="200" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revProdThumbNail" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,200}$" ControlToValidate="txtProdThumbNail" Display="None" ErrorMessage=" Field is greater than 200 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevProdThumbNail" TargetControlID="revProdThumbNail" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvProdThumbNail" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtProdThumbNail" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvProdThumbNail" TargetControlID="cvProdThumbNail" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Field 4" SortExpression="Theme" >
                <ItemTemplate>
                    <asp:Label ID="lblTheme" Text='<%# Eval("Theme") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtTheme" ReadOnly="false" Text='<%# Bind("Theme") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="500" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revTheme" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,500}$" ControlToValidate="txtTheme" Display="None" ErrorMessage=" Field is greater than 500 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevTheme" TargetControlID="revTheme" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvTheme" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtTheme" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvTheme" TargetControlID="cvTheme" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Field 5" SortExpression="Edge" >
                <ItemTemplate>
                    <asp:Label ID="lblEdge" Text='<%# Eval("Edge") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtEdge" ReadOnly="false" Text='<%# Bind("Edge") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="500" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revEdge" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,500}$" ControlToValidate="txtEdge" Display="None" ErrorMessage=" Field is greater than 500 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevEdge" TargetControlID="revEdge" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvEdge" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtEdge" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvEdge" TargetControlID="cvEdge" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Product to show.</strong></EmptyDataTemplate>
      </asp:DetailsView> 
      <asp:Label runat="server" ID="lblMsg" ForeColor="Red" ></asp:Label>
</ContentTemplate>
</asp:UpdatePanel>
 <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>

 <asp:ObjectDataSource ID="objProduct" runat="server" 
        InsertMethod="InsertProduct" 
        OnInserted="objProduct_Inserted"
        TypeName="QI.BLL.Inventory.Product" >
        <InsertParameters>
            <asp:Parameter Name="prodCode" Type="String" />
            <asp:Parameter Name="prodName" Type="String" />
            <asp:Parameter Name="mintName" Type="String" />
            <asp:Parameter Name="category" Type="String" />
            <asp:Parameter Name="discontinued" Type="Boolean" />
            <asp:Parameter Name="availability" Type="Int32"  />
            <asp:Parameter Name="availCode" Type="String"  />
            <asp:Parameter Name="finishDesc" Type="String" />
            <asp:Parameter Name="goldContent" Type="String" />
            <asp:Parameter Name="silverContent" Type="String" />
            <asp:Parameter Name="platinumContent" Type="String" />
            <asp:Parameter Name="denomination" Type="Decimal" />
            <asp:Parameter Name="denomUnit" Type="String" />
            <asp:Parameter Name="mintage" Type="Int64" />
            <asp:Parameter Name="designer" Type="String" />
            <asp:Parameter Name="issueDate" Type="DateTime" />
            <asp:Parameter Name="issueAuth" Type="String" />
            <asp:Parameter Name="endorseAuth" Type="String" />
            <asp:Parameter Name="prodTop" Type="String" />
            <asp:Parameter Name="prodSide" Type="String" />
            <asp:Parameter Name="availCV" Type="Boolean" />
            <asp:Parameter Name="availforOrder" Type="Boolean" />
            <asp:Parameter Name="prodImageSide" Type="String" />
            <asp:Parameter Name="prodImageTop" Type="String" />
            <asp:Parameter Name="prodThumbNail" Type="String" />
            <asp:Parameter Name="theme" Type="String" />
            <asp:Parameter Name="edge" Type="String" />
            <asp:Parameter Name="specialFlag" Type="Byte" />
            <asp:Parameter Name="availforCan" Type="Boolean" />
            <asp:Parameter Name="onPromo" Type="Byte" />
            <asp:Parameter Name="unitPrice" Type="Decimal" />
            <asp:Parameter Name="mintingCost" Type="Decimal" />
            <asp:Parameter Name="diameter" Type="String" />
            <asp:Parameter Name="weight" Type="String" />
            <asp:Parameter Name="alertFlag" Type="Boolean" />
            <asp:Parameter Name="alertLevel" Type="Int32" />
            <asp:Parameter Name="currentQuantity" Type="Int64" />
            <asp:Parameter Name="prodGroup" Type="String" />
            <asp:Parameter Name="stockAlertlevel" Type="Int32" />
            <asp:Parameter Name="stockAlertFlag" Type="Boolean" />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
</asp:Content>