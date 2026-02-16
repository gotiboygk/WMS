<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="Add2KittingExtra.aspx.cs" Inherits="QI.UI.Admin.Admin_Kitting_Add2Kitting_1level" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Kitting</div>
    <br />
    <table cellpadding="0" cellspacing="0" border="0" width="100%">
        <tr>
            <td width="70px">
                Finished Product &nbsp;
            </td>
            <td>
                <asp:DropDownList ID="ddlProductName" OnSelectedIndexChanged="ddlProduct_SelectedIndexChanged"
                    onchange="flipflop(this.value);" DataTextField="DefaultLookUpText" DataValueField="ProductSupplimentID"
                    EnableViewState="true" AutoPostBack="true" AppendDataBoundItems="true" runat="server"
                    CssClass="xTextBox">
                    <asp:ListItem Value="">Search Products(By Name)</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
                    runat="server" TargetControlID="ddlProductName" />
                <asp:DropDownList ID="ddlProductCode" onchange="flipflop(this.value);setTimeout('__doPostBack(\'ctl00$MainContent$ddlProductName\',\'\')', 0)"
                    DataTextField="ProductID" DataValueField="ProductSupplimentID" EnableViewState="true"
                    AppendDataBoundItems="true" runat="server" CssClass="xTextBox">
                    <asp:ListItem Value="">Search By Code</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
                &nbsp;
                <asp:UpdatePanel ID="updPanelQty" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        Quantity &nbsp;
                        <asp:TextBox ID="txtComboQty" Width="35px" Text="1" CssClass="xTextBox" runat="server"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revComboQty" EnableClientScript="true" SetFocusOnError="true"
                            ValidationExpression=".{1,10}$" ControlToValidate="txtComboQty" Display="None"
                            ErrorMessage=" Field is greater than 10 characters" runat="server" />
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevComboQty" TargetControlID="revComboQty"
                            HighlightCssClass="xError" />
                        <asp:CompareValidator ID="cvComboQty" EnableClientScript="true" SetFocusOnError="true"
                            Display="None" ControlToValidate="txtComboQty" Operator="DataTypeCheck" Type="Integer"
                            ErrorMessage=" Please enter a valid Numerical Value" runat="server" />
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvComboQty" TargetControlID="cvComboQty"
                            HighlightCssClass="xError" />
                        <asp:CompareValidator ID="cvAboveZero" EnableClientScript="true" SetFocusOnError="true"
                            Display="None" ControlToValidate="txtComboQty" Operator="GreaterThanEqual" Type="Integer"
                            ErrorMessage="Please enter atleast 1 unit." runat="server" ValueToCompare="1" />
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAboveZero" TargetControlID="cvAboveZero"
                            HighlightCssClass="xError" />
                        <asp:RequiredFieldValidator ID="rfvComboQty" runat="server" ErrorMessage="Please Enter Finished good quantity"
                            Display="None" ControlToValidate="txtComboQty" SetFocusOnError="true" EnableClientScript="true">
                        </asp:RequiredFieldValidator>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vrfvComboQty" runat="server" TargetControlID="rfvComboQty"
                            HighlightCssClass="xError">
                        </ajaxToolkit:ValidatorCalloutExtender>
                        <asp:Label ID="hdnQtyMax" runat="server" Visible="false"></asp:Label>
                        <asp:Button ID="btnSave" Text="Complete Kitting" CausesValidation="true" CssClass="xTextBox"
                            runat="server" ToolTip="Kit and Save the product" OnClick="btnSave_Click" />
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="ddlProductName" />
                        <asp:AsyncPostBackTrigger ControlID="btnAdd" />
                    </Triggers>
                </asp:UpdatePanel>
                <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" SelectMethod="GetProductSuppliments"
                    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                &nbsp
                <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
                    DynamicLayout="true">
                    <ProgressTemplate>
                        <img border="0" src="../Images/Global/ProgressIndicator.gif" />
                    </ProgressTemplate>
                </asp:UpdateProgress>
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Label runat="server" ForeColor="Red" ID="lblMsg"></asp:Label>
            <br />
            <br />
            <table cellpadding="0" visible="false" runat="server" id="tblBOM" cellspacing="0"
                border="0" width="100%">
                <tr>
                    <td colspan="2">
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
                                        <%# Eval("ProductSupplimentByProductID.ProductName").ToString() + " (" + Eval("ProductSupplimentByProductID.ProductID").ToString() + " )"%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Parent">
                                    <ItemTemplate>
                                        <%# Eval("ProductSupplimentByAssemblyID.ProductName").ToString() + " (" + Eval("ProductSupplimentByAssemblyID.ProductID").ToString() + " )"%>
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
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="ddlProductName" />
            <asp:AsyncPostBackTrigger ControlID="btnAdd" />
        </Triggers>
    </asp:UpdatePanel>
    <table cellpadding="0" cellspacing="0" border="0" width="100%">
        <tr>
            <td width="70px">
                Component&nbsp;
            </td>
            <td>
                <asp:DropDownList ID="ddlProductName1" onchange="flipflop1(this.value);" DataTextField="DefaultLookUpText"
                    DataValueField="ProductSupplimentID" EnableViewState="true" AppendDataBoundItems="true"
                    runat="server" CssClass="xTextBox">
                    <asp:ListItem Value="">Search Products(By Name)</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlProductName1" />
                <asp:DropDownList ID="ddlProductCode1" onchange="flipflop1(this.value);" DataTextField="ProductID"
                    DataValueField="ProductSupplimentID" EnableViewState="true" AppendDataBoundItems="true"
                    runat="server" CssClass="xTextBox">
                    <asp:ListItem Value="">Search By Code</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="ListSearchExtender3" runat="server" TargetControlID="ddlProductCode1" />
                Qty for each Finished Good
                <asp:TextBox ValidationGroup="vg11" ID="txtComponentQty" Width="35px" Text="1" CssClass="xTextBox"
                    runat="server"></asp:TextBox>
                <asp:RegularExpressionValidator ValidationGroup="vg11" ID="revComponentQty" EnableClientScript="true"
                    SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtComponentQty"
                    Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevComponentQty" TargetControlID="revComponentQty"
                    HighlightCssClass="xError" />
                <asp:CompareValidator ID="cvComponentQty" ValidationGroup="vg11" EnableClientScript="true"
                    SetFocusOnError="true" Display="None" ControlToValidate="txtComponentQty" Operator="DataTypeCheck"
                    Type="Integer" ErrorMessage=" Please enter a valid Numerical Value" runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvComponentQty" TargetControlID="cvComponentQty"
                    HighlightCssClass="xError" />
                <asp:RequiredFieldValidator ValidationGroup="vg11" ID="rfvComponentQty" runat="server"
                    ErrorMessage="Please enter Component Quantity per each finished good" Display="None"
                    ControlToValidate="txtComponentQty" SetFocusOnError="true" EnableClientScript="true">
                </asp:RequiredFieldValidator>
                <ajaxToolkit:ValidatorCalloutExtender ID="vrfvComponentQty" runat="server" TargetControlID="rfvComponentQty"
                    HighlightCssClass="xError">
                </ajaxToolkit:ValidatorCalloutExtender>
                <asp:Button ID="btnAdd" ValidationGroup="vg11" Text="Add a Component" CssClass="xTextBox"
                    runat="server" ToolTip="Add a componet" OnClick="btnAdd_Click" />
            </td>
        </tr>
    </table>

    <script language="javascript" type="text/javascript">
        function flipflop(src) {
            document.getElementById("ctl00_MainContent_txtComboQty").value = "1";
            document.getElementById("ctl00_MainContent_ddlProductCode").value = src;
            document.getElementById("ctl00_MainContent_ddlProductName").value = src;
        }

        function flipflop1(src) {
            document.getElementById("ctl00_MainContent_ddlProductCode1").value = src;
            document.getElementById("ctl00_MainContent_ddlProductName1").value = src;
        }
  
    </script>

</asp:Content>
