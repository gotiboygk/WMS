<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="India_Invoice.aspx.cs" Inherits="QI.UI.Admin.India_Invoice" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">

    <script language="javascript" type="text/javascript">
        function ConfirmUpload() {
            var rblSelect = document.getElementById("<%= rdoselect.ClientID %>");

            if (document.getElementById("<%= rdoselect.ClientID %>" + "_0").checked)
                return confirm('Are you sure you want to Import Shipment?');
            else if (document.getElementById("<%= rdoselect.ClientID %>" + "_1").checked)
                return confirm('Are you sure you want to do Invoice Printing?');
            else
                return confirm('Are you sure you want to do Invoice Re-Print?');
        }
    </script>

    <div class="Section1">
        India Invoice</div>
    <p>
    </p>
    <table id="Table1" cellspacing="1" cellpadding="1" width="750" align="center" border="0">
        <tr>
            <%--<TD align="center" bgColor="#000000" colSpan="2"><asp:label id="Label1" runat="server" Font-Names="Verdana" ForeColor="White" Font-Bold="True"
							Font-Size="Small"> India Invoice </asp:label></TD>--%>
        </tr>
        <tr>
            <td width="25%">
            </td>
            <td>
                <asp:RadioButtonList ID="rdoselect" runat="server">
                    <asp:ListItem Value="0" Selected="True">Import Shipment</asp:ListItem>
                    <asp:ListItem Value="1">Invoice Printing</asp:ListItem>
                    <asp:ListItem Value="3">Invoice Re-Print</asp:ListItem>
                </asp:RadioButtonList>
            </td>
        </tr>
        <tr>
            <td width="25%">
                <asp:Label ID="Label2" runat="server">Order number :</asp:Label>
            </td>
            <td>
                <asp:FileUpload CssClass="xTextBox" Width="377px" ID="Fileup" runat="server" />
                <%--<INPUT id="Fileup" style="WIDTH: 377px; HEIGHT: 22px" type="file" size="43" name="Fileup"
							runat="server">--%>
            </td>
        </tr>
        <tr>
            <td width="25%">
            </td>
            <td>
            </td>
        </tr>
        <tr>
            <td width="25%">
            </td>
            <td>
                <asp:Button ID="btnupload" runat="server" Width="100px" Text="Upload" OnClick="btnUpload_Click"
                    OnClientClick="return ConfirmUpload();"></asp:Button>
                <asp:Button ID="Btnreset" runat="server" Width="100px" Text="Reset" OnClick="btnReset_Click">
                </asp:Button>
                <asp:Button ID="btnexport" runat="server" Width="100px" Text="Export" Enabled="False"
                    OnClick="btnExport_Click"></asp:Button>
            </td>
        </tr>
        <tr>
            <td width="25%" colspan="2">
                <p>
                    <font face="Verdana" color="#ff3300" size="1"><strong>** All files to upload should
                        be <a href="../Includes/Resources/india_import.xls">india_import.xls</a>&nbsp; under
                        Import Shipment&nbsp;**&nbsp;</strong></font>
                    <br>
                    <font face="Verdana" color="#ff3300" size="1"><strong>** All files to upload should
                        be <a href="../Includes/Resources/IndiaPrint.xls">IndiaPrint.xls</a>&nbsp; under
                        Invoice Printing**&nbsp;</strong></font><br>
                    <font face="Verdana" color="#ff3300" size="1"><strong>** All files to upload should
                        be <a href="../Includes/Resources/IndiaRePrint.xls">IndiaRePrint.xls</a>&nbsp; under
                        Invoice Re-Print**&nbsp;</strong></font></p>
            </td>
        </tr>
        <tr>
            <td width="25%" colspan="2">
                <a id="Reportlink" runat="server" href="javascript:GetReport('Invoice Print','IndiaInvoiceView');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Invoice Print </a>
            </td>
        </tr>
    </table>
    <p align="center">
        <asp:Label ID="lblmsg" runat="server" Font-Names="Verdana" ForeColor="Red" Font-Bold="True"
            Font-Size="X-Small" Height="100%"></asp:Label></p>
    <p>
        &nbsp;</p>
    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <p align="center">
                <asp:DataGrid ID="DataGrid1" runat="server" CssClass="grid-view">
                    <%--<FooterStyle BackColor="#CCCCCC"></FooterStyle>
					<SelectedItemStyle Font-Bold="True" ForeColor="White" BackColor="#000099"></SelectedItemStyle>
					<AlternatingItemStyle BackColor="#CCCCCC"></AlternatingItemStyle>
					<HeaderStyle Font-Bold="True" ForeColor="White" BackColor="Black"></HeaderStyle>
					<PagerStyle HorizontalAlign="Center" ForeColor="Black" BackColor="#999999"></PagerStyle>--%>
                </asp:DataGrid>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>

    <script language="javascript" type="text/javascript">
        function GetReport(title, src) {
            window.open(src + ".aspx", src, 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');
            parent.count = 0;
        }  
    </script>

</asp:Content>
