<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_ProdCombination_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new ProdCombination</div>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvProdCombination" runat="server" DataKeyNames="ProdCode, SubProdCode, ProdType" 
          AutoGenerateRows="False" DataSourceID="objProdCombination" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvProdCombination_ItemCommand">
          <Fields>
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
            <asp:TemplateField  HeaderText="Quantity" SortExpression="Quantity" >
                <ItemTemplate>
                    <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtQuantity" ReadOnly="false" Text='<%# Bind("Quantity") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvQuantity" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtQuantity" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvQuantity" TargetControlID="rfvQuantity" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revQuantity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtQuantity" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevQuantity" TargetControlID="revQuantity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvQuantity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtQuantity" Operator="DataTypeCheck" Type="Double" ErrorMessage=" Please enter a valid Double datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvQuantity" TargetControlID="cvQuantity" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Prod Type" SortExpression="ProdType" >
                <ItemTemplate>
                    <asp:Label ID="lblProdType" Text='<%# Eval("ProdType") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtProdType" ReadOnly="false" Text='<%# Bind("ProdType") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="3" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvProdType" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtProdType" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProdType" TargetControlID="rfvProdType" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revProdType" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,3}$" ControlToValidate="txtProdType" Display="None" ErrorMessage=" Field is greater than 3 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevProdType" TargetControlID="revProdType" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvProdType" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtProdType" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvProdType" TargetControlID="cvProdType" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Date Created" SortExpression="DateCreated" >
                <ItemTemplate>
                    <asp:Label ID="lblDateCreated" Text='<%# Eval("DateCreated", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtDateCreated" runat="server" Text='<%# Bind("DateCreated", "{0:d}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:RequiredFieldValidator ID="rfvDateCreated" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtDateCreated" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvDateCreated" TargetControlID="rfvDateCreated" HighlightCssClass="xError" />
                    <asp:Image ID="imgDateCreated" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calDateCreated" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtDateCreated" PopupButtonID="imgDateCreated" /> 
                    <asp:RegularExpressionValidator ID="revDateCreated" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtDateCreated" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDateCreated" TargetControlID="revDateCreated" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDateCreated" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDateCreated" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDateCreated" TargetControlID="cvDateCreated" HighlightCssClass="xError" />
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
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Prod Combination to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objProdCombination" runat="server" 
        InsertMethod="InsertProdCombination" 
        OnInserted="objProdCombination_Inserted"
        TypeName="QI.BLL.Inventory.ProdCombination" >
        <InsertParameters>
            <asp:Parameter Name="prodCode" Type="String" />
            <asp:Parameter Name="subProdCode" Type="String" />
            <asp:Parameter Name="quantity" Type="Decimal" />
            <asp:Parameter Name="prodType" Type="Byte" />
            <asp:Parameter Name="dateCreated" Type="DateTime" />
            <asp:Parameter Name="userID" Type="String" />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
</asp:Content>