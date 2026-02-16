<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false"
    AutoEventWireup="true" CodeFile="wsOutstandingByWarehouse.aspx.cs" Inherits="QI.UI.Admin.Admin_Inventory_StockMovement"
    Title="Shipments Outstanding" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section1">
        Outstanding Shipment</div>
    <p>
    </p>
    <div id="divNonprint">
        Product
        <asp:DropDownList onchange="flipflop(this.value);" ID="ddlProductSupplimentProductSupplimentIDList"
            DataTextField="DefaultLookUpText" DataValueField="ProductID" EnableViewState="true"
            runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
            <asp:ListItem Value="">Select Product (By Name)</asp:ListItem>
        </asp:DropDownList>
        <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList"
            runat="server" TargetControlID="ddlProductSupplimentProductSupplimentIDList" />
        <asp:DropDownList onchange="flipflop(this.value);" ID="ddlProductCode" DataTextField="ProductID"
            DataValueField="ProductID" EnableViewState="true" runat="server" CssClass="xTextBox"
            AppendDataBoundItems="true">
            <asp:ListItem Value="">Select Product (By Code)</asp:ListItem>
        </asp:DropDownList>
        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
        <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" SelectMethod="GetProductSuppliments"
            TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource>
        <br />
        <br />
        Warehouse
        <asp:DropDownList ID="ddlWarehouseFrom" DataTextField="DefaultLookUpText" DataValueField="WarehouseID"
            EnableViewState="true" runat="server" CssClass="xTextBox" TabIndex="0" AppendDataBoundItems="true">
            <asp:ListItem Value="">Select Warehouse</asp:ListItem>
        </asp:DropDownList>
        <asp:RequiredFieldValidator ID="rfvWarehouseFrom" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="ddlWarehouseFrom" Display="None" ErrorMessage=" Please Select Warehouse"
            runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWarehouseFrom" TargetControlID="rfvWarehouseFrom"
            HighlightCssClass="xError" />
        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender4" PromptCssClass="ListSearchExtenderPrompt"
            QueryTimeout="2000" runat="server" TargetControlID="ddlWarehouseFrom" />
        &nbsp; Country
        <asp:DropDownList ID="ddlValidCountryCountryCodeList" DataSourceID="objValidCountryList"
            DataTextField="DefaultLookUpText" DataValueField="CountryCode" EnableViewState="true"
            runat="server" CssClass="xTextBox" AppendDataBoundItems="true">
            <asp:ListItem Value="">Select Country</asp:ListItem>
        </asp:DropDownList>
        <%--<asp:RequiredFieldValidator ID="rfvCountry" EnableClientScript="true" SetFocusOnError="true"
            ControlToValidate="ddlValidCountryCountryCodeList" Display="None" ErrorMessage=" Please Select Country"
            runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvCountry" TargetControlID="rfvCountry"
            HighlightCssClass="xError" />
        <ajaxToolkit:ListSearchExtender ID="lseValidCountryCountryCodeList" runat="server"
            TargetControlID="ddlValidCountryCountryCodeList" />--%>
        <asp:ObjectDataSource ID="objValidCountryList" runat="server" SelectMethod="GetValidCountries"
            TypeName="QI.BLL.Inventory.ValidCountry"></asp:ObjectDataSource>
        <br />
        <br />
        Shipment Status
        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="xTextBox">
            <asp:ListItem Value="Normal Outstanding">Normal Outstanding</asp:ListItem>
            <asp:ListItem Value="Packed">Packed</asp:ListItem>
            <asp:ListItem Value="Shipments To TCO">Shipments To TCO</asp:ListItem>
            <asp:ListItem Value="Hold">Hold</asp:ListItem>
        </asp:DropDownList>
        Year From
        <asp:TextBox ID="txtYear" runat="server" Columns="4" CssClass="xTextBox" />
        <asp:CompareValidator ID="cvYearFrom" EnableClientScript="true" SetFocusOnError="true"
            Display="None" ControlToValidate="txtYear" Operator="DataTypeCheck" Type="Integer"
            ErrorMessage=" Please enter a valid Integer Value" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvYearFrom" TargetControlID="cvYearFrom"
            HighlightCssClass="xError" />
        Week From
        <asp:TextBox ID="txtWeekFrom" runat="server" Columns="2" CssClass="xTextBox" />
        <asp:CompareValidator ID="cvWeekFrom" EnableClientScript="true" SetFocusOnError="true"
            Display="None" ControlToValidate="txtWeekFrom" Operator="DataTypeCheck" Type="Integer"
            ErrorMessage=" Please enter a valid Integer Value" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWeekFrom" TargetControlID="cvWeekFrom"
            HighlightCssClass="xError" />
        Week To
        <asp:TextBox ID="txtToWeek" runat="server" Columns="2" CssClass="xTextBox" />
        <asp:CompareValidator ID="cvToWeek" EnableClientScript="true" SetFocusOnError="true"
            Display="None" ControlToValidate="txtToWeek" Operator="DataTypeCheck" Type="Integer"
            ErrorMessage=" Please enter a valid Integer Value" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvToWeek" TargetControlID="cvToWeek"
            HighlightCssClass="xError" />
        <asp:Button ID="btnGo" Text="Search" CausesValidation="true" CssClass="xTextBox"
            runat="server" ToolTip="Search The Product Movement" OnClick="btnGo_Click" />
        <asp:Button Style="display: none;" ID="btnExport" Text="Export to Excel" CausesValidation="false"
            CssClass="xTextBox" runat="server" ToolTip="Export The result to Excel" OnClick="btnExport_Click" />
        &nbsp;&nbsp;
        <asp:Button ID="btnPrint" OnClientClick="return printme();" ToolTip="Print" Text="Print"
            CssClass="xTextBox" runat="server" />&nbsp;
        <br />
        <br />
    </div>
    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:GridView OnDataBound="gvwUser_DataBound" OnRowCommand="gvwUser_RowCommand" OnRowCreated="gvwUser_RowCreated"
                ID="gvwStockMovement" runat="server" BorderWidth="0px" CellPadding="3" CellSpacing="1"
                CssClass="grid-view" OnRowDataBound="gvwStockMovement_RowDataBound">
                <EmptyDataTemplate>
                    <strong>No outstanding shipment to show.</strong>
                </EmptyDataTemplate>
                <Columns>
                    <asp:TemplateField HeaderText="SNo">
                        <ItemTemplate>
                            <strong>
                                <%# Container.DataItemIndex +1 %>
                            </strong>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnGo" />
            <asp:PostBackTrigger ControlID="btnExport" />
        </Triggers>
    </asp:UpdatePanel>
    <asp:UpdateProgress ID="udProgress" runat="server" DisplayAfter="100" Visible="true"
        DynamicLayout="true">
        <ProgressTemplate>
            <img border="0" src="../Images/Global/ProgressIndicator.gif" />
        </ProgressTemplate>
    </asp:UpdateProgress>

    <script language="javascript" type="text/javascript">
 function flipflop(src)
 {   
     document.getElementById("ctl00_MainContent_ddlProductCode").value=src; 
     document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value=src;
 }
 
 function hideshow(src)
 {
   document.getElementById("ctl00_MainContent_btnExport").style.display=src;
 }
    </script>

    <script language="javascript" type="text/javascript">
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   return false;
 }
    </script>

</asp:Content>
