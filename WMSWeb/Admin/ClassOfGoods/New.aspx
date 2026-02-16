<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_ClassOfGood_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Add a new Class Of Good</div>
      <p>Fields with <span class="compulsary">*</span> are required.</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:DetailsView ID="dtvClassOfGood" runat="server" DataKeyNames="ClassID" 
          AutoGenerateRows="False" DataSourceID="objClassOfGood" 
          CssClass="DetailsView" DefaultMode="Insert" OnItemCommand="dtvClassOfGood_ItemCommand">
          <Fields>
            
            <asp:TemplateField  HeaderText="Class" SortExpression="Class" >
            <HeaderTemplate>
              Class of Goods  <span class="compulsary">*</span>
            </HeaderTemplate>
                <ItemTemplate>
                    <asp:Label ID="lblClass" Text='<%# Eval("Class") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtClass" ReadOnly="false" Text='<%# Bind("Class") %>' Columns="25" Rows="2" TextMode="MultiLine" MaxLength="60" CssClass="xTextBox" runat="server"/>
                     <asp:RequiredFieldValidator ID="rfvClass" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtClass" Display="None" ErrorMessage=" Please Enter Class of Goods" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvClass" TargetControlID="rfvClass" HighlightCssClass="xError" />
                    <asp:RegularExpressionValidator ID="revClass" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,60}$" ControlToValidate="txtClass" Display="None" ErrorMessage=" Field is greater than 60 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevClass" TargetControlID="revClass" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvClass" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtClass" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvClass" TargetControlID="cvClass" HighlightCssClass="xError" />
                    <br />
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
            <asp:CommandField ShowDeleteButton="False" ShowEditButton="False" ShowInsertButton="True" />
          </Fields>
          <EmptyDataTemplate><strong>No  Class Of Goods to show.</strong></EmptyDataTemplate>
      </asp:DetailsView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:ObjectDataSource ID="objClassOfGood" runat="server" 
        InsertMethod="InsertClassOfGood" 
        OnInserted="objClassOfGood_Inserted"
        TypeName="QI.BLL.WMS.ClassOfGood" >
        <InsertParameters>
            <asp:Parameter Name="class" Type="String" />
            <asp:UserIDParameter Name="updatedBy" />
            <asp:DateParameter Name="updatedDate"  />
        </InsertParameters>
    </asp:ObjectDataSource>
    
    
        <asp:ObjectDataSource ID="objUserList" runat="server" 
    SelectMethod="GetUsers"
    TypeName="QI.BLL.WMS.User"></asp:ObjectDataSource>

</asp:Content>