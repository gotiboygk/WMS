<%@ Page Language="C#" MasterPageFile="~/Template.master" EnableEventValidation="false" Async="true"
    AutoEventWireup="true" CodeFile="StockiestIncomingN.aspx.cs" Inherits="QI.UI.Admin.Admin_Incoming_Putway" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" runat="Server">
    <div class="Section">
        Incoming</div>
    <p>
    </p>
    <p>
    </p>
        <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
    <asp:GridView ID="gvwOrderLine" runat="server" DataKeyNames="OrderLineID" AutoGenerateColumns="False"
        BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" OnRowCreated="gvwOrderLine_RowCreated" AllowPaging="true" PageSize="2"
        OnRowCommand="gvwOrderLine_RowCommand" OnDataBound="gvwOrderLine_DataBound" OnRowDataBound="gvwOrderLine_RowDataBound" OnPageIndexChanging="gvwOrderLine_PageIndexChanging">
        <RowStyle Height="50px" />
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
            <asp:TemplateField>
                <ItemTemplate>
                    <a class="PopInventory" href="<%# ViewShip1(Eval("OrderLineID").ToString()) %>">Barcode</a>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="TransNo">
                <ItemTemplate>
                    <%# Eval("OrderHeaderByOrderHeaderID.QNDBOrderNo")%>
                </ItemTemplate>
            </asp:TemplateField>
            
           
            <asp:TemplateField HeaderText="PO No">
                <ItemTemplate>
                    <asp:Label ID="lblPONo" runat="server" Text='<%# GetOrderPOData(1,Eval("OrderHeaderByOrderHeaderID.QNDBOrderNo"),Eval("ProductSupplimentByProductSupplimentID.ProductId"),Eval("SubQuantity")) %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Item No">
                <ItemTemplate>
                    <asp:Label ID="lblItemsNo" runat="server" Text='<%# GetOrderPOData(2,Eval("OrderHeaderByOrderHeaderID.QNDBOrderNo"),Eval("ProductSupplimentByProductSupplimentID.ProductId"),Eval("SubQuantity")) %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            
            <asp:TemplateField HeaderText="Product" SortExpression="ProductSupplimentID">
                <ItemTemplate>
                    <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("ProductSupplimentID") %>');">
                        <%#Eval("ProductSupplimentByProductSupplimentID.DefaultLookUpText")%>
                    </a>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Product Code">
                <ItemTemplate>
                    <%#Eval("ProductSupplimentByProductSupplimentID.ProductId")%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Qty" SortExpression="Quantity">
                <ItemTemplate>
                    <%# Eval("Quantity") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Sub Product" SortExpression="SubProductSupplimentID">
                <ItemTemplate>
                    <a class="PopInventory" href="javascript:parent.GetInventoryPopup('<%# Eval("SubProductSupplimentID") %>');">
                        <%#Eval("ProductSupplimentBySubProductSupplimentID.DefaultLookUpText")%>
                    </a>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Sub prod Qty <br>-------<br /> Putaway Qty" SortExpression="Quantity">
                <ItemStyle HorizontalAlign="center" />
                <ItemTemplate>
                    <%# Eval("SubQuantity") %>
                    <br />
                    -------<br />
                    <%# Eval("PutAwayQuantity") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Qty to Putaway" ItemStyle-HorizontalAlign="Center">
                <ItemTemplate>
                    <asp:HiddenField ID="hdnQty" Value='<%# String.Format("{0}", Convert.ToInt32(Eval("SubQuantity")) - Convert.ToInt32(Eval("PutAwayQuantity"))) %>'
                        runat="server" />
                    <asp:HiddenField ID="hdnUOMCount" Value='<%# Eval("ProductSupplimentBySubProductSupplimentID.ProductUOMList.Count") %>'
                        runat="server" />
                    <asp:HiddenField ID="hdnReceiveQty" Value='<%# Eval("SubQuantity") %>' runat="server" />
                    <asp:HiddenField ID="hdnDefaultUOM" Value='<%# Eval("ProductSupplimentBySubProductSupplimentID.StorageUOM") %>'
                        runat="server" />
                    <%# Eval("SubQuantity") %>
                    <table style="display: none;" cellpadding="0" cellspacing="0" border="0" width="100%">
                        <asp:Repeater ID="rptUOM" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <%# Eval("DefaultLookUpText")%>
                                        (<%# Eval("UpdatedBy") %>)
                                    </td>
                                    <td align="right">
                                        <asp:TextBox ID="txtQuantity" onblur="calculate(this.id);" ReadOnly="true" Columns="6"
                                            Rows="1" TextMode="SingleLine" MaxLength="10" CssClass="xTextBox" runat="server" />
                                        <asp:HiddenField ID="hdnFactor" Value='<%# Eval("UpdatedBy") %>' runat="server" />
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </table>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Storage Type<br>-------<br>Location">
                <ItemTemplate>
                    <asp:UpdatePanel ID="updPanelLoc" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div>
                                <asp:DropDownList ID="ddlStorageType" DataSourceID="objStorageTypeList" DataTextField="DataText"
                                    DataValueField="DataValue" AutoPostBack="True" EnableViewState="true" runat="server"
                                    CssClass="xTextBox" OnSelectedIndexChanged="ddlStorageType_SelectedIndexChanged"
                                    AppendDataBoundItems="true">
                                    <asp:ListItem Value="">Select Here</asp:ListItem>
                                </asp:DropDownList>
                                <br />
                                <asp:DropDownList ID="ddlLocation" Visible="false" DataTextField="DataText"
                                    DataValueField="DataValue" AutoPostBack="False" EnableViewState="true" runat="server"
                                    CssClass="xTextBox" AppendDataBoundItems="true">
                                    <asp:ListItem Value="">Auto Location</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    
                    <ajaxToolkit:UpdatePanelAnimationExtender ID="updPnlExtender1" runat="server" TargetControlID="updPanelLoc">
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
                    
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Stock Type">
                <ItemTemplate>
                    <asp:UpdatePanel ID="updPanel" RenderMode="Inline" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:DropDownList runat="server" ID="ddlStockType" DataSourceID="objStockTypeList"
                                DataTextField="DataText" DataValueField="DataValue" AutoPostBack="True"
                                EnableViewState="true" CssClass="xTextBox" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlStockType_SelectedIndexChanged">
                                <asp:ListItem Value="">Select Here</asp:ListItem>
                            </asp:DropDownList>
                            <br />
                            <asp:DropDownList ID="ddlSubStockType" Visible="false" DataTextField="DataText"
                                DataValueField="DataValue" EnableViewState="true" runat="server" CssClass="xTextBox">
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    
                    <ajaxToolkit:UpdatePanelAnimationExtender ID="updPnlExtender2" runat="server" TargetControlID="updPanel">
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
                    
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Batch No">
                <ItemTemplate>
                    <asp:TextBox ID="txtBatchNo" Text='<%# Eval("BatchNo") %>' MaxLength="30" Width="60px"
                        CssClass="xTextBox" runat="server"></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Lot No">
                <ItemTemplate>
                    <asp:TextBox ID="txtLotNo" Text='<%# Eval("LotNo") %>' MaxLength="30" Width="60px"
                        CssClass="xTextBox" runat="server"></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Username">
                <ItemTemplate>
                    <%# GetUserName(Eval("UpdatedBy")) %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Date">
                <ItemTemplate>
                    <%# Eval("UpdatedDate") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Expiry Date">
                <ItemTemplate>
                    <asp:TextBox ID="txtExpiryDate" runat="server" Columns="10" CssClass="xTextBox" />
                    <asp:Image ID="imgOrderDate" runat="server" ImageUrl="~/Images/Global/DatePicker.gif" />
                    <ajaxToolkit:CalendarExtender ID="calOrderDate" EnabledOnClient="true" EnableViewState="false"
                        CssClass="MyCalendar" runat="server" TargetControlID="txtExpiryDate" PopupButtonID="imgOrderDate" />
                    <asp:RegularExpressionValidator ID="revOrderDate" EnableClientScript="true" SetFocusOnError="true"
                        ValidationExpression=".{1,20}$" ControlToValidate="txtExpiryDate" Display="None"
                        ErrorMessage=" Field is greater than 20 characters" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrevOrderDate" TargetControlID="revOrderDate"
                        HighlightCssClass="xError" />
                    <asp:CompareValidator ID="cvOrderDate" EnableClientScript="true" SetFocusOnError="true"
                        Display="None" ControlToValidate="txtExpiryDate" Operator="DataTypeCheck" Type="Date"
                        ErrorMessage=" Please enter a valid Date datatype" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vcvOrderDate" TargetControlID="cvOrderDate"
                        HighlightCssClass="xError" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
        <EmptyDataTemplate>
            <strong>No Incoming Orders to show.</strong>
        </EmptyDataTemplate>
    </asp:GridView>
    
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnPutaway" />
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
     
    <asp:ObjectDataSource ID="objLocationList" runat="server" SelectMethod="GetLocationsStatusWithSpace"
        TypeName="QI.BLL.WMS.Location">
        <SelectParameters>
            <asp:Parameter Name="status" Type="String" DefaultValue="Active" />
            <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplID" Type="Int64" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <br />
    
    <div id="divNonprint">
        <asp:Button ID="btnPutaway" Font-Bold="true" ToolTip="Proceed Put way" Text="Proceed Put Away"
            CssClass="xTextBox" runat="server" OnClick="btnPutaway_Click" />&nbsp;
        <asp:Button ID="btnPrint" ToolTip="Putaway list" Text="View Putaway List" CssClass="xTextBox"
            runat="server" />&nbsp;
        <asp:Button ID="btnPutawayLMID" ToolTip="Putaway LMID" Text="View Putaway LMID" CssClass="xTextBox"
            runat="server" />&nbsp;
    </div>
 
    <asp:ObjectDataSource ID="objStockTypeList" runat="server" SelectMethod="GetStockTypeLite"
        TypeName="QI.BLL.WMS.StockTypeLite"></asp:ObjectDataSource>
    <asp:ObjectDataSource ID="objOrderLine" runat="server" SelectMethod="GetPutawayList"
        TypeName="QI.BLL.WMS.OrderLine">
        <SelectParameters>
            <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplimentID" Type="Int64" />
            <asp:QueryStringParameter Name="orderHeaderID" QueryStringField="vikatakavi" Type="Int64" />
        </SelectParameters>
    </asp:ObjectDataSource>
    <asp:ObjectDataSource ID="objStorageTypeList" runat="server" SelectMethod="GetStorageTypeLite"
        TypeName="QI.BLL.WMS.StorageTypeLite"></asp:ObjectDataSource>

    <script language="javascript" type="text/javascript">

function PrintBarcode(src)
  {
    //parent.GetParentModelPopup1("Print Barcode","<iframe src='Incoming/SplitOrder.aspx?&vikatakavi=" + src + "' width='100%' height='500px' title='PO received details' ></iframe>"); 
    window.open("../Reports/PrintLMID1.aspx?vikatakavi=" + src, src, "height=window.availHeight, width=220px,scrollbars=yes, toolbar=no,location=no, resizable=0");
    
  } 
  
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
 function CheckSpace(src)
 {
 }
 
 function CheckSpace1(src)
 {
    var gcntrl = "ctl00_MainContent_gvwOrderLine_" + src + "_";
     
    var qty =0;
    var lspace=0;
    var pspace =0;
    
    if(document.getElementById(gcntrl+"txtQuantity").value != "")
      qty = document.getElementById(gcntrl+"txtQuantity").value;
      
    if(document.getElementById(gcntrl+"hdnSpaceRequired").value != "")
      pspace = document.getElementById(gcntrl+"hdnSpaceRequired").value;
      
   if(document.getElementById(gcntrl+"ddlLocation").value != "")
   {
      lspace = document.getElementById(gcntrl+"ddlLocation").value;
      
      lspaceArr = lspace.split("$");
      if(lspaceArr.length ==2)
      {
        if( parseFloat(qty) * parseFloat(pspace) > parseFloat(lspaceArr[1]))
        {
          //document.getElementById(gcntrl+"ddlLocation").value ="";
          alert("You have insufficient space at selected location.");
        }
      }
   }
   else
   {
     document.getElementById(gcntrl+"ddlLocation").value ="";
   }
    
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

    <asp:GridView ID="GridView1" runat="server">
    </asp:GridView>
</asp:Content>
