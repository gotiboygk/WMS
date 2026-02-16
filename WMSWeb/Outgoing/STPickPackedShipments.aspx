<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    EnableEventValidation="false" CodeFile="STPickPackedShipments.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_PickingPacked" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Picking</div>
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
            <asp:DropDownList ID="ddlProductSupplimentProductSupplimentIDList" DataTextField="ProductDesc"
                DataValueField="ProductSupplimentID" EnableViewState="false" runat="server" CssClass="xTextBox"
                AppendDataBoundItems="true" onchange="flipflop(this.value);">
                <asp:ListItem Value="">Select Product(By Name)</asp:ListItem>
            </asp:DropDownList>
            <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
                runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />
            <asp:DropDownList ID="ddlProductCode" runat="server" DataTextField="ProductID" DataValueField="ProductSupplimentID"
                EnableViewState="false" CssClass="xTextBox" AppendDataBoundItems="true" onchange="flipflop(this.value);">
                <asp:ListItem Value="">Select Product(By Code)</asp:ListItem>
            </asp:DropDownList>
            <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
            <asp:Button ID="btnSearchTransfer" Text="Search" CausesValidation="false" CssClass="xTextBox"
                runat="server" ToolTip="Search" OnClick="btnSearchTransfer_Click" />
        </span>&nbsp;
        <asp:Button Visible="false" ID="btnShowAll" Text="Show All" CausesValidation="false"
            CssClass="xTextBox" runat="server" ToolTip="Show All" OnClick="btnShowAll_Click" />
        <asp:ObjectDataSource ID="objCourier" runat="server" SelectMethod="GetCouriers" TypeName="QI.BLL.Inventory.Courier">
        </asp:ObjectDataSource>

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

            function Call_eventPick() {
                document.getElementById("ctl00_MainContent_btnConfirm").click();
            }

            function callConfirm() {
                parent.GetParentModelPopup1('Confirm Picklist', '<iframe src=\'Outgoing/ViewPickList2.aspx?chld_id=' + window.frameElement.id + '\' width=\'100%\' height=\'500px\' title=\'Confirm the picklist\' ></iframe>');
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

        <br />
        <br />
    </p>
    <br />
    <br />
    <asp:FileUpload CssClass="xTextBox" ID="fuExcel" runat="server" />
    &nbsp;
    <asp:Button ID="btnUpdate" CssClass="xTextBox" Text="Check AWB" runat="server" OnClick="btnUpdate_Click">
    </asp:Button>
    &nbsp;<asp:Button ID="btnDownload" CssClass="xTextBox" Text="Download AWB Template"
        runat="server" OnClick="btnDownload_Click"></asp:Button>
    <br />
    <br />
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            Airway Bill No.
            <asp:TextBox runat="server" ID="txtAirwayBill"></asp:TextBox>
            &nbsp;
            <div style="display: none;">
                Product LMID
                <asp:TextBox runat="server" ID="txtLMID"></asp:TextBox></div>
            <asp:Button runat="server" ID="btnScanner" OnClick="btnScanner_Click" CssClass="xTextBox"
                Text="Check AWB No"></asp:Button>
            <asp:Label runat="server" ID="lblMsg" ForeColor="Red"></asp:Label>
            <br />
            <br />
            <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderLineID" AutoGenerateColumns="False"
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
                            <asp:Button ID="btnView" Visible='<%# this.IsInRole(QI.Modules.ST_Picking, QI.AccessLevel.ReadAccess) %>'
                                ToolTip="View The Order Status" Text="View" CssClass="xTextBox" runat="server"
                                OnClientClick='<%# ViewShip(Eval("OrderHeaderID").ToString()) %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="CustomKit">
                        <ItemTemplate>
                            <asp:CheckBox ID="ckbCusKit" runat="server" Enabled="false" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Trans No" SortExpression="OrderNo">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.OrderNo")%>
                            <asp:HiddenField ID="hdnOrderType" runat="server" Value='<%# Eval("OrderHeaderByOrderHeaderID.OrderTypeID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ship No" SortExpression="IsBOM">
                        <ItemTemplate>
                            <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("ShipNo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Received Date" SortExpression="OrderDate">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.OrderDate", "{0:d}")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product" SortExpression="OrderTypeID">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:HiddenField ID="hdnProdID" runat="server" Value='<%# Eval("SubProductSupplimentID") %>' />
                            <span class="PopInventory" style="cursor: hand;" onclick="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                                <%# Eval("ProductSupplimentBySubProductSupplimentID.ProductName").ToString() + " (" + Eval("ProductSupplimentBySubProductSupplimentID.ProductID").ToString() + ")"%>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Qty">
                        <ItemTemplate>
                            <asp:Label ID="lblSubQuantity" runat="server" Text='<%# Eval("SubQuantity") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status" SortExpression="Status">
                        <ItemTemplate>
                            <%#Eval("OrderHeaderByOrderHeaderID.OrderStatusByStatus.DefaultLookUpText")%>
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
            <br />
            <asp:Button ID="btnConfirm" ToolTip="Confirm Shipment" Text="Confirm Shipment" Style="display: none;"
                CssClass="xTextBox" runat="server" OnClick="btnConfirm_Click" />
            &nbsp;
            <asp:Button ID="btnConfirmPick" CssClass="xTextBox" Text="Proceed Picking" runat="server"
                OnClick="btnConfirmPick_Click" />
            &nbsp;
            <input type="button" id="Button3" onclick="javascript:getExcel();" class="xTextBox"
                value="Export to Excel" />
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
    <asp:ObjectDataSource ID="objOrderHeader" runat="server" SelectMethod="GetOrderHeadersStatus"
        TypeName="QI.BLL.WMS.OrderHeader">
        <SelectParameters>
            <asp:Parameter Name="statusID" Type="Byte" DefaultValue="2" />
            <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />
            <asp:Parameter Name="orderTypeID" Type="Int32" DefaultValue="2" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:Button ID="btnExport" Style="display: none;" ToolTip="Export to Excel" Text="Export to Excel"
        CssClass="xTextBox" runat="server" OnClick="btnExport_Click" />

    <script language="javascript" type="text/javascript">
        function ViewShip(src) {
            parent.GetParentModelPopup1("SO View", "<iframe src='Outgoing/SOPackingView.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='Sales Order' ></iframe>");
            return false;
        }

        function getExcel() {
            document.getElementById('ctl00_MainContent_btnExport').click();
            return false;
        }   
    </script>

    <script language="javascript" type="text/javascript">

        function ScannerDetector() {
            var scannedValue = document.getElementById("ctl00_MainContent_txtAirwayBill").value;
            if (scannedValue.length > 8) {
                document.getElementById("ctl00_MainContent_txtAirwayBill").className = "xTextBox";
                /*
                var scannedValue1 = document.getElementById("ctl00_MainContent_txtLMID").value;
                if(scannedValue1.length == 12)
                { 
                document.getElementById("ctl00_MainContent_btnScanner").click();
                }
                else
                {
                setTimeout("ScannerDetector();",500);
                if(document.getElementById("ctl00_MainContent_txtLMID").className != "xError")
                document.getElementById("ctl00_MainContent_txtLMID").focus();
            
          document.getElementById("ctl00_MainContent_txtLMID").className= "xError"; 
             
       }
                */
                document.getElementById("ctl00_MainContent_btnScanner").click();
            }
            else {
                setTimeout("ScannerDetector();", 500);
                document.getElementById("ctl00_MainContent_txtAirwayBill").className = "xError";
                //document.getElementById("ctl00_MainContent_txtLMID").className= "xTextBox";        
            }
        }

        function StartWatcher() {
            setTimeout("ScannerDetector();document.getElementById('ctl00_MainContent_txtAirwayBill').focus();", 1000);
        }

        setTimeout("ScannerDetector();document.getElementById('ctl00_MainContent_txtAirwayBill').focus();", 1000);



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
