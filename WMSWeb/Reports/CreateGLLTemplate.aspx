<%@ Page Title="" Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="CreateGLLTemplate.aspx.cs" Inherits="Reports_CreateGLLTemplate" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">

<script language="javascript" type="text/javascript">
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

    <div id="divNonprint">
    <br />
    &nbsp;&nbsp;
        BA ID
    <asp:TextBox ID="txtIRID" runat="server" CssClass="xTextBox" MaxLength="8"></asp:TextBox>
 
    &nbsp;&nbsp;&nbsp; 
    
    Order No
    <asp:TextBox ID="txtOrderNo" runat="server" CssClass="xTextBox" MaxLength="10"></asp:TextBox>
    
    &nbsp;&nbsp;&nbsp;
    
    Shipment No
    <asp:TextBox ID="txtShipNo" runat="server" CssClass="xTextBox" MaxLength="8"></asp:TextBox>
    
    &nbsp;&nbsp;&nbsp;
    <asp:Button id="btnSearch" Text="Search" CausesValidation="False" CssClass="xTextBox"
      runat="server" onclick="btnSearch_Click" 
        meta:resourcekey="btnExportResource1" />
 
      &nbsp;
    <asp:Button id="btnReset" Text="Reset" CausesValidation="False" CssClass="xTextBox"
      runat="server" onclick="btnReset_Click" 
        meta:resourcekey="btnExportResource1" />
    <br />
    <br />
         <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
           <ContentTemplate>
      <asp:RadioButtonList ID="rdbType" runat="server">
          <asp:ListItem Selected="True" Value="1">Outgoing Issuance Slip</asp:ListItem>
          <asp:ListItem Value="2">Courier Template</asp:ListItem>
      </asp:RadioButtonList>
      <br />
      <br />
 
    <asp:GridView ID="gvwGLL" runat="server" AllowPaging="True" 
        AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
        CssClass="grid-view" ondatabound="gvwGLL_DataBound" 
        onrowcommand="gvwGLL_RowCommand" 
        onrowcreated="gvwGLL_RowCreated"
        meta:resourcekey="gvwOSListResource1" 
        onpageindexchanging="gvwGLL_PageIndexChanging"
        PagerSettings-Mode="NumericFirstLast" 
            onsorting="gvwGLL_Sorting" AllowSorting="True">
        <PagerSettings Mode="NumericFirstLast" />
        <Columns>
            <asp:TemplateField>
                <HeaderTemplate>
                    <input id="chkAll" onclick="CheckAll(this);" type="checkbox" />
                </HeaderTemplate>
                <ItemStyle HorizontalAlign="Center" />
                <ItemTemplate>
                    <asp:CheckBox ID="chkCheck" runat="server" onclick="CheckChanged(this);" />
                </ItemTemplate>
             </asp:TemplateField>
             <asp:TemplateField HeaderText="No">
                 <ItemTemplate>
                     <strong><%# Container.DataItemIndex +1 %> </strong>
                 </ItemTemplate>
             </asp:TemplateField>
            <asp:TemplateField HeaderText="BA ID" 
                 meta:resourcekey="TemplateFieldResource2" SortExpression="IRID">
                <ItemTemplate>
                    <asp:Label ID="lblIRID" runat="server" Text='<%# Eval("IRID") %>' 
                        meta:resourcekey="lblIRIDResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="BA Name" 
                 meta:resourcekey="TemplateFieldResource2" SortExpression="IRName">
                <ItemTemplate>
                    <asp:Label ID="lblIRName" runat="server" Text='<%# Eval("IRName") %>' 
                        meta:resourcekey="lblIRNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="OrderNo" 
                 meta:resourcekey="TemplateFieldResource3" SortExpression="OrderNo">
                <ItemTemplate>
                    <asp:Label ID="lblOrderNo" runat="server" Text='<%# Eval("OrderNo") %>' 
                        meta:resourcekey="lblOrderNoResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="ShipNo" 
                 meta:resourcekey="TemplateFieldResource6" SortExpression="ShipNo">
                <ItemTemplate>
                    <asp:Label ID="lblShipNo" runat="server" Text='<%# Eval("ShipNo") %>' 
                        meta:resourcekey="lblShipNoResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="ComboProdCode" 
                 meta:resourcekey="TemplateFieldResource3" SortExpression="ComboProdCode">
                <ItemTemplate>
                    <asp:Label ID="lblComboProdCode" runat="server" Text='<%# Eval("ComboProdCode") %>' 
                        meta:resourcekey="lblComboProdCodeResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="ProdCode" 
                 meta:resourcekey="TemplateFieldResource3" SortExpression="ProdCode">
                <ItemTemplate>
                    <asp:Label ID="lblProdCode" runat="server" Text='<%# Eval("ProdCode") %>' 
                        meta:resourcekey="lblProdCodeResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="ProdName" 
                 meta:resourcekey="TemplateFieldResource3" SortExpression="ProdName">
                <ItemTemplate>
                    <asp:Label ID="lblProdName" runat="server" Text='<%# Eval("ProdName") %>' 
                        meta:resourcekey="lblProdNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Quantity" 
                 meta:resourcekey="TemplateFieldResource3" SortExpression="Quantity">
                <ItemTemplate>
                    <asp:Label ID="lblQuantity" runat="server" Text='<%# Eval("QTY") %>' 
                        meta:resourcekey="lblQuantityResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="CourierID" 
                 meta:resourcekey="TemplateFieldResource3" SortExpression="CourierID">
                <ItemTemplate>
                    <asp:Label ID="lblCourierID" runat="server" Text='<%# Eval("CourierID") %>' 
                        meta:resourcekey="lblCourierIDResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="CourierName" 
                 meta:resourcekey="TemplateFieldResource3" SortExpression="CourierName">
                <ItemTemplate>
                    <asp:Label ID="lblCourierName" runat="server" Text='<%# Eval("CourierName") %>' 
                        meta:resourcekey="lblCourierNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="TrackingNo" 
                 meta:resourcekey="TemplateFieldResource3" SortExpression="TrackingNo">
                <ItemTemplate>
                    <asp:Label ID="lblTrackingNo" runat="server" Text='<%# Eval("TrackingNo") %>' 
                        meta:resourcekey="lblTrackingNoResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>

         <EmptyDataTemplate>
             <strong>No result.</strong>
         </EmptyDataTemplate>
    </asp:GridView>

    <br />
      
    <asp:Button id="btnGenerate" Text="Generate" 
          CausesValidation="False" CssClass="xTextBox"
      runat="server" onclick="btnGenerate_Click" 
        meta:resourcekey="btnExportResource1" />
        
  </ContentTemplate>  
         <Triggers>
                 <asp:AsyncPostBackTrigger ControlID="btnSearch" />
        </Triggers>    
          
    </asp:UpdatePanel>
    
      &nbsp;
      
      </div>
 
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
 </asp:Content>