<%@ Page Title="" Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="VihaanReport.aspx.cs" Inherits="Reports_VihaanReport" culture="auto" meta:resourcekey="PageResource1" uiculture="auto" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div id="divNonprint">
        <br />
        <br />

     Search By Product
        <asp:DropDownList ID = "ddlProducts"
                              onchange="flipflop(this.value);"
                              DataTextField="DefaultLookUpText"
                              DataValueField="ProductSupplimentID"
                              EnableViewState="true"
                              runat="server"
                              CssClass="xTextBox"
                              AppendDataBoundItems="true" >
            <asp:ListItem Value="">All Products(By Name)</asp:ListItem>
        </asp:DropDownList>
        <ajaxtoolkit:listsearchextender ID="ListSearchExtender1" runat="server" 
            TargetControlID="ddlProducts" />
        <asp:DropDownList ID = "ddlProductCode"
                          DataTextField="ProductID"
                          DataValueField="ProductSupplimentID"
                          onchange="javascript:flipflop(this.value);" 
                          EnableViewState="true"
                          runat="server"
                          CssClass="xTextBox"
                          AppendDataBoundItems="true" >
            <asp:ListItem Value="">All Product(By Code)</asp:ListItem>
        </asp:DropDownList>
        <ajaxtoolkit:listsearchextender ID="ListSearchExtender2" runat="server" 
            TargetControlID="ddlProductCode" />
            
        &nbsp;&nbsp;
        
        <asp:Button id="btnSearch" Text="Search" CausesValidation="False" CssClass="xTextBox"
      runat="server" ToolTip="Search Data" onclick="btnSearch_Click" 
        meta:resourcekey="btnSearchResource1" />
        
        &nbsp;&nbsp;&nbsp;
 
        <asp:Button id="btnExport" Text="Export to Excel" CausesValidation="False" CssClass="xTextBox"
      runat="server" onclick="btnExport_Click" 
        meta:resourcekey="btnExportResource1" />
        

        <br />
        <br />
  <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
      <ContentTemplate>
    <asp:GridView ID="gvwOSList" runat="server" AllowPaging="True" 
        AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
        CssClass="grid-view" ondatabound="gvwOSList_DataBound" 
        onrowcommand="gvwOSList_RowCommand" 
        onrowcreated="gvwOSList_RowCreated"
        meta:resourcekey="gvwOSListResource1" 
        onpageindexchanging="gvwOSList_PageIndexChanging" 
              onrowdatabound="gvwOSList_RowDataBound">
        <Columns>
            <asp:TemplateField>
                <HeaderTemplate>
                       <asp:Label ID="lblHeader" runat="server" Text='Ready for Invoicing' meta:resourcekey="lblHeaderResource1"></asp:Label>
                    <input id='chkAll' onclick='CheckAll(this);' type='checkbox'/>
                </HeaderTemplate>
                <ItemStyle HorizontalAlign="Center" />
                   <ItemTemplate>
                     <asp:CheckBox onclick="CheckChanged();" ID="chkCheck" runat="server" meta:resourcekey="chkTickResource1" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Year" meta:resourcekey="TemplateFieldResource2">
                <ItemTemplate>
                    <asp:Label ID="lblYear" runat="server" Text='<%# Eval("Year") %>' 
                        meta:resourcekey="lblYearResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Week" meta:resourcekey="TemplateFieldResource3">
                <ItemTemplate>
                    <asp:Label ID="lblWeek" runat="server" Text='<%# Eval("Week") %>' 
                        meta:resourcekey="lblWeekResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Receipt Date" 
                meta:resourcekey="TemplateFieldResource4">
                <ItemTemplate>
                    <asp:Label ID="lblReceiptDate" runat="server" Text='<%# Eval("Receipt Date") %>' 
                        meta:resourcekey="lblReceiptDateResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Receipt No" 
                meta:resourcekey="TemplateFieldResource5">
                <ItemTemplate>
                    <asp:Label ID="lblReceiptNo" runat="server" Text='<%# Eval("Receipt No") %>' 
                        meta:resourcekey="lblReceiptNoResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Order No" 
                meta:resourcekey="TemplateFieldResource6">
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" runat="server" Text='<%# Eval("Order No") %>' 
                        meta:resourcekey="lblOrderNoResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Ship No" 
                meta:resourcekey="TemplateFieldResource7">
                <ItemTemplate>
                    <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("Ship No") %>' 
                        meta:resourcekey="lblShipNoResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product Code" 
                meta:resourcekey="TemplateFieldResource8">
                <ItemTemplate>
                    <asp:Label ID="lblProdCode" runat="server" Text='<%# Eval("Product Code") %>' 
                        meta:resourcekey="lblProdCodeResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product Name" 
                meta:resourcekey="TemplateFieldResource9">
                <ItemTemplate>
                    <asp:Label ID="lblProdName" runat="server" Text='<%# Eval("Product Name") %>' 
                        meta:resourcekey="lblProdNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Available Qty" 
                meta:resourcekey="TemplateFieldResource10">
                <ItemTemplate>
                    <asp:Label ID="lblAvailableQty" runat="server" Text='<%# Eval("Available Qty") %>' 
                        meta:resourcekey="lblAvailableQtyResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Full Price" 
                meta:resourcekey="TemplateFieldResource11">
                <ItemTemplate>
                    <asp:Label ID="lblFullPrice" runat="server" Text='<%# Eval("Full Price") %>' 
                        meta:resourcekey="lblFullPriceResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="VAT 5%" 
                meta:resourcekey="TemplateFieldResource12">
                <ItemTemplate>
                    <asp:Label ID="lblVAT5" runat="server" Text='<%# Eval("VAT5%") %>' 
                        meta:resourcekey="lblVAT5Resource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="VAT 5.5%" 
                meta:resourcekey="TemplateFieldResource13">
                <ItemTemplate>
                    <asp:Label ID="lblVAT5_5" runat="server" Text='<%# DataBinder.GetPropertyValue(Container.DataItem, "VAT5.5%") %>' 
                        meta:resourcekey="lblVAT5_5Resource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="VAT 14%" 
                meta:resourcekey="TemplateFieldResource14">
                <ItemTemplate>
                    <asp:Label ID="lblVAT14" runat="server" Text='<%# Eval("VAT14%") %>' 
                        meta:resourcekey="lblVAT14Resource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="VAT 14.5%" 
                meta:resourcekey="TemplateFieldResource15">
                <ItemTemplate>
                    <asp:Label ID="lblVAT14_5" runat="server" Text='<%# DataBinder.GetPropertyValue(Container.DataItem, "VAT14.5%") %>' 
                        meta:resourcekey="lblVAT14_5Resource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Ship Fee" 
                meta:resourcekey="TemplateFieldResource16">
                <ItemTemplate>
                    <asp:Label ID="lblShipFee" runat="server" Text='<%# Eval("Ship Fee") %>' 
                        meta:resourcekey="lblShipFeeResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Paid Amount" 
                meta:resourcekey="TemplateFieldResource17">
                <ItemTemplate>
                    <asp:Label ID="lblPaidAmount" runat="server" Text='<%# Eval("Paid Amount") %>' 
                        meta:resourcekey="lblPaidAmountResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Octroi" 
                meta:resourcekey="TemplateFieldResource18">
                <ItemTemplate>
                    <asp:Label ID="lblOctroi" runat="server" Text='<%# Eval("Octroi") %>' 
                        meta:resourcekey="lblOctroiResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Currency" 
                meta:resourcekey="TemplateFieldResource19">
                <ItemTemplate>
                    <asp:Label ID="lblCurrency" runat="server" Text='<%# Eval("Currency") %>' 
                        meta:resourcekey="lblCurrencyResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Payment Mode" 
                meta:resourcekey="TemplateFieldResource20">
                <ItemTemplate>
                    <asp:Label ID="lblPaymentMode" runat="server" Text='<%# Eval("Payment Mode") %>' 
                        meta:resourcekey="lblPaymentModeResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Qty" meta:resourcekey="TemplateFieldResource21">
                <ItemTemplate>
                    <asp:Label ID="lblQty" runat="server" Text='<%# Eval("Qty") %>' 
                        meta:resourcekey="lblQtyResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="BV" meta:resourcekey="TemplateFieldResource22">
                <ItemTemplate>
                    <asp:Label ID="lblBV" runat="server" Text='<%# Eval("BV") %>' 
                        meta:resourcekey="lblBVResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="EV Point" 
                meta:resourcekey="TemplateFieldResource23">
                <ItemTemplate>
                    <asp:Label ID="lblEV" runat="server" Text='<%# Eval("EV Point") %>' 
                        meta:resourcekey="lblEVResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Demand Draft Value" 
                meta:resourcekey="TemplateFieldResource24">
                <ItemTemplate>
                    <asp:Label ID="lblDemandDraft" runat="server" 
                        Text='<%# Eval("Demand Draft Value") %>' 
                        meta:resourcekey="lblDemandDraftResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="IRID" meta:resourcekey="TemplateFieldResource25">
                <ItemTemplate>
                    <asp:Label ID="lblIRID" runat="server" Text='<%# Eval("IRID") %>' 
                        meta:resourcekey="lblIRIDResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="IR Name" 
                meta:resourcekey="TemplateFieldResource26">
                <ItemTemplate>
                    <asp:Label ID="lblIRName" runat="server" Text='<%# Eval("IR Name") %>' 
                        meta:resourcekey="lblIRNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Add1" meta:resourcekey="TemplateFieldResource27">
                <ItemTemplate>
                    <asp:Label ID="lblAdd1" runat="server" Text='<%# Eval("Add1") %>' 
                        meta:resourcekey="lblAdd1Resource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Add2" meta:resourcekey="TemplateFieldResource28">
                <ItemTemplate>
                    <asp:Label ID="lblAdd2" runat="server" Text='<%# Eval("Add2") %>' 
                        meta:resourcekey="lblAdd2Resource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="City" meta:resourcekey="TemplateFieldResource29">
                <ItemTemplate>
                    <asp:Label ID="lblCity" runat="server" Text='<%# Eval("City") %>' 
                        meta:resourcekey="lblCityResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="State" 
                meta:resourcekey="TemplateFieldResource30">
                <ItemTemplate>
                    <asp:Label ID="lblState" runat="server" Text='<%# Eval("State") %>' 
                        meta:resourcekey="lblStateResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Zip Code" 
                meta:resourcekey="TemplateFieldResource31">
                <ItemTemplate>
                    <asp:Label ID="lblZipCode" runat="server" Text='<%# Eval("Zip Code") %>' 
                        meta:resourcekey="lblZipCodeResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Country" 
                meta:resourcekey="TemplateFieldResource32">
                <ItemTemplate>
                    <asp:Label ID="lblCountry" runat="server" Text='<%# Eval("Country") %>' 
                        meta:resourcekey="lblCountryResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="ContactNo Home" 
                meta:resourcekey="TemplateFieldResource33">
                <ItemTemplate>
                    <asp:Label ID="lblContactHome" runat="server" 
                        Text='<%# Eval("ContactNo Home") %>' meta:resourcekey="lblContactHomeResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="ContactNo Mobile" 
                meta:resourcekey="TemplateFieldResource34">
                <ItemTemplate>
                    <asp:Label ID="lblContactMobile" runat="server" 
                        Text='<%# Eval("ContactNo Mobile") %>' 
                        meta:resourcekey="lblContactMobileResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Email" 
                meta:resourcekey="TemplateFieldResource35">
                <ItemTemplate>
                    <asp:Label ID="lblEmail" runat="server" Text='<%# Eval("Email") %>' 
                        meta:resourcekey="lblEmailResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Preferred Time of Delivery" 
                meta:resourcekey="TemplateFieldResource36">
                <ItemTemplate>
                    <asp:Label ID="lblTimeDelivery" runat="server" 
                        Text='<%# Eval("Preferred Time Delivery") %>' meta:resourcekey="lblTimeDeliveryResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Date Passed" 
                meta:resourcekey="TemplateFieldResource37">
                <ItemTemplate>
                    <asp:Label ID="lblDatePassed" runat="server" Text='<%# Eval("Date Passed") %>' 
                        meta:resourcekey="lblDatePassedResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>

         <EmptyDataTemplate>
             <strong>No Vihaan OS Available.</strong>
         </EmptyDataTemplate>
    </asp:GridView>
  
    
    <br />
              
          <asp:GridView ID="gvwOSList1" runat="server" AllowPaging="false" 
              AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
              CssClass="grid-view" meta:resourcekey="gvwOSList1Resource1" 
              Visible="False" ondatabound="gvwOSList1_DataBound" 
              onrowcommand="gvwOSList1_RowCommand" onrowcreated="gvwOSList1_RowCreated" 
              onpageindexchanging="gvwOSList1_PageIndexChanging"  >
              <Columns>
                  <asp:TemplateField HeaderText="Year" meta:resourcekey="TemplateFieldResource2">
                      <ItemTemplate>
                          <asp:Label ID="lblYear0" runat="server" meta:resourcekey="lblYearResource1" 
                              Text='<%# Eval("Year") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Week" meta:resourcekey="TemplateFieldResource3">
                      <ItemTemplate>
                          <asp:Label ID="lblWeek0" runat="server" meta:resourcekey="lblWeekResource1" 
                              Text='<%# Eval("Week") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Receipt Date" 
                      meta:resourcekey="TemplateFieldResource4">
                      <ItemTemplate>
                          <asp:Label ID="lblReceiptDate0" runat="server" 
                              meta:resourcekey="lblReceiptDateResource1" Text='<%# Eval("Receipt Date") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Receipt No" 
                      meta:resourcekey="TemplateFieldResource5">
                      <ItemTemplate>
                          <asp:Label ID="lblReceiptNo0" runat="server" 
                              meta:resourcekey="lblReceiptNoResource1" Text='<%# Eval("Receipt No") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Order No" 
                      meta:resourcekey="TemplateFieldResource6">
                      <ItemTemplate>
                          <asp:Label ID="lblOrderNo0" runat="server" 
                              meta:resourcekey="lblOrderNoResource1" Text='<%# Eval("Order No") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Ship No" 
                      meta:resourcekey="TemplateFieldResource7">
                      <ItemTemplate>
                          <asp:Label ID="lblShipNo0" runat="server" meta:resourcekey="lblShipNoResource1" 
                              Text='<%# Eval("Ship No") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Product Code" 
                      meta:resourcekey="TemplateFieldResource8">
                      <ItemTemplate>
                          <asp:Label ID="lblProdCode0" runat="server" 
                              meta:resourcekey="lblProdCodeResource1" Text='<%# Eval("Product Code") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Product Name" 
                      meta:resourcekey="TemplateFieldResource9">
                      <ItemTemplate>
                          <asp:Label ID="lblProdName0" runat="server" 
                              meta:resourcekey="lblProdNameResource1" Text='<%# Eval("Product Name") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Full Price" 
                      meta:resourcekey="TemplateFieldResource11">
                      <ItemTemplate>
                          <asp:Label ID="lblFullPrice0" runat="server" 
                              meta:resourcekey="lblFullPriceResource1" Text='<%# Eval("Full Price") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="VAT 5%" 
                      meta:resourcekey="TemplateFieldResource12">
                      <ItemTemplate>
                          <asp:Label ID="lblVAT15" runat="server" meta:resourcekey="lblVAT5Resource1" 
                              Text='<%# Eval("VAT5%") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="VAT 5.5%" 
                      meta:resourcekey="TemplateFieldResource13">
                      <ItemTemplate>
                          <asp:Label ID="lblVAT5_6" runat="server" meta:resourcekey="lblVAT5_5Resource1" 
                              Text='<%# DataBinder.GetPropertyValue(Container.DataItem, "VAT5.5%") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="VAT 14%" 
                      meta:resourcekey="TemplateFieldResource14">
                      <ItemTemplate>
                          <asp:Label ID="lblVAT16" runat="server" meta:resourcekey="lblVAT14Resource1" 
                              Text='<%# Eval("VAT14%") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="VAT 14.5%" 
                      meta:resourcekey="TemplateFieldResource15">
                      <ItemTemplate>
                          <asp:Label ID="lblVAT14_6" runat="server" 
                              meta:resourcekey="lblVAT14_5Resource1" 
                              Text='<%# DataBinder.GetPropertyValue(Container.DataItem, "VAT14.5%") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Ship Fee" 
                      meta:resourcekey="TemplateFieldResource16">
                      <ItemTemplate>
                          <asp:Label ID="lblShipFee0" runat="server" 
                              meta:resourcekey="lblShipFeeResource1" Text='<%# Eval("Ship Fee") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Paid Amount" 
                      meta:resourcekey="TemplateFieldResource17">
                      <ItemTemplate>
                          <asp:Label ID="lblPaidAmount0" runat="server" 
                              meta:resourcekey="lblPaidAmountResource1" Text='<%# Eval("Paid Amount") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Octroi" 
                      meta:resourcekey="TemplateFieldResource18">
                      <ItemTemplate>
                          <asp:Label ID="lblOctroi0" runat="server" meta:resourcekey="lblOctroiResource1" 
                              Text='<%# Eval("Octroi") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Currency" 
                      meta:resourcekey="TemplateFieldResource19">
                      <ItemTemplate>
                          <asp:Label ID="lblCurrency0" runat="server" 
                              meta:resourcekey="lblCurrencyResource1" Text='<%# Eval("Currency") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Payment Mode" 
                      meta:resourcekey="TemplateFieldResource20">
                      <ItemTemplate>
                          <asp:Label ID="lblPaymentMode0" runat="server" 
                              meta:resourcekey="lblPaymentModeResource1" Text='<%# Eval("Payment Mode") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Qty" meta:resourcekey="TemplateFieldResource21">
                      <ItemTemplate>
                          <asp:Label ID="lblQty0" runat="server" meta:resourcekey="lblQtyResource1" 
                              Text='<%# Eval("Qty") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="BV" meta:resourcekey="TemplateFieldResource22">
                      <ItemTemplate>
                          <asp:Label ID="lblBV0" runat="server" meta:resourcekey="lblBVResource1" 
                              Text='<%# Eval("BV") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="EV Point" 
                      meta:resourcekey="TemplateFieldResource23">
                      <ItemTemplate>
                          <asp:Label ID="lblEV0" runat="server" meta:resourcekey="lblEVResource1" 
                              Text='<%# Eval("EV Point") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Demand Draft Value" 
                      meta:resourcekey="TemplateFieldResource24">
                      <ItemTemplate>
                          <asp:Label ID="lblDemandDraft0" runat="server" 
                              meta:resourcekey="lblDemandDraftResource1" 
                              Text='<%# Eval("Demand Draft Value") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="IRID" meta:resourcekey="TemplateFieldResource25">
                      <ItemTemplate>
                          <asp:Label ID="lblIRID0" runat="server" meta:resourcekey="lblIRIDResource1" 
                              Text='<%# Eval("IRID") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="IR Name" 
                      meta:resourcekey="TemplateFieldResource26">
                      <ItemTemplate>
                          <asp:Label ID="lblIRName0" runat="server" meta:resourcekey="lblIRNameResource1" 
                              Text='<%# Eval("IR Name") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Add1" meta:resourcekey="TemplateFieldResource27">
                      <ItemTemplate>
                          <asp:Label ID="lblAdd3" runat="server" meta:resourcekey="lblAdd1Resource1" 
                              Text='<%# Eval("Add1") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Add2" meta:resourcekey="TemplateFieldResource28">
                      <ItemTemplate>
                          <asp:Label ID="lblAdd4" runat="server" meta:resourcekey="lblAdd2Resource1" 
                              Text='<%# Eval("Add2") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="City" meta:resourcekey="TemplateFieldResource29">
                      <ItemTemplate>
                          <asp:Label ID="lblCity0" runat="server" meta:resourcekey="lblCityResource1" 
                              Text='<%# Eval("City") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="State" 
                      meta:resourcekey="TemplateFieldResource30">
                      <ItemTemplate>
                          <asp:Label ID="lblState0" runat="server" meta:resourcekey="lblStateResource1" 
                              Text='<%# Eval("State") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Zip Code" 
                      meta:resourcekey="TemplateFieldResource31">
                      <ItemTemplate>
                          <asp:Label ID="lblZipCode0" runat="server" 
                              meta:resourcekey="lblZipCodeResource1" Text='<%# Eval("Zip Code") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Country" 
                      meta:resourcekey="TemplateFieldResource32">
                      <ItemTemplate>
                          <asp:Label ID="lblCountry0" runat="server" 
                              meta:resourcekey="lblCountryResource1" Text='<%# Eval("Country") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="ContactNo Home" 
                      meta:resourcekey="TemplateFieldResource33">
                      <ItemTemplate>
                          <asp:Label ID="lblContactHome0" runat="server" 
                              meta:resourcekey="lblContactHomeResource1" Text='<%# Eval("ContactNo Home") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="ContactNo Mobile" 
                      meta:resourcekey="TemplateFieldResource34">
                      <ItemTemplate>
                          <asp:Label ID="lblContactMobile0" runat="server" 
                              meta:resourcekey="lblContactMobileResource1" 
                              Text='<%# Eval("ContactNo Mobile") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Email" 
                      meta:resourcekey="TemplateFieldResource35">
                      <ItemTemplate>
                          <asp:Label ID="lblEmail0" runat="server" meta:resourcekey="lblEmailResource1" 
                              Text='<%# Eval("Email") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
                  <asp:TemplateField HeaderText="Date Passed" 
                      meta:resourcekey="TemplateFieldResource37">
                      <ItemTemplate>
                          <asp:Label ID="lblDatePassed0" runat="server" 
                              meta:resourcekey="lblDatePassedResource1" Text='<%# Eval("Date Passed") %>'></asp:Label>
                      </ItemTemplate>
                  </asp:TemplateField>
              </Columns>
              <EmptyDataTemplate>
                  <strong>No Vihaan OS Available.</strong>
              </EmptyDataTemplate>
          </asp:GridView>
    <br />
    <br />
    
     <asp:Panel runat="server" ID="panelButton">
        <asp:Button ID="btnPass"  Text="Pass" CssClass="xTextBox" 
        runat="server" CausesValidation="False" onclick="btnPass_Click" 
        meta:resourcekey="btnPassResource1" Visible="False"/>
       </asp:Panel>
        </ContentTemplate>
       <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" />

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
      
 
    <br />
    <br />
    <br />
    <br />
    <br />
    </div>
    
     <script language="javascript" type="text/javascript">
         function flipflop(src)
         {
            document.getElementById("ctl00_MainContent_ddlProducts").value= src;
            document.getElementById("ctl00_MainContent_ddlProductCode").value= src;
        }

        function CheckAll(checkAllBox) {
            var ChkState = checkAllBox.checked;

            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                    e.checked = ChkState;
            }
        }
        function CheckChanged() {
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
     </script>
</asp:Content>

