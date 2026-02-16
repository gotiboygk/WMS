<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="ReAllocation.aspx.cs" Inherits="QI.UI.Admin.Admin_Inventory_ReAllocation" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section">Stock Relocation</div><p></p><table cellpadding="2" cellspacing="0" border="0" ><tr><td nowrap ><asp:Literal runat="server" ID="lblPageSizePicker">Items per page:</asp:Literal> <asp:DropDownList ID="ddlItemsPerPage" runat="server" CssClass="xTextBox" AutoPostBack="True"
           OnSelectedIndexChanged="ddlItemsPerPage_SelectedIndexChanged">
           <asp:ListItem Value="5">5</asp:ListItem>
           <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
           <asp:ListItem Value="25">25</asp:ListItem>
           <asp:ListItem Value="50">50</asp:ListItem>
           <asp:ListItem Value="100">100</asp:ListItem>
        </asp:DropDownList> </td><td>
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
            </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server"
              TargetControlID="ddlLocationLocationIDList" /> <asp:ObjectDataSource ID="objLocationList" runat="server" 
            SelectMethod="GetLocationsWarehouseID"
            TypeName="QI.BLL.WMS.Location">
            <SelectParameters>
              <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplID" Type="Int64" />
            </SelectParameters>
            </asp:ObjectDataSource> </td><td>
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
            </asp:DropDownList> 
            <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList" runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" /> </td><td nowrap >
            <asp:DropDownList ID = "ddlProductCode"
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
        TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>
         </td></tr><tr><td colspan="4"><br />From Location <asp:DropDownList ID = "ddlFromLoaction"
                          DataTextField="DefaultLookUpText"
                          DataValueField="LocationID"
                          EnableViewState="true"
                          runat="server"
                          CssClass="xTextBox"
                          AppendDataBoundItems="true" >
                          <asp:ListItem Value="">From Location</asp:ListItem>
        </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="ListSearchExtender5" runat="server" 
        TargetControlID="ddlFromLoaction" />
         <asp:RequiredFieldValidator  ValidationGroup="vg1"  ID="rfvProductTypeProperty" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="ddlFromLoaction" Display="None" ErrorMessage=" Please Select Start Location" runat="server" /> 
         <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProductTypeProperty" TargetControlID="rfvProductTypeProperty" HighlightCssClass="xError" /> &nbsp; To Location <asp:DropDownList ID = "ddlToLocation"
                          DataTextField="DefaultLookUpText"
                          DataValueField="LocationID"
                          EnableViewState="true"
                          runat="server"
                          CssClass="xTextBox"
                          AppendDataBoundItems="true" >
                          <asp:ListItem Value="">To Location</asp:ListItem>
        </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="ListSearchExtender6" runat="server" 
        TargetControlID="ddlToLocation" /> 
        <asp:RequiredFieldValidator  ValidationGroup="vg1"  ID="RequiredFieldValidator1" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="ddlToLocation" Display="None" ErrorMessage=" Please Select End Location to Search" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1" TargetControlID="RequiredFieldValidator1" HighlightCssClass="xError" /> 
        &nbsp; <asp:Button ID="btnSearch" ValidationGroup="vg1" CssClass="xTextBox" Text="Search" runat="server" onclick="btnSearch_Click" />
        &nbsp; <asp:Button ID="btnAll"  CssClass="xTextBox" Text="Search ALL" runat="server" onclick="btnAll_Click" />
        <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress> 
         </td></tr></table><br /><br />
        <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional"><ContentTemplate>
<DIV id="divPrint">

<asp:GridView id="gvwInventory" runat="server" CssClass="grid-view"  OnRowCreated="gvwInventory_RowCreated" CellSpacing="1" CellPadding="3" BorderWidth="0px" AutoGenerateColumns="False" DataKeyNames="LMID" OnDataBound="gvwInventory_DataBound" OnRowCommand="gvwInventory_RowCommand" AllowSorting="True" AllowPaging="True" OnRowDataBound="gvwInventory_RowDataBound">
          <Columns>
           <asp:TemplateField  HeaderText="S.No" >
                <ItemTemplate>
                   <asp:Label ID="lblSNO" runat="server" ></asp:Label>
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
                    <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:TextBox id="txtQuantity" ReadOnly="false" Text='<%# Bind("Quantity") %>' Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>
                    
                </EditItemTemplate>
            </asp:TemplateField>          
            <asp:TemplateField  HeaderText="UOM" SortExpression="UOM">
                <ItemTemplate>
                    <%#Eval("UnitOfMeasureByUOM.DefaultLookUpText")%>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlEditUnitOfMeasureUOMList"
                      DataSourceID="objUnitOfMeasureList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="UOMID"
                      EnableViewState="true" 
                      SelectedValue='<%# Bind("UOM") %>'
                      runat="server" 
                      CssClass="xTextBox"
                      AppendDataBoundItems="true"> 
                      <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                    </asp:DropDownList>
                    <ajaxToolkit:ListSearchExtender ID="lseUnitOfMeasureUOMList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlEditUnitOfMeasureUOMList" />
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
            <asp:TemplateField HeaderText="Updated Date" >
             <ItemTemplate>
                 <%#Eval("PutawayDate", "{0}")%>
             </ItemTemplate>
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
            
              <asp:TemplateField  HeaderText="Target Location" >
                <ItemTemplate>
                 <asp:DropDownList ID = "ddlNewLocation"
                      DataTextField="DefaultLookUpText"
                      DataValueField="LocationID"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="">Target Location</asp:ListItem>
                </asp:DropDownList>
                 <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server"
                  TargetControlID="ddlNewLocation" />   
                </ItemTemplate>
             </asp:TemplateField>
                         
            <asp:TemplateField  HeaderText="Quantity" >
                <ItemTemplate>
                    <asp:TextBox ID="txtQty" CssClass="xTextBox" runat="server" ></asp:TextBox>
                    
                  <asp:RegularExpressionValidator ID="revQuantity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtQty" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevQuantity" TargetControlID="revQuantity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvQuantity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtQty" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvQuantity" TargetControlID="cvQuantity" HighlightCssClass="xError" />
                      <asp:CompareValidator ID="cvQty" EnableClientScript="true" 
                      SetFocusOnError="true" Display="None" ControlToValidate="txtQty" Operator="LessThanEqual" 
                      Type="Integer" ErrorMessage='<%# String.Format("You can not relocate more than {0} Items",Convert.ToInt32(Eval("Quantity"))) %>' runat="server" valuetocompare='<%# String.Format("{0}",Convert.ToInt32(Eval("Quantity"))) %>' />
                       <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvQty" TargetControlID="cvQty" HighlightCssClass="xError" />
                       
                     <asp:CompareValidator ID="cvAboveZero" EnableClientScript="true" 
                      SetFocusOnError="true" Display="None" ControlToValidate="txtQty" Operator="GreaterThanEqual" 
                      Type="Integer" ErrorMessage="You can not relocate less than 1 unit of stock." runat="server" valuetocompare="1" />
                      <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAboveZero" TargetControlID="cvAboveZero" HighlightCssClass="xError" />                                           
                   

                </ItemTemplate>               
            </asp:TemplateField>            
          </Columns>
          <EmptyDataTemplate><strong>No Inventory to show.</strong></EmptyDataTemplate>
      </asp:GridView> </DIV>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="ddlLocationLocationIDList"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="ddlProductSupplimentProductSupplimentIDList"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="ddlProductCode"></asp:AsyncPostBackTrigger>
<asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel>
 <asp:ObjectDataSource ID="objInventory" runat="server" 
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
    </asp:ObjectDataSource> <br />
    <asp:Button id="btnCount" Text="Relocate" CausesValidation="true" CssClass="xTextBox" runat="server" 
    ToolTip="Re-Allocate The Stock" onclick="btnCount_Click"  /> <br /><br /><strong>Relocated Products : </strong>
    <asp:GridView ID="gvwProductTransaction" runat="server" DataKeyNames="TransactionID" 
          AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view"
          OnRowCreated="gvwInventory_RowCreated" onrowdatabound="gvwProductTransaction_RowDataBound"  >
          <Columns>       
             <asp:TemplateField HeaderText = "Trans No." >
               <ItemTemplate>
                 <%# Eval("TransactionNo") %>
               </ItemTemplate>
             </asp:TemplateField>
             <asp:TemplateField  HeaderText="Trans Date" SortExpression="TransactionDate" >
                <ItemTemplate>
                    <asp:Label ID="lblTransactionDate" Text='<%# Eval("TransactionDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>              
            </asp:TemplateField>              
            <asp:TemplateField  HeaderText="Product" SortExpression="LMID">
                <ItemTemplate>
                    <%#Eval("InventoryByLMID.DefaultLookUpText")%>
                </ItemTemplate>              
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Quantity" SortExpression="Quantity" >
                <ItemTemplate>
                    <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>          
            <asp:TemplateField  HeaderText="From Location" SortExpression="FromLocation">
                <ItemTemplate>
                    <%#Eval("LocationByFromLocation.DefaultLookUpText")%>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Target Location" SortExpression="ToLocation">
                <ItemTemplate>
                    <%#Eval("LocationByToLocation.DefaultLookUpText")%>
                </ItemTemplate>                
            </asp:TemplateField>                  
          </Columns>
          <EmptyDataTemplate><strong>No relocation taken place.</strong></EmptyDataTemplate>
      </asp:GridView>
      
      <script language="javascript" type="text/javascript">
         function flipflop(src)
         {
            document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value= src;
            document.getElementById("ctl00_MainContent_ddlProductCode").value= src;
         }
     </script>
</asp:Content>