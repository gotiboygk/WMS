<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="LocationSpaceStats.aspx.cs" Inherits="QI.UI.Admin.Reports_Location_Space_utils" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
<div class="Section1">Location Space Details</div>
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
     <asp:Button id="btnGenerate" Text="Go" CausesValidation="true" CssClass="xTextBox" runat="server" ToolTip=" Go " onclick="btnGenerate_Click" /> 
     
     <asp:Button id="btnPrint" Text="Print"  OnClientClick="javascript:return printit();"  CausesValidation="false" CssClass="xTextBox" runat="server" ToolTip="Print Barcodes" /> 
    
     <asp:ObjectDataSource ID="objLocationList" runat="server" 
    SelectMethod="GetLocationsWarehouseID"
    TypeName="QI.BLL.WMS.Location">
    <SelectParameters>
      <asp:SessionParameter SessionField="WarehouseID" Name="warehouseSupplID" Type="Int64" />
    </SelectParameters>
    </asp:ObjectDataSource>    
</div>
<br />
   <div id="divPrint">
       <asp:GridView ID="gvwLocation" runat="server" DataKeyNames="LocationID" 
          AutoGenerateColumns="False" ShowHeader="True" AllowPaging="False" 
          AllowSorting="True" BorderWidth="0px" CellPadding="3" CellSpacing="1" CssClass="grid-view" 
          OnRowCreated="gvwLocation_RowCreated"  >
          <Columns>
           <asp:TemplateField  HeaderText="Zone" SortExpression="Zone" >
                <ItemTemplate>
                    <asp:Label ID="lblZone" Text='<%# Eval("Zone") %>' runat="server" ></asp:Label>
                </ItemTemplate>                
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Aisle" SortExpression="Aisle" >
                <ItemTemplate>
                    <asp:Label ID="lblAisle" Text='<%# Eval("Aisle") %>' runat="server" ></asp:Label>
                </ItemTemplate>             
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Bay" SortExpression="Bay" >
                <ItemTemplate>
                    <asp:Label ID="lblBay" Text='<%# Eval("Bay") %>' runat="server" ></asp:Label>
                </ItemTemplate>               
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Level" SortExpression="Level" >
                <ItemTemplate>
                    <asp:Label ID="lblLevel" Text='<%# Eval("Level") %>' runat="server" ></asp:Label>
                </ItemTemplate>            
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Capacity" SortExpression="Capacity" >
                <ItemTemplate>
                    <asp:Label ID="lblCapacity" Text='<%# Eval("Capacity") %>' runat="server" ></asp:Label>
                </ItemTemplate>              
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="UnitOfMeasure (Units)" SortExpression="Units">
                <ItemTemplate>
                    <%#Eval("UnitOfMeasureByUnits.DefaultLookUpText")%>
                </ItemTemplate>              
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Height" SortExpression="Height" >
                <ItemTemplate>
                    <asp:Label ID="lblHeight" Text='<%# Eval("Height") %>' runat="server" ></asp:Label>
                </ItemTemplate>              
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Length" SortExpression="Length" >
                <ItemTemplate>
                    <asp:Label ID="lblLength" Text='<%# Eval("Length") %>' runat="server" ></asp:Label>
                </ItemTemplate>             
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Width" SortExpression="Width" >
                <ItemTemplate>
                    <asp:Label ID="lblWidth" Text='<%# Eval("Width") %>' runat="server" ></asp:Label>
                </ItemTemplate>             
            </asp:TemplateField>          
            <asp:TemplateField  HeaderText="Bay Type" SortExpression="BayType" >
                <ItemTemplate>
                    <asp:Label ID="lblBayType" Text='<%# Eval("BayType") %>' runat="server" ></asp:Label>
                </ItemTemplate>            
            </asp:TemplateField>          
            <asp:TemplateField  HeaderText="Status" SortExpression="Status">
                <ItemTemplate>
                    <%#Eval("AccountStatusByStatus.DefaultLookUpText")%>
                </ItemTemplate>             
            </asp:TemplateField>
            <asp:TemplateField  HeaderText="Storage Type" SortExpression="StorageTypeID">
                <ItemTemplate>
                    <%#Eval("StorageTypeByStorageTypeID.DefaultLookUpText")%>
                </ItemTemplate>        
            </asp:TemplateField>    
            <asp:TemplateField HeaderText="Actual Space">
              <ItemTemplate>
                  <%#Eval("ActualSpace", "{0:f}")%>               
              </ItemTemplate>             
            </asp:TemplateField>  
            <asp:TemplateField HeaderText="Avail Space">
              <ItemTemplate >
                  <%#Eval("AvailSpaceDB", "{0:f}")%>               
              </ItemTemplate>             
            </asp:TemplateField> 
             <asp:TemplateField HeaderText="Used Space">
              <ItemTemplate>
                  <%# String.Format("{0:f}", Convert.ToDecimal(Eval("ActualSpace")) - Convert.ToDecimal(Eval("AvailSpaceDB")))%>               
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