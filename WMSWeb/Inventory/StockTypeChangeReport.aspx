<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="StockTypeChangeReport.aspx.cs" Inherits="QI.UI.Admin.Admin_Inventory_ReAllocation" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section1">Change Stock Type</div>
<p>
 <div id="divNonprint">
   <asp:Button ID="btnPrint" OnClientClick="return printme();"  ToolTip="Print"  Text="Print" CssClass="xTextBox" runat="server"/>
 </div>
</p>
<script language="javascript" type="text/javascript">
    function printme() {
        document.getElementById("divNonprint").style.display = "none";
        window.print();
        document.getElementById("divNonprint").style.display = "inline";
        return false;
    }
 </script>
<div id="divPrint">

   <asp:GridView id="gvwInventory" runat="server" CssClass="grid-view" 
    OnRowCreated="gvwInventory_RowCreated" CellSpacing="1" CellPadding="3" BorderWidth="0px" 
    AutoGenerateColumns="False" DataKeyNames="LMID" OnDataBound="gvwInventory_DataBound" 
    OnRowCommand="gvwInventory_RowCommand" AllowSorting="True" AllowPaging="True" 
    OnRowDataBound="gvwInventory_RowDataBound">
          <Columns>
         
           <asp:TemplateField  HeaderText="S.No" >
                <ItemTemplate>
                  <%# Container.DataItemIndex +1 %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Product Code" SortExpression="ProductSupplimentID">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Product Name" SortExpression="ProductSupplimentID">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditProductSupplimentProductSupplimentIDList"
                      DataSourceID="objProductSupplimentList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("ProductSupplimentID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditProductSupplimentProductSupplimentIDList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Qty" SortExpression="Quantity" >
                <ItemTemplate>
                    <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server" ></asp:Label> <%#Eval("UnitOfMeasureByUOM.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtQuantity" ReadOnly="false" Text='<%# Bind("Quantity") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    
                </EditItemTemplate>
            </asp:TemplateField>         
           
            <asp:TemplateField  HeaderText="Location" SortExpression="LocationID">
                <ItemTemplate>
                    <%#Eval("LocationByLocationID.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditLocationLocationIDList"
                      DataSourceID="objLocationList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="LocationID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("LocationID") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseLocationLocationIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditLocationLocationIDList" />
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Batch No" >
             <ItemTemplate>
                 <%#Eval("BatchNo")%>
             </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Lot No" >
             <ItemTemplate>
                 <%#Eval("LotNo")%>
             </ItemTemplate>
            </asp:TemplateField>           
             <asp:TemplateField  HeaderText="Prev Stock Type" SortExpression="StockTypeID">
                <ItemTemplate>
                  <asp:Label ID="lblStockType" runat="server" Text='<%# Eval("StockTypeByStockTypeID.DefaultLookUpText")%>'></asp:Label>
                </ItemTemplate>                
            </asp:TemplateField>
              <asp:TemplateField  HeaderText="Current Stock Type" >
                <ItemTemplate>
                 <asp:Label ID="lblStockType" runat="server" Text='<%# Eval("StockTypeBySubStockTypeID.DefaultLookUpText")%>'></asp:Label>
                </ItemTemplate>
             </asp:TemplateField>     
          </Columns>
          <EmptyDataTemplate><strong>No Inventory to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      
  </div>
  
</asp:Content>