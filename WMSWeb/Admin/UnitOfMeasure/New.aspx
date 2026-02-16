<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_UnitOfMeasure_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new Unit Of Measure</div>
    <p>Fields with <span class="compulsary">*</span> are required.</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvUnitOfMeasure" runat="server" DataKeyNames="UOMID" 
          AutoGenerateRows="False" DataSourceID="objUnitOfMeasure" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvUnitOfMeasure_ItemCommand">
          <Fields>
            
            <asp:TemplateField  HeaderText="U O M" SortExpression="UOM" >
               <HeaderTemplate>
                  UOM  <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblUOM" Text='<%# Eval("UOM") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtUOM" ReadOnly="false" Text='<%# Bind("UOM") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/>
                    
                    <asp:RequiredFieldValidator ID="rfvUOM" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtUOM" Display="None" ErrorMessage="Please enter Unit Of Measurement" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvUOM" TargetControlID="rfvUOM" HighlightCssClass="xError" />                    
                    
                    <asp:RegularExpressionValidator ID="revUOM" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtUOM" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevUOM" TargetControlID="revUOM" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvUOM" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtUOM" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvUOM" TargetControlID="cvUOM" HighlightCssClass="xError" />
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
          <EmptyDataTemplate><strong>No Unit Of Measure to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objUnitOfMeasure" runat="server" 
        InsertMethod="InsertUnitOfMeasure" 
        OnInserted="objUnitOfMeasure_Inserted"
        TypeName="QI.BLL.WMS.UnitOfMeasure" >
        <InsertParameters>
            <asp:Parameter Name="uOM" Type="String" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
            <asp:Parameter Name="description" Type="String" />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
    
</asp:Content>