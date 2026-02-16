<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="Edit.aspx.cs" Inherits="QI.UI.Admin.Admin_WarehouseSuppliment_Test" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
 <div class="Section">update warehouse supplement</div>
   <p>Fields with <span class="compulsary">*</span> are required.</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
<asp:DetailsView id="dtvWarehouseSuppliment" runat="server" OnItemCommand="dtvWarehouseSuppliment_ItemCommand" DefaultMode="Edit" CssClass="DetailsView" DataSourceID="objWarehouseSuppliment" AutoGenerateRows="False" DataKeyNames="WarehouseSupplID"><EmptyDataTemplate>
<strong>No  Warehouse Suppliment to show.</strong>
</EmptyDataTemplate>
<Fields>
<asp:TemplateField HeaderText="Warehouse" SortExpression="WarehouseID">
<EditItemTemplate>
 <%#Eval("ValidWareHouseByWarehouseID.DefaultLookUpText")%>
   <asp:Label ID="lblWarehouse" style="display:none;" Text='<%# Bind("WarehouseID") %>' runat="server"></asp:Label>
</EditItemTemplate>
<ItemTemplate>
                    <%#Eval("ValidWareHouseByWarehouseID.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>
 <asp:TemplateField  HeaderText="Warehouse Type" SortExpression="WarehouseTypeID">
                <ItemTemplate>
                    <%#Eval("WarehouseTypeByWarehouseTypeID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditWarehouseTypeWarehouseTypeIDList"
                      DataSourceID="objWarehouseTypeList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="WarehouseTypeID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("WarehouseTypeID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseWarehouseTypeWarehouseTypeIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditWarehouseTypeWarehouseTypeIDList" />
                </EditItemTemplate>
            </asp:TemplateField>
<asp:TemplateField HeaderText="Contact No1" SortExpression="ContactNo1">
<EditItemTemplate>
                    <asp:TextBox id="txtContactNo1" ReadOnly="false" Text='<%# Bind("ContactNo1") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revContactNo1" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtContactNo1" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevContactNo1" TargetControlID="revContactNo1" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvContactNo1" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtContactNo1" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvContactNo1" TargetControlID="cvContactNo1" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblContactNo1" Text='<%# Eval("ContactNo1") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Contact No2" SortExpression="ContactNo2"><EditItemTemplate>
                    <asp:TextBox id="txtContactNo2" ReadOnly="false" Text='<%# Bind("ContactNo2") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revContactNo2" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtContactNo2" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevContactNo2" TargetControlID="revContactNo2" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvContactNo2" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtContactNo2" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvContactNo2" TargetControlID="cvContactNo2" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblContactNo2" Text='<%# Eval("ContactNo2") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Fax" SortExpression="Fax"><EditItemTemplate>
                    <asp:TextBox id="txtFax" ReadOnly="false" Text='<%# Bind("Fax") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revFax" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtFax" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevFax" TargetControlID="revFax" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvFax" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtFax" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvFax" TargetControlID="cvFax" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblFax" Text='<%# Eval("Fax") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Email" SortExpression="Email">
               <HeaderTemplate>
                Email <span class="compulsary">*</span>
               </HeaderTemplate>
<EditItemTemplate>
                    <asp:TextBox id="txtEmail" ReadOnly="false" Text='<%# Bind("Email") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                     <asp:RequiredFieldValidator ID="rfvFullName" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtEmail" Display="None" ErrorMessage=" Enter a valid email address" runat="server" />
                     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvFullName" TargetControlID="rfvFullName" HighlightCssClass="xError" />
                                      
                     <asp:RegularExpressionValidator ID="revValidEmail" runat="server" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtEmail" Display="None" ErrorMessage=" Enter a valid email address" runat="server" 
                          ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevValidEmail" TargetControlID="revValidEmail" HighlightCssClass="xError" />
                  
                    <asp:RegularExpressionValidator ID="revEmail" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtEmail" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevEmail" TargetControlID="revEmail" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvEmail" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtEmail" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvEmail" TargetControlID="cvEmail" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblEmail" Text='<%# Eval("Email") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Address" SortExpression="Address">
<EditItemTemplate>
                    <asp:TextBox id="txtAddress" ReadOnly="false" Text='<%# Bind("Address") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revAddress" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2147483647}$" ControlToValidate="txtAddress" Display="None" ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAddress" TargetControlID="revAddress" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAddress" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAddress" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAddress" TargetControlID="cvAddress" HighlightCssClass="xError" />
                
</EditItemTemplate>
<ItemTemplate>
                    <asp:Label ID="lblAddress" Text='<%# Eval("Address") %>' runat="server" ></asp:Label>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Person Incharge" SortExpression="PersonIncharge"><EditItemTemplate>
                    <asp:DropDownList ID="ddlEditUserPersonInchargeList"
                      DataSourceID="objUserList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="UserID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("PersonIncharge") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseUserPersonInchargeList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditUserPersonInchargeList" />
                
</EditItemTemplate>
<ItemTemplate>
                    <%#Eval("UserByPersonIncharge.DefaultLookUpText")%>
                
</ItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Memo1" SortExpression="Memo1">
<EditItemTemplate>
        <asp:TextBox id="txtMemo1" ReadOnly="false" Text='<%# Bind("Memo1") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox" runat="server"/>
        <asp:RegularExpressionValidator ID="revMemo1" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2147483647}$" ControlToValidate="txtMemo1" Display="None" ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevMemo1" TargetControlID="revMemo1" HighlightCssClass="xError" />
        <asp:CompareValidator ID="cvMemo1" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtMemo1" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvMemo1" TargetControlID="cvMemo1" HighlightCssClass="xError" />                
</EditItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Memo2" SortExpression="Memo2">
<EditItemTemplate>
        <asp:TextBox id="txtMemo2" ReadOnly="false" Text='<%# Bind("Memo2") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox" runat="server"/>
        <asp:RegularExpressionValidator ID="revMemo2" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2147483647}$" ControlToValidate="txtMemo2" Display="None" ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevMemo2" TargetControlID="revMemo2" HighlightCssClass="xError" />
        <asp:CompareValidator ID="cvMemo2" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtMemo2" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvMemo2" TargetControlID="cvMemo2" HighlightCssClass="xError" />                
</EditItemTemplate>
</asp:TemplateField>
<asp:TemplateField HeaderText="Memo3" SortExpression="Memo3">
<EditItemTemplate>
        <asp:TextBox id="txtMemo3" ReadOnly="false" Text='<%# Bind("Memo3") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox" runat="server"/>
        <asp:RegularExpressionValidator ID="revMemo3" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2147483647}$" ControlToValidate="txtMemo3" Display="None" ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevMemo3" TargetControlID="revMemo3" HighlightCssClass="xError" />
        <asp:CompareValidator ID="cvMemo3" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtMemo2" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvMemo3" TargetControlID="cvMemo3" HighlightCssClass="xError" />                
</EditItemTemplate>
</asp:TemplateField>
<asp:CommandField  ShowInsertButton="false" CausesValidation="true" ShowEditButton="True"></asp:CommandField>
</Fields>
</asp:DetailsView> 
</ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objWarehouseSuppliment" runat="server" 
        TypeName="QI.BLL.WMS.WarehouseSuppliment" 
        SelectMethod="GetWarehouseSupplimentByID" 
        UpdateMethod="UpdateWarehouseSuppliment" 
        OnUpdated="objWarehouseSuppliment_Updated" >
        <UpdateParameters>
            <asp:Parameter Name="warehouseSupplID" Type="Int64" />
            <asp:Parameter Name="warehouseID" Type="Int32" />
            <asp:Parameter Name="contactNo1" Type="String" />
            <asp:Parameter Name="contactNo2" Type="String" />
            <asp:Parameter Name="fax" Type="String" />
            <asp:Parameter Name="email" Type="String" />
            <asp:Parameter Name="address" Type="String" />
            <asp:Parameter Name="personIncharge" Type="Int32" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
            <asp:Parameter Name="memo1" Type="String" />
            <asp:Parameter Name="memo2" Type="String" />
            <asp:Parameter Name="memo3" Type="String" />
        </UpdateParameters>
        <SelectParameters>
            <asp:QueryStringParameter Name="warehouseSupplID" QueryStringField="vikatakavi" Type="Int64" />
        </SelectParameters>
    </asp:ObjectDataSource>
    
     <asp:ObjectDataSource ID="objWarehouseTypeList" runat="server" 
    SelectMethod="GetWarehouseTypes"
    TypeName="QI.BLL.WMS.WarehouseType"></asp:ObjectDataSource>

    
        <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource>

    
        <asp:ObjectDataSource ID="objValidWareHouseList" runat="server" 
    SelectMethod="GetValidWareHouses"
    TypeName="QI.BLL.Inventory.ValidWareHouse"></asp:ObjectDataSource>

</asp:Content>