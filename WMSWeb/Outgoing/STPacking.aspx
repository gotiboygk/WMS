<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    EnableEventValidation="false" CodeFile="STPacking.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_packing_goods" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Packing Goods</div>
    <p>
    </p>
    <p>
        Order Type
        <asp:DropDownList runat="server" ID="ddlPOType" onchange="HideAndSeek(this.value);"
            CssClass="xTextBox">
            <asp:ListItem Value="3">Stock Transfer</asp:ListItem>
        </asp:DropDownList>
        &nbsp; Process No
        <asp:TextBox ID="txtBatchNo" MaxLength="30" CssClass="xTextBox" runat="server"></asp:TextBox>
        <span id="spanBtn">
            <asp:Button ID="btnSearchTransfer" Text="Search" CausesValidation="false" CssClass="xTextBox"
                runat="server" ToolTip="Search" OnClick="btnSearchTransfer_Click" />
        </span>&nbsp;
        <asp:Button Visible="false" ID="btnShowAll" Text="Show All" CausesValidation="false"
            CssClass="xTextBox" runat="server" ToolTip="Show All" OnClick="btnShowAll_Click" />

        <script language="javascript" type="text/javascript">
            function HideAndSeek(src) {
                //       if(src=="1")
                //       {
                //         document.getElementById("spanBtn").style.display="none";
                //         document.getElementById("tblHide").style.display="";
                //       }
                //       else
                //       {
                //         document.getElementById("tblHide").style.display="none";
                //         document.getElementById("spanBtn").style.display="inline";
                //       }
            }
        </script>

        <br />
    </p>
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            Packing type
            <asp:DropDownList ID="ddlPackingType" AutoPostBack="True" OnSelectedIndexChanged="ddlPackingType_SelectedIndexChanged"
                CssClass="xTextBox" runat="server">
                <asp:ListItem Value="1">Individual</asp:ListItem>
                <asp:ListItem Value="2">Bulk</asp:ListItem>
            </asp:DropDownList>
            <asp:DropDownList Visible="False" ID="ddlBulkCourier" CssClass="xTextBox" runat="server">
                <asp:ListItem Value="">Select Courier</asp:ListItem>
            </asp:DropDownList>
            <span style="display: none">&nbsp; Barcode Scanner
                <asp:TextBox runat="server" ID="txtScanner"></asp:TextBox>
                <asp:Button Style="display: none;" runat="server" ID="btnScanner" OnClick="btnScanner_Click">
                </asp:Button>
            </span>
            <br />
            <br />
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
            <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID,OrderHeaderID,ShipNo"
                AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1"
                CssClass="grid-view" OnRowCreated="gvwOrderLine_RowCreated" OnRowCommand="gvwOrderLine_RowCommand"
                OnDataBound="gvwOrderLine_DataBound" OnRowDataBound="gvwOrderLine_RowDataBound">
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
                    <asp:TemplateField HeaderText="CustomKit">
                        <ItemTemplate>
                            <asp:CheckBox ID="ckbCusKit" runat="server" Enabled="false" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Trans No">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.OrderNo")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ship No" SortExpression="Quantity">
                        <ItemTemplate>
                            <%# Eval("ShipNo") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product" SortExpression="SubProductSupplimentID">
                        <ItemTemplate>
                            <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                                <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                            </a>
                            <asp:HiddenField ID="hdnProdID" Value='<%# Eval("SubProductSupplimentID") %>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Qty" SortExpression="Quantity">
                        <ItemTemplate>
                            <asp:Label ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText=" combo Prod" SortExpression="ProductSupplimentID">
                        <ItemTemplate>
                            <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                                <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                            </a>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Item No" SortExpression="Quantity">
                        <ItemTemplate>
                            <%# Eval("PutAwayQuantity") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="UOM" SortExpression="SUOM">
                        <ItemTemplate>
                            <%#Eval("UnitOfMeasureBySUOM.DefaultLookUpText")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ageing">
                        <ItemTemplate>
                            <%#  ((TimeSpan)(QI.Globals.GetDate().Date - Convert.ToDateTime(Eval("OrderHeaderByOrderHeaderID.OrderDate")).Date)).Days.ToString()%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status" SortExpression="Status">
                        <ItemTemplate>
                            <asp:Label ID="lblStatus" Text='<%# Eval("Status") %>' runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Country">
                        <ItemTemplate>
                            <%#Eval("OrderHeaderByOrderHeaderID.ValidCountryByCountryCode.DefaultLookUpText")%>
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
                    <asp:TemplateField HeaderText="Courier" SortExpression="Status">
                        <ItemTemplate>
                            <asp:DropDownList CssClass="xTextBox" ID="ddlCourier" runat="server">
                                <asp:ListItem Value="">Select Courier</asp:ListItem>
                            </asp:DropDownList>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <strong>No Goods to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
            <br />
            <asp:Panel runat="server" ID="panelButton">
                <asp:Button ID="btnPacked" OnClientClick="return callPost();" ToolTip="Packes the selected Items"
                    Text="Pack Shipments" CssClass="xTextBox" runat="server" OnClick="btnPacked_Click" />&nbsp;
                <asp:Button ID="btnRevertShipment" ToolTip="Roll back the selected shipments" OnClientClick="return confirm('Do you want to rollback the selected Shipments ?');"
                    Text="Revert Shipments" CssClass="xTextBox" runat="server" OnClick="btnRevertShipments_Click" />&nbsp;
                <asp:Button ID="btnPrint" OnClientClick="javascript:parent.GetParentModelPopup1('Print Packing Labels','<iframe src=\'Outgoing/PackingLabel.aspx\' width=\'100%\' height=\'500px\' title=\'Print Packing Labels\' ></iframe>'); return false;"
                    ToolTip="Print Packing Labels" Text="Print Packing Labels" CssClass="xTextBox"
                    runat="server" />&nbsp;
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchTransfer" />
        </Triggers>
    </asp:UpdatePanel>
    <ajaxToolkit:UpdatePanelAnimationExtender ID="updPnlExtender" runat="server" TargetControlID="updPanelGrid">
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
    <asp:ObjectDataSource ID="objOrderLine" runat="server" SelectMethod="GetOrderLines"
        SelectCountMethod="GetOrderLinesCount" TypeName="QI.BLL.WMS.OrderLine">
        <SelectParameters>
            <asp:Parameter Name="status" Type="String" DefaultValue="Packing" />
            <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:Button ID="btnPacked1" runat="server" OnClick="btnPacked_Click" Style="display: none;" />

    <script language="javascript" type="text/javascript">

        function ScannerDetector() {
            var scannedValue = document.getElementById("ctl00_MainContent_txtScanner").value;
            if (scannedValue.length == 12) {
                document.getElementById("ctl00_MainContent_btnScanner").click();
            }
            else
                setTimeout("ScannerDetector();", 500);
        }

        setTimeout("ScannerDetector();", 1000);

        function callPost() {
            document.getElementById('ctl00_MainContent_btnPacked1').click();
            return false;
        }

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

    <script language="javascript" type="text/javascript">
        function flipflop(src) {
            document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
            document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value = src;
        }

        function flipflop1(src) {
            document.getElementById("ctl00_MainContent_ddlProductCode1").value = src;
            document.getElementById("ctl00_MainContent_ddlProductName1").value = src;
        }
    </script>

</asp:Content>
