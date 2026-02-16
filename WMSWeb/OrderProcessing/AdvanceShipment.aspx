<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="AdvanceShipment.aspx.cs" Inherits="QI.UI.Admin.OrderProcessing_AdvanceShipment" Title="" %>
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
     
      
      <asp:DropDownList  onchange="flipflop(this.value);" ID = "ddlProductSupplimentProductSupplimentIDList"
                                          DataTextField="DefaultLookUpText"
                                          DataValueField="ProductID"
                                          EnableViewState="true"
                                          runat="server"
                                          CssClass="xTextBox"
                                          AppendDataBoundItems="true" >
                                          <asp:ListItem Value="">Select Product(By Name)</asp:ListItem>
                        </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList" runat="server" 
                         TargetControlID="ddlProductSupplimentProductSupplimentIDList" /> 
                         <asp:DropDownList onchange="flipflop(this.value);" ID = "ddlProductCode"
                                         DataTextField="ProductID"
                                          DataValueField="ProductID"
                                          EnableViewState="true"
                                          runat="server"
                                          CssClass="xTextBox"
                                          AppendDataBoundItems="true" >
                                          <asp:ListItem Value="">Select Product(By Code)</asp:ListItem>
                        </asp:DropDownList> 
                        <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" 
                         TargetControlID="ddlProductCode" /> 
                         
                          <asp:RequiredFieldValidator  ID="rfvProduct" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="ddlProductCode" Display="None"
                     ErrorMessage=" Please select Product" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvProduct" 
                    TargetControlID="rfvProduct" HighlightCssClass="xError" /> 
                      
                        
    </td>
  </tr>
  <tr>
      <td>
        Shipment Type 
      </td>
    <td>
      
      <asp:DropDownList ID="ddlShipmentType" runat="server" CssClass="xtextbox">
        <asp:ListItem Value="DIR">Director's Sample</asp:ListItem>	
        <asp:ListItem Value="DIS">Product Display</asp:ListItem>
        <asp:ListItem Value="OTH">Others (Demo, Donation)</asp:ListItem>
        <asp:ListItem Value="SIT">Stockist</asp:ListItem>
      </asp:DropDownList>
       <ajaxToolkit:ListSearchExtender ID="ListSearchExtender2" runat="server" 
                         TargetControlID="ddlShipmentType" /> 
                         
                           <asp:RequiredFieldValidator  ID="rfvShipType" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="ddlShipmentType" Display="None"
                     ErrorMessage=" Please select Shipment Type" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvShipType" 
                    TargetControlID="rfvShipType" HighlightCssClass="xError" /> 
      
      
    &nbsp;&nbsp;&nbsp;   Quantity &nbsp; 
     <asp:TextBox ID="txtComboQty" Width="35px" Text="1" ReadOnly="false" CssClass="xTextBox"  runat="server" ></asp:TextBox>
        <asp:RegularExpressionValidator ID="revComboQty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" ControlToValidate="txtComboQty" Display="None"  ErrorMessage=" Field is greater than 10 characters" runat="server" /> 
         <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevComboQty" TargetControlID="revComboQty" HighlightCssClass="xError" />
         <asp:CompareValidator ID="cvComboQty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtComboQty" Operator="DataTypeCheck"  Type="Integer" ErrorMessage=" Please enter a valid Numerical Value" runat="server" />                             
         <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvComboQty" TargetControlID="cvComboQty"  HighlightCssClass="xError" /> 
         
          <asp:CompareValidator ID="cvAboveZero" EnableClientScript="true" 
  SetFocusOnError="true" Display="None" ControlToValidate="txtComboQty" Operator="GreaterThanEqual" 
  Type="Integer" ErrorMessage="Please enter atleast 1 unit." runat="server" valuetocompare="1" />
   <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvAboveZero" TargetControlID="cvAboveZero" HighlightCssClass="xError" />   
         
           <asp:RequiredFieldValidator id="rfvComboQty" runat="server" ErrorMessage="Please enter quantity" 
    Display="None" ControlToValidate="txtComboQty" SetFocusOnError="true" EnableClientScript="true">
    </asp:RequiredFieldValidator> <ajaxToolkit:ValidatorCalloutExtender id="vrfvComboQty" runat="server" 
    TargetControlID="rfvComboQty" HighlightCssClass="xError"></ajaxToolkit:ValidatorCalloutExtender>
    
      &nbsp;&nbsp;&nbsp;  Year &nbsp; <asp:TextBox ID="txtYear" runat="server"  Columns="10" MaxLength="4"   CssClass="xTextBox" /> 
       <asp:CompareValidator ID="cvYearFrom" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtYear" Operator="DataTypeCheck"  Type="Integer" ErrorMessage=" Please enter a valid Integer Value" runat="server" />
       <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvYearFrom" TargetControlID="cvYearFrom"  HighlightCssClass="xError" /> 
       
        <asp:RequiredFieldValidator  ID="rfvYear" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtYear" Display="None"
                     ErrorMessage=" Please enter Shipment Year" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvYear" 
                    TargetControlID="rfvYear" HighlightCssClass="xError" /> 
                    
      &nbsp;&nbsp;&nbsp;  Week &nbsp;  
       <asp:TextBox ID="txtWeek" runat="server"  Columns="10" MaxLength="2" CssClass="xTextBox" /> 
       <asp:CompareValidator ID="cvWeekFrom" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtWeek" Operator="DataTypeCheck" 
                             Type="Integer" ErrorMessage=" Please enter a valid Integer Value" runat="server" /> 
        <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvWeekFrom" TargetControlID="cvWeekFrom" 
                              HighlightCssClass="xError" />
        <asp:RequiredFieldValidator  ID="rvfMonth" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="txtWeek" Display="None"
                     ErrorMessage=" Please enter Shipment Month" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrvfMonth" 
                    TargetControlID="rvfMonth" HighlightCssClass="xError" /> 
    </td>
  </tr>
  <tr>
     <td>
       Remarks
      </td>
    <td>
        <asp:TextBox ID="txtRemarks" TextMode="MultiLine" Height="30px" runat="server" CssClass="xTextBox" ></asp:TextBox>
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

</asp:Content>

