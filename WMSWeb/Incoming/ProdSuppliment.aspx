<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ProdSuppliment.aspx.cs" Inherits="QI.UI.Admin.Admin_Prod_Suppliment" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section1">Search a Product</div>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:HiddenField ID="hdnProdID" runat="server" />
       Product Name: &nbsp;
       <asp:TextBox ID="txtProdName"  Width="300px" runat="server" CssClass="xTextBox"></asp:TextBox>
       &nbsp;&nbsp;&nbsp;&nbsp;
       Product Code: &nbsp;
        <asp:TextBox ID="txtProdCode" runat="server" CssClass="xTextBox"></asp:TextBox>
        &nbsp;&nbsp;
        <asp:Button ID="btnSearch" runat="server" CausesValidation="true" CssClass="xTextBox" Text="Search" OnClick="btnsearch_click" />
        &nbsp;<asp:Button ID="btnClose" OnClientClick="parent.CloseParentModelPopup();" Text="Close" CssClass="xTextBox" runat="server" />
      <br />
      <asp:GridView ID="gvwProduct" runat="server" AutoGenerateColumns="False" 
                        AutoGenerateSelectButton="true"
                       BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view"
                        OnSelectedIndexChanged="gvwProduct_OnSelectedIndexChanged" 
                         DataKeyNames="ProductSupplimentID"
                          AllowPaging="true" AllowSorting="false" 
                         OnPageIndexChanging="gvwProduct_PageIndexChanging" 
        OnRowCreated="gvwProduct_RowCreated" 
                      OnRowCommand="gvwProduct_RowCommand"
                      OnDataBound="gvwProduct_DataBound" 
                       OnRowDataBound="gvwProduct_RowDataBound">
       <Columns>
        <asp:TemplateField HeaderText="Product ID">
            <ItemTemplate>
                <asp:HiddenField ID="hdngvwProdID" runat="server" Value='<%# Eval("ProductSupplimentID") %>' />
                <%# Eval("ProductID")%>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Product Desciption">
            <ItemTemplate>
                <%# Eval("DefaultLookupText")%>
            </ItemTemplate>
        </asp:TemplateField>
       </Columns>
       <EmptyDataTemplate><strong></strong></EmptyDataTemplate>
       </asp:GridView>
      </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
                <ProgressTemplate>
                    <img border="0" src="../Images/Global/ProgressIndicator.gif" />
                </ProgressTemplate>
            </asp:UpdateProgress>
 <script language="javascript" type="text/javascript">
        function CallChildAction(src) {
            parent.CallChildAction(src, 'RefreshProd');
            parent.CloseParentModelPopup();
        }
</script>
</asp:Content>