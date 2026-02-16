<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="RepOfficeAmendN.aspx.cs" Inherits="RepOffice_RepOfficeAmendN" Title="Untitled Page" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginRequestHandler)
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler)
        function beginRequestHandler() {
            if (window.opener && !window.opener.closed) {
                window.opener.location.reload();
            }
            parent.GetActionBlockerModelPopupON();
        }
        function endRequestHandler() {
            parent.GetActionBlockerModelPopupOFF();
        }
    </script>

    <div class="Section1">
        Rep Office Shipment Handling</div>
    <p>
    </p>
    <div id="Progressdiv" runat="server">
    
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            
        <table id="Table1" cellspacing="1" cellpadding="1" align="center" border="0" 
                style="width: 827px">
            <tr>
                <td width="25%">
                    <asp:Label ID="lblIR" runat="server">IR ID :</asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtIR" runat="server" MaxLength="10" CssClass="xTextBox"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td width="25%">
                    <asp:Label ID="lblOIS" runat="server">OIS No. :</asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtOISNo" runat="server" MaxLength="20" CssClass="xTextBox"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td width="25%">
                </td>
                <td>
                    <asp:DropDownList ID="listsearch" runat="server" Width="160px" Font-Bold="True" OnSelectedIndexChanged="listsearch_OnSelectedIndexChanged"
                        AutoPostBack="true" CssClass="xTextBox">
                        <asp:ListItem Value="1" Selected="True">Release</asp:ListItem>
                        <asp:ListItem Value="2">Return</asp:ListItem>
                        <asp:ListItem Value="3">Reship</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td width="25%">
                    <asp:Label ID="lblAction" runat="server" Font-Bold="true" Text="Is this returned shipment for Change Product??"
                        Visible="false" />
                </td>
                <td>
                    <asp:DropDownList ID="ddlShipAction" runat="server" Visible="false" CssClass="xTextBox" />
                </td>
            </tr>
            <tr>
                <td width="25%">
                    <asp:Label ID="lblStorageLoc" runat="server" Text="From Storage Location" Visible="false" />
                </td>
                <td>
                    <asp:DropDownList ID="ddlWarehouse" runat="server" 
                        DataTextField="DefaultLookUpText" DataValueField="WarehouseSupplID" EnableViewState="true"
                        CssClass="xTextBox" TabIndex="0" AppendDataBoundItems="true" Visible="false">
                        <asp:ListItem Value="">Select Warehouse</asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvWarehouse" EnableClientScript="true" SetFocusOnError="true"
                        ControlToValidate="ddlWarehouse" Display="None" ErrorMessage=" Please Select Warehouse"
                        runat="server" ValidationGroup="Search" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWarehouse" TargetControlID="rfvWarehouse"
                        HighlightCssClass="xError" />
                    <ajaxToolkit:ListSearchExtender ID="lseWarehouseSupplimentWarehouseSupplimentIDList"
                        PromptCssClass="ListSearchExtenderPrompt" QueryTimeout="2000" runat="server"
                        QueryPattern="Contains" TargetControlID="ddlWarehouse" />
                </td>
            </tr>
            <tr>
                <td width="25%">
                </td>
                <td>
                    <asp:Button ID="btnSubmit" runat="server" Width="80px" Text="Submit" OnClick="btnSubmit_Click">
                    </asp:Button>&nbsp;
                    <asp:Button ID="btnReset" runat="server" Width="80px" Text="Reset" OnClick="btnReset_Click">
                    </asp:Button>&nbsp;
                    <asp:Button ID="btnupdate" runat="server" Width="80px" Text="Update" Enabled="False"
                        OnClick="btnUpdate_Click"></asp:Button>
                </td>
            </tr>
            <tr>
                <td width="25%">
                </td>
                <td>
                    <p>
                        <asp:Label ID="lblNote" runat="server" ForeColor="Red" Visible="False">Note: Shipment(s) can only be returned within the same plan (World Plan to World Plan, Local Plan to Local Plan)</asp:Label></p>
                    <p>
                        <asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Names="Verdana" 
                            Font-Size="X-Small" ForeColor="Red"></asp:Label>
                    </p>
                </td>
            </tr>
        </table>
        <p>
            &nbsp;</p>
        <%--<asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
            DynamicLayout="true">
            <ProgressTemplate>
                <img border="0" src="../Images/Global/ProgressIndicator.gif" alt="" />
            </ProgressTemplate>
        </asp:UpdateProgress>--%>
<%--        <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
            <ContentTemplate>--%>
                <p>
                    <asp:DataGrid ID="dgresult" runat="server" CssClass="grid-view" AutoGenerateColumns="False">
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle Wrap="False" HorizontalAlign="Center" Width="20px"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Center" Width="20px"></ItemStyle>
                                <ItemTemplate>
                                    <asp:CheckBox ID="Select" runat="server"></asp:CheckBox>
                                </ItemTemplate>
                                <FooterStyle Wrap="False"></FooterStyle>
                            </asp:TemplateColumn>
                            <asp:BoundColumn DataField="Shipno" HeaderText="ShipNo"></asp:BoundColumn>
                            <asp:BoundColumn DataField="ordernum" HeaderText="Order No"></asp:BoundColumn>
                            <asp:BoundColumn DataField="ItemNo" HeaderText="Item No"></asp:BoundColumn>
                            <asp:BoundColumn DataField="Prodcode" HeaderText="Product"></asp:BoundColumn>
                            <asp:BoundColumn DataField="CountryName" HeaderText="Country"></asp:BoundColumn>
                            <asp:BoundColumn DataField="TCO" HeaderText="IR ID"></asp:BoundColumn>
                            <asp:BoundColumn DataField="IRName" HeaderText="IR Name"></asp:BoundColumn>
                            <asp:BoundColumn DataField="StatusDesc" HeaderText="Shipment Status"></asp:BoundColumn>
                            <asp:BoundColumn DataField="Remark" HeaderText="Remark"></asp:BoundColumn>
                            <asp:BoundColumn DataField="RSIDNo" HeaderText="OIS No."></asp:BoundColumn>
                            <asp:TemplateColumn HeaderText="Remark">
                                <HeaderStyle HorizontalAlign="Center" Width="150px"></HeaderStyle>
                                <ItemStyle Font-Size="XX-Small" Font-Names="Verdana" HorizontalAlign="Center" Width="150px">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtRemark" runat="server" Font-Size="XX-Small" Font-Names="Verdana"
                                        Width="150px" MaxLength="255"></asp:TextBox>
                                </ItemTemplate>
                                <FooterStyle Wrap="False"></FooterStyle>
                            </asp:TemplateColumn>
                        </Columns>
                        <%--<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999"></PagerStyle>--%>
                    </asp:DataGrid></p>
            </ContentTemplate>
        </asp:UpdatePanel>
        
        <ajaxToolkit:UpdatePanelAnimationExtender ID="updPnlExtender" runat="server" TargetControlID="updPanel">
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
        
    </div>
    <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" SelectMethod="GetWarehouseSuppliments"
        TypeName="QI.BLL.WMS.WarehouseSuppliment"></asp:ObjectDataSource>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cpFooter" runat="Server">
</asp:Content>
