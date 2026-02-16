<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    Async="true" CodeFile="VerificationFormNew.aspx.cs" Inherits="Reports_VerificationFormNew" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">

        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginRequestHandler)
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler)
        function beginRequestHandler() {
            var btnSearch = document.getElementById('<%= btnSearch.ClientID %>');
            var btnApprove = document.getElementById('<%= btnApprove.ClientID %>');
            var btnDisApprove = document.getElementById('<%= btnDisApprove.ClientID %>');
            var btnExport = document.getElementById('<%= btnExport.ClientID %>');

            btnSearch.disabled = true;

            if (btnApprove != null)
                btnApprove.disabled = true;
            if (btnDisApprove != null)
                btnDisApprove.disabled = true;
            if (btnExport != null)
                btnExport.disabled = true;

            var updateProgress1 = $get('<%= UpdateProgress1.ClientID %>');
            updateProgress1.style.display = '';
        }
        function endRequestHandler() {
            var btnSearch = document.getElementById('<%= btnSearch.ClientID %>');
            var btnApprove = document.getElementById('<%= btnApprove.ClientID %>');
            var btnDisApprove = document.getElementById('<%= btnDisApprove.ClientID %>');
            var btnExport = document.getElementById('<%= btnExport.ClientID %>');
            var lblDepartmentID = document.getElementById('<%= lblDepartmentID.ClientID %>');
            
            btnSearch.disabled = false;
            if (btnApprove != null)
                btnApprove.disabled = false;
            if (btnDisApprove != null)
                btnDisApprove.disabled = false;
            if (btnExport != null)
                btnExport.disabled = false;

            if (lblDepartmentID != null) {
                if (lblDepartmentID.childNodes[0].nodeValue == "AVC" || lblDepartmentID.childNodes[0].nodeValue == "AVR") {
                    if (btnDisApprove != null) {
                        btnDisApprove.disabled = true;
                    }
                }
            }
            
            var updateProgress1 = $get('<%= UpdateProgress1.ClientID %>');
            updateProgress1.style.display = (updateProgress1.style.display == '') ? 'none' : '';
        }
        function VSearch() {
            var validated = Page_ClientValidate("VSearch");
            return validated;
        }
        function VDisapprove() {
            var validated = Page_ClientValidate("VDisapprove");
            return validated;
        }
        function CheckAll(oCheckBox) {
            var chkState = oCheckBox.checked;
            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                    e.checked = ChkState;
            }
        }
        function GetReport(src, title, para1, para2) {
            if (title == "OrderDetailsView")
                window.open(src + "?OrderNum=" + para1 + "&ItemNo=" + para2, title, 'height=400px,width=750px,scrollbars=yes, toolbar=no,location=no, resizable=1');
            else
                window.open(src + "?MyShipNo=" + para1, title, 'height=400px,width=750px,scrollbars=yes, toolbar=no,location=no, resizable=1');
            parent.count = 0;
        }
        function InverseControl() {
            var checkbox = document.getElementById("<%= chkDateRange.ClientID %>");

            if (checkbox == null)
                return;

            document.getElementById("<%= ddlfDay.ClientID %>").disabled = !checkbox.checked;
            document.getElementById("<%= ddlfMth.ClientID %>").disabled = !checkbox.checked;
            document.getElementById("<%= ddlfYear.ClientID %>").disabled = !checkbox.checked;
            document.getElementById("<%= ddltDay.ClientID %>").disabled = !checkbox.checked;
            document.getElementById("<%= ddltMth.ClientID %>").disabled = !checkbox.checked;
            document.getElementById("<%= ddltYear.ClientID %>").disabled = !checkbox.checked;
        }
    </script>

    <div class="Section1">
        Verification Form</div>
    <p>
    </p>
    <table id="Table1" cellspacing="1" cellpadding="1" width="750" align="center" border="0">
        <tr>
            <td>
                <table id="Table3" cellspacing="1" cellpadding="1" width="750" border="0">
                    <tr>
                        <td width="10%">
                            <asp:Label ID="lblProduct" runat="server" Font-Names="Verdana" Font-Size="XX-Small"
                                Font-Bold="True" Text="Product :"></asp:Label>
                        </td>
                        <td colspan="3">
                            <asp:DropDownList ID="ddlProduct" runat="server" Font-Names="Verdana" Font-Size="XX-Small">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td width="10%">
                            <asp:Label ID="lblShipType" runat="server" Font-Names="Verdana" Font-Size="XX-Small"
                                Font-Bold="True" Text="Ship Type :"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:DropDownList ID="ddlShipType" runat="server" Font-Names="Verdana" Font-Size="XX-Small">
                            </asp:DropDownList>
                        </td>
                        <td width="10%">
                            <asp:Label ID="lblStatus" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                Text="Status :"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:DropDownList ID="ddlStatus" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td width="10%">
                            <asp:Label ID="lblCountry" runat="server" Font-Bold="True" Font-Size="XX-Small" Font-Names="Verdana"
                                Text="Country :"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:DropDownList ID="ddlCountry" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                            </asp:DropDownList>
                            <br />
                            <asp:DropDownList ID="ddlYear" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddlWeek" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                            </asp:DropDownList>
                        </td>
                        <td width="10%">
                            <asp:Label ID="lblShipNo" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                Text="Ship No :"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:TextBox ID="txtShipNo" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                MaxLength="7" Width="100px"></asp:TextBox>
                            <asp:CompareValidator ID="cvShipNo" runat="server" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtShipNo" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer Value" ValidationGroup="VSearch"></asp:CompareValidator>
                            <ajaxToolkit:ValidatorCalloutExtender ID="vcvShipNo" runat="server" TargetControlID="cvShipNo"
                                HighlightCssClass="xError" />
                        </td>
                    </tr>
                    <tr>
                        <td width="10%" rowspan="2">
                            <asp:CheckBox ID="chkDateRange" runat="server" />
                        </td>
                        <td rowspan="2" width="40%">
                            <asp:Label ID="lblFrom" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                Width="30px" Text="From"></asp:Label>
                            <asp:DropDownList ID="ddlfDay" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddlfMth" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                                <asp:ListItem Text="Jan" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Feb" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Mar" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Apr" Value="4"></asp:ListItem>
                                <asp:ListItem Text="May" Value="5"></asp:ListItem>
                                <asp:ListItem Text="Jun" Value="6"></asp:ListItem>
                                <asp:ListItem Text="Jul" Value="7"></asp:ListItem>
                                <asp:ListItem Text="Aug" Value="8"></asp:ListItem>
                                <asp:ListItem Text="Sep" Value="9"></asp:ListItem>
                                <asp:ListItem Text="Oct" Value="10"></asp:ListItem>
                                <asp:ListItem Text="Nov" Value="11"></asp:ListItem>
                                <asp:ListItem Text="Dec" Value="12"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddlfYear" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                            </asp:DropDownList>
                            <br />
                            <asp:Label ID="lblTo" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                Width="30px" Text="To"></asp:Label>
                            <asp:DropDownList ID="ddltDay" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddltMth" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                                <asp:ListItem Text="Jan" Value="1"></asp:ListItem>
                                <asp:ListItem Text="Feb" Value="2"></asp:ListItem>
                                <asp:ListItem Text="Mar" Value="3"></asp:ListItem>
                                <asp:ListItem Text="Apr" Value="4"></asp:ListItem>
                                <asp:ListItem Text="May" Value="5"></asp:ListItem>
                                <asp:ListItem Text="Jun" Value="6"></asp:ListItem>
                                <asp:ListItem Text="Jul" Value="7"></asp:ListItem>
                                <asp:ListItem Text="Aug" Value="8"></asp:ListItem>
                                <asp:ListItem Text="Sep" Value="9"></asp:ListItem>
                                <asp:ListItem Text="Oct" Value="10"></asp:ListItem>
                                <asp:ListItem Text="Nov" Value="11"></asp:ListItem>
                                <asp:ListItem Text="Dec" Value="12"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddltYear" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                            </asp:DropDownList>
                        </td>
                        <td width="10%">
                            <asp:Label ID="lblOnOffline" Font-Bold="True" runat="server" Font-Size="XX-Small"
                                Font-Names="Verdana" Width="46px" Text="Online / Offline :"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:DropDownList ID="ddlOnOffline" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                                <asp:ListItem Text="ALL" Value="%"></asp:ListItem>
                                <asp:ListItem Text="Offline" Value="Off"></asp:ListItem>
                                <asp:ListItem Text="Online" Value="On"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td width="10%">
                            <asp:Label ID="lblPaymentMode" runat="server" Font-Bold="True" Font-Size="XX-Small"
                                Font-Names="Verdana" Text="Payment Mode :"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:DropDownList ID="ddlPaymentMode" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                                <asp:ListItem Text="ALL" Value="%"></asp:ListItem>
                                <asp:ListItem Text="AP" Value="AP"></asp:ListItem>
                                <asp:ListItem Text="BD" Value="BD"></asp:ListItem>
                                <asp:ListItem Text="CC" Value="CC"></asp:ListItem>
                                <asp:ListItem Text="CM" Value="CM"></asp:ListItem>
                                <asp:ListItem Text="MP" Value="MP"></asp:ListItem>
                                <asp:ListItem Text="PS" Value="PS"></asp:ListItem>
                                <asp:ListItem Text="QE" Value="QE"></asp:ListItem>
                                <asp:ListItem Text="FM" Value="FM"></asp:ListItem>
                                <asp:ListItem Text="CP" Value="CP"></asp:ListItem>
                                <asp:ListItem Text="PY" Value="PY"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td width="10%">
                            <asp:Label ID="lblIRID" runat="server" Font-Bold="True" Font-Size="XX-Small" Font-Names="Verdana"
                                Text="IR ID :"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:TextBox ID="txtIRID" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                MaxLength="8" Width="100px"></asp:TextBox>
                        </td>
                        <td width="10%">
                            <asp:Label ID="lblOrderNo" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                Text="Order No :"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:TextBox ID="txtOrderNo" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                MaxLength="10" Width="100px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td width="10%">
                        </td>
                        <td width="40%">
                            <asp:DropDownList ID="ddlMainStatus" runat="server" Visible="false">
                            </asp:DropDownList>
                        </td>
                        <td width="10%">
                            <asp:Label ID="lblPWeekUnder" Font-Bold="True" runat="server" Font-Size="XX-Small"
                                Font-Names="Verdana" Text="Previous Weeks under verification"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:CheckBox ID="ckbPWV" runat="server" />
                            <br />
                        </td>
                    </tr>
                     <tr>
                        <td width="10%">
                            <asp:Label ID="lblGateway" runat="server" Font-Names="Verdana" Font-Size="XX-Small"
                                Font-Bold="True" Text="Gateway :"></asp:Label>
                        </td>
                        <td colspan="3">
                            <asp:DropDownList ID="ddlGateway" runat="server" Font-Names="Verdana" 
                                Font-Size="XX-Small">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 2px" width="10%">
                        </td>
                        <td width="40%">
                        <asp:Label ID="lblDepartmentID" runat="server" Font-Bold="True" 
                            Font-Names="Verdana" Font-Size="XX-Small" Text="<%# getUserDepartment() %>" 
                                ForeColor="White"></asp:Label>
                            
                            </td>
                        <td style="height: 2px" width="10%">
                        </td>
                        <td align="right" width="40%">
                            <asp:Button ID="btnSearch" runat="server" Width="80px" Text="Search" OnClientClick="return VSearch();"
                                OnClick="btnSearch_Click" />
                            &nbsp;
                            <asp:Button ID="btnReset" runat="server" Width="80px" Text="Reset" OnClientClick="ResetBtnClicked(); return false;" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="udpMain" runat="server" UpdateMode="Conditional" RenderMode="Inline">
        <ContentTemplate>
            <asp:Panel ID="pControl" runat="server">
                <table cellspacing="1" cellpadding="1" width="100%" align="center" border="0">
                    <tr>
                        <td>
                            <table cellspacing="1" cellpadding="1" align="center" border="0">
                                <tr align="center">
                                    <td>
                                        <asp:Panel ID="pButton" runat="server">
                                            <table cellspacing="1" cellpadding="1" border="0" align="center">
                                                <tr align="center">
                                                    <td align="left">
                                                        <asp:Button ID="btnApprove" runat="server" Width="90px" Height="20px" Font-Size="XX-Small"
                                                            Font-Names="Verdana" Text="APPROVE" OnClick="btnApprove_Click"></asp:Button>
                                                    </td>
                                                    <td align="left">
                                                        &nbsp
                                                        <asp:Button ID="btnDisApprove" runat="server" Width="90px" Height="20px" Font-Size="XX-Small"
                                                            Font-Names="Verdana" Text="DISAPPROVE" OnClientClick="VDisapprove();" OnClick="btnDisApprove_Click"
                                                            ValidationGroup="vgDisapprove"></asp:Button>
                                                        &nbsp
                                                        <asp:Literal ID="ltlRemarks" runat="server" Text="Remark :"></asp:Literal>
                                                        &nbsp
                                                        <asp:DropDownList ID="ddlRemarks" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                                            Width="200px">
                                                        </asp:DropDownList>
                                                        <asp:RequiredFieldValidator ID="rfvRemarks" runat="server" ControlToValidate="ddlRemarks"
                                                            EnableClientScript="true" SetFocusOnError="true" Display="None" ErrorMessage="Select a remark."
                                                            ValidationGroup="vgDisapprove"></asp:RequiredFieldValidator>
                                                        <ajaxToolkit:ValidatorCalloutExtender ID="vrfvProduct" runat="server" TargetControlID="rfvRemarks"
                                                            HighlightCssClass="xError" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Button ID="btnExport" runat="server" Width="90px" Height="20px" OnClick="btnExport_Click"
                                                            Text="Export" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:CheckBox ID="ckbAll" runat="server" Text="Select All" Font-Names="Verdana" Font-Size="X-Small"
                                                            AutoPostBack="true" ForeColor="Red" Font-Bold="True" OnCheckedChanged="ckbAll_CheckedChanged">
                                                        </asp:CheckBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </asp:Panel>
                                    </td>
                                </tr>
                                <tr align="center">
                                    <td>
                                    </td>
                                    <td align="right">
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblTotal" runat="server" Width="150px" Font-Size="XX-Small" Font-Names="Verdana"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Button ID="btnPrev" runat="server" OnClick="btnPrev_Click" Width="20px" Height="20px"
                                                        Font-Size="XX-Small" Font-Names="Verdana" Text="-"></asp:Button>
                                                </td>
                                                <td>
                                                </td>
                                                <td>
                                                    <asp:TextBox runat="server" Width="50px" Font-Size="XX-Small" Font-Names="Verdana"
                                                        ID="txtPage"></asp:TextBox>
                                                </td>
                                                <td>
                                                    <asp:Label runat="server" Width="60px" Font-Size="XX-Small" Font-Names="Verdana"
                                                        ID="lblTotalPage"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Button runat="server" Width="35px" ID="btnGo" OnClick="btnGo_Click" Height="20px"
                                                        Font-Size="XX-Small" Font-Names="Verdana" Text="GO"></asp:Button>
                                                </td>
                                                <td>
                                                    <asp:Button runat="server" Width="20px" ID="btnNext" OnClick="btnNext_Click" Height="20px"
                                                        Font-Size="XX-Small" Font-Names="Verdana" Text="+"></asp:Button>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Label ID="lblRemark" runat="server" Font-Bold="True" ForeColor="Red"></asp:Label>
            <br />
            <table align="center">
                <tr align="center">
                    <td align="center">
                        <br />
                        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="udpMain"
                            DisplayAfter="0">
                            <ProgressTemplate>
                                <div>
                                    <img alt="" border="0" src="../Images/Global/ProgressIndicator.gif" />
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                        <asp:GridView ID="gvResult" runat="server" AutoGenerateColumns="false" Style="font-size: xx-small;
                            font-family: Verdana" AllowPaging="True" PageSize="20" Width="1200px" OnPageIndexChanging="gvResult_PageIndexChanging"
                            OnRowDataBound="gvResult_RowDataBound">
                            <RowStyle Font-Size="X-Small" HorizontalAlign="Center" />
                            <HeaderStyle ForeColor="Black" Height="20px" HorizontalAlign="Center" />
                            <AlternatingRowStyle BackColor="LightGray" />
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="20px"></HeaderStyle>
                                    <ItemStyle HorizontalAlign="Center" Width="20px"></ItemStyle>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkCheck" runat="server"></asp:CheckBox>
                                    </ItemTemplate>
                                    <FooterStyle Wrap="False"></FooterStyle>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Verification" />
                                <asp:BoundField DataField="VStatusID" Visible="False" />
                                <asp:BoundField DataField="VRemark" HeaderText="Remark" />
                                <asp:TemplateField HeaderText="Ship #" SortExpression="Shipno">
                                    <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                                    <ItemTemplate>
                                        <a href="javascript:GetReport('ShipmentDetail.aspx','ShipmentDetail', '<%# Eval("ShipNo") %>', '');">
                                            <asp:Label ID="lnkShip" runat="server" Text='<%# Eval("ShipNo") %>'></asp:Label></a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="TransRefNo" HeaderText="TransRefNo" />
                                <asp:TemplateField HeaderText="IRID">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIRID" runat="server" Text='<%# Eval("TCO") %>' ForeColor="Blue"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="TCExt" HeaderText="TCExt" SortExpression="TCExt" />
                                <asp:TemplateField HeaderText="Order No" SortExpression="OrderNum">
                                    <HeaderStyle Wrap="False" HorizontalAlign="Center"></HeaderStyle>
                                    <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                                    <ItemTemplate>
                                        </a><a href="javascript:GetReport('OrderDetailsView.aspx','OrderDetailsView', '<%# Eval("OrderNum") %>', '<%# Eval("ItemNo") %>');">
                                            <asp:Label ID="lnkOrderNo" runat="server" Text='<%# Eval("OrderNum")%>'></asp:Label></a>
                                    </ItemTemplate>
                                    <FooterStyle Wrap="False"></FooterStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Item No" SortExpression="ItemNo">
                                    <HeaderStyle Wrap="False" HorizontalAlign="Center"></HeaderStyle>
                                    <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                                    <ItemTemplate>
                                        <asp:Label ID="lnkItemNo" runat="server" Text='<%# Eval("ItemNo") %>'>
                                        </asp:Label>
                                    </ItemTemplate>
                                    <FooterStyle Wrap="False"></FooterStyle>
                                </asp:TemplateField>
                                <asp:BoundField DataField="PaymentMode" HeaderText="PaymentMode" SortExpression="PaymentMode" />
                                <asp:BoundField DataField="ShipType" HeaderText="Type" SortExpression="ShipType" />
                                <asp:BoundField DataField="DateEarned" HeaderText="Issued Date" />
                                <asp:BoundField DataField="SCSDate" HeaderText="Scheduled Ship Date" />
                                <asp:BoundField DataField="Year" HeaderText="Year" SortExpression="Year" />
                                <asp:BoundField DataField="Week" HeaderText="Week" SortExpression="Week" />
                                <asp:HyperLinkField DataNavigateUrlFields="StatusIdentifier" DataNavigateUrlFormatString="../ShipmentHistory.aspx?ShipNo={0}"
                                    DataTextField="SStatusDesc" HeaderText="Ship Status" SortExpression="SStatusDesc"
                                    Target="_blank" Visible="False" />
                                <asp:TemplateField HeaderText="Ship Status" SortExpression="SStatusDesc">
                                    <HeaderStyle Width="70px"></HeaderStyle>
                                    <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                                    <ItemTemplate>
                                        <a href="javascript:GetReport('ShipmentHistoryView.aspx','ShipmentHistoryView', '<%# Eval("ShipNo") %>','');">
                                            <%# Eval("SStatusDesc")%></a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="SRemark" HeaderText="Remark" />
                                <asp:BoundField DataField="ProdCode" HeaderText="ProdCode" />
                                <asp:BoundField DataField="CountryName" HeaderText="Country" />
                                <asp:TemplateField HeaderText="Editable" Visible="False">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEditable" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Editable") %>'>
                                        </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="GatewayDesc" HeaderText="Gateway" />
                            </Columns>
                            <EmptyDataTemplate>
                                <asp:Label ID="lblError" runat="server" Style="font-size: small; font-family: Verdana;
                                    color: #BB0000; font-weight: 700" Text="No Record Found!"></asp:Label>
                            </EmptyDataTemplate>
                        </asp:GridView>
                        <br />
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnExport" />
            <asp:AsyncPostBackTrigger ControlID="ckbAll" EventName="CheckedChanged" />
            <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:GridView ID="gvExport" runat="server" Visible="false" AutoGenerateColumns="false"
        EnableViewState="false" Style="font-size: xx-small; font-family: Verdana">
        <RowStyle Font-Size="X-Small" HorizontalAlign="Center" />
        <HeaderStyle ForeColor="Black" Height="20px" HorizontalAlign="Center" />
        <AlternatingRowStyle BackColor="LightGray" />
        <Columns>
            <asp:BoundField DataField="ShipNo" HeaderText="ShipNo" />
            <asp:BoundField DataField="ShipType" HeaderText="ShipType" />
            <asp:BoundField DataField="DateEarned" HeaderText="DateEarned" />
            <asp:BoundField DataField="SCSDate" HeaderText="SCSDate" />
            <asp:BoundField DataField="Week" HeaderText="Week" />
            <asp:BoundField DataField="Year" HeaderText="Year" />
            <asp:BoundField DataField="TCExt" HeaderText="TCExt" />
            <asp:BoundField DataField="ProdCode" HeaderText="ProdCode" />
            <asp:BoundField DataField="SStatusDesc" HeaderText="SStatusDesc" />
            <asp:BoundField DataField="SRemark" HeaderText="SRemark" />
            <asp:BoundField DataField="TCO" HeaderText="IRID" />
            <asp:BoundField DataField="Email" HeaderText="Email" />
            <asp:BoundField DataField="Addr1" HeaderText="Addr1" />
            <asp:BoundField DataField="Addr2" HeaderText="Addr2" />
            <asp:BoundField DataField="City" HeaderText="City" />
            <asp:BoundField DataField="ZipCode" HeaderText="ZipCode" />
            <asp:BoundField DataField="State" HeaderText="State" />
            <asp:BoundField DataField="CountryName" HeaderText="CountryName" />
            <asp:BoundField DataField="PaymentMode" HeaderText="PaymentMode" />
            <asp:BoundField DataField="OrderNum" HeaderText="OrderNum" />
            <asp:BoundField DataField="ItemNo" HeaderText="ItemNo" />
            <asp:BoundField DataField="TransRefNo" HeaderText="TransRefNo" />
            <asp:BoundField DataField="GatewayDesc" HeaderText="Gateway" />
        </Columns>
    </asp:GridView>
</asp:Content>
