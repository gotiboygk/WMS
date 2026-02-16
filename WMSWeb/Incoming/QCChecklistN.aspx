<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="QCChecklistN.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_QC_checklist" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        QC Zone</div>
    <p>
    </p>
    <table cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                Search By
                <asp:DropDownList ID="ddlSearch" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSearch_SelectedIndexChanged">
                    <asp:ListItem>PO No</asp:ListItem>
                    <asp:ListItem>Transaction ID</asp:ListItem>
                    <asp:ListItem>Receive Date</asp:ListItem>
                    <asp:ListItem>Document Ref</asp:ListItem>
                    <asp:ListItem>External Ref</asp:ListItem>
                    <asp:ListItem>AWB No</asp:ListItem>
                    <asp:ListItem>Supplier</asp:ListItem>
                    <asp:ListItem>Batch No</asp:ListItem>
                    <asp:ListItem>Lot No</asp:ListItem>
                </asp:DropDownList>
                <asp:UpdatePanel ID="updPanelSearch" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:TextBox ID="txtSearch" runat="server"></asp:TextBox>
                        <asp:Image Visible="false" ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                        <ajaxToolkit:CalendarExtender Enabled="false" ID="calOrderDate" EnabledOnClient="true"
                            EnableViewState="false" CssClass="MyCalendar" runat="server" TargetControlID="txtSearch"
                            PopupButtonID="imgOrderDate" />
                        <asp:RegularExpressionValidator ValidationGroup="vgsearch" ID="revOrderDate" EnableClientScript="true"
                            SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtSearch"
                            Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate"
                            HighlightCssClass="xError" />
                        <asp:CompareValidator Enabled="false" ValidationGroup="vgsearch" ID="cvOrderDate"
                            EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSearch"
                            Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date"
                            runat="server" />
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate"
                            HighlightCssClass="xError" />
                        <asp:RequiredFieldValidator ValidationGroup="vgsearch" ID="rfvSearch" EnableClientScript="true"
                            SetFocusOnError="true" ControlToValidate="txtSearch" Display="None" ErrorMessage="Please Enter Search Value"
                            runat="server" />
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvDate" TargetControlID="rfvSearch"
                            HighlightCssClass="xError" />
                        <asp:DropDownList ID="ddlSuppliers" Visible="false" DataTextField="DefaultLookUpText"
                            DataValueField="SupplierID" EnableViewState="true" runat="server" CssClass="xTextBox"
                            AppendDataBoundItems="true">
                            <asp:ListItem Value="">Select Supplier</asp:ListItem>
                        </asp:DropDownList>
                        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlSuppliers" />
                        <asp:RequiredFieldValidator Enabled="false" ValidationGroup="vgsearch" ID="rfvSuppliers"
                            runat="server" ErrorMessage="Please Select a Supplier" Display="None" ControlToValidate="ddlSuppliers"
                            SetFocusOnError="true" EnableClientScript="true">
                        </asp:RequiredFieldValidator>
                        <ajaxToolkit:ValidatorCalloutExtender ID="vrfvProducts" runat="server" TargetControlID="rfvSuppliers"
                            HighlightCssClass="xError">
                        </ajaxToolkit:ValidatorCalloutExtender>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="ddlSearch" />
                    </Triggers>
                </asp:UpdatePanel>
                
            <ajaxToolkit:UpdatePanelAnimationExtender ID="UpdatePanelAnimationExtender1" runat="server" TargetControlID="updPanelSearch">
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
            </td>
            <td>
                &nbsp;
                <asp:Button OnClick="btnSearch_Click" ID="btnSearch" ValidationGroup="vgsearch" CssClass="xTextBox"
                    runat="server" Text="Search" />
                &nbsp;
                <asp:Button runat="server" ID="btnAll" Text="Search All" CssClass="xTextBox" OnClick="btnAll_Click" />
            </td>
        </tr>
    </table>
    <p>
    </p>
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID,OrderHeaderID"
        AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1"
        CssClass="grid-view" OnRowCreated="gvwOrderLine_RowCreated" OnRowCommand="gvwOrderLine_RowCommand"
        OnDataBound="gvwOrderLine_DataBound" OnRowDataBound="gvwOrderLine_RowDataBound" OnPageIndexChanging="gvwOrderLine_PageIndexChanging" AllowPaging ="true" PageSize= "20" >
        <Columns>
            <asp:TemplateField>
                <HeaderTemplate>
                    <input id="chkAll" onclick="CheckAll(this);" type="checkbox" />
                </HeaderTemplate>
                <ItemStyle HorizontalAlign="Center" />
                <ItemTemplate>
                    <asp:CheckBox onclick="CheckChanged();" ID="chkCheck" runat="server" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Ship No">
                <ItemTemplate>
                    <%#Eval("ShipNo")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Trans ID">
                <ItemTemplate>
                    <%#Eval("TransNo")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product Code">
                <ItemTemplate>
                    <%#Eval("ProductCode")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product">
                <ItemTemplate>
                    <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                        <%#Eval("ProductName")%>
                    </a>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Qty" SortExpression="Quantity" ItemStyle-Wrap="false">
                <ItemTemplate>
                    <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Sub Product" SortExpression="SubProductSupplimentID">
                <ItemTemplate>
                    <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                        <%#Eval("SubProductName")%>
                    </a>
                    <asp:Label Visible="false" ID="lblSubQuantity" Text='<%# Eval("SubQuantity") %>'
                        runat="server"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Subproduct Qty" SortExpression="Quantity">
                <ItemTemplate>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Username">
                <ItemTemplate>
                    <%# GetUserName(Eval("UserID")) %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Date">
                <ItemTemplate>
                    <%# Eval("Date") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Batch No">
                <ItemTemplate>
                    <%# Eval("BatchNo") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Lot No">
                <ItemTemplate>
                    <%# Eval("LotNo") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="QC Completed" SortExpression="Quantity">
                <ItemTemplate>
                    <%# Eval("QCQty") %>
                    <%#Eval("UnitOfMeasure")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="QC Qty" ItemStyle-Wrap="false">
                <ItemTemplate>
                    <asp:TextBox ID="txtQuantity" runat="server" ReadOnly="false" Columns="6" Rows="1"
                        TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" />
                    <%#Eval("UnitOfMeasure")%>
                    <asp:RegularExpressionValidator ID="revQuantity" EnableClientScript="true" SetFocusOnError="true"
                        ValidationExpression=".{1,10}$" ControlToValidate="txtQuantity" Display="None"
                        ErrorMessage=" Field is greater than 10 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevQuantity" TargetControlID="revQuantity"
                        HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvQuantity" EnableClientScript="true" SetFocusOnError="true"
                        Display="None" ControlToValidate="txtQuantity" Operator="DataTypeCheck" Type="Integer"
                        ErrorMessage=" Please enter a valid Integer datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvQuantity" TargetControlID="cvQuantity"
                        HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvQty" EnableClientScript="true" SetFocusOnError="true"
                        Display="None" ControlToValidate="txtQuantity" Operator="LessThanEqual" Type="Integer"
                        ErrorMessage='<%# String.Format("You can not pick more than {0} Items for QC check",Convert.ToInt32(Eval("SubQuantity")) - Convert.ToInt32(Eval("QCQty"))) %>'
                        runat="server" ValueToCompare='<%# String.Format("{0}",Convert.ToInt32(Eval("SubQuantity")) - Convert.ToInt32(Eval("QCQty"))) %>' />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvQty" TargetControlID="cvQty"
                        HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvAboveZero" EnableClientScript="true" SetFocusOnError="true"
                        Display="None" ControlToValidate="txtQuantity" Operator="GreaterThanEqual" Type="Integer"
                        ErrorMessage="You can not putaway less than 1 unit." runat="server" ValueToCompare="1" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAboveZero" TargetControlID="cvAboveZero"
                        HighlightCssClass="xError" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="QC Note">
                <ItemTemplate>
                    <asp:TextBox ID="txtLineInfo" ReadOnly="false" Text='<%# Bind("LineInfo") %>' Columns="25"
                        Rows="2" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox" runat="server" />
                    <asp:RegularExpressionValidator ID="revLineInfo" EnableClientScript="true" SetFocusOnError="true"
                        ValidationExpression=".{1,2147483647}$" ControlToValidate="txtLineInfo" Display="None"
                        ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLineInfo" TargetControlID="revLineInfo"
                        HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvLineInfo" EnableClientScript="true" SetFocusOnError="true"
                        Display="None" ControlToValidate="txtLineInfo" Operator="DataTypeCheck" Type="String"
                        ErrorMessage=" Please enter a valid String datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLineInfo" TargetControlID="cvLineInfo"
                        HighlightCssClass="xError" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <strong>No Received Goods to show.</strong>
        </EmptyDataTemplate>
    </asp:GridView>
    </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnGenerate" />
        </Triggers>
    </asp:UpdatePanel>
    
    <ajaxToolkit:UpdatePanelAnimationExtender ID="updPnlExtender" runat="server" TargetControlID="updPanelGrid">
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
    
    <br />
    <asp:Button ID="btnGenerate" ToolTip="Proceed to QC" Text="Proceed to QC" CssClass="xTextBox"
        runat="server" OnClick="btnGenerate_Click" />
    &nbsp;
    <asp:Button Visible="false" ID="btnPrint" OnClientClick="javascript:parent.GetParentModelPopup1('QC Picklist (All)','<iframe src=\'Incoming/PrintQCchecklist.aspx\' width=\'100%\' height=\'500px\' title=\'Print QC Checklist\' ></iframe>'); return false;"
        ToolTip="Print QC Picklist" Text="Print QC Picklist" CssClass="xTextBox" runat="server" />&nbsp;
    &nbsp;
    <asp:Button Visible="false" ID="btnSelectivePrint" ToolTip="Print QC Picklist" Text="Print QC Picklist"
        CssClass="xTextBox" runat="server" />&nbsp; &nbsp;<asp:Button ID="btnDownload" CssClass="xTextBox"
            Text="Download QC form" runat="server" OnClick="btnDownload_Click"></asp:Button>
    <asp:ObjectDataSource ID="objOrderLine" runat="server" SelectMethod="GetOrderLines"
        SelectCountMethod="GetOrderLinesCount" TypeName="QI.BLL.WMS.OrderLine">
        <SelectParameters>
            <asp:Parameter Name="status" Type="String" DefaultValue="Received" />
            <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <script language="javascript" type="text/javascript">

        function CheckAll(checkAllBox) {
            //var frm = document.forms['aspnetForm'];         
            var ChkState = checkAllBox.checked;

            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                    e.checked = ChkState;

            }

        }

        function CheckChanged() {
            // var frm = document.forms['aspnetForm'];                             
            var boolAllChecked;
            boolAllChecked = true;

            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                    if (e.checked == false) {
                    boolAllChecked = false;
                    break;
                }
            }

            if (boolAllChecked == false) {
                document.getElementById("chkAll").checked = false;
            }
            else {
                document.getElementById("chkAll").checked = true;

            }
        }
    </script>

</asp:Content>
