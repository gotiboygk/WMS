<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="StockAvailability.aspx.cs" Inherits="QI.UI.Admin.Admin_Reports_StockAvailability" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section1">Stock Availability</div>
    <p></p>
 <div id="divNonprint">
    
    <asp:Literal runat="server" ID="lblPageSizePicker">Items per page:</asp:Literal>
    <asp:DropDownList ID="ddlItemsPerPage" runat="server" CssClass="xTextBox" AutoPostBack="True"
       OnSelectedIndexChanged="ddlItemsPerPage_SelectedIndexChanged">
       <asp:ListItem Value="5">5</asp:ListItem>
       <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
       <asp:ListItem Value="25">25</asp:ListItem>
       <asp:ListItem Value="50">50</asp:ListItem>
       <asp:ListItem Value="100">100</asp:ListItem>
       <asp:ListItem Value="200">200</asp:ListItem>
       <asp:ListItem Value="500">500</asp:ListItem>
       <asp:ListItem Value="1000">1000</asp:ListItem>
       <asp:ListItem Value="2000">2000</asp:ListItem>
       <asp:ListItem Value="3000">3000</asp:ListItem>
       <asp:ListItem Value="4000">4000</asp:ListItem>
       <asp:ListItem Value="5000">5000</asp:ListItem>
    </asp:DropDownList>
    
    <asp:DropDownList ID = "ddlProductSupplimentProductSupplimentIDList" onchange="flipflop(this.value);"
                      DataTextField="DefaultLookUpText"
                      DataValueField="ProductSupplimentID"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlProductSupplimentProductSupplimentIDList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All Products (By Name)</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList" runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />


    <asp:DropDownList  onchange="flipflop(this.value);"  ID = "ddlProductCode"
                      DataTextField="ProductID"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All Products (By Code)</asp:ListItem>
    </asp:DropDownList> 
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" 
     TargetControlID="ddlProductCode" /> 
    
    
    <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
    SelectMethod="GetProductSuppliments"
    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>
