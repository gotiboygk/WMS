<%@ Page Language="C#" MasterPageFile="~/Template.master" AutoEventWireup="true" CodeFile="LineRemarks.aspx.cs" Inherits="QI.UI.Admin.Admin_LineRemarks" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="ContentMain" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="Section">Remarks</div> 
    <asp:TextBox ID="txtRemarks"  Width="200px" Height="150px" runat="server"></asp:TextBox>
    <p></p>
    <asp:Button CssClass="xTextBox" ID="btnSave" OnClientClick="javascript:saveRemarks();return false;" runat="server" Text="Save" />
    <asp:HiddenField ID="hdnCntlid" runat="server" />
    <script language="javascript" type="text/javascript">
     
      
      window.onload = function() { loader(); window.moveTo(300,200); }
      
      function loader() 
       {  
         var src = document.getElementById("ctl00_MainContent_hdnCntlid").value;
         document.getElementById("ctl00_MainContent_txtRemarks").value = window.opener.document.getElementById(src).value;         
       }
       
       function saveRemarks() 
       {  
           var src = document.getElementById("ctl00_MainContent_hdnCntlid").value;
          window.opener.document.getElementById(src).value = document.getElementById("ctl00_MainContent_txtRemarks").value; 
          window.close();
       }
    </script>
    
</asp:Content> 