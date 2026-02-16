<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="QI.UI.Admin.Admin_Inventory_Default" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section">Stock Count</div><p></p>
<script language="javascript">
		 function AddTHEAD(){
		     var table = document.getElementById("ctl00_MainContent_gvwInventory"); 
		     if(table != null)  {
		         var head = document.createElement("THEAD");
		         head.style.display = "table-header-group";
		         head.appendChild(table.rows[0]);
		         table.insertBefore(head, table.childNodes[0]); 
		       }
		    }
		    
		    window.onload = function() { AddTHEAD()};
		</script>
<table cellpadding="2" cellspacing="0" border="0" id="tblHide"><tr><td nowrap ><asp:Literal runat="server" ID="lblPageSizePicker">Items per page:</asp:Literal> <asp:DropDownList ID="ddlItemsPerPage" runat="server" CssClass="xTextBox" AutoPostBack="True"
           OnSelectedIndexChanged="ddlItemsPerPage_SelectedIndexChanged">
           <asp:ListItem Value="5">5</asp:ListItem>
           <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
           <asp:ListItem Value="25">25</asp:ListItem>
           <asp:ListItem Value="50">50</asp:ListItem>
           <asp:ListItem Value="100">100</asp:ListItem>
        </asp:DropDownList> </td><td nowrap ><asp:DropDownList ID = "ddlLocationLocationIDList"
                          DataTextField="DefaultLookUpText"
                          DataValueField="LocationID"
                          AutoPostBack="True"
                          EnableViewState="true"
                          runat="server"
                          CssClass="xTextBox"
                          OnSelectedIndexChanged="ddlLocationLocationIDList_SelectedIndexChanged"
                          AppendDataBoundItems="true" >
                          <asp:ListItem Value="0">All Location</asp:ListItem>
        </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="lseLocationLocationIDList" runat="server" TargetControlID="ddlLocationLocationIDList" /> <asp:ObjectDataSource ID="objLocationList" runat="server" 
        SelectMethod="GetLocationsWarehouseID"
        TypeName="QI.BLL.WMS.Location">
        <SelectParameters>
          <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplID" Type="Int64" />
        </SelectParameters>
        </asp:ObjectDataSource> </td><td nowrap >
        <asp:DropDownList ID = "ddlProductSupplimentProductSupplimentIDList"
                              onchange="flipflop(this.value);"
                              DataTextField="DefaultLookUpText"
                              DataValueField="ProductSupplimentID"
                              AutoPostBack="True"
                              EnableViewState="true"
                              runat="server"
                              CssClass="xTextBox"
                              OnSelectedIndexChanged="ddlProductSupplimentProductSupplimentIDList_SelectedIndexChanged"
                              AppendDataBoundItems="true" >
                              <asp:ListItem Value="">All Products(By Name)</asp:ListItem>
            </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList" runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" /> </td><td nowrap ><asp:DropDownList ID = "ddlProductCode"
                          DataTextField="ProductID"
                          DataValueField="ProductSupplimentID"
                          onchange="javascript:flipflop(this.value);setTimeout('__doPostBack(\'ctl00$MainContent$ddlProductSupplimentProductSupplimentIDList\',\'\')', 0)" 
                          EnableViewState="true"
                          runat="server"
                          CssClass="xTextBox"
                          AppendDataBoundItems="true" >
                          <asp:ListItem Value="">All Product(By Code)</asp:ListItem>
        </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" /> <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
        SelectMethod="GetProductSuppliments"
        TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource> </td></tr><tr><td colspan="4">
            <br />
            From Location <asp:DropDownList ID = "ddlFromLoaction"
                          DataTextField="DefaultLookUpText"
                          DataValueField="LocationID"
                          EnableViewState="true"
                          runat="server"
                          CssClass="xTextBox"
                          AppendDataBoundItems="true" >
                          <asp:ListItem Value="">From Location</asp:ListItem>
        </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" 
        TargetControlID="ddlFromLoaction" /> <asp:RequiredFieldValidator  ValidationGroup="vg1"  ID="rfvProductTypeProperty" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="ddlFromLoaction" Display="None" ErrorMessage=" Please Select Start Location" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProductTypeProperty" TargetControlID="rfvProductTypeProperty" HighlightCssClass="xError" /> &nbsp; To Location <asp:DropDownList ID = "ddlToLocation"
                          DataTextField="DefaultLookUpText"
                          DataValueField="LocationID"
                          EnableViewState="true"
                          runat="server"
                          CssClass="xTextBox"
                          AppendDataBoundItems="true" >
                          <asp:ListItem Value="">To Location</asp:ListItem>
        </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server" 
        TargetControlID="ddlToLocation" />
         <asp:RequiredFieldValidator  ValidationGroup="vg1"  ID="RequiredFieldValidator1" EnableClientScript="true" 
         SetFocusOnError="true" ControlToValidate="ddlToLocation" Display="None" 
         ErrorMessage=" Please Select End Location to Search" runat="server" /> 
         <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1" 
         TargetControlID="RequiredFieldValidator1" HighlightCssClass="xError" /> &nbsp; 
         <asp:Button ID="btnSearch" ValidationGroup="vg1" CssClass="xTextBox" Text="Search" runat="server" 
         onclick="btnSearch_Click" /> </td></tr></table><br /><br />
         <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
      <div id="divPrint">
      <asp:GridView ID="gvwInventory" runat="server" DataKeyNames="productSupplimentID,UOM,LocationID" 
          AutoGenerateColumns="False" DataSourceID="objInventory" AllowPaging="True" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwInventory_RowCreated" 
          OnRowCommand="gvwInventory_RowCommand"
          OnDataBound="gvwInventory_DataBound" >
          <Columns>
           <asp:TemplateField  HeaderText="S.No" >
                <ItemTemplate>
                   <%#Container.DataItemIndex+1 %>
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
            </asp:TemplateField>
            <asp:TemplateField Visible="False" HeaderText="Qty" SortExpression="Quantity" >
                <ItemTemplate>
                    <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  Visible="False"  HeaderText="Res. Qty" SortExpression="ReservedQuantity" >
                <ItemTemplate>
                    <asp:Label ID="lblReservedQuantity" Text='<%# Eval("ReservedQuantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
             <asp:TemplateField  Visible="False" HeaderText="Total Qty" SortExpression="ReservedQuantity" >
                <ItemTemplate>
                <asp:Label ID="lblTotalQuantity" Text='<%# Eval("TotalQuantity") %>' runat="server" ></asp:Label>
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
            <asp:TemplateField  HeaderText="Physical Qty" >
                <ItemTemplate>
                    <asp:TextBox ID="txtQty" CssClass="xTextBox" runat="server" ></asp:TextBox>
                    <asp:RegularExpressionValidator ID="revFactor2" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtQty" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevFactor2" TargetControlID="revFactor2" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvFactor2" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtQty" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Numeric Value" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvFactor2" TargetControlID="cvFactor2" HighlightCssClass="xError" />
                </ItemTemplate>               
            </asp:TemplateField>            
          </Columns>
          <EmptyDataTemplate><strong>No Inventory to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      </div>
      </ContentTemplate>
      <Triggers>
         <asp:AsyncPostBackTrigger ControlID="ddlLocationLocationIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlProductSupplimentProductSupplimentIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlProductCode" />
         <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
     </Triggers>
    </asp:UpdatePanel> <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress> <asp:ObjectDataSource ID="objInventory" runat="server" 
        InsertMethod="InsertInventory" 
        UpdateMethod="UpdateInventory" 
        DeleteMethod="DeleteInventory" 
        SelectMethod="GetInventories" 
        SelectCountMethod="GetInventoriesCount" 
        OldValuesParameterFormatString="{0}" 
        EnablePaging="true" 
        SortParameterName="sortExpression" 
        TypeName="QI.BLL.WMS.Inventory" >
        
        <SelectParameters>
          <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplID" Type="Int64" />
          <asp:Parameter Type="Boolean" Name="CheckOnlyAvailableInventory"  DefaultValue="1"/>
        </SelectParameters>
    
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
    </asp:ObjectDataSource> <br /><div id="divNonprint"><asp:Button ID="btnPrint" OnClientClick="javascript:printme();return false;"  ToolTip="Print"  Text="Print" CssClass="xTextBox" runat="server"/>&nbsp;
<script language="javascript" type="text/javascript">
 
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   document.getElementById("tblHide").style.display="none";
   
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   document.getElementById("tblHide").style.display="inline";
   return false;
 }
 </script>
 <asp:Button id="btnExport" Text="Export To Excel" CausesValidation="false" CssClass="xTextBox" runat="server" 
     ToolTip="Export  to Excel" onclick="btnExport_Click"  />&nbsp; <asp:Button id="btnCount" Text="Record Stock Count" CausesValidation="True" CssClass="xTextBox" runat="server" ToolTip="Record Stock Count" onclick="btnCount_Click"  /> </div>
<script language="javascript" type="text/javascript">
         function flipflop(src)
         {
            document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value= src;
            document.getElementById("ctl00_MainContent_ddlProductCode").value= src;
         }
     </script>
</asp:Content>