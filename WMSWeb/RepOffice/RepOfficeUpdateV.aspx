<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="RepOfficeUpdateV.aspx.cs" Inherits="RepOffice_RepOfficeUpdateV" Title="Untitled Page" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        function ViewShip(src) {
            parent.GetParentModelPopup1("SO View", "<iframe src='Outgoing/SOPackingView.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='Sales Order' ></iframe>");
            return false;
        }     
    </script>

    <script language="javascript" type="text/javascript">

        function ScannerDetector() {
            var scannedValue = document.getElementById("ctl00_MainContent_txtAirwayBill").value;
            if (scannedValue.length > 8) {
                document.getElementById("ctl00_MainContent_txtAirwayBill").className = "xTextBox";
                /*
                var scannedValue1 = document.getElementById("ctl00_MainContent_txtLMID").value;
                if(scannedValue1.length == 12)
                { 
                document.getElementById("ctl00_MainContent_btnScanner").click();
                }
                else
                {
                setTimeout("ScannerDetector();",500);
                if(document.getElementById("ctl00_MainContent_txtLMID").className != "xError")
                document.getElementById("ctl00_MainContent_txtLMID").focus();
            
          document.getElementById("ctl00_MainContent_txtLMID").className= "xError"; 
             
       }
                */
                document.getElementById("ctl00_MainContent_btnScanner").click();
            }
            else {
                setTimeout("ScannerDetector();", 500);
                document.getElementById("ctl00_MainContent_txtAirwayBill").className = "xError";
                //document.getElementById("ctl00_MainContent_txtLMID").className= "xTextBox";        
            }
        }

        function StartWatcher() {
            setTimeout("ScannerDetector();document.getElementById('ctl00_MainContent_txtAirwayBill').focus();", 1000);
        }

        setTimeout("ScannerDetector();document.getElementById('ctl00_MainContent_txtAirwayBill').focus();", 1000);

        function adjustORS(src) {
            if (document.getElementById(src).value != "") {
                if (src.indexOf('txtORSNo') != -1)
                    document.getElementById("ctl00_MainContent_ddlBatchNo").value = "";
                else
                    document.getElementById("ctl00_MainContent_txtORSNo").value = "";

            }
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
        function validateFileUpload(obj) {
            var fileName = new String();
            var fileExtension = new String();

            // store the file name into the variable        
            fileName = obj.value;

            if (fileName != "") {
                // extract and store the file extension into another variable
                var splitString = fileName.split(".");
                fileExtension = splitString[splitString.length - 1];


                // array of allowed file type extensions        
                var validFileExtensions = new Array("jpg", "png", "gif", "doc", "docx", "xls", "xlsx", "pdf");
                var flag = false;

                // loop over the valid file extensions to compare them with uploaded file        
                for (var index = 0; index < validFileExtensions.length; index++) {
                    if (fileExtension.toLowerCase() == validFileExtensions[index].toString().toLowerCase()) {
                        flag = true;
                    }
                }

                // display the alert message box according to the flag value        
                if (flag == false) {
                    obj.value = "";
                    alert('Files with extension ".' + fileExtension.toUpperCase() + '" are not allowed.\n\nYou can upload the files with following extensions only:\n.jpg\n.png\n.gif\n.doc\n.docx\n.xls\n.xlsx\n.pdf\n');
                    return false;
                }
                else {
                    return true;
                }
            }
            else
                return true;
        }

        function validateFileUploads(src1, src2) {
            var flag = true;

            flag = validateFileUpload(src1);

            if (flag)
                flag = validateFileUpload(src2);

            return flag;
        }
     
    </script>

    <div class="Section1">
        Update Outgoing Slip</div>
    <p>
    </p>
    Order Type
    <asp:DropDownList runat="server" ID="ddlPOType" onchange="HideAndSeek(this.value);"
        CssClass="xTextBox">
        <asp:ListItem Value="1">Rep Office</asp:ListItem>
    </asp:DropDownList>
    &nbsp; <span id="spanBtn" style="display: none;">
        <asp:DropDownList ID="ddlCourier" DataTextField="Fullname" DataValueField="ID" EnableViewState="true"
            runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
            <asp:ListItem Value="">All Couriers</asp:ListItem>
        </asp:DropDownList>
        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender4" runat="server" TargetControlID="ddlCourier" />
        <asp:Button ID="btnSearchTransfer" Text="Search" CausesValidation="false" CssClass="xTextBox"
            runat="server" ToolTip="Search" OnClick="btnSearchTransfer_Click" />
    </span>&nbsp;
    <asp:Button ID="btnShowAll" Text="Show All" CausesValidation="false" CssClass="xTextBox"
        runat="server" ToolTip="Show All" OnClick="btnShowAll_Click" />
    <br />
    <br />
    <table id="tblHide" cellpadding="3" cellspacing="3" border="0" width="100%">
        <tr>
            <td colspan="2">
                <hr />
            </td>
        </tr>
        <tr>
            <td width="60px">
                Variable
                <br />
                Search
            </td>
            <td>
                <table cellpadding="4" cellspacing="3" border="0">
                    <tr>
                        <td>
                            Ship No
                            <asp:TextBox ID="txtShipNo" runat="server" Columns="10" CssClass="xTextBox" />
                            <asp:CompareValidator ID="cvShipNo" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtShipNo" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer Value" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipNo" TargetControlID="cvShipNo"
                                HighlightCssClass="xError" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            IRID
                            <asp:TextBox ID="txtIRID" runat="server" CssClass="xTextBox"></asp:TextBox>
                            &nbsp;&nbsp;ORS No
                            <asp:TextBox ID="txtORSNo" runat="server" onblur="adjustORS(this.id);" MaxLength="30"
                                CssClass="xTextBox"></asp:TextBox>
                            or
                        </td>
                        <td>
                            <asp:UpdatePanel ID="updBatchNo" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlBatchNo" onchange="adjustORS(this.id);" CssClass="xTextBox"
                                        runat="server">
                                        <asp:ListItem Value="">All ORS Nos</asp:ListItem>
                                    </asp:DropDownList>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="btnSearchTransfer" />
                                    <asp:AsyncPostBackTrigger ControlID="btnGo" />
                                    <asp:AsyncPostBackTrigger ControlID="btnSearchByShip" />
                                    <%--<asp:AsyncPostBackTrigger ControlID="btnSearchByProd" />--%>
                                    <asp:AsyncPostBackTrigger ControlID="btnShowAll" />
                                    <asp:PostBackTrigger ControlID="btnConfirm" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </td>
                        <td>
                            <asp:Button ID="btnGo" Text="Search" CausesValidation="false" CssClass="xTextBox"
                                runat="server" ToolTip="Search The PO list" OnClick="btnGo_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <hr />
            </td>
        </tr>
        <tr>
            <td>
                Search By<br />
                Ship No
            </td>
            <td>
                <asp:TextBox ID="txtSearchValue" runat="server" CssClass="xTextBox"></asp:TextBox>
                <asp:Button ValidationGroup="vShip" CssClass="xTextBox" Text="Add to Bulk Search List"
                    runat="server" ID="btnAddSearchByShip" OnClick="btnAddSearch_Click" />
                <asp:FileUpload CssClass="xTextBox" ID="fuShipNoUpload" runat="server" />
                &nbsp;
                <asp:Button ID="Button1" CssClass="xTextBox" Text="Upload Ship Nos" runat="server"
                    OnClick="btnUpdateShipNo_Click"></asp:Button>
                &nbsp;<asp:Button ID="Button2" CssClass="xTextBox" Text="Download Search Template"
                    runat="server" OnClick="btnDownloadShip_Click"></asp:Button>
                <asp:RequiredFieldValidator ValidationGroup="vShip" ID="rfvSearchShip" EnableClientScript="true"
                    SetFocusOnError="true" ControlToValidate="txtSearchValue" Display="None" ErrorMessage=" Please Enter the Ship No"
                    runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvSearchShip" TargetControlID="rfvSearchShip"
                    HighlightCssClass="xError" />
                <asp:RegularExpressionValidator ValidationGroup="vShip" ID="revSearchShip" EnableClientScript="true"
                    SetFocusOnError="true" ValidationExpression=".{1,18}$" ControlToValidate="txtSearchValue"
                    Display="None" ErrorMessage=" Field is greater than 18 characters" runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevSearchShip" TargetControlID="revSearchShip"
                    HighlightCssClass="xError" />
                <asp:CompareValidator ValidationGroup="vShip" ID="cvSearchShip" EnableClientScript="true"
                    SetFocusOnError="true" Display="None" ControlToValidate="txtSearchValue" Operator="DataTypeCheck"
                    Type="Double" ErrorMessage=" Please enter a valid numeric value" runat="server" />
                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvSearchShip" TargetControlID="cvSearchShip"
                    HighlightCssClass="xError" />
                <br />
                <asp:UpdatePanel ID="updPanelSearchShip" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <table cellpadding="2" cellspacing="2" border="0">
                            <tr>
                                <td rowspan="2">
                                    <asp:ListBox Width="200px" Height="80" Visible="false" CssClass="xTextBox" runat="server"
                                        ID="lstSearchValues"></asp:ListBox>
                                </td>
                                <td>
                                    <asp:Button Visible="false" ID="btnRemoveSearchByShip" Text="Remove From Search"
                                        CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Remove Selected Item from list"
                                        OnClick="btnBultSearchRomove_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Button Visible="false" ID="btnSearchByShip" Text="Search By ShipNos" CausesValidation="false"
                                        CssClass="xTextBox" runat="server" ToolTip="Search The Packing list" OnClick="btnBultSearch_Click" />
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnAddSearchByShip" />
                    </Triggers>
                </asp:UpdatePanel>
                <ajaxToolkit:UpdatePanelAnimationExtender ID="updPanelSearchShipExt" runat="server"
                    TargetControlID="updPanelSearchShip">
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
        </tr>
        <tr>
            <td colspan="2">
                <hr />
            </td>
        </tr>
    </table>
    <br />
    <br />
    <asp:FileUpload CssClass="xTextBox" ID="fuExcel" runat="server" />
    &nbsp;
    <asp:Button ID="btnUpdate" CssClass="xTextBox" Text="Check ORS" runat="server" OnClick="btnUpdate_Click">
    </asp:Button>
    &nbsp;<asp:Button ID="btnDownload" CssClass="xTextBox" Text="Download ORS Template"
        runat="server" OnClick="btnDownload_Click"></asp:Button>
    <br />
    <br />
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            ORS No.
            <asp:TextBox runat="server" ID="txtAirwayBill"></asp:TextBox>
            &nbsp;
            <div style="display: none;">
                Product LMID
                <asp:TextBox runat="server" ID="txtLMID"></asp:TextBox></div>
            <asp:Button runat="server" ID="btnScanner" OnClick="btnScanner_Click" CssClass="xTextBox"
                Text="Check ORS No"></asp:Button>
            <asp:Label runat="server" ID="lblMsg" ForeColor="Red"></asp:Label>
            <br />
            <br />
            <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="ShipNo" AutoGenerateColumns="False"
                BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderLine_RowCreated"
                OnRowCommand="gvwOrderLine_RowCommand" OnDataBound="gvwOrderLine_DataBound" OnRowDataBound="gvwOrderLine_RowDataBound">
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
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnView" Visible='<%# this.IsInRole(QI.Modules.Confirm_Shipment, QI.AccessLevel.ReadAccess) %>'
                                ToolTip="View The Order Status" Text="View" CssClass="xTextBox" runat="server"
                                OnClientClick='<%# ViewShip(Eval("OrderHeaderID").ToString()) %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="TransNo" HeaderText="Trans No" />
                    <asp:BoundField DataField="OrderNo" HeaderText="Order No" />
                    <asp:TemplateField HeaderText="Ship No">
                        <ItemTemplate>
                            <asp:Label ID="lblShipNo" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Received Date">
                        <ItemTemplate>
                            <%# Eval("OrderDate", "{0:d}")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product" SortExpression="Product">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <span class="PopInventory" style="cursor: hand;" onclick="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                                <%# Eval("Product")%>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="SubQuantity" HeaderText="Qty" />
                    <asp:BoundField DataField="Status" HeaderText="Status" />
                    <asp:BoundField DataField="Country" HeaderText="Country" />
                    <asp:BoundField DataField="IRID" HeaderText="IRID" />
                    <asp:BoundField DataField="IRName" HeaderText="IRName" />
                    <asp:TemplateField HeaderText="ORS No">
                        <ItemTemplate>
                            <asp:Label ID="lblAWB" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Year" HeaderText="Year" />
                    <asp:BoundField DataField="Week" HeaderText="Week" />
                    <asp:BoundField DataField="SerialNum" HeaderText="Serial Num" />
                </Columns>
                <RowStyle HorizontalAlign="Center" />
                <EmptyDataTemplate>
                    <strong>No Shipments to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
            <%--<asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="ShipNo" AutoGenerateColumns="False"
                BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated"
                OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
                OnRowDataBound="gvwOrderHeader_RowDataBound">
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
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnView" Visible='<%# this.IsInRole(QI.Modules.Confirm_Shipment, QI.AccessLevel.ReadAccess) %>'
                                ToolTip="View The Order Status" Text="View" CssClass="xTextBox" runat="server"
                                OnClientClick='<%# ViewShip(Eval("OrderHeaderID").ToString()) %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Trans No" SortExpression="OrderNo">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.OrderNo") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Order No" SortExpression="OrderNo">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.QNDBOrderNo")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ship No" SortExpression="IsBOM">
                        <ItemTemplate>
                            <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("ShipNo") %>'></asp:Label>
                            <asp:HiddenField ID="hdnOrderlineID" runat="server" Value='<%# Eval("OrderLineID") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Received Date" SortExpression="OrderDate">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.OrderDate", "{0:d}") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Product" SortExpression="OrderTypeID">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <span class="PopInventory" style="cursor: hand;" onclick="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                                <%# Eval("ProductSupplimentBySubProductSupplimentID.ProductName").ToString() + " (" + Eval("ProductSupplimentBySubProductSupplimentID.ProductID").ToString() + ")"%>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Qty">
                        <ItemTemplate>
                            <%# Eval("SubQuantity") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status" SortExpression="Status">
                        <ItemTemplate>
                            <%#Eval("OrderHeaderByOrderHeaderID.OrderStatusByStatus.DefaultLookUpText")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Country">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.ValidCountryByCountryCode.DefaultLookUpText")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="IRID">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.CustomerReference")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="IR Name">
                        <ItemTemplate>
                            <asp:Label ID="lblIRName" runat="server"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="ORS No" SortExpression="IsBOM">
                        <ItemTemplate>
                            <asp:Label ID="lblAWB" runat="server" Text='<%# Eval("BatchNo") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Year">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.OrderYear")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Week">
                        <ItemTemplate>
                            <%# Eval("OrderHeaderByOrderHeaderID.OrderWeek")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="SerialNum">
                        <ItemTemplate>
                            <%# Eval("SerialNum") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="LMID" Visible="false">
                        <ItemTemplate>
                            <asp:TextBox CssClass="xTextBox" ID="txtProdLMID" runat="server"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <RowStyle HorizontalAlign="Center" />
                <EmptyDataTemplate>
                    <strong>No Shipments to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>--%>
            <asp:Panel ID="panelButtons" runat="server">
                <br />
                <br />
                <table cellpadding="3" cellspacing="3" border="0">
                    <tr>
                        <td>
                            Recipient Name
                        </td>
                        <td>
                            <asp:TextBox ID="txtCustomer" runat="server" MaxLength="30" CssClass="xTextBox"></asp:TextBox>
                        </td>
                        <td>
                            Customer IC/Passport
                        </td>
                        <td>
                            <asp:TextBox ID="txtCustIC" runat="server" MaxLength="30" CssClass="xTextBox"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            AWB No
                        </td>
                        <td>
                            <asp:TextBox ID="txtNewAWB" runat="server" MaxLength="50" CssClass="xTextBox"></asp:TextBox>
                        </td>
                        <td>
                            Pickup Type
                        </td>
                        <td>
                            <asp:DropDownList runat="server" ID="ddlShipTypeStatus" CssClass="xTextBox">
                                <asp:ListItem Value="0">Shipped </asp:ListItem>
                                <asp:ListItem Value="1">Pick Up </asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Remarks
                        </td>
                        <td colspan="3">
                            <asp:TextBox ID="txtLineInfo" ReadOnly="false" Text='<%# Bind("LineInfo") %>' Columns="55"
                                Height="50px" TextMode="MultiLine" MaxLength="2147483647" CssClass="xTextBox"
                                runat="server" />
                            <asp:RegularExpressionValidator ValidationGroup="submit" ID="revLineInfo" EnableClientScript="true"
                                SetFocusOnError="true" ValidationExpression=".{1,2147483647}$" ControlToValidate="txtLineInfo"
                                Display="None" ErrorMessage=" Field is greater than 2147483647 characters" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevLineInfo" TargetControlID="revLineInfo"
                                HighlightCssClass="xError" />
                            <asp:CompareValidator ID="cvLineInfo" ValidationGroup="submit" EnableClientScript="true"
                                SetFocusOnError="true" Display="None" ControlToValidate="txtLineInfo" Operator="DataTypeCheck"
                                Type="String" ErrorMessage=" Please enter a valid String datatype" runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvLineInfo" TargetControlID="cvLineInfo"
                                HighlightCssClass="xError" />
                            <asp:RequiredFieldValidator ID="rfvLineInfo" ValidationGroup="submit" EnableClientScript="true"
                                SetFocusOnError="true" ControlToValidate="txtLineInfo" Display="None" ErrorMessage=" Please enter remarks"
                                runat="server" />
                            <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvLineInfo" TargetControlID="rfvLineInfo"
                                HighlightCssClass="xError" />
                        </td>
                    </tr>
                </table>
                <br />
                <table cellpadding="2" cellspacing="2" border="0" width="100%">
                    <tr>
                        <td>
                            Attachment 1 :
                            <asp:FileUpload ID="fuAttachment1" onchange="return validateFileUpload(this);" EnableViewState="true"
                                CssClass="xTextBox" runat="server"></asp:FileUpload>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Attachment 2 :
                            <asp:FileUpload ID="fuAttachment2" onchange="return validateFileUpload(this);" EnableViewState="true"
                                CssClass="xTextBox" runat="server"></asp:FileUpload>
                        </td>
                    </tr>
                </table>
                <br />
                <asp:Button ID="btnConfirm" ToolTip="Updates Outgoing Slip" Text="Update Outgoing Slip"
                    CssClass="xTextBox" runat="server" OnClick="btnConfirm_Click" />
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearchTransfer" />
            <asp:AsyncPostBackTrigger ControlID="btnGo" />
            <asp:AsyncPostBackTrigger ControlID="btnSearchByShip" />
            <%--<asp:AsyncPostBackTrigger ControlID="btnSearchByProd" />--%>
            <asp:AsyncPostBackTrigger ControlID="btnShowAll" />
            <asp:PostBackTrigger ControlID="btnConfirm" />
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
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cpFooter" Runat="Server">
</asp:Content>

