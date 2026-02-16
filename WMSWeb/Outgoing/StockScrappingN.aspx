<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="StockScrappingN.aspx.cs" Inherits="QI.UI.Admin.StockScrapping" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />

    <script language="javascript" type="text/javascript">
        function callConfirm() {
            parent.GetParentModelPopup1('Confirm Picklist', '<iframe src=\'Outgoing/ViewPickListN.aspx?isRep=1&chld_id=' + window.frameElement.id + '\' width=\'100%\' height=\'500px\' title=\'Confirm the picklist\' ></iframe>');
        }        
        function Call_eventPick() {
            document.getElementById("ctl00_MainContent_btnPacked").click();
        }

    </script>

    <div class="Section">
        Stock Scrapping</div>
    <asp:UpdatePanel runat="server" ID="updPanel">
        <ContentTemplate>
            <asp:TextBox ID="txtProduct" CssClass="xTextBox" runat="server" Width="427px"></asp:TextBox>
            <ajaxToolkit:AutoCompleteExtender ID="aceProduct" runat="server" TargetControlID="txtProduct"
                MinimumPrefixLength="1" EnableCaching="true" CompletionSetCount="20" CompletionListItemCssClass="autocomplete_listItem"
                CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" DelimiterCharacters=";,:">
            </ajaxToolkit:AutoCompleteExtender>
            <ajaxToolkit:TextBoxWatermarkExtender ID="TBWE" runat="server"
                TargetControlID="txtProduct"
                WatermarkText="Enter Product name here"
                WatermarkCssClass="xTextBox" />
            <table cellpadding="4" cellspacing="4" border="0">
                <tr>
                    <td>
                        Remarks
                    </td>
                    <td>
                        <asp:TextBox ID="txtDocumentReference" ReadOnly="false" Columns="50" Rows="2" Height="50px"
                            TextMode="MultiLine" MaxLength="30" CssClass="xTextBox" runat="server" />
                        <asp:RegularExpressionValidator ID="revDocumentReference" EnableClientScript="true"
                            SetFocusOnError="true" ValidationExpression=".{1,300}$" ControlToValidate="txtDocumentReference"
                            Display="None" ErrorMessage=" Field is greater than 300 characters" runat="server" />
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevDocumentReference" TargetControlID="revDocumentReference"
                            HighlightCssClass="xError" />
                        <asp:CompareValidator ID="cvDocumentReference" EnableClientScript="true" SetFocusOnError="true"
                            Display="None" ControlToValidate="txtDocumentReference" Operator="DataTypeCheck"
                            Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvDocumentReference" TargetControlID="cvDocumentReference"
                            HighlightCssClass="xError" />
                    </td>
                </tr>

                <tr>
                    <td>
                        Custom Description
                    </td>
                    <td>
                        <asp:TextBox ID="txtExternal" MaxLength="30" Width="150px" CssClass="xTextBox" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Deducted Quantity:
                    </td>
                    <td>
                        <asp:TextBox ID="txtQty" runat="server" CssClass="xTextBox"></asp:TextBox>
                    </td>
                    <asp:RegularExpressionValidator ID="revtxtQty" EnableClientScript="true" SetFocusOnError="true"
                        ValidationExpression=".{1,13}$" ControlToValidate="txtQty" Display="None" ErrorMessage=" Field is greater than 13 characters"
                        runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcerevtxtQty" TargetControlID="revtxtQty"
                        HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvtxtQty" EnableClientScript="true" SetFocusOnError="true"
                        Display="None" ControlToValidate="txtQty" Operator="DataTypeCheck" Type="Integer"
                        ErrorMessage=" Please enter a valid integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcecvtxtQty" TargetControlID="cvtxtQty"
                        HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAboveZero" EnableClientScript="true" SetFocusOnError="true"
                        Display="None" ControlToValidate="txtQty" Operator="GreaterThanEqual" Type="Integer"
                        ErrorMessage="Please enter at least 1 unit." runat="server" ValueToCompare="1" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAboveZero" TargetControlID="cvAboveZero"
                        HighlightCssClass="xError" />
                    <asp:RequiredFieldValidator ID="rfvQty" runat="server" ErrorMessage="Please enter quantity"
                        Display="None" ControlToValidate="txtQty" SetFocusOnError="true" EnableClientScript="true">
                    </asp:RequiredFieldValidator>
                    <ajaxToolkit:ValidatorCalloutExtender ID="vrfvQty" runat="server" TargetControlID="rfvQty"
                        HighlightCssClass="xError">
                    </ajaxToolkit:ValidatorCalloutExtender>
                </tr>
                <tr>
                    <td>
                        Deduct from RepOffice Stock
                    </td>
                    <td>
                        <asp:CheckBox ID="chkRepOffice" runat="server" />
                    </td>
                </tr>
            </table>
            <br />
            <br />
            <asp:Button ID="btnPackConfirm" ToolTip="Manual Picking" Text="Manual Picking" CssClass="xTextBox"
                runat="server" OnClick="btnPackedConfirm_Click" />
            <asp:Button Visible="true" ID="btnConfirm" OnClientClick="this.style.display ='none'; if (!Page_ClientValidate('')) { this.style.display ='inline'; return false;} if (!confirm('Do you want to decrease stock by scrapping?')) { this.style.display ='inline'; return false;}"
                Text="Confirm Deduct AutoSelect" CausesValidation="false" CssClass="xTextBox"
                runat="server" ToolTip="Confirm the stock scrapping to decrease the stock" OnClick="btnPacked_Click" />
            <asp:Button ID="btnPacked" ToolTip="Proceed Picking" Text="Proceed Picking" Style="display: none;"
                CssClass="xTextBox" runat="server" OnClick="btnPacked_Click" />
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnPacked" />
            <asp:AsyncPostBackTrigger ControlID="btnPackConfirm" />
        </Triggers>
    </asp:UpdatePanel>
        <ajaxToolkit:UpdatePanelAnimationExtender ID="updPnlExtender" runat="server" TargetControlID="updPanel">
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
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
</asp:Content>
