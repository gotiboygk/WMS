<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="PutawayN.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_Putway" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        QC putaway</div>
    <p>
    </p>
    <p>
    </p>
    <table cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td>
                Batch No
                <asp:TextBox ID="txtBatchNo" runat="server"></asp:TextBox>
                &nbsp; Lot No
                <asp:TextBox ID="txtLotNo" runat="server"></asp:TextBox>
            </td>
            <td>
                <asp:Button OnClick="btnSearch_Click" ID="btnSearch" ValidationGroup="vgsearch" CssClass="xTextBox"
                    runat="server" Text="Search" />
                &nbsp;
                <asp:Button runat="server" ID="btnAll" Text="Search All" CssClass="xTextBox" OnClick="btnSearch1_Click" />
            </td>
        </tr>
        <tr>
            <td>
                Search By
                <asp:DropDownList ID="ddlSearch" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSearch_SelectedIndexChanged">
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
                        <asp:RegularExpressionValidator ValidationGroup="vgsearch1" ID="revOrderDate" EnableClientScript="true"
                            SetFocusOnError="true" ValidationExpression=".{1,20}$" ControlToValidate="txtSearch"
                            Display="None" ErrorMessage=" Field is greater than 20 characters" runat="server" />
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate"
                            HighlightCssClass="xError" />
                        <asp:CompareValidator Enabled="false" ValidationGroup="vgsearch1" ID="cvOrderDate"
                            EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtSearch"
                            Operator="DataTypeCheck" Type="Date" ErrorMessage=" Please enter a valid Date"
                            runat="server" />
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate"
                            HighlightCssClass="xError" />
                        <asp:RequiredFieldValidator ValidationGroup="vgsearch1" ID="rfvSearch" EnableClientScript="true"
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
                        <asp:RequiredFieldValidator Enabled="false" ValidationGroup="vgsearch1" ID="rfvSuppliers"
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
             <ajaxToolkit:UpdatePanelAnimationExtender ID="updPnlSearchExtender" runat="server" TargetControlID="updPanelSearch">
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
                <asp:Button OnClick="btnSearchDate_Click" ID="btnSearchDate" ValidationGroup="vgsearch1"
                    CssClass="xTextBox" runat="server" Text="Search" />
                &nbsp;
            </td>
        </tr>
    </table>
    <p>
    </p>
    <br />
    <br />
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" AutoGenerateColumns="False"
        BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderLine_RowCreated"
        OnRowCommand="gvwOrderLine_RowCommand" 
        OnDataBound="gvwOrderLine_DataBound" OnRowDataBound="gvwOrderLine_RowDataBound" 
        onpageindexchanging="gvwOrderLine_PageIndexChanging" AllowPaging="true" PageSize="20">
        <RowStyle Height="50px" />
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
            <asp:TemplateField>
                <ItemTemplate>
                    <a class="PopInventory" href="<%# ViewShip1(Eval("OrderLineID").ToString()) %>">Barcode</a>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product" SortExpression="ProductSupplimentID">
                <ItemTemplate>
                    <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                        <%#Eval("Product")%>
                    </a>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Qty" SortExpression="Quantity">
                <ItemTemplate>
                    <%# Eval("Quantity") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Sub Product" SortExpression="SubProductSupplimentID">
                <ItemTemplate>
                    <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                        <%#Eval("SubProduct")%>
                    </a>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Sub prod Qty <br>-------<br /> Putaway Qty" SortExpression="Quantity">
                <ItemStyle HorizontalAlign="center" />
                <ItemTemplate>
                    <%# Eval("SubQuantity") %>
                    <br />
                    -------<br />
                    <%# Eval("PutAwayQuantity") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Putaway Qty">
                <ItemTemplate>
                    <asp:HiddenField ID="hdnQty" Value='<%# String.Format("{0}", Convert.ToInt32(Eval("SubQuantity")) - Convert.ToInt32(Eval("PutAwayQuantity"))) %>'
                        runat="server" />
                    <asp:HiddenField ID="hdnUOMCount" Value='<%# Eval("ProductUOMListLength") %>'
                        runat="server" />
                    <asp:HiddenField ID="hdnReceiveQty" Value="0" runat="server" />
                    <asp:HiddenField ID="hdnDefaultUOM" Value='<%# Eval("StorageUOM") %>'
                        runat="server" />
                    <table cellpadding="0" cellspacing="0" border="0" width="100%">
                        <asp:Repeater ID="rptUOM" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <%# Eval("DefaultLookUpText")%>
                                        (<%# Eval("UpdatedBy") %>)
                                    </td>
                                    <td align="right">
                                        <asp:TextBox ID="txtQuantity" onblur="calculate(this.id);" ReadOnly="false" Columns="6"
                                            Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server" />
                                        <asp:HiddenField ID="hdnFactor" Value='<%# Eval("UpdatedBy") %>' runat="server" />
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </table>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Storage Type<br>-------<br>Location">
                <ItemTemplate>
                    <asp:UpdatePanel ID="updPanelLoc" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div>
                                <asp:DropDownList ID="ddlStorageType" DataTextField="DataText"
                                    DataValueField="DataValue" AutoPostBack="True" EnableViewState="true" runat="server"
                                    CssClass="xTextBox" OnSelectedIndexChanged="ddlStorageType_SelectedIndexChanged"
                                    AppendDataBoundItems="true">
                                    <asp:ListItem Value="">Select Here</asp:ListItem>
                                </asp:DropDownList>
                                <br />
                                <asp:DropDownList ID="ddlLocation" Visible="false" DataTextField="DataText"
                                    DataValueField="DataValue" AutoPostBack="False" EnableViewState="true" runat="server"
                                    CssClass="xTextBox" AppendDataBoundItems="true">
                                    <asp:ListItem Value="">Auto Location</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <ajaxToolkit:UpdatePanelAnimationExtender ID="updPanelLocSearchExtender" runat="server" TargetControlID="updPanelLoc">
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
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Stock Type">
                <ItemTemplate>
                    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:DropDownList runat="server" ID="ddlStockType"
                                DataTextField="DataText" DataValueField="DataValue" AutoPostBack="True"
                                EnableViewState="true" CssClass="xTextBox" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlStockType_SelectedIndexChanged">
                                <asp:ListItem Value="">Select Here</asp:ListItem>
                            </asp:DropDownList>
                            <br />
                            <asp:DropDownList ID="ddlSubStockType" Visible="false" DataTextField="DataText"
                                DataValueField="DataValue" EnableViewState="true" runat="server" CssClass="xTextBox">
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <ajaxToolkit:UpdatePanelAnimationExtender ID="updPanelSearchExtender" runat="server" TargetControlID="updPanel">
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
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Batch No">
                <ItemTemplate>
                    <%# Eval("BatchNo")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Lot No">
                <ItemTemplate>
                    <%# Eval("LotNo")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Expiry Date">
                <ItemTemplate>
                    <%# Eval("Description")%>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <strong>No Goods to show.</strong>
        </EmptyDataTemplate>
    </asp:GridView>
    
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnPutaway" />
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
    <div id="divNonprint">
        <asp:Button ID="btnPutaway" Font-Bold="true" ToolTip="Proceed Put way" Text="Proceed Put Away"
            CssClass="xTextBox" runat="server" OnClick="btnPutaway_Click" />&nbsp;
        <asp:Button ID="btnUnloadList" ToolTip="Unload List" Text="View Unload List" CssClass="xTextBox"
            runat="server" OnClick="btnUnloadList_Click" />&nbsp;
        <asp:Button ID="btnPrint" ToolTip="Putaway list" Text="View QC Putaway List" CssClass="xTextBox"
            runat="server" />&nbsp;
        <asp:Button ID="btnPutawayLMID" ToolTip="Putaway LMID" Text="View QC Putaway LMID"
            CssClass="xTextBox" runat="server" />&nbsp;
    </div>

    <asp:ObjectDataSource ID="objOrderLine" runat="server" SelectMethod="GetPutawayList"
        TypeName="QI.BLL.WMS.OrderLine">
        <SelectParameters>
            <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />
            <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" Type="Int64" />
        </SelectParameters>
    </asp:ObjectDataSource>


    <script language="javascript" type="text/javascript">

        function PrintBarcode(src) {
            //parent.GetParentModelPopup1("Print Barcode","<iframe src='Incoming/SplitOrder.aspx?&vikatakavi=" + src + "' width='100%' height='500px' title='PO received details' ></iframe>"); 
            window.open("../Reports/PrintLMID1.aspx?vikatakavi=" + src, src, "height=window.availHeight, width=220px,scrollbars=yes, toolbar=no,location=no, resizable=0");

        }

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

        function printme() {
            document.getElementById("divNonprint").style.display = "none";
            window.print();
            document.getElementById("divNonprint").style.display = "inline";
            return false;
        }
        function CheckSpace(src) {
        }

        function CheckSpace1(src) {
            var gcntrl = "ctl00_MainContent_gvwOrderLine_" + src + "_";

            var qty = 0;
            var lspace = 0;
            var pspace = 0;

            if (document.getElementById(gcntrl + "txtQuantity").value != "")
                qty = document.getElementById(gcntrl + "txtQuantity").value;

            if (document.getElementById(gcntrl + "hdnSpaceRequired").value != "")
                pspace = document.getElementById(gcntrl + "hdnSpaceRequired").value;

            if (document.getElementById(gcntrl + "ddlLocation").value != "") {
                lspace = document.getElementById(gcntrl + "ddlLocation").value;

                lspaceArr = lspace.split("$");
                if (lspaceArr.length == 2) {
                    if (parseFloat(qty) * parseFloat(pspace) > parseFloat(lspaceArr[1])) {
                        //document.getElementById(gcntrl+"ddlLocation").value ="";
                        alert("You have insufficient space at selected location.");
                    }
                }
            }
            else {
                document.getElementById(gcntrl + "ddlLocation").value = "";
            }

        }


        function calculate(src) {

            var tempCntlSrc = src.split("rptUOM");
            var count = document.getElementById(tempCntlSrc[0] + "hdnUOMCount").value;
            var pendingQty = document.getElementById(tempCntlSrc[0] + "hdnQty").value;
            var reg = new RegExp("^[1-9][0-9]*$");


            var eventRaiser = 1;
            var Qty = 0;
            var factor = 1;
            var factor1 = 1;
            var factor2 = 1;
            var factor3 = 1;

            for (var k = 0; k < parseInt(count); k++) {
                if (src == tempCntlSrc[0] + "rptUOM_ctl0" + k + "_txtQuantity") {
                    eventRaiser = k;
                    Qty = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl0" + k + "_txtQuantity").value;
                    k = parseInt(count);
                }
            }
            //if (Qty < 0) {
                //alert("Can not input negative value");
                //document.getElementById(src).focus();
            //}

            //kerry 07/18/2011
            if (Qty.length >= 2) {
                if (!reg.test(Qty)) {                    
                    alert("Putaway Quantity is not in correct format!");
                    document.getElementById(src).focus();
                    return;
                }
            }
            
            
            if (isNaN(Qty)) {
                document.getElementById(src).value = "0";
                calculate(src);
                //document.getElementById(src).focus();
            }
            else if (Qty == "") {
                document.getElementById(src).value = "0";
                calculate(src);
                //document.getElementById(src).focus();
            }
            else {
                if (Qty == "")
                    Qty = 0;
                document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = 0;
                if (parseInt(count) == 1) {
                    if (parseInt(pendingQty) < parseInt(Qty)) {
                        alert("You can not putaway more than " + pendingQty + " Unit/s.");
                        document.getElementById(src).focus();
                    }
                    else {
                        document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
                    }
                    //factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;          
                }

                if (parseInt(count) == 2) {
                    factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;
                    factor1 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_hdnFactor").value;

                    var qty1 = 0;
                    var qty2 = 0;
                    var qty3 = 0;
                    var qty4 = 0;

                    if (parseInt(eventRaiser) == 0) {
                        if (parseInt(factor1) * parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = pendingQty;
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(factor1) * parseInt(pendingQty);
                            alert("You can not putaway more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();

                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(factor1) * parseInt(Qty);
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(factor1) * parseInt(Qty);
                        }
                    }
                    else {
                        if (parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor1));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = pendingQty;
                            alert("You can not putaway more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();
                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty) / parseInt(factor1)); ;
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
                        }
                    }
                }

                if (parseInt(count) == 3) {
                    factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;
                    factor1 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_hdnFactor").value;
                    factor2 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_hdnFactor").value;

                    if (parseInt(eventRaiser) == 0) {
                        if (parseInt(factor2) * parseInt(factor1) * parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor1) * parseInt(factor2)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = pendingQty;
                            alert("You can not putaway more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();

                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2));
                        }
                    }
                    else if (parseInt(eventRaiser) == 1) {
                        if (parseInt(factor2) * parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor1) * parseInt(factor2)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = pendingQty;
                            alert("You can not putaway more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();
                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty) / parseInt(factor1));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor2));
                        }
                    }
                    else {
                        if (parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor1) * parseInt(factor2)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = pendingQty;
                            alert("You can not putaway more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();

                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty) / (parseInt(factor1) * parseInt(factor2)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty) / parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
                        }
                    }

                }

                if (parseInt(count) == 4) {
                    factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;
                    factor1 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_hdnFactor").value;
                    factor2 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_hdnFactor").value;
                    factor3 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_hdnFactor").value;

                    if (parseInt(eventRaiser) == 0) {
                        if (parseInt(factor3) * parseInt(factor2) * parseInt(factor1) * parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor1) * parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                            alert("You can not putaway more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();
                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2) * parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2) * parseInt(factor3));
                        }
                    }
                    else if (parseInt(eventRaiser) == 1) {
                        if (parseInt(factor3) * parseInt(factor2) * parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor1) * parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                            alert("You can not putaway more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();
                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty) / parseInt(factor1));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor2));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor2) * parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor2) * parseInt(factor3));
                        }
                    }
                    else if (parseInt(eventRaiser) == 2) {
                        if (parseInt(factor3) * parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor1) * parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                            alert("You can not putaway more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();

                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty) / (parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty) / parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor3));
                        }
                    }
                    else {
                        if (parseInt(Qty) > parseInt(pendingQty)) {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor1) * parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty) / (parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                            alert("You can not putaway more than " + pendingQty + " Unit/s.");
                            document.getElementById(src).focus();

                        }
                        else {
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty) / (parseInt(factor1) * parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty) / (parseInt(factor2) * parseInt(factor3)));
                            document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty) / parseInt(factor3));
                            document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
                        }
                    }
                }

            }


        } 
    </script>

    <asp:GridView ID="GridView1" runat="server">
    </asp:GridView>
</asp:Content>
