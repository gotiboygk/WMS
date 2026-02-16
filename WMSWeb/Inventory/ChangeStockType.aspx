<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="ChangeStockType.aspx.cs" Inherits="QI.UI.Admin.Admin_Inventory_ReAllocation" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Change Stock Type</div>
    <p>
    </p>
    <table cellpadding="2" cellspacing="0" border="0">
        <tr>
            <td nowrap>
                <asp:Literal runat="server" ID="lblPageSizePicker">Items per page:</asp:Literal>
                <asp:DropDownList ID="ddlItemsPerPage" runat="server" CssClass="xTextBox" AutoPostBack="True"
                    OnSelectedIndexChanged="ddlItemsPerPage_SelectedIndexChanged">
                    <asp:ListItem Value="5">5</asp:ListItem>
                    <asp:ListItem Value="10" Selected="True">10</asp:ListItem>
                    <asp:ListItem Value="25">25</asp:ListItem>
                    <asp:ListItem Value="50">50</asp:ListItem>
                    <asp:ListItem Value="100">100</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                <asp:DropDownList ID="ddlLocationLocationIDList" DataTextField="DefaultLookUpText"
                    DataValueField="LocationID" AutoPostBack="True" EnableViewState="true" runat="server"
                    CssClass="xTextBox" OnSelectedIndexChanged="ddlLocationLocationIDList_SelectedIndexChanged"
                    AppendDataBoundItems="true">
                    <asp:ListItem Value="0">All Location</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server" TargetControlID="ddlLocationLocationIDList" />
                <asp:ObjectDataSource ID="objLocationList" runat="server" SelectMethod="GetLocationsWarehouseID"
                    TypeName="QI.BLL.WMS.Location">
                    <SelectParameters>
                        <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplID" Type="Int64" />
                    </SelectParameters>
                </asp:ObjectDataSource>
            </td>
            <td>
                <asp:DropDownList ID="ddlProductSupplimentProductSupplimentIDList" onchange="flipflop(this.value);"
                    DataTextField="DefaultLookUpText" DataValueField="ProductSupplimentID" AutoPostBack="True"
                    EnableViewState="true" runat="server" CssClass="xTextBox" OnSelectedIndexChanged="ddlProductSupplimentProductSupplimentIDList_SelectedIndexChanged"
                    AppendDataBoundItems="true">
                    <asp:ListItem Value="">All Products(By Name)</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
                    runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />
            </td>
            <td nowrap>
                <asp:DropDownList ID="ddlProductCode" DataTextField="ProductID" DataValueField="ProductSupplimentID"
                    onchange="javascript:flipflop(this.value);setTimeout('__doPostBack(\'ctl00$MainContent$ddlProductSupplimentProductSupplimentIDList\',\'\')', 0)"
                    EnableViewState="true" runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                    <asp:ListItem Value="">All Product(By Code)</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
                <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" SelectMethod="GetProductSuppliments"
                    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>
            </td>
        </tr>
        <tr>
            <td colspan="4">
                <br />
                From Location
                <asp:DropDownList ID="ddlFromLoaction" DataTextField="DefaultLookUpText" DataValueField="LocationID"
                    EnableViewState="true" runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                    <asp:ListItem Value="">From Location</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender5" runat="server" TargetControlID="ddlFromLoaction" />
                <asp:RequiredFieldValidator ValidationGroup="vg1" ID="rfvProductTypeProperty" EnableClientScript="true"
                    SetFocusOnError="true" ControlToValidate="ddlFromLoaction" Display="None" ErrorMessage=" Please Select Start Location"
                    runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProductTypeProperty"
                    TargetControlID="rfvProductTypeProperty" HighlightCssClass="xError" />
                &nbsp; To Location
                <asp:DropDownList ID="ddlToLocation" DataTextField="DefaultLookUpText" DataValueField="LocationID"
                    EnableViewState="true" runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                    <asp:ListItem Value="">To Location</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender6" runat="server" TargetControlID="ddlToLocation" />
                <asp:RequiredFieldValidator ValidationGroup="vg1" ID="RequiredFieldValidator1" EnableClientScript="true"
                    SetFocusOnError="true" ControlToValidate="ddlToLocation" Display="None" ErrorMessage=" Please Select End Location to Search"
                    runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1"
                    TargetControlID="RequiredFieldValidator1" HighlightCssClass="xError" />
                &nbsp;
                <asp:Button ID="btnSearch" ValidationGroup="vg1" CssClass="xTextBox" Text="Search"
                    runat="server" OnClick="btnSearch_Click" />
            </td>
        </tr>
    </table>
    <br />
    <br />
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div id="divPrint">
                <asp:GridView ID="gvwInventory" runat="server" CssClass="grid-view" DataSourceID="objInventory"
                    OnRowCreated="gvwInventory_RowCreated" CellSpacing="1" CellPadding="3" BorderWidth="0px"
                    AutoGenerateColumns="False" DataKeyNames="LMID" OnDataBound="gvwInventory_DataBound"
                    OnRowCommand="gvwInventory_RowCommand" AllowSorting="True" AllowPaging="True"
                    OnRowDataBound="gvwInventory_RowDataBound">
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <input id="chkAll" onclick="CheckAll(this);" type="checkbox" />
                            </HeaderTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <ItemTemplate>
                                <asp:CheckBox onclick="CheckChanged();" ID="chkCheck" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="S.No">
                            <ItemTemplate>
                                <asp:Label ID="lblSNO" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Product Code" SortExpression="ProductSupplimentID">
                            <ItemTemplate>
                                <%#Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Product Name" SortExpression="ProductSupplimentID">
                            <ItemTemplate>
                                <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:DropDownList ID="ddlEditProductSupplimentProductSupplimentIDList" DataSourceID="objProductSupplimentList"
                                    DataTextField="DefaultLookUpText" DataValueField="ProductSupplimentID" EnableViewState="true"
                                    SelectedValue='<%# Bind("ProductSupplimentID") %>' runat="server" CssClass="xTextBox"
                                    AppendDataBoundItems="true">
                                    <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
                                    PromptCssClass="ListSearchExtenderPrompt" QueryTimeout="2000" runat="server"
                                    TargetControlID="ddlEditProductSupplimentProductSupplimentIDList" />
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Qty" SortExpression="Quantity">
                            <ItemTemplate>
                                <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server"></asp:Label>
                                <%#Eval("UnitOfMeasureByUOM.DefaultLookUpText")%>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtQuantity" ReadOnly="false" Text='<%# Bind("Quantity") %>' Columns="6"
                                    Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server" />
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Location" SortExpression="LocationID">
                            <ItemTemplate>
                                <%#Eval("LocationByLocationID.DefaultLookUpText")%>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:DropDownList ID="ddlEditLocationLocationIDList" DataSourceID="objLocationList"
                                    DataTextField="DefaultLookUpText" DataValueField="LocationID" EnableViewState="true"
                                    SelectedValue='<%# Bind("LocationID") %>' runat="server" CssClass="xTextBox"
                                    AppendDataBoundItems="true">
                                    <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="lseLocationLocationIDList" PromptCssClass="ListSearchExtenderPrompt"
                                    QueryTimeout="2000" runat="server" TargetControlID="ddlEditLocationLocationIDList" />
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Batch No">
                            <ItemTemplate>
                                <%#Eval("BatchNo")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Lot No">
                            <ItemTemplate>
                                <%#Eval("LotNo")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Updated Date">
                            <ItemTemplate>
                                <%#Eval("PutawayDate", "{0}")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Stock Type" SortExpression="StockTypeID">
                            <ItemTemplate>
                                <asp:Label ID="lblStockType" runat="server" Text='<%# Eval("StockTypeByStockTypeID.DefaultLookUpText")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="New Stock Type">
                            <ItemTemplate>
                                <asp:DropDownList runat="server" ID="ddlStockType" DataTextField="DefaultLookUpText"
                                    DataValueField="StockTypeId" EnableViewState="true" CssClass="xTextBox" AppendDataBoundItems="true">
                                    <asp:ListItem Value="">Select Here</asp:ListItem>
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <strong>No Inventory to show.</strong></EmptyDataTemplate>
                </asp:GridView>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ddlLocationLocationIDList"></asp:AsyncPostBackTrigger>
            <asp:AsyncPostBackTrigger ControlID="ddlProductSupplimentProductSupplimentIDList">
            </asp:AsyncPostBackTrigger>
            <asp:AsyncPostBackTrigger ControlID="ddlProductCode"></asp:AsyncPostBackTrigger>
            <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage"></asp:AsyncPostBackTrigger>
        </Triggers>
    </asp:UpdatePanel>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="updPnlExtender" runat="server" TargetControlID="updPanel">
        <Animations>
                  <OnUpdating>
                         <Sequence>
                            <ScriptAction Script="parent.GetActionBlockerModelPopupON();" />
                        </Sequence>
                  </OnUpdating>
                  <OnUpdated>
                         <Sequence>
                            <ScriptAction Script="parent.GetActionBlockerModelPopupOFF();" />
                        </Sequence>
                   </OnUpdated>
        </Animations>
    </ajaxToolkit:UpdatePanelAnimationExtender>
    <asp:ObjectDataSource ID="objInventory" runat="server" InsertMethod="InsertInventory"
        UpdateMethod="UpdateInventory" DeleteMethod="DeleteInventory" SelectMethod="GetInventories"
        SelectCountMethod="GetInventoriesCount" OldValuesParameterFormatString="{0}"
        EnablePaging="true" SortParameterName="sortExpression" TypeName="QI.BLL.WMS.Inventory">
        <SelectParameters>
            <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplID" Type="Int64" />
            <asp:Parameter Type="Boolean" Name="CheckOnlyAvailableInventory" DefaultValue="1" />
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
    </asp:ObjectDataSource>
    <br />
    <asp:Button ID="btnCount" Text="Change Stocktype" CausesValidation="true" CssClass="xTextBox"
        runat="server" ToolTip="Changes Stock type" OnClick="btnCount_Click" />

    <script language="javascript" type="text/javascript">
         function flipflop(src)
         {
            document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value= src;
            document.getElementById("ctl00_MainContent_ddlProductCode").value= src;
         }
         
         
function CheckAll( checkAllBox )                     
 {                             
 //var frm = document.forms['aspnetForm'];         
 var ChkState=checkAllBox.checked;

 for(i=0;i< theForm.length;i++)                               
 {                                                                
        e=theForm.elements[i];                                 
       if(e.type=='checkbox' && e.name.indexOf('chkCheck') != -1)
           e.checked= ChkState ;     
                           
  }
                                                             
 }  
 
 function CheckChanged()                                
{                                                                
// var frm = document.forms['aspnetForm'];                             
  var boolAllChecked;                                         
  boolAllChecked=true;
                                   
  for(i=0;i< theForm.length;i++)                               
  {                                                               
   e=theForm.elements[i];                                        
  if ( e.type=='checkbox' && e.name.indexOf('chkCheck') != -1 )
     if(e.checked== false)                               
      {                                                            
        boolAllChecked=false;                              
        break;                                                  
    }                                                            
 }                                                                 

     if( boolAllChecked==false) 
      {     
        document.getElementById("chkAll").checked= false ;                                       
      }
     else 
      {                                                       
        document.getElementById("chkAll").checked= true; 
        
      }                                                      
 }
 
    </script>

</asp:Content>
