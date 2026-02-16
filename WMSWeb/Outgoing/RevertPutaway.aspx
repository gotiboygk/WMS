<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="RevertPutaway.aspx.cs" Inherits="QI.UI.Admin.Admin_Revert_Putaway" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Reverted Goods Putaway</div>
    <asp:GridView ID="gvwInventory" runat="server" DataKeyNames="LMID" 
          AutoGenerateColumns="False"  AllowPaging="false" 
          AllowSorting="false" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwInventory_RowCreated" 
          OnRowCommand="gvwInventory_RowCommand"
          OnDataBound="gvwInventory_DataBound" 
          onrowdatabound="gvwOrderLine_RowDataBound" >
          <Columns>
             <asp:TemplateField >
               <HeaderTemplate>
                  <input id="chkAll"  onclick="CheckAll(this);" type="checkbox" />
               </HeaderTemplate>
               <ItemStyle HorizontalAlign="Center" />
                <ItemTemplate>
                    <asp:CheckBox  onclick="CheckChanged();" ID="chkCheck" runat="server" />                    
                </ItemTemplate>
            </asp:TemplateField>  
           <asp:TemplateField  HeaderText="S.No" >
                <ItemTemplate>
                   <%#Container.DataItemIndex+1 %>
                </ItemTemplate>
            </asp:TemplateField>
               
            <asp:TemplateField  HeaderText="Product Code" SortExpression="ProductSupplimentID">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductSupplimentID.ProductID")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Inv. Order No." SortExpression="ProductSupplimentID">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Qty" SortExpression="Quantity" >
                <ItemTemplate>
                    <asp:Label ID="lblQuantity" Text='<%# Eval("Quantity") %>' runat="server" ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField> 
          <asp:TemplateField  HeaderText="Putaway Qty"  >
            <ItemTemplate>
             <asp:HiddenField ID="hdnQty" Value='<%# String.Format("{0}", Convert.ToInt32(Eval("Quantity"))) %>' runat="server" />
                <asp:HiddenField ID="hdnUOMCount" Value='<%# Eval("ProductSupplimentByProductSupplimentID.ProductUOMList.Count") %>' runat="server" />
                <asp:HiddenField ID="hdnReceiveQty" Value="0" runat="server" />
                <asp:HiddenField ID="hdnDefaultUOM" Value='<%# Eval("ProductSupplimentByProductSupplimentID.StorageUOM") %>' runat="server" />
              <table cellpadding="0" cellspacing="0" border="0" width="100%">       
                 <asp:Repeater ID="rptUOM" runat="server" >
                   <ItemTemplate>
                       <tr>
                          <td>
                             <%# Eval("DefaultLookUpText")%> (<%# Eval("UpdatedBy") %>)
                          </td>
                          <td align="right">
                             <asp:TextBox id="txtQuantity" onblur="calculate(this.id);" ReadOnly="false" Columns="6" Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server"/>  
                              <asp:HiddenField ID="hdnFactor" Value='<%# Eval("UpdatedBy") %>' runat="server" />
                          </td>
                        </tr>      
                   </ItemTemplate>
                 </asp:Repeater>
             </table>  
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Picked From">
             <ItemTemplate>
                <%# Eval("LocationByLocationID.DefaultLookUpText ")%> 
             </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Storage Type<br>-------<br>Location">
             <ItemTemplate>
                <asp:UpdatePanel ID="updPanelLoc" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                  <ContentTemplate>
                    <div>
                     <asp:DropDownList ID = "ddlStorageType"
                                  DataSourceID="objStorageTypeList"
                                  DataTextField="DefaultLookUpText"
                                  DataValueField="StorageTypeID"
                                  AutoPostBack="True"
                                  EnableViewState="true"
                                  runat="server"
                                  CssClass="xTextBox"
                                  OnSelectedIndexChanged="ddlStorageType_SelectedIndexChanged"
                                  AppendDataBoundItems="true" >
                                  <asp:ListItem Value="">Select Here</asp:ListItem>
                    </asp:DropDownList> <br />
                    <asp:DropDownList ID = "ddlLocation" Visible="false"
                                  DataTextField="DefaultLookUpTextWithSpace"
                                  DataValueField="LocationID"
                                  AutoPostBack="False"
                                  EnableViewState="true"
                                  runat="server"
                                  CssClass="xTextBox"
                                  AppendDataBoundItems="true" >
                                  <asp:ListItem Value="">Auto Location</asp:ListItem>
                </asp:DropDownList> 
                   </div>
                  </ContentTemplate>
                </asp:UpdatePanel>
             </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Stock Type">
             <ItemTemplate>
                 <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                  <ContentTemplate>
                    <asp:DropDownList runat="server" ID="ddlStockType" 
                                  DataSourceID="objStockTypeList"
                                  DataTextField="DefaultLookUpText"
                                  DataValueField="StockTypeId"
                                  AutoPostBack="True"
                                  EnableViewState="true"
                                  CssClass="xTextBox"
                                  AppendDataBoundItems="true"
                    OnSelectedIndexChanged="ddlStockType_SelectedIndexChanged">
                    <asp:ListItem Value="">Select Here</asp:ListItem>
                    </asp:DropDownList> <br />
                    <asp:DropDownList ID="ddlSubStockType" Visible="false"
                                  DataTextField="DefaultLookUpText"
                                  DataValueField="StockTypeId"
                                  EnableViewState="true"
                                  runat="server"
                                  CssClass="xTextBox">
                    </asp:DropDownList>
                  </ContentTemplate>
                 </asp:UpdatePanel>
             </ItemTemplate>
            </asp:TemplateField>                        
            <asp:TemplateField  HeaderText="Batch No">
            <ItemTemplate>
                <asp:TextBox ID="txtBatchNo" Text='<%# Eval("BatchNo") %>' MaxLength="30" Width="50px"  CssClass="xTextBox" runat="server"></asp:TextBox>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Lot No">
            <ItemTemplate>
                <asp:TextBox ID="txtLotNo"   Text='<%# Eval("LotNo") %>' MaxLength="30" Width="50px"  CssClass="xTextBox" runat="server"></asp:TextBox>
            </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Expiry Date" >
             <ItemTemplate>
                   <asp:TextBox ID="txtExpiryDate"   Text='<%# Eval("ExpiryDate","{0:d}") %>' runat="server" Columns="10" CssClass="xTextBox" /> 
                     <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                     <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false" 
                     CssClass="MyCalendar" runat="server" TargetControlID="txtExpiryDate" PopupButtonID="imgOrderDate" /> 
                     <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true" 
                     ValidationExpression=".{1,20}$" ControlToValidate="txtExpiryDate" Display="None" 
                     ErrorMessage=" Field is greater than 20 characters" runat="server" /> 
                     <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate" 
                     HighlightCssClass="xError" /> 
                     <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true" Display="None" 
                     ControlToValidate="txtExpiryDate" Operator="DataTypeCheck" Type="Date"
                      ErrorMessage=" Please enter a valid Date datatype" runat="server" /> 
                      <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate" 
                      HighlightCssClass="xError" />
             </ItemTemplate>
            </asp:TemplateField>
          </Columns>
          <EmptyDataTemplate><strong>No Unpacked Goods to show.</strong></EmptyDataTemplate>
      </asp:GridView>
      
       <asp:ObjectDataSource ID="objStorageTypeList" runat="server" 
        SelectMethod="GetStorageTypes"
        TypeName="QI.BLL.WMS.StorageType"></asp:ObjectDataSource>
        
        <asp:ObjectDataSource ID="objStockTypeList" runat="server" 
    SelectMethod="GetStockTypes"
    TypeName="QI.BLL.WMS.StockType"></asp:ObjectDataSource> 
      
 <br />
 <asp:Button ID="btnPutaway"  ToolTip="Putaway"  Text="Putaway" CssClass="xTextBox" runat="server" onclick="btnPutaway_Click" />  
  

