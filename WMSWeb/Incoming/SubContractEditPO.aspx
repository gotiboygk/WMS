<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="SubContractEditPO.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_SubContract_PO_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
    <div class="Section1">SubContract Edit PO</div>
    <p></p>
   <asp:DropDownList  onchange="flipflop(this.value);" ID = "ddlProductSupplimentProductSupplimentIDList"
                      DataTextField="DefaultLookUpText"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="">Select Product(By Name)</asp:ListItem>
    </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList" runat="server" 
     TargetControlID="ddlProductSupplimentProductSupplimentIDList" /> 
     <asp:DropDownList onchange="flipflop(this.value);" ID = "ddlProductCode"
                      DataTextField="ProductID"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="">Select Product(By Code)</asp:ListItem>
    </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" 
     TargetControlID="ddlProductCode" /> 
     
     <%--<asp:Button ID="btnSearch"   OnClientClick="javascript:parent.GetParentModelPopup1('Search a Product','<iframe src=\'Incoming/ProdSuppliment.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Search a Product\' ></iframe>'); return false;"  Text="Select Product" runat="server" />&nbsp;
     --%>
     <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
    SelectMethod="GetProductSuppliments"
    TypeName="QI.BLL.WMS.ProductSuppliment">
    </asp:ObjectDataSource><br /><br />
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
    </asp:ObjectDataSource> From <asp:TextBox ID="txtFromDate" runat="server"  Columns="10" 
    CssClass="xTextBox" /> <%--<asp:RequiredFieldValidator ID="rfvFromDate" EnableClientScript="true" SetFocusOnError="true" 
    ControlToValidate="txtFromDate" Display="None"
     ErrorMessage=" Enter Transaction Start Date" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWidth" 
    TargetControlID="rfvFromDate" HighlightCssClass="xError" />--%> <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" /> 
    <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" PopupButtonID="imgOrderDate" /> 
    <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtFromDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> 
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate" HighlightCssClass="xError" /> 
    <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtFromDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" /> 
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate" HighlightCssClass="xError" /> 
    To <asp:TextBox ID="txtToDate" runat="server" Columns="10" CssClass="xTextBox" /> 
   <%-- <asp:RequiredFieldValidator ID="rfvToDate" EnableClientScript="true" SetFocusOnError="true" 
    ControlToValidate="txtToDate" Display="None"
     ErrorMessage=" Enter Transaction End Date" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1" 
    TargetControlID="rfvToDate" HighlightCssClass="xError" />--%> <asp:Image ID="imgShipmentDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" /> <ajaxToolkit:CalendarExtender ID="calShipmentDate" EnabledOnClient="true" EnableViewState="false" 
    CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" PopupButtonID="imgShipmentDate" /> <asp:RegularExpressionValidator ID="revShipmentDate" EnableClientScript="true" SetFocusOnError="true" 
     ValidationExpression=".{1,20}$" ControlToValidate="txtToDate" Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipmentDate" TargetControlID="revShipmentDate" HighlightCssClass="xError" /> <asp:CompareValidator ID="cvShipmentDate" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtToDate" Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date datatype" runat="server" /> <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipmentDate" TargetControlID="cvShipmentDate" HighlightCssClass="xError" /> <asp:Button id="btnGo" Text="Search" CausesValidation="false" CssClass="xTextBox"
      runat="server" ToolTip="Search The PO list" onclick="btnGo_Click" />&nbsp;
      <br /><br />
      <asp:Panel runat="server" ID="panalWMSPOS" Visible="false" >
   <strong> WMS POs: </strong>
    <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" 
          AutoGenerateColumns="False"  
          BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwOrderHeader_RowCreated" 
          OnRowCommand="gvwOrderHeader_RowCommand"
          OnDataBound="gvwOrderHeader_DataBound"
           >
          <Columns>
            <asp:TemplateField HeaderText="Actions" >
                <ItemTemplate>
                    <asp:Button ID="btnSelect"  Visible='<%# this.IsInRole(QI.Modules.SubContractPO_Edit, QI.AccessLevel.ReadAccess) %>'   CommandName="Select" Text="Edit PO" CausesValidation="false" CommandArgument='<%# Eval("OrderHeaderID") %>' CssClass="xTextBox" runat="server" />                    
                </ItemTemplate>
             </asp:TemplateField>            
             <asp:TemplateField  HeaderText="Order No" SortExpression="OrderNo" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderNo") %>' runat="server" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Order Date" SortExpression="OrderDate" >
                <ItemTemplate>
                    <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Doc ref" SortExpression="DocumentReference" >
                <ItemTemplate>
                    <asp:Label ID="lblDocRef" Text='<%# Eval("DocumentReference") %>' runat="server" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="AWB No" SortExpression="ForwardOrderRef" >
                <ItemTemplate>
                    <asp:Label ID="lblAwb" Text='<%# Eval("ForwardOrderRef") %>' runat="server" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Order Type" SortExpression="OrderTypeID">
                <ItemTemplate>
                    <%#Eval("OrderTypeBySubOrderTypeID.DefaultLookUpText")%>
                </ItemTemplate>               
            </asp:TemplateField>  
            <asp:TemplateField  HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    <%#Eval("OrderStatusByStatus.DefaultLookUpText")%>
                </ItemTemplate>              
            </asp:TemplateField>  
                 
          </Columns>
           <EmptyDataTemplate>
            <strong> </strong>
            </EmptyDataTemplate>   
      </asp:GridView>
    </asp:Panel>
    <br />
     <asp:Label runat="server" ID="lblMsg" ForeColor="Red" ></asp:Label>
     <br /> 
     <div id="divPOListEdit" runat="server">
      <asp:Button Visible=false ID="btnAdd" OnClientClick="javascript:parent.GetParentModelPopup1('Add PO item','<iframe src=\'Incoming/SubContractEditPOLine.aspx?chld_id='+ window.frameElement.id +'\' width=\'100%\' height=\'500px\' title=\'Add A PO item\' ></iframe>'); return false;"   runat="server" CausesValidation="false" CssClass="xTextBox" Text="Add a Product to PO" />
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
                                                                  <asp:Button ID="btnEdit"   OnClientClick='<%# GetjScript(Container.DataItemIndex, Eval("PONo"), Eval("ItemNoOfPO")) %>'  Text="Edit" CssClass="xTextBox" runat="server" />&nbsp;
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
                                                                        <asp:TemplateField Visible="false" HeaderText="Alt. Product">
                                                                            <ItemTemplate>
                                                                               <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("AltProductID") %>');" >
                                                                                   <%# Eval("ProductSupplimentByAltProductID.DefaultLookUpText")  %>
                                                                               </a> 
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>                                                                       
                                                                        <asp:TemplateField Visible="false"  HeaderText="Qty Per alt product" >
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
        <asp:Button ID="btnSave" Visible="true" runat="server"  CssClass="xTextBox" Text=" Save "  OnClick="btnSave_Click"  />
        <asp:Button ID="btnRefresh" style="display:none;" runat="server" CausesValidation="false" CssClass="xTextBox" Text="Refresh" OnClick="btnRefresh_Click" />
        
        </div>
        <asp:Button ID="btnRefreshProd" style="display:none;" runat="server" CausesValidation="false" CssClass="xTextBox" Text="Refresh" OnClick="btnRefreshProd_Click" />
        
        <script language="javascript" type="text/javascript" >
            function RefreshProd() {
                document.getElementById("ctl00_MainContent_btnRefreshProd").click();
            }
            function RefreshGv() {
                document.getElementById("ctl00_MainContent_btnRefresh").click();
            }
          
        </script>
        <script language="javascript" type="text/javascript">
            function flipflop(src) {
                document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
                document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value = src;
            }

            </script>
</asp:Content>