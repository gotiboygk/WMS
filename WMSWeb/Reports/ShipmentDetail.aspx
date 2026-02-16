<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"
    Title="Shipment Detail" CodeFile="ShipmentDetail.aspx.cs" Inherits="QI.UI.Admin.Shipments_ShipmentDetail" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Shipments Detail</div>
    <%--<asp:Panel ID="PanelRNF" runat="server" Font-Names="Verdana" Font-Size="Small" Font-Bold="True"
        Visible="False">
        <p class="style1">
            RNF WatchList Details&nbsp;&nbsp;&nbsp;&nbsp;</p>
        <p>
            <asp:GridView ID="gvRNF" runat="server" AutoGenerateColumns="False" CellPadding="2"
                Font-Names="Verdana" Font-Size="X-Small">
                <Columns>
                    <asp:BoundField DataField="CaseType" HeaderText="CaseType" ReadOnly="True" />
                    <asp:BoundField DataField="Value" HeaderText="Value" />
                    <asp:BoundField DataField="RNFMatching" HeaderText="Match WatchList ?" ReadOnly="True" />
                    <asp:BoundField DataField="HotListMatching" HeaderText="Match HotList ?" />
                    <asp:BoundField DataField="FraudLevel" HeaderText="Fraud Level" ReadOnly="True" />
                    <asp:BoundField DataField="TCO" HeaderText="TCO" ReadOnly="True" />
                    <asp:BoundField DataField="Referrer" HeaderText="Referrer" ReadOnly="True" />
                </Columns>
                <HeaderStyle HorizontalAlign="Center" Wrap="False" />
                <AlternatingRowStyle BackColor="#CCCCCC" />
            </asp:GridView>
        </p>
        <p>
            <asp:Button ID="btnApprove" Enabled="false" OnClick="btnApprove_Click" runat="server"
                Visible="False" Text="Approve"></asp:Button>&nbsp;
            <asp:Button ID="btnDisApprove" Enabled="false" OnClick="btnDisApprove_Click" runat="server"
                Visible="False" Text="Disapprove"></asp:Button>&nbsp;
            <asp:DropDownList ID="cboReason" runat="server" Visible="False">
            </asp:DropDownList>
            <asp:TextBox ID="txtReason" runat="server" Visible="False"></asp:TextBox>&nbsp;
            <asp:Label ID="lblVerificationMsg" runat="server" Visible="False" ForeColor="Blue"
                Font-Bold="True" Font-Names="Verdana" Style="font-size: small; color: #BF0000">Verification Done !</asp:Label></p>
        <p>
            <asp:Button ID="btnNextCase" OnClick="btnNextCase_Click" runat="server" Visible="False"
                Text="Next Case"></asp:Button></p>
    </asp:Panel>--%>
    <p>
        <asp:Panel ID="Panel1" runat="server" Font-Names="Verdana" Font-Size="Small" Font-Bold="True">
            <p class="style2">
                IR Shipment&nbsp;Details</p>
            <p>
                <asp:Table ID="ShipmentDetailTable" runat="server" Font-Names="Verdana" Font-Size="X-Small"
                    Width="600px" GridLines="Both">
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="IR ID :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="TCOHL"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="TCExt :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="TCExtLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="ShipNo :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="ShipNoLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="ShipType :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="ShipTypeLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Product Code :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="ProdCodeLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Order Number :" Style="height: 22px"></asp:TableCell>
                        <asp:TableCell Style="height: 22px">
                            <asp:Label runat="server" ID="OrderNoLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Receipt Number :" Style="height: 22px"></asp:TableCell>
                        <asp:TableCell Style="height: 22px">
                            <asp:Label runat="server" ID="ReceiptNoLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Item no:" Style="height: 22px"></asp:TableCell>
                        <asp:TableCell Style="height: 22px">
                            <asp:Label runat="server" ID="ItemnoLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Week :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="WeekLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Year :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="YearLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Current Status :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="StatusLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Ship Issued Date :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="IssuedDate"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Scheduled Ship Date :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="ShipDateLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Address 1 :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="Add1Label"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Address 2 :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="Addr2Label"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="City :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="CityLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Zip Code :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="ZipCodeLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="State :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="StateLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Country :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="CountryLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="AWB : (If applicable)"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="AWBLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Courier Tracking : "></asp:TableCell>
                        <asp:TableCell>
                            <asp:HyperLink runat="server" ID="TrackingHL" Target="_blank"></asp:HyperLink>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow Visible="false">
                        <asp:TableCell Width="150px" Text="" Visible="False"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="Label" Visible="false"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Home :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="HomeLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="mobile :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="mobileLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Email :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="EmailLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Recipient Name :"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="RecipientNameLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell Width="150px" Text="Payment Mode:"></asp:TableCell>
                        <asp:TableCell>
                            <asp:Label runat="server" ID="PaymentModeLabel"></asp:Label>
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </p>
        </asp:Panel>
        <p>
            &nbsp;</p>
</asp:Content>
