<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="ReShipmentN.aspx.cs" Inherits="QI.UI.Admin.Shipment_Reship_Outgoing"
    Async="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
    <div class="Section">
        Re-Shipment</div>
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
        <!-- START Added by Dhenz-->
        &nbsp; &nbsp; &nbsp; IR ID.
        <asp:TextBox ID="txtIRID" runat="server" CssClass="xTextBox"></asp:TextBox>
        <%--<asp:RegularExpressionValidator ID="revIRIDpattern" runat="server" ControlToValidate="txtIRID"
            ErrorMessage="IR ID is Invalid" SetFocusOnError="true" Display="None" ValidationExpression="^([a-z][A-Z)([a-z][A-Z)([0-9])([0-9])([0-9])([0-9])([0-9])([0-9])"></asp:RegularExpressionValidator>--%>
        &nbsp; &nbsp; &nbsp;
<%--        <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server"
            TargetControlID="revIRIDpattern" HighlightCssClass="xError" />--%>
        <!-- END Added by Dhenz-->
<%--        <asp:DropDownList ID="ddlProducts" onchange="flipflop(this.value);" DataTextField="ProductDesc"
            DataValueField="ProductSupplimentID" EnableViewState="false" runat="server" CssClass="xTextBox"
            AppendDataBoundItems="true">
            <asp:ListItem Value="0">All Products(By Name)</asp:ListItem>
        </asp:DropDownList>
        <asp:RequiredFieldValidator ID="rfvProduct" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="ddlProducts" Display="None" ErrorMessage=" Please select the Product"
            runat="server" Enabled="false" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProduct" TargetControlID="rfvProduct"
            HighlightCssClass="xError" />
        <asp:DropDownList ID="ddlProductCode" DataTextField="ProductID" DataValueField="ProductSupplimentID"
            onchange="javascript:flipflop(this.value);" EnableViewState="false" runat="server"
            CssClass="xTextBox" AppendDataBoundItems="true">
            <asp:ListItem Value="">All Product(By Code)</asp:ListItem>
        </asp:DropDownList>
        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlProductCode" />--%>
<%--        <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
            runat="server" TargetControlID="ddlProducts" />--%>
        <asp:CheckBox ID="chkISM" runat="server" Text="Check ISM ?" />
        <asp:Button ID="btnGo" Text="Search" CausesValidation="true" CssClass="xTextBox"
            runat="server" ToolTip="Search The SO list" OnClick="btnGo_Click" />
        <br />
        <br />
        Product.
        <asp:TextBox ID="txtProduct" runat="server" CssClass="xTextBox" Width="465px" 
            Height="17px"></asp:TextBox>
        <ajaxToolkit:AutoCompleteExtender ID="aceProduct" runat="server" TargetControlID="txtProduct"
            MinimumPrefixLength="1" EnableCaching="true" CompletionSetCount="20" CompletionListItemCssClass="autocomplete_listItem"
            CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" DelimiterCharacters=";,:">
        </ajaxToolkit:AutoCompleteExtender>
        <ajaxToolkit:TextBoxWatermarkExtender ID="TBWE" runat="server" TargetControlID="txtProduct" WatermarkText="Enter Product name here" WatermarkCssClass="xTextBox"/>
        <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" SelectMethod="GetProductSuppliments"
            TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>
    </div>
    <asp:Label ID="lblMsg" ForeColor="red" runat="server"></asp:Label><br />
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" AutoGenerateColumns="False"
        BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated"
        OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
        OnRowDataBound="gvwOrderHeader_RowDataBind">
        <RowStyle HorizontalAlign="center"/>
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
                    <%#Eval("OrderStatusByStatus.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <ItemTemplate>
                    <asp:Literal ID="ltlBreaker" Text="</td></tr><tr><td colspan='6'>" runat="server"></asp:Literal>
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
                                    Shipment Returned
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
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <strong>Not Found.</strong>
        </EmptyDataTemplate>
    </asp:GridView>


<%--    <asp:ObjectDataSource ID="ObjOrderHeader" runat="server" EnablePaging="True"
        TypeName="QI.BLL.WMS.OutgoingReshipmentModel" SelectMethod="GetOutgoingPutawayModel"
        SelectCountMethod="GetOutgoingPutawayModelCount" 
        onselected="ObjOrderHeader_Selected">--%>
<%--    </asp:ObjectDataSource>--%>
    <br />
    <br />
    
    <div id="divRemarks" visible="false" runat="server">
        <asp:Label ID="lblShipAction" runat="server" Font-Bold="true" Text="Is this returned shipment for Change Product?" />
        <asp:DropDownList ID="ddlShipAction" runat="server" />
        <br />
        <br />
        Remarks
        <asp:TextBox ID="txtDocumentReference" ReadOnly="false" Columns="50" Rows="2" TextMode="MultiLine"
            MaxLength="30" CssClass="xTextBox" runat="server" />
        <asp:RegularExpressionValidator ID="revDocumentReference" EnableClientScript="true"
            SetFocusOnError="true" ValidationExpression=".{1,300}$" ControlToValidate="txtDocumentReference"
            Display="None" ErrorMessage=" Field is greater than 300 characters" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDocumentReference" TargetControlID="revDocumentReference"
            HighlightCssClass="xError" />
        <asp:CompareValidator ID="cvDocumentReference" EnableClientScript="true" SetFocusOnError="true"
            Display="None" ControlToValidate="txtDocumentReference" Operator="DataTypeCheck"
            Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDocumentReference" TargetControlID="cvDocumentReference"
            HighlightCssClass="xError" />
        <br />
        <br />
        <asp:Button ID="btnConfirm" OnClientClick="return confirm('Are you sure you want to do Re-Shipment?');"
            Text="Confirm Reshipment" CausesValidation="true" CssClass="xTextBox" runat="server"
            ToolTip="Confirm the reship shipment" OnClick="btnConfirm_Click" 
            Visible="False" />

    </div>
        </ContentTemplate>
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="btnConfirm"></asp:AsyncPostBackTrigger>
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
        function flipflop(src) {
            document.getElementById("ctl00_MainContent_ddlProducts").value = src;
            document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
        }
    </script>

</asp:Content>
