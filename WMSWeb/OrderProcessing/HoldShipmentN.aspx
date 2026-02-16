<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="HoldShipmentN.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_Picking_goods" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Hold Shipments</div>
    <p>
    </p>
    <asp:DropDownList Style="display: none;" ID="ddlStatus" runat="server" CssClass="xTextBox">
        <asp:ListItem Value="Normal Outstanding">Normal Outstanding</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="lseddlStatus" runat="server" TargetControlID="ddlStatus" />
    <p>
        Order Type
        <asp:DropDownList runat="server" ID="ddlPOType" onchange="HideAndSeek(this.value);"
            CssClass="xTextBox">
            <asp:ListItem Value="1">SO</asp:ListItem>
        </asp:DropDownList>
        &nbsp;

        <script language="javascript" type="text/javascript">
     function HideAndSeek(src)
     {
       if(src=="1")
       {
         document.getElementById("spanBtn").style.display="none";
         document.getElementById("tblHide").style.display="";
       }
       else
       {
         document.getElementById("tblHide").style.display="none";
         document.getElementById("spanBtn").style.display="inline";
       }
     }
     
     function Call_eventPick()
     {
       document.getElementById("ctl00_MainContent_btnPacked").click();
     }
     function Call_eventPack()
     {
       document.getElementById("ctl00_MainContent_btnPack4Pack").click();
     }
     
     function callPackConfirm()
     {
       parent.GetParentModelPopup1('Confirm Packlist','<iframe src=\'Outgoing/ViewPackConfirmList.aspx?chld_id='+ window.frameElement.id + '\' width=\'100%\' height=\'500px\' title=\'Confirm the packlist\' ></iframe>');
     }
     function callConfirm()
     {
       parent.GetParentModelPopup1('Confirm Picklist','<iframe src=\'Outgoing/ViewPickList.aspx?chld_id='+ window.frameElement.id + '\' width=\'100%\' height=\'500px\' title=\'Confirm the picklist\' ></iframe>');
     }
        </script>

        <br />
        <br />
        <hr />
        <table id="tblHide" cellpadding="0" cellspacing="3" border="0" width="100%">
            <tr>
                <td>
                    Variable<br />
                    search
                </td>
                <td>
                    <table cellpadding="4" cellspacing="3" border="0">
                        <tr>
                            <td>
                            Product<br />
                                <asp:TextBox ID="txtProduct" runat="server" CssClass="xTextBox" Width="501px"></asp:TextBox>
                                <ajaxToolkit:AutoCompleteExtender ID="aceProduct" runat="server" TargetControlID="txtProduct"
                                    MinimumPrefixLength="1" EnableCaching="true" CompletionSetCount="20" CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" DelimiterCharacters=";,:">
                                </ajaxToolkit:AutoCompleteExtender>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TBWE" runat="server"
                                    TargetControlID="txtProduct"
                                    WatermarkText="Enter Product name here"
                                    WatermarkCssClass="xTextBox" />
                            </td>
                        </tr>

                        <tr>
                            <td>
                                Year From
                                <asp:TextBox ID="txtYearFrom" runat="server" Columns="4" CssClass="xTextBox" ValidationGroup="Search"/>
                                <asp:CompareValidator ID="cvYearFrom" EnableClientScript="true" SetFocusOnError="true"
                                    Display="None" ControlToValidate="txtYearFrom" Operator="DataTypeCheck" Type="Integer"
                                    ErrorMessage=" Please enter a valid Integer Value" runat="server"  ValidationGroup="Search"/>
                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvYearFrom" TargetControlID="cvYearFrom"
                                    HighlightCssClass="xError" />
                                Week From
                                <asp:TextBox ID="txtWeekFrom" runat="server" Columns="2" CssClass="xTextBox" />
                                <asp:CompareValidator ID="cvWeekFrom" EnableClientScript="true" SetFocusOnError="true"
                                    Display="None" ControlToValidate="txtWeekFrom" Operator="DataTypeCheck" Type="Integer"
                                    ErrorMessage=" Please enter a valid Integer Value" runat="server"  ValidationGroup="Search"/>
                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWeekFrom" TargetControlID="cvWeekFrom"
                                    HighlightCssClass="xError" />
                                Year To
                                <asp:TextBox ID="txtYearTo" runat="server" Columns="4" CssClass="xTextBox" />
                                <asp:CompareValidator ID="cvYearTo" EnableClientScript="true" SetFocusOnError="true"
                                    Display="None" ControlToValidate="txtYearTo" Operator="DataTypeCheck" Type="Integer"
                                    ErrorMessage=" Please enter a valid Integer Value" runat="server"  ValidationGroup="Search"/>
                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvYearTo" TargetControlID="cvYearTo"
                                    HighlightCssClass="xError" />
                                Week To
                                <asp:TextBox ID="txtToWeek" runat="server" Columns="2" CssClass="xTextBox" />
                                <asp:CompareValidator ID="cvToWeek" EnableClientScript="true" SetFocusOnError="true"
                                    Display="None" ControlToValidate="txtToWeek" Operator="DataTypeCheck" Type="Integer"
                                    ErrorMessage=" Please enter a valid Integer Value" runat="server"  ValidationGroup="Search"/>
                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvToWeek" TargetControlID="cvToWeek"
                                    HighlightCssClass="xError" />
                                Ship No
                                <asp:TextBox ID="txtShipNo" runat="server" Columns="10" CssClass="xTextBox" />
                                <asp:CompareValidator ID="cvShipNo" EnableClientScript="true" SetFocusOnError="true"
                                    Display="None" ControlToValidate="txtShipNo" Operator="DataTypeCheck" Type="Integer"
                                    ErrorMessage=" Please enter a valid Integer Value" runat="server"  ValidationGroup="Search"/>
                                <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvShipNo" TargetControlID="cvShipNo"
                                    HighlightCssClass="xError" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:DropDownList ID="ddlValidCountryCountryCodeList" DataSourceID="objValidCountryList"
                                    DataTextField="DefaultLookUpText" DataValueField="CountryCode" EnableViewState="true"
                                    runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
                                    <asp:ListItem Value="">All Countries</asp:ListItem>
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="lseValidCountryCountryCodeList" runat="server"
                                    TargetControlID="ddlValidCountryCountryCodeList" />
                                <asp:ObjectDataSource ID="objValidCountryList" runat="server" SelectMethod="GetValidCountries"
                                    TypeName="QI.BLL.Inventory.ValidCountry"></asp:ObjectDataSource>
                                IRID
                                <asp:TextBox ID="txtIRID" runat="server" CssClass="xTextBox"></asp:TextBox>
                                &nbsp;
                                <asp:Label ID="lblOrderNo" runat="server" Text="Order No"></asp:Label>
                                &nbsp;
                                <asp:TextBox ID="txtOrderNo" runat="server" CssClass="xTextBox"></asp:TextBox>
                                &nbsp;Gateway
                            <asp:DropDownList ID="ddlGateway" runat="server">
                                </asp:DropDownList>
                                &nbsp;
                                <asp:Button ID="btnGo" Text="Search" CausesValidation="true" CssClass="xTextBox" ValidationGroup="Search"
                                    runat="server" ToolTip="Search The SO list" OnClick="btnGo_Click" />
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
                    <table cellpadding="3" cellspacing="3" border="0">
                        <tr>
                            <td colspan="2">
                                <asp:TextBox ID="txtSearchValue" runat="server" CssClass="xTextBox">
                                </asp:TextBox>
                                <asp:Button ValidationGroup="vShip" CssClass="xTextBox" Text="Add to Bulk Search List"
                                    runat="server" ID="btnAddSearchByShip" OnClick="btnAddSearch_Click" />
                                <asp:FileUpload CssClass="xTextBox" ID="fuExcel" runat="server" />
                                &nbsp;
                                <asp:Button ID="btnUpdate" CssClass="xTextBox" Text="Upload Ship Nos" runat="server"
                                    OnClick="btnUpdate_Click"></asp:Button>
                                &nbsp;<asp:Button ID="btnDownload" CssClass="xTextBox" Text="Download Search Template"
                                    runat="server" OnClick="btnDownload_Click"></asp:Button>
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
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="updPanelSearchShip" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <table cellpadding="2" cellspacing="2" border="0">
                                            <tr>
                                                <td rowspan="2">
                                                    <asp:ListBox Width="200px" Visible="false" Height="80" CssClass="xTextBox" runat="server"
                                                        ID="lstSearchValues"></asp:ListBox>
                                                </td>
                                                <td>
                                                    <asp:Button Visible="false" ID="btnRemoveSearchByShip" Text="Remove From Search"
                                                        CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Remove Selected Item from list"
                                                        OnClick="btnBultSearchRomove_Click"  Width="150px" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Button Visible="false" ID="btnSearchByShip" Text="Search By Ship Nos" CausesValidation="false"
                                                        CssClass="xTextBox" runat="server" ToolTip="Search By Ship Nos" OnClick="btnBultSearch_Click"  Width="150px" />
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
                    Product
                </td>
                <td>
                    <table cellpadding="3" cellspacing="3" border="0">
                        <tr>
                            <td>               
                                <asp:TextBox ID="txtProduct_Bulk" runat="server" CssClass="xTextBox" Width="501px"></asp:TextBox>
                                <ajaxToolkit:AutoCompleteExtender ID="aceProduct_Bulk" runat="server" TargetControlID="txtProduct_Bulk"
                                    MinimumPrefixLength="1" EnableCaching="true" CompletionSetCount="20" CompletionListItemCssClass="autocomplete_listItem"
                                    CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" DelimiterCharacters=";,:">
                                </ajaxToolkit:AutoCompleteExtender>
                                <ajaxToolkit:TextBoxWatermarkExtender ID="TBWE1" runat="server"
                                    TargetControlID="txtProduct_Bulk"
                                    WatermarkText="Enter Product name here"
                                    WatermarkCssClass="xTextBox" />
                                <asp:Button CssClass="xTextBox" Text="Add to Bulk Search List" runat="server" ID="btnProductToSearchList"
                                    OnClick="btnAddSearch_Click" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:UpdatePanel ID="updPanelSearchProd" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <table cellpadding="2" cellspacing="2" border="0">
                                            <tr>
                                                <td rowspan="2">
                                                    <asp:ListBox Width="300px" Height="80" Visible="false" CssClass="xTextBox" runat="server"
                                                        ID="lstProducts"></asp:ListBox>
                                                </td>
                                                <td>
                                                    <asp:Button Visible="false" ID="btnRemoveSearchByProd" Text="Remove From Search"
                                                        CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Remove Selected Item from list"
                                                        OnClick="btnBultSearchRomove_Click"  Width="150px" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Button Visible="false" ID="btnSearchByProd" Text="Search By Products" CausesValidation="false"
                                                        CssClass="xTextBox" runat="server" ToolTip="Search By Products" OnClick="btnBultSearch_Click"  Width="150px" />
                                                </td>
                                            </tr>
                                        </table>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="btnProductToSearchList" />
                                    </Triggers>
                                </asp:UpdatePanel>
                                <ajaxToolkit:UpdatePanelAnimationExtender ID="updPanelSearchProdExt" runat="server"
                                    TargetControlID="updPanelSearchProd">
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
                    </table>
                    <br />
                </td>
            </tr>
        </table>
        <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>
                <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" AutoGenerateColumns="False"
                    BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" AllowPaging="true" PageSize="20" 
                    OnRowCreated="gvwOrderLine_RowCreated" OnRowCommand="gvwOrderLine_RowCommand" OnDataBound="gvwOrderLine_DataBound" OnRowDataBound="gvwOrderLine_RowDataBound"
                    OnSelectedIndexChanged="gvwOrderLine_SelectedIndexChanged" OnPageIndexChanging="gvwOrderLine_PageIndexChanging">
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <input id='chkAll' onclick='CheckAll(this);' type='checkbox' />
                            </HeaderTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <ItemTemplate>
                                <asp:CheckBox onclick="CheckChanged();" ID="chkCheck" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false"></asp:TemplateField>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                SNo.
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%# Container.DataItemIndex + 1%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Shipment Hold Status">
                            <ItemTemplate>
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="xTextBox">
                                    <asp:ListItem Value="">select status here</asp:ListItem>
                                    <asp:ListItem Value="57">High Tax</asp:ListItem>
                                    <asp:ListItem Value="59">Incomplete address or contact information</asp:ListItem>
                                    <asp:ListItem Value="61">IDC Hold (Requested by others Department)</asp:ListItem>
                                    <asp:ListItem Value="62">MIS Hold (New Earn Coin Type)</asp:ListItem>
                                    <asp:ListItem Value="63">IR unreachable</asp:ListItem>
                                    <asp:ListItem Value="70">HK PickUp Case</asp:ListItem>
                                    <asp:ListItem Value="80">Phased Out Product</asp:ListItem>
                                    <asp:ListItem Value="110">RNF Hold - General</asp:ListItem>
                                    <asp:ListItem Value="111">Charge Back</asp:ListItem>
                                    <asp:ListItem Value="130">NSG Hold - General</asp:ListItem>
                                    <asp:ListItem Value="131">Indian transaction</asp:ListItem>
                                    <asp:ListItem Value="132">Customs restriction</asp:ListItem>
                                    <asp:ListItem Value="140">NID Hold - General</asp:ListItem>
                                    <asp:ListItem Value="150">On Hold - Cancellation Related</asp:ListItem>
                                    <asp:ListItem Value="190">Iran Hold case</asp:ListItem>
                                    <asp:ListItem Value="191">Saudi Arabia Case</asp:ListItem>
                                    <asp:ListItem Value="192">IR Hold</asp:ListItem>
                                    <asp:ListItem Value="193">QN Subscription Program</asp:ListItem>
                                    <asp:ListItem Value="194">Hold-Pre-Call</asp:ListItem>
                                    <asp:ListItem Value="195">Pre-call failed</asp:ListItem>
                                    <asp:ListItem Value="196">V-JAKARTA Promo Hold</asp:ListItem>
                              <%--      <asp:ListItem Value="197">Rep Office Pick Up Case</asp:ListItem>--%>
                                    <asp:ListItem Value="205">Unit Assigned & Provisioned (UAP)</asp:ListItem>
                                    <asp:ListItem Value="210">GP Pick up case</asp:ListItem>
                                    <asp:ListItem Value="211">Singapore Rep office Pick up case</asp:ListItem>
                                    <asp:ListItem Value="212">Malaysia Rep office Pick up case</asp:ListItem>
                                    <asp:ListItem Value="213">Indonesia Rep office Pick up case</asp:ListItem>
                                    <asp:ListItem Value="214">Thailand Rep office Pick up case</asp:ListItem>
                                    <asp:ListItem Value="215">Taiwan Rep office Pick up case</asp:ListItem>
                                    <asp:ListItem Value="216">Sharjah Rep office Pick up case</asp:ListItem>
                                    <asp:ListItem Value="217">Philippines Rep office Pick up case</asp:ListItem>
                                    <asp:ListItem Value="218">Korea Rep office Pick up case</asp:ListItem>
                                    <asp:ListItem Value="219">ST CA&#26390;C PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="220">ST AU- GM PICK UP</asp:ListItem>
                                    <asp:ListItem Value="221">ST SE-AL PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="222">ST IS-BOI PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="223">ST KH-TH PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="224">ST SD-OS PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="225">ST KE-AS PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="226">ST BH-NA PICK UP</asp:ListItem>
                                    <asp:ListItem Value="227">ST TZ-SAB PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="228">ST ET-ES PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="229">ST IQ-QA PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="230">ST MU-TN PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="231">ST FI-SN PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="232">ST BN-RO PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="233">ST SA-SS PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="234">ST SA&#26403;MM PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="235">ST AU&#26398;L PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="236">ST &#26400;NG&#26400;M PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="237">ST JO&#26401;A PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="238">ST UK&#26390;A PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="239">ST ?PNG ?AV PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="240">ST UG-HJ PICK UP CASE</asp:ListItem>
                                    <asp:ListItem Value="245">MasterStockist Pickup Case</asp:ListItem>
                                    <asp:ListItem Value="251">IR unreachable for OS orders </asp:ListItem>
                                    <asp:ListItem Value="252">IR unreachable for Undel orders </asp:ListItem>
                                    <asp:ListItem Value="253">Pending The V  feedback for OS orders</asp:ListItem>
                                    <asp:ListItem Value="254">Pending The V feeback for Undel orders </asp:ListItem>
                                </asp:DropDownList>
                                <ajaxToolkit:ListSearchExtender ID="lseddlStatus" runat="server" TargetControlID="ddlStatus" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Remarks">
                            <ItemTemplate>
                                <asp:TextBox ID="txtLineInfo" ReadOnly="false" Columns="25" Rows="3" TextMode="MultiLine"
                                    MaxLength="2147483647" CssClass="xTextBox" runat="server" />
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
                        <asp:TemplateField HeaderText="Order No">
                            <ItemTemplate>
                                <asp:Label ID="lblBatchNo" Text='<%# Eval("OrderNo") %>'
                                    runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Trans. No">
                            <ItemTemplate>
                                <%# Eval("TransNo")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Ship No" SortExpression="Quantity">
                            <ItemTemplate>
                                <span class="PopInventory" style="cursor: hand;" onclick="javascript:window.open('../Reports/ShipmentHistory.aspx?vikatakavi=<%# Eval("ShipNo") %>','<%# Eval("ShipNo") %>','height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');"
                                    id='temp'>
                                    <%# Eval("ShipNo")%>
                                </span>
                                <asp:HiddenField runat="server" ID="hdnOrderType" />
                                <asp:HiddenField ID="hdnShipNo" Value='<%# Eval("ShipNo") %>' runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Product" SortExpression="SubProductSupplimentID">
                            <ItemTemplate>
                                <span class="PopInventory" style="cursor: hand;" onclick="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                                    <%#Eval("Product")%></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Qty" SortExpression="Quantity">
                            <ItemTemplate>
                                <asp:Label ID="lblSubQuantity" Text='<%# Eval("Quantity") %>' runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText=" combo Prod" SortExpression="ProductSupplimentID">
                            <ItemTemplate>
                                <span class="PopInventory" style="cursor: hand;" onclick="javascript:parent.GetInventoryPopup('<%# Eval("ComboProdSupplimentID") %>');">
                                    <%# Eval("ComboProd")%>
                                </span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Item No" SortExpression="Quantity">
                            <ItemTemplate>
                                <%# Eval("ItemNo")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="UOM" SortExpression="SUOM">
                            <ItemTemplate>
                                <%#Eval("UOM")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Ageing">
                            <ItemTemplate>
                                0
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Available Qty">
                            <ItemTemplate>
                                <%#Eval("AvailableQty")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="IRID">
                            <ItemTemplate>
                                <%#Eval("IRID")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Year">
                            <ItemTemplate>
                                <%#Eval("Year")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Week">
                            <ItemTemplate>
                                <%#Eval("Week")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Address1">
                            <ItemTemplate>
                                <%#Eval("Address1")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Address2">
                            <ItemTemplate>
                                <%#Eval("Address2")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="City">
                            <ItemTemplate>
                                <%#Eval("City")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Zip Code">
                            <ItemTemplate>
                                <%#Eval("ZipCode")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="State">
                            <ItemTemplate>
                                <%#Eval("State")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Country">
                            <ItemTemplate>
                                <%#Eval("Country")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Gateway">
                            <ItemTemplate>
                                <%#Eval("GatewayDesc")%>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <EmptyDataTemplate>
                        <strong>No Goods to show.</strong>
                    </EmptyDataTemplate>
                </asp:GridView>
                <asp:Panel Visible="false" runat="server" ID="panelWSResult">
                    <br />
                    <span style="color: Red;">Below records are received from ISM service, Some among the
                        below are not recorded in WMS.
                        <br />
                        ** Make sure you have set UOM for all the products listed below. </span>
                    <asp:GridView ID="gvwISMResult" AutoGenerateColumns="False" EnableViewState="false"
                        runat="server">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Order No">
                                <ItemTemplate>
                                    <asp:Label ID="lblOrderNo" runat="server" Text='<%# Eval("OrderNum")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Ship No">
                                <ItemTemplate>
                                    <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("ShipNo")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ProdCode">
                                <ItemTemplate>
                                    <asp:Label ID="lblProdCode" runat="server" Text='<%# Eval("ProdCode")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ProdName">
                                <ItemTemplate>
                                    <%# Eval("ProdName")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Quantity">
                                <ItemTemplate>
                                    <asp:Label ID="lblQty" runat="server" Text='<%# Eval("Quantity")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ItemNo">
                                <ItemTemplate>
                                    <asp:Label ID="lblItemNo" runat="server" Text='<%# Eval("ItemNo")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ComboProdCode">
                                <ItemTemplate>
                                    <asp:Label ID="lblComboProdCode" runat="server" Text='<%# Eval("ComboProdCode")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Week">
                                <ItemTemplate>
                                    <%# Eval("Week")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Year">
                                <ItemTemplate>
                                    <%# Eval("Year")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ShipStatus">
                                <ItemTemplate>
                                    <%# Eval("ShipStatus")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IRID">
                                <ItemTemplate>
                                    <%# Eval("IRID")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IRName">
                                <ItemTemplate>
                                    <%# Eval("IRName")%>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
                <br />
                <br />
                <asp:Panel runat="server" ID="panelButton">
                    <br />
                    <asp:Button ID="btnPacked" ToolTip="Holds the shipments" Text="Hold Shipment" CssClass="xTextBox"
                        runat="server" OnClick="btnPacked_Click" />
                    <input type="button" id="btnExport" onclick="javascript:getExcel();" class="xTextBox"
                        value="Export to Excel" />
                </asp:Panel>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnGo" />
                <asp:AsyncPostBackTrigger ControlID="btnSearchByShip" />
                <asp:AsyncPostBackTrigger ControlID="btnSearchByProd" />
                <asp:AsyncPostBackTrigger ControlID="btnPacked" />
            </Triggers>
        </asp:UpdatePanel>
        <asp:Button ID="btnExport1" Style="display: none;" ToolTip="Export to Excel" Text="Export to Excel"
            CssClass="xTextBox" runat="server" OnClick="btnExport_Click" />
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

        <script language="javascript" type="text/javascript">