<script language="javascript" type="text/javascript">

function CheckAll( checkAllBox )                     
 {                             
 //var frm = document.forms['aspnetForm'];         
 var ChkState=checkAllBox.checked;

 for(i=0;i< theForm.length;i++)                               
 {                                                                
        e=theForm.elements[i];                                 
       if(e.type=='checkbox' && e.name.indexOf('chkCheck') != -1)
           e.checked= ChkState ;     
                           
  }
                                                             
 }  
 
 function CheckChanged()                                
{                                                                
// var frm = document.forms['aspnetForm'];                             
  var boolAllChecked;                                         
  boolAllChecked=true;
                                   
  for(i=0;i< theForm.length;i++)                               
  {                                                               
   e=theForm.elements[i];                                        
  if ( e.type=='checkbox' && e.name.indexOf('chkCheck') != -1 )
     if(e.checked== false)                               
      {                                                            
        boolAllChecked=false;                              
        break;                                                  
    }                                                            
 }                                                                 

     if( boolAllChecked==false) 
      {     
        document.getElementById("chkAll").checked= false ;                                       
      }
     else 
      {                                                       
        document.getElementById("chkAll").checked= true; 
        
      }                                                      
 }
 
 function printme()
 {
   document.getElementById("divNonprint").style.display="none";
   window.print();
   document.getElementById("divNonprint").style.display="inline";
   return false;
 }
 
 
 
  function calculate(src)
      {
      
      var tempCntlSrc = src.split("rptUOM");
      var count = document.getElementById(tempCntlSrc[0] + "hdnUOMCount").value;
      var pendingQty = document.getElementById(tempCntlSrc[0] + "hdnQty").value;
      
      
         var eventRaiser =1;         
         var Qty = 0;
         var factor =1;
         var factor1 =1;
         var factor2 =1;
         var factor3 =1;
         
         for(var k=0; k<parseInt(count); k++)
         {
           if(src == tempCntlSrc[0] + "rptUOM_ctl0" + k + "_txtQuantity")
            {
              eventRaiser = k;
              Qty = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl0" + k + "_txtQuantity").value;
              k = parseInt(count);
            }
         }
         
                 
        if(isNaN(Qty))
         {
           document.getElementById(src).value="0";
           calculate(src);
           //document.getElementById(src).focus();
         } 
         else if(Qty=="")
         {
           document.getElementById(src).value="0";
           calculate(src);
           //document.getElementById(src).focus();
         }       
         else
         {
            if(Qty=="")
             Qty =0;
           document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value =0;
           if(parseInt(count) == 1)
             {
              if(parseInt(pendingQty)<parseInt(Qty))
              {                 
                 alert("You can not putaway more than " + pendingQty + " Unit/s.");
                 document.getElementById(src).focus();
              }
              else
              {
                document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
              }
                 //factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;          
             }
                        
             if(parseInt(count) == 2)
             {         
               factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;
               factor1 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_hdnFactor").value; 
               
               var qty1 =0;
               var qty2 =0;
               var qty3 =0;
               var qty4 =0;
               
               if(parseInt(eventRaiser)==0)
               {
                  if(parseInt(factor1) * parseInt(Qty) > parseInt(pendingQty))
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = pendingQty;
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(factor1) * parseInt(pendingQty);
                    alert("You can not putaway more than " + pendingQty + " Unit/s.");
                    document.getElementById(src).focus();
                    
                  }
                  else
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(factor1) *  parseInt(Qty);
                    document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(factor1) *  parseInt(Qty);
                  }
               }
               else
               {
                  if(parseInt(Qty) > parseInt(pendingQty))
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor1));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = pendingQty;
                    alert("You can not putaway more than " + pendingQty + " Unit/s.");
                    document.getElementById(src).focus();
                  }
                  else
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty)/parseInt(factor1));;
                    document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
                  }
               }                                               
             }
            
             if(parseInt(count) == 3)
             {
                factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;
                factor1 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_hdnFactor").value;           
                factor2 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_hdnFactor").value;
                
                if(parseInt(eventRaiser)==0)
                {
                  if(parseInt(factor2) * parseInt(factor1) * parseInt(Qty) > parseInt(pendingQty))
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor1) * parseInt(factor2)));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor2));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = pendingQty;
                    alert("You can not putaway more than " + pendingQty + " Unit/s.");
                    document.getElementById(src).focus();
                    
                  }
                  else
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2));
                    document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2));
                  }
               }
               else if(parseInt(eventRaiser)==1)
               {
                  if(parseInt(factor2) * parseInt(Qty) > parseInt(pendingQty))
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor1) * parseInt(factor2)));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor2));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = pendingQty;
                    alert("You can not putaway more than " + pendingQty + " Unit/s.");
                    document.getElementById(src).focus();                    
                  }
                  else
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty)/parseInt(factor1));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor2));
                    document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor2));
                  }
               }
               else
               {
                  if(parseInt(Qty) > parseInt(pendingQty))
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor1) * parseInt(factor2)));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor2));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = pendingQty;
                    alert("You can not putaway more than " + pendingQty + " Unit/s.");
                    document.getElementById(src).focus();
                    
                  }
                  else
                  {
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty)/(parseInt(factor1) * parseInt(factor2)));
                    document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty)/parseInt(factor2));
                    document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
                  }
               }
               
              }
             
             if(parseInt(count) == 4)
             {
                factor = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_hdnFactor").value;
                factor1 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_hdnFactor").value;           
                factor2 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_hdnFactor").value;
                factor3 = document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_hdnFactor").value;
                
                    if(parseInt(eventRaiser)==0)
                    {
                      if(parseInt(factor3) * parseInt(factor2) * parseInt(factor1) * parseInt(Qty) > parseInt(pendingQty))
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor1) * parseInt(factor2)* parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor2) * parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                        alert("You can not putaway more than " + pendingQty + " Unit/s.");
                        document.getElementById(src).focus();                        
                      }
                      else
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2) *  parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor1) * parseInt(factor2) *  parseInt(factor3));
                      }
                   }
                   else if(parseInt(eventRaiser)==1)
                    {
                      if( parseInt(factor3) * parseInt(factor2) * parseInt(Qty) > parseInt(pendingQty))
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor1) * parseInt(factor2)* parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor2) * parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                        alert("You can not putaway more than " + pendingQty + " Unit/s.");
                        document.getElementById(src).focus();
                      }
                      else
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty)/parseInt(factor1));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor2));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor2) * parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor2) *  parseInt(factor3));
                      }
                   }
                   else if(parseInt(eventRaiser)==2)
                    {
                      if( parseInt(factor3)* parseInt(Qty) > parseInt(pendingQty))
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor1) * parseInt(factor2)* parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor2) * parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                        alert("You can not putaway more than " + pendingQty + " Unit/s.");
                        document.getElementById(src).focus();
                        
                      }
                      else
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty)/(parseInt(factor2) * parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty)/ parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = parseInt(parseInt(Qty) * parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(parseInt(Qty) * parseInt(factor3));
                      }
                   }
                   else
                   {
                      if(parseInt(Qty) > parseInt(pendingQty))
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor1) * parseInt(factor2)* parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(pendingQty)/(parseInt(factor2) * parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl03_txtQuantity").value = pendingQty;
                        alert("You can not putaway more than " + pendingQty + " Unit/s.");
                        document.getElementById(src).focus();
                        
                      }
                      else
                      {
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl00_txtQuantity").value = parseInt(parseInt(Qty)/(parseInt(factor1) * parseInt(factor2) * parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl01_txtQuantity").value = parseInt(parseInt(Qty)/(parseInt(factor2) * parseInt(factor3)));
                        document.getElementById(tempCntlSrc[0] + "rptUOM_ctl02_txtQuantity").value = parseInt(parseInt(pendingQty)/parseInt(factor3));
                        document.getElementById(tempCntlSrc[0] + "hdnReceiveQty").value = parseInt(Qty);
                      }
                   }
             }    
            
         }
         
                
      } 
 </script>

</asp:Content>