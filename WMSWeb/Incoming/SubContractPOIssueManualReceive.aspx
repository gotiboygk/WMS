<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="SubContractPOIssueManualReceive.aspx.cs" Inherits="QI.UI.Admin.Admin_Inventory_SubContractPOManualPickup" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section">
    Manual Picking</div><p></p>
    

  Location <asp:DropDownList ID = "ddlLocationLocationIDList"
                              DataSourceID="objLocationList"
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
            </asp:ObjectDataSource> 
      
      Stock Type  <asp:DropDownList ID = "ddlStockTypeStockTypeIdList"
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


        <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress> 
        
        <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional"><ContentTemplate>
<DIV id="divPrint">

<asp:GridView id="gvwInventory" runat="server" CssClass="grid-view" 
 OnRowCreated="gvwInventory_RowCreated" CellSpacing="1" CellPadding="3" BorderWidth="0px" 
 AutoGenerateColumns="False" DataKeyNames="LMID" OnDataBound="gvwInventory_DataBound" 
 OnRowCommand="gvwInventory_RowCommand" AllowSorting="false" AllowPaging="false" 
        onrowdatabound="gvwInventory_RowDataBound" >
          <Columns>
           <asp:TemplateField  HeaderText="S.No" >
                <ItemTemplate>
                    <%# Container.DataItemIndex + 1 %>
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
            <asp:TemplateField  HeaderText="Available Qty" SortExpression="Quantity" >
                <ItemTemplate>
                    <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server" ></asp:Label>   <%#Eval("UnitOfMeasureByUOM.DefaultLookUpText")%>
                </ItemTemplate>
                
            </asp:TemplateField>          
            
            <asp:TemplateField  HeaderText="Location" SortExpression="LocationID">
                <ItemTemplate>
                    <%#Eval("LocationByLocationID.DefaultLookUpText")%>
                </ItemTemplate>
                
            </asp:TemplateField>
             
            <asp:TemplateField  HeaderText="Pickup Quantity" >
                <ItemTemplate>
                    <asp:TextBox ID="txtQty" Text='<%# Eval("UpdatedBy") %>' CssClass="xTextBox" runat="server" ></asp:TextBox>
                    
                  <asp:RegularExpressionValidator ID="revQuantity" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtQty" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevQuantity" TargetControlID="revQuantity" HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvQuantity" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtQty" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvQuantity" TargetControlID="cvQuantity" HighlightCssClass="xError" />
                      <asp:CompareValidator ID="cvQty" EnableClientScript="true" 
                      SetFocusOnError="true" Display="None" ControlToValidate="txtQty" Operator="LessThanEqual" 
                      Type="Integer" ErrorMessage='<%# String.Format("You can not pick more than {0} Items",Convert.ToInt32(Eval("Quantity"))) %>' runat="server" valuetocompare='<%# String.Format("{0}",Convert.ToInt32(Eval("Quantity"))) %>' />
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
      
       <asp:Button  ID="btnConfirm" CommandName="EditPicking" 
        Text="Confirm Manual Picking" runat="server" CssClass="xTextBox" 
        onclick="btnConfirm_Click" />
                             &nbsp;
                             <asp:Button  ID="btnCancel" 
        CommandName="CancelPicking" Text="Cancel Manual Picking" runat="server" 
        CssClass="xTextBox" onclick="btnCancel_Click" />
</ContentTemplate>
<Triggers>
         <asp:AsyncPostBackTrigger ControlID="ddlLocationLocationIDList" />
         <asp:AsyncPostBackTrigger ControlID="ddlStockTypeStockTypeIdList" />
</Triggers>
</asp:UpdatePanel>
<script language="javascript" type="text/javascript">
    function CallChildAction(src) {
        parent.CallChildAction(src, 'Refresh');
        parent.CloseParentModelPopup();
    }
</script>
<br />


</asp:Content>