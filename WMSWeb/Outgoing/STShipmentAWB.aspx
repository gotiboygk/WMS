<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    EnableEventValidation="false" CodeFile="STShipmentAWB.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_SO2PAck_AWB" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Update AWB</div>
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
                DataTextField="DefaultLookUpText" DataValueField="ProductSupplimentID" EnableViewState="false"
                CssClass="xTextBox" AppendDataBoundItems="true" onchange="flipflop(this.value);">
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
    </p>
    <asp:FileUpload CssClass="xTextBox" ID="fuExcel" runat="server" />
    &nbsp;
    <asp:Button ID="btnUpdate" CssClass="xTextBox" Text="Update AWB" runat="server" OnClick="btnUpdate_Click">
    </asp:Button>
    &nbsp;<asp:Button ID="btnDownload" CssClass="xTextBox" Text="Download AWB Template"
        runat="server" OnClick="btnDownload_Click"></asp:Button>
    <br />
    <br />
    <asp:Panel Visible="false" ID="panelExcel" runat="server" Width="100%">
        <asp:GridView ID="gvwShinoStatus" runat="server" OnRowCreated="gvwOrderHeader_RowCreated"
            OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
            BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowDataBound="gvwShinoStatus_RowDataBound">
        </asp:GridView>
        <br />
        <br />
    </asp:Panel>
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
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
                            <asp:Button ID="btnView" Visible='<%# this.IsInRole(QI.Modules.ST_Update_AWB, QI.AccessLevel.ReadAccess) %>'
                                ToolTip="View The Order Status" Text="View" CssClass="xTextBox" runat="server"
                                OnClientClick='<%# ViewShip(Eval("OrderHeaderID").ToString()) %>' />&nbsp;
                            <asp:Button ID="btnPrint" OnClientClick='<%# String.Format(@"return PrintingLabels(""{0}"");",Eval("OrderHeaderID").ToString()) %>'
                                ToolTip="Print Packing Labels" Text="Print DO" CssClass="xTextBox" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="CustomKit">
                        <ItemTemplate>
                            <asp:CheckBox ID="ckbCusKit" runat="server" Enabled="false" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Trans No" SortExpression="OrderNo">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.OrderNo") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ship No" SortExpression="IsBOM">
                        <ItemTemplate>
                            <%#Convert.ToBoolean(Eval("OrderHeaderByOrderHeaderID.IsBOM")) ? Eval("OrderHeaderByOrderHeaderID.OrderNo").ToString() : Eval("ShipNo").ToString()%>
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
                    <asp:TemplateField HeaderText="Courier">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.CourierByCourierID.DefaultLookUpText")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Airway Bill No" SortExpression="IsBOM">
                        <ItemTemplate>
                            <asp:TextBox MaxLength="100" ID="txtAWB" CssClass="xTextBox" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <RowStyle HorizontalAlign="Center" />
                <EmptyDataTemplate>
                    <strong>No Orders to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchTransfer" />
            <asp:AsyncPostBackTrigger ControlID="btnConfirm" />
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
            <asp:Parameter Name="statusID" Type="Byte" DefaultValue="5" />
            <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />
            <asp:Parameter Name="orderTypeID" Type="Int32" DefaultValue="2" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <br />
    <asp:Button ID="btnConfirm" ToolTip="Update" Text="Save AWB details" CssClass="xTextBox"
        runat="server" OnClick="btnConfirm_Click" />&nbsp;
    <asp:Button ID="btnExport" ToolTip="Export to Excel" Text="Export to Excel" CssClass="xTextBox"
        runat="server" OnClick="btnExport_Click" />
    &nbsp;

    <script language="javascript" type="text/javascript">
        function ViewShip(src) {
            parent.GetParentModelPopup1("SO View", "<iframe src='Outgoing/SOPackingView.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='Sales Order' ></iframe>");
            return false;
        }

        function PrintingLabels(src) {
            parent.GetParentModelPopup1("Print Packing Labels", "<iframe src='Outgoing/PackingLabel.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='Print Packing Labels' ></iframe>");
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
