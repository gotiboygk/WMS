<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="PackingLabel.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_PackingLabel" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Packing Labels</div>
    <p>
    </p>
    <div id="divNonprint">
        <asp:Button ID="btnPrint" OnClientClick="javascript:return printme();" ToolTip="Print Packing Labels"
            Text="Print" CssClass="xTextBox" runat="server" />&nbsp;
        <asp:Button ID="btnClose" OnClientClick="parent.CloseParentModelPopup();" Text="Close"
            CssClass="xTextBox" runat="server" />
    </div>

    <script language="javascript" type="text/javascript">

        function printme() {
            document.getElementById("divNonprint").style.display = "none";
            window.print();
            document.getElementById("divNonprint").style.display = "inline";
            return false;
        }
    </script>

    <div style="text-align: center;">
        <asp:GridView ID="gvwOrderHeader" ShowHeader="false" runat="server" DataKeyNames="OrderHeaderID"
            AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1"
            CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated" OnRowCommand="gvwOrderHeader_RowCommand"
            OnDataBound="gvwOrderHeader_DataBound" Width="200" OnRowDataBound="gvwOrderHeader_RowDataBound">
            <RowStyle HorizontalAlign="left" />
            <Columns>
                <asp:TemplateField HeaderText="Packing Labels" SortExpression="OrderNo">
                    <ItemStyle HorizontalAlign="left" />
                    <ItemTemplate>
                        <table cellpadding="0" cellspacing="0" border="0" width="100%">
                            <tr>
                                <td width="60" nowrap="nowrap">
                                    <strong>IRID</strong>
                                </td>
                                <td nowrap="nowrap">
                                    <asp:Label ID="lblIRID" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td nowrap="nowrap">
                                    <strong>Ship No</strong>
                                </td>
                                <td nowrap="nowrap">
                                    <%# Eval("OrderLinesByOrderHeaderID[0].ShipNo")%>
                                </td>
                            </tr>
                            <tr>
                                <td nowrap="nowrap">
                                    <strong>Order No</strong>
                                </td>
                                <td nowrap="nowrap">
                                    <%# Eval("OrderNo")%>
                                </td>
                            </tr>
                            <tr align="left" nowrap="nowrap">
                                <td>
                                    <strong>Package ID</strong>
                                </td>
                                <td nowrap="nowrap">
                                    <%# Eval("OrderHeaderID")%>
                                </td>
                            </tr>
                            <tr>
                                <td nowrap="nowrap">
                                    <strong>Product</strong>
                                </td>
                                <td align="left" nowrap="nowrap">
                                    <%--                                    <%#Convert.ToBoolean(Eval("IsBOM")) ? Eval("OrderLinesByOrderHeaderID[0].ProductSupplimentByProductSupplimentID.ProductName").ToString() 
                                        + " (" + Eval("OrderLinesByOrderHeaderID[0].ProductSupplimentByProductSupplimentID.ProductID").ToString() + ")" : 
                                                                            Eval("OrderLinesByOrderHeaderID[0].ProductSupplimentBySubProductSupplimentID.ProductName").ToString() 
                                                                                                                + " (" + Eval("OrderLinesByOrderHeaderID[0].ProductSupplimentBySubProductSupplimentID.ProductID").ToString() + ")"%>--%>
                                </td>
                            </tr>
                            <tr align="left">
                                <td>
                                    <strong>
                                        <%# Convert.ToBoolean(Eval("IsBOM")) ? "Summary" : ""%></strong>
                                </td>
                                <td>
                                    <%# Convert.ToBoolean(Eval("IsBOM")) ? GetSummary(Eval("OrderLinesByOrderHeaderID")) : ""%>
                                </td>
                            </tr>
                            <tr align="center">
                                <td colspan="2" align="left">
                                    <asp:Image ID="imgBarcode1" Width="200" Height="150" ImageUrl='<%# @"~/BarcodeFetch.ashx?vikatakavi=" + Eval("OrderNo").ToString() %>'
                                        runat="server" />
                                </td>
                            </tr>
                        </table>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <RowStyle HorizontalAlign="Center" />
            <EmptyDataTemplate>
                <strong>No Orders to show.</strong>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>
    <asp:ObjectDataSource ID="objOrderHeader" runat="server" SelectMethod="GetOrderHeadersByOrderlineStatus"
        TypeName="QI.BLL.WMS.OrderHeader">
        <SelectParameters>
            <asp:Parameter Name="Status" Type="String" DefaultValue="Packed" />
            <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />
            <asp:Parameter Name="orderTypeID" Type="Int32" DefaultValue="2" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <br />
    &nbsp;

    <script language="javascript" type="text/javascript">
        function ViewShip(src) {
            parent.GetParentModelPopup1("Shipment View", "<iframe src='Outgoing/SOPackingView.aspx?vikatakavi=" + src + "' width='900px' height='500px' title='Shipment Packing' ></iframe>");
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
