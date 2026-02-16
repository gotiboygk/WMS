<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_StockType_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new Damage Code</div>
             <p>Fields with <span class="compulsary">*</span> are required.</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvStockType" runat="server" DataKeyNames="StockTypeId" 
          AutoGenerateRows="False" DataSourceID="objStockType" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvStockType_ItemCommand">
          <Fields>
            
            <asp:TemplateField  HeaderText="Stock Type" SortExpression="StockType" >
                <HeaderTemplate>
                  Damage Code  <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblStockTypeProperty" Text='<%# Eval("StockTypeProperty") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtStockTypeProperty" ReadOnly="false" Text='<%# Bind("StockTypeProperty") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                    <asp:RequiredFieldValidator ID="rfvProductTypeProperty" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtStockTypeProperty" Display="None" ErrorMessage=" Please enter damage code." runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProductTypeProperty" TargetControlID="rfvProductTypeProperty" HighlightCssClass="xError" />                    
                    <asp:RegularExpressionValidator ID="revStockTypeProperty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtStockTypeProperty" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevStockTypeProperty" TargetControlID="revStockTypeProperty" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvStockTypeProperty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtStockTypeProperty" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvStockTypeProperty" TargetControlID="cvStockTypeProperty" HighlightCssClass="xError" />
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
            <asp:TemplateField HeaderText="Stock Type" SortExpression="ParentID">
                <HeaderTemplate>
                  Stock Type <span class="compulsary">*</span>
                </HeaderTemplate>
                <ItemTemplate>
                    <%#Eval("StockTypeByParentID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditStockTypeParentIDList"
                      DataSourceID="objStockTypeList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="StockTypeId"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("ParentID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    
                    <asp:RequiredFieldValidator ID="rfvProductTypeProperty1" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="ddlEditStockTypeParentIDList" Display="None" ErrorMessage=" Please Select Stock Type" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProductTypeProperty1" TargetControlID="rfvProductTypeProperty1" HighlightCssClass="xError" />                    
                    
                    
                    <ajaxToolkit:ListSearchExtender ID="lseStockTypeParentIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditStockTypeParentIDList" />
                </EditItemTemplate>
            </asp:TemplateField>           
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No Stock Type to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objStockType" runat="server" 
        InsertMethod="InsertStockType" 
        OnInserted="objStockType_Inserted"
        TypeName="QI.BLL.WMS.StockType" >
        <InsertParameters>
            <asp:Parameter Name="stockTypeProperty" Type="String" />
            <asp:Parameter Name="parentID" Type="Int32" />
            <asp:Parameter Name="IsAllowPicking" Type="Boolean" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
        <asp:ObjectDataSource ID="objStockTypeList" runat="server" 
    SelectMethod="GetStockTypes"
    TypeName="QI.BLL.WMS.StockType"></asp:ObjectDataSource>

        <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource>

</asp:Content>