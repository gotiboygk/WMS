<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="ReplaceShipmentN.aspx.cs" Inherits="QI.UI.Admin.Shipment_returns_Incoming" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
    <div class="Section">
        Replace Shipment</div>
    <div id="divNonprint">
        Ship No.
        <asp:TextBox ID="txtPONo" CssClass="xTextBox" runat="server"></asp:TextBox>
        <asp:RequiredFieldValidator ID="rfvHeight" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="txtPONo" Display="None" ErrorMessage=" Please enter the Ship No."
            runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvHeight" TargetControlID="rfvHeight"
            HighlightCssClass="xError" />
        <asp:RegularExpressionValidator ID="revHeight" EnableClientScript="true" SetFocusOnError="true"
            ValidationExpression=".{1,15}$" ControlToValidate="txtPONo" Display="None" ErrorMessage=" Field is greater than 15 characters"
            runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevHeight" TargetControlID="revHeight"
            HighlightCssClass="xError" />
        <asp:CompareValidator ID="cvHeight" EnableClientScript="true" SetFocusOnError="true"
            Display="None" ControlToValidate="txtPONo" Operator="DataTypeCheck" Type="Double"
            ErrorMessage=" Please enter a valid numeric value" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvHeight" TargetControlID="cvHeight"
            HighlightCssClass="xError" />
        
        &nbsp;Product&nbsp;<asp:TextBox ID="txtProduct" runat="server" CssClass="xTextBox" Width="450px"></asp:TextBox>
        <ajaxToolkit:AutoCompleteExtender ID="aceProduct" runat="server" TargetControlID="txtProduct"
            MinimumPrefixLength="1" EnableCaching="true" CompletionSetCount="20" CompletionListItemCssClass="autocomplete_listItem"
            CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" DelimiterCharacters=";,:">
        </ajaxToolkit:AutoCompleteExtender>
        <asp:RequiredFieldValidator ID="rfvProduct" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="txtProduct" Display="None" ErrorMessage=" Please enter the Product."
            runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProduct" TargetControlID="rfvProduct"
            HighlightCssClass="xError" />
        <ajaxToolkit:TextBoxWatermarkExtender runat="server" ID="TBWE" TargetControlID="txtProduct" WatermarkText="Enter product name here" WatermarkCssClass="xTextBox"></ajaxToolkit:TextBoxWatermarkExtender>
          
        <%--     
        <asp:DropDownList ID="ddlProducts" onchange="flipflop(this.value);" DataTextField="DefaultLookUpText"
            DataValueField="ProductSupplimentID" EnableViewState="true" runat="server" CssClass="xTextBox"
            AppendDataBoundItems="true">
            <asp:ListItem Value="">All Products(By Name)</asp:ListItem>
        </asp:DropDownList>
        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProducts" />
        <asp:DropDownList ID="ddlProductCode" DataTextField="ProductID" DataValueField="ProductSupplimentID"
            onchange="javascript:flipflop(this.value);" EnableViewState="true" runat="server"
            CssClass="xTextBox" AppendDataBoundItems="true">
            <asp:ListItem Value="">All Product(By Code)</asp:ListItem>
        </asp:DropDownList>
        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlProductCode" />
        --%> 
        
        <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" SelectMethod="GetProductSuppliments"
            TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>
            
        <%--     
        <asp:RequiredFieldValidator ID="rfvProduct" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="ddlProducts" Display="None" ErrorMessage=" Please select the Product"
            runat="server" />                      
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProduct" TargetControlID="rfvProduct"
            HighlightCssClass="xError" />
        --%> 
        
        <asp:CheckBox ID="chkISM" runat="server" Text="Check ISM ?" />
        <asp:Button ID="btnGo" Text="Search" CausesValidation="true" CssClass="xTextBox"
            runat="server" ToolTip="Search the replace shipment" 
            OnClick="btnGo_Click" />
        <br />
        <br />
    </div>
    <asp:UpdatePanel runat="server" ID="updPanel">
    <ContentTemplate>
    <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" AutoGenerateColumns="False"
        BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated"
        OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
        OnRowDataBound="gvwOrderHeader_RowDataBind">
        <RowStyle HorizontalAlign="center" />
        <Columns>
            <asp:TemplateField HeaderText="SNo">
                <ItemTemplate>
                    <strong>
                        <%# Container.DataItemIndex +1 %>
                    </strong>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Order No" SortExpression="OrderNo">
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderNo") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Order Date" SortExpression="OrderDate">
                <ItemTemplate>
                    <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderDate", "{0:d}") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Order Type" SortExpression="OrderTypeID">
                <ItemTemplate>
                    <%#Eval("OrderTypeBySubOrderTypeID.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Combo?" SortExpression="IsBOM">
                <ItemTemplate>
                    <asp:CheckBox ID="chkIsBOM" Enabled="false" Checked='<%# Eval("IsBOM") %>' runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    Shipped To TCO
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Literal ID="ltlBreaker" Text="</td></tr><tr><td colspan='6'>" runat="server"></asp:Literal>
                    <asp:Panel Style="margin-left: 20px; margin-right: 20px; padding-top: 3px;" ID="pnlOrders"
                        runat="server">
                        <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" AutoGenerateColumns="False"
                            CssClass="grid">
                            <RowStyle HorizontalAlign="center" CssClass="row" />
                            <AlternatingRowStyle CssClass="altrow" />
                            <Columns>
                                <asp:TemplateField HeaderText="SNo">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex +1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Order No">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBatchNo" Text='<%# Eval("OrderHeaderByOrderHeaderID.QNDBOrderNo") %>'
                                            runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Transaction No">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBatchNo" Text='<%# Eval("OrderHeaderByOrderHeaderID.OrderNo") %>'
                                            runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="IRID">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIrID" Text='<%# Eval("OrderHeaderByOrderHeaderID.CustomerReference") %>'
                                            runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Ship No">
                                    <ItemTemplate>
                                        <asp:Label ID="lblShipNo" Text='<%# Eval("ShipNo") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Product" SortExpression="SubProductSupplimentID">
                                    <ItemStyle HorizontalAlign="left" />
                                    <ItemTemplate>
                                        <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                                            <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Qty" SortExpression="Quantity">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Combo Prod" SortExpression="ProductSupplimentID">
                                    <ItemStyle HorizontalAlign="left" />
                                    <ItemTemplate>
                                        <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                                            <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Country" SortExpression="CountryCode">
                                    <ItemTemplate>
                                        <%# Eval("OrderHeaderByOrderHeaderID.ValidCountryByCountryCode.DefaultLookUpText")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status" SortExpression="Status">
                                    <ItemTemplate>
                                        Shipped To TCO
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Warehouse" SortExpression="Status">
                                    <ItemTemplate>
                                        <%# Eval("OrderHeaderByOrderHeaderID.WarehouseSupplimentByWarehouseSupplimentID.WarehouseName")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataTemplate>
                                <strong>Not Found.</strong>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </asp:Panel>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <strong>Not Found.</strong>
        </EmptyDataTemplate>
    </asp:GridView>
         
    <div id="divPanel" visible="false" runat="server">
        <br />
        Remarks
        <asp:TextBox ID="txtRemarks" runat="server" CssClass="xTextBox" TextMode="MultiLine"></asp:TextBox>
        <br />
        <br />       
        <asp:Button ID="btnConfirm" OnClientClick="return confirm('Do you want to replace this shipment?');"
            Text="Confirm Replacement" CausesValidation="false" CssClass="xTextBox" runat="server"
            ToolTip="Confirm the replace shipment" OnClick="btnConfirm_Click" />
    </div>    
    </ContentTemplate>
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="btnConfirm" />        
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


    <script language="javascript" type="text/javascript">
         function flipflop(src)
         {
            document.getElementById("ctl00_MainContent_ddlProducts").value= src;
            document.getElementById("ctl00_MainContent_ddlProductCode").value= src;
         }
    </script>

    <asp:Label runat="server" ForeColor="Red" ID="lblMsg"></asp:Label>
</asp:Content>
