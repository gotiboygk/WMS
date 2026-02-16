<%@ Page Language="C#" AutoEventWireup="true" EnableViewState="false" CodeFile="page1.aspx.cs"
    Inherits="Includes_Welcome_page1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
</head>
<style type="text/css">
    <!
    -- .style1
    {
        font-family: Verdana, Arial, Helvetica, sans-serif;
    }
    .style4
    {
        font-family: Verdana, Arial, Helvetica, sans-serif;
        font-size: 12px;
    }
    .style6
    {
        font-family: Verdana, Arial, Helvetica, sans-serif;
        font-size: 12px;
        font-weight: bold;
    }
    -- ></style>
<body>
    <form id="form1" runat="server">
    <template>
        <div>
         
 <table cellpadding="0" cellspacing="0" border="0" width="100%">
    <tr>
      <td colspan="2">                                 
        <table width="100%" border="1" cellpadding="5" cellspacing="5" rules="none">
          <tr>
            <td colspan="2" bgcolor="#F0F0F0" class="style1"><div align="center"><span class="style2 style1"><strong>Total Shipments During</strong></span></div></td>
            <td colspan="2" bgcolor="#F0F0F0" class="style1"><div align="center"><span class="style2 style1"><strong>Total WMS Shipments During</strong></span></div></td>
          </tr>
          <tr>
            <td width="31%" bgcolor="#FFFFCC" class="style4 style1 style2">Yesterday:</td>
            <td width="16%" bgcolor="#FFFFCC" class="style1"><div align="right"><span class="style4 style1 style2">
             <asp:Literal ID="ltlQYesterDay"  Text="0" runat="server"></asp:Literal>
            </span></div></td>
            <td width="33%" bgcolor="#ECFDEE" class="style1"><span class="style4 style1 style2">Yesterday:</span></td>
            <td width="20%" bgcolor="#ECFDEE" class="style1"><div align="right"><span class="style4 style1 style2">
             <asp:Literal ID="ltlWYesterday"  Text="0" runat="server"></asp:Literal>
            </span></div></td>
          </tr>
          <tr>
            <td bgcolor="#FFFFCC" class="style1"><span class="style4 style1 style2">Last Week</span></td>
            <td bgcolor="#FFFFCC" class="style1"><div align="right"><span class="style4 style1 style2">
             <asp:Literal ID="ltlQLastweek"  Text="0" runat="server"></asp:Literal>
            </span></div></td>
            <td bgcolor="#ECFDEE" class="style1"><span class="style4 style1 style2">Last Week</span></td>
            <td bgcolor="#ECFDEE" class="style1"><div align="right"><span class="style4 style1 style2">
             <asp:Literal ID="ltlWLastweek"  Text="0" runat="server"></asp:Literal>
            </span></div></td>
          </tr>
          <tr>
            <td bgcolor="#FFFFCC" class="style1"><span class="style4 style1 style2">Last Month</span></td>
            <td bgcolor="#FFFFCC" class="style1"><div align="right"><span class="style4 style1 style2">
             <asp:Literal ID="ltlQLastMonth"  Text="0" runat="server"></asp:Literal>
            </span></div></td>
            <td bgcolor="#ECFDEE" class="style1"><span class="style4 style1 style2">Last Month</span></td>
            <td bgcolor="#ECFDEE" class="style1"><div align="right"><span class="style4 style1 style2">
             <asp:Literal ID="ltlWLastMonth"  Text="0" runat="server"></asp:Literal>
            </span></div></td>
          </tr>
          <tr>
            <td bgcolor="#FFFFCC" class="style1"><span class="style4 style1 style2">Last Year</span></td>
            <td bgcolor="#FFFFCC" class="style1"><div align="right"><span class="style4 style1 style2">
              <asp:Literal ID="ltlQLasteYear"  Text="0" runat="server"></asp:Literal>
            </span></div></td>
            <td bgcolor="#ECFDEE" class="style1"><span class="style4 style1 style2">Last Year</span></td>
            <td bgcolor="#ECFDEE" class="style1"><div align="right"><span class="style4 style1 style2">
              <asp:Literal ID="ltlWLastYear" Text="0" runat="server"></asp:Literal>
            </span></div></td>
          </tr>
        </table>
       </td>
     </tr>
     <tr>
      <td colspan="2">
        <br />
      </td>
     </tr>
     <tr>
      <td colspan="2">
           <asp:Panel ID="panelNO"   runat="server" >
                <table width="100%"  border="1" cellpadding="5" cellspacing="5" rules="none">
                   <tr>
                    <td colspan="4" bgcolor="#F0F0F0" class="style1"  style="cursor:pointer;" onclick='GetPopupShipments("123456789");'><div align="center"><span class="style2 style1"><strong >Normal Oustanding Shipments</strong></span></div></td>                                            
                  </tr>                    
                 </table>  
                 <br />
            </asp:Panel> 
     </td>
     </tr>
     <tr>
      <td colspan="2">        
            <asp:Repeater ID="rptStockLevel" runat="server" >              
              <HeaderTemplate>
                <table width="100%" border="1" cellpadding="5" cellspacing="5" rules="none">
                  <tr>
                    <td colspan="4" bgcolor="#F0F0F0" class="style1"><div align="center"><span class="style2 style1"><strong>Stock Alert</strong></span></div></td>                    
                  </tr>
                   <tr>
                    <td width="31%" bgcolor="#FFFFCC" class="style4 style1 style2" style="text-decoration:underline">Product:</td>
                    <td width="16%" bgcolor="#FFFFCC" class="style1"><div align="right"><span class="style4 style1 style2" style="text-decoration:underline">
                     Alert Level:
                    </span></div></td>
                    <td width="33%" bgcolor="#ECFDEE" class="style1"><div  align="right"><span class="style4 style1 style2" style="text-decoration:underline">Current Stock:</span></div></td>
                    <td width="20%" bgcolor="#ECFDEE" class="style1"><div align="right"><span class="style4 style1 style2" style="text-decoration:underline">
                     Reserved Stock:
                    </span></div></td>
                  </tr>
             </HeaderTemplate>
             <ItemTemplate>
                  <tr>
                    <td width="31%" bgcolor="#FFFFCC" style="color:Red;" class="style4 style1 style2"><%# Eval("ProductSupplimentByProductID.DefaultLookUpText").ToString() + " (" + Eval("ProductSupplimentByProductID.ProductID").ToString() + ")" %> </td>
                    <td width="16%" bgcolor="#FFFFCC" class="style1"><div align="right"><span class="style4 style1 style2"  style="color:Red;" ><%# Eval("QtyLevel")%></span></div></td>
                    <td width="33%" bgcolor="#ECFDEE" class="style1"><div align="right"><span class="style4 style1 style2"  style="color:Red;" ><%# Eval("AlertTypeID")%></span></div></td>
                    <td width="20%" bgcolor="#ECFDEE" class="style1"><div align="right"><span class="style4 style1 style2"  style="color:Red;" ><%# Eval("UpdatedBy")%></span></div></td>
                  </tr>  
              </ItemTemplate>
              <FooterTemplate>
              </table>
              </FooterTemplate>
            </asp:Repeater>
         
       
      </td>
     </tr>
     
           <tr>
             <td colspan="2">
                <br />
             </td>
           </tr>
           <tr>
              <td colspan="2">  
                <asp:Panel ID="panelAWB"   runat="server" >
                     <table width="100%"  border="1" cellpadding="5" cellspacing="5" rules="none">
                       <tr>
                        <td colspan="4" bgcolor="#F0F0F0" class="style1"  style="cursor:pointer;" onclick="ShowHide();"><div align="center"><span class="style2 style1"><strong ><asp:Literal ID="ltlAWBHeader" runat="server"></asp:Literal> </strong></span></div></td>                                            
                      </tr>                    
                     </table>  
                </asp:Panel> 
                                      
                <asp:Repeater ID="rptShipments" runat="server" >              
                  <HeaderTemplate>
                    <table width="100%" id="tblAWB" style="display:none;"  border="1" cellpadding="5" cellspacing="5" rules="none">                     
                      <tr>
                        <td width="31%" bgcolor="#FFFFCC" class="style4 style1 style2" style="text-decoration:underline">AWB No:</td>
                        <td width="16%" bgcolor="#FFFFCC" class="style1"><div align="right"><span class="style4 style1 style2" style="text-decoration:underline">
                         Ship No:
                        </span></div></td>
                        <td width="33%" bgcolor="#ECFDEE" class="style1"><div  align="right"><span class="style4 style1 style2" style="text-decoration:underline">IRID:</span></div></td>
                        <td width="20%" bgcolor="#ECFDEE" class="style1"><div align="right"><span class="style4 style1 style2" style="text-decoration:underline">Waiting Since(Hrs)</span></div></td>
                      </tr>
                 </HeaderTemplate>
                 <ItemTemplate>
                      <tr>
                        <td width="31%" bgcolor="#FFFFCC" class="style4 style1 style2"><%# Eval("ForwardOrderRef")%> </td>
                        <td width="16%" bgcolor="#FFFFCC" class="style1"><div align="right"><span class="style4 style1 style2"><%# Eval("ExternalReference")%></span></div></td>
                        <td width="33%" bgcolor="#ECFDEE" class="style1"><div align="right"><span class="style4 style1 style2"><%# Eval("SubOrderType").ToString() != "14" ? Eval("CustomerReference").ToString() : Eval("WarehouseSupplimentByToWarehouseSupplimentID.DefaultLookUpText").ToString()%></span></div></td>
                        <td width="20%" bgcolor="#ECFDEE" class="style1"><div align="right"><span class="style4 style1 style2"><%# getTime(Convert.ToDateTime(Eval("UpatedDate"))) %></span></div></td>
                      </tr>  
                  </ItemTemplate>
                  <FooterTemplate>
                  </table>
                  </FooterTemplate>
                </asp:Repeater>
                </td>
                </tr>
            
             <tr>
             <td colspan="2">
                <br />
             </td>
           </tr>
           <tr>
              <td colspan="2">  
                                   
                <asp:Repeater ID="rptStockCount" runat="server" >              
                  <HeaderTemplate>
                    <table width="100%"   border="1" cellpadding="5" cellspacing="5" rules="none">                     
                      <tr>
                        <td colspan="4" bgcolor="#F0F0F0" class="style1"  style="cursor:pointer;" ><div align="center"><span class="style2 style1"><strong >STOCK COUNT FOR NEXT 7 DAYS</strong></span></div></td>                                            
                      </tr> 
                      <tr>
                        <td width="31%" bgcolor="#FFFFCC" class="style4 style1 style2" style="text-decoration:underline">PRODUCT:</td>
                        <td width="16%" bgcolor="#FFFFCC" class="style1"><div align="right"><span class="style4 style1 style2" style="text-decoration:underline">
                         Cycle Count Days:
                        </span></div></td>
                        <td width="33%" bgcolor="#ECFDEE" class="style1"><div  align="right"><span class="style4 style1 style2" style="text-decoration:underline">LAST COUNT DATE:</span></div></td>
                        <td width="20%" bgcolor="#ECFDEE" class="style1"><div align="right"><span class="style4 style1 style2" style="text-decoration:underline">NEXT COUNT DATE</span></div></td>
                      </tr>
                 </HeaderTemplate>
                 <ItemTemplate>
                      <tr>
                        <td width="31%" bgcolor="#FFFFCC" class="style4 style1 style2"><%# Eval("DefaultLookUpText").ToString() + " (" + Eval("ProductID").ToString() + ")" %>  </td>
                        <td width="16%" bgcolor="#FFFFCC" class="style1"><div align="right"><span class="style4 style1 style2"><%# Eval("CycleCountDays")%></span></div></td>
                        <td width="33%" bgcolor="#ECFDEE" class="style1"><div align="right"><span class="style4 style1 style2"><%# Eval("LastCountDate", "{0:d}")%></span></div></td>
                        <td width="20%" bgcolor="#ECFDEE" class="style1"><div align="right"><span class="style4 style1 style2"><%# Convert.ToDateTime(Eval("LastCountDate")).AddDays(Convert.ToDouble(Eval("CycleCountDays"))).ToString("d") %></span></div></td>
                      </tr>  
                  </ItemTemplate>
                  <FooterTemplate>
                  </table>
                  </FooterTemplate>
                </asp:Repeater>
                </td>
                </tr>
           </table>     
           <script language="javascript" >
               function ShowHide() {
                   if (document.getElementById("tblAWB").style.display == "")
                       document.getElementById("tblAWB").style.display = "none";
                   else
                       document.getElementById("tblAWB").style.display = "";
               }
           </script>    
        </div>
    </template>
    </form>
</body>
</html>
