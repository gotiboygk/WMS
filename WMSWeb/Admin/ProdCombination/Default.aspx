<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_ProdCombination_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">ProdCombination</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New ProdCombination" OnClick="btnAdd_Click" />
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
      <asp:GridView ID="gvwProdCombination" runat="server" DataKeyNames="ProdCode, SubProdCode, ProdType" 
          AutoGenerateColumns="False" DataSourceID="objProdCombination" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwProdCombination_RowCreated" 
          OnRowCommand="gvwProdCombination_RowCommand"
          OnDataBound="gvwProdCombination_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"     CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"    OnClientClick="return window.confirm('Are you sure you want to delete the specified ProdCombination?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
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
          </Columns>
          <EmptyDataTemplate><strong>No Prod Combination to show.</strong></EmptyDataTemplate>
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
    <asp:ObjectDataSource ID="objProdCombination" runat="server" 
        InsertMethod="InsertProdCombination" 
        UpdateMethod="UpdateProdCombination" 
        DeleteMethod="DeleteProdCombination" 
        SelectMethod="GetProdCombinations" 
        SelectCountMethod="GetProdCombinationsCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.Inventory.ProdCombination" >
        <DeleteParameters>
            <asp:Parameter Name="prodCode" Type="String" />
            <asp:Parameter Name="subProdCode" Type="String" />
            <asp:Parameter Name="prodType" Type="Byte" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="prodCode" Type="String" />
            <asp:Parameter Name="subProdCode" Type="String" />
            <asp:Parameter Name="quantity" Type="Decimal" />
            <asp:Parameter Name="prodType" Type="Byte" />
            <asp:Parameter Name="dateCreated" Type="DateTime" />
            <asp:Parameter Name="userID" Type="String" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>