<br /><br />
    <asp:DropDownList ID = "ddlStockTypeStockTypeIdList"
                      DataSourceID="objStockTypeList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="StockTypeId"
                      AutoPostBack="True"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      OnSelectedIndexChanged="ddlStockTypeStockTypeIdList_SelectedIndexChanged"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="0">All StockType</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseStockTypeStockTypeIdList" runat="server" TargetControlID="ddlStockTypeStockTypeIdList" />

    <asp:ObjectDataSource ID="objStockTypeList" runat="server" 
    SelectMethod="GetStockTypes"
    TypeName="QI.BLL.WMS.StockType"></asp:ObjectDataSource>

 <asp:DropDownList ID = "ddlLocationLocationIDList"
                              DataTextField="DefaultLookUpText"
                              DataValueField="LocationID"
                              AutoPostBack="True"
                              EnableViewState="true"
                              runat="server"
                              CssClass="xTextBox"
                              OnSelectedIndexChanged="ddlLocationLocationIDList_SelectedIndexChanged"
                              AppendDataBoundItems="true" >
                              <asp:ListItem Value="0">All Location</asp:ListItem>
            </asp:DropDownList>
          
          <asp:DropDownList ID="ddlZones"  
                               DataTextField="Zone"
                              DataValueField="Zone"
                              AutoPostBack="True"
                              EnableViewState="true"
                              runat="server"
                              CssClass="xTextBox"
                              OnSelectedIndexChanged="ddlZone_SelectedIndexChanged"
                              AppendDataBoundItems="true" >
                              <asp:ListItem Value="0">All Zones</asp:ListItem>
            </asp:DropDownList>
          
            &nbsp; <asp:Button id="btnExport" Text="Export to Excel" CausesValidation="false" CssClass="xTextBox"
      runat="server" ToolTip="Export The result to Excel" onclick="btnExport_Click" /> 
      &nbsp; <asp:Button id="btnExportAll" Text="Export All to Excel" CausesValidation="false" CssClass="xTextBox"
      runat="server" ToolTip="Export All The Records to Excel" onclick="btnExport_Click" /> 
             &nbsp;&nbsp;
      <asp:Button ID="btnPrint" OnClientClick="return printme();"  ToolTip="Print"  Text="Print" CssClass="xTextBox" runat="server"/>
     &nbsp; 
 </div>
 
 <br /><br />
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate> 
      <asp:GridView ID="gvwInventory" runat="server" DataKeyNames="LMID" 
          AutoGenerateColumns="False"  AllowPaging="True" 
          AllowSorting="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwInventory_RowCreated" 
          OnRowCommand="gvwInventory_RowCommand"
          OnDataBound="gvwInventory_DataBound" >
          <Columns>           
            <asp:TemplateField HeaderText="SNo">
              <ItemTemplate>
                <%# Container.DataItemIndex +1 %>
              </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Product" SortExpression="ProductSupplimentID">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                </ItemTemplate>              
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Prod Code" SortExpression="ProductSupplimentID">
                <ItemTemplate>
                  <%#Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
                </ItemTemplate>
            </asp:TemplateField>              
            <asp:TemplateField  HeaderText="Quantity" SortExpression="Quantity" >
                <ItemTemplate>
                    <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>             
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Reserved Quantity" SortExpression="ReservedQuantity" >
                <ItemTemplate>
                    <asp:Label ID="lblReservedQuantity" Text='<%# Eval("ReservedQuantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>             
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="UOM" SortExpression="UOM">
                <ItemTemplate>
                    <%#Eval("UnitOfMeasureByUOM.DefaultLookUpText")%>
                </ItemTemplate>             
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Batch No" SortExpression="BatchNo" >
                <ItemTemplate>
                    <asp:Label ID="lblBatchNo" Text='<%# Eval("BatchNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>             
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Location" SortExpression="LocationID">
                <ItemTemplate>
                    <%#Eval("LocationByLocationID.DefaultLookUpText")%>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="StockType" SortExpression="StockTypeID">
                <ItemTemplate>
                    <%#Eval("StockTypeByStockTypeID.DefaultLookUpText")%>
                </ItemTemplate>                
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Sub StockType" SortExpression="SubStockTypeID">
                <ItemTemplate>
                    <%#Eval("StockTypeBySubStockTypeID.DefaultLookUpText")%>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Putaway Date" SortExpression="PutawayDate" >
                <ItemTemplate>
                    <asp:Label ID="lblPutawayDate" Text='<%# Eval("PutawayDate", "{0:dd/MM/yyyy HH:mm:ss}") %>' runat="server"></asp:Label>
                </ItemTemplate>          
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Status" SortExpression="Status" >
                <ItemTemplate>
                    <asp:Label ID="lblStatus" Text='<%# Eval("Status") %>' runat="server" ></asp:Label>
                </ItemTemplate>       
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Warehouse" SortExpression="WarehouseSupplimentID">
                <ItemTemplate>
                    <%#Eval("WarehouseSupplimentByWarehouseSupplimentID.DefaultLookUpText")%>
                </ItemTemplate>           
            </asp:TemplateField>   
          </Columns>
          <EmptyDataTemplate><strong>No Inventory to show.</strong></EmptyDataTemplate>
      </asp:GridView>
       <asp:GridView ID="gvwExport" runat="server" DataKeyNames="LMID" 
          AutoGenerateColumns="False"  AllowPaging="True" 
          AllowSorting="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwInventory_RowCreated" 
          OnRowCommand="gvwInventory_RowCommand"
          OnDataBound="gvwInventory_DataBound" >
          <Columns>           
            <asp:TemplateField HeaderText="SNo">
              <ItemTemplate>
                <%# Container.DataItemIndex +1 %>
              </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Product" SortExpression="ProductSupplimentID">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                </ItemTemplate>              
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Prod Code" SortExpression="ProductSupplimentID">
                <ItemTemplate>
                  <%#Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
                </ItemTemplate>
            </asp:TemplateField>              
            <asp:TemplateField  HeaderText="Quantity" SortExpression="Quantity" >
                <ItemTemplate>
                    <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>             
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Reserved Quantity" SortExpression="ReservedQuantity" >
                <ItemTemplate>
                    <asp:Label ID="lblReservedQuantity" Text='<%# Eval("ReservedQuantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>             
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="UOM" SortExpression="UOM">
                <ItemTemplate>
                    <%#Eval("UnitOfMeasureByUOM.DefaultLookUpText")%>
                </ItemTemplate>             
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Batch No" SortExpression="BatchNo" >
                <ItemTemplate>
                    <asp:Label ID="lblBatchNo" Text='<%# Eval("BatchNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>             
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Location" SortExpression="LocationID">
                <ItemTemplate>
                    <%#Eval("LocationByLocationID.DefaultLookUpText")%>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="StockType" SortExpression="StockTypeID">
                <ItemTemplate>
                    <%#Eval("StockTypeByStockTypeID.DefaultLookUpText")%>
                </ItemTemplate>                
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Sub StockType" SortExpression="SubStockTypeID">
                <ItemTemplate>
                    <%#Eval("StockTypeBySubStockTypeID.DefaultLookUpText")%>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Putaway Date" SortExpression="PutawayDate" >
                <ItemTemplate>
                    <asp:Label ID="lblPutawayDate" Text='<%# Eval("PutawayDate", "{0:dd/MM/yyyy HH:mm:ss}") %>' runat="server"></asp:Label>
                </ItemTemplate>          
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Status" SortExpression="Status" >
                <ItemTemplate>
                    <asp:Label ID="lblStatus" Text='<%# Eval("Status") %>' runat="server" ></asp:Label>
                </ItemTemplate>       
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Warehouse" SortExpression="WarehouseSupplimentID">
                <ItemTemplate>
                    <%#Eval("WarehouseSupplimentByWarehouseSupplimentID.DefaultLookUpText")%>
                </ItemTemplate>           
            </asp:TemplateField>   
          </Columns>
          <EmptyDataTemplate><strong>No Inventory to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </ContentTemplate>
      <Triggers>
         <asp:AsyncPostBackTrigger ControlID="ddlLocationLocationIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlProductSupplimentProductSupplimentIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlStockTypeStockTypeIdList" />
         <asp:AsyncPostBackTrigger ControlID="ddlZones" /> 
         <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />     
     </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objInventory" runat="server" 
        InsertMethod="InsertInventory" 
        UpdateMethod="UpdateInventory" 
        DeleteMethod="DeleteInventory" 
        SelectMethod="GetInventories" 
        SelectCountMethod="GetInventoriesCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.Inventory" onselecting="objInventory_Selecting" >
        <DeleteParameters>
            <asp:Parameter Name="lMID" Type="String" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="lMID" Type="String" />
            <asp:Parameter Name="productSupplimentID" Type="Int64" />
            <asp:Parameter Name="quantity" Type="Int32" />
            <asp:Parameter Name="reservedQuantity" Type="Int32" />
            <asp:Parameter Name="uOM" Type="Int32" />
            <asp:Parameter Name="batchNo" Type="String" />
            <asp:Parameter Name="locationID" Type="Int64" />
            <asp:Parameter Name="stockTypeID" Type="Int32" />
            <asp:Parameter Name="subStockTypeID" Type="Int32" />
            <asp:Parameter Name="putawayDate" Type="DateTime" />
            <asp:Parameter Name="status" Type="String" />
            <asp:Parameter Name="warehouseSupplimentID" Type="Int64" />
            <asp:Parameter Name="updatedBy" Type="Int32" />
            <asp:Parameter Name="updatedate" Type="DateTime" />
        </UpdateParameters>
    </asp:ObjectDataSource>
    
    
 <script language="javascript" type="text/javascript">
 function printme()
 {
    document.getElementById("divNonprint").style.display="none";
   window.print();
    document.getElementById("divNonprint").style.display="inline";
   return false;
 }
 </script>
    
<script language="javascript" type="text/javascript">
 function flipflop(src)
 {
   
     document.getElementById("ctl00_MainContent_ddlProductCode").value=src; 
     document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value=src;
     setTimeout('__doPostBack(\'ctl00$MainContent$ddlProductSupplimentProductSupplimentIDList\',\'\')', 0)
 }
</script>
</asp:Content>