<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SessionAlert.aspx.cs" Inherits="Default2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
<link href="Includes/Styles/StyleSheet.css" rel="stylesheet" type="text/css" />
    <title>Session Alert</title>
    <script language="javascript" type="text/javascript">

        function GetSessionAlert() {
            parent.isSelfclose = true;
            setTimeout("parent.SelfClose();", 45000);
            setTimeout("displayTime()", 1000);
        }


        var timeinMin = 45;
        function displayTime() {
            timeinMin = timeinMin - 1;
            if (timeinMin > -1) {
                if (timeinMin > 0)
                    setTimeout("displayTime()", 1000);
                document.getElementById("timeCounter").innerHTML = timeinMin;
            }
        }

        window.onload = function() { CheckPopParent(); }

        function CheckPopParent() {
            if (parent.length == 0) {
                document.getElementById("divContent").style.display = "none";
                window.location.href = '<%= BaseUrl()  %>';
            }
            else
                GetSessionAlert();
        } 
    </script>
</head>
<body>
    <form id="form1" runat="server">
     <div id="divContent">
     <font size="2px">&nbsp;&nbsp;
     <br />
&nbsp;&nbsp;&nbsp;  Your session will end after <span id="timeCounter" style="color:Red;width:30px;font-size:medium;"></span>&nbsp; seconds.</font>  
        <br />
        <font size="1.5px">&nbsp;&nbsp;
     <br />
&nbsp;&nbsp;&nbsp;&nbsp;   Note: If you don't take any action, system will be logged off automatically..</font>
        <br /><br />
         &nbsp;&nbsp;&nbsp;&nbsp;
         <asp:Button runat="server" ID="btnContinue"  CssClass="xTextBox"    
         Text="Continue" onclick="btnContinue_Click"  />&nbsp;
         <input id="btnSignoff"  onclick="javascript:parent.__doPostBack('lnkLogout','');"  class="xTextBox"  type="button"  value="Signout" />
        </div>
    </form>
</body>
</html>
