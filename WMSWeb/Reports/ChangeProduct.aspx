<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="ChangeProduct.aspx.cs" Inherits="QI.UI.Admin.Admin_Inventory_Reports_ChangeProduct" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section1">
        Product Change</div>
    <p>
    </p>
    <div id="divNonprint">
        Product
        <asp:DropDownList ID="ddlProductSupplimentProductSupplimentIDList" runat="server"
            DataTextField="DefaultLookUpText" DataValueField="ProductID" CssClass="xTextBox"
            AppendDataBoundItems="true" onchange="flipflop(this.value);">
            <asp:ListItem Value="">Select Product (By Name)</asp:ListItem>
        </asp:DropDownList>
        <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
            runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />
        <asp:RequiredFieldValidator ID="rfvProduct" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="ddlProductCode" Display="None" ErrorMessage="Select a Product."
            runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProduct" TargetControlID="rfvProduct"
            HighlightCssClass="xError" />
        <asp:DropDownList onchange="flipflop(this.value);" ID="ddlProductCode" DataTextField="ProductID"
            DataValueField="ProductID" runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
            <asp:ListItem Value="">Select Product (By Code)</asp:ListItem>
        </asp:DropDownList>
        <asp:RequiredFieldValidator ID="rfvProducr" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="ddlProductCode" Display="None" ErrorMessage=" Please Select Product"
            runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProducr" TargetControlID="rfvProducr"
            HighlightCssClass="xError" />
        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
        <br />
        <br />
        &nbsp; 
        From
        <asp:TextBox ID="txtFromDate" runat="server" Columns="10" CssClass="xTextBox" />
        <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
        <asp:RequiredFieldValidator ID="rfvFromDate" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="txtFromDate" Display="None" ErrorMessage=" Please enter From Date"
            runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvFromDate" TargetControlID="rfvFromDate"
            HighlightCssClass="xError" />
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
        <asp:Image ID="imgShipmentDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
        <asp:RequiredFieldValidator ID="rfvToDate" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="txtToDate" Display="None" ErrorMessage=" Please enter To Date"
            runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvToDate" TargetControlID="rfvToDate"
            HighlightCssClass="xError" />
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
        <asp:Button ID="btnGo" Text="Search" CausesValidation="true" CssClass="xTextBox"
            runat="server" ToolTip="Search The Product Movement" OnClick="btnGo_Click" />
        <asp:Button Style="display: none;" ID="btnExport" Text="Export to Excel" CausesValidation="false"
            CssClass="xTextBox" runat="server" ToolTip="Export The result to Excel" OnClick="btnExport_Click" />
        &nbsp;&nbsp;
        <asp:Button ID="btnPrint" OnClientClick="return printme();" ToolTip="Print" Text="Print"
            CssClass="xTextBox" runat="server" />&nbsp;
        <br />
        <br />
    </div>
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:GridView OnDataBound="gvwUser_DataBound" OnRowCommand="gvwUser_RowCommand" OnRowCreated="gvwUser_RowCreated"
                ID="gvwStockMovement" runat="server" BorderWidth="0px" CellPadding="3" CellSpacing="1"
                CssClass="grid-view" OnRowDataBound="gvwStockMovement_RowDataBound">
                <EmptyDataTemplate>
                    <strong>No outstanding shipment to show.</strong>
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
            <asp:AsyncPostBackTrigger ControlID="btnGo" />
            <asp:PostBackTrigger ControlID="btnExport" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" alt="" />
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
