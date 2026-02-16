<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_ValidWareHouse_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new ValidWareHouse</div>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvValidWareHouse" runat="server" DataKeyNames="WareHouseID" 
          AutoGenerateRows="False" DataSourceID="objValidWareHouse" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvValidWareHouse_ItemCommand">
          <Fields>
            <asp:TemplateField  HeaderText="Ware House I D" SortExpression="WareHouseID" >
                <ItemTemplate>
                    <asp:Label ID="lblWareHouseID" Text='<%# Eval("WareHouseID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtWareHouseID" ReadOnly="false" Text='<%# Bind("WareHouseID") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvWareHouseID" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtWareHouseID" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWareHouseID" TargetControlID="rfvWareHouseID" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revWareHouseID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtWareHouseID" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevWareHouseID" TargetControlID="revWareHouseID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvWareHouseID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtWareHouseID" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWareHouseID" TargetControlID="cvWareHouseID" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Description" SortExpression="Description" >
                <ItemTemplate>
                    <asp:Label ID="lblDescription" Text='<%# Eval("Description") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDescription" ReadOnly="false" Text='<%# Bind("Description") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDescription" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtDescription" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDescription" TargetControlID="revDescription" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDescription" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDescription" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDescription" TargetControlID="cvDescription" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Is Active" SortExpression="IsActive" >
                <ItemTemplate>
                    <asp:Label ID="lblIsActive" Text='<%# Eval("IsActive") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtIsActive" ReadOnly="false" Text='<%# Bind("IsActive") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revIsActive" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtIsActive" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIsActive" TargetControlID="revIsActive" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIsActive" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIsActive" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIsActive" TargetControlID="cvIsActive" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Country Id" SortExpression="CountryId" >
                <ItemTemplate>
                    <asp:Label ID="lblCountryId" Text='<%# Eval("CountryId") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtCountryId" ReadOnly="false" Text='<%# Bind("CountryId") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="5" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revCountryId" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,5}$" ControlToValidate="txtCountryId" Display="None" ErrorMessage=" Field is greater than 5 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevCountryId" TargetControlID="revCountryId" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvCountryId" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtCountryId" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvCountryId" TargetControlID="cvCountryId" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Is Rep Pickup" SortExpression="IsRepPickup" >
                <ItemTemplate>
                    <asp:Label ID="lblIsRepPickup" Text='<%# Eval("IsRepPickup") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtIsRepPickup" ReadOnly="false" Text='<%# Bind("IsRepPickup") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revIsRepPickup" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtIsRepPickup" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIsRepPickup" TargetControlID="revIsRepPickup" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIsRepPickup" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIsRepPickup" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIsRepPickup" TargetControlID="cvIsRepPickup" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Is Allow Ship" SortExpression="IsAllowShip" >
                <ItemTemplate>
                    <asp:Label ID="lblIsAllowShip" Text='<%# Eval("IsAllowShip") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtIsAllowShip" ReadOnly="false" Text='<%# Bind("IsAllowShip") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revIsAllowShip" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtIsAllowShip" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevIsAllowShip" TargetControlID="revIsAllowShip" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvIsAllowShip" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtIsAllowShip" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvIsAllowShip" TargetControlID="cvIsAllowShip" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Valid Ware House to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objValidWareHouse" runat="server" 
        InsertMethod="InsertValidWareHouse" 
        OnInserted="objValidWareHouse_Inserted"
        TypeName="QI.BLL.Inventory.ValidWareHouse" >
        <InsertParameters>
            <asp:Parameter Name="wareHouseID" Type="Int32" />
            <asp:Parameter Name="description" Type="String" />
            <asp:Parameter Name="isActive" Type="Int32" />
            <asp:Parameter Name="countryId" Type="String" />
            <asp:Parameter Name="isRepPickup" Type="Int32" />
            <asp:Parameter Name="isAllowShip" Type="Int32" />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
</asp:Content>