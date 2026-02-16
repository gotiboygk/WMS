<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_WarehouseType_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new WarehouseType</div>
     <p>Fields with <span class="compulsary">*</span> are required.</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvWarehouseType" runat="server" DataKeyNames="WarehouseTypeID" 
          AutoGenerateRows="False" DataSourceID="objWarehouseType" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvWarehouseType_ItemCommand">
          <Fields>
            <asp:TemplateField  HeaderText="Warehouse Type" SortExpression="WarehouseType" >
                <HeaderTemplate>
                   Warehouse TypeID <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblWarehouseTypeID" Text='<%# Eval("WarehouseTypeID") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtWarehouseTypeID" ReadOnly="false" Text='<%# Bind("WarehouseTypeID") %>' Columns="25" Rows="2" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvName1" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtWarehouseTypeID" Display="None" ErrorMessage=" Please enter warehouse typeid" runat="server" />
                     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvName1" TargetControlID="rfvName1" HighlightCssClass="xError" />
                   
                     <asp:RegularExpressionValidator ID="revWareHouseID" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtWarehouseTypeID" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevWareHouseID" TargetControlID="revWareHouseID" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvWareHouseID" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtWarehouseTypeID" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWareHouseID" TargetControlID="cvWareHouseID" HighlightCssClass="xError" />
                    
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Warehouse Type" SortExpression="WarehouseType" >
                <HeaderTemplate>
                   Warehouse Type <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblWarehouseTypeProperty" Text='<%# Eval("WarehouseTypeProperty") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtWarehouseTypeProperty" ReadOnly="false" Text='<%# Bind("WarehouseTypeProperty") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvName" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtWarehouseTypeProperty" Display="None" ErrorMessage=" Please enter warehouse type" runat="server" />
                     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvName" TargetControlID="rfvName" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revWarehouseTypeProperty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtWarehouseTypeProperty" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevWarehouseTypeProperty" TargetControlID="revWarehouseTypeProperty" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvWarehouseTypeProperty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtWarehouseTypeProperty" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWarehouseTypeProperty" TargetControlID="cvWarehouseTypeProperty" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Description" SortExpression="Description" >
                <ItemTemplate>
                    <asp:Label ID="lblDescription" Text='<%# Eval("Description") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtDescription" ReadOnly="false" Text='<%# Bind("Description") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revDescription" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2147483647}$" ControlToValidate="txtDescription" Display="None" ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDescription" TargetControlID="revDescription" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDescription" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDescription" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDescription" TargetControlID="cvDescription" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Warehouse Type to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objWarehouseType" runat="server" 
        InsertMethod="InsertWarehouseType" 
        OnInserted="objWarehouseType_Inserted"
        TypeName="QI.BLL.WMS.WarehouseType" >
        <InsertParameters>
            <asp:Parameter Name="warehouseTypeID" Type="Int32" />
            <asp:Parameter Name="warehouseTypeProperty" Type="String" />
            <asp:Parameter Name="description" Type="String" />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
        <asp:ObjectDataSource ID="objWarehouseTypeList" runat="server" 
    SelectMethod="GetWarehouseTypes"
    TypeName="QI.BLL.WMS.WarehouseType"></asp:ObjectDataSource>

</asp:Content>