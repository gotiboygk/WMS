<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Template.master"
    CodeFile="BulkReturnshipment.aspx.cs" Inherits="Incoming_BulkReshipment" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxtoolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
<style>
   .chkAll 
   {
   	cursor: auto;
   }
   </style>
    <script type="text/javascript">
function SelectAllCheckboxes(chk)
{
//document.getElementById('#<%=gvwShipment.ClientID%>').find("input:checkbox").each(function () {
var gvcheck = document.getElementById('<%=gvwShipment.ClientID%>');
for (i = 0; i < gvcheck.rows.length; i++) {
var inputs = gvcheck.rows[i].getElementsByTagName('input');
inputs[0].checked = chk.checked;
}

}
    </script>
    
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/dialog.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/pager.css" />
    <link type="text/css" rel="Stylesheet" href="../Includes/Assets/css/grid.css" />
    
    <div class="Section">
        Returned Shipment_Bulk</div>
    <div id="divNonprint">
        &nbsp; &nbsp; &nbsp; IR ID.
        <asp:TextBox ID="txtIRID" CssClass="xTextBox" runat="server" MaxLength="8"></asp:TextBox>
        <asp:RequiredFieldValidator ID="rfvIRID" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="txtIRID" Display="None" ErrorMessage="Please Enter IR ID"
            runat="server" ValidationGroup="Search" />
              <ajaxtoolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender3" TargetControlID="rfvIRID"
            HighlightCssClass="xError" />
        &nbsp; &nbsp; &nbsp; From Storage Location
        <asp:DropDownList ID="ddlWarehouses" DataTextField="DefaultLookUpText" DataValueField="WarehouseSupplID"
            EnableViewState="true" runat="server" CssClass="xTextBox" TabIndex="0" AppendDataBoundItems="true">
            <asp:ListItem Value="">Select Warehouse</asp:ListItem>
        </asp:DropDownList>
        <asp:RequiredFieldValidator ID="rfvWarehouse" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="ddlWarehouses" Display="None" ErrorMessage=" Please Select Warehouse"
            runat="server" ValidationGroup="Search" />
        <ajaxtoolkit:ValidatorCalloutExtender runat="server" ID="vrfvWarehouse" TargetControlID="rfvWarehouse"
            HighlightCssClass="xError" />
        <ajaxtoolkit:ListSearchExtender ID="lseWarehouseSupplimentWarehouseSupplimentIDList"
            PromptCssClass="ListSearchExtenderPrompt" QueryTimeout="2000" runat="server"
            QueryPattern="Contains" TargetControlID="ddlWarehouses" />
        <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" SelectMethod="GetWarehouseSuppliments"
            TypeName="QI.BLL.WMS.WarehouseSuppliment"></asp:ObjectDataSource>
       &nbsp; &nbsp;
        <asp:Button ID="btnSearch" runat="server" CssClass="xTextBox" Text="Search" ToolTip="Search the return shipment"
            ValidationGroup="Search" OnClick="btnSearch_Click" />
        <br />
        <br />
        <asp:Label ID="lblMsg" ForeColor="Red" runat="server">Note: Shipment(s) can only be returned within the same plan (World Plan to World Plan, Local Plan to Local Plan)</asp:Label>
        <br />
        <br />
    </div>

    <div>
        <asp:UpdatePanel ID="udpMain" runat="server" RenderMode="Inline" UpdateMode="Conditional">
            <ContentTemplate>
                <p>
                    <asp:GridView ID="gvwShipment" runat="server" CssClass="grid-view" AutoGenerateColumns="false" HeaderStyle-CssClass="header">
                        <Columns>
                            <asp:TemplateField>
                                <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="20px"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Center" Width="20px"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chk_all" CssClass="chkAll" runat="server" onclick="SelectAllCheckboxes(this)"></asp:CheckBox>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk_shipno" runat="server"></asp:CheckBox>
                                </ItemTemplate>
                                <FooterStyle Wrap="False"></FooterStyle>
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderText="ShipNo">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_shipNo" runat="server" Text='<%# Bind("ShipNo") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Order No">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_orderNo" runat="server" Text='<%# Bind("OrderNo") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Product">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_productCode" runat="server" Text='<%# Bind("ProdCode") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Product Desc">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_prodDesc" runat="server" Text='<%# Bind("Product") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Country">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_country" runat="server" Text='<%# Bind("Country") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IR ID">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_IRID" runat="server" Text='<%# Bind("IRID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Shipment Status">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_status" runat="server" Text='<%# Bind("Status") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Quantity">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_qty" runat="server" Text='<%# Bind("Quantity") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%-- <asp:BoundColumn DataField="RSIDNo" HeaderText="OIS No."></asp:BoundColumn>--%>
                        </Columns>
                        <%--<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999"></PagerStyle>--%>
                    </asp:GridView>
                </p>
                </div>
                <div>
                    <asp:UpdatePanel ID="udpPanel" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                        <ContentTemplate>
                            <table cellpadding="4" cellspacing="4" border="0">
                                <tr>
                                    <td>
                                        Remarks  <label style="color:Red;">*</label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtDocumentReference" runat="server" Columns="50" Rows="2" TextMode="MultiLine"
                                            MaxLength="30" CssClass="xTextBox" />
                                        <asp:RequiredFieldValidator ID="rfvRemarks" runat="server" EnableClientScript="true"
                                            SetFocusOnError="true" ControlToValidate="txtDocumentReference" Display="None"
                                            ErrorMessage="Please Enter Remarks" ValidationGroup="Confirm" />
                                        <ajaxtoolkit:ValidatorCalloutExtender ID="vcerfvRemarks" runat="server" TargetControlID="rfvRemarks"
                                            HighlightCssClass="xError" />
                                    </td>
                                </tr>
                                <asp:UpdatePanel ID="updPanelLoc" runat="server" RenderMode="Inline" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <tr>
                                            <td>
                                                Storage Type <label style="color:Red;">*</label>
                                            </td>
                                            <td>
                                                <div>
                                                    <asp:DropDownList ID="ddlStorageType" runat="server" CssClass="xTextBox" DataTextField="DefaultLookUpText"
                                                        DataValueField="StorageTypeID" AutoPostBack="true" OnSelectedIndexChanged="ddlStorageType_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                    <br />
                                                    <br />
                                                    <asp:RequiredFieldValidator ID="rfvStorageType" runat="server" EnableClientScript="true"
                                                        SetFocusOnError="true" ControlToValidate="ddlStorageType" Display="None" ErrorMessage=" Please Select Storage Type"
                                                        ValidationGroup="Confirm" />
                                                    <ajaxtoolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender1"
                                                        TargetControlID="rfvStorageType" HighlightCssClass="xError" />
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                Location <label style="color:Red;">*</label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlLocation" runat="server" CssClass="xTextBox" DataTextField="DefaultLookUpTextWithSpace"
                                                    DataValueField="LocationID">
                                                    <asp:ListItem>--Select Location--</asp:ListItem>
                                                </asp:DropDownList>
                                               <label style="color:Red;" runat="server" id="lbl_location">*</label>
                                            </td>
                                        </tr>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                                <tr>
                                    <td>
                                        Stock Type  <label style="color:Red;">*</label>
                                    </td>
                                    <td>
                                        <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:DropDownList ID="ddlStockType" runat="server" CssClass="xTextBox" DataTextField="DefaultLookUpText"
                                                    DataValueField="StockTypeId" >
                                                </asp:DropDownList>
                                                
                                                <br />
                                                <asp:DropDownList ID="ddlSubStockType" runat="server" CssClass="xTextBox">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvStockType" runat="server" EnableClientScript="true"
                                                    SetFocusOnError="true" ControlToValidate="ddlStockType" Display="None" ErrorMessage=" Please Select Stock Type"
                                                    ValidationGroup="Confirm" />
                                                <ajaxtoolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="server"
                                                    TargetControlID="rfvStockType" HighlightCssClass="xError" />
                                                    
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Expiry Date
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtExpiryDate" runat="server" Columns="10" CssClass="xTextBox" />
                                        <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                                        <ajaxtoolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false"
                                            CssClass="MyCalendar" runat="server" TargetControlID="txtExpiryDate" PopupButtonID="imgOrderDate" />
                                        <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true"
                                            ValidationExpression=".{1,20}$" ControlToValidate="txtExpiryDate" Display="None"
                                            ErrorMessage=" Field is greater than 20 characters" runat="server" />
                                        <ajaxtoolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate"
                                            HighlightCssClass="xError" />
                                        <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true"
                                            Display="None" ControlToValidate="txtExpiryDate" Operator="DataTypeCheck" Type="Date"
                                            ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                                        <ajaxtoolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate"
                                            HighlightCssClass="xError" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Batch No
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtBatchNo" runat="server" MaxLength="30" Width="60px" CssClass="xTextBox"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Lot No
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtLotNo" runat="server" MaxLength="30" Width="60px" CssClass="xTextBox"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Custom Description
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtExternal" runat="server" MaxLength="30" Width="60px" CssClass="xTextBox"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        AWB
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAWB" runat="server" MaxLength="50" Width="60px" CssClass="xTextBox"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </ContentTemplate>
                        <Triggers>
                            <%--<asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />--%>
                           
                        </Triggers>
                    </asp:UpdatePanel>
                    <asp:Button ID="btnConfirm" runat="server" CssClass="xTextBox" OnClientClick="return confirm('Do you want to return this shipment?');"
                        ToolTip="Confirm the returned shipment" Text="Confirm Return" OnClick="btnConfirm_Click"
                        ValidationGroup="Confirm" />
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
                 
            </Triggers>
        </asp:UpdatePanel>
    </div>
    <br />
</asp:Content>
