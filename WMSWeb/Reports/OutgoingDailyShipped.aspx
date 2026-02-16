<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="OutgoingDailyShipped.aspx.cs" Title="Outgoing Daily Shipment Report"
    Inherits="QI.UI.Admin.OutgoingDailyShipped" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        function PageValidate() {
            var validated = Page_ClientValidate("Search");
            return validated;
        }
    </script>

    <div class="Section1">
        Outgoing Daily Shipment Report</div>
    <div id="divNonprint">
        <table id="Table1" cellspacing="1" cellpadding="1" width="750" align="center" border="0">
            <tr>
                <td>
                    <table id="Table2" cellspacing="1" cellpadding="1" width="100%" border="0">
                        <tr>
                            <td style="width: 164px">
                                <asp:Label ID="Label8" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small">Type of Report :</asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlReport" runat="server" Width="152px" CssClass="xTextBox">
                                    <asp:ListItem Value="Summary" Selected="True">Summary Report</asp:ListItem>
                                    <asp:ListItem Value="Details">Details Report</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 164px; height: 14px">
                                <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small">Date: </asp:Label>
                            </td>
                            <td style="height: 14px">
                                From: &nbsp;<asp:TextBox ID="txtFromDate" runat="server" Columns="10" CssClass="xTextBox" />
                                <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                                <asp:RequiredFieldValidator ID="rfvFromDate" EnableClientScript="true" SetFocusOnError="true"
                                    ControlToValidate="txtFromDate" Display="None" ErrorMessage=" Please enter From Date"
                                    runat="server" />
                                <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true"
                                    ValidationExpression=".{1,20}$" ControlToValidate="txtFromDate" Display="None"
                                    ErrorMessage=" Field is greater than 20 characters" runat="server"></asp:RegularExpressionValidator>
                                <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true"
                                    Display="None" ControlToValidate="txtFromDate" Operator="DataTypeCheck" Type="Date"
                                    ErrorMessage=" Please enter a valid Date datatype" runat="server"></asp:CompareValidator>
                                &nbsp;&nbsp;&nbsp;&nbsp; To:&nbsp;&nbsp;<asp:TextBox ID="txtToDate" runat="server"
                                    Columns="10" CssClass="xTextBox"></asp:TextBox>
                                <asp:Image ID="imgShipmentDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                                <asp:RequiredFieldValidator ID="rfvToDate" EnableClientScript="true" SetFocusOnError="true"
                                    ControlToValidate="txtToDate" Display="None" ErrorMessage=" Please enter To Date"
                                    runat="server"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="revShipmentDate" EnableClientScript="true" SetFocusOnError="true"
                                    ValidationExpression=".{1,20}$" ControlToValidate="txtToDate" Display="None"
                                    ErrorMessage=" Field is greater than 20 characters" runat="server"></asp:RegularExpressionValidator>
                                <asp:CompareValidator ID="cvShipmentDate" EnableClientScript="true" SetFocusOnError="true"
                                    Display="None" ControlToValidate="txtToDate" Operator="DataTypeCheck" Type="Date"
                                    ErrorMessage=" Please enter a valid Date datatype" runat="server"></asp:CompareValidator>
                                <br />
                            </td>
                        </tr>
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvFromDate" TargetControlID="rfvFromDate"
                            HighlightCssClass="xError">
                        </ajaxToolkit:ValidatorCalloutExtender>
                        <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false"
                            CssClass="MyCalendar" runat="server" TargetControlID="txtFromDate" PopupButtonID="imgOrderDate">
                        </ajaxToolkit:CalendarExtender>
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate"
                            HighlightCssClass="xError">
                        </ajaxToolkit:ValidatorCalloutExtender>
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate"
                            HighlightCssClass="xError">
                        </ajaxToolkit:ValidatorCalloutExtender>
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvToDate" TargetControlID="rfvToDate"
                            HighlightCssClass="xError">
                        </ajaxToolkit:ValidatorCalloutExtender>
                        <ajaxToolkit:CalendarExtender ID="calShipmentDate" EnabledOnClient="true" EnableViewState="false"
                            CssClass="MyCalendar" runat="server" TargetControlID="txtToDate" PopupButtonID="imgShipmentDate">
                        </ajaxToolkit:CalendarExtender>
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevShipmentDate" TargetControlID="revShipmentDate"
                            HighlightCssClass="xError">
                        </ajaxToolkit:ValidatorCalloutExtender>
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipmentDate" TargetControlID="cvShipmentDate"
                            HighlightCssClass="xError">
                        </ajaxToolkit:ValidatorCalloutExtender>
                        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWarehouse" TargetControlID="rfvWarehouse"
                            HighlightCssClass="xError" />
                        <ajaxToolkit:ListSearchExtender ID="ListSearchExtenderWareHouse" PromptCssClass="ListSearchExtenderPrompt"
                            QueryTimeout="2000" runat="server" TargetControlID="ddlWareHouse" />
                        <ajaxToolkit:ListSearchExtender ID="ListSearchExtenderCourier" PromptCssClass="ListSearchExtenderPrompt"
                            QueryTimeout="2000" runat="server" TargetControlID="ddlCourier">
                        </ajaxToolkit:ListSearchExtender>
                        <ajaxToolkit:ListSearchExtender ID="ListSearchExtenderProdcode" PromptCssClass="ListSearchExtenderPrompt"
                            QueryTimeout="2000" runat="server" TargetControlID="ddlProdcode">
                        </ajaxToolkit:ListSearchExtender>
                        <tr>
                            <td style="width: 164px">
                                <asp:Label ID="Label3" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small">Courier : </asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlCourier" runat="server" CssClass="xTextBox">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 164px; height: 13px">
                                <asp:Label ID="Label4" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small">Country : </asp:Label>
                            </td>
                            <td style="height: 13px">
                                <asp:DropDownList ID="ddlCountry" runat="server" CssClass="xTextBox">
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="ListSearchExtenderCountry" PromptCssClass="ListSearchExtenderPrompt"
                                    QueryTimeout="2000" runat="server" TargetControlID="ddlCountry" />
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 164px">
                                <asp:Label ID="Label5" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small">Product Name : </asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlProdcode" runat="server" CssClass="xTextBox">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 164px">
                                <asp:Label ID="Label6" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small">Earn Type : </asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlEarnType" runat="server" CssClass="xTextBox">
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="ListSearchExtenderEarnType" PromptCssClass="ListSearchExtenderPrompt"
                                    QueryTimeout="2000" runat="server" TargetControlID="ddlEarnType" />
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 164px">
                                <asp:Label ID="Label9" runat="server" Font-Names="Verdana" Font-Bold="True" Font-Size="X-Small">Warehouse :</asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlWareHouse" DataTextField="DefaultLookUpText" DataValueField="WarehouseID"
                                    EnableViewState="true" runat="server" CssClass="xTextBox" TabIndex="0" AppendDataBoundItems="true">
                                    <asp:ListItem Value="">-- Please Select --</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="rfvWarehouse" runat="server" EnableClientScript="true"
                                    SetFocusOnError="true" ControlToValidate="ddlWareHouse" Display="None" ErrorMessage=" Please Select Warehouse"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 164px">
                            </td>
                            <td>
                                <asp:Button ID="btnSubmit" runat="server" CssClass="xTextBox" Width="80px" Text="Submit"
                                    OnClientClick="PageValidate()" OnClick="btnSubmit_Click"></asp:Button>&nbsp;
                                <asp:Button ID="btnReset" runat="server" CssClass="xTextBox" Width="80px" Text="Reset"
                                    OnClick="btnReset_Click"></asp:Button>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lbltopic" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small"
                        Width="224px">Outgoing Daily Shipment as of</asp:Label><asp:Label ID="lbldate" runat="server"
                            Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lbltot" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="XX-Small"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblcourier" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblcountry" runat="server" Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblprodcode" runat="server" Font-Bold="True" Font-Names="Verdana"
                        Font-Size="X-Small"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblearntype" runat="server" Font-Bold="True" Font-Names="Verdana"
                        Font-Size="X-Small"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="DataGrid1" runat="server" OnRowCreated="DataGrid1_RowCreated" OnRowCommand="DataGrid1_RowCommand"
                        OnDataBound="DataGrid1_DataBound" BorderStyle="Solid" BorderWidth="1px" CellPadding="3"
                        CssClass="grid-view" GridLines="Vertical">
                        <HeaderStyle Font-Bold="True"></HeaderStyle>
                        <FooterStyle BackColor="#CCCCCC"></FooterStyle>
                        <PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999"></PagerStyle>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td>
                </td>
            </tr>
        </table>
    </div>
    <asp:Panel ID="Panel1" runat="server">
            <asp:GridView ID="DataGrid2" runat="server" AutoGenerateColumns="False" BorderWidth="0px"
                CellPadding="3" CellSpacing="1" CssClass="grid-view" AllowPaging="True" OnRowDataBound="DataGrid2_OnRowDataBound"
                OnRowCreated="DataGrid2_RowCreated" OnRowCommand="DataGrid2_RowCommand" OnDataBound="DataGrid2_DataBound"
                OnPageIndexChanging="DataGrid2_OnPageIndexChanging" PageSize="20">
                <FooterStyle BackColor="#CCCCCC"></FooterStyle>
                <HeaderStyle Font-Bold="True"></HeaderStyle>
                <Columns>
                    <asp:BoundField DataField="shipno" HeaderText="Shipno"></asp:BoundField>
                    <asp:TemplateField HeaderText="TCO">
                        <ItemTemplate>
                            <asp:LinkButton ID="TCO" runat="server" Text='<%# Eval("Tco") %>'></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Ordernum" HeaderText="Ordernum"></asp:BoundField>
                    <asp:BoundField DataField="itemno" HeaderText="Itemno"></asp:BoundField>
                    <asp:BoundField DataField="TCO_Name" HeaderText="Name"></asp:BoundField>
                    <asp:BoundField DataField="Prodcode" HeaderText="Prodcode"></asp:BoundField>
                    <asp:BoundField DataField="Product_Name" HeaderText="Product_Name"></asp:BoundField>
                    <asp:TemplateField HeaderText="AWB">
                        <ItemTemplate>
                            <asp:LinkButton ID="AWB" runat="server" Text='<%# Eval("AWB") %>'></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Courierid" HeaderText="Courier"></asp:BoundField>
                    <asp:BoundField DataField="earntype" HeaderText="ShipType"></asp:BoundField>
                    <asp:BoundField DataField="countryname" HeaderText="Country"></asp:BoundField>
                    <asp:BoundField DataField="Year" HeaderText="Year"></asp:BoundField>
                    <asp:BoundField DataField="Week" HeaderText="Week"></asp:BoundField>
                    <asp:BoundField DataField="Addr1" HeaderText="Addr1"></asp:BoundField>
                    <asp:BoundField DataField="Addr2" HeaderText="Addr2"></asp:BoundField>
                    <asp:BoundField DataField="City" HeaderText="City"></asp:BoundField>
                    <asp:BoundField DataField="Zipcode" HeaderText="Zipcode"></asp:BoundField>
                    <asp:BoundField DataField="State" HeaderText="State"></asp:BoundField>
                    <asp:BoundField DataField="Contactno_Home" HeaderText="Contactno_home"></asp:BoundField>
                    <asp:BoundField DataField="ContactNo_Mobile" HeaderText="ContactNo_Mobile"></asp:BoundField>
                    <asp:BoundField DataField="ContactNo_Office" HeaderText="ContactNo_Office"></asp:BoundField>
                    <asp:BoundField Visible="False" DataField="AWB" HeaderText="AW"></asp:BoundField>
                    <asp:BoundField DataField="status" HeaderText="ShipStatus"></asp:BoundField>
                    <asp:BoundField DataField="remark" HeaderText="Remark"></asp:BoundField>
                    <asp:BoundField DataField="Uplift" HeaderText="Uplift Date" DataFormatString="{0:dd MMM yyyy}"></asp:BoundField>
                    <asp:BoundField DataField="pod" HeaderText="POD Date" DataFormatString="{0:dd MMM yyyy}"></asp:BoundField>
                    <asp:BoundField DataField="warehouse" HeaderText="warehouse"></asp:BoundField>
                    <asp:BoundField DataField="Type_of_Purchase" HeaderText="Type of Purchase" />
                </Columns>
                <PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999"></PagerStyle>
            </asp:GridView>
        </asp:Panel>
    </p>
    <asp:Button ID="btnExport" runat="server" Width="80px" CssClass="xTextBox" Visible="false"
        Text="Export" DESIGNTIMEDRAGDROP="89" OnClick="btnExport_Click"></asp:Button>
</asp:Content>
