<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="WMSSO.aspx.cs" Inherits="QI.UI.Admin.Admin_WMS_SO" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server"><div class="Section">New SO (stock transfer out)</div><table cellpadding="0" cellspacing="0" border="0" width="100%"><tr valign="top"><td >Stock Transfer Date </td><td><asp:TextBox ID="txtOrderDate" runat="server" Columns="10" CssClass="xTextBox" /> <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" /> <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtOrderDate" PopupButtonID="imgOrderDate" /> <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtOrderDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate" HighlightCssClass="xError" /> <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtOrderDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate" HighlightCssClass="xError" /> <asp:RequiredFieldValidator ID="rfvDate" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtOrderDate" Display="None" ErrorMessage=" Please Enter Transfer Date" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvDate" TargetControlID="rfvDate" HighlightCssClass="xError" /> </td><td>Transfer to </td><td>

<asp:DropDownList ID="ddlWarehouses"
          DataSourceID="objWarehouseSupplimentList"
          DataTextField="DefaultLookUpText"
          DataValueField="WarehouseSupplID"
          EnableViewState="true" 
          runat="server" 
          CssClass="xTextBox"
          TabIndex="0"                    
          AppendDataBoundItems="true" > 
          <asp:ListItem Value="">Select Warehouse</asp:ListItem>
         </asp:DropDownList> <asp:RequiredFieldValidator ID="rfvWarehouse" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="ddlWarehouses" Display="None"  ErrorMessage=" Please Select Receiving party/Warehouse" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWarehouse"  TargetControlID="rfvWarehouse" HighlightCssClass="xError" /> <ajaxToolkit:ListSearchExtender ID="lseWarehouseSupplimentWarehouseSupplimentIDList" 
          PromptCssClass="ListSearchExtenderPrompt" 
          QueryTimeout="2000"
          runat="server" 
          TargetControlID="ddlWarehouses" /> <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" 
            SelectMethod="GetWarehouseSuppliments"
            TypeName="QI.BLL.WMS.WarehouseSuppliment">
            </asp:ObjectDataSource> </td></tr><tr><td >Document Ref. </td><td >
            <asp:TextBox id="txtDocumentReference" ReadOnly="false" Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/> <asp:RegularExpressionValidator ID="revDocumentReference" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtDocumentReference" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDocumentReference" TargetControlID="revDocumentReference" HighlightCssClass="xError" /> <asp:CompareValidator ID="cvDocumentReference" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDocumentReference"  Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDocumentReference" TargetControlID="cvDocumentReference" HighlightCssClass="xError" /> </td><td>Country </td><td>
            <asp:DropDownList ID = "ddlCountry"
                      DataSourceID="objCountry"
                      DataTextField="CountryName"
                      DataValueField="CountryCode"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                     AppendDataBoundItems="true" >
                      <asp:ListItem Value="">Select Country</asp:ListItem>
    </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server" TargetControlID="ddlCountry" /> 
    <asp:ObjectDataSource ID="objCountry" runat="server" 
    SelectMethod="GetValidCountries"
    TypeName="QI.BLL.Inventory.ValidCountry"></asp:ObjectDataSource> 
    <asp:RequiredFieldValidator ID="rfvCountry" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="ddlCountry" Display="None"  ErrorMessage=" Please Select Country" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvCountry"  TargetControlID="rfvCountry" HighlightCssClass="xError" /> </td></tr></table><br /><table cellpadding="0" cellspacing="0" border="0" width="100%"><tr><td width="70px">Product &nbsp; </td><td>
    
    <asp:DropDownList ID = "ddlProductName"
                      onchange="flipflop(this.value);" 
                      DataTextField="DefaultLookUpText"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true"
                      AppendDataBoundItems="true"
                      runat="server"
                      CssClass="xTextBox">
                      <asp:ListItem Value="">Search Products(By Name)</asp:ListItem>
    </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList" runat="server" TargetControlID="ddlProductName" /> <asp:DropDownList ID = "ddlProductCode" onchange="flipflop(this.value);"
                      DataTextField="ProductID"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true"
                      AppendDataBoundItems="true"
                      runat="server"
                      CssClass="xTextBox" >
                      <asp:ListItem Value="">Search By Code</asp:ListItem>
    </asp:DropDownList>
     <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
       <asp:RequiredFieldValidator ValidationGroup="vg1"  id="rfvProduct" runat="server" ErrorMessage="Please select product." 
    Display="None" ControlToValidate="ddlProductCode" SetFocusOnError="true" EnableClientScript="true">  </asp:RequiredFieldValidator> 
    <ajaxToolkit:ValidatorCalloutExtender id="vrfvProduct" runat="server" 
    TargetControlID="rfvProduct" HighlightCssClass="xError"></ajaxToolkit:ValidatorCalloutExtender> 
     
      &nbsp; Quantity &nbsp; 
      <asp:TextBox ID="txtComboQty" Width="55px" Text="" CssClass="xTextBox"  runat="server" ></asp:TextBox> 
      <asp:RegularExpressionValidator ValidationGroup="vg1"  ID="revComboQty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" 
          ControlToValidate="txtComboQty" Display="None"  ErrorMessage=" Field is greater than 10 characters" runat="server" />
      <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevComboQty" TargetControlID="revComboQty" HighlightCssClass="xError" /> 
      <asp:CompareValidator ValidationGroup="vg1"  ID="cvComboQty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtComboQty" 
      Operator="DataTypeCheck"  Type="Integer" ErrorMessage=" Please enter a valid Numerical Value" runat="server" />
       <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvComboQty" TargetControlID="cvComboQty"  HighlightCssClass="xError" />
        <asp:RequiredFieldValidator ValidationGroup="vg1"  id="rfvComboQty" runat="server" ErrorMessage="Please enter quantity." 
    Display="None" ControlToValidate="txtComboQty" SetFocusOnError="true" EnableClientScript="true">  </asp:RequiredFieldValidator> 
    <ajaxToolkit:ValidatorCalloutExtender id="vrfvComboQty" runat="server" 
    TargetControlID="rfvComboQty" HighlightCssClass="xError"></ajaxToolkit:ValidatorCalloutExtender> 
    <asp:Button id="btnAdd2List" Text="Add to SO"  CausesValidation="true" ValidationGroup="vg1"  CssClass="xTextBox" runat="server" OnClick="btnAdd_Click" /> <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
    SelectMethod="GetProductSuppliments"
    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource> <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
    <ProgressTemplate>
        <img border="0" src="../Images/Global/ProgressIndicator.gif" />
    </ProgressTemplate>
