<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="DamageReplenishmentForm.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_UnpackShipment" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Damage Replenishment Form</div>
 <p></p>
 <table cellpadding="0" cellspacing="0" border="0" width="100%">     
   <tr>
     <td>
         &nbsp;</td>
   </tr>
   <tr>
     <td style="background-color:silver; font-size:large;font-weight:bold; text-align:center;border:solid 0.5pt black;">
         DAMAGE REPLENISHMENT FORM
     </td>
   </tr>
   <tr>
     <td style="height:30px;">&nbsp;</td>
   </tr>
   <tr>
     <td>
        <table cellpadding="3" cellspacing="3" border="0" width="100%">
          <tr>
            <td style="width:15%">
                REQUESTED DATE
            </td>            
            <td style="width:35%">
               <%= QI.Globals.GetDate().ToString("d") %>
            </td>
            <td style="width:20%" >
                FROM WAREHOUSE/ REP OFFICE/ STOCKIEST<span class="compulsary">*</span>
            </td>
            <td style="width:30%">
                <asp:DropDownList ID="ddlWarehouses"
                  DataSourceID="objWarehouseSupplimentList"
                  DataTextField="DefaultLookUpText"
                  DataValueField="WarehouseSupplID"
                  EnableViewState="true" 
                  runat="server" 
                  CssClass="xTextBox"
                  TabIndex="0"                    
                  AppendDataBoundItems="true" > 
                  <asp:ListItem Value="">Select Warehouse</asp:ListItem>
                 </asp:DropDownList> 
                 <asp:RequiredFieldValidator ID="rfvWarehouse" EnableClientScript="true" SetFocusOnError="true" 
                  ControlToValidate="ddlWarehouses" Display="None"  ErrorMessage=" Please Select Receiving party/Warehouse" runat="server" /> 
                  <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvWarehouse"  TargetControlID="rfvWarehouse" 
                   HighlightCssClass="xError" /> 
                   <ajaxToolkit:ListSearchExtender ID="lseWarehouseSupplimentWarehouseSupplimentIDList" 
                      PromptCssClass="ListSearchExtenderPrompt" 
                      QueryTimeout="2000"
                      runat="server" 
                      TargetControlID="ddlWarehouses" /> 
          
          <asp:ObjectDataSource ID="objWarehouseSupplimentList" runat="server" 
            SelectMethod="GetWarehouseSuppliments"
            TypeName="QI.BLL.WMS.WarehouseSuppliment">
            </asp:ObjectDataSource>
            
              <asp:Literal ID="ltlOrderNo" runat="server"></asp:Literal>
            </td>
          </tr>
          <tr>
            <td >
                REQUESTED BY
            </td>            
            <td>
                <asp:Literal ID="ltlReqName" runat="server"></asp:Literal>
            </td>           
            <td >
               
            </td>
            <td >
               <asp:Literal ID="ltlRepOff" runat="server"></asp:Literal>
            </td>
          </tr>
          <tr>
            <td >
              
            </td>            
            <td >
                 <asp:Literal ID="ltlCountry" runat="server"></asp:Literal>
            </td>
            <td >
                 
            </td>
            <td>
               <asp:Literal ID="ltlStockiest" runat="server"></asp:Literal>
            </td>
          </tr>
        </table>
     </td>
   </tr>
   <tr>
     <td style="height:20px; border-bottom: solid 1pt black;" >&nbsp;</td>
   </tr>
    <tr>
     <td style="height:20px;" >&nbsp;</td>
   </tr>
   <tr>
    <td >
        <table cellpadding="0" cellspacing="0" border="0" width="100%">
          <tr>
            <td>
              <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
              <ContentTemplate>
               <asp:Repeater ID="rptStockLevel" runat="server" 
                      onitemcommand="rptStockLevel_ItemCommand" 
                      onitemdatabound="rptStockLevel_ItemDataBound" >              
                  <HeaderTemplate>
                    <table width="750px" border="1" cellpadding="0" cellspacing="0"  style="border-collapse:collapse;">
                     <tr>
                        <td  width="10%"  style="text-align:center;text-decoration:underline">ACTION</td>
                        <td  width="10%"  style="text-align:center;text-decoration:underline">SNO</td>
                        <td width="35%" style="text-decoration:underline">&nbsp;DESCRIPTION:</td>
                        <td width="15%"  style="text-align:right;text-decoration:underline">EXISTING QTY:</td>
                        <td width="15%"  style="text-align:right;text-decoration:underline">QRT RESERVED:</td>
                        <td width="15%"  style="text-align:right;text-decoration:underline">QTY DAMAGED:</td>
                      </tr>
                 </HeaderTemplate>
                 <ItemTemplate>
                      <tr>
                       <td style="padding:2px 2px 2px 2px;">
                          <asp:Button  CausesValidation="false" runat="server" ID="btnRemove" Text="Remove" CommandName="Remove" CssClass="xTextBox" />
                        </td>
                        <td>
                         <%# Container.ItemIndex +1 %> 
                        </td>
                        <td nowrap="nowrap" style="text-align:left; padding:2px 2px 2px 2px;" >
                          <%# Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText").ToString() + " (" + Eval("ProductSupplimentBySubProductSupplimentID.ProductID").ToString() + ")"%> </td>
                        <td  nowrap="nowrap" style="text-align:right; padding:2px 2px 2px 2px;" >
                          <asp:Literal runat="server" ID="ltlCurrent"></asp:Literal>
                        </td>
                        <td  nowrap="nowrap" style="text-align:right; padding:2px 2px 2px 2px;" >
                          <asp:Literal runat="server" ID="ltlReserved"></asp:Literal>
                        </td>
                        <td  nowrap="nowrap" style="text-align:right; padding:2px 2px 2px 2px;" >
                           <%# Eval("SubQuantity", "{0:f0}") %>
                        </td>
                      </tr>  
                  </ItemTemplate>
                  <FooterTemplate>
                  </table>
                  </FooterTemplate>
                </asp:Repeater>
               </ContentTemplate>
               <Triggers>
                  <asp:AsyncPostBackTrigger ControlID="btnAdd2List" />                 
                </Triggers>     
              </asp:UpdatePanel> 
              <br />
               <asp:DropDownList ID = "ddlProductName"
                      onchange="flipflop(this.value);" 
                      DataTextField="DefaultLookUpText"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true"
                      AppendDataBoundItems="true"
                      runat="server"
                      CssClass="xTextBox">
                      <asp:ListItem Value="">Search Products(By Name)</asp:ListItem>
    </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="lseProductSupplimentProductSupplimentIDList" runat="server" TargetControlID="ddlProductName" /> <asp:DropDownList ID = "ddlProductCode" onchange="flipflop(this.value);"
                      DataTextField="ProductID"
                      DataValueField="ProductSupplimentID"
                      EnableViewState="true"
                      AppendDataBoundItems="true"
                      runat="server"
                      CssClass="xTextBox" >
                      <asp:ListItem Value="">Search By Code</asp:ListItem>
    </asp:DropDownList>
     <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" TargetControlID="ddlProductCode" />
       <asp:RequiredFieldValidator ValidationGroup="vg1"  id="rfvProduct" runat="server" ErrorMessage="Please select product." 
    Display="None" ControlToValidate="ddlProductCode" SetFocusOnError="true" EnableClientScript="true">  </asp:RequiredFieldValidator> 
    <ajaxToolkit:ValidatorCalloutExtender id="vrfvProduct" runat="server" 
    TargetControlID="rfvProduct" HighlightCssClass="xError"></ajaxToolkit:ValidatorCalloutExtender> 
    
    &nbsp; Quantity &nbsp; 
      <asp:TextBox ID="txtComboQty" Width="55px" Text="" CssClass="xTextBox"  runat="server" ></asp:TextBox> 
      <asp:RegularExpressionValidator ValidationGroup="vg1"  ID="revComboQty" EnableClientScript="true" SetFocusOnError="true" ValidationExpression=".{1,10}$" 
          ControlToValidate="txtComboQty" Display="None"  ErrorMessage=" Field is greater than 10 characters" runat="server" />
      <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevComboQty" TargetControlID="revComboQty" HighlightCssClass="xError" /> 
      <asp:CompareValidator ValidationGroup="vg1"  ID="cvComboQty" EnableClientScript="true" SetFocusOnError="true" Display="None" ControlToValidate="txtComboQty" 
      Operator="DataTypeCheck"  Type="Integer" ErrorMessage=" Please enter a valid Numerical Value" runat="server" />
       <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvComboQty" TargetControlID="cvComboQty"  HighlightCssClass="xError" />
        <asp:RequiredFieldValidator ValidationGroup="vg1"  id="rfvComboQty" runat="server" ErrorMessage="Please enter quantity." 
    Display="None" ControlToValidate="txtComboQty" SetFocusOnError="true" EnableClientScript="true">  </asp:RequiredFieldValidator> 
    <ajaxToolkit:ValidatorCalloutExtender id="vrfvComboQty" runat="server" 
    TargetControlID="rfvComboQty" HighlightCssClass="xError"></ajaxToolkit:ValidatorCalloutExtender> 
    <asp:Button id="btnAdd2List" Text="Add to List"  CausesValidation="true" ValidationGroup="vg1"  CssClass="xTextBox" runat="server" OnClick="btnAdd_Click" /> <asp:ObjectDataSource ID="objProductSupplimentList" runat="server" 
    SelectMethod="GetProductSuppliments"
    TypeName="QI.BLL.WMS.ProductSuppliment"></asp:ObjectDataSource> 
    
            </td>
            <td style="vertical-align:middle;text-align:center;width:25%">
                 <table cellpadding="4" cellspacing="4" border="0" width="100%">
                   <tr>
                     <td style="text-align:left">
                         Endorsed By :
                     </td>
                     <td style="width:50%"> 
                         &nbsp;
                     </td>
                   </tr>
                   <tr>
                     <td style="text-align:left">
                         Date :
                     </td>
                     <td>
                     </td>
                   </tr>
                 </table>
            </td>
          </tr>
    </table>
    </td>
   </tr>
    <tr>
     <td style="height:20px; border-bottom: solid 1pt black;" >&nbsp;</td>
   </tr>
   <tr>
     <td >
         &nbsp;
     </td>
   </tr>
   <tr>
     <td style="text-align:center" >
       <table cellpadding="0" cellspacing="0" border="0" width="100%">
         <tr>
           <td>Approved By :</td>
           <td>Approved By :</td>
           <td>Approved By :</td>
         </tr>
         <tr>
           <td style="height:40px;" >&nbsp;</td>
           <td>&nbsp;</td>
           <td>&nbsp;</td>
         </tr>
         <tr>
           <td>Customer Service </td>
           <td>Assistant Operational Manager</td>
           <td>Operational Manager</td>
         </tr>
         <tr>
           <td>Date :</td>
           <td>Date :</td>
           <td>Date :</td>
         </tr>
       </table>
     </td>
   </tr>
    <tr>
     <td style="height:20px; border-bottom: solid 1pt black;" >&nbsp;</td>
   </tr>
    <tr>
     <td >
         &nbsp;
     </td>
   </tr>
 </table>
 <div>
   <br />
    
   <asp:Button runat="server" ID="btnSendReq" Text="Send Damage Replenishment" 
         CssClass="xTextBox" onclick="btnSendReq_Click" />
     &nbsp;
   
   <script language="javascript" type="text/javascript">
    function flipflop(src)
    {
       document.getElementById("ctl00_MainContent_ddlProductName").value=src;
       document.getElementById("ctl00_MainContent_ddlProductCode").value=src;
    }
   
   </script>
 </div> 
 
</asp:Content>