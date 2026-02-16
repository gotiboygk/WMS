<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    CodeFile="ReportsMenu.aspx.cs" Inherits="QI.UI.Admin.Admin_Reports" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section1">
        Reports</div>
    <table style="font-weight: bold;" cellpadding="3" cellspacing="3" border="0" width="100%">
        <tr>
            <td>
                <a href="javascript:GetReport('Transaction Details','OrdersDetailN');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Transaction History </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Trasaction','WMSStockMovement');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp;WMS Stock Movement </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Stock Availability','StockAvailability');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Stock Availability </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Stock Relocation Report','StockRelocationReport');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Stock Relocation Report </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Stock Count','StockCount');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Stock Count Report </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Print Location Barcode','LocationBarcode');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Print Location Barcodes </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Print Receive Note','Search4UnloadReceiveNotes');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Print Receive Note </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Incoming Orders','POs');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Incoming Orders </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Outgoing Orders','SOs');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Outgoing Orders </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Outgoing Orders Summary','SOsummary');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Outgoing Orders Summary </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Stock Transfer Orders','StockTransferReport');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Stock Transfer Orders </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('SOs Cancelled','SOsCancelled');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Stock Transfer Cancelled Orders </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Delivery Notes','DOs');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Delivery Notes </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('QC Picklist','PrintSelectiveQCchecklist');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; QC Picklist </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('SO Picklist','PrintSOPickingList');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; SO Picklist </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Shipment Summary','ShipmentSummary');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Shipment Summary </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Kitting Report','Kitting');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Kitting Report </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Unkitting Report','UnKitting');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Unkitting Report </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Kitting Picklist','KittingPicklist');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Kitting Picklist </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Possible Kittings (FG)','PossibleKittings1');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Possible Kittings </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Possible Kittings By Finished Product','PossibleKittings');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Possible Kittings By Product </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Possible Kittings By Component','PossibleKittingByCompo');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Possible Kittings By Component </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Location Space Details','LocationSpaceStats');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Location Space Details </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Unload Sheet','UnloadSheet');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Unloaded Goods </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Received Goods','ReceivedGoods');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Received Goods Order </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Receive Note','ReceiveNote');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Receive Note </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Putaway List','PutawayList');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Putaway List </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Audit Trail','AuditTrail');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Audit Trail Report </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Change Log','ChangeLog');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Change Log Report </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('WS Tracking','WSTracking');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; WS Tracking </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Order Processing','OrderProcessing');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Order Processing </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Outgoing Slip','OutgoingSlipReport');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Outgoing Slip </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Invoice','Invoice');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Invoice </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Invoice','Invoice1');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Invoice 1 </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Consolidated Invoice','InvoiceNGQ');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Consolidated Invoice </a>
            </td>
        </tr>
        <tr>
            <td>
                <a href="javascript:GetReport('Local Invoice','InvoiceLocal');">
                    <img src="../Images/Site/taggleRight.gif" border="0" />
                    &nbsp; Local Invoice</a>
            </td>
            <tr>
                <td>
                    <a href="javascript:GetReport('Bonded Invoice','InvoiceBounded');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Bonded Invoice </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Commercial Invoice','InvoiceCustom');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Commercial Invoice </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Custom Invoice : Packing List','CustomInvoicePackingList');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Commercial Invoice : Packing List </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Shipments Outstanding By Warehouse','wsOutstandingByWarehouse');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Shipments Outstanding By Warehouse </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Stock Card','wsStockCard');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Stock Card </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('OutStanding Pickup Report','wsOutStandingPickup_Report');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; OutStanding Pickup Report </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('StatusCheck','wsStatusCheck');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Shipment Status Check </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('ShipmentHistory','ShipmentHistory');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Shipment History </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('ShipmentBatchNo','BatchNos');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Shipment's Inventory Batch No </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('SOPickStatus','SOPickStatus');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Outgoing Orders - Shipment Status </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Stock Release Report','StockRelease');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Stock Release Report </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Release Reserved Shipment','ReleaseReserved');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Release Reserved Shipment</a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Stock Release Report Starter Kit Language','StarterKitLanguage');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Starter Kit Language </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('India Invoice','India_Invoice');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; India Invoice</a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Pre Call Report','PreCall');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Pre Call Report </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Release Auto Email','ReleaseAutoEmail');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Release Auto Email </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Auto Email History','AutoEmailHistory');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Auto Email History </a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Shipment View','ShipmentViewNewN');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Shipment View</a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Shipment Export File','ShipmentExportFile');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Shipment Export File</a>
                </td>
            </tr>
            <tr>
                <td>
                    <a href="javascript:GetReport('Batch No Enquiry','BatchNoEnquiry');">
                        <img src="../Images/Site/taggleRight.gif" border="0" />
                        &nbsp; Batch No of Goods Issue Enquiry</a>
                </td>
            </tr>
    </table>
    </div>

    <script language="javascript" type="text/javascript">

        function GetReport(title, src) {
            window.open(src + ".aspx", src, 'height=600px,width=800px,scrollbars=yes, toolbar=no,location=no, resizable=1');
            parent.count = 0;
            //parent.GetParentModelPopup1("Report : " + title ,"<iframe src='Reports/"+ src + ".aspx' width='100%' height='500px' title='" + title + "' ></iframe>");
        }

    </script>

</asp:Content>
<asp:Content ContentPlaceHolderID="cpFooter" runat="server" ID="cntFooter">

    <script language="javascript" type="text/javascript">
        setHeight();    
    </script>

</asp:Content>
