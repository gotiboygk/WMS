<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="StockTake2.aspx.cs" Inherits="Reports_StockTake2" Title="Untitled Page" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginRequestHandler)
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler)
        function beginRequestHandler() {
            var btnConfirmChange = document.getElementById('<%= btnConfirmChange.ClientID %>');
            btnConfirmChange.disabled = true;
        }
        function endRequestHandler() {
            var btnSearch = document.getElementById('<%= btnConfirmChange.ClientID %>');
            btnConfirmChange.disabled = false;
        }
        function disableButtonOnClick(oButton) {
            oButton.disabled = true;
        }

        function ChangeCheckBoxState(id, checkState) {
            var cb = document.getElementById(id);
            if (cb != null)
                cb.checked = checkState;
        }

        function ChangeAllCheckBoxStates(checkState) {
            // Toggles through all of the checkboxes defined in the CheckBoxIDs array
            // and updates their value to the checkState input parameter
            if (CheckBoxIDs != null) {
                for (var i = 0; i < CheckBoxIDs.length; i++)
                    ChangeCheckBoxState(CheckBoxIDs[i], checkState);
            }
        }
        function ChangeHeaderAsNeeded() {
            // Whenever a checkbox in the GridView is toggled, we need to
            // check the Header checkbox if ALL of the GridView checkboxes are
            // checked, and uncheck it otherwise
            if (CheckBoxIDs != null) {
                // check to see if all other checkboxes are checked
                for (var i = 1; i < CheckBoxIDs.length; i++) {
                    var cb = document.getElementById(CheckBoxIDs[i]);
                    if (!cb.checked) {
                        // Whoops, there is an unchecked checkbox, make sure
                        // that the header checkbox is unchecked
                        ChangeCheckBoxState(CheckBoxIDs[0], false);
                        return;
                    }
                }
                // If we reach here, ALL GridView checkboxes are checked
                ChangeCheckBoxState(CheckBoxIDs[0], true);
            }
        }
    </script>

    <div class="Section1">
        Stock Take Report
    </div>
    <div>
        <table align="left" cellpadding="3" cellspacing="0" style="width: 100%">
            <tr>
                <td>
                    <asp:RadioButton ID="rdoFileUpload" runat="server" GroupName="SockiestSearch" />
                    <asp:Literal ID="ltlSelectPhyInRptToUpload" runat="server" Text="Please select a Physical In Report file (.xls) to upload :"></asp:Literal>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp; &nbsp;&nbsp;
                    <asp:FileUpload ID="FUUploadExcel" runat="server" Width="200px" CssClass="xTextBox" />
                    &nbsp;
                    <asp:RegularExpressionValidator ID="revFileType" runat="server" ControlToValidate="FUUploadExcel"
                        Display="Dynamic" ErrorMessage="Please select a .XLS file to upload." ValidationExpression="^.+\.((xls)|(XLS))$"
                        ValidationGroup="FileUpload" Visible="True" EnableViewState="False"></asp:RegularExpressionValidator>
                    <asp:Button ID="btnExportExcel" runat="server" CssClass="xTextBox" Text="Export To Excel"
                        OnClick="btnExportExcel_Click" Visible="false" />
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:RadioButton ID="rdoBatchUpload" runat="server" GroupName="SockiestSearch" />
                    <asp:Literal ID="ltlSelectBatchNoToUpload" runat="server" Text="Select a Batch No. to update : "></asp:Literal>
                    <br />
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp; &nbsp;&nbsp;
                    <asp:Literal ID="ltlStockTakeBatch" runat="server" Text="Stock Take Batch No"></asp:Literal>
                    <asp:DropDownList ID="ddlStockTakeBatch" runat="server" CssClass="xTextBox">
                    </asp:DropDownList>
                    <br />
                    <br />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btnUpload" runat="server" OnClick="btnUpload_Click" Text="Upload"
                        Font-Bold="true" ValidationGroup="FileUpload" CssClass="xTextBox" UseSubmitBehavior="false" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblError" runat="server" EnableViewState="False" ForeColor="Red" Visible="False"></asp:Label>
                    <asp:Label ID="lblMsg" runat="server" Text="Stock was updated successfully." ForeColor="#00CC00"
                        Visible="False" EnableViewState="False" Font-Bold="True"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblRemark1" runat="server" Font-Bold="true" Text="Remarks"></asp:Label>
                    <br />
                    <asp:Label ID="lblRemark2" runat="server" Text="1. For reports WITH Location ID, the 1st, 2nd and 3rd column names need to be ''ProdCode'', ''LocationID'' and ''PhysicalStockIn'' respectively."></asp:Label>
                    <br />
                    <asp:Button ID="btnDownloadLocTemp" runat="server" CssClass="xTextBox" OnClick="btnDownloadLocTemp_Click"
                        Text="Download Template (w Location)" />
                    <br />
                    <asp:Label ID="lblRemark3" runat="server" Text="2. For reports WITHOUT Location ID, the 1st and 2nd column names need to be ''ProdCode'' and ''PhysicalStockIn'' respectively."></asp:Label>
                    <br />
                    <asp:Button ID="btnDownloadTemp" runat="server" CssClass="xTextBox" OnClick="btnDownloadTemp_Click"
                        Text="Download Template (w/o Location)" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Panel ID="plTotalRecord" runat="server" Visible="False">
                        <asp:Label ID="lblTotalRecord" runat="server" Text="No. of records :" ForeColor="#0066CC"></asp:Label>
                        <asp:Label ID="lblTotalRecordVal" runat="server" ForeColor="#0066CC"></asp:Label>
                        <br />
                        <asp:Label ID="lblBatchNo" runat="server" Text="Batch No :" ForeColor="#0066CC"></asp:Label>
                        <asp:Label ID="lblBatchNoVal" runat="server" ForeColor="#0066CC"></asp:Label>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="dgStockInfo" runat="server" BorderStyle="Solid" BorderWidth="1px"
                        CellPadding="3" CssClass="grid-view" GridLines="Vertical" AutoGenerateColumns="False"
                        PageSize="12" OnRowDataBound="dgStockInfo_RowDataBound" OnRowCreated="dgStockInfo_RowCreated"
                        OnPageIndexChanging="dgStockInfo_PageIndexChanging" AllowPaging="True">
                        <%--<PagerStyle HorizontalAlign="Left" ForeColor="Black" BackColor="#999999"></PagerStyle>--%>
                        <RowStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderStyle-Width="40px">
                                <ItemTemplate>
                                    <asp:CheckBox ID="cbStockAdjSelector" runat="server" />
                                </ItemTemplate>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="cbCheckAll" runat="server" />
                                </HeaderTemplate>
                                <HeaderStyle Width="40px"></HeaderStyle>
                            </asp:TemplateField>
                            <asp:BoundField DataField="ProdCode" HeaderText="Product Code" />
                            <asp:BoundField DataField="LID" HeaderText="Storage ID" Visible="False" />
                            <asp:BoundField DataField="StockIn" HeaderText="Shippable Stock" />
                            <asp:BoundField DataField="OtherStockInQty" HeaderText="Non Shippable Stock" />
                            <asp:BoundField DataField="Other" HeaderText="Intermediate Stock" />
                            <asp:BoundField DataField="Total" HeaderText="Total" />
                            <asp:BoundField DataField="PhysicalIn" HeaderText="Physical In" />
                            <asp:BoundField DataField="Difference" HeaderText="Diff." />
                            <asp:TemplateField Visible="False" HeaderText="Location ID">
                                <ItemTemplate>
                                    <asp:Label ID="lblLocationId" runat="server"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remark">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtRemark" runat="server" CssClass="xTextBox" MaxLength="100" Width="150"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <HeaderStyle HorizontalAlign="Center" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Panel ID="plConfirmChange" runat="server" Visible="False">
                        <p>
                            <asp:Label ID="lblConfirmChange" runat="server" Text="The stock take is successfully loaded.
                                Click Confirm Button for making changes to the selected items, or Click Cancel Button to exit."
                                EnableViewState="False"></asp:Label>
                            <br />
                            <asp:Button ID="btnConfirmChange" runat="server" Text="Confirm" ValidationGroup="ConfirmChange"
                                OnClick="btnConfirmChange_Click" CssClass="xTextBox" UseSubmitBehavior="false" />
                            &nbsp;
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" EnableViewState="False" OnClick="btnCancel_Click"
                                CssClass="xTextBox" CausesValidation="false" />
                            <asp:Literal ID="litArrayCheckBoxIDs" runat="server"></asp:Literal>
                        </p>
                    </asp:Panel>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cpFooter" runat="Server">
</asp:Content>