function CheckAll( checkAllBox )                     
 {                             
 //var frm = document.forms['aspnetForm'];         
 var ChkState=checkAllBox.checked;

 for(i=0;i< theForm.length;i++)                               
 {                                                                
        e=theForm.elements[i];                                 
       if(e.type=='checkbox' && e.name.indexOf('chkCheck') != -1)
           e.checked= ChkState ;     
                           
  }
                                                             
 }  
 
 function CheckChanged()                                
{                                                                
// var frm = document.forms['aspnetForm'];                             
  var boolAllChecked;                                         
  boolAllChecked=true;
                                   
  for(i=0;i< theForm.length;i++)                               
  {                                                               
   e=theForm.elements[i];                                        
  if ( e.type=='checkbox' && e.name.indexOf('chkCheck') != -1 )
     if(e.checked== false)                               
      {                                                            
        boolAllChecked=false;                              
        break;                                                  
    }                                                            
 }                                                                 

     if( boolAllChecked==false) 
      {     
        document.getElementById("chkAll").checked= false ;                                       
      }
     else 
      {                                                       
        document.getElementById("chkAll").checked= true; 
        
      }                                                      
 }
 
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   return false;
 }
 
 function getExcel()
 {
 document.getElementById('ctl00_MainContent_btnExport1').click();
 return false;
 }
        </script>

        <script language="javascript" type="text/javascript">
 function flipflop(src)
 {
    document.getElementById("ctl00_MainContent_ddlProductCode").value= src;
    document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value= src;
 }
 
  function flipflop1(src)
 {
    document.getElementById("ctl00_MainContent_ddlProductCode1").value= src;
    document.getElementById("ctl00_MainContent_ddlProductName1").value= src;
 }
 
  function GetQCForm(src)
  {
    document.getElementById("ctl00_MainContent_hdnOrderid").value=src;
    document.getElementById("ctl00_MainContent_btnGetQCform").click();
  } 
  
  function checkBatchLotNo()
  {
    var errmsg="";
     if(document.getElementById("ctl00_MainContent_txttxtBatchNo").value == "" && document.getElementById("ctl00_MainContent_txtLotNo").value == "")
     {
       return  confirm("Do you want to proceed picking/Packing without Batchno and Lotno ? ");
     }
     else if(document.getElementById("ctl00_MainContent_txttxtBatchNo").value == "" || document.getElementById("ctl00_MainContent_txtLotNo").value == "")
     {
          if(document.getElementById("ctl00_MainContent_txttxtBatchNo").value == "")
            return  confirm("Do you want to proceed picking/Packing without Batchno? ");
            
          if(document.getElementById("ctl00_MainContent_txtLotNo").value == "")
            return  confirm("Do you want to proceed picking/Packing without Lotno? ");
     }
     else
       return true;
    
  }
        </script>

        &nbsp;
        <asp:Button ID="btnGetQCform" OnClick="btnGetQCform_Click" runat="server" Style="display: none;" />
        <asp:HiddenField ID="hdnOrderid" runat="server" />
</asp:Content>
