<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="LocationBarcode.aspx.cs" Inherits="QI.UI.Admin.Reports_Location_barcode" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section1">Location Barcodes</div>
<div id="nonePrint">
<asp:DropDownList ID = "ddlLocationFrom"
                      DataTextField="DefaultLookUpText"
                      DataValueField="LocationID"
                      AutoPostBack="False"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="">From Location</asp:ListItem>
    </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="lseLocationLocationIDList" runat="server" 
     TargetControlID="ddlLocationFrom" /> 
     <asp:RequiredFieldValidator ID="rfvFrom" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="ddlLocationFrom" Display="None"
                     ErrorMessage=" Select Starting Location" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvFrom" 
                    TargetControlID="rfvFrom" HighlightCssClass="xError" /> 
                    
     <asp:DropDownList ID = "ddlLocationTo"
                      DataTextField="DefaultLookUpText"
                      DataValueField="LocationID"
                      AutoPostBack="False"
                      EnableViewState="true"
                      runat="server"
                      CssClass="xTextBox"
                      AppendDataBoundItems="true" >
                      <asp:ListItem Value="">To Location</asp:ListItem>
    </asp:DropDownList> <ajaxToolkit:ListSearchExtender ID="ListSearchExtender1" runat="server" 
     TargetControlID="ddlLocationTo" /> 
      <asp:RequiredFieldValidator ID="rfvTo" EnableClientScript="true" SetFocusOnError="true" 
                    ControlToValidate="ddlLocationTo" Display="None"
                     ErrorMessage=" Select End Location" runat="server" />
                    <ajaxToolkit:ValidatorCalloutExtender runat="server" ID="vrfvTo" 
                    TargetControlID="rfvTo" HighlightCssClass="xError" /> 
         &nbsp;
     <asp:Button id="btnGenerate" Text="Generate Barcodes" CausesValidation="true" CssClass="xTextBox" runat="server" ToolTip="Generate Barcodes" onclick="btnGenerate_Click" /> 
     
     <asp:Button id="btnPrint" Text="Print Barcodes"  OnClientClick="javascript:return printit();"  CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Print Barcodes" /> 
    
     <asp:ObjectDataSource ID="objLocationList" runat="server" 
    SelectMethod="GetLocationsWarehouseID"
    TypeName="QI.BLL.WMS.Location">
    <SelectParameters>
      <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplID" Type="Int64" />
    </SelectParameters>
    </asp:ObjectDataSource>    
</div>
   <div id="divPrint">
       <asp:GridView ID="gvwLocation" runat="server" DataKeyNames="LocationID" 
          AutoGenerateColumns="False" ShowHeader="false" AllowPaging="False" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwLocation_RowCreated"  >
          <Columns>
          <asp:TemplateField>
              <ItemTemplate>
                <%# Eval("DefaultLookUpText")%>
              </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
              <ItemTemplate>
                <asp:Image  ID="imgBarcode1" Width="150" Height="100" ImageUrl='<%# @"~/BarcodeFetch.ashx?vikatakavi=" + Eval("Barcode").ToString() %>' runat="server" />
              </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
              <ItemTemplate>
                <asp:Image  ID="imgBarcode2" Width="200" Height="150" ImageUrl='<%# @"~/BarcodeFetch.ashx?vikatakavi=" + Eval("Barcode").ToString() %>' runat="server" />
              </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
              <ItemTemplate>
                <asp:Image  ID="imgBarcode3" Width="250" Height="200" ImageUrl='<%# @"~/BarcodeFetch.ashx?vikatakavi=" + Eval("Barcode").ToString() %>' runat="server" />
              </ItemTemplate>
            </asp:TemplateField>
          </Columns>
       </asp:GridView>
   </div>
   <script language="javascript" type="text/javascript">
   function printit()
   {
     document.getElementById("nonePrint").style.display="none";
     window.print();
     document.getElementById("nonePrint").style.display="inline";
     return false;
   }
   </script>
</asp:Content>