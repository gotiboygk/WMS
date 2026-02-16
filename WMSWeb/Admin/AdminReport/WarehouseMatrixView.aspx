<%@ Page Title="" Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="WarehouseMatrixView.aspx.cs" Inherits="Admin_AdminReport_WarehouseMatrixView" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
        <div id="divNonprint">
        <br />
        <br />
                <br />
&nbsp; Item per Page:                     
                  <asp:DropDownList ID="ddlItemsPerPage" runat="server" CssClass="xTextBox" 
                        AutoPostBack="True" 
                        onselectedindexchanged="ddlItemsPerPage_SelectedIndexChanged" >
                   <asp:ListItem Value="100">100</asp:ListItem>
                   <asp:ListItem Value="200">200</asp:ListItem>
                      <asp:ListItem>300</asp:ListItem>
                      <asp:ListItem>400</asp:ListItem>
                      <asp:ListItem>500</asp:ListItem>
                  </asp:DropDownList>               
            &nbsp;&nbsp;&nbsp; 
             
        
            &nbsp;<br />
            <br />
&nbsp; Country:
        <asp:DropDownList ID="ddlCountry" runat="server" 
                DataTextField="CountryName"
                DataValueField="CountryCode">
        </asp:DropDownList>
            &nbsp; Product Category:
        <asp:DropDownList ID="ddlProductCategory" runat="server"
                DataTextField="CategoryDesc"
                DataValueField="CategoryID">
        </asp:DropDownList>
&nbsp;&nbsp;<br />
&nbsp;
            <br />
&nbsp; Warehouse:
        

            &nbsp;<asp:DropDownList ID="ddlWarehouse" runat="server"
                DataTextField="DefaultLookUpText"
                DataValueField="WarehouseSupplID">
        </asp:DropDownList>
        &nbsp;
 
        
            <br />
            <br />
            &nbsp; 
             
        <asp:Button id="btnSearch" Text="Search" CausesValidation="False" CssClass="xTextBox"
      runat="server" onclick="btnSearch_Click" 
        meta:resourcekey="btnExportResource1" />
        

            &nbsp; <asp:Button id="btnReset" Text="Reset" CausesValidation="False" CssClass="xTextBox"
      runat="server" onclick="btnReset_Click" 
        meta:resourcekey="btnExportResource1" />
        

            &nbsp;
 
        <asp:Button id="btnExport" Text="Export to Excel" CausesValidation="False" CssClass="xTextBox"
      runat="server" onclick="btnExport_Click" 
        meta:resourcekey="btnExportResource1" />
        

            <br />
            <br />
<asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    
    <asp:Label ID="lblTotalRecords" runat="server" ForeColor="Black" Font-Bold="true"></asp:Label>
    
        <br />
    
    <asp:GridView ID="gvwWarehouseMatrix" runat="server" AllowPaging="True" 
        AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
        CssClass="grid-view" ondatabound="gvwWarehouseMatrix_DataBound" 
        onrowcommand="gvwWarehouseMatrix_RowCommand" 
        onrowcreated="gvwWarehouseMatrix_RowCreated"
        meta:resourcekey="gvwOSListResource1" 
        onpageindexchanging="gvwWarehouseMatrix_PageIndexChanging"
        PagerSettings-Mode="NumericFirstLast" 
            onrowdatabound="gvwWarehouseMatrix_RowDataBound" 
            onsorting="gvwWarehouseMatrix_Sorting" AllowSorting="True">
        <PagerSettings Mode="NumericFirstLast" />
        <Columns>
             <asp:TemplateField HeaderText="No">
                 <ItemTemplate>
                     <strong><%# Container.DataItemIndex +1 %> </strong>
                 </ItemTemplate>
             </asp:TemplateField>
            <asp:TemplateField HeaderText="CountryCode" meta:resourcekey="TemplateFieldResource2" SortExpression="CountryCode" Visible="False">
                <ItemTemplate>
                    <asp:Label ID="lblCountryCode" runat="server" Text='<%# Eval("CountryCode") %>' meta:resourcekey="lblCountryCodeResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="CountryName" meta:resourcekey="TemplateFieldResource3" SortExpression="CountryName">
                <ItemTemplate>
                    <asp:Label ID="lblCountryName" runat="server" Text='<%# Eval("CountryName") %>' meta:resourcekey="lblCountryNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Warehouse" meta:resourcekey="TemplateFieldResource6" SortExpression="Warehouse">
                <ItemTemplate>
                    <asp:Label ID="lblWarehouse" runat="server" Text='<%# Eval("Warehouse") %>' meta:resourcekey="lblWarehouseResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="CategoryID" Visible="False">
                 <ItemTemplate>
                     <asp:Label ID="lblCategoryID" runat="server" Text='<%# Eval("CategoryID") %>'></asp:Label>
                 </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="CategoryDesc" meta:resourcekey="TemplateFieldResource7" SortExpression="CategoryDesc">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkCategoryDesc" runat="server" Text='<%# Eval("CategoryDesc") %>' meta:resourcekey="lnkCategoryDescResource1"></asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="SectionDesc" meta:resourcekey="TemplateFieldResource8" SortExpression="SectionDesc">
                <ItemTemplate>
                    <asp:Label ID="lblSectionDesc" runat="server" Text='<%# Eval("SectionDesc") %>' meta:resourcekey="lblSectionDescResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>

         <EmptyDataTemplate>
             <strong>No result.</strong>
         </EmptyDataTemplate>
    </asp:GridView>
   </ContentTemplate>  
         <Triggers>
                 <asp:AsyncPostBackTrigger ControlID="btnSearch" />
                 <asp:AsyncPostBackTrigger ControlID="ddlItemsPerPage" />
        </Triggers>    
          
    </asp:UpdatePanel>
    
        <br />
        <br />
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

