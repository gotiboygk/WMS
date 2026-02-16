<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    Async="true" CodeFile="Add2unKitting1Level.aspx.cs" Inherits="QI.UI.Admin.Admin_Kitting_Add2Kitting_1level" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Un-kitting</div>
    <br />
    <div id="divNonprint">
        <asp:Button ID="btnClose" OnClientClick="parent.CloseParentModelPopup();" Text="Close"
            CssClass="xTextBox" runat="server" />
    </div>
    <table cellpadding="0" cellspacing="0" border="0" width="100%">
        <tr>
            <td width="70px">
                Finished Product &nbsp;
            </td>
            <td>
                <asp:DropDownList ID="ddlProductName" OnSelectedIndexChanged="ddlProduct_SelectedIndexChanged"
                    onchange="flipflop(this.value);" DataTextField="ProdName" DataValueField="ProdSuppID"
                    EnableViewState="true" AutoPostBack="true" AppendDataBoundItems="true" runat="server"
                    CssClass="xTextBox">
                    <asp:ListItem Value="">Search Products(By Name)</asp:ListItem>
                </asp:DropDownList>
                <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
                    runat="server" TargetControlID="ddlProductName" />
                <asp:DropDownList ID="ddlProductCode" onchange="flipflop(this.value);setTimeout('__doPostBack(\'ctl00$MainContent$ddlProductName\',\'\')', 0)"
                    DataTextField="ProdCode" DataValueField="ProdSuppID" EnableViewState="true" AppendDataBoundItems="true"
                    runat="server" CssClass="xTextBox">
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
                        <asp:HiddenField ID="hdnQtyMax" Value="0" runat="server"></asp:HiddenField>
                        <asp:Button ID="btnSave" Text="Add to Un-Kitting list" CausesValidation="true" CssClass="xTextBox"
                            runat="server" ToolTip="Kit and Save the product" OnClick="btnSave_Click" />
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="ddlProductName" />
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
                            OnRowDataBound="gvwInventoryCombo_RowDataBound">
                            <Columns>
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
                                <asp:TemplateField HeaderText="Released Qty">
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
        </Triggers>
    </asp:UpdatePanel>

    <script language="javascript" type="text/javascript">
 function flipflop(src)
 {
    document.getElementById("ctl00_MainContent_txtComboQty").value = "1";
    document.getElementById("ctl00_MainContent_ddlProductCode").value= src;
    document.getElementById("ctl00_MainContent_ddlProductName").value= src;
 }
  
    </script>

</asp:Content>
