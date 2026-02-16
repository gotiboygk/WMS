<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="StockCount.aspx.cs" Inherits="QI.UI.Admin.Admin_StockCount_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section1">Stock Count</div>
     <p></p>
 <div id="divNonprint">
    <asp:Literal runat="server" ID="lblPageSizePicker">Per page:</asp:Literal>
    <asp:DropDownList ID="ddlItemsPerPage" runat="server" CssClass="xTextBox" AutoPostBack="True"
       OnSelectedIndexChanged="ddlItemsPerPage_SelectedIndexChanged">
       <asp:ListItem Value="5">5</asp:ListItem>
       <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
       <asp:ListItem Value="25">25</asp:ListItem>
       <asp:ListItem Value="50">50</asp:ListItem>
       <asp:ListItem Value="100">100</asp:ListItem>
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
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" 
     TargetControlID="ddlProductCode" /> 
    
    
    <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
    SelectMethod="GetProductSuppliments"
    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>

    <br /><br />

From <asp:TextBox ID="txtFromDate" runat="server"  Columns="10" 
    CssClass="xTextBox" /> 
    <asp:RequiredFieldValidator ID="rfvFromDate" EnableClientScript="true" SetFocusOnError="true" 
    ControlToValidate="txtFromDate" Display="None"
     ErrorMessage=" Please Enter Stock Count Start Date to Search" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWidth" 
    TargetControlID="rfvFromDate" HighlightCssClass="xError" /> <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" /> <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" PopupButtonID="imgOrderDate" /> <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtFromDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate" HighlightCssClass="xError" /> <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtFromDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate" HighlightCssClass="xError" /> To <asp:TextBox ID="txtToDate" runat="server" Columns="10" CssClass="xTextBox" /> <asp:RequiredFieldValidator ID="rfvToDate" EnableClientScript="true" SetFocusOnError="true" 
    ControlToValidate="txtToDate" Display="None"
     ErrorMessage=" Please Enter Stock Count End Date to Search" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1" 
    TargetControlID="rfvToDate" HighlightCssClass="xError" /> <asp:Image ID="imgShipmentDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" /> <ajaxToolkit:CalendarExtender ID="calShipmentDate" EnabledOnClient="true" EnableViewState="false" 
    CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" PopupButtonID="imgShipmentDate" /> <asp:RegularExpressionValidator ID="revShipmentDate" EnableClientScript="true" SetFocusOnError="true" 
     ValidationExpression=".{1,20}$" ControlToValidate="txtToDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipmentDate" TargetControlID="revShipmentDate" HighlightCssClass="xError" /> <asp:CompareValidator ID="cvShipmentDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtToDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipmentDate" TargetControlID="cvShipmentDate" HighlightCssClass="xError" /> 
     <asp:Button id="btnGo" Text="Search" CausesValidation="True" CssClass="xTextBox"
      runat="server" ToolTip="Search The Stock Count Details" onclick="btnGo_Click" />&nbsp;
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
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlLocationLocationIDList" />
    &nbsp; <asp:Button id="btnExport" Text="Export to Excel" CausesValidation="false" CssClass="xTextBox"
      runat="server" ToolTip="Export The result to Excel" onclick="btnExport_Click" />  
    <asp:Button ID="btnPrint" OnClientClick="return printme();"  ToolTip="Print"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp; 
    
</div>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <asp:GridView ID="gvwStockCount" runat="server" DataKeyNames="StockCountID" 
          AutoGenerateColumns="False" DataSourceID="objStockCount" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwStockCount_RowCreated" 
          OnRowCommand="gvwStockCount_RowCommand"
          OnDataBound="gvwStockCount_DataBound" >
          <Columns>
            <asp:TemplateField HeaderText="SNo">
             <ItemTemplate>
               <%# Container.DataItemIndex+1 %>
             </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Count Date" SortExpression="CountDate" >
                <ItemTemplate>
                    <asp:Label ID="lblCountDate" Text='<%# Eval("CountDate", "{0:dd/MM/yyyy HH:mm:ss}") %>' runat="server"></asp:Label>
                </ItemTemplate>              
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Product" SortExpression="ProductID">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductID.DefaultLookUpText")%>
                </ItemTemplate>          
            </asp:TemplateField>
             <asp:TemplateField  HeaderText="Prod Code" SortExpression="ProductID">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductID.ProductID")%>
                </ItemTemplate>          
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Actual Qty" SortExpression="ActualQty" >
                <ItemTemplate>
                    <asp:Label ID="lblActualQty" Text='<%# Eval("ActualQty") %>' runat="server" ></asp:Label>
                </ItemTemplate>      
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Phy Qty" SortExpression="PhyQty" >
                <ItemTemplate>
                    <asp:Label ID="lblPhyQty" Text='<%# Eval("PhyQty") %>' runat="server" ></asp:Label>
                </ItemTemplate>   
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="UOM" SortExpression="UOM">
                <ItemTemplate>
                    <%#Eval("UnitOfMeasureByUOM.DefaultLookUpText")%>
                </ItemTemplate>                
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Location" SortExpression="LocationID">
                <ItemTemplate>
                    <%#Eval("LocationByLocationID.DefaultLookUpText")%>
                </ItemTemplate>
              
            </asp:TemplateField>  
            <asp:TemplateField  HeaderText="Warehouse" SortExpression="WarehouseID">
                <ItemTemplate>
                    <%#Eval("WarehouseSupplimentByWarehouseID.DefaultLookUpText")%>
                </ItemTemplate>              
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No Stock Count to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </ContentTemplate>
      <Triggers>
         <asp:AsyncPostBackTrigger ControlID="ddlLocationLocationIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlProductSupplimentProductSupplimentIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
         <asp:AsyncPostBackTrigger ControlID="btnGo" />
     </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:ObjectDataSource ID="objStockCount" runat="server" 
        InsertMethod="InsertStockCount" 
        UpdateMethod="UpdateStockCount" 
        DeleteMethod="DeleteStockCount" 
        SelectMethod="GetStockCounts" 
        SelectCountMethod="GetStockCountsCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.StockCount" >
        <DeleteParameters>
            <asp:Parameter Name="stockCountID" Type="Int64" />
        </DeleteParameters>
        <UpdateParameters>
            <asp:Parameter Name="stockCountID" Type="Int64" />
            <asp:Parameter Name="countDate" Type="DateTime" />
            <asp:Parameter Name="productID" Type="Int64" />
            <asp:Parameter Name="actualQty" Type="Int32" />
            <asp:Parameter Name="phyQty" Type="Int32" />
            <asp:Parameter Name="uOM" Type="Int32" />
            <asp:Parameter Name="locationID" Type="Int64" />
            <asp:Parameter Name="gropuID" Type="String" />
            <asp:Parameter Name="updatedBy" Type="Int32" />
            <asp:Parameter Name="updatedDate" Type="DateTime" />
            <asp:Parameter Name="warehouseID" Type="Int64" />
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