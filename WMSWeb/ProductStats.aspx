<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ProductStats.aspx.cs" Inherits="QI.UI.Admin.Admin_ProductSuppliment_Test" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section">Product Statistics</div>
<asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional"><ContentTemplate>
 <script language="javascript" >
        function setHeight() { }     
    </script>
<asp:GridView id="gvwProductSuppliment" runat="server" CssClass="grid-view" 
OnDataBound="gvwProductSuppliment_DataBound" OnRowCommand="gvwProductSuppliment_RowCommand" 
OnRowCreated="gvwProductSuppliment_RowCreated" EnableViewState="true"
CellSpacing="1" CellPadding="3" BorderWidth="0px" AutoGenerateColumns="False" 
DataKeyNames="ProductSupplimentID" OnRowDataBound="gvwProductSuppliment_RowDataBound">
       <Columns>
             <asp:TemplateField  HeaderText="SNo." >
                <ItemTemplate>
                  <asp:Label ID="lblSNo" runat="server" ></asp:Label>
                </ItemTemplate>
             </asp:TemplateField>
            <asp:TemplateField  HeaderText="Product" SortExpression="ProductID" >
                <ItemTemplate>
                     <%# Eval("ProductName") %> ( <asp:Label ID="lblProductID" Text='<%# Bind("ProductID") %>' runat="server" ></asp:Label> 
                     )
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Category" SortExpression="CategoryID">
                <ItemTemplate>
                    <%#Eval("CategoryByCategoryID.DefaultLookUpText")%>
                </ItemTemplate>              
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Product Type" SortExpression="ProductTypeID">
                <ItemTemplate>
                    <%#Eval("ProductTypeByProductTypeID.DefaultLookUpText")%>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Class Of Good" SortExpression="ClassID">
                <ItemTemplate>
                    <%#Eval("ClassOfGoodByClassID.DefaultLookUpText")%>
                </ItemTemplate>               
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="Current Stock">
                <ItemTemplate>
                   <asp:Label runat="server" ID="lblStock" Text="Label"></asp:Label> (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>               
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="S/T In Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedStockINTR" ></asp:Label>  (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Unloaded Qty">
                <ItemTemplate>
                   <asp:Label runat="server" ID="lblReservedStockUnload" ></asp:Label>  (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="QC Zone Qty">
                <ItemTemplate>
                   <asp:Label runat="server" ID="lblReservedStockQC" ></asp:Label>  (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="SubContract Qty<br>include in<br>Unloaded Qty">
                <ItemTemplate>
                   <asp:Label runat="server" ID="lblReservedSubContract" ></asp:Label>  (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="SO Qty">
                <ItemTemplate>
                   <asp:Label runat="server" ID="lblReservedStockOG" ></asp:Label> (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="S/T Out Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblReservedStockST" ></asp:Label>  (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>               
            </asp:TemplateField> 
             <asp:TemplateField  HeaderText="Cust. pIck Hold Qty">
                <ItemTemplate>
                    <asp:Label runat="server" ID="lblCustPick" ></asp:Label>  (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>               
            </asp:TemplateField>           
            <asp:TemplateField  HeaderText="Total WMS Stock">
                <ItemTemplate>
                   <asp:Label runat="server" ID="lblTotalStock" Text="Label"></asp:Label>  (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>               
            </asp:TemplateField>
              <%--<asp:TemplateField  HeaderText="Total ISM Stock">
                <HeaderTemplate>
                    ISM Stock
                </HeaderTemplate>
                <ItemTemplate>
                         <asp:Label Text="0" ID="lblISM" runat="server" ></asp:Label>  (<%#Eval("UnitOfMeasureByStorageUOM.DefaultLookUpText")%>)
                </ItemTemplate>               
            </asp:TemplateField>--%>
              <asp:TemplateField  HeaderText="Status" SortExpression="Status" >
                <ItemTemplate>
                    <asp:Label ID="lblStatus" Text='<%#  ((QI.AccountStatus)Convert.ToInt32(Eval("Status"))).ToString() %>' runat="server" />
                </ItemTemplate>
            </asp:TemplateField> 
           </Columns>
          <EmptyDataTemplate><strong>Select Product the Product from the above list.</strong></EmptyDataTemplate>
      </asp:GridView>
      <br /> <br />
      
</ContentTemplate>
</asp:UpdatePanel> 
&nbsp;<asp:Button ID="btnClose" OnClientClick="parent.CloseParentModelPopup();" Text="Close" CssClass="xTextBox" runat="server" />

</asp:Content>