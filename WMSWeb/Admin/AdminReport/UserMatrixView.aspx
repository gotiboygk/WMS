<%@ Page Title="" Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="UserMatrixView.aspx.cs" Inherits="Admin_AdminReport_UserMatrixView" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
        
     <script language="javascript" type="text/javascript">

        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(beginRequestHandler)
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler)
        
    function flipflop(src) {
        document.getElementById('<%= ddlUserID.ClientID %>').value = src;
        document.getElementById('<%= ddlUser.ClientID %>').value = src;
    }
    </script>        
        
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
            &nbsp; Exclude IT department?
        <asp:DropDownList ID="ddlExcludeIT" runat="server">
            <asp:ListItem Value="1">Yes</asp:ListItem>
            <asp:ListItem Value="0">No</asp:ListItem>
        </asp:DropDownList>
            &nbsp;
             
            Status:&nbsp;<asp:DropDownList ID="ddlStatus" runat="server">
            <asp:ListItem Value="Active">Active</asp:ListItem>
            <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
        </asp:DropDownList>
            &nbsp;
             
        
            &nbsp;&nbsp; 
        

            &nbsp; 
        

            <br />
            <br />
&nbsp; 
            <br />
&nbsp; Username:
        <asp:DropDownList ID="ddlUserID" runat="server" 
                DataTextField="UserName"
                DataValueField="UserID" onchange="flipflop(this.value);">
        </asp:DropDownList>
        &nbsp; FullName:
        <asp:DropDownList ID="ddlUser" runat="server" 
                DataTextField="DefaultLookUpText"
                DataValueField="UserID" 
                onchange="flipflop(this.value);">
        </asp:DropDownList>
&nbsp; Module:
        <asp:DropDownList ID="ddlModule" runat="server"
                DataTextField="DefaultLookUpText"
                DataValueField="ModuleID">
        </asp:DropDownList>
&nbsp; 
            <br />
            <br />
&nbsp; DepartmentID:
        <asp:DropDownList ID="ddlDepartmentID" runat="server"
                DataTextField="DepartmentID"
                DataValueField="DepartmentID">
        </asp:DropDownList>
        &nbsp; Warehouse:
        <asp:DropDownList ID="ddlWarehouse" runat="server"
                DataTextField="DefaultLookUpText"
                DataValueField="WarehouseSupplID" AutoPostBack="True">
        </asp:DropDownList>
        &nbsp;&nbsp;<br />
        

            <br />
        

            &nbsp;&nbsp;<asp:Button id="btnSearch" Text="Search" CausesValidation="False" CssClass="xTextBox"
      runat="server" onclick="btnSearch_Click" 
        meta:resourcekey="btnExportResource1" />
        

            &nbsp; <asp:Button id="btnReset" Text="Reset" CausesValidation="False" CssClass="xTextBox"
      runat="server" onclick="btnReset_Click" 
        meta:resourcekey="btnExportResource1" />
        

            &nbsp; <asp:Button id="btnExport" Text="Export to Excel" CausesValidation="False" CssClass="xTextBox"
      runat="server" onclick="btnExport_Click" 
        meta:resourcekey="btnExportResource1" />
        

            <br />
            <br />
            
 <asp:UpdatePanel ID="updPanelGrid" RenderMode="Inline" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    
    <asp:Label ID="lblTotalRecords" runat="server" ForeColor="Black" Font-Bold="true"></asp:Label>
    
    <asp:GridView ID="gvwUserMatrix" runat="server" AllowPaging="True" 
        AutoGenerateColumns="False" BorderWidth="0px" CellPadding="3" CellSpacing="1" 
        CssClass="grid-view" ondatabound="gvwUserMatrix_DataBound" 
        onrowcommand="gvwUserMatrix_RowCommand" 
        onrowcreated="gvwUserMatrix_RowCreated"
        meta:resourcekey="gvwOSListResource1" 
        onpageindexchanging="gvwUserMatrix_PageIndexChanging"
        PagerSettings-Mode="NumericFirstLast" onsorting="gvwUserMatrix_Sorting" 
            AllowSorting="True">
        <PagerSettings Mode="NumericFirstLast" />
        <Columns>
            <asp:TemplateField HeaderText="No">
                 <ItemTemplate>
                     <strong><%# Container.DataItemIndex +1 %> </strong>
                 </ItemTemplate>
             </asp:TemplateField>
            <asp:TemplateField HeaderText="UserName" meta:resourcekey="TemplateFieldResource2" SortExpression="UserName">
                <ItemTemplate>
                    <asp:Label ID="lblUserName" runat="server" Text='<%# Eval("UserName") %>' meta:resourcekey="lblUserNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="FullName" meta:resourcekey="TemplateFieldResource3" SortExpression="FullName">
                <ItemTemplate>
                    <asp:Label ID="lblFullName" runat="server" Text='<%# Eval("FullName") %>' meta:resourcekey="lblFullNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="ModuleName" meta:resourcekey="TemplateFieldResource5" SortExpression="ModuleName">
                <ItemTemplate>
                    <asp:Label ID="lblModuleName" runat="server" Text='<%# Eval("ModuleName") %>' meta:resourcekey="lblModuleNameResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="DepartmentID" meta:resourcekey="TemplateFieldResource6" SortExpression="DepartmentID">
                <ItemTemplate>
                    <asp:Label ID="lblDepartmentID" runat="server" Text='<%# Eval("DepartmentID") %>' meta:resourcekey="lblDepartmentIDResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Warehouse" meta:resourcekey="TemplateFieldResource7" SortExpression="Warehouse">
                <ItemTemplate>
                    <asp:Label ID="lblWarehouse" runat="server" Text='<%# Eval("Warehouse") %>' meta:resourcekey="lblWarehouseResource1"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Status" meta:resourcekey="TemplateFieldResource8" SortExpression="Status">
                <ItemTemplate>
                    <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Status") %>' meta:resourcekey="lblStatusResource1"></asp:Label>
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

