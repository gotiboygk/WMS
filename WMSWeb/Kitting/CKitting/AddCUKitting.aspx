<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    Async="true" CodeFile="AddCUKitting.aspx.cs" Inherits="Kitting_CKitting_AddCUKitting"
    Title="Untitled Page" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        function flipflop(src) {
            document.getElementById('<%= txtQuantity.ClientID %>').value = "1";
            document.getElementById('<%= ddlProductName.ClientID %>').value = src;
            document.getElementById('<%= ddlProductCode.ClientID %>').value = src;
        }  
    </script>

    <div class="Section">
        Custom un-kitting</div>
    <br />
    <div id="divNonprint">
        <asp:Button ID="btnClose" runat="server" OnClientClick="parent.CloseParentModelPopup();"
            Text="Close" CssClass="xTextBox" CausesValidation="false" />
    </div>
    <table cellpadding="0" cellspacing="0" border="0" width="100%">
        <tr>
            <td>
                <asp:Literal ID="ltlFinishedProduct" runat="server" Text="Finished Product" EnableViewState="false"></asp:Literal>
            </td>
            <td>
                <asp:DropDownList ID="ddlProductName" runat="server" CssClass="xTextBox" AutoPostBack="true"
                    onchange="flipflop(this.value);" OnSelectedIndexChanged="ddlProductName_SelectedIndexChanged">
                </asp:DropDownList>
                <asp:DropDownList ID="ddlProductCode" runat="server" CssClass="xTextBox" AutoPostBack="true"
                    EnableViewState="false" onchange="flipflop(this.value);">
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="lseProductName" runat="server" TargetControlID="ddlProductName" />
                <ajaxToolkit:ListSearchExtender ID="lseProductCode" runat="server" TargetControlID="ddlProductCode" />
                <asp:UpdatePanel ID="updBomLot" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:DropDownList ID="ddlBomLotID" runat="server" CssClass="xTextBox" DataTextField="OrderNo"
                            DataValueField="bomlotid">
                        </asp:DropDownList>
                        <ajaxToolkit:ListSearchExtender ID="lseBomLotID" runat="server" TargetControlID="ddlBomLotID" />
                        <asp:RequiredFieldValidator ID="rfvBomLotID" runat="server" ErrorMessage="Please select valid Custom Kit Batch No."
                            Display="None" ControlToValidate="ddlBomLotID" SetFocusOnError="true" EnableClientScript="true"
                            ValidationGroup="Search"> </asp:RequiredFieldValidator>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceBomLotID" runat="server" TargetControlID="rfvBomLotID"
                            HighlightCssClass="xError">
                        </ajaxToolkit:ValidatorCalloutExtender>
                        &nbsp;
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="ddlProductName" EventName="SelectedIndexChanged" />
                        <asp:AsyncPostBackTrigger ControlID="ddlProductCode" />
                    </Triggers>
                </asp:UpdatePanel>
                &nbsp;
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="xTextBox" ToolTip="Search Product for Kitting"
                    OnClick="btnSearch_Click" ValidationGroup="Search" />
            </td>
        </tr>
        <tr>
            <td>
                <asp:Literal ID="ltlQuantity" runat="server" Text="Quantity to Un-Kit" EnableViewState="false"></asp:Literal>
            </td>
            <td>
                <asp:TextBox ID="txtQuantity" runat="server" Width="35px" Text="1" CssClass="xTextBox"></asp:TextBox>
                &nbsp;
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="xTextBox" ToolTip="Complete Un-Kitting"
                    OnClick="btnSave_Click" ValidationGroup="Save" />
                <asp:RegularExpressionValidator ID="revQuantity" runat="server" EnableClientScript="true"
                    SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtQuantity"
                    Display="None" ErrorMessage=" Field is greater than 10 characters" ValidationGroup="Save" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity" runat="server" TargetControlID="revQuantity"
                    HighlightCssClass="xError" />
                <asp:CompareValidator ID="cvQuantity" runat="server" EnableClientScript="true" SetFocusOnError="true"
                    Display="None" ControlToValidate="txtQuantity" Operator="DataTypeCheck" Type="Integer"
                    ErrorMessage=" Please enter a valid Numerical Value" ValidationGroup="Save" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity2" runat="server" TargetControlID="cvQuantity"
                    HighlightCssClass="xError" />
                <asp:CompareValidator ID="cvQuantity2" runat="server" EnableClientScript="true" SetFocusOnError="true"
                    Display="None" ControlToValidate="txtQuantity" Operator="GreaterThanEqual" Type="Integer"
                    ErrorMessage="Please enter at least 1 unit." ValueToCompare="1" ValidationGroup="Save" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity3" runat="server" TargetControlID="cvQuantity2"
                    HighlightCssClass="xError">
                </ajaxToolkit:ValidatorCalloutExtender>
                <asp:RequiredFieldValidator ID="rfvQuanttiy" runat="server" ErrorMessage="Please Enter Finished good quantity"
                    Display="None" ControlToValidate="txtQuantity" SetFocusOnError="true" EnableClientScript="true"
                    ValidationGroup="Save">
                </asp:RequiredFieldValidator>
                <ajaxToolkit:ValidatorCalloutExtender ID="vceQuantity4" runat="server" TargetControlID="rfvQuanttiy"
                    HighlightCssClass="xError">
                </ajaxToolkit:ValidatorCalloutExtender>
            </td>
        </tr>
        <tr>
            <td>
            </td>
            <td>
            </td>
        </tr>
    </table>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" alt="" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Label runat="server" ForeColor="Red" ID="lblMsg"></asp:Label>
            <br />
            <br />
            <table cellpadding="0" visible="false" runat="server" id="tblBOM" cellspacing="0"
                border="0" width="100%">
                <tr>
                    <td>
                        <br />
                        <asp:GridView ID="gvwInventoryCombo" runat="server" AutoGenerateColumns="false" BorderWidth="0px"
                            CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwInventoryCombo_RowCreated"
                            OnRowCommand="gvwInventoryCombo_RowCommand" OnDataBound="gvwInventoryCombo_DataBound">
                            <Columns>
                                <asp:BoundField DataField="Component" HeaderText="Component" />
                                <asp:BoundField DataField="Parent" HeaderText="Parent" />
                                <asp:BoundField DataField="CQty" HeaderText="Qty / Component" />
                                <asp:BoundField DataField="FGQty" HeaderText="Qty / Finish Goods" />
                                <asp:BoundField DataField="InvQty" HeaderText="Available Qty" />
                                <asp:BoundField DataField="InvQty1" HeaderText="Released Qty" />
                            </Columns>
                            <EmptyDataTemplate>
                                <strong>Add BOM products.</strong></EmptyDataTemplate>
                        </asp:GridView>
                        <br />
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cpFooter" runat="Server">
</asp:Content>
