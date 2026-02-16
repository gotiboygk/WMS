<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true"  Async="true"
    EnableEventValidation="false" CodeFile="ShipmentAWBBatchUpload.aspx.cs" Inherits="QI.UI.Admin.ShipmentAWBBatchUpload" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        AWB Batch Upload</div>
   
    <p>
        <table id="tblUpload" cellpadding="2" cellspacing="3" border="0" width="100%">
            <tr>
                <td>Upload File</td>
                <td>
                <asp:Label ID="lblTips" runat="server" Text="&lt; Document path here &gt;" Font-Italic="true" ForeColor="DarkGray"></asp:Label>
                <br />
                <asp:FileUpload CssClass="xTextBox" ID="fuExcel" runat="server"/>
                &nbsp;
                <asp:Button ID="btnUpload" CssClass="xTextBox" Text="Upload Ship Nos" runat="server"
                         OnClick="btnUpload_Click" OnClientClick="return VSearch();"></asp:Button>&nbsp;
                 <asp:Button ID="btnDownload" CssClass="xTextBox" Text="Download Search Template"
                         runat="server" OnClick="btnDownload_Click"></asp:Button>
                </td>
             </tr>
             
             <tr>
                <td></td>
                <td>
                    <asp:UpdatePanel ID="updPanelSearchShip" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                        <table>
                            <tr>
                              <td>
                                  <asp:Label ID="lblInvalidShipNo" runat="server" ForeColor="Red"></asp:Label>
                              </td>
                            </tr>
                        </table>
                        </ContentTemplate>
                    </asp:UpdatePanel>
               </td>
            </tr>
            <tr>
            <td colspan="2">
                <hr />
            </td>
           </tr>
        </table>
      </p> 

    <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:Label ID="lblTotalShipments" runat="server" ForeColor="Black" Font-Bold="true"></asp:Label>
            <asp:GridView ID="gvwOrderHeader" runat="server" DataKeyNames="OrderHeaderID" AutoGenerateColumns="False"
                BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderHeader_RowCreated"
                OnRowCommand="gvwOrderHeader_RowCommand" OnDataBound="gvwOrderHeader_DataBound"
                OnRowDataBound="gvwOrderHeader_RowDataBound" AllowPaging="true" OnPageIndexChanging="gvwOrderHeader_PageIndexChanging">
                <Columns>
                    <asp:TemplateField>
                        <HeaderTemplate>
                            <input id="chkAll" onclick="CheckAll(this);" type="checkbox" />
                        </HeaderTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                        <ItemTemplate>
                            <asp:CheckBox onclick="CheckChanged();" ID="chkCheck" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button ID="btnView" Visible='<%# this.IsInRole(QI.Modules.Confirm_Shipment, QI.AccessLevel.ReadAccess) %>'
                                ToolTip="View The Order Status" Text="View" CssClass="xTextBox" runat="server"
                                OnClientClick='<%# ViewShip(Eval("OrderHeaderID").ToString()) %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status" SortExpression="Status">
                        <ItemTemplate>
                            <%# Eval("Status")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Order No" SortExpression="OrderNo">
                        <ItemTemplate>
                            <%# Eval("OrderNo") %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Ship No" SortExpression="ShipNo">
                        <ItemTemplate>
                            <a class="PopInventory" onclick="javascript:GetReport('./Reports/ShipmentDetail.aspx','ShipmentDetail', '<%# Eval("ShipNo").ToString() %>');">
                                <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("ShipNo").ToString() %>'></asp:Label>                           
                            </a>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="IRID">
                        <ItemTemplate>
                            <%# Eval("IRID")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="IRName" SortExpression="IRName">
                        <ItemTemplate>
                            <%#Eval("IRName")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="POD Remarks">
                        <ItemTemplate>
                            <asp:TextBox MaxLength="500" ID="txtPODRemark" Text='<%#Eval("Remark")%>' CssClass="xTextBox" Width="200" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Outgoing Type" SortExpression="OutgoingType">
                        <ItemTemplate>
                            <%#Eval("ShipType")%>
                        </ItemTemplate>
                    </asp:TemplateField>
                     <asp:TemplateField HeaderText="AWB No" SortExpression="AWBNo">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:Label ID="lblAWBNo" runat="server" Text='<%#Eval("AWBNo")%>'></asp:Label>                            
                        </ItemTemplate>
                    </asp:TemplateField>              
                    <asp:TemplateField HeaderText="AWB Date" SortExpression="AWBDate">
                        <ItemTemplate>
                             <asp:Label ID="lblAWBDate" runat="server" Text='<%# Eval("AWBDate", "{0:d}") %>'></asp:Label>                             
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Dispatched Through" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="100px">
                        <ItemStyle HorizontalAlign="Left" />
                        <ItemTemplate>
                            <asp:Label ID="lblCourier" runat="server" Text='<%# Eval("Courier")%>'></asp:Label>                             
                        </ItemTemplate>
                    </asp:TemplateField>                
                </Columns>
                <RowStyle HorizontalAlign="Center" />
                <EmptyDataTemplate>
                    <strong>No Shipments to show.</strong>
                </EmptyDataTemplate>
            </asp:GridView>
            <br />
            <asp:Panel runat="server" ID="panelButton">
                <asp:Button ID="btnUploadConfirm" ToolTip="Confirm Upload" Text="Confirm Upload" CssClass="xTextBox" runat="server" OnClick="btnUploadConfirm_Click" />
            </asp:Panel>      
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnUploadConfirm" />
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
    &nbsp;  

    <script language="javascript" type="text/javascript">
        function ViewShip(src) {
            parent.GetParentModelPopup1("SO View", "<iframe src='Outgoing/SOPackingView.aspx?vikatakavi=" + src + "' width='100%' height='500px' title='Sales Order' ></iframe>");
            return false;
        }
        
        function VSearch() {
            var validated = Page_ClientValidate("VSearch");
            return validated;
        }
        
        function CheckAll(checkAllBox) {
            //var frm = document.forms['aspnetForm'];         
            var ChkState = checkAllBox.checked;

            for (i = 0; i < theForm.length; i++) {
                e = theForm.elements[i];
                if (e.type == 'checkbox' && e.name.indexOf('chkCheck') != -1)
                    e.checked = ChkState;
            }
        }

        function CheckChanged() {
            // var frm = document.forms['aspnetForm'];                             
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
