<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="ReplenishmentView.aspx.cs" Inherits="QI.UI.Admin.Admin_Outgoing_UnpackShipment" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
  <div id="divNonprint">
   <div class="Section">Replenishment Form</div>
   <asp:Button ID="Button1" OnClientClick="javascript:return printme();"  ToolTip="Print"  Width="60" Text="Print" 
  CssClass="xTextBox" runat="server"/>
 
 <p></p>
  </div>
   
 <table cellpadding="0" cellspacing="0" border="0" width="100%">     
   <tr>
     <td style="text-align:center;">
       <h1>QuestNet</h1>
     </td>
   </tr>
    <tr>
     <td style="text-align:center;">
       <h4>Defining The Best</h4>
     </td>
   </tr>
   <tr>
     <td style="text-align:center;height:20px;">
       &nbsp;
     </td>
   </tr>
   <tr>
     <td style="text-align:center;">
     <h4>
      <asp:Literal runat="server" ID="ltlWarehouseFrom"></asp:Literal>  <br />
      <asp:Literal runat="server" ID="ltlAddress"></asp:Literal> 
     </h4>
     </td>
   </tr>
   <tr>
     <td style="text-align:center;height:20px;">
       &nbsp;
     </td>
   </tr>
   <tr>
     <td style="background-color:silver; font-size:large;font-weight:bold; text-align:center;border:solid 0.5pt black;">
         REPLENISHMENT FORM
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
            <td style="width:45%">
               <asp:Literal ID="ltlreqDate" runat="server"></asp:Literal>
            </td>
            <td style="width:10%" >
                ORDER NO
            </td>
            <td style="width:30%">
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
                REP OFFICE
            </td>
            <td >
               <asp:Literal ID="ltlRepOff" runat="server"></asp:Literal>
            </td>
          </tr>
          <tr>
            <td >
               REQUEST FROM
            </td>            
            <td >
                 <asp:Literal ID="ltlWarehouse" runat="server"></asp:Literal>
            </td>
            <td >
                STOCKIEST 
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
     <td style="height:20px;" >&&nbsp;</td>
   </tr>
   <tr>
    <td >
        <table cellpadding="0" cellspacing="0" border="0" width="100%">
          <tr>
            <td>
               <asp:Repeater ID="rptStockLevel" runat="server" 
                    onitemdatabound="rptStockLevel_ItemDataBound" >              
                  <HeaderTemplate>
                    <table width="700px" border="1" cellpadding="0" cellspacing="0"  style="border-collapse:collapse;">
                     <tr>
                        <td  width="5%" style="text-align:right;text-decoration:underline">SNO:</td>
                        <td width="35%" style="text-decoration:underline">&nbsp;DESCRIPTION:</td>
                        <td width="20%"  style="text-align:right;text-decoration:underline">EXISTING QTY:</td>                        
                        <td width="20%"  style="text-align:right;text-decoration:underline">QTY REQUESTED:</td>
                        <td width="20%"  style="text-align:right;text-decoration:underline">QTY APPROVED:</td>
                      </tr>
                 </HeaderTemplate>
                 <ItemTemplate>
                      <tr>
                         <td nowrap="nowrap" style="text-align:center; padding:2px 2px 2px 2px;" >
                            <%# Container.ItemIndex+1 %>
                         </td>
                        <td nowrap="nowrap" style="text-align:left; padding:2px 2px 2px 2px;" >
                         <asp:HiddenField ID="hdnProduct" Value='<%#  Eval("ProductSupplimentBySubProductSupplimentID.ProductSupplimentID")%>' runat="server" />
                         <%# Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText").ToString() + " (" + Eval("ProductSupplimentBySubProductSupplimentID.ProductID").ToString() + ")"%> </td>
                        <td  nowrap="nowrap" style="text-align:right; padding:2px 2px 2px 2px;" >
                          <asp:Literal runat="server" ID="ltlCurrent" ></asp:Literal>
                        </td>                        
                        <td  nowrap="nowrap" style="text-align:right; padding:2px 2px 2px 2px;" >
                          <%# Eval("SubQuantity", "{0:f0}") %>
                        </td>
                        <td  nowrap="nowrap" style="text-align:right; padding:2px 2px 2px 2px;" >
                          <asp:Literal runat="server" ID="ltlReserved" ></asp:Literal>
                        </td>
                      </tr>  
                  </ItemTemplate>
                  <FooterTemplate>
                  </table>
                  </FooterTemplate>
                </asp:Repeater>
            </td>
            <td style="vertical-align:middle;text-align:center;width:25%">
                 <table cellpadding="4" cellspacing="4" border="0" width="100%">
                   <tr>
                     <td style="text-align:left">
                         Endorsed By :                      </td>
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
 <table cellpadding="0" cellspacing="0" border="0" width="100%">
    <tr>
      <td colspan="3">
        For Quex Malaysia official Use
      </td>
    </tr>
    <tr>
      <td style="width:35%">
        <table cellpadding="4" style="height:100%" cellspacing="4" border="0" width="100%">
          <tr>
            <td style="width:40%">
              Packed By
            </td>
            <td style="border-bottom:solid 1px black;">
             : 
            </td>
          </tr>
           <tr>
            <td>
              Delivery Date
            </td>
            <td style="border-bottom:solid 1px black;">
             : 
            </td>
          </tr>
           <tr>
            <td>
              Courier Name
            </td>
            <td style="border-bottom:solid 1px black;">
             : 
            </td>
          </tr>
           <tr>
            <td>
              AWB NO
            </td>
            <td style="border-bottom:solid 1px black;">
             : 
            </td>
          </tr>
        </table>
      </td>   
      <td  style="width:10%">
       &nbsp;
      </td>  
      <td style="width:50%">
         <asp:Repeater ID="rptStockLevel1" runat="server" 
                    onitemdatabound="rptStockLevel1_ItemDataBound" >              
                   <HeaderTemplate>
                    <table width="600px" border="1" cellpadding="0" cellspacing="0"  style="border-collapse:collapse;">
                     <tr>
                        <td  width="5%" style="text-align:right;text-decoration:underline">SNO:</td>
                        <td width="35%" style="text-decoration:underline">&nbsp;DESCRIPTION:</td>
                        <td width="20%"  style="text-align:right;text-decoration:underline">QTY REQUESTED:</td>
                        <td width="20%"  style="text-align:right;text-decoration:underline">QTY SENT:</td>  
                        <td width="20%"  style="text-align:right;text-decoration:underline">QTY BAL:</td>
                      </tr>
                 </HeaderTemplate>
                 <ItemTemplate>
                      <tr>
                         <td nowrap="nowrap" style="text-align:center; padding:2px 2px 2px 2px;" >
                            <%# Container.ItemIndex+1 %>
                         </td>
                        <td nowrap="nowrap" style="text-align:left; padding:2px 2px 2px 2px;" >
                         <asp:HiddenField ID="hdnProduct" Value='<%#  Eval("ProductSupplimentBySubProductSupplimentID.ProductSupplimentID")%>' runat="server" />
                         <%# Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText").ToString() + " (" + Eval("ProductSupplimentBySubProductSupplimentID.ProductID").ToString() + ")"%> </td>
                       <td  nowrap="nowrap" style="text-align:right; padding:2px 2px 2px 2px;" >
                          <%# Eval("SubQuantity", "{0:f0}") %>
                        </td>
                        <td  nowrap="nowrap" style="text-align:right; padding:2px 2px 2px 2px;" >
                          <asp:Literal runat="server" ID="ltlCurrent" ></asp:Literal>
                        </td>                        
                        
                        <td  nowrap="nowrap" style="text-align:right; padding:2px 2px 2px 2px;" >
                          <asp:Literal runat="server" ID="ltlReserved" ></asp:Literal>
                        </td>
                      </tr>  
                  </ItemTemplate>
                  <FooterTemplate>
                  </table>
                  </FooterTemplate>
                </asp:Repeater>
      </td>     
    </tr>
  </table>
 <div>
   <br />
    
 
   
 </div> 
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