<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    Title="Shipments View" Async="true" CodeFile="ShipmentViewNewN.aspx.cs" Inherits="Reports_ShipmentViewNew" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="Flan.Controls" Namespace="Flan.Controls" TagPrefix="cc1" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javaScript" type="text/javascript">

        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginRequestHandler)
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler)
        function beginRequestHandler() {
            var btnSearch = document.getElementById('<%= btnSearch.ClientID %>');
            btnSearch.disabled = true;

            var updateProgress1 = $get('<%= UpdateProgress1.ClientID %>');
            updateProgress1.style.display = '';

            if (window.opener && !window.opener.closed) {
                window.opener.location.reload();
            }
        }
        function endRequestHandler() {
            var btnSearch = document.getElementById('<%= btnSearch.ClientID %>');
            btnSearch.disabled = false;

            var updateProgress1 = $get('<%= UpdateProgress1.ClientID %>');
            updateProgress1.style.display = (updateProgress1.style.display == '') ? 'none' : '';
        }
        function disableButtonOnClick(oButton, sButtonText, sCssClass) {
            oButton.disabled = true;
        }
        function ChkOSClick() {
            var chkOS = document.getElementById('<%= chkOS.ClientID %>');
            var ddlStatus = document.getElementById('<%= ddlStatus.ClientID %>');
            ddlStatus.disabled = chkOS.checked;
        }
        function VSearch() {
            var validated = Page_ClientValidate("VSearch");
            return validated;
        }
        function ResetBtnClicked() {
            document.getElementById('<%= txtProduct.ClientID %>').value = "";
            document.getElementById('<%= ddlShipType.ClientID %>').selectedIndex = 0;
            document.getElementById('<%= ddlStatus.ClientID %>').selectedIndex = 0;
            document.getElementById('<%= ddlCountry.ClientID %>').selectedIndex = 0;

            document.getElementById('<%= robRange.ClientID %>').checked = false;
            document.getElementById('<%= robWeek.ClientID %>').checked = true;
            document.getElementById('<%= ddlWeek.ClientID %>').disabled = false;
            document.getElementById('<%= ddlYear.ClientID %>').disabled = false;
            document.getElementById("<%= ddlfYear.ClientID %>").disabled = true;
            document.getElementById("<%= ddlfWeek.ClientID %>").disabled = true;
            document.getElementById("<%= ddltYear.ClientID %>").disabled = true;
            document.getElementById("<%= ddltWeek.ClientID %>").disabled = true;
            SetDefaultWeekRange();
            
            document.getElementById('<%= ddlOnOffline.ClientID %>').selectedIndex = 0;
            document.getElementById('<%= ddlPaymentMode.ClientID %>').selectedIndex = 0;
            document.getElementById('<%= txtShipNo.ClientID %>').value = "";
            document.getElementById('<%= txtAWB.ClientID %>').value = "";
            document.getElementById('<%= txtIRID.ClientID %>').value = "";
            document.getElementById('<%= txtOrderNo.ClientID %>').value = "";
            document.getElementById('<%= txtTCExt.ClientID %>').value = "";
            document.getElementById('<%= txtItemNo.ClientID %>').value = "";
            document.getElementById('<%= txtRefNo.ClientID %>').value = "";
        }
        function SetDefaultWeekRange() {
            var today = new Date();
            var year = today.getFullYear();
            var week = GetCurrentWeek();


            var ddlYear = document.getElementById('<%= ddlYear.ClientID %>');
            setDropDownList(ddlYear, year);
            document.getElementById('<%= ddlWeek.ClientID %>').selectedIndex = 0;

            var ddlfYear = document.getElementById('<%= ddlfYear.ClientID %>');
            setDropDownList(ddlfYear, year-1);
            var ddlfWeek = document.getElementById('<%= ddlfWeek.ClientID %>');
            setDropDownList(ddlfWeek, week);
            var ddltYear = document.getElementById('<%= ddltYear.ClientID %>');
            setDropDownList(ddltYear, year);
            var ddltWeek = document.getElementById('<%= ddltWeek.ClientID %>');
            setDropDownList(ddltWeek, week);
        }

        function setDropDownList(elementRef, valueToSetTo) {
            var isFound = false;

            for (var i = 0; i < elementRef.options.length; i++) {
                if (elementRef.options[i].value == valueToSetTo) {
                    elementRef.options[i].selected = true;
                    isFound = true;
                }
            }

            if (isFound == false)
                elementRef.options[0].selected = true;
        }
        function GetCurrentWeek(dowOffset) {
            dowOffset = typeof (dowOffset) == 'int' ? dowOffset : 0; //default dowOffset to zero
            var currDate = new Date();
            var newYear = new Date(currDate.getFullYear(), 0, 1);
            var day = newYear.getDay() - dowOffset; //the day of week the year begins on	day = (day >= 0 ? day : day + 7);
            var daynum = Math.floor((currDate.getTime() - newYear.getTime() - (currDate.getTimezoneOffset() - newYear.getTimezoneOffset()) * 60000) / 86400000) + 1;
            var weeknum; //if the year starts before the middle of a week
            if (day < 4) {
                weeknum = Math.floor((daynum + day - 1) / 7) + 1;
                if (weeknum > 52) {
                    nYear = new Date(currDate.getFullYear() + 1, 0, 1);
                    nday = nYear.getDay() - dowOffset;
                    nday = nday >= 0 ? nday : nday + 7; 		/*if the next year starts before the middle of 			  the week, it is week #1 of that year*/
                    weeknum = nday < 4 ? 1 : 53;
                }
            } else 
            {
                weeknum = Math.floor((daynum + day - 1) / 7);
            }
            return weeknum;
        }

        function InverseControl(sender, args) {
            var checkbox = document.getElementById("<%= robRange.ClientID %>");

            if (checkbox == null)
                return;

            document.getElementById("<%= ddlYear.ClientID %>").disabled = checkbox.checked;
            document.getElementById("<%= ddlWeek.ClientID %>").disabled = checkbox.checked;
            document.getElementById("<%= ddlfYear.ClientID %>").disabled = !checkbox.checked;
            document.getElementById("<%= ddlfWeek.ClientID %>").disabled = !checkbox.checked;
            document.getElementById("<%= ddltYear.ClientID %>").disabled = !checkbox.checked;
            document.getElementById("<%= ddltWeek.ClientID %>").disabled = !checkbox.checked;
        }
    </script>

    <div class="Section1">
        Shipments View</div>
    <p>
    </p>
    <table id="Table1" cellspacing="1" cellpadding="1" width="750" align="center" border="0">
        <tr>
            <td>
                <table id="Table3" cellspacing="1" cellpadding="1" width="750" border="0">
                    <tr>
                        <td style="width: 12%">
                            <asp:Label ID="lblProduct" runat="server" Font-Names="Verdana" Font-Size="XX-Small"
                                Font-Bold="True" Text="Product :"></asp:Label>
                        </td>
                        <td colspan="3">
                            <%--   <a href="javascript:GetReport('ShipmentDetail.aspx','ShipmentDetail', '<%# Eval("Shipno") %>');">
                                <%#Eval("Shipno") %></a>--%>
                                <asp:TextBox ID="txtProduct" runat="server" Width="620px"></asp:TextBox>
                                <ajaxToolkit:AutoCompleteExtender ID="aceProduct" runat="server" TargetControlID="txtProduct"
                                    MinimumPrefixLength="1" EnableCaching="true" CompletionSetCount="20" CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" DelimiterCharacters=";,:">
                                </ajaxToolkit:AutoCompleteExtender>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TBWEProduct" runat="server" TargetControlID="txtProduct" WatermarkText="Enter Product name here"/>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 12%">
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
                        <td style="width: 12%">
                            <asp:Label ID="lblCountry" runat="server" Font-Bold="True" Font-Size="XX-Small" Font-Names="Verdana"
                                Text="Country :"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:DropDownList ID="ddlCountry" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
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
                        <td style="width: 12%">
                            <asp:RadioButton ID="robWeek" runat="server" Font-Bold="True" Font-Size="XX-Small"
                                Font-Names="Verdana" Text="Week :" GroupName="SearchOptions"></asp:RadioButton>
                        </td>
                        <td width="40%">
                            <asp:DropDownList ID="ddlYear" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddlWeek" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                            </asp:DropDownList>
                        </td>
                        <td width="10%">
                            <asp:Label ID="lblAWB" runat="server" Font-Bold="True" Font-Size="XX-Small" Font-Names="Verdana"
                                Text="AWB :"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:TextBox ID="txtAWB" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                Width="100px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td rowspan="2" style="width: 12%">
                            <asp:RadioButton ID="robRange" Font-Bold="True" Font-Size="XX-Small" Font-Names="Verdana"
                                runat="server" Text="Range :" GroupName="SearchOptions"></asp:RadioButton>
                        </td>
                        <td rowspan="2" width="40%">
                            <asp:Label ID="lblFrom" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                Width="30px" Text="From"></asp:Label>
                            <asp:DropDownList ID="ddlfYear" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddlfWeek" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                            </asp:DropDownList>
                            <br>
                            <asp:Label ID="lblTo" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                Width="30px" Text="To"></asp:Label>
                            <asp:DropDownList ID="ddltYear" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddltWeek" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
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
                        <td style="width: 12%">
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
                        <td style="height: 2px; width: 12%;">
                            <asp:Label ID="lblTCExt" runat="server" Font-Bold="True" Font-Size="XX-Small" Font-Names="Verdana"
                                Text="TCExt :"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:TextBox ID="txtTCExt" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                Width="100px" MaxLength="3"></asp:TextBox>
                        </td>
                        <td width="10%" style="height: 2px">
                            <asp:Label ID="lblItemNo" runat="server" Font-Bold="True" Font-Size="XX-Small" Font-Names="Verdana"
                                Text="Item No :"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:TextBox ID="txtItemNo" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                MaxLength="5" Width="100px"></asp:TextBox>
                            <asp:CompareValidator ID="cvItemNo" runat="server" EnableClientScript="true" SetFocusOnError="true"
                                Display="None" ControlToValidate="txtItemNo" Operator="DataTypeCheck" Type="Integer"
                                ErrorMessage=" Please enter a valid Integer Value" ValidationGroup="VSearch"></asp:CompareValidator>
                            <ajaxToolkit:ValidatorCalloutExtender ID="vcItemNo" runat="server" TargetControlID="cvItemNo"
                                HighlightCssClass="xError" />
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 2px; width: 12%;">
                            <asp:Label ID="lblRefNo" Font-Bold="True" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                Text="Reference No :"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:TextBox ID="txtRefNo" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                MaxLength="20" Width="100px"></asp:TextBox>
                        </td>
                        <td style="height: 2px" width="10%">
                            <asp:Label ID="lblOutstanding" Font-Bold="True" runat="server" Font-Size="XX-Small"
                                Font-Names="Verdana" Text=" Outstanding ?"></asp:Label>
                        </td>
                        <td width="40%">
                            <asp:CheckBox ID="chkOS" runat="server" Font-Size="XX-Small" Font-Names="Verdana">
                            </asp:CheckBox>
                        </td>
                    </tr>
                    <tr>
                    <td style="width: 12%">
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
                    <td style="width: 12%">
                            <asp:Label ID="lblWarehouse" runat="server" Font-Names="Verdana" Font-Size="XX-Small"
                                Font-Bold="True" Text="Warehouse :"></asp:Label>
                    </td>
                    <td colspan="3">
                        <asp:DropDownList ID="ddlWarehouse" runat="server" Font-Names="Verdana" 
                            Font-Size="XX-Small" DataTextField="DefaultLookUpText" 
                            DataValueField="WarehouseID">
                        </asp:DropDownList>
                    </td>
                    </tr>
                      <tr>
                    <td style="width: 12%">
                            <asp:Label ID="lblSiteCoreNum" runat="server" Font-Names="Verdana" Font-Size="XX-Small"
                                Font-Bold="True" Text="SiteCore Number :"></asp:Label>
                    </td>
                    <td colspan="3">
                            <asp:TextBox ID="txtSiteCoreNum" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                MaxLength="30" Width="100px"></asp:TextBox>
                    </td>
                    </tr>
                    <tr>
                        <td style="height: 2px; width: 12%;">
                        </td>
                        <td width="40%" b>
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
        <tr>
            <td>
                <table id="Table2" cellspacing="1" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td style="width: 110px">
                            <asp:Button ID="btnExport" OnClick="btnExport_Click" runat="server" Text="Export to Excel">
                            </asp:Button>
                        </td>
                        <td>
                            <asp:Button ID="btnExportAll" OnClick="btnExportAll_Click" runat="server" 
                                Text="Export All">
                            </asp:Button>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="udpMain" runat="server" UpdateMode="Conditional" RenderMode="Inline">
        <ContentTemplate>
            <table id="Table4" cellspacing="1" cellpadding="1" width="750" align="center" border="0">
                <tr>
                    <td>
                        <asp:Table ID="PageTable" runat="server" GridLines="None">
                            <asp:TableRow Height="22px">
                                <asp:TableCell> <asp:Label ID="lblTotal" runat="server" Width="150px" Font-Size="XX-Small" Font-Names="Verdana"
                                        Text="Total Shipments:"></asp:Label><asp:Label ID="lblTotalNo" runat="server" Width="150px" Font-Size="XX-Small" Font-Names="Verdana"></asp:Label></asp:TableCell>
                                <asp:TableCell> <asp:Button ID="btnPrev" runat="server" Width="20px" Height="20px" Font-Size="XX-Small"
                                        Font-Names="Verdana" Text="-" OnClick="btnPrev_Click"></asp:Button>
                                
                                
                                
                                
                                
                                </asp:TableCell>
                                <asp:TableCell Width="30px" Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"
                                    Text="Page"></asp:TableCell>
                                <asp:TableCell> <asp:TextBox ID="txtPageNum" runat="server" Width="50px" Font-Size="XX-Small" Font-Names="Verdana"></asp:TextBox></asp:TableCell>
                                <asp:TableCell> <asp:Label ID="lblTotalPage" runat="server" Width="60px" Font-Size="XX-Small" Font-Names="Verdana"></asp:Label></asp:TableCell>
                                <asp:TableCell> <asp:Button ID="btnGo" runat="server" Width="35px" Height="20px" Font-Size="XX-Small"
                                        Font-Names="Verdana" Text="GO" OnClick="btnGo_Click"></asp:Button>
                                
                                
                                
                                
                                
                                </asp:TableCell>
                                <asp:TableCell> <asp:Button ID="btnNext" runat="server" Width="20px" Height="20px" Font-Size="XX-Small"
                                        Font-Names="Verdana" Text="+" OnClick="btnNext_Click"></asp:Button>
                                
                                
                                
                                
                                
                                </asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label runat="server" ID="lblMsg" ForeColor="Red" Text="No Record(s) Found."></asp:Label>
                        <br />
                        <asp:Label ID="lblAccess" runat="server" ForeColor="Red" 
                            Text="Your access has been limited to certain countries only."></asp:Label>
                    </td>
                </tr>
            </table>
            
            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="udpMain"
                DisplayAfter="0">
                <ProgressTemplate>
                    <div>
                        <img alt="" border="0" src="../Images/Global/ProgressIndicator.gif" />
                    </div>
                </ProgressTemplate>
            </asp:UpdateProgress>
            <asp:GridView ID="gvShipment" runat="server" PageSize="20" Font-Names="Verdana" 
                AutoGenerateColumns="False" 
                AllowPaging="True" Font-Size="XX-Small" OnRowDataBound="gvShipment_RowDataBound"
                EnableViewState="True" 
                onselectedindexchanging="gvShipment_SelectedIndexChanging" ondatabound="gvShipment_DataBound"
                >
                <HeaderStyle HorizontalAlign="Center" Height="20px" ForeColor="Black" BackColor="DarkGray" />
                <RowStyle Font-Size="X-Small" HorizontalAlign="Center" />
                <AlternatingRowStyle BackColor="LightGray" />
                
                            <Columns>
                    <asp:TemplateField SortExpression="Shipno" HeaderText="Ship #">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                        <ItemTemplate>
                            <%--   <a href="javascript:GetReport('ShipmentDetail.aspx','ShipmentDetail', '<%# Eval("Shipno") %>');">
                                <%#Eval("Shipno") %></a>--%>
                            <asp:Label ID="lnkShip" runat="server" Text='<%# Eval("Shipno") %>' ForeColor="Blue"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="warehouseid" HeaderText="Warehouse">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundField>
                    <asp:HyperLinkField DataNavigateUrlFormatString="mailto:{0}" DataTextField="IRID"
                        SortExpression="IRID" HeaderText="IR ID ">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="80px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="80px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:HyperLinkField>
                    <asp:BoundField DataField="TCExt" SortExpression="TCExt" HeaderText="TCExt">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="70px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="60px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="OrderNum" SortExpression="OrderNum" HeaderText="OrderNo">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="70px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="60px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="ItemNo" HeaderText="Item No">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="CANNo" HeaderText="CAN No">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="ShipType" SortExpression="ShipType" HeaderText="Type">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="70px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="60px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="Year" SortExpression="Year" HeaderText="Year">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="70px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="80px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="Week" SortExpression="Week" HeaderText="Week">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="70px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="80px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundField>
                    <asp:TemplateField SortExpression="StatusDesc" HeaderText="Ship Status">
                        <HeaderStyle Width="70px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                        <ItemTemplate>
                            <asp:Label ID="lnkStatus" runat="server" Text='<%# Eval("Shipno") %>' ForeColor="Blue"></asp:Label>
                            <%--                        <a href="javascript:GetReport('ShipmentHistoryView.aspx','ShipmentHistoryView', '<%# Eval("Shipno") %>');">
                                <%#Eval("StatusDesc")%></a>--%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField Visible="True" DataField="DateEarned" HeaderText="Issued Date">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="60px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundField>
                    <asp:BoundField Visible="True" DataField="SCSDate" HeaderText="Scheduled Ship Date">
                        <HeaderStyle Wrap="True" HorizontalAlign="Center" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="60px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="Remark" HeaderText="Remark">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="100px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="100px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="ProdCode" HeaderText="ProdCode">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="60px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="ComboProdCode" HeaderText="ComboProdCode">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="100px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="ProdName" HeaderText="ProdName">
                        <HeaderStyle HorizontalAlign="Center" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="Reserved">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                        <ItemTemplate>
                            <%--<asp:CheckBox id="chkReserved" Runat="server" AutoPostBack="true" Checked='<%# DataBinder.Eval(Container, "DataItem.Reserved") %>' Enabled=False >
							</asp:CheckBox>--%>
                            <asp:CheckBox ID="chkReserved" runat="server" AutoPostBack="true" Checked='<%# GetBool(Eval("Reserved").ToString()) %>'
                                Enabled="False"></asp:CheckBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="IsRepPickUp" HeaderText="Pick Up ">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="Stockistname" HeaderText="Stockist">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="CountryName" HeaderText="Country">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="100px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="100px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="AWB" HeaderText="AWB">
                        <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="120px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="120px">
                        </ItemStyle>
                        <FooterStyle Wrap="False"></FooterStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="ContactNo_Home" HeaderText="ContactNo_Home">
                        <ItemStyle Font-Size="XX-Small"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="ContactNo_Office" HeaderText="ContactNo_Office">
                        <ItemStyle Font-Size="XX-Small"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="ContactNo_Mobile" HeaderText="ContactNo_Mobile">
                        <ItemStyle Font-Size="XX-Small"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="RecipientName" HeaderText="RecipientName">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="PaymentMode" HeaderText="PaymentMode">
                        <HeaderStyle HorizontalAlign="Center" Width="60px"></HeaderStyle>
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="ReferenceNo" HeaderText="Reference No">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="PreCallStatus" HeaderText="PreCall Status">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="PreCallRefStatus" HeaderText="PreCall Referrer Status">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="IsValidAddress" HeaderText="Is Valid Address ?">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="IsShippingNo" HeaderText="Is Valid Shipping no ?">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundField>
                    <asp:BoundField DataField="IsMobileNo" HeaderText="Is Valid MobileNo ?">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundField>
                    <asp:TemplateField HeaderText="RPP Frequency">
                        <ItemTemplate>
                            <asp:Label ID="lblRppFrequency" runat="server" Text='<%# GetRppInfo(1,Eval("OrderNum"),Eval("ItemNo")) %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="RPP Original Order">
                        <ItemTemplate>
                            <asp:Label ID="lblRppOriOrder" runat="server" Text='<%# GetRppInfo(2,Eval("OrderNum"),Eval("ItemNo")) %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="RPP Order Repeat Counter">
                        <ItemTemplate>
                            <asp:Label ID="lblRppOrderRepeatCounter" runat="server" Text='<%# GetRppInfo(3,Eval("OrderNum"),Eval("ItemNo")) %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:BoundField DataField="GatewayDesc" HeaderText="Gateway">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundField>
                     <asp:BoundField DataField="SiteCoreNum" HeaderText="SiteCore Number">
                        <ItemStyle Font-Size="XX-Small" Font-Names="Verdana"></ItemStyle>
                    </asp:BoundField>
                 </Columns></asp:GridView>
                 </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="gvShipment" EventName="PageIndexChanging" />
            <asp:PostBackTrigger ControlID="btnExport" />
            <%-- <asp:PostBackTrigger ControlID="PrevBtn" />
    <asp:PostBackTrigger ControlID="NextBtn" />
    <asp:PostBackTrigger ControlID="GoBtn" />--%>
        </Triggers>
    </asp:UpdatePanel>
    
    <asp:ObjectDataSource ID="objShipmentView" runat="server" 
    EnablePaging="true" TypeName="QI.BLL.WMS.ShipmentViewModel" 
        SelectMethod="GetShipmentView"
        SelectCountMethod="GetShipmentViewCount"
        onselecting="objShipmentView_Selecting" onselected="objShipmentView_Selected"
        >
        <SelectParameters> 
            <asp:Parameter Name="param" Type="object" ConvertEmptyStringToNull="true" /> 
        </SelectParameters> 

    </asp:ObjectDataSource>
    <script language="javascript" type="text/javascript">

        function GetReport(src, title, myshipno) {

            window.open(src + '?MyShipNo=' + myshipno, title, 'height=400px,width=750px,scrollbars=yes, toolbar=no,location=no, resizable=1');
            parent.count = 0;
            //parent.GetParentModelPopup1("Report : " + title ,"<iframe src='Reports/"+ src + ".aspx' width='100%' height='500px' title='" + title + "' ></iframe>");
        }

    </script>
    <asp:GridView ID="gvExport" runat="server" Visible="false" AutoGenerateColumns="false"
        EnableViewState="false" Style="font-size: xx-small; font-family: Verdana" onrowdatabound="gvExport_RowDataBound">
        <RowStyle Font-Size="X-Small" HorizontalAlign="Center" />
        <HeaderStyle ForeColor="Black" Height="20px" HorizontalAlign="Center" />
        <AlternatingRowStyle BackColor="LightGray" />
        <Columns>
            <asp:BoundField DataField="Shipno" HeaderText="Ship #" />
            <asp:BoundField DataField="warehouseid" HeaderText="Warehouse" />
            <asp:BoundField DataField="IRID" HeaderText="IR ID" />
            <asp:BoundField DataField="TCExt" HeaderText="TCExt" />
            <asp:BoundField DataField="OrderNum" HeaderText="OrderNo" />
            <asp:BoundField DataField="ItemNo" HeaderText="Item No" />
            <asp:BoundField DataField="CANNo" HeaderText="CAN No" />
            <asp:BoundField DataField="ShipType" HeaderText="Type" />
            <asp:BoundField DataField="Year" HeaderText="Year" />
            <asp:BoundField DataField="Week" HeaderText="Week" />
            <asp:BoundField DataField="StatusDesc" HeaderText="Ship Status" />
            <asp:BoundField DataField="DateEarned" HeaderText="Issued Date" />
            <asp:BoundField DataField="SCSDate" HeaderText="Scheduled Ship Date" />
            <asp:BoundField DataField="Remark" HeaderText="Remark" />
            <asp:BoundField DataField="ProdCode" HeaderText="ProdCode" />
            <asp:BoundField DataField="ComboProdCode" HeaderText="ComboProdCode" />
            <asp:BoundField DataField="ProdName" HeaderText="ProdName" />
            <asp:BoundField DataField="Reserved" HeaderText="Reserved" />
            <asp:BoundField DataField="IsRepPickUp" HeaderText="Pick Up" />
            <asp:BoundField DataField="Stockistname" HeaderText="Stockist" />
            <asp:BoundField DataField="CountryName" HeaderText="Country" />
            <asp:BoundField DataField="AWB" HeaderText="AWB" />
            <asp:BoundField DataField="ContactNo_Home" HeaderText="ContactNo_Home" />
            <asp:BoundField DataField="ContactNo_Office" HeaderText="ContactNo_Office" />
            <asp:BoundField DataField="ContactNo_Mobile" HeaderText="ContactNo_Mobile" />
            <asp:BoundField DataField="RecipientName" HeaderText="RecipientName" />
            <asp:BoundField DataField="PaymentMode" HeaderText="PaymentMode" />
            <asp:BoundField DataField="ReferenceNo" HeaderText="Reference No" />
            <asp:BoundField DataField="PreCallStatus" HeaderText="PreCall Status" />
            <asp:BoundField DataField="PreCallRefStatus" HeaderText="PreCall Referrer Status" />
            <asp:BoundField DataField="IsValidAddress" HeaderText="Is Valid Address ?" />
            <asp:BoundField DataField="IsShippingNo" HeaderText="Is Valid Shipping no ?" />
            <asp:BoundField DataField="IsMobileNo" HeaderText="Is Valid MobileNo ?" />
        </Columns>
    </asp:GridView>
</asp:Content>
