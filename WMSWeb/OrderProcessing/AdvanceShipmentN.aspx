<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="AdvanceShipmentN.aspx.cs" Inherits="QI.UI.Admin.OrderProcessing_AdvanceShipment" Title="" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Advance Shipment</div>
<p></p>
 <script language="javascript" type="text/javascript">
 function flipflop(src)
 {
    document.getElementById("ctl00_MainContent_ddlProductCode").value= src;
    document.getElementById("ctl00_MainContent_ddlProductSupplimentProductSupplimentIDList").value= src;
 }
</script>

<table cellpadding="3"  cellspacing="3" border="0" width="100%">
  <tr>
     <td style="width:8%">
       Prodcuct
      </td>
    <td>

        <asp:TextBox ID="txtProduct" runat="server" CssClass="xTextBox" Width="530px" 
            Height="16px"></asp:TextBox>
        <asp:RequiredFieldValidator  ID="rfvProduct" EnableClientScript="true" SetFocusOnError="true" 
            ControlToValidate="txtProduct" Display="None"
             ErrorMessage=" Please enter Product Name or Product Code" runat="server" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProduct" 
            TargetControlID="rfvProduct" HighlightCssClass="xError" /> 
        <ajaxToolkit:AutoCompleteExtender ID="aceProduct" runat="server" TargetControlID="txtProduct"
            MinimumPrefixLength="1" EnableCaching="true" CompletionSetCount="20" CompletionListItemCssClass="autocomplete_listItem"
            CompletionListHighlightedItemCssClass="autocomplete_highlightedListItem" DelimiterCharacters=";,:">
        </ajaxToolkit:AutoCompleteExtender>
        <ajaxToolkit:TextBoxWatermarkExtender ID="TBWE" runat="server" TargetControlID="txtProduct" WatermarkText="Enter Product name here" WatermarkCssClass="xTextBox"/>
                        
    </td>
  </tr>
  <tr>
      <td>
        Shipment Type 
      </td>
    <td>
    
    <%-- ShipmentType --%>  
    <asp:DropDownList ID="ddlShipmentType" runat="server" CssClass="xtextbox">
       <asp:ListItem Value="DIR">Director's Sample</asp:ListItem>	
       <asp:ListItem Value="DIS">Product Display</asp:ListItem>
       <asp:ListItem Value="OTH">Others (Demo, Donation)</asp:ListItem>
       <asp:ListItem Value="SIT">Stockist</asp:ListItem>
    </asp:DropDownList>
    <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" TargetControlID="ddlShipmentType" /> 
    <asp:RequiredFieldValidator runat="server" ID="rfvShipType" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="ddlShipmentType" Display="None" ErrorMessage=" Please select Shipment Type"/>
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvShipType" TargetControlID="rfvShipType" HighlightCssClass="xError" /> 
      
    <%-- Quantity --%>   
    &nbsp;&nbsp;&nbsp;   Quantity &nbsp; 
    <asp:TextBox ID="txtComboQty" Width="35px" Text="1" ReadOnly="false" CssClass="xTextBox"  runat="server" ></asp:TextBox>
    <asp:RegularExpressionValidator ID="revComboQty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtComboQty" Display="None" ErrorMessage=" Field is greater than 10 characters" runat="server" /> 
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevComboQty" TargetControlID="revComboQty" HighlightCssClass="xError" />
    <asp:CompareValidator ID="cvComboQty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtComboQty" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Numerical Value" runat="server" />                             
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvComboQty" TargetControlID="cvComboQty"  HighlightCssClass="xError" />     
    <asp:CompareValidator ID="cvAboveZero" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtComboQty" Operator="GreaterThanEqual" Type="Integer" ErrorMessage="Please enter atleast 1 unit." runat="server" valuetocompare="1" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAboveZero" TargetControlID="cvAboveZero" HighlightCssClass="xError" />         
    <asp:RequiredFieldValidator id="rfvComboQty" runat="server" ErrorMessage="Please enter quantity" Display="None" ControlToValidate="txtComboQty" SetFocusOnError="true" EnableClientScript="true"></asp:RequiredFieldValidator>
    <ajaxToolkit:ValidatorCalloutExtender id="vrfvComboQty" runat="server" TargetControlID="rfvComboQty" HighlightCssClass="xError"></ajaxToolkit:ValidatorCalloutExtender>
    <asp:RangeValidator ID="rvComboQty" runat="server" ErrorMessage="Please enter a correct Quantity" Type="Integer" MinimumValue="1" MaximumValue="2147483647" ControlToValidate="txtComboQty" SetFocusOnError="true" Display="None" ></asp:RangeValidator>
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrvComboQty" TargetControlID="rvComboQty" HighlightCssClass="xError" />
    
    <%-- Year --%>
    &nbsp;&nbsp;&nbsp;  Year &nbsp; <asp:TextBox ID="txtYear" runat="server"  Columns="10" MaxLength="4"   CssClass="xTextBox" /> 
    <asp:CompareValidator ID="cvYearFrom" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtYear" Operator="DataTypeCheck"  Type="Integer" ErrorMessage=" Please enter a valid Integer Value" runat="server" />
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvYearFrom" TargetControlID="cvYearFrom"  HighlightCssClass="xError" /> 
    <asp:RangeValidator ID="rvYear" runat="server" ErrorMessage="Please enter a correct Shipment Year" Type="Integer" MinimumValue="1" MaximumValue="9999" ControlToValidate="txtYear" SetFocusOnError="true" Display="None" ></asp:RangeValidator>
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrvYear" TargetControlID="rvYear" HighlightCssClass="xError" />
    <asp:RequiredFieldValidator runat="server" ID="rfvYear" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtYear" Display="None" ErrorMessage=" Please enter Shipment Year"/>
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvYear" TargetControlID="rfvYear" HighlightCssClass="xError" /> 
     
    <%-- Week --%>                
    &nbsp;&nbsp;&nbsp;  Week &nbsp;  
    <asp:TextBox ID="txtWeek" runat="server"  Columns="10" MaxLength="2" CssClass="xTextBox" /> 
    <asp:CompareValidator ID="cvWeekFrom" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtWeek" Operator="DataTypeCheck" Type="Integer" ErrorMessage=" Please enter a valid Integer Value" runat="server" /> 
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWeekFrom" TargetControlID="cvWeekFrom" HighlightCssClass="xError" />
    <asp:RequiredFieldValidator runat="server" ID="rvfMonth" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtWeek" Display="None" ErrorMessage=" Please enter Shipment Month"/>
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrvfMonth" TargetControlID="rvfMonth" HighlightCssClass="xError" /> 
    <asp:RangeValidator ID="rvWeek" runat="server" ErrorMessage="Please enter a correct Shipment Week" Type="Integer" MinimumValue="1" MaximumValue="99" ControlToValidate="txtWeek" SetFocusOnError="true" Display="None" ></asp:RangeValidator>
    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrvWeek" TargetControlID="rvWeek" HighlightCssClass="xError" />
    
    </td>
  </tr>
  <tr>
     <td>
       Remarks
      </td>
    <td>
        <asp:TextBox ID="txtRemarks" TextMode="MultiLine" Height="30px" runat="server" CssClass="xTextBox" Width="142px" MaxLength="100" ></asp:TextBox>
        <asp:RegularExpressionValidator ID="revRemarks" EnableClientScript="true" SetFocusOnError="true" ControlToValidate="txtRemarks" ErrorMessage="The max length of Remarks is 100" ValidationExpression="^[\s\S]{0,100}$" runat="server" Display="None" />
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevRemarks" TargetControlID="revRemarks" HighlightCssClass="xError" />
    </td>
  </tr>
  <tr>
   <td style="height:60px;">
   &nbsp;
   </td>
  </tr>
  <tr>
    <td colspan="2">
      <asp:Button runat="server" ID="btnShipment" Text="Create Advance Shipment" 
            CssClass="xTextBox" onclick="btnShipment_Click" />
      &nbsp;
      <input id="btnRefresh" Text="Clear" type="reset" class="xTextBox" />
    </td>
  </tr>
</table>
<asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    </ContentTemplate>
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="btnShipment"></asp:AsyncPostBackTrigger>
    </Triggers>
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
</asp:Content>