</asp:UpdateProgress> </td></tr><tr><td colspan="2">&nbsp </td></tr></table><asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional"><ContentTemplate>
<asp:Label id="lblMsg" runat="server" ForeColor="Red"></asp:Label> <TABLE cellSpacing=0 cellPadding=0 width="100%" border=0><TBODY><TR><TD colSpan=2><BR /><asp:GridView id="gvwInventoryCombo" runat="server" CssClass="grid-view" OnDataBound="gvwOrderLine_DataBound" OnRowCommand="gvwOrderLine_RowCommand" OnRowCreated="gvwOrderLine_RowCreated" CellSpacing="1" CellPadding="3" BorderWidth="0px" AutoGenerateColumns="False" OnSelectedIndexChanged="gvwInventoryCombo_SelectedIndexChanged">
                      <Columns>
                       <asp:TemplateField HeaderText="Actions" >
                        <ItemTemplate>
                            <asp:Button ID="btnSelect"  CausesValidation="false"   ToolTip="Remove from the SO line" CommandName="Select" Text="Remove" CssClass="xTextBox" runat="server" />                           
                        </ItemTemplate>
                     </asp:TemplateField>        
                      <asp:TemplateField  HeaderText="SNo" >
                        <ItemTemplate>
                          <%#  Container.DataItemIndex + 1 %>
                        </ItemTemplate>
                      </asp:TemplateField>  
                      <asp:TemplateField  HeaderText="Product" >
                            <ItemTemplate>
                                <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');" >
                                   <%# Eval("ProductSupplimentBySubProductSupplimentID.ProductName").ToString() + " (" + Eval("ProductSupplimentBySubProductSupplimentID.ProductID").ToString() + " )"%>
                                 </a>                                
                            </ItemTemplate>
                       </asp:TemplateField>                       
                        <asp:TemplateField  HeaderText="Qty" >
                            <ItemTemplate>
                               <%# Eval("SubQuantity")%>
                            </ItemTemplate>                     
                        </asp:TemplateField>  
                        <asp:TemplateField  HeaderText="UOM" >
                            <ItemTemplate>
                               <%# Eval("UnitOfMeasureBySUOM.DefaultLookUpText")%>
                            </ItemTemplate>                     
                        </asp:TemplateField>  
                      </Columns>
                      <EmptyDataTemplate><strong>No Products added to the SO.</strong></EmptyDataTemplate>
                  </asp:GridView> <BR /></TD></TR></TBODY></TABLE>
</ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID="btnAdd2List"></asp:AsyncPostBackTrigger>
</Triggers>
</asp:UpdatePanel> <br /><asp:Button id="btnSave" Text="Save SO" CausesValidation="true" CssClass="xTextBox" runat="server" 
     OnClick="btnSave_Click" />
     <br />
    
<script language="javascript" type="text/javascript">
 function flipflop(src)
 {
    //document.getElementById("ctl00_MainContent_txtComboQty").value = "1";
    document.getElementById("ctl00_MainContent_ddlProductCode").value= src;
    document.getElementById("ctl00_MainContent_ddlProductName").value= src;
 }
 
  function flipflop1(src)
 {
    document.getElementById("ctl00_MainContent_ddlProductCode1").value= src;
    document.getElementById("ctl00_MainContent_ddlProductName1").value= src;
 } 
 
</script>
 
 
</asp:Content>