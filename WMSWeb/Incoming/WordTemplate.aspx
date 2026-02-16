<%@ Page Language="C#" AutoEventWireup="true" CodeFile="WordTemplate.aspx.cs" Inherits="Incoming_WordTemplate" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">   
</head>
<body style="font-size: 8pt; font-family: Verdana, Arial">
    <form id="form1" runat="server">
      <div id="divWord" runat="server">
        <table border="0" cellpadding="0" cellspacing="0" class="MsoNormalTable" style="border-right: medium none;
            border-top: medium none; margin: auto auto auto 0in; border-left: medium none;
            border-bottom: medium none; border-collapse: collapse; mso-table-layout-alt: fixed;
            mso-border-alt: solid windowtext .5pt; mso-yfti-tbllook: 480; mso-padding-alt: 0in 5.4pt 0in 5.4pt;
            mso-border-insideh: .5pt solid windowtext; mso-border-insidev: .5pt solid windowtext"
            width="624">
            <tr style="height: 21.9pt; mso-yfti-irow: 0; mso-yfti-firstrow: yes">
                <td colspan="10" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: windowtext 1.5pt solid;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: windowtext 1.5pt solid;
                    width: 4in; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 21.9pt;
                    background-color: transparent" width="384">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt; tab-stops: 289.4pt">
                        <span style="font-size: 18pt; font-family: Times New Roman">QC INCOMING INSPECTION</span><?xml
                            namespace="" ns="urn:schemas-microsoft-com:office:office" prefix="o" ?><o:p></o:p></p>
                </td>
                <td colspan="6" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: windowtext 1.5pt solid; padding-left: 5.4pt; padding-bottom: 0in;
                    border-left: #d4d0c8; width: 2.5in; padding-top: 0in; border-bottom: windowtext 1.5pt solid;
                    font-family: Times New Roman; height: 21.9pt; background-color: transparent"
                    width="240">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt; tab-stops: 289.4pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 12pt">Date<span style="mso-spacerun: yes">
                            &nbsp; &nbsp; </span>: 
                            <asp:Label ID="lbldate" runat="server"></asp:Label><o:p></o:p></span></b></p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt; tab-stops: 289.4pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 12pt">Ref. No:
                            <asp:Label ID="lblTransID" runat="server"></asp:Label>
                            <o:p></o:p>
                        </span></b>
                    </p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 2.5pt; mso-yfti-irow: 1">
                <td colspan="10" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 4in; padding-top: 0in;
                    border-bottom: windowtext 1.5pt solid; height: 2.5pt; background-color: transparent;
                    mso-border-top-alt: solid windowtext 1.5pt" width="384">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt; tab-stops: 289.4pt">
                        <span style="font-size: 5pt">
                            <o:p>&nbsp;</o:p>
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                        </span>
                    </p>
                </td>
                <td colspan="6" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 2.5in;
                    padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 2.5pt; background-color: transparent;
                    mso-border-top-alt: solid windowtext 1.5pt" width="240">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt; tab-stops: 289.4pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 5pt">
                            <o:p>&nbsp;</o:p>
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                        </span></b>
                    </p>
                </td>
            </tr>
            <tr style="font-family: Times New Roman; height: 21.9pt; mso-yfti-irow: 2">
                <td colspan="5" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: windowtext 1.5pt solid;
                    width: 130.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 21.9pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt" width="174">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 12pt">Supplier Name<o:p></o:p></span></b></p>
                </td>
                <td colspan="11" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; font-size: 12pt; padding-bottom: 0in;
                    border-left: #d4d0c8; width: 337.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid;
                    height: 21.9pt; background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt;
                    mso-border-left-alt: solid windowtext 1.5pt" width="450">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt; tab-stops: 289.4pt">
                        <b style="mso-bidi-font-weight: normal">
                            <asp:Label ID="lblSupplier" runat="server"></asp:Label><o:p></o:p></b></p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 23.25pt; mso-yfti-irow: 3">
                <td colspan="2" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: windowtext 1.5pt solid;
                    width: 63pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 23.25pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt" width="84">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11.5pt">Item Code<o:p></o:p></span></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; font-size: 12pt; padding-bottom: 0in;
                    border-left: #d4d0c8; width: 67.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid;
                    height: 23.25pt; background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt;
                    mso-border-left-alt: solid windowtext 1.5pt" width="90">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt; tab-stops: 289.4pt">
                        <b style="mso-bidi-font-weight: normal">
                            <asp:Label ID="lblCode" runat="server"></asp:Label><o:p></o:p></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; font-size: 12pt; padding-bottom: 0in;
                    border-left: #d4d0c8; width: 1.5in; padding-top: 0in; border-bottom: windowtext 1.5pt solid;
                    height: 23.25pt; background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt;
                    mso-border-left-alt: solid windowtext 1.5pt" width="144">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt; tab-stops: 289.4pt">
                        <b style="mso-bidi-font-weight: normal">Item Description<o:p></o:p></b></p>
                </td>
                <td colspan="8" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; font-size: 12pt; padding-bottom: 0in;
                    border-left: #d4d0c8; width: 229.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid;
                    height: 23.25pt; background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt;
                    mso-border-left-alt: solid windowtext 1.5pt" width="306">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt; tab-stops: 289.4pt">
                        <b style="mso-bidi-font-weight: normal">
                            <asp:Label ID="lblName" runat="server"></asp:Label></b>&nbsp;</p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 25.5pt; mso-yfti-irow: 4">
                <td colspan="2" rowspan="2" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: windowtext 1.5pt solid;
                    width: 63pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 25.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt" width="84">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Purchase Order<o:p></o:p></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 67.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 25.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="90">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Number<o:p></o:p></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 1.5in; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 25.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="144">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt; tab-stops: 289.4pt">
                        <b style="mso-bidi-font-weight: normal">
                            <asp:Label ID="lblPONo" runat="server"></asp:Label></b>&nbsp;</p>
                </td>
                <td colspan="3" rowspan="2" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 58.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 25.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="78">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center;
                        tab-stops: 289.4pt">
                        <b style="mso-bidi-font-weight: normal">Delivery Order<o:p></o:p></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 1in; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 25.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="96">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center;
                        tab-stops: 289.4pt">
                        <b style="mso-bidi-font-weight: normal">Number<o:p></o:p></b></p>
                </td>
                <td colspan="2" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 119pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 25.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt; tab-stops: 289.4pt">
                        <b style="mso-bidi-font-weight: normal">
                            <o:p>&nbsp;</o:p>
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                        </b>
                    </p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 25.5pt; mso-yfti-irow: 5">
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 67.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 25.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="90">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Quantity<o:p></o:p></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 1.5in; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 25.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="144">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt; tab-stops: 289.4pt">
                        <b style="mso-bidi-font-weight: normal">
                            <asp:Label ID="lblPOQty" runat="server"></asp:Label></b>&nbsp;</p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 1in; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 25.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="96">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center;
                        tab-stops: 289.4pt">
                        <b style="mso-bidi-font-weight: normal">Quantity<o:p></o:p></b></p>
                </td>
                <td colspan="2" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 119pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 25.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt; tab-stops: 289.4pt">
                        <b style="mso-bidi-font-weight: normal">
                            <o:p>&nbsp;</o:p>
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                        </b>
                    </p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 23.25pt; mso-yfti-irow: 6">
                <td colspan="2" rowspan="2" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: windowtext 1.5pt solid;
                    width: 63pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 23.25pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt" width="84">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Date<o:p></o:p></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 67.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 23.25pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="90">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Received<o:p></o:p></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 1.5in; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 23.25pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="144">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal">
                            <asp:Label ID="lblPOdate" runat="server"></asp:Label><o:p></o:p></b></p>
                </td>
                <td colspan="3" rowspan="2" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 58.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 23.25pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="78">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Qty<o:p></o:p></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 1in; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 23.25pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="96">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Received<o:p></o:p></b></p>
                </td>
                <td colspan="2" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 119pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 23.25pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal">
                            <asp:Label ID="lblReceivedQty" runat="server"></asp:Label></b>&nbsp;</p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 25.5pt; mso-yfti-irow: 7">
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 67.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 25.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="90">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Inspection<o:p></o:p></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 1.5in; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 25.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="144">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal">
                            <asp:Label ID="lblInspectiondate" runat="server"></asp:Label><o:p></o:p></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 1in; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 25.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="96">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Inspection<o:p></o:p></b></p>
                </td>
                <td colspan="2" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 119pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 25.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal">
                            <asp:Label ID="lblInspection" runat="server"></asp:Label>&nbsp;&nbsp;
                        </b>
                    </p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 7.5pt; mso-yfti-irow: 8">
                <td colspan="16" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 6.5in;
                    padding-top: 0in; border-bottom: #d4d0c8; height: 7.5pt; background-color: transparent;
                    mso-border-top-alt: solid windowtext 1.5pt" valign="top" width="624">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 8pt">
                            <o:p>&nbsp;</o:p>
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                        </span></b>
                    </p>
                </td>
            </tr>
            <tr style="font-family: Times New Roman; height: 17.1pt; mso-yfti-irow: 9">
                <td colspan="16" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 6.5in;
                    padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 17.1pt; background-color: transparent"
                    valign="top" width="624">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><u><span style="font-size: 12pt">DEFECTS:<o:p></o:p></span></u></b></p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 0.3in; mso-yfti-irow: 10">
                <td colspan="2" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: windowtext 1.5pt solid;
                    width: 63pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 0.3in;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt" width="84">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Defect<o:p></o:p></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt double; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 67.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 0.3in;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="90">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Quantity<o:p></o:p></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 1.5in; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 0.3in;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: double windowtext 1.5pt"
                    width="144">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Defect<o:p></o:p></b></p>
                </td>
                <td colspan="4" style="border-right: windowtext 1.5pt double; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 63pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 0.3in;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    width="84">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Quantity<o:p></o:p></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 103.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 0.3in;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: double windowtext 1.5pt"
                    width="138">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Defect<o:p></o:p></b></p>
                </td>
                <td style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 152pt;
                    padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 0.3in; background-color: transparent;
                    mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal">Quantity<o:p></o:p></b></p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 26.9pt; mso-yfti-irow: 11">
                <td colspan="2" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: windowtext 1.5pt solid;
                    width: 63pt; padding-top: 0in; border-bottom: #d4d0c8; height: 26.9pt; background-color: transparent;
                    mso-border-top-alt: solid windowtext 1.5pt" width="84">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">1. Bubble<o:p></o:p></span></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt double; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 67.5pt; padding-top: 0in; border-bottom: #d4d0c8; height: 26.9pt; background-color: transparent;
                    mso-border-top-alt: solid windowtext 1.5pt" valign="top" width="90">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <?xml namespace="" ns="urn:schemas-microsoft-com:vml" prefix="v" ?>
                        <v:line id="_x0000_s1026" from="-5.4pt,18.05pt" style="z-index: 251645952; left: 0px;
                            position: absolute; text-align: left; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text" to="48.6pt,18.05pt"></v:line>
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">
                            <o:p></o:p>
                        </span></b>
                    </p>
                </td>
                <td colspan="3" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 1.5in;
                    padding-top: 0in; border-bottom: #d4d0c8; height: 26.9pt; background-color: transparent;
                    mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: double windowtext 1.5pt"
                    width="144">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">5. Chip<o:p></o:p></span></b></p>
                </td>
                <td colspan="4" style="border-right: windowtext 1.5pt double; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 63pt; padding-top: 0in; border-bottom: #d4d0c8; height: 26.9pt; background-color: transparent;
                    mso-border-top-alt: solid windowtext 1.5pt" valign="top" width="84">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <v:line id="_x0000_s1030" from="-5.4pt,17.65pt" style="z-index: 251650048; left: 0px;
                            position: absolute; text-align: left; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text" to="48.6pt,17.65pt"></v:line>
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">
                            <o:p></o:p>
                        </span></b>
                    </p>
                </td>
                <td colspan="3" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 103.5pt;
                    padding-top: 0in; border-bottom: #d4d0c8; height: 26.9pt; background-color: transparent;
                    mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: double windowtext 1.5pt"
                    width="138">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">9. Loose Cover<o:p></o:p></span></b></p>
                </td>
                <td style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 152pt;
                    padding-top: 0in; border-bottom: #d4d0c8; height: 26.9pt; background-color: transparent;
                    mso-border-top-alt: solid windowtext 1.5pt" valign="top">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <v:line id="_x0000_s1034" from="-5.4pt,17.65pt" style="z-index: 251654144; left: 0px;
                            position: absolute; text-align: left; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text" to="48.6pt,17.65pt"></v:line>
                        <b style="mso-bidi-font-weight: normal">
                            <o:p></o:p>
                        </b>
                    </p>
                </td>
            </tr>
            <tr style="font-family: Times New Roman; height: 26pt; mso-yfti-irow: 12">
                <td colspan="2" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: windowtext 1.5pt solid;
                    width: 63pt; padding-top: 0in; border-bottom: #d4d0c8; height: 26pt; background-color: transparent"
                    width="84">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">2. Brown<o:p></o:p></span></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt double; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 67.5pt; padding-top: 0in; border-bottom: #d4d0c8; height: 26pt; background-color: transparent"
                    valign="top" width="90">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <v:line id="_x0000_s1027" from="-5.4pt,18.15pt" style="z-index: 251646976; left: 0px;
                            position: absolute; text-align: left; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text" to="48.6pt,18.15pt"></v:line>
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">
                            <o:p></o:p>
                        </span></b>
                    </p>
                </td>
                <td colspan="3" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 1.5in;
                    padding-top: 0in; border-bottom: #d4d0c8; height: 26pt; background-color: transparent;
                    mso-border-left-alt: double windowtext 1.5pt" width="144">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">6. Uneven Colour<o:p></o:p></span></b></p>
                </td>
                <td colspan="4" style="border-right: windowtext 1.5pt double; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 63pt; padding-top: 0in; border-bottom: #d4d0c8; height: 26pt; background-color: transparent"
                    valign="top" width="84">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <v:line id="_x0000_s1031" from="-5.4pt,17.65pt" style="z-index: 251651072; left: 0px;
                            position: absolute; text-align: left; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text" to="48.6pt,17.65pt"></v:line>
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">
                            <o:p></o:p>
                        </span></b>
                    </p>
                </td>
                <td colspan="3" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 103.5pt;
                    padding-top: 0in; border-bottom: #d4d0c8; height: 26pt; background-color: transparent;
                    mso-border-left-alt: double windowtext 1.5pt" width="138">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">10. Capsule broken<o:p></o:p></span></b></p>
                </td>
                <td style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 152pt;
                    padding-top: 0in; border-bottom: #d4d0c8; height: 26pt; background-color: transparent"
                    valign="top">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <v:line id="_x0000_s1035" from="-5.4pt,17.65pt" style="z-index: 251655168; left: 0px;
                            position: absolute; text-align: left; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text" to="48.6pt,17.65pt"></v:line>
                        <b style="mso-bidi-font-weight: normal">
                            <o:p></o:p>
                        </b>
                    </p>
                </td>
            </tr>
            <tr style="font-family: Times New Roman; height: 26pt; mso-yfti-irow: 13">
                <td colspan="2" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: windowtext 1.5pt solid;
                    width: 63pt; padding-top: 0in; border-bottom: #d4d0c8; height: 26pt; background-color: transparent"
                    width="84">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">3. Sharp<o:p></o:p></span></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt double; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 67.5pt; padding-top: 0in; border-bottom: #d4d0c8; height: 26pt; background-color: transparent"
                    valign="top" width="90">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <v:line id="_x0000_s1028" from="-5.4pt,19.15pt" style="z-index: 251648000; left: 0px;
                            position: absolute; text-align: left; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text" to="48.6pt,19.15pt"></v:line>
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">
                            <o:p></o:p>
                        </span></b>
                    </p>
                </td>
                <td colspan="3" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 1.5in;
                    padding-top: 0in; border-bottom: #d4d0c8; height: 26pt; background-color: transparent;
                    mso-border-left-alt: double windowtext 1.5pt" width="144">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">7. Dial problem<o:p></o:p></span></b></p>
                </td>
                <td colspan="4" style="border-right: windowtext 1.5pt double; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 63pt; padding-top: 0in; border-bottom: #d4d0c8; height: 26pt; background-color: transparent"
                    valign="top" width="84">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <v:line id="_x0000_s1032" from="-5.4pt,19.15pt" style="z-index: 251652096; left: 0px;
                            position: absolute; text-align: left; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text" to="48.6pt,19.15pt"></v:line>
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">
                            <o:p></o:p>
                        </span></b>
                    </p>
                </td>
                <td colspan="3" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 103.5pt;
                    padding-top: 0in; border-bottom: #d4d0c8; height: 26pt; background-color: transparent;
                    mso-border-left-alt: double windowtext 1.5pt" width="138">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">11. Incomplete
                            sets<o:p></o:p></span></b></p>
                </td>
                <td style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 152pt;
                    padding-top: 0in; border-bottom: #d4d0c8; height: 26pt; background-color: transparent"
                    valign="top">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <v:line id="_x0000_s1036" from="-5.4pt,19.15pt" style="z-index: 251656192; left: 0px;
                            position: absolute; text-align: left; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text" to="48.6pt,19.15pt"></v:line>
                        <b style="mso-bidi-font-weight: normal">
                            <o:p></o:p>
                        </b>
                    </p>
                </td>
            </tr>
            <tr style="font-family: Times New Roman; height: 0.25in; mso-yfti-irow: 14">
                <td colspan="2" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: windowtext 1.5pt solid;
                    width: 63pt; padding-top: 0in; border-bottom: windowtext 1.5pt double; height: 0.25in;
                    background-color: transparent" width="84">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">4. Scratch<o:p></o:p></span></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt double; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 67.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt double; height: 0.25in;
                    background-color: transparent" valign="top" width="90">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <v:line id="_x0000_s1029" from="-5.4pt,20.15pt" style="z-index: 251649024; left: 0px;
                            position: absolute; text-align: left; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text" to="48.6pt,20.15pt"></v:line>
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">
                            <o:p></o:p>
                        </span></b>
                    </p>
                </td>
                <td colspan="3" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 1.5in;
                    padding-top: 0in; border-bottom: windowtext 1.5pt double; height: 0.25in; background-color: transparent;
                    mso-border-left-alt: double windowtext 1.5pt" width="144">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">8. Packing Material
                            <o:p></o:p>
                        </span></b>
                    </p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt"><span style="mso-spacerun: yes">
                            &nbsp; &nbsp; </span>broken<o:p></o:p></span></b></p>
                </td>
                <td colspan="4" style="border-right: windowtext 1.5pt double; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 63pt; padding-top: 0in; border-bottom: windowtext 1.5pt double; height: 0.25in;
                    background-color: transparent" valign="top" width="84">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <v:line id="_x0000_s1033" from="-5.4pt,19.9pt" style="z-index: 251653120; left: 0px;
                            position: absolute; text-align: left; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text" to="48.6pt,19.9pt"></v:line>
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">
                            <o:p></o:p>
                        </span></b>
                    </p>
                </td>
                <td colspan="3" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 103.5pt;
                    padding-top: 0in; border-bottom: windowtext 1.5pt double; height: 0.25in; background-color: transparent;
                    mso-border-left-alt: double windowtext 1.5pt" width="138">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">12.
                            <?xml namespace="" prefix="O" ?><o:p></o:p><b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">problems </span>
                            </b>
                        </span></b><b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">
                                &nbsp; &nbsp; </span></b>
                    </p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 11pt">&nbsp; &nbsp;
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;
                            <o:p></o:p>
                        </span></b>
                    </p>
                </td>
                <td style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 152pt;
                    padding-top: 0in; border-bottom: windowtext 1.5pt double; height: 0.25in; background-color: transparent"
                    valign="top">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <v:line id="_x0000_s1037" from="-5.4pt,19.9pt" style="z-index: 251657216; left: 0px;
                            position: absolute; text-align: left; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text" to="48.6pt,19.9pt"></v:line>
                        <b style="mso-bidi-font-weight: normal">
                            <o:p></o:p>
                        </b>
                    </p>
                </td>
            </tr>
            <tr style="font-family: Times New Roman; height: 30.6pt; mso-yfti-irow: 15">
                <td colspan="2" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: windowtext 1.5pt solid;
                    width: 63pt; padding-top: 0in; border-bottom: windowtext 1.5pt double; height: 30.6pt;
                    background-color: transparent; mso-border-top-alt: double windowtext 1.5pt" width="84">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 12pt">Others :<o:p></o:p></span></b></p>
                </td>
                <td colspan="3" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; font-size: 12pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 67.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt double; height: 30.6pt;
                    background-color: transparent; mso-border-top-alt: double windowtext 1.5pt" valign="top"
                    width="90">
                    <p align="center" class="MsoNormal" style="margin: 0in -5.4pt 0pt 0in; text-align: center">
                        <v:line id="_x0000_s1038" from="-5.4pt,26.05pt" style="z-index: 251658240; left: 0px;
                            position: absolute; text-align: left; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text" to="48.6pt,26.05pt"></v:line>
                        <b style="mso-bidi-font-weight: normal">
                            <o:p></o:p>
                        </b>
                    </p>
                </td>
                <td colspan="2" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; font-size: 12pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 1.25in; padding-top: 0in; border-bottom: windowtext 1.5pt double; height: 30.6pt;
                    background-color: transparent; mso-border-top-alt: double windowtext 1.5pt" width="120">
                    <p class="MsoNormal" style="margin: 0in -5.4pt 0pt 0in">
                        <b style="mso-bidi-font-weight: normal">Please specify :
                            <o:p></o:p>
                        </b>
                    </p>
                </td>
                <td colspan="9" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; font-size: 12pt; padding-bottom: 0in;
                    border-left: #d4d0c8; width: 247.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt double;
                    height: 30.6pt; background-color: transparent; mso-border-top-alt: double windowtext 1.5pt"
                    valign="top" width="330">
                    <p class="MsoNormal" style="margin: 0in -5.4pt 0pt 0in">
                        <v:polyline id="_x0000_s1039" coordsize="4845,10" filled="f" points="-5.4pt,26.05pt,236.85pt,26.55pt"
                            style="z-index: 251659264; position: absolute; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text; mso-position-horizontal: absolute; mso-position-vertical: absolute"><v:path 
      arrowok="t"></v:path></v:polyline>
                        <b style="mso-bidi-font-weight: normal">
                            <o:p></o:p>
                        </b>
                    </p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 18.75pt; mso-yfti-irow: 16">
                <td colspan="4" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: windowtext 1.5pt solid;
                    width: 112.5pt; padding-top: 0in; border-bottom: #d4d0c8; height: 18.75pt; background-color: transparent;
                    mso-border-top-alt: double windowtext 1.5pt" valign="bottom" width="150">
                    <p class="MsoNormal" style="margin: 0in -5.4pt 0pt 0in">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 13pt">Total Qty Defect
                            :</span><o:p></o:p></b></p>
                </td>
                <td colspan="5" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; font-size: 12pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 153pt; padding-top: 0in; border-bottom: #d4d0c8; height: 18.75pt; background-color: transparent;
                    mso-border-top-alt: double windowtext 1.5pt" valign="bottom" width="204">
                    <p class="MsoNormal" style="margin: 0in -5.4pt 0pt 0in">
                        <b style="mso-bidi-font-weight: normal">
                            <o:p>&nbsp;</o:p>
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                        </b>
                    </p>
                </td>
                <td colspan="4" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; font-size: 12pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 81pt; padding-top: 0in; border-bottom: #d4d0c8; height: 18.75pt; background-color: transparent;
                    mso-border-top-alt: double windowtext 1.5pt" valign="bottom" width="108">
                    <p class="MsoNormal" style="margin: 0in -5.4pt 0pt 0in">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 13pt">Defect % :<o:p></o:p></span></b></p>
                </td>
                <td colspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; font-size: 12pt; padding-bottom: 0in;
                    border-left: #d4d0c8; width: 121.5pt; padding-top: 0in; border-bottom: #d4d0c8;
                    height: 18.75pt; background-color: transparent; mso-border-top-alt: double windowtext 1.5pt"
                    valign="bottom" width="162">
                    <p class="MsoNormal" style="margin: 0in -5.4pt 0pt 0in">
                        <b style="mso-bidi-font-weight: normal">
                            <o:p>&nbsp;</o:p>
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                        </b>
                    </p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 44.1pt; mso-yfti-irow: 17">
                <td colspan="3" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: windowtext 1.5pt solid;
                    width: 88.3pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 44.1pt;
                    background-color: transparent" valign="top" width="118">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <v:line id="_x0000_s1043" from="66.6pt,35.65pt" style="z-index: 251663360; position: absolute;
                            mso-position-horizontal-relative: text; mso-position-vertical-relative: text"
                            to="453.6pt,35.65pt"></v:line>
                        <v:line id="_x0000_s1042" from="66.6pt,17.65pt" style="z-index: 251662336; position: absolute;
                            mso-position-horizontal-relative: text; mso-position-vertical-relative: text"
                            to="453.6pt,17.65pt"></v:line>
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 13pt">Remarks :<o:p></o:p></span></b></p>
                </td>
                <td colspan="13" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 379.7pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 44.1pt;
                    background-color: transparent" valign="bottom" width="506">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <v:polyline id="_x0000_s1041" coordsize="2359,1" filled="f" points="234.6pt,-.35pt,352.55pt,-.3pt"
                            style="z-index: 251661312; position: absolute; mso-position-horizontal-relative: text;
                            mso-position-vertical-relative: text"><v:path 
      arrowok="t"></v:path></v:polyline>
                        <v:line id="_x0000_s1040" from="9.8pt,.55pt" style="z-index: 251660288; position: absolute;
                            mso-position-horizontal-relative: text; mso-position-vertical-relative: text"
                            to="135.8pt,.55pt"></v:line>
                        <b style="mso-bidi-font-weight: normal">
                            <o:p></o:p>
                        </b>
                    </p>
                </td>
            </tr>
            <tr style="font-family: Times New Roman; height: 2.5pt; mso-yfti-irow: 18">
                <td colspan="16" style="border-right: #d4d0c8; padding-right: 5.4pt; border-top: #d4d0c8;
                    padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8; width: 6.5in;
                    padding-top: 0in; border-bottom: #d4d0c8; height: 2.5pt; background-color: transparent;
                    mso-border-top-alt: solid windowtext 1.5pt" valign="top" width="624">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 5pt">
                            <o:p>&nbsp;</o:p>
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                        </span></b>
                    </p>
                </td>
            </tr>
            <tr style="font-family: Times New Roman; height: 28.25pt; mso-yfti-irow: 19; page-break-inside: avoid">
                <td rowspan="3" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: windowtext 1.5pt solid; padding-left: 5.4pt; padding-bottom: 0in;
                    border-left: windowtext 1.5pt solid; width: 0.5in; padding-top: 0in; border-bottom: windowtext 1.5pt solid;
                    height: 28.25pt; background-color: transparent; mso-rotate: 90" width="48">
                    <p align="center" class="MsoNormal" style="margin: 0in 5.65pt 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 14pt; mso-no-proof: yes">
                            Warehouse<o:p></o:p></span></b></p>
                </td>
                <td colspan="7" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: windowtext 1.5pt solid; padding-left: 5.4pt; padding-bottom: 0in;
                    border-left: #d4d0c8; width: 202.5pt; padding-top: 0in; border-bottom: #d4d0c8; background-color: transparent; mso-border-left-alt: solid windowtext 1.5pt"
                    valign="top" width="270" rowspan="2">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes"><span style="font-size: 12pt">
                            Inspected by:<?xml namespace="" prefix="O" ?><o:p></o:p></span></span></b></p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes">
                        </span></b>&nbsp;</p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes"></span></b>
                        &nbsp;</p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes"></span></b>
                        &nbsp;</p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes"></span></b>
                    </p>
                </td>
                <td colspan="8" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: windowtext 1.5pt solid; padding-left: 5.4pt; font-size: 12pt; padding-bottom: 0in;
                    border-left: #d4d0c8; width: 229.5pt; padding-top: 0in; border-bottom: #d4d0c8; background-color: transparent; mso-border-left-alt: solid windowtext 1.5pt"
                    valign="top" width="306" rowspan="2">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes">Verified by:<o:p></o:p></span></b></p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes">
                            <o:p>______________________________</o:p>
                        </span></b>&nbsp;</p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes"></span></b>
                        &nbsp;</p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes"></span></b>
                    </p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 15.6pt; mso-yfti-irow: 20;
                page-break-inside: avoid">
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 34.5pt; mso-yfti-irow: 21;
                page-break-inside: avoid">
                <td colspan="7" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 202.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 34.5pt;
                    background-color: transparent; mso-border-left-alt: solid windowtext 1.5pt" width="270">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes">Name :<o:p></o:p></span></b></p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes">Date<span
                            style="mso-spacerun: yes"> &nbsp; </span>:<o:p></o:p></span></b></p>
                </td>
                <td colspan="8" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 229.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 34.5pt;
                    background-color: transparent; mso-border-left-alt: solid windowtext 1.5pt" valign="top"
                    width="306">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes">Name :<o:p></o:p></span></b></p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes">Date<span
                            style="mso-spacerun: yes"> &nbsp; </span>:<o:p></o:p></span></b></p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 41.25pt; mso-yfti-irow: 22">
                <td rowspan="4" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: windowtext 1.5pt solid;
                    width: 0.5in; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 41.25pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-rotate: 90"
                    width="48">
                    <p align="center" class="MsoNormal" style="margin: 0in 0in 0pt; text-align: center">
                        <b style="mso-bidi-font-weight: normal"><span style="font-size: 14pt; mso-no-proof: yes;">
                            Procurement<o:p></o:p></span></b></p>
                </td>
                <td colspan="15" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; font-size: 12pt; padding-bottom: 0in;
                    border-left: #d4d0c8; width: 6in; padding-top: 0in; border-bottom: windowtext 1.5pt solid;
                    height: 41.25pt; background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt;
                    mso-border-left-alt: solid windowtext 1.5pt" valign="top" width="576">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes">Acknowledge
                            by:<span style="mso-spacerun: yes"> &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                                &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                                &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; </span>
                            <o:p></o:p>
                        </span></b>
                    </p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes"><span style="mso-spacerun: yes">
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                            &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; </span>Name :<o:p></o:p></span></b></p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        ---------------------------------<b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes"><span
                            style="mso-spacerun: yes"> &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; </span>Date<span style="mso-spacerun: yes">
                                &nbsp; </span>:<o:p></o:p></span></b></p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 24.25pt; mso-yfti-irow: 23">
                <td colspan="15" rowspan="2" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    padding-top: 0in; border-bottom: #d4d0c8; background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; height: 24pt;"
                    valign="top">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes">Disposition:
                            <o:p></o:p>
                        </span></b>
                    </p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes">
                            <o:p>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;______________________________________________________</o:p>
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp;
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp;
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp;
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp;
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp;
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp;</span></b>
                    </p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; ______________________________________________________</p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; ______________________________________________________</p>
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes">
                            <o:p>&nbsp;</o:p>
                            &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                        </span></b>
                    </p>
                </td>
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 25.5pt; mso-yfti-irow: 24">
            </tr>
            <tr style="font-size: 12pt; font-family: Times New Roman; height: 43.5pt; mso-yfti-irow: 25;
                mso-yfti-lastrow: yes">
                <td colspan="5" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 166.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 43.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    valign="top" width="222">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes">Advised by:<o:p></o:p></span></b></p>
                </td>
                <td colspan="10" style="border-right: windowtext 1.5pt solid; padding-right: 5.4pt;
                    border-top: #d4d0c8; padding-left: 5.4pt; padding-bottom: 0in; border-left: #d4d0c8;
                    width: 265.5pt; padding-top: 0in; border-bottom: windowtext 1.5pt solid; height: 43.5pt;
                    background-color: transparent; mso-border-top-alt: solid windowtext 1.5pt; mso-border-left-alt: solid windowtext 1.5pt"
                    valign="top" width="354">
                    <p class="MsoNormal" style="margin: 0in 0in 0pt">
                        <b style="mso-bidi-font-weight: normal"><span style="mso-no-proof: yes">CPO Approval:<o:p></o:p></span></b></p>
                </td>
            </tr>
        </table>
  </div>
    </form>
</body>
</html>
