<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    Async="true" CodeFile="AddCKitting.aspx.cs" Inherits="Kitting_CKitting_AddCKitting"
    Title="Untitled Page" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        function flipflop(src) {
            document.getElementById("ctl00_MainContent_txtComboQty").value = "1";
            document.getElementById("<%= ddlProductName.ClientID %>").value = src;
            document.getElementById("<%= ddlProductCode.ClientID %>").value = src;
        }
        function flipflop1(src) {
            document.getElementById("<%= ddlProductName1.ClientID %>").value = src;
            document.getElementById("<%= ddlProductCode1.ClientID %>").value = src;
        }
    </script>

    <div class="Section">
        Custom Kitting</div>
    <br />
    <div id="divNonprint">
        <asp:Button ID="btnClose" runat="server" OnClientClick="parent.CloseParentModelPopup();"
            Text="Close" CssClass="xTextBox" CausesValidation="false" />
    </div>
    <asp:HiddenField ID="hdfMaxQuantity" runat="server" />
    <table cellpadding="0" cellspacing="0" border="0" width="100%">
        <tr>
            <td>
                <asp:Literal ID="ltlFinishedProduct" runat="server" Text="Finished Product" EnableViewState="false"></asp:Literal>
            </td>
            <td>
                <asp:DropDownList ID="ddlProductName" runat="server" CssClass="xTextBox" EnableViewState="false"
                    onchange="flipflop(this.value);">
                </asp:DropDownList>
                <asp:DropDownList ID="ddlProductCode" runat="server" CssClass="xTextBox" EnableViewState="false"
                    onchange="flipflop(this.value);">
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="lseProductName" runat="server" TargetControlID="ddlProductName" />
                <ajaxToolkit:ListSearchExtender ID="lseProductCode" runat="server" TargetControlID="ddlProductCode" />
                &nbsp;
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="xTextBox" ToolTip="Search Product for Kitting"
                    OnClick="btnSearch_Click" />
            </td>
        </tr>
        <tr>
            <td>
                <asp:Literal ID="ltlQuantity" runat="server" Text="Quantity to Kit" EnableViewState="false"></asp:Literal>
            </td>
            <td>
                <asp:TextBox ID="txtComboQty" runat="server" Width="35px" Text="1" CssClass="xTextBox"></asp:TextBox>
                &nbsp;
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="xTextBox" ToolTip="Complete Kitting"
                    OnClick="btnSave_Click" ValidationGroup="Save" />
                <asp:RegularExpressionValidator ID="revComboQty" runat="server" EnableClientScript="true"
                    SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtComboQty"
                    Display="None" ErrorMessage=" Field is greater than 10 characters" ValidationGroup="Save" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vrevComboQty" runat="server" TargetControlID="revComboQty"
                    HighlightCssClass="xError" />
                <asp:CompareValidator ID="cvComboQty" runat="server" EnableClientScript="true" SetFocusOnError="true"
                    Display="None" ControlToValidate="txtComboQty" Operator="DataTypeCheck" Type="Integer"
                    ErrorMessage=" Please enter a valid Numerical Value" ValidationGroup="Save" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vcvComboQty" runat="server" TargetControlID="cvComboQty"
                    HighlightCssClass="xError" />
                <asp:CompareValidator ID="cvAboveZero" EnableClientScript="true" SetFocusOnError="true"
                    Display="None" ControlToValidate="txtComboQty" Operator="GreaterThanEqual" Type="Integer"
                    ErrorMessage="Please enter at least 1 unit." runat="server" ValueToCompare="1"
                    ValidationGroup="Save" />
                <ajaxToolkit:ValidatorCalloutExtender ID="vcvAboveZero" runat="server" TargetControlID="cvAboveZero"
                    HighlightCssClass="xError" />
                <asp:RequiredFieldValidator ID="rfvComboQty" runat="server" ErrorMessage="Please Enter Finished good quantity"
                    Display="None" ControlToValidate="txtComboQty" SetFocusOnError="true" EnableClientScript="true"
                    ValidationGroup="Save">
                </asp:RequiredFieldValidator>
                <ajaxToolkit:ValidatorCalloutExtender ID="vrfvComboQty" runat="server" TargetControlID="rfvComboQty"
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
    <br />
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" alt="" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel ID="updPanel" runat="server" RenderMode="Inline" UpdateMode="Conditional">
        <ContentTemplate>
            <table cellpadding="0" cellspacing="0" border="0" width="100%">
                <tr>
                    <td>
                        <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
                    </td>
                </tr>
            </table>
            <br />
            <br />
            <asp:GridView ID="gvwInventoryCombo" runat="server" AutoGenerateColumns="False" BorderWidth="0px"
                CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwInventoryCombo_RowCreated"
                OnRowCommand="gvwInventoryCombo_RowCommand" OnDataBound="gvwInventoryCombo_DataBound"
                OnSelectedIndexChanged="gvwInventoryCombo_SelectedIndexChanged" OnRowDataBound="gvwInventoryCombo_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnSelect" ToolTip="Remove from the Order line" CommandName="Select"
                                Text="Remove" CssClass="xTextBox" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="SNo">
                        <ItemTemplate>
                            <%#  Container.DataItemIndex + 1 %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Component">
                        <ItemTemplate>
                            <%# Eval("ComboName").ToString() + " (" + Eval("ComboID").ToString() + " )"%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Parent">
                        <ItemTemplate>
                            <%# Eval("ParentName").ToString() + " (" + Eval("ParentID").ToString() + " )"%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Qty/Parent Prod">
                        <ItemTemplate>
                            <%# Eval("Qty")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Qty/Final Prod">
                        <ItemTemplate>
                            <%# Eval("RootQty")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Level in BOM">
                        <ItemTemplate>
                            <%# Eval("Level")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Available Qty">
                        <ItemTemplate>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Possible Kittings">
                        <ItemTemplate>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <strong>Add BOM products.</strong></EmptyDataTemplate>
            </asp:GridView>
            <br />
            <br />
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="btnAdd" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
    <table cellpadding="0" cellspacing="0" border="0" width="100%">
        <tr>
            <td>
                <asp:Literal ID="ltlComponent" runat="server" Text="Component"></asp:Literal>
            </td>
            <td>
                <asp:DropDownList ID="ddlProductName1" runat="server" CssClass="xTextBox" EnableViewState="false"
                    onchange="flipflop1(this.value);">
                </asp:DropDownList>
                <asp:DropDownList ID="ddlProductCode1" runat="server" CssClass="xTextBox" EnableViewState="false"
                    onchange="flipflop1(this.value);">
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="lseProductName1" runat="server" TargetControlID="ddlProductName1" />
                <ajaxToolkit:ListSearchExtender ID="lseProductCode1" runat="server" TargetControlID="ddlProductCode1" />
                <asp:Literal ID="ltlQtyFinishedGood" runat="server" Text="Qty for each Finished Good"
                    EnableViewState="false"></asp:Literal>
                <asp:TextBox ID="txtComponentQty" runat="server" Width="35px" Text="1" CssClass="xTextBox"></asp:TextBox>
                <asp:Button ID="btnAdd" runat="server" Text="Add a Component" CssClass="xTextBox"
                    ToolTip="Add a componet" OnClick="btnAdd_Click" />
            </td>
        </tr>
    </table>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cpFooter" runat="Server">
</asp:Content>
