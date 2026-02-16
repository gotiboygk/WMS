<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_WarehouseSuppliment_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new warehouse supplement</div>
    <p>Fields with <span class="compulsary">*</span> are required.</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvWarehouseSuppliment" runat="server" DataKeyNames="WarehouseSupplID" 
          AutoGenerateRows="False" DataSourceID="objWarehouseSuppliment" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvWarehouseSuppliment_ItemCommand">
          <Fields>
            
            <asp:TemplateField  HeaderText="ValidWareHouse (WarehouseID)" SortExpression="WarehouseID">
                <ItemTemplate>
                    <%#Eval("ValidWareHouseByWarehouseID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditValidWareHouseWarehouseIDList"
                      DataSourceID="objValidWareHouseList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="WareHouseID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("WarehouseID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseValidWareHouseWarehouseIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditValidWareHouseWarehouseIDList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Contact No1" SortExpression="ContactNo1" >
                <ItemTemplate>
                    <asp:Label ID="lblContactNo1" Text='<%# Eval("ContactNo1") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtContactNo1" ReadOnly="false" Text='<%# Bind("ContactNo1") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revContactNo1" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtContactNo1" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevContactNo1" TargetControlID="revContactNo1" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvContactNo1" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtContactNo1" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvContactNo1" TargetControlID="cvContactNo1" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Contact No2" SortExpression="ContactNo2" >
                <ItemTemplate>
                    <asp:Label ID="lblContactNo2" Text='<%# Eval("ContactNo2") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtContactNo2" ReadOnly="false" Text='<%# Bind("ContactNo2") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revContactNo2" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtContactNo2" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevContactNo2" TargetControlID="revContactNo2" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvContactNo2" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtContactNo2" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvContactNo2" TargetControlID="cvContactNo2" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Fax" SortExpression="Fax" >
                <ItemTemplate>
                    <asp:Label ID="lblFax" Text='<%# Eval("Fax") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtFax" ReadOnly="false" Text='<%# Bind("Fax") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revFax" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtFax" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevFax" TargetControlID="revFax" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvFax" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtFax" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvFax" TargetControlID="cvFax" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Email" SortExpression="Email" >
               <HeaderTemplate>
                Email <span class="compulsary">*</span>
               </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblEmail" Text='<%# Eval("Email") %>' runat="server" ></asp:Label>
                </ItemTemplate>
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
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Address" SortExpression="Address" >
                <ItemTemplate>
                    <asp:Label ID="lblAddress" Text='<%# Eval("Address") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtAddress" ReadOnly="false" Text='<%# Bind("Address") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox" runat="server"/>
                    <asp:RegularExpressionValidator ID="revAddress" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,2147483647}$" ControlToValidate="txtAddress" Display="None" ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevAddress" TargetControlID="revAddress" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAddress" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtAddress" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAddress" TargetControlID="cvAddress" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="User (PersonIncharge)" SortExpression="PersonIncharge">
                <ItemTemplate>
                    <%#Eval("UserByPersonIncharge.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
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
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="User (UpdatedBy)" SortExpression="UpdatedBy">
                <ItemTemplate>
                    <%#Eval("UserByUpdatedBy.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditUserUpdatedByList"
                      DataSourceID="objUserList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="UserID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("UpdatedBy") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseUserUpdatedByList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditUserUpdatedByList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Updated Date" SortExpression="UpdatedDate" >
                <ItemTemplate>
                    <asp:Label ID="lblUpdatedDate" Text='<%# Eval("UpdatedDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox ID="txtUpdatedDate" runat="server" Text='<%# Bind("UpdatedDate", "{0:d}") %>' Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgUpdatedDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calUpdatedDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtUpdatedDate" PopupButtonID="imgUpdatedDate" /> 
                    <asp:RegularExpressionValidator ID="revUpdatedDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtUpdatedDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevUpdatedDate" TargetControlID="revUpdatedDate" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvUpdatedDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtUpdatedDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvUpdatedDate" TargetControlID="cvUpdatedDate" HighlightCssClass="xError" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Warehouse Suppliment to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objWarehouseSuppliment" runat="server" 
        InsertMethod="InsertWarehouseSuppliment" 
        OnInserted="objWarehouseSuppliment_Inserted"
        TypeName="QI.BLL.WMS.WarehouseSuppliment" >
        <InsertParameters>
            <asp:Parameter Name="warehouseID" Type="Int32" />
            <asp:Parameter Name="contactNo1" Type="String" />
            <asp:Parameter Name="contactNo2" Type="String" />
            <asp:Parameter Name="fax" Type="String" />
            <asp:Parameter Name="email" Type="String" />
            <asp:Parameter Name="address" Type="String" />
            <asp:Parameter Name="personIncharge" Type="Int32" />
            <asp:Parameter Name="updatedBy" Type="Int32" />
            <asp:Parameter Name="updatedDate" Type="DateTime" />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
        <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource>

    
        <asp:ObjectDataSource ID="objValidWareHouseList" runat="server" 
    SelectMethod="GetValidWareHouses"
    TypeName="QI.BLL.Inventory.ValidWareHouse"></asp:ObjectDataSource>

</asp:Content>