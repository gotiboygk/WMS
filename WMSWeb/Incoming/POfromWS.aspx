<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="POfromWS.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_POlist" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Search PO and Unload</div>
    <p>
    </p>
    <asp:DropDownList onchange="flipflop(this.value);" ID="ddlProductSupplimentProductSupplimentIDList"
        DataTextField="DefaultLookUpText" DataValueField="ProductID" EnableViewState="true"
        runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
        <asp:ListItem Value="">Select Product(By Name)</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
        runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />
    <asp:DropDownList onchange="flipflop(this.value);" ID="ddlProductCode" DataTextField="ProductID"
        DataValueField="ProductID" EnableViewState="true" runat="server" CssClass="xTextBox"
        AppendDataBoundItems="true">
        <asp:ListItem Value="">Select Product(By Code)</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
    <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" SelectMethod="GetProductSuppliments"
        TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>
    <br />
    <br />
    <asp:DropDownList ID="ddlSuppliers" DataSourceID="objSupplierList" DataTextField="DefaultLookUpText"
        DataValueField="SupplierID" EnableViewState="true" runat="server" CssClass="xTextBox"
        AppendDataBoundItems="true">
        <asp:ListItem Value="">Select Supplier</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlSuppliers" />
    <asp:RequiredFieldValidator ID="rfvSuppliers" runat="server" ErrorMessage="Please select a Supplier."
        Display="None" ControlToValidate="ddlSuppliers" SetFocusOnError="true" EnableClientScript="true">
    </asp:RequiredFieldValidator>
    <ajaxToolkit:ValidatorCalloutExtender ID="vrfvProducts" runat="server" TargetControlID="rfvSuppliers"
        HighlightCssClass="xError">
    </ajaxToolkit:ValidatorCalloutExtender>
    <asp:ObjectDataSource ID="objSupplierList" runat="server" SelectMethod="GetSuppliers"
        TypeName="QI.BLL.Inventory.Supplier"></asp:ObjectDataSource>
    From
    <asp:TextBox ID="txtFromDate" runat="server" Columns="10" CssClass="xTextBox" />
    <asp:RequiredFieldValidator ID="rfvFromDate" EnableClientScript="true" SetFocusOnError="true"
        ControlToValidate="txtFromDate" Display="None" ErrorMessage=" Enter Transaction Start Date"
        runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWidth" TargetControlID="rfvFromDate"
        HighlightCssClass="xError" />
    <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
    <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false"
        CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" PopupButtonID="imgOrderDate" />
    <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true"
        ValidationExpression=".{1,20}$" ControlToValidate="txtFromDate" Display="None"
        ErrorMessage=" Field is greater than 20 characters" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate"
        HighlightCssClass="xError" />
    <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true"
        Display="None" ControlToValidate="txtFromDate" Operator="DataTypeCheck" Type="Date"
        ErrorMessage=" Please enter a valid Date datatype" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate"
        HighlightCssClass="xError" />
    To
    <asp:TextBox ID="txtToDate" runat="server" Columns="10" CssClass="xTextBox" />
    <asp:RequiredFieldValidator ID="rfvToDate" EnableClientScript="true" SetFocusOnError="true"
        ControlToValidate="txtToDate" Display="None" ErrorMessage=" Enter Transaction End Date"
        runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1"
        TargetControlID="rfvToDate" HighlightCssClass="xError" />
    <asp:Image ID="imgShipmentDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
    <ajaxToolkit:CalendarExtender ID="calShipmentDate" EnabledOnClient="true" EnableViewState="false"
        CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" PopupButtonID="imgShipmentDate" />
    <asp:RegularExpressionValidator ID="revShipmentDate" EnableClientScript="true" SetFocusOnError="true"
        ValidationExpression=".{1,20}$" ControlToValidate="txtToDate" Display="None"
        ErrorMessage=" Field is greater than 20 characters" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipmentDate" TargetControlID="revShipmentDate"
        HighlightCssClass="xError" />
    <asp:CompareValidator ID="cvShipmentDate" EnableClientScript="true" SetFocusOnError="true"
        Display="None" ControlToValidate="txtToDate" Operator="DataTypeCheck" Type="Date"
        ErrorMessage=" Please enter a valid Date datatype" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipmentDate" TargetControlID="cvShipmentDate"
        HighlightCssClass="xError" />
    <br />
    <br />
    PO Number:
    <asp:TextBox ID="txtPONo" runat="server" CssClass="xTextBox"></asp:TextBox>
    <asp:Button ID="btnGo" Text="Search" CausesValidation="false" CssClass="xTextBox"
        runat="server" ToolTip="Search The PO list" OnClick="btnGo_Click" />&nbsp;
    <br />
    <br />
    <asp:Label ID="lblISMHeader" Visible="false" runat="server"></asp:Label>
    <asp:GridView OnDataBound="gvwUser_DataBound" OnRowCommand="gvwUser_RowCommand" OnRowCreated="gvwUser_RowCreated"
        ID="gvwStockMovement" runat="server" BorderWidth="0px" CellPadding="3" CellSpacing="1"
        CssClass="grid-view" OnRowDataBound="gvwStockMovement_RowDataBound" OnSelectedIndexChanged="gvwStockMovement_SelectedIndexChanged">
        <EmptyDataTemplate>
            <strong>No ISM POs available.</strong>
        </EmptyDataTemplate>
        <Columns>
            <asp:TemplateField HeaderText="Actions">
                <ItemTemplate>
                    <asp:Button ID="btnSelect" CausesValidation="false" CommandName="Select" Text="Unload"
                        CssClass="xTextBox" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    <asp:GridView OnDataBound="gvwUser_DataBound" OnRowCommand="gvwUser_RowCommand" OnRowCreated="gvwUser_RowCreated"
        ID="gvwPO" runat="server" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view"
        OnRowDataBound="gvwPO_RowDataBound">
        <EmptyDataTemplate>
            <strong>No ISM POs available.</strong>
        </EmptyDataTemplate>
    </asp:GridView>
    <br />
    <br />
    <asp:Panel runat="server" ID="panalWMSPOS" Visible="true">
        <strong>WMS POs: </strong>
        <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" AutoGenerateColumns="False"
            BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated"
            OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
            OnSelectedIndexChanged="gvwOrderHeader_SelectedIndexChanged" OnRowDataBound="gvwOrderHeader_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:Button ID="btnSelect" Visible='<%# this.IsInRole(QI.Modules.Search_PO, QI.AccessLevel.ReadAccess) %>'
                            CommandName="Select" Text="Unload" CausesValidation="false" CssClass="xTextBox"
                            runat="server" />
                        <asp:Button ID="btnView" Visible="false" ToolTip="View Unloaded List" Text="View"
                            CssClass="xTextBox" runat="server" OnClientClick='<%# ViewShip(Eval("OrderHeaderID").ToString()) %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Order No" SortExpression="OrderNo">
                    <ItemTemplate>
                        <asp:Label ID="lblOrderNo" Text='<%# Eval("OrderHeaderByOrderHeaderID.OrderNo") %>'
                            runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Order Date" SortExpression="OrderDate">
                    <ItemTemplate>
                        <asp:Label ID="lblOrderDate" Text='<%# Eval("OrderHeaderByOrderHeaderID.OrderDate", "{0:d}") %>'
                            runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ProdCode" SortExpression="ProductSupplimentID">
                    <ItemTemplate>
                        <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                            <%#Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
                            <br />
                            (<%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>) </a>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ProdQuantity" SortExpression="Quantity">
                    <ItemTemplate>
                        <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SubProdCode" SortExpression="SubProductSupplimentID">
                    <ItemTemplate>
                        <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                            <%#Eval("ProductSupplimentBySubProductSupplimentID.ProductID")%>
                            <br />
                            (<%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>) </a>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SubProdQuantity" SortExpression="Quantity">
                    <ItemTemplate>
                        <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Supplier" SortExpression="CustomerReference">
                    <ItemTemplate>
                        <asp:Label ID="lblCustomerReference" Text='<%# Convert.ToInt32(Eval("OrderHeaderByOrderHeaderID.SubOrderType"))==Convert.ToInt32(QI.SubOrderType.StockTransferIn) ?  Eval("OrderHeaderByOrderHeaderID.WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText") : Eval("OrderHeaderByOrderHeaderID.SupplierBySupplierID.DefaultLookUpText") %>'
                            runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Doc ref" SortExpression="DocumentReference">
                    <ItemTemplate>
                        <asp:Label ID="lblDocRef" Text='<%# Eval("OrderHeaderByOrderHeaderID.DocumentReference") %>'
                            runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="AWB No" SortExpression="ForwardOrderRef">
                    <ItemTemplate>
                        <asp:Label ID="lblAwb" Text='<%# Eval("OrderHeaderByOrderHeaderID.ForwardOrderRef") %>'
                            runat="server"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Order Type" SortExpression="OrderTypeID">
                    <ItemTemplate>
                        <%#Eval("OrderHeaderByOrderHeaderID.OrderTypeBySubOrderTypeID.DefaultLookUpText")%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status" SortExpression="Status">
                    <ItemTemplate>
                        <%#Eval("OrderHeaderByOrderHeaderID.OrderStatusByStatus.DefaultLookUpText")%>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <strong>No Outstanding PO Records for Unload!</strong>
            </EmptyDataTemplate>
        </asp:GridView>
    </asp:Panel>

    <script language="javascript" type="text/javascript">
 function flipflop(src)
 {
    document.getElementById("ctl00_MainContent_ddlProductCode").value= src;
    document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value= src;
 }
 
   function ViewShip(src)
      {
        parent.GetParentModelPopup1("Unload List","<iframe src='Incoming/ViewUnloadList.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='PO received details' ></iframe>"); 
        return false;
      }   
    </script>

</asp:Content>
