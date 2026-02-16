<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_ValidWareHouse_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">ValidWareHouse</div>
    <asp:Button id="btnAdd" Text="Add New" CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Add New ValidWareHouse" OnClick="btnAdd_Click" />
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
      <asp:GridView ID="gvwValidWareHouse" runat="server" DataKeyNames="WareHouseID" 
          AutoGenerateColumns="False" DataSourceID="objValidWareHouse" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwValidWareHouse_RowCreated" 
          OnRowCommand="gvwValidWareHouse_RowCommand"
          OnDataBound="gvwValidWareHouse_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnUpdate"     CommandName="Edit" Text="Update" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnDelete"    OnClientClick="return window.confirm('Are you sure you want to delete the specified ValidWareHouse?');" CommandName="Delete" Text="Delete" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnSave" Visible="false" CommandName="Update" Text="Save" CssClass="xTextBox" runat="server" />
                    <asp:Button ID="btnCancel" Visible="false" CausesValidation="false"  CommandName="Cancel" Text="Cancel" CssClass="xTextBox" runat="server" />
                </ItemTemplate>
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
          </Columns>
          <EmptyDataTemplate><strong>No Valid Ware House to show.</strong></EmptyDataTemplate>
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
    <asp:ObjectDataSource ID="objValidWareHouse" runat="server" 
        InsertMethod="InsertValidWareHouse" 
        UpdateMethod="UpdateValidWareHouse" 
        DeleteMethod="DeleteValidWareHouse" 
        SelectMethod="GetValidWareHouses" 
        SelectCountMethod="GetValidWareHousesCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.Inventory.ValidWareHouse" >
        <DeleteParameters>
            <asp:Parameter Name="wareHouseID" Type="Int32" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="wareHouseID" Type="Int32" />
            <asp:Parameter Name="description" Type="String" />
            <asp:Parameter Name="isActive" Type="Int32" />
            <asp:Parameter Name="countryId" Type="String" />
            <asp:Parameter Name="isRepPickup" Type="Int32" />
            <asp:Parameter Name="isAllowShip" Type="Int32" />
        </UpdateParameters>
    </asp:ObjectDataSource>
</asp:Content>