<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="BulkReShipment.aspx.cs" Inherits="QI.UI.Admin.Outgoing_BulkReShipment" Title="Untitled Page" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxtoolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">
    <script type="text/javascript">
function SelectAllCheckboxes(chk)
{
var gvcheck = document.getElementById('<%=gvwOrderHeader.ClientID%>');
    for (i = 0; i < gvcheck.rows.length; i++) {
    var inputs = gvcheck.rows[i].getElementsByTagName('input');
        if(typeof inputs[0] !== 'undefined'){
            inputs[0].checked = chk.checked;
        }
    }
}
    </script>
    
   <style>
   .chkAll 
   {
   	cursor: auto;
   }
   </style>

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
        <ajaxtoolkit:ValidatorCalloutExtender runat="server" ID="ValidatorCalloutExtender3"
            TargetControlID="rfvIRID" HighlightCssClass="xError" />
        &nbsp; &nbsp; &nbsp; 
       
        &nbsp; &nbsp;
        <asp:CheckBox ID="chkISM" runat="server" Text="Check ISM ?" Visible="false"/>
        <asp:Button ID="btnSearch" runat="server" CssClass="xTextBox" Text="Search" ToolTip="Search the return shipment"
            ValidationGroup="Search" OnClick="btnSearch_Click" />
        <br />
        <br />
        <asp:Label ID="lblMsg" ForeColor="Red" runat="server"></asp:Label>
        <br />
        <br />
    </div>
    <div>
        <asp:UpdatePanel ID="udpMain" runat="server" RenderMode="Inline" UpdateMode="Conditional">
            <ContentTemplate>
                <p>
                    <asp:GridView ID="gvwOrderHeader" runat="server" CssClass="grid-view" AutoGenerateColumns="false"
                     OnRowDataBound="gvwOrderHeader_RowDataBound" DataKeyNames="OrderHeaderID" OnDataBound="gvwOrderHeader_DataBound" 
                     HeaderStyle-CssClass="header">
                        <Columns>
                            <asp:TemplateField>
                                <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="20px"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Center" Width="20px"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chk_all" CssClass="chkAll"  runat="server" onclick="SelectAllCheckboxes(this)" Visible="false"></asp:CheckBox>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk_shipno" runat="server"></asp:CheckBox>
                                </ItemTemplate>
                                <FooterStyle Wrap="False"></FooterStyle>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="ShipNo">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_shipNo" runat="server" Text='<%# Bind("ShipNo") %>'></asp:Label>
                                   <asp:HiddenField ID="hid_orderLineDesc" runat="server" Value='<%# Bind("OrderLineDesc") %>' />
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
                                    <asp:Label ID="lbl_prodDesc" runat="server" Text='<%# Bind("ProdDesc") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="IR ID">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_IRID" runat="server" Text='<%# Bind("CustomerReference") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Quantity">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_qty" runat="server" Text='<%# Bind("Quantity") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Warehouse">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_warehouse" runat="server" Text='<%# Bind("Warehouse") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Shipment Status">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_status" runat="server" Text='<%# Bind("Status") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <%-- <asp:BoundColumn DataField="RSIDNo" HeaderText="OIS No."></asp:BoundColumn>--%>
                        </Columns>
                        <%--<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999"></PagerStyle>--%>
                    </asp:GridView>
                </p>
                </div>
                <div id="divRemarks" visible="false" runat="server">
                    <asp:Label ID="lblShipAction" runat="server" Font-Bold="true" Text="Is this returned shipment for Change Product?" />
                    <asp:DropDownList ID="ddlShipAction" runat="server" >
                    <asp:ListItem>--- Please select ---</asp:ListItem>
                    <asp:ListItem Value="1">Yes</asp:ListItem>
                    <asp:ListItem Value="0">No</asp:ListItem>
                    </asp:DropDownList>
                    <br />
                    <br />
                    Remarks
                    <asp:TextBox ID="txtDocumentReference" ReadOnly="false" Columns="50" Rows="2" TextMode="MultiLine"
                        MaxLength="30" CssClass="xTextBox" runat="server" />
                    <asp:RegularExpressionValidator ID="revDocumentReference" EnableClientScript="true"
                        SetFocusOnError="true" ValidationExpression=".{1,300}$" ControlToValidate="txtDocumentReference"
                        Display="None" ErrorMessage=" Field is greater than 300 characters" runat="server" />
                    <ajaxtoolkit:ValidatorCalloutExtender runat="server" ID="vrevDocumentReference" TargetControlID="revDocumentReference"
                        HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvDocumentReference" EnableClientScript="true" SetFocusOnError="true"
                        Display="None" ControlToValidate="txtDocumentReference" Operator="DataTypeCheck"
                        Type="String" ErrorMessage=" Please enter a valid String" runat="server" />
                    <ajaxtoolkit:ValidatorCalloutExtender runat="server" ID="vcvDocumentReference" TargetControlID="cvDocumentReference"
                        HighlightCssClass="xError" />
                    <br />
                    <br />
                    <asp:Button ID="btnConfirm" runat="server" CssClass="xTextBox" OnClientClick="return confirm('Do you want to return this shipment?');"
                        ToolTip="Confirm the returned shipment" Text="Confirm Return" OnClick="btnConfirm_Click"
                        ValidationGroup="Confirm" />
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
    <br />
</asp:Content>
