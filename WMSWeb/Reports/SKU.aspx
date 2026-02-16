<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="SKU.aspx.cs" Inherits="QI.UI.Admin.Admin_SKU_Report" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section1">
        SKU Report</div>
    <p>
    </p>
    <div id="divNonprint">
        Product
        <asp:DropDownList ID="ddlProductSupplimentProductSupplimentIDList" runat="server"
            DataTextField="DefaultLookUpText" DataValueField="ProductID" CssClass="xTextBox"
            AppendDataBoundItems="true" onchange="flipflop(this.value);">
            <asp:ListItem Value="">Select Product (By Name)</asp:ListItem>
            <asp:ListItem Value="ALL">ALL Products</asp:ListItem>
        </asp:DropDownList>
        <asp:RequiredFieldValidator ID="rfvProduct" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="ddlProductCode" Display="None" ErrorMessage="Select a Product."
            runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProduct" TargetControlID="rfvProduct"
            HighlightCssClass="xError" />
        <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
            runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />
        <asp:DropDownList onchange="flipflop(this.value);" ID="ddlProductCode" DataTextField="ProductID"
            DataValueField="ProductID" runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
            <asp:ListItem Value="">Select Product (By Code)</asp:ListItem>
            <asp:ListItem Value="ALL">ALL Products</asp:ListItem>
        </asp:DropDownList>
        <asp:RequiredFieldValidator ID="rfvProducr" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="ddlProductCode" Display="None" ErrorMessage=" Please Select Product"
            runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProducr" TargetControlID="rfvProducr"
            HighlightCssClass="xError" />
        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
        <br />
        <br />
        <asp:Button ID="btnSearch" Text="Search" runat="server" CausesValidation="true" CssClass="xTextBox"
            ToolTip="Search The Product Movement" OnClick="btnSearch_Click" />
        <asp:Button Style="display: none;" ID="btnExport" Text="Export to Excel" CausesValidation="false"
            CssClass="xTextBox" runat="server" ToolTip="Export The result to Excel" OnClick="btnExport_Click" />
        &nbsp;&nbsp;
        <asp:Button ID="btnPrint" OnClientClick="return printme();" ToolTip="Print" Text="Print"
            CssClass="xTextBox" runat="server" Visible="False" />&nbsp;
        <br />
        <br />
    </div>
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:GridView OnDataBound="gvwSKU_DataBound" OnRowCommand="gvwSKU_RowCommand" OnRowCreated="gvwSKU_RowCreated"
                ID="gvwSKU" runat="server" BorderWidth="0px" CellPadding="3" CellSpacing="1"
                CssClass="grid-view" OnRowDataBound="gvwSKU_RowDataBound">
                <EmptyDataTemplate>
                    <strong>No SKU product to show.</strong>
                </EmptyDataTemplate>
                <Columns>
                    <asp:TemplateField HeaderText="SNo">
                        <ItemTemplate>
                            <strong>
                                <%# Container.DataItemIndex +1 %>
                            </strong>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" />
            <asp:PostBackTrigger ControlID="btnExport" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>

    <script language="javascript" type="text/javascript">
        function flipflop(src) {
            document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
            document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value = src;
        }

        function hideshow(src) {
            document.getElementById("ctl00_MainContent_btnExport").style.display = src;
        }
    </script>

    <script language="javascript" type="text/javascript">
        function printme() {
            document.getElementById("divNonprint").style.display = "none";
            window.print();
            document.getElementById("divNonprint").style.display = "inline";
            return false;
        }
    </script>

</asp:Content>
