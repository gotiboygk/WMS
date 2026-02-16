<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="POHistoricalLineItem.aspx.cs" Inherits="QI.UI.Admin.Reports_POHistoricalLineItem" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
  <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />



        <br />
        <asp:Button ID="btnClose" runat="server" Text="Close" OnClientClick="javaScript:window.close(); return false;"
            CssClass="xTextBox" />
        <br />
        <br />
        <asp:GridView ID="gvwPOHistoricalItem" runat="server" AllowPaging="True" 
            PageSize="50" CssClass="grid-view" 
            ondatabound="gvwPOHistoricalItem_DataBound" 
            onpageindexchanging="gvwPOHistoricalItem_PageIndexChanging" 
            onrowcommand="gvwPOHistoricalItem_RowCommand" 
            onrowcreated="gvwPOHistoricalItem_RowCreated" AutoGenerateColumns="False" >
            <RowStyle HorizontalAlign="Center" />
            <Columns>
                <asp:TemplateField HeaderText="SNO">
                <ItemTemplate>
                 <strong>
                    <%# Container.DataItemIndex +1 %>                
                  </strong>                         
              </ItemTemplate>
              </asp:TemplateField>
                <asp:TemplateField HeaderText="Line Item" SortExpression="Line Item">
                    <ItemTemplate>
                        <asp:Label ID="lblLineItem" runat="server" Text='<%# Eval("LINE ITEM") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="TransID" SortExpression="TransID">
                    <ItemTemplate>
                        <asp:Label ID="lblTransID" runat="server" Text='<%# Eval("TRANSID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Trans Date" SortExpression="Trans Date">
                    <ItemTemplate>
                        <asp:Label ID="lblTransDate" runat="server" 
                            Text='<%# Eval("TRANS DATE","{0:d}") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Doc No" SortExpression="Doc No">
                    <ItemTemplate>
                        <asp:Label ID="lblDocNo" runat="server" Text='<%# Eval("DOC NO") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Prod Code" SortExpression="Prod Code">
                    <ItemTemplate>
                        <asp:Label ID="lblProdCode" runat="server" Text='<%# Eval("PROD CODE") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Product" SortExpression="Product">
                    <ItemTemplate>
                        <asp:Label ID="lblProduct" runat="server" Text='<%# Eval("PRODUCT") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Qty" SortExpression="Qty">
                    <ItemTemplate>
                        <asp:Label ID="lblQty" runat="server" Text='<%# Eval("QTY") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status" SortExpression="Status">
                    <ItemTemplate>
                        <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("STATUS") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                     <strong>No Details available.</strong>
            </EmptyDataTemplate>
        </asp:GridView>
        <br />
    
      </asp:Content>
