<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    EnableEventValidation="false" CodeFile="RevertShipment.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_RevertShipment" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Revert Shipment</div>
    <p>
    </p>
    <p>
        Order Type
        <asp:DropDownList runat="server" ID="ddlPOType" onchange="HideAndSeek(this.value);"
            CssClass="xTextBox">
            <asp:ListItem Value="3">Stock Transfer</asp:ListItem>
        </asp:DropDownList>
        &nbsp; <span id="spanBtn">
            <asp:DropDownList ID="ddlCourier" DataSourceID="objCourier" DataTextField="Fullname"
                DataValueField="ID" EnableViewState="true" runat="server" CssClass="xTextBox"
                AppendDataBoundItems="true">
                <asp:ListItem Value="">All Couriers</asp:ListItem>
            </asp:DropDownList>
            <ajaxToolkit:ListSearchExtender ID="ListSearchExtender4" runat="server" TargetControlID="ddlCourier" />
            &nbsp;
            <asp:DropDownList ID="ddlValidCountryCountryCodeList" DataSourceID="objValidCountryList"
                DataTextField="DefaultLookUpText" DataValueField="CountryCode" EnableViewState="true"
                runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                <asp:ListItem Value="">All Countries</asp:ListItem>
            </asp:DropDownList>
            <ajaxToolkit:ListSearchExtender ID="lseValidCountryCountryCodeList" runat="server"
                TargetControlID="ddlValidCountryCountryCodeList" />
            <asp:ObjectDataSource ID="objValidCountryList" runat="server" SelectMethod="GetValidCountries"
                TypeName="QI.BLL.Inventory.ValidCountry"></asp:ObjectDataSource>
            &nbsp; Process No
            <asp:TextBox ID="txtBatchNo" MaxLength="30" CssClass="xTextBox" runat="server"></asp:TextBox>
            <br />
            <br />
            Product
            <asp:DropDownList ID="ddlProductSupplimentProductSupplimentIDList" runat="server"
                DataTextField="ProductDesc" DataValueField="ProductSupplimentID" EnableViewState="false"
                CssClass="xTextBox" AppendDataBoundItems="true" onchange="flipflop(this.value);">
                <asp:ListItem Value="">Select Product(By Name)</asp:ListItem>
            </asp:DropDownList>
            <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
                runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />
            <asp:DropDownList onchange="flipflop(this.value);" ID="ddlProductCode" DataTextField="ProductID"
                DataValueField="ProductSupplimentID" EnableViewState="true" runat="server" CssClass="xTextBox"
                AppendDataBoundItems="true">
                <asp:ListItem Value="">Select Product(By Code)</asp:ListItem>
            </asp:DropDownList>
            <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
            <asp:Button ID="btnSearchTransfer" Text="Search" CausesValidation="false" CssClass="xTextBox"
                runat="server" ToolTip="Search" OnClick="btnSearchTransfer_Click" />
        </span>&nbsp;
        <asp:Button ID="btnShowAll" Text="Show All" CausesValidation="false" CssClass="xTextBox"
            runat="server" ToolTip="Show All" OnClick="btnShowAll_Click" />
        <asp:ObjectDataSource ID="objCourier" runat="server" SelectMethod="GetCouriers" TypeName="QI.BLL.Inventory.Courier">
        </asp:ObjectDataSource>

        <script language="javascript" type="text/javascript">
            function HideAndSeek(src) {
                if (src == "1") {
                    document.getElementById("spanBtn").style.display = "none";
                    document.getElementById("tblHide").style.display = "";
                }
                else {
                    document.getElementById("tblHide").style.display = "none";
                    document.getElementById("spanBtn").style.display = "inline";
                }
            }
            function flipflop(src) {
                document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
                document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value = src;
            }
        </script>

        <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" AutoGenerateColumns="False"
            BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated"
            OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
            OnRowDataBound="gvwOrderHeader_RowDataBound">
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
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:Button ID="btnView" Visible='<%# this.IsInRole(QI.Modules.Reverted_Putaway, QI.AccessLevel.ReadAccess) %>'
                            ToolTip="View The Order Status" Text="View" CssClass="xTextBox" runat="server"
                            OnClientClick='<%# ViewShip(Eval("OrderHeaderID").ToString()) %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Trans No" SortExpression="OrderNo">
                    <ItemTemplate>
                        <%# Eval("OrderHeaderByOrderHeaderID.OrderNo") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Ship No" SortExpression="IsBOM">
                    <ItemTemplate>
                        <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("ShipNo") %>'></asp:Label>
                        <asp:HiddenField ID="hdnOrderlineID" runat="server" Value='<%# Eval("OrderLineID") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Received Date" SortExpression="OrderDate">
                    <ItemTemplate>
                        <%# Eval("OrderHeaderByOrderHeaderID.OrderDate", "{0:d}") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Product" SortExpression="OrderTypeID">
                    <ItemStyle HorizontalAlign="Left" />
                    <ItemTemplate>
                        <span class="PopInventory" style="cursor: hand;" onclick="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                            <%# Eval("ProductSupplimentBySubProductSupplimentID.ProductName").ToString() + " (" + Eval("ProductSupplimentBySubProductSupplimentID.ProductID").ToString() + ")"%>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Qty">
                    <ItemTemplate>
                        <%# Eval("SubQuantity") %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status" SortExpression="Status">
                    <ItemTemplate>
                        <%# Eval("OrderHeaderByOrderHeaderID.Status").ToString()=="1" ?  "Picked to Pack" : Eval("OrderHeaderByOrderHeaderID.OrderStatusByStatus.DefaultLookUpText").ToString() %>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Country">
                    <ItemStyle HorizontalAlign="Left" />
                    <ItemTemplate>
                        <%# Eval("OrderHeaderByOrderHeaderID.ValidCountryByCountryCode.DefaultLookUpText")%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Courier">
                    <ItemStyle HorizontalAlign="Left" />
                    <ItemTemplate>
                        <%# Eval("OrderHeaderByOrderHeaderID.CourierByCourierID.DefaultLookUpText")%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Airway Bill No" SortExpression="IsBOM">
                    <ItemTemplate>
                        <asp:Label ID="lblAWB" runat="server" Text='<%# Eval("OrderHeaderByOrderHeaderID.ForwardOrderRef") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="IRID">
                    <ItemTemplate>
                        <%# Eval("OrderHeaderByOrderHeaderID.CustomerReference")%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Year">
                    <ItemTemplate>
                        <%# Eval("OrderHeaderByOrderHeaderID.OrderYear")%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Week">
                    <ItemTemplate>
                        <%# Eval("OrderHeaderByOrderHeaderID.OrderWeek")%>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="LMID" Visible="false">
                    <ItemTemplate>
                        <asp:TextBox CssClass="xTextBox" ID="txtProdLMID" runat="server"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <RowStyle HorizontalAlign="Center" />
            <EmptyDataTemplate>
                <strong>No Orders to show.</strong>
            </EmptyDataTemplate>
        </asp:GridView>
        <asp:ObjectDataSource ID="objOrderHeader" runat="server" SelectMethod="GetOrderHeadersStatus"
            TypeName="QI.BLL.WMS.OrderHeader">
            <SelectParameters>
                <asp:Parameter Name="statusID" Type="Byte" DefaultValue="2" />
                <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />
                <asp:Parameter Name="orderTypeID" Type="Int32" DefaultValue="2" />
            </SelectParameters>
        </asp:ObjectDataSource>
        <br />
        <asp:Button ID="btnUnpack" CssClass="xTextBox" Text="Unpack" runat="server" OnClick="btnUnpack_Click" />&nbsp;
        <script language="javascript" type="text/javascript">
            function ViewShip(src) {
                parent.GetParentModelPopup1("SO View", "<iframe src='Outgoing/SOPackingView.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='Sales Order' ></iframe>");
                return false;
            }     
        </script>

        <script language="javascript" type="text/javascript">


            function CheckAll(checkAllBox) {
                //var frm = document.forms['aspnetForm'];         
                var ChkState = checkAllBox.checked;

                for (i = 0; i < theForm.length; i++) {
                    e = theForm.elements[i];
                    if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                        e.checked = ChkState;

                }

            }

            function CheckChanged() {
                // var frm = document.forms['aspnetForm'];                             
                var boolAllChecked;
                boolAllChecked = true;

                for (i = 0; i < theForm.length; i++) {
                    e = theForm.elements[i];
                    if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                        if (e.checked == false) {
                        boolAllChecked = false;
                        break;
                    }
                }

                if (boolAllChecked == false) {
                    document.getElementById("chkAll").checked = false;
                }
                else {
                    document.getElementById("chkAll").checked = true;

                }
            }

            function printme() {
                document.getElementById("divNonprint").style.display = "none";
                window.print();
                document.getElementById("divNonprint").style.display = "inline";
                return false;
            }
        </script>
</asp:Content>
