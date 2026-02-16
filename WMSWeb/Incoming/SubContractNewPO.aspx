<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="SubContractNewPO.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_SubContract_PO_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
    <div class="Section1">Sub Contract New PO</div>
    <p></p>
   <table cellpadding="0" cellspacing="0" border="0" width="100%"><tr valign="top">
    <td >PO Date </td>
    <td>
     <asp:TextBox ID="txtOrderDate" runat="server" Columns="10" CssClass="xTextBox" />
     <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
     <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtOrderDate" PopupButtonID="imgOrderDate" /> 
     <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtOrderDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> 
     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate" HighlightCssClass="xError" /> <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtOrderDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date" runat="server" /> 
     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate" HighlightCssClass="xError" /> <asp:RequiredFieldValidator ID="rfvDate" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtOrderDate" Display="None" ErrorMessage=" Please Enter PO Date" runat="server" /> 
     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvDate" TargetControlID="rfvDate" HighlightCssClass="xError" /> 
   </td>
   <td>
    Supplier
   </td>
   <td>
     <asp:DropDownList ID = "ddlSuppliers"
                      DataSourceID="objSupplierList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="SupplierID"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="">Select Supplier</asp:ListItem>
    </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" 
     TargetControlID="ddlSuppliers" />
      <asp:RequiredFieldValidator id="rfvSuppliers" runat="server" ErrorMessage="Please Select a Supplier" 
    Display="None" ControlToValidate="ddlSuppliers" SetFocusOnError="true" EnableClientScript="true">
    </asp:RequiredFieldValidator> <ajaxToolkit:ValidatorCalloutExtender id="vrfvProducts" runat="server" 
    TargetControlID="rfvSuppliers" HighlightCssClass="xError">
    </ajaxToolkit:ValidatorCalloutExtender>
     <asp:ObjectDataSource ID="objSupplierList" runat="server" 
    SelectMethod="GetSuppliers"
    TypeName="QI.BLL.Inventory.Supplier">
    </asp:ObjectDataSource>
   </td>
</tr>
<tr>
   <td >Document Ref. </td>
   <td ><asp:TextBox id="txtDocumentReference" ReadOnly="false" Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/> 
        <asp:RegularExpressionValidator ID="revDocumentReference" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtDocumentReference" Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" /> 
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDocumentReference" TargetControlID="revDocumentReference" HighlightCssClass="xError" /> 
        <asp:CompareValidator ID="cvDocumentReference" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtDocumentReference"  Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String" runat="server" /> 
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDocumentReference" TargetControlID="cvDocumentReference" HighlightCssClass="xError" /> 
   </td>
    <td>Airway Bill No.</td>
    <td><asp:TextBox id="txtForwardOrderRef" ReadOnly="false"  Columns="25" Rows="2" TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server"/> 
        <asp:RegularExpressionValidator ID="revForwardOrderRef" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,30}$" ControlToValidate="txtForwardOrderRef"   Display="None" ErrorMessage=" Field is greater than 30 characters" runat="server" /> 
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevForwardOrderRef"  TargetControlID="revForwardOrderRef" HighlightCssClass="xError" /> 
        <asp:CompareValidator ID="cvForwardOrderRef" EnableClientScript="true" SetFocusOnError="true"  Display="None" ControlToValidate="txtForwardOrderRef" Operator="DataTypeCheck" Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" /> 
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvForwardOrderRef" TargetControlID="cvForwardOrderRef" HighlightCssClass="xError" /> 
   </td>
 </tr>
