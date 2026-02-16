<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="New.aspx.cs" Inherits="QI.UI.Admin.Admin_BOM_New" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Bill of Material</div>
    <p>
        Fields with <span class="compulsary">*</span> are required.</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <strong>
                <asp:Label ID="lblBOM" runat="server"></asp:Label><%-----Alt Product:--%>
                <asp:Label ID="lblAltProduct" runat="server"></asp:Label></strong>
            <br />
            <br />
            <%--<table style="border-collapse: collapse" class="DetailsView" cellspacing="2" cellpadding="0"
                border="1">
                <tbody>
                    <tr>
                        <td>
                            <asp:Label ID="lblProduct" runat="server" Text=""></asp:Label>
                            <span class="compulsary">*</span>
                        </td>
                        <td nowrap="nowrap">
                            <asp:DropDownList ID="ddlProducts" ValidationGroup="vg1" runat="server" CssClass="xTextBox"
                                AppendDataBoundItems="true" onchange="flipflop(this.value);" EnableViewState="true"
                                DataValueField="ProductSupplimentID" DataTextField="DefaultLookUpText">
                                <asp:ListItem Value="">-- Select Product By Name --</asp:ListItem>
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductIDList" runat="server"
                                TargetControlID="ddlProducts" QueryTimeout="2000" PromptCssClass="ListSearchExtenderPrompt">
                            </ajaxToolkit:ListSearchExtender>
                            <asp:DropDownList ID="ddlProductID" ValidationGroup="vg1" runat="server" onchange="flipflop(this.value);"
                                CssClass="xTextBox" AppendDataBoundItems="true" EnableViewState="true" DataValueField="ProductSupplimentID"
                                DataTextField="ProductID">
                                <asp:ListItem Value="">-- Select Product By Code --</asp:ListItem>
                            </asp:DropDownList>
                            <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductID"
                                QueryTimeout="2000" PromptCssClass="ListSearchExtenderPrompt">
                            </ajaxToolkit:ListSearchExtender>

                            <script language="javascript" type="text/javascript">
                                function flipflop(src) {
                                    document.getElementById("ctl00_MainContent_ddlProductID").value = src;
                                    document.getElementById("ctl00_MainContent_ddlProducts").value = src;
                                }
 
                            </script>

                            <asp:RequiredFieldValidator ValidationGroup="vg1" ID="rfvProducts" runat="server"
                                ErrorMessage=" Please Select a Product" Display="None" ControlToValidate="ddlProducts"
                                SetFocusOnError="true" EnableClientScript="true">
                            </asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender ID="vrfvProducts" runat="server" TargetControlID="rfvProducts"
                                HighlightCssClass="xError">
                            </ajaxToolkit:ValidatorCalloutExtender>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Quantity <span class="compulsary">*</span>
                        </td>
                        <td>
                            <asp:TextBox ValidationGroup="vg1" ID="txtQty" runat="server" CssClass="xTextBox"
                                MaxLength="10" TextMode="SingleLine" Rows="1" Columns="6" ReadOnly="false"></asp:TextBox>
                            <asp:CompareValidator ValidationGroup="vg1" ID="CompareValidator1" EnableClientScript="true"
                                SetFocusOnError="true" Display="None" ControlToValidate="txtQty" Operator="GreaterThanEqual"
                                Type="Integer" ErrorMessage='Please enter Component quantity greater than 0.'
                                runat="server" ValueToCompare="1" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1"
                                TargetControlID="CompareValidator1" HighlightCssClass="xError" />
                            <asp:RequiredFieldValidator ValidationGroup="vg1" ID="rfvQty" runat="server" ErrorMessage=" Enter The Quantity"
                                Display="None" ControlToValidate="txtQty" SetFocusOnError="true" EnableClientScript="true">
                            </asp:RequiredFieldValidator>
                            <ajaxToolkit:ValidatorCalloutExtender ID="vrfvQty" runat="server" TargetControlID="rfvQty"
                                HighlightCssClass="xError">
                            </ajaxToolkit:ValidatorCalloutExtender>
                            <asp:RegularExpressionValidator ID="revQty" runat="server" ErrorMessage=" Field is greater than 10 characters"
                                Display="None" ControlToValidate="txtQty" SetFocusOnError="true" EnableClientScript="true"
                                ValidationExpression=".{1,10}$">
                            </asp:RegularExpressionValidator>
                            <ajaxToolkit:ValidatorCalloutExtender ID="vrevQty" runat="server" TargetControlID="revQty"
                                HighlightCssClass="xError">
                            </ajaxToolkit:ValidatorCalloutExtender>
                            <asp:CompareValidator ID="cvQty" runat="server" ErrorMessage=" Please enter a valid Integer datatype"
                                Display="None" ControlToValidate="txtQty" SetFocusOnError="true" EnableClientScript="true"
                                Type="Integer" Operator="DataTypeCheck"></asp:CompareValidator>
                            <ajaxToolkit:ValidatorCalloutExtender ID="vcvQty" runat="server" TargetControlID="cvQty"
                                HighlightCssClass="xError">
                            </ajaxToolkit:ValidatorCalloutExtender>
                        </td>
                    </tr>
                    <tr>
                        <div runat="server" id="forceaddlink">
                            <td>
                                Force Update
                            </td>
                            <td>
                                <asp:CheckBox runat="server" ID="chkforceupdate" Visible="true" Checked="false" />
                                <asp:LinkButton ID="linkForceAdd" ValidationGroup="vg2" CausesValidation="false"
                                    runat="server" OnClick="ForceAdd"></asp:LinkButton>
                                &nbsp;&nbsp;&nbsp; <a href='javascript:StepForceAdd();'>ADD</a>
                        </div>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Button ID="btnAdd" ValidationGroup="vg1" Text="Add New Level Item" CausesValidation="true"
                                CssClass="xTextBox" runat="server" ToolTip="Add New Level" OnClick="btnAdd_Click" />
                            &nbsp;<asp:Button ID="btnCancel" Text="Cancel" CausesValidation="true" CssClass="xTextBox"
                                runat="server" ToolTip="Cancels the Current Operations" OnClick="btnCancel_Click" />
                            &nbsp;<asp:Button ID="btnBack" Text="Back" CausesValidation="true" CssClass="xTextBox"
                                runat="server" ToolTip="It takes You to BOM List" OnClick="btnBack_Click" />
                        </td>
                    </tr>
                </tbody>
            </table>--%>
            <br />
            <div>
                <asp:TreeView ID="tvBOM" runat="server" OnSelectedNodeChanged="tvBOM_SelectedNodeChanged"
                    ExpandDepth="0" PopulateNodesFromClient="true" ShowLines="true" ShowExpandCollapse="true"
                    OnTreeNodePopulate="tvBOM_TreeNodePopulate">
                </asp:TreeView>
            </div>
            <asp:HiddenField ID="hdnParentid" runat="server" Value="0"></asp:HiddenField>
            <asp:HiddenField ID="hdnAssemblyid" runat="server" Value="0"></asp:HiddenField>
            <asp:HiddenField ID="hdnFunction" runat="server" Value=""></asp:HiddenField>
            <asp:HiddenField ID="hdnItemName" runat="server" Value=""></asp:HiddenField>
            <asp:LinkButton ID="lntPost" ValidationGroup="vg2" CausesValidation="false" runat="server"
                OnClick="lntPost_Click"></asp:LinkButton>
            </asp:ImageMap>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:Button ID="btnRefresh" Style="display: none;" runat="server" CausesValidation="false"
        CssClass="xTextBox" Text="Refresh" OnClick="btnRefresh_Click" />

    <script language="javascript" type="text/javascript">
        function RefreshProd() {
            document.getElementById("ctl00_MainContent_btnRefresh").click();
        }
    </script>

    <%-- <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
    SelectMethod="GetProductSuppliments"
    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>--%>

    <script language="javascript" type="text/javascript">
        function Step(srcid, parentid, fn, itemname) {
            var flag = true;
            if (fn == "DELETE")
                if (!confirm("Do you want to delete '" + itemname + "' from BOM structure?"))
                flag = false;

            if (flag) {
                document.getElementById("ctl00_MainContent_hdnParentid").value = srcid;
                document.getElementById("ctl00_MainContent_hdnAssemblyid").value = parentid;
                document.getElementById("ctl00_MainContent_hdnFunction").value = fn;
                document.getElementById("ctl00_MainContent_hdnItemName").value = itemname;
                WebForm_DoPostBackWithOptions(new WebForm_PostBackOptions('ctl00$MainContent$lntPost', '', true, '', '', false, true));
            }
        }
        function StepForceAdd() {
            var flag = true;
            if (!confirm("Are you sure to Force Adding the selected product into BOM Stucture?"))
                flag = false;

            if (flag) {
                WebForm_DoPostBackWithOptions(new WebForm_PostBackOptions('ctl00$MainContent$linkForceAdd', '', true, '', '', false, true));
            }
            else
                alert("Your choose is No to add into bom structure!");

        }
    </script>

</asp:Content>
