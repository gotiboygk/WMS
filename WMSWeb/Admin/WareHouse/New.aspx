<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_WareHouse_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section">Add a new WareHouse</div>
<p>Fields with <span class="compulsary">*</span> are required.</p>
<asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:DetailsView id="dtvWareHouse" runat="server" OnItemCommand="dtvWareHouse_ItemCommand" DefaultMode="Insert" CssClass="DetailsView" DataSourceID="objWareHouse" AutoGenerateRows="False" DataKeyNames="WareHouseID" OnItemInserting="dtvWareHouse_ItemInserting">
          <Fields>
            <asp:TemplateField   SortExpression="WareHouseID" >
            <HeaderTemplate>
              Warehouse ID  <span class="compulsary">*</span>
            </HeaderTemplate>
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
             <HeaderTemplate>
              Description  <span class="compulsary">*</span>
            </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblDescription" Text='<%# Eval("Description") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDescription" ReadOnly="false" Text='<%# Bind("Description") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="50" CssClass="xTextBox" runat="server"/>
                     <asp:RequiredFieldValidator ID="rfvWareHouseID1" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtDescription" Display="None" ErrorMessage=" Required field is empty" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1" TargetControlID="rfvWareHouseID1" HighlightCssClass="xError" />
                    
                    <asp:RegularExpressionValidator ID="revDescription" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,50}$" ControlToValidate="txtDescription" Display="None" ErrorMessage=" Field is greater than 50 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDescription" TargetControlID="revDescription" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDescription" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDescription" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDescription" TargetControlID="cvDescription" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>           
            <asp:TemplateField  SortExpression="CountryId" >
               <HeaderTemplate>
              Country  <span class="compulsary">*</span>
            </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblCountryId" Text='<%# Eval("CountryId") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID = "ddlCountry" 
                      DataSourceID="objCountry"
                      DataTextField="CountryName"
                      DataValueField="CountryCode"
                      EnableViewState="true"
                      runat="server"
                      SelectedValue='<%# Bind("CountryId") %>'
                      CssClass="xTextBox"
                     AppendDataBoundItems="true" >
                      <asp:ListItem Value="">Select Country</asp:ListItem>
    </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server" TargetControlID="ddlCountry" /> <asp:ObjectDataSource ID="objCountry" runat="server" 
    SelectMethod="GetValidCountries"
    TypeName="QI.BLL.Inventory.ValidCountry"></asp:ObjectDataSource>
     <asp:RequiredFieldValidator ID="rfvCountry" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="ddlCountry" Display="None"  ErrorMessage=" Please Select Country" runat="server" />
      <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvCountry"  TargetControlID="rfvCountry" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Ware House to show.</strong></EmptyDataTemplate>
      </asp:DetailsView> 
</ContentTemplate>
</asp:UpdatePanel> <asp:ObjectDataSource ID="objWareHouse" runat="server" 
        InsertMethod="InsertWareHouse" 
        OnInserted="objWareHouse_Inserted"
        TypeName="QI.BLL.WMS.WareHouse" >
        <InsertParameters>
            <asp:Parameter Name="wareHouseID" Type="Int32" />
            <asp:Parameter Name="description" Type="String" />
            <asp:Parameter Name="isActive" Type="Int32" DefaultValue="1" />
            <asp:Parameter Name="countryId" Type="String" />
            <asp:Parameter Name="isRepPickup" Type="Int32" DefaultValue="0" />
            <asp:Parameter Name="isAllowShip" Type="Int32" DefaultValue="0"/>
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
        </InsertParameters>
    </asp:ObjectDataSource> <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource>

</asp:Content>