</table>
     <br />
     <br /> 
      <asp:Button ID="btnAdd" OnClientClick="javascript:parent.GetParentModelPopup1('Add PO item','<iframe src=\'Incoming/SubContractNewPOLine.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Add A PO item\' ></iframe>'); return false;"   runat="server" CausesValidation="false" CssClass="xTextBox" Text="Add a Product to PO" />
      <asp:Label runat="server" ID="lblMsg" ForeColor="Red" ></asp:Label>
     <br />   
     <br />
     <!-- Here is the Grid -->
        <div id="dlg" class="dialog" style="width: 100%">
          <div class="body">
               <div class="content">
                            <asp:Panel CssClass="grid" ID="pnlCust" runat="server">
                                 <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:GridView Width="100%" AllowPaging="False" ID="gvwCombo" AutoGenerateColumns="False"
                                            runat="server" ShowHeader="False" OnRowDataBound="gvwCombo_RowDataBind"
                                            onselectedindexchanged="gvwCombo_SelectedIndexChanged" >
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Panel CssClass="group" ID="pnlCustomer" runat="server">
                                                             <asp:Image ID="imgCollapsible" CssClass="first" ImageUrl="~/Includes/Assets/img/plus.png"
                                                                Style="margin-right: 5px;" runat="server" />
                                                                <span style="padding-bottom:3px;">
                                                                  <asp:Button ID="btnDelete"  OnClientClick="return window.confirm('Are you sure you want to delete the specified Item from PO line items?');" CommandName="Select" Text="Delete" CssClass="xTextBox" runat="server" />&nbsp;
                                                                  <asp:Button ID="btnEdit"   OnClientClick='<%# GetjScript(Container.DataItemIndex) %>'  Text="Edit" CssClass="xTextBox" runat="server" />&nbsp;
                                                                </span>
                                                                 <span class="header">
                                                                           <%#Eval("DefaultLookUpText") %>
                                                                            :
                                                                            <%#Eval("Qty")%>                                        
                                                                  </span>  
                                                                  <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductID") %>');" >
                                                                    (Inventory Details)
                                                                  </a>                                                                  
                                                        </asp:Panel>
                                                        <asp:Panel Style="margin-left: 20px; margin-right: 20px; padding-top:3px; " ID="pnlOrders" runat="server">
                                                            <asp:GridView AutoGenerateColumns="false" CssClass="grid" ID="gvwComponent" 
                                                                runat="server" ShowHeader="true" EnableViewState="false" OnRowDataBound="gvwComponent_RowDataBind">
                                                                <RowStyle CssClass="row" />
                                                                <AlternatingRowStyle CssClass="altrow" />
                                                                <Columns>                                                                    
                                                                     <asp:TemplateField ItemStyle-CssClass="rownum">
                                                                        <ItemTemplate>
                                                                            <%# Container.DataItemIndex + 1 %>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                      <asp:TemplateField  HeaderText="Sub Product" SortExpression="SubProdCode" >
                                                                            <ItemTemplate>
                                                                               <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductID") %>');" >
                                                                                   <%# Eval("DefaultLookUpText")  %>
                                                                               </a> 
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>                                                                       
                                                                        <asp:TemplateField  HeaderText="Qty Per each Combo" SortExpression="Quantity" >
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="txtQuantity" Text='<%# Eval("Qty") %>' runat="server" ></asp:Label>                           
                                                                            </ItemTemplate>                     
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField Visible="false"  HeaderText="Alt. Product">
                                                                            <ItemTemplate>
                                                                               <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("AltProductID") %>');" >
                                                                                   <%# Eval("ProductSupplimentByAltProductID.DefaultLookUpText")%>
                                                                               </a> 
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>                                                                       
                                                                        <asp:TemplateField  Visible="false" HeaderText="Qty Per Alt. Product">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="txtAltQty" Text='<%# Eval("AltQty") %>' runat="server" ></asp:Label>                           
                                                                            </ItemTemplate>                     
                                                                        </asp:TemplateField>
                                                                         <asp:TemplateField  HeaderText="Total Units" >
                                                                            <ItemTemplate>
                                                                                
                                                                            </ItemTemplate>                     
                                                                        </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </asp:Panel>
                                                        <ajaxToolkit:CollapsiblePanelExtender ID="cpe" runat="Server" TargetControlID="pnlOrders"
                                                            CollapsedSize="0" Collapsed="True" ExpandControlID="pnlCustomer" CollapseControlID="pnlCustomer"
                                                            AutoCollapse="False" AutoExpand="False" ScrollContents="false" ImageControlID="imgCollapsible"
                                                            ExpandedImage="~/Includes/Assets/img/minus.png" CollapsedImage="~/Includes/Assets/img/plus.png"
                                                            ExpandDirection="Vertical" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>                                        
                                    </ContentTemplate> 
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnRefresh" />
                                     </Triggers>
                                </asp:UpdatePanel>
                            </asp:Panel>
                             <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true" DynamicLayout="true">
                <ProgressTemplate>
                    <img border="0" src="../Images/Global/ProgressIndicator.gif" />
                </ProgressTemplate>
            </asp:UpdateProgress>
             </div>
           </div>           
        </div>
        <br />
        <asp:Button ID="btnSave"  runat="server"  CssClass="xTextBox" Text=" Save "  OnClick="btnSave_Click"  />
        <asp:Button ID="btnRefresh" style="display:none;" runat="server" CausesValidation="false" CssClass="xTextBox" Text="Refresh" OnClick="btnRefresh_Click" />
        <script language="javascript" type="text/javascript" >
          function Refresh()
          {
            document.getElementById("ctl00_MainContent_btnRefresh").click();
          }
        </script>
</asp:Content>
