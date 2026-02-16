<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" EnableEventValidation="false"
    CodeFile="STSearchPickPackV.aspx.cs" Inherits="QI.UI.Admin.Outgoing_STSearchPickPackV" Title="Untitled Page" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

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

        function getExcel() {
            document.getElementById('ctl00_MainContent_btnExport1').click();
            return false;
        }
        function flipflop(src) {
            document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
            document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value = src;
        }

        function flipflop1(src) {
            document.getElementById("ctl00_MainContent_ddlProductCode1").value = src;
            document.getElementById("ctl00_MainContent_ddlProductName1").value = src;
        }

        function GetQCForm(src) {
            document.getElementById("ctl00_MainContent_hdnOrderid").value = src;
            document.getElementById("ctl00_MainContent_btnGetQCform").click();
        }

        function checkBatchLotNo() {
            var errmsg = "";
            if (document.getElementById("ctl00_MainContent_txttxtBatchNo").value == "" && document.getElementById("ctl00_MainContent_txtLotNo").value == "") {
                return confirm("Do you want to proceed picking/Packing without Batchno and Lotno ? ");
            }
            else if (document.getElementById("ctl00_MainContent_txttxtBatchNo").value == "" || document.getElementById("ctl00_MainContent_txtLotNo").value == "") {
                if (document.getElementById("ctl00_MainContent_txttxtBatchNo").value == "")
                    return confirm("Do you want to proceed picking/Packing without Batchno? ");

                if (document.getElementById("ctl00_MainContent_txtLotNo").value == "")
                    return confirm("Do you want to proceed picking/Packing without Lotno? ");
            }
            else
                return true;

        }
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
            document.getElementById("ctl00_MainContent_btnPacked").click();
        }
        function Call_eventPack() {
            document.getElementById("ctl00_MainContent_btnPack4Pack").click();
        }

        function callPackConfirm() {
            parent.GetParentModelPopup1('Confirm Packlist', '<iframe src=\'Outgoing/ViewPackConfirmList.aspx?chld_id=' + window.frameElement.id + '\' width=\'100%\' height=\'500px\' title=\'Confirm the packlist\' ></iframe>');
        }
        function callConfirm() {
            parent.GetParentModelPopup1('Confirm Picklist', '<iframe src=\'Outgoing/ViewPickListN.aspx?chld_id=' + window.frameElement.id + '\' width=\'100%\' height=\'500px\' title=\'Confirm the picklist\' ></iframe>');
        }
    </script>

    <div class="Section">
        Picking Goods</div>
    <p>
    </p>
    <p>
        Order Type
        <asp:DropDownList runat="server" ID="ddlPOType" onchange="HideAndSeek(this.value);"
            CssClass="xTextBox">
            <asp:ListItem Value="3">Stock Transfer</asp:ListItem>
        </asp:DropDownList>
        &nbsp; &nbsp; <span id="spanBtn">
            <asp:Button ID="btnSearchTransfer" Text="Search" CausesValidation="false" CssClass="xTextBox"
                runat="server" ToolTip="Search" OnClick="btnSearchTransfer_Click" />
        </span>
        <br />
        <br />
    </p>
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Label ID="lblPackingType" runat="server">Packing type</asp:Label>
            <asp:DropDownList ID="ddlPackingType" AutoPostBack="True" OnSelectedIndexChanged="ddlPackingType_SelectedIndexChanged"
                CssClass="xTextBox" runat="server">
                <asp:ListItem Value="1">Individual</asp:ListItem>
                <asp:ListItem Value="2">Bulk</asp:ListItem>
            </asp:DropDownList>
            <asp:DropDownList Visible="False" ID="ddlBulkCourier" CssClass="xTextBox" runat="server">
                <asp:ListItem Value="">Select Courier</asp:ListItem>
            </asp:DropDownList>
            <br />
            <br />
            <asp:CheckBox ID="ckbCustomKitBatch" runat="server" />
            <asp:Label ID="lblCustomKitBatch" runat="server" Text="Custom Kit Batch"></asp:Label>
            <asp:DropDownList ID="ddlCustomKitBatch" runat="server" CssClass="xTextBox" DataTextField="OrderNo"
                DataValueField="OrderheaderID">
            </asp:DropDownList>
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
            <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" AutoGenerateColumns="False"
                BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderLine_RowCreated"
                OnRowCommand="gvwOrderLine_RowCommand" OnDataBound="gvwOrderLine_DataBound" OnRowDataBound="gvwOrderLine_RowDataBound"
                OnSelectedIndexChanged="gvwOrderLine_SelectedIndexChanged" AllowPaging="true"
                PageSize="20" OnPageIndexChanging="gvwOrderLine_PageIndexChanging">
                <Columns>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            <input id='chkAll' onclick='CheckAll(this);' type='checkbox' />
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                        <ItemTemplate>
                            <asp:CheckBox onclick="CheckChanged();" ID="chkCheck" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions" Visible="false">
                        <ItemTemplate>
                            <asp:Button ID="btnDelete" Visible='<%# this.IsInRole(QI.Modules.Create_PO, QI.AccessLevel.DeleteAccess) %>'
                                OnClientClick="return window.confirm('Are you sure you want to delete the specified Stock Transfer SO?');"
                                CommandName="Select" Text="Delete" CssClass="xTextBox" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            SNo.
                        </HeaderTemplate>
                        <ItemTemplate>
                            <%# Container.DataItemIndex + 1%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Custom Kit" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                        <ItemTemplate>
                            <asp:CheckBox ID="chkCustomKit" runat="server" AutoPostBack="True" Checked="false"
                                OnCheckedChanged="chkCustomKit_CheckedChanged" />
                            <asp:UpdatePanel ID="updPanelCustomKit" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlBomLotID" runat="server" DataTextField="OrderNo" DataValueField="OrderheaderID"
                                        Visible="false" CssClass="xTextBox">
                                        <asp:ListItem Text="Kit Log ID" Value="0" />
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Trans. No">
                        <ItemTemplate>
                            <%# Eval("OrderNo")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ship No" SortExpression="Quantity">
                        <ItemTemplate>
                            <span class="PopInventory" style="cursor: hand;" onclick="javascript:window.open('../Reports/ShipmentHistory.aspx?vikatakavi=<%# Eval("ShipNo") %>','<%# Eval("ShipNo") %>','height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');"
                                id='temp'>
                                <%# Eval("ShipNo")%>
                            </span>
                            <asp:HiddenField runat="server" ID="hdnOrderType" />
                            <asp:HiddenField ID="hdnShipNo" Value='<%# Eval("ShipNo") %>' runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product" SortExpression="SubProductSupplimentID">
                        <ItemTemplate>
                            <span class="PopInventory" style="cursor: hand;" onclick="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                                <%# Eval("SubProductName") %> </span>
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
                            <span class="PopInventory" style="cursor: hand;" onclick="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                                <%# Eval("ProductName")%>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Item No" SortExpression="Quantity">
                        <ItemTemplate>
                            <%# Eval("PutAwayQuantity")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="UOM" SortExpression="SUOM">
                        <ItemTemplate>
                            <%#Eval("UnitOfMeasureBySUOMName")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ageing">
                        <ItemTemplate>
                            <%#Eval("Ageing")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Available Qty">
                        <ItemTemplate>
                            <%#Eval("CurrentQty")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="To Warehouse">
                        <ItemTemplate>
                            <%#Eval("ToWarehouse")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Year">
                        <ItemTemplate>
                            <%# Eval("Year")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Week">
                        <ItemTemplate>
                            <%# Eval("Week")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Address1">
                        <ItemTemplate>
                            <%# Eval("Address1")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Address2">
                        <ItemTemplate>
                            <%# Eval("Address2")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="City">
                        <ItemTemplate>
                            <%# Eval("City")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Zip Code">
                        <ItemTemplate>
                            <%# Eval("ZipCode")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="State">
                        <ItemTemplate>
                            <%# Eval("State")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Country">
                        <ItemTemplate>
                            <%# Eval("Country")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Courier" SortExpression="Status">
                        <ItemTemplate>
                            <asp:DropDownList CssClass="xTextBox" AppendDataBoundItems="true" ID="ddlCourier"
                                runat="server">
                                <asp:ListItem Value="">Select Courier</asp:ListItem>
                            </asp:DropDownList>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Form">
                        <ItemTemplate>
                            <span onclick='<%# "javascript:" + ViewShip(Eval("OrderLineID").ToString()) %>'>
                            </a> Form
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <strong>No Goods to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
            <asp:Panel Visible="false" runat="server" ID="panelWSResult">
                <br />
                <span style="color: Red;">Below records are received from ISM service, Some among the
                    below are not recorded in WMS.
                    <br />
                    ** Make sure you have set UOM for all the products listed below. </span>
                <asp:GridView ID="gvwISMResult" AutoGenerateColumns="False" EnableViewState="false"
                    runat="server">
                    <Columns>
                        <asp:TemplateField>
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Order No">
                            <ItemTemplate>
                                <asp:Label ID="lblOrderNo" runat="server" Text='<%# Eval("OrderNum")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Ship No">
                            <ItemTemplate>
                                <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("ShipNo")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ProdCode">
                            <ItemTemplate>
                                <asp:Label ID="lblProdCode" runat="server" Text='<%# Eval("ProdCode")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ProdName">
                            <ItemTemplate>
                                <%# Eval("ProdName")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Quantity">
                            <ItemTemplate>
                                <asp:Label ID="lblQty" runat="server" Text='<%# Eval("Quantity")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ItemNo">
                            <ItemTemplate>
                                <asp:Label ID="lblItemNo" runat="server" Text='<%# Eval("ItemNo")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ComboProdCode">
                            <ItemTemplate>
                                <asp:Label ID="lblComboProdCode" runat="server" Text='<%# Eval("ComboProdCode")%>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Week">
                            <ItemTemplate>
                                <%# Eval("Week")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Year">
                            <ItemTemplate>
                                <%# Eval("Year")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ShipStatus">
                            <ItemTemplate>
                                <%# Eval("ShipStatus")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="IRID">
                            <ItemTemplate>
                                <%# Eval("IRID")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="IRName">
                            <ItemTemplate>
                                <%# Eval("IRName")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </asp:Panel>
            <br />
            <br />
            <asp:Panel runat="server" ID="panelButton">
                <table cellpadding="2" cellspacing="2" border="0">
                    <tr>
                        <td>
                            Process No
                            <asp:TextBox ID="txtBatchNo" ReadOnly="true" CssClass="xTextBox" runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <span style="display: none">LotNo
                                <asp:TextBox ID="txtLotNo" CssClass="xTextBox" runat="server"></asp:TextBox></span>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <span style="color: Red">Note: Please enter Process No to group the Shipment Picking/Packing.
                            </span>
                        </td>
                    </tr>
                </table>
                <br />
                <asp:Button ID="btnPickConfirm" Visible="false" CommandArgument="Picking" ToolTip="Proceed Picking"
                    Text="Proceed Picking" CssClass="xTextBox" runat="server" OnClick="btnPackedConfirm_Click" />
                <asp:Button ID="btnPackConfirm" Visible="false" CommandArgument="Packing" ToolTip="Proceed Packing"
                    Text="Proceed Packing" CssClass="xTextBox" runat="server" OnClick="btnPackedConfirm_Click" />
                <asp:Button ID="btnPacked" ToolTip="Proceed Picking" Text="Proceed Picking" Style="display: none;"
                    CssClass="xTextBox" runat="server" OnClick="btnPacked_Click" />
                <asp:Button ID="btnPack4Pack" ToolTip="Proceed Packing" Text="Proceed Packing" Style="display: none;"
                    CssClass="xTextBox" runat="server" OnClick="btnPacked4Packing_Click" />
                <asp:Button ID="btnPrint" OnClientClick="javascript:parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList.aspx\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>'); return false;"
                    ToolTip="Print or Export the Pick List" Text="Print/Export Picklist" CssClass="xTextBox"
                    runat="server" />&nbsp;
                <asp:Button ID="Button1" OnClientClick="javascript:parent.GetParentModelPopup1('Print Pick List','<iframe src=\'Outgoing/PrintPickingList1.aspx\' width=\'100%\' height=\'500px\' title=\'Print Picklist\' ></iframe>'); return false;"
                    ToolTip="Print or Export the Pick List" Text="Print/Export Picklist with LMID"
                    CssClass="xTextBox" runat="server" />&nbsp;
                <asp:Button ID="btnExport" runat="server" OnClientClick="javascript:getExcel();"
                    Class="xTextBox" Text="Export to Excel" />
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchTransfer" />
            <asp:AsyncPostBackTrigger ControlID="btnPacked" />
            <asp:AsyncPostBackTrigger ControlID="btnPackConfirm" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:Button ID="btnExport1" Style="display: none;" ToolTip="Export to Excel" Text="Export to Excel"
        CssClass="xTextBox" runat="server" OnClick="btnExport_Click" />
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
    <br />
    <asp:Button ID="btnGetQCform" OnClick="btnGetQCform_Click" runat="server" Style="display: none;" />
    <asp:HiddenField ID="hdnOrderid" runat="server" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cpFooter" runat="Server">
</asp:Content>
