<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="CurrentStockReportN.aspx.cs" Inherits="Inventory_CurrentStockReport"
    Async="true" Title="Untitled Page" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginRequestHandler)
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler)
        function beginRequestHandler() {
            if (window.opener && !window.opener.closed) {
                window.opener.location.reload();
            }
            parent.GetActionBlockerModelPopupON();
        }
        function endRequestHandler() {
            parent.GetActionBlockerModelPopupOFF();
        }
        function disableButtonOnClick(oButton, sButtonText, sCssClass) {
            oButton.disabled = true;
        }
    </script>

    <div class="Section">
        Product Statistics</div>    
    <asp:Literal ID="ltlProduct" runat="server" Text="Product"></asp:Literal>
    <asp:TextBox ID="txtProduct" runat="server" CssClass="xTextBox" Width="450px"></asp:TextBox>
    <ajaxToolkit:AutoCompleteExtender ID="aceProduct" runat="server" TargetControlID="txtProduct"
        MinimumPrefixLength="1" EnableCaching="true" CompletionSetCount="20" CompletionListItemCssClass="autocomplete_listItem"
        CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" DelimiterCharacters=";,:">
    </ajaxToolkit:AutoCompleteExtender>
    <ajaxToolkit:TextBoxWatermarkExtender ID="TBWE" runat="server" TargetControlID="txtProduct" WatermarkText="Enter Product name here"
        WatermarkCssClass="xTextBox" />

    <%--
    <asp:DropDownList ID="ddlProduct" runat="server" CssClass="xTextBox" DataTextField="ProdCodeName"
        DataValueField="ProdSuppID">
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseProduct" runat="server" TargetControlID="ddlProduct"
        QueryPattern="Contains">
    </ajaxToolkit:ListSearchExtender>
    --%>
    &nbsp;
    <br />
    <br />
    Batch No
    <asp:TextBox ID="txtBatchNo" runat="server" CssClass="xTextBox"></asp:TextBox>
    <asp:DropDownList ID="ddlBatchNo" runat="server" CssClass="xTextBox">
        <asp:ListItem Value="">Select Here</asp:ListItem>
    </asp:DropDownList>
    &nbsp; Lot No
    <asp:TextBox ID="txtLotNo" runat="server" CssClass="xTextBox"></asp:TextBox>
    <asp:DropDownList ID="ddlLotNo" runat="server" CssClass="xTextBox">
        <asp:ListItem Value="">Select Here</asp:ListItem>
    </asp:DropDownList>
    <br />
    <br />
    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="xTextBox" ToolTip="Search"
        OnClick="btnSearch_Click" />
    &nbsp; &nbsp; &nbsp;
    <asp:Button ID="btnExport" runat="server" Text="Export to Excel" CssClass="xTextBox"
        ToolTip="Exports to Excel format" OnClick="btnExport_Click" />
    <br />
    <br />
    <div>
        <asp:UpdateProgress ID="ugGrid" runat="server" AssociatedUpdatePanelID="udpMain"
            DisplayAfter="0">
            <ProgressTemplate>
                <div>
                    <img alt="" border="0" src="../Images/Global/ProgressIndicator.gif" />
                </div>
            </ProgressTemplate>
        </asp:UpdateProgress>
        <asp:UpdatePanel ID="udpMain" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvResult" runat="server" CssClass="grid-view" 
                    AllowPaging="true" PageSize ="10" 
                    CellSpacing="1" CellPadding="3" BorderWidth="0px" AutoGenerateColumns="false"
                    OnRowCreated="gvResult_RowCreated" OnRowCommand="gvResult_RowCommand" 
                    OnDataBound="gvResult_DataBound" OnPageIndexChanged="gvResult_PageIndexChanged" OnPageIndexChanging="gvResult_PageIndexChanging">
                    <Columns>
                        <asp:BoundField HeaderText="SNo." DataField="RowNum" />
                        <asp:BoundField HeaderText="ProdCode" DataField="productid" />
                        <asp:BoundField HeaderText="ProdDesc" DataField="productdesc" />
                        <asp:BoundField HeaderText="Category" DataField="Category" />
                        <asp:BoundField HeaderText="Product Type" DataField="ProductType" />
                        <asp:BoundField HeaderText="Class Of Good" DataField="Class" />
                        <asp:BoundField HeaderText="Current Stock" DataField="CurrentStock" />
                        <asp:BoundField HeaderText="S/T In Qty" DataField="STinQty" />
                        <asp:BoundField HeaderText="Unloaded Qty" DataField="UnloadQty" />
                        <asp:BoundField HeaderText="QC Zone Qty" DataField="QCZoneQty" />
                        <asp:BoundField HeaderText="SO Qty" DataField="SOQty" />
                        <asp:BoundField HeaderText="S/T Out Qty" DataField="STOutQty" />
                        <asp:BoundField HeaderText="Cust. Pick Hold Qty" DataField="CustPickHoldQty" />
                        <asp:BoundField HeaderText="Total WMS Stock" DataField="Total" />
                        <asp:BoundField HeaderText="Status" DataField="Status" />
                    </Columns>
                    <EmptyDataTemplate>
                        No Record(s) Found.
                    </EmptyDataTemplate>
                </asp:GridView>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
            </Triggers>
        </asp:UpdatePanel>
        
        <asp:ObjectDataSource ID="objCurrentStock" runat="server" EnablePaging ="true"  
            TypeName="QI.BLL.Inventory.CurrentStockReport">
            <%--
            <SelectParameters>
                <asp:Parameter Name="userid" Type="Int32" />
                <asp:Parameter Name="whsuppid" Type="Int64" />
                <asp:Parameter Name="batchno" Type="String" />
                <asp:Parameter Name="lotno" Type="String" />
                <asp:Parameter Name="prodsuppid" Type="Int64" />
            </SelectParameters>
            --%>
        </asp:ObjectDataSource>
    </div>
</asp:Content>
