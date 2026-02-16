using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Security.Principal;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Text;
using System.Threading;
using QI;
using QI.BLL.WMS;
using QI.UI.Admin;
using Microsoft.Web.Services3.Security.Tokens;

public partial class _Default : AdminBasePage
{
    bool isProcessed = false;
    protected void Page_Load(object sender, EventArgs e)
    {
        ltlPopmsg.Text = "";
        popwinWelcome.Visible = false;
        string strHTTPHost = HttpContext.Current.Request.ServerVariables["HTTP_HOST"];
        //if (strHTTPHost.IndexOf("globallifestyle.lk") >= 0)
        //    //true for L4 domain
        //    this.ImageLogo.ImageUrl = "images/Login/design_logo.gif";
        //else
        //    this.ImageLogo.ImageUrl = "images/Login/design_01.gif";
        this.ImageLogo.ImageUrl = "images/Login/design_01.gif";
        if (!Page.IsPostBack)
        {


            #region Update Products and warehouse from QNDB
            //commented by raymond chiu on 2010-03-25
            //QI.BLL.Inventory.Product.GetShipmentInfo("3046-EA37-B329-BFF3-6A8C-CD92-3F08-62F7");
            #endregion

            if (Session["user"] != null)
            {
                QI.BLL.WMS.User user = (QI.BLL.WMS.User)Session["user"];
                if (user != null)
                {
                    ltlUser.Text = user.FullName;
                }
            }

            //ProductSuppliment.UpdateProductSupplimentFromQNDB();
            //WarehouseSuppliment.UpdateWarehouseSupplimentFromQNDB();

            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "getPOPunloadlist", String.Format(@"parent.GetParentModelPopup1('Unload List','<iframe src=""Incoming/UnloadList.aspx?vikatakavi={0}"" width=""100%"" height=""500px"" title=""Unload List"" ></iframe>""'); ", Request.QueryString["vikatakavi"].ToString()), true);  
            ddlWarehouses.DataSource = WarehouseSuppliment.GetWarehouseSupplimentsAssigned2User(Convert.ToInt32(Globals.LoggedinUserID()));
            ddlWarehouses.DataBind();
            if (Session["WarehouseID"] != null)
            {
                ListItem lt = ddlWarehouses.Items.FindByValue(Session["WarehouseID"].ToString());
                if (lt != null)
                    lt.Selected = true;
            }

            if (!isProcessed)
            {
                setMenu();
                loadReport();
                isProcessed = true;
            }

            if (Request.QueryString["modatisari"] != null)
            {
                if (Request.QueryString["modatisari"].ToString() == "1")
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "fisrtlogin", @"setTimeout(""alert('Your password saved successfully.');"",100);", true);
            }

        }
        //else
        //{
        //    ddlWarehouses.DataSource = WarehouseSuppliment.GetWarehouseSupplimentsAssigned2User(Convert.ToInt32(Globals.LoggedinUserID()));
        //    ddlWarehouses.DataBind();
        //    if (Session["WarehouseID"] != null)
        //    {
        //        ListItem lt = ddlWarehouses.Items.FindByValue(Session["WarehouseID"].ToString());
        //        if (lt != null)
        //            lt.Selected = true;
        //    }

        //}
        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "reconn key", KeepAlive(), false);
        ltlLiveScript.Text = KeepAlive();
    }

    private void loadReport()
    {
        // calling child pages to fill the Dash board
        string templateOutput1 = Globals.PageOutputAsString("Page1.aspx");
        if (String.IsNullOrEmpty(templateOutput1))
            templateOutput1 = "";
        int i = templateOutput1.IndexOf("<template>");
        int j = templateOutput1.IndexOf("</template>");
        if (i != -1 && j != -1)
            ltlContent1.Text = templateOutput1.Substring(i, j - i).Replace("<template>", "");

        string alerttitle = string.Empty;
        string alertmsg = string.Empty;
        int ht = 100;

        if (Session["StockAlertRaise"] != null)
        {

            alerttitle = "Stock";
            alertmsg = "Above listed products fall below the buffer Level<br> Please take an action for Replenishment.";
        }

        Session["StockAlertRaise"] = null;

        //Replenishment
        if (Session["ReplenishStockAlertRaise"] != null)
        {
            if (String.IsNullOrEmpty(alerttitle))
                alerttitle = "Replenishment";
            else
            {
                alerttitle += "/Replenishment";
                ht += 100;
            }

            if (String.IsNullOrEmpty(alertmsg))
                alertmsg = "You have pending Replenishment requests.<br> Please take an action.";
            else
                alertmsg += @"<br><hr style=""padding:3px;"">You have pending Replenishment requests.<br> Please take an action.";
        }

        Session["ReplenishStockAlertRaise"] = null;

        //Damaged Replenishment
        if (Session["DamageReplenishStockAlertRaise"] != null)
        {
            if (String.IsNullOrEmpty(alerttitle))
                alerttitle = "Damage Replenishment";
            else
            {
                alerttitle += "/Damage Replenishment";
                ht += 100;
            }

            if (String.IsNullOrEmpty(alertmsg))
                alertmsg = "You have pending Damaged Replenishment requests.<br> Please take an action.";
            else
                alertmsg += @"<br><hr style=""padding:3px;"">You have pending Damaged Replenishment requests.<br> Please take an action.";
        }

        Session["DamageReplenishStockAlertRaise"] = null;

        if (!string.IsNullOrEmpty(alertmsg))
        {
            popwinWelcome.Visible = true;
            popwinWelcome.Title = alerttitle;
            popwinWelcome.Message = alertmsg;
            popwinWelcome.Height = ht;
            popwinWelcome.Width = 200;

            if (ScriptMgr1.IsInAsyncPostBack)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "___alert", String.Format(@"
                document.getElementById('popwinWelcome_content').innerHTML='{0}';
                document.getElementById('popwinWelcome_header').innerHTML='{1}';
                popwinWelcomeespopup_ShowPopup(null);
                ", alertmsg, alerttitle), true);
            }

        }
        else
            popwinWelcome.Visible = false;

    }

    protected void btnLoadReport_Click(object sender, EventArgs e)
    {
        loadReport();
    }

    protected void lnkLogout_Click(object sender, EventArgs e)
    {
        if (Session["AuditID"] != null)
        {
            Audit adit = Audit.GetAuditByID(Convert.ToInt64(Session["AuditID"]));
            if (adit != null)
            {
                adit.LogoutTime = QI.Globals.GetDate();
                Audit.UpdateAudit(adit);

            }
        }
        if (User.Identity.IsAuthenticated)
            Cache.Remove("UserRoles" + User.Identity.Name.ToString());

        Session["AuditID"] = null;
        Session.RemoveAll();
        Session.Abandon();
        FormsAuthentication.SignOut();

        Response.Redirect("~/Login.aspx", true);
    }

    protected void ddlWarehouses_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlWarehouses.SelectedValue == "")
        {
            if (Session["WarehouseID"] != null)
                ddlWarehouses.SelectedValue = Session["WarehouseID"].ToString();
        }
        else
        {
            ListItem lt = ddlWarehouses.Items.FindByValue("");
            if (lt != null)
                ddlWarehouses.Items.Remove(lt);

            Session["WarehouseID"] = ddlWarehouses.SelectedValue;
        }

        if (!isProcessed)
        {
            setMenu();
            loadReport();
            isProcessed = true;
        }

    }

    #region Grid events

    protected void gvwOrderHeader_DataBound(object sender, EventArgs e)
    {
        this.GridView_DataBound(sender, e);
    }

    protected void gvwOrderHeader_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        this.GridView_RowCommand(sender, e);
    }

    protected void gvwOrderHeader_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
    {
        this.GridView_RowCreated(sender, e);
    }

    #endregion


    public string KeepAlive()
    {

        int int_MilliSecondsTimeOut = Convert.ToInt32(ConfigurationManager.AppSettings["TimeOutValue"]) * 1000;
        StringBuilder sScript = new StringBuilder();
        sScript.Append("<script type='text/javascript'>");
        //Number Of Reconnects 
        sScript.Append("var count=0;");
        sScript.Append("var alerttime= " + int_MilliSecondsTimeOut.ToString() + " ;");
        sScript.Append("function ContinueSession(){");
        //sScript.Append("refreshme(); ");
        //sScript.Append("var img = new Image(1,1); ");
        sScript.Append("timeinMin = 45; count=0; isSelfclose =  false; ");
        //sScript.Append(@"img.src ='" + this.FullBaseUrl + "Reconnect.aspx';");
        sScript.Append("GetSessionAlertClose();");
        sScript.Append(@"document.getElementById('divSession').innerHTML=''; }");
        sScript.Append("function Reconnect(){");
        sScript.Append("count = count + 1000;document.getElementById('spanTimer').innerHTML=(alerttime-count)/1000;");
        sScript.Append("if (count >= alerttime){");
        sScript.Append("GetSessionAlert();");
        sScript.Append("count = 0;}");
        sScript.Append("}");
        sScript.Append("window.setInterval('Reconnect()',1000); ");
        sScript.Append("</script>");

        return sScript.ToString();
    }

    private void setMenu()
    {
        userauthentication();
        StringBuilder strMenu = new StringBuilder();
        StringBuilder strSubMenu = new StringBuilder();

        bool isAdminFunction = false;

        #region MyRegion
        strMenu.Append(@"<script type=""text/javascript"" language=""JavaScript1.2"">
                         stBM(2,""LTMS"",[1,"""","""",""MenuImages/blank.gif"",0,""left"",""default"",""hand"",1,0,15,-1,-1,""solid"",4,""#5b80cc"",""#5b80cc"","""",""no-repeat"",1,""MenuImages/simple_f.gif"",""MenuImages/simple_uf.gif"",9,9,1,"""","""","""","""",1,0,0,3,""center"",0,3]);
                         stBS(""p0"",[0,1]);
                         'a'  ==  'b'
                         stIT(""p0i0"",[""          Administration"",""#"",""_self"","""","""","""","""",1,26,""bold 8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPbanner1.gif"",""no-repeat"",""bold 8pt 'Arial'"",""#3399FF"",""none"",""transparent"",""MenuImages/XPbanner1.gif"",""no-repeat"",""bold 8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPbanner1.gif"",""no-repeat"",""bold 8pt 'Arial'"",""#3399FF"",""none"",""transparent"",""MenuImages/XPbanner1a.gif"",""no-repeat"",1,0,""left"",""middle"",235,0]);");

        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Alert_Master).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p2i0"",[""Alert Master"",""javascript:Create(\'Alert Master\',\'Admin/AlertType/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Users).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p5i0"",[""Users"",""javascript:Create(\'Users\',\'Admin/Users/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Privileges).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p5i1"",[""Privileges"",""javascript:Create(\'Privileges\',\'Admin/Privileges/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Roles).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p5i2"",[""Roles"",""javascript:Create(\'Roles\',\'Admin/Roles/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Modules).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p5i3"",[""Modules"",""javascript:Create(\'Modules\',\'Admin/Modules/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");


        if (strSubMenu.Length > 0)
        {

            strMenu.Append(@"stBS(""p1"",[],""p0"");
                            stIT(""p1i0"",[""General"",""#"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);
                            stBS(""p2"",[,0],""p0"");");

            strMenu.Append(strSubMenu.ToString());
            strMenu.Append(@"stES();");
            strSubMenu.Remove(0, strSubMenu.Length);
            isAdminFunction = true;
        }

        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Admin_Suppliers).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p2i1"",[""Suppliers"",""javascript:Create(\'Suppliers\',\'Admin/Supplier/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");

        if (strSubMenu.Length > 0)
        {
            strMenu.Append(@"stIT(""p1i1"",[""Vendor Management"",""#"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);
                            stBS(""p2"",[,0],""p0"");");
            strMenu.Append(strSubMenu.ToString());
            strMenu.Append(@"stES();");
            strSubMenu.Remove(0, strSubMenu.Length);
            //isAdminFunction = true;
        }

        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Warehouse_Type).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p3i0"",[""Warehouse Type"",""javascript:Create(\'Warehouse Type\',\'Admin/WarehouseType/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Storage_Type).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p3i1"",[""Storage Type"",""javascript:Create(\'Storage Type\',\'Admin/StorageType/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Storage_Locations).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p3i2"",[""Storage Locations"",""javascript:Create(\'Storage Locations\',\'Admin/Locations/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.New_Warehouse).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p3i3"",[""New Warehouse"",""javascript:Create(\'New Warehouse\',\'Admin/WareHouse/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]); ");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Warehouse_Supplement).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p3i4"",[""Warehouse Supplement"",""javascript:Create(\'Warehouse Supplement\',\'Admin/WarehouseSuppliment/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");


        if (strSubMenu.Length > 0)
        {
            strMenu.Append(@"stIT(""p1i1"",[""Warehouse Management"",""#"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);
                            stBS(""p3"",[,0],""p0"");");
            strMenu.Append(strSubMenu.ToString());
            strMenu.Append(@"stES();");
            strSubMenu.Remove(0, strSubMenu.Length);
            //isAdminFunction = true;
        }

        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Product_Type).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p4i2"",[""Product Type"",""javascript:Create(\'Product Type\',\'Admin/ProductType/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Product_Division).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p4i4"",[""Product Division"",""javascript:Create(\'Product Division\',\'Admin/Category/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Class_of_Goods).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p4i3"",[""Class of Goods"",""javascript:Create(\'Class Of Goods\',\'Admin/ClassOfGoods/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Stock_Type).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p4i7"",[""Stock Type"",""javascript:Create(\'Stock Type\',\'Admin/StockType/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Damage_Code).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p4i8"",[""Damage Code"",""javascript:Create(\'Damage Code\',\'Admin/SubstockType/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Units_of_Measurements).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p4i6"",[""Units of Measurements"",""javascript:Create(\'Units Of Measurements\',\'Admin/UnitOfMeasure/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Bill_of_Material).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p4i5"",[""Bill of Material"",""javascript:Create(\'Bill of Material\',\'Admin/BOM/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Bill_of_Material).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p4i5"",[""Alternative BOM"",""javascript:Create(\'Alternative Bom\',\'Admin/ALTBOM/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");

        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Stock_Level).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p4i9"",[""Stock Level"",""javascript:Create(\'Stock Level\',\'Admin/StockLevel/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.New_Product).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p4i0"",[""New Product"",""javascript:Create(\'New Product\',\'Admin/Product/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Product_Supplement).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p4i1"",[""Product Supplement"",""javascript:Create(\'Product Supplement\',\'Admin/ProductSuppliment/Default.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");

        if (strSubMenu.Length > 0)
        {
            strMenu.Append(@"stIT(""p1i2"",[""Product Management"",""#"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);
                            stBS(""p4"",[,0],""p0"");");
            strMenu.Append(strSubMenu.ToString());
            strMenu.Append(@"stES();");
            strSubMenu.Remove(0, strSubMenu.Length);
            //isAdminFunction = true;
        }

        //EU
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.EU_STG_Log).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p4i2"",[""SOMS To Third-Party Tracking"",""javascript:Create(\'SOMS To Third-Party Tracking\',\'Admin/EUTracking/SOMSToGout_Tracking.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.EU_GTS_Log).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p4i2"",[""Third-Party To SOMS Tracking"",""javascript:Create(\'Third-Party To SOMS Tracking\',\'Admin/EUTracking/GoutToSOMS_Tracking.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (strSubMenu.Length > 0)
        {
            strMenu.Append(@"stIT(""p1i2"",[""EU Localization Tracking"",""#"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);
                            stBS(""p4"",[,0],""p0"");");
            strMenu.Append(strSubMenu.ToString());
            strMenu.Append(@"stES();");
            strSubMenu.Remove(0, strSubMenu.Length);
            //isAdminFunction = true;
        }

        //END EU

        //Start - Stock Take Warehouse
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.ReleaseSLOC).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p5i1"",[""Release Warehouse"",""javascript:Create(\'Release Warehouse\',\'Admin/StockTakeSLOC/ReleaseSLOC.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");

        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.FreezeSLOC).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p5i1"",[""Freeze Warehouse"",""javascript:Create(\'Freeze Warehouse\',\'Admin/StockTakeSLOC/FreezeSLOC.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
       
        if (strSubMenu.Length > 0)
        {
            strMenu.Append(@"stIT(""p1i2"",[""Stock Take Warehouse"",""#"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);
                            stBS(""p5"",[,0],""p0"");");
            strMenu.Append(strSubMenu.ToString());
            strMenu.Append(@"stES();");
            strSubMenu.Remove(0, strSubMenu.Length);
            //isAdminFunction = true;
        }

        //End - Stock Take Warehouse

        //Start - Admin Report
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.UserMatrixReport).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p5i1"",[""User Matrix"",""javascript:Create(\'User Matrix Report\',\'Admin/AdminReport/UserMatrixView.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.WarehouseMatrixReport).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p5i1"",[""Warehouse Matrix"",""javascript:Create(\'Warehouse Matrix Report\',\'Admin/AdminReport/WarehouseMatrixView.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.ProductMatrixReport).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p5i1"",[""Product Matrix"",""javascript:Create(\'Product Matrix Report\',\'Admin/AdminReport/ProductMatrixView.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.CountryMatrix).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p5i1"",[""Country Matrix"",""javascript:Create(\'Country Matrix\',\'Admin/AdminReport/CountryMatrix.aspx\')"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);");

        if (strSubMenu.Length > 0)
        {
            strMenu.Append(@"stIT(""p1i2"",[""Admin Report"",""#"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);
                            stBS(""p5"",[,0],""p0"");");
            strMenu.Append(strSubMenu.ToString());
            strMenu.Append(@"stES();");
            strSubMenu.Remove(0, strSubMenu.Length);
            //isAdminFunction = true;
        }
        //End - Admin Report
        

        if (isAdminFunction)
        {
            strMenu.Append(@"stES();");
        }
        #endregion

        #region Inventory Module
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Stock_Count).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p6i0"",[""Stock Count"",""javascript:Create('Stock Count','Inventory/Default.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i1"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Stock_Relocation).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p6i1"",[""Stock Relocation"",""javascript:Create('Stock Relocation','Inventory/ReAllocation.aspx');""],""p0i1"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Stock_Movement).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p6i2"",[""Stock Movement"",""javascript:Create('Stock Movement','Inventory/StockMovement.aspx');""],""p0i1"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.WMS_Stock_Movement).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p6i3"",[""WMS Stock Movement"",""javascript:Create('WMS Stock Movement','Inventory/WMSStockMovement.aspx');""],""p0i1"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Current_Stock).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p6i4"",[""Current Stock"",""javascript:Create('Current Stock','Inventory/ProductStats.aspx');""],""p0i1"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.CurrentStockNew).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p6i4"",[""Current Stock"",""javascript:Create('Current Stock','Inventory/CurrentStockReportN.aspx');""],""p0i1"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Current_Stock).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p6i5"",[""F/C Current Stock"",""javascript:Create('F/C Current Stock','Inventory/FinishedProductStatsN.aspx');""],""p0i1"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.UpdateStockType).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p6i6"",[""Update Stocktype"",""javascript:Create('Update Stocktype','Inventory/ChangeStockType.aspx');""],""p0i1"");");

        strMenu.Append(@"stIT(""p0i1"",["""","""",""_self"","""","""","""","""",20,6,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"","""",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"","""",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"","""",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"","""",""repeat-y"",1,0,""left"",""middle"",0,0]);
                         stIT(""p0i2"",[""          Inventory"",""#"",,,,"""","""",2,26,""bold 8pt 'Arial'"",""#000000"",,,""MenuImages/XPbanner2_log.gif"",""no-repeat"",""bold 8pt 'Arial'"",""#3399FF"",,,""MenuImages/XPbanner2_log.gif"",""no-repeat"",""bold 8pt 'Arial'"",,,,""MenuImages/XPbanner2.gif"",""no-repeat"",""bold 8pt 'Arial'"",""#3399FF"",""none"",,""MenuImages/XPbanner2a.gif"",""no-repeat""],""p0i1"");
                         stBS(""p6"",[,0],""p0"");");
        if (strSubMenu.Length > 0)
        {
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
        }
        strMenu.Append(@"stES();");
        #endregion

        #region Incomming
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Create_PO).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i0"",[""Create PO"",""javascript:Create('Create PO','Incoming/WMSPO.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Amend_PO).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i0"",[""Edit PO"",""javascript:Create('Edit PO','Incoming/WMSPOEdit.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Search_PO).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i1"",[""Search PO"",""javascript:Create('Search PO','Incoming/POfromWS.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Unloaded_PO).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i3"",[""Unloaded"",""javascript:Create('Unloaded','Incoming/ReceiveGoods.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Search_ReturnPO).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i2"",[""Return PO"",""javascript:Create('Return PO','Incoming/POReturnList.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Return_Shipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p7i2"",[""Return Shipment"",""javascript:Create('Return Shipment','Incoming/ShipmentReturn.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Return_ShipmentN).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i2"",[""Return Shipment"",""javascript:Create('Return Shipment','Incoming/ReturnShipment.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Return_ShipmentN).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i2"",[""Return Shipment_Bulk"",""javascript:Create('Return Shipment_Bulk','Incoming/BulkReturnShipment.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.LostInTransit).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i2"",[""Lost In Transit"",""javascript:Create('Lost In Transit','Incoming/LostInTransit.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Stockiest_Repoffice_Incoming).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i4"",[""Transferred Stock"",""javascript:Create('Transferred Stock','Incoming/StockiestIncomingN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Stock_Receive_WO_Refs).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i5"",[""Stock Receive WO Refs"",""javascript:Create('Stock Receive WO Refs.','Incoming/StockReceiveWORefs.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");
        strMenu.Append(@"stIT(""p0i3"",[],""p0i1"");
                        stIT(""p0i4"",[""          Incoming"","""",,,,"""","""",,,,,,,""MenuImages/XPbanner2_logout.gif"",,,,,,""MenuImages/XPbanner2_logout.gif""],""p0i2"");
                        stBS(""p7"",[,0],""p0i1"");");
        if (strSubMenu.Length > 0)
        {
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
        }
        strMenu.Append(@"stES();");
        #endregion

        #region SubContract PO
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.SubContractPO_New).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i0"",[""SubContract New PO"",""javascript:Create('Sub Contract New PO','Incoming/SubContractNewPO.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.SubContractPO_Edit).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i0"",[""SubContract Edit PO"",""javascript:Create('Sub Contract Edit PO','Incoming/SubContractEditPO.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");

        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.SubContractPO_Issue).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i0"",[""SubContract PO Issue"",""javascript:Create('Sub Contract PO Issue','Incoming/SubContractPOIssue.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.SubContractPO_Receive).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i0"",[""SubContract PO Receive"",""javascript:Create('Sub Contract PO Receive','Incoming/SubContractPOReceiveN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");

        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.SubContractPO_Cancel).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p7i0"",[""SubContract PO Cancel"",""javascript:Create('Sub Contract PO Cancel','Incoming/SubContractPOCancel.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i3"");");

        strMenu.Append(@"stIT(""p0i3"",[],""p0i1"");
                        stIT(""p0i4"",[""         SubContract PO"","""",,,,"""","""",,,,,,,""MenuImages/XPbanner2_logout.gif"",,,,,,""MenuImages/XPbanner2_logout.gif""],""p0i2"");
                        stBS(""p7"",[,0],""p0i1"");");
        if (strSubMenu.Length > 0)
        {
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
        }
        strMenu.Append(@"stES();");
        #endregion

        #region Quality Control
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.QC_Picking).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p12i1"",[""QC Picking"",""javascript:Create('QC Picking','Incoming/QCChecklistN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i12"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.QC_Putaway).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p12i2"",[""QC Putaway"",""javascript:Create('QC Putaway','Incoming/PutawayN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i12"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.QC_Picklist).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p12i3"",[""QC Picklist"",""javascript:GetQCList();"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i12"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Cancel_GoodsReceive).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p12i4"",[""Cancel Goods Receive"",""javascript:Create('Cancel Goods Receive','Incoming/CancelGoodsReceive.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i12"");");

        strMenu.Append(@"stIT(""p0i12"",[],""p0i1"");
                        stIT(""p0i13"",[""          Quality Control"","""",,,,"""","""",,,,,,,""MenuImages/XPbanner2_logout.gif"",,,,,,""MenuImages/XPbanner2_logout.gif""],""p0i2"");
                        stBS(""p12"",[,0],""p0i1"");");

        if (strSubMenu.Length > 0)
        {
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
        }
        strMenu.Append(@"stES();");
        #endregion

        #region  Outgoing

        strMenu.Append(@"stIT(""p0i5"",[],""p0i1"");
                        stIT(""p0i6"",[""          Outgoing"","""",,,,"""","""",,,,,,,""MenuImages/XPbanner2_logout.gif"",,,,,,""MenuImages/XPbanner2_logout.gif""],""p0i2"");
                        stBS(""p8"",[,0],""p0i1"");");

        //Outgoing - SO - AWB Process
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.SOAWBNewShipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i1"",[""New Shipments"",""javascript:Create('New Shipments','Outgoing/SOlistN.aspx?vikatakavi=1002');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.SOAWBUpdateAWB).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i4"",[""Update AWB"",""javascript:Create('Update AWB','Outgoing/ShipmentAWBN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.SOAWBPicking).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i5"",[""Picking"",""javascript:Create('Picking','Outgoing/PickPackedShipmentsN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.SOAWBConfirm).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i3"",[""Confirm Shipment"",""javascript:Create('Confirm Shipment','Outgoing/ConfirmShipmentN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");


        if (strSubMenu.Length > 0)
        {
            strMenu.Append(@"
                            stIT(""p1i0"",[""AWB Process"",""#"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);
                            stBS(""p2"",[,0],""p0"");");
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
            strMenu.Append(@"stES();");
        }


        //Outgoing - SO - ShipNo Process
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.New_Shipments).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p9i1"",[""New Shipments"",""javascript:Create('New Shipments','Outgoing/SOlistN.aspx?vikatakavi=1001');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Packing).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p9i2"",[""Packing"",""javascript:Create('Packing','Outgoing/PackingN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Update_AWB).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p9i4"",[""Update AWB"",""javascript:Create('Update AWB','Outgoing/ShipmentAWBN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Confirm_Shipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p9i3"",[""Confirm Shipment"",""javascript:Create('Confirm Shipment','Outgoing/ConfirmShipmentN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");


        if (strSubMenu.Length > 0)
        {
            strMenu.Append(@"stIT(""p9i0"",[""ShipNo Process"",""#"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);
                                          stBS(""p10"",[,0],""p0"");");
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
            strMenu.Append(@"stES();");
        }

        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Unpack).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i11"",[""Unpack Shipment"",""javascript:Create('Unpack Shipment','Outgoing/UnPackShipmentN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Unpack_Putaway).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i13"",[""Unpack Putaway"",""javascript:Create('Unpack Putaway','Outgoing/UnpackPutawayN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Courier_Template).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i5"",[""Courier Template"",""javascript:Create('Courier Template','Outgoing/CourierTemplateN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Re_Shipments).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i6"",[""Re-Shipments"",""javascript:Create('Re-Shipments','Outgoing/ReShipmentN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Re_Shipments).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i6"",[""Re-Shipments_Bulk"",""javascript:Create('Re-Shipments_Bulk','Outgoing/BulkReshipment.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Re_Shipments).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i7"",[""Update Remarks"",""javascript:Create('Update Remarks','Outgoing/ShipmentAmendN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Stock_Scrapping).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i14"",[""Stock Scrapping"",""javascript:Create('Stock Scrapping','Outgoing/StockScrappingN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.AWBBatchUpload).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i14"",[""AWB Batch Upload"",""javascript:Create('AWB Batch Upload','Outgoing/ShipmentAWBBatchUpload.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        ////if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Invoice).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        ////    strSubMenu.Append(@"stIT(""p8i7"",[""Invoice"",""javascript:Create('Invoice','Outgoing/InvoiceMenu.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        ////if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.DO_Print).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        ////    strSubMenu.Append(@"stIT(""p8i8"",[""DO Print"",""javascript:Create('DO Print','Outgoing/DOMenu.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        ////if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.SO_Picklist).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        ////    strSubMenu.Append(@"stIT(""p8i9"",[""SO Picklist"",""javascript:GetSOPickingList();"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.PODBatchUpload).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i14"",[""POD Batch Upload"",""javascript:Create('POD Batch Upload','Outgoing/ShipmentPODBatchUpload.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");      
        

        if (strSubMenu.Length > 0)
        {
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
        }


        strMenu.Append(@"stES();");


        #endregion

        #region Stock Transfer
        strMenu.Append(@"stIT(""p0i5"",[],""p0i1"");
                        stIT(""p0i6"",[""          Stock Transfer"","""",,,,"""","""",,,,,,,""MenuImages/XPbanner2_logout.gif"",,,,,,""MenuImages/XPbanner2_logout.gif""],""p0i2"");
                        stBS(""p8"",[,0],""p0i1"");");


        // Stock Transfer - AWB Process
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.STAWBNewShipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i1"",[""New Shipments"",""javascript:Create('ST New Shipments','Outgoing/STSearchPickPackV.aspx?vikatakavi=2002');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.STAWBUpdateAWB).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i4"",[""Update AWB"",""javascript:Create('ST Update AWB','Outgoing/STShipmentAWBN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.STAWBPicking).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i5"",[""Picking"",""javascript:Create('ST Picking','Outgoing/STPickPackedShipmentsN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.STAWBConfirm).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i3"",[""Confirm Shipment"",""javascript:Create('ST Confirm Shipment','Outgoing/STConfirmShipmentN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");


        if (strSubMenu.Length > 0)
        {
            strMenu.Append(@"
                            stIT(""p1i0"",[""AWB Process"",""#"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);
                            stBS(""p2"",[,0],""p0"");");
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
            strMenu.Append(@"stES();");
        }


        //Outgoing - ST - ShipNo Process
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.ST_New_Shipments).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p9i1"",[""New Shipments"",""javascript:Create('ST New Shipments','Outgoing/STSearchPickPackV.aspx?vikatakavi=2001');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.ST_Packing).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p9i2"",[""Packing"",""javascript:Create('ST Packing','Outgoing/STPackingN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.ST_Update_AWB).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p9i4"",[""Update AWB"",""javascript:Create('ST Update AWB','Outgoing/STShipmentAWBN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.ST_Confirm_Shipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p9i3"",[""Confirm Shipment"",""javascript:Create('ST Confirm Shipment','Outgoing/STConfirmShipmentN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");


        if (strSubMenu.Length > 0)
        {
            strMenu.Append(@"stIT(""p9i0"",[""ShipNo Process"",""#"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);
                                          stBS(""p10"",[,0],""p0"");");
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
            strMenu.Append(@"stES();");
        }

        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.RevertShipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p9i12"",[""Unpack"",""javascript:Create('Stock Transfer Unpack','Outgoing/RevertShipmentN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Reverted_Putaway).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p9i14"",[""Putaway"",""javascript:Create('Stock Transfer Putaway','Outgoing/RevertPutawayN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");


        if (strSubMenu.Length > 0)
        {
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
        }

        strMenu.Append(@"stES();");

        #endregion

        #region Original Outgoing Menu before split
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.New_Shipments).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p9i1"",[""New Shipments"",""javascript:Create('New Shipments','Outgoing/SOlist.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Packing).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p9i2"",[""Packing"",""javascript:Create('Packing','Outgoing/Packing.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Courier_Template).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p9i5"",[""Courier Template"",""javascript:Create('Courier Template','Outgoing/CourierTemplate.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Update_AWB).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p9i4"",[""Update AWB"",""javascript:Create('Update AWB','Outgoing/ShipmentAWB.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.PickPackedShipments).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p9i10"",[""Pick Packed Shipment"",""javascript:Create('Pick Packed Shipment','Outgoing/PickPackedShipments.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.PickPackedShipments).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p9i11"",[""Unpack Shipment"",""javascript:Create('Unpack Shipment','Outgoing/UnPackShipment.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.PickPackedShipments).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p9i12"",[""Revert Stock Transfer"",""javascript:Create('Revert Stock Transfer','Outgoing/RevertShipment.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Confirm_Shipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p9i3"",[""Confirm Shipment"",""javascript:Create('Confirm Shipment','Outgoing/ConfirmShipment.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Re_Shipments).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p9i6"",[""Re-Shipments"",""javascript:Create('Re-Shipments','Outgoing/ReShipment.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.PickPackedShipments).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p9i13"",[""Unpacked Stock Putaway"",""javascript:Create('Unpacked Stock Putaway','Outgoing/UnpackPutaway.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.PickPackedShipments).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p9i14"",[""Reverted Stock Putaway"",""javascript:Create('Reverted Stock Putaway','Outgoing/RevertPutaway.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Invoice).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p9i7"",[""Invoice"",""javascript:Create('Invoice','Outgoing/Invoice.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.DO_Print).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p9i8"",[""DO Print"",""javascript:Create('DO Print','Outgoing/DeliveryOrder.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.SO_Picklist).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p9i9"",[""SO Picklist"",""javascript:GetSOPickingList();"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");


        #endregion

        #region Documents

        strMenu.Append(@"stIT(""p0i11"",[],""p0i1"");
                        stIT(""p0i14"",[""          Documents"","""",,,,"""","""",,,,,,,""MenuImages/XPbanner2_logout.gif"",,,,,,""MenuImages/XPbanner2_logout.gif""],""p0i2"");
                        stBS(""p16"",[,0],""p0i1"");");

        //Start - GLL
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.CreateGLLTemplate).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p13i2"",[""Create GLL Template"",""javascript:Create('Create GLL Template','Reports/CreateGLLTemplate.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.ViewGLLTemplate).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p13i2"",[""View GLL Template"",""javascript:Create('View GLL Template','Reports/ViewGLLTemplate.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");


        if (strSubMenu.Length > 0)
        {
            strMenu.Append(@"stIT(""p1i2"",[""GLL Document"",""#"",""_self"","""","""",""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,""8pt 'Arial'"",""#FFFFFF"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""none"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",""8pt 'Arial'"",""#000000"",""underline"",""transparent"",""MenuImages/XPline.gif"",""repeat-y"",1,0,""left"",""middle"",0,0]);
                            stBS(""p5"",[,0],""p0"");");
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
            strMenu.Append(@"stES();");
            //isAdminFunction = true;
        }
        //End - GLL

        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Invoice).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p13i0"",[""Invoice"",""javascript:Create('Invoice','Outgoing/InvoiceMenu.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.DO_Print).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p13i2"",[""DO Print"",""javascript:Create('DO Print','Outgoing/DOMenu.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.SO_Picking).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p13i3"",[""SO Picklist"",""javascript:GetSOPickingList();"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");

        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.EU_Invoice).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p13i2"",[""Display Receipt"",""javascript:Create('Display Receipt','Reports/EUInvoice.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i5"");");

           

        if (strSubMenu.Length > 0)
        {
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
        }
        strMenu.Append(@"stES();");
        #endregion

        #region Order Processing
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Create_SO).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p11i0"",[""Create Stock Transfer Order"",""javascript:Create('Create Stock Transfer Order','Outgoing/WMSSON.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.HoldShipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p11i2"",[""Hold Shipment"",""javascript:Create('Hold Shipment','OrderProcessing/HoldShipmentN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.ReleaseShipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p11i3"",[""Release Shipment"",""javascript:Create('Release Shipment','OrderProcessing/ReleaseShipmentN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        //Add by raymond chiu on 2010-Jan-05
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.CancelShipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p11i3"",[""Cancel Shipment"",""javascript:Create('Cancel Shipment','OrderProcessing/CancelShipmentN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.ReplaceShipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p11i4"",[""Replace Shipment"",""javascript:Create('Replace Shipment','OrderProcessing/ReplaceShipmentN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.TransferShipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p11i4"",[""Transfer order SLOC"",""javascript:Create('Transfer order SLOC','OrderProcessing/TransferShipmentN2.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.AdvanceTransferShipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p11i5"",[""Adv. Transfer Shipment"",""javascript:Create('Advance Transfer Shipment','OrderProcessing/AdvanceTransferShipmentN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.AdvanceShipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p11i6"",[""Advance Shipment"",""javascript:Create('Advance Shipment','OrderProcessing/AdvanceShipmentN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");


        strMenu.Append(@"stIT(""p0i10"",[],""p0i1"");
                        stIT(""p0i11"",[""          Order Processing"","""",,,,"""","""",,,,,,,""MenuImages/XPbanner2_logout.gif"",,,,,,""MenuImages/XPbanner2_logout.gif""],""p0i2"");
                        stBS(""p13"",[,0],""p0i1"");");

        if (strSubMenu.Length > 0)
        {
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
        }
        strMenu.Append(@"stES();");
        #endregion

        #region Replenishment
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Replenishment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p12i0"",[""Replenishment"",""javascript:Create('Replenishment','Replenishment/ReplenishmentForm.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.DamageReplenishment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p12i0"",[""Damage Replenishment"",""javascript:Create('Damage Replenishment','Replenishment/DamageReplenishmentForm.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");

        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.ViewIncomingReplenishmentDocs).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p12i0"",[""View Replenishment Docs"",""javascript:Create('View Replenishment Docs','Replenishment/ReplenishmentList.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");

        strMenu.Append(@"stIT(""p0i11"",[],""p0i1"");
                        stIT(""p0i13"",[""          Replenishment"","""",,,,"""","""",,,,,,,""MenuImages/XPbanner2_logout.gif"",,,,,,""MenuImages/XPbanner2_logout.gif""],""p0i2"");
                        stBS(""p15"",[,0],""p0i1"");");

        if (strSubMenu.Length > 0)
        {
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
        }
        strMenu.Append(@"stES();");
        #endregion

        #region RepOffice Processing
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.RepOfficeOutgoingFormAdd).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p12i0"",[""Outgoing Form"",""javascript:Create('Outgoing Form','RepOffice/RepOfficeSearch.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.RepOfficeOutgoingFormAdd).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p12i0"",[""Outgoing Form"",""javascript:Create('Outgoing Form','RepOffice/RepOfficeSearchN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.RepOfficeOutgoingFormAdd).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p12i0"",[""Outgoing Form"",""javascript:Create('Outgoing Form','RepOffice/RepOfficeSearchNBulk.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.RepOfficeOutgoingFormUpdate).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p11i1"",[""Outgoing Form Update"",""javascript:Create('Outgoing Form Update','RepOffice/RepOfficeUpdate.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.RepOfficeOutgoingFormUpdate).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p11i1"",[""Outgoing Form Update"",""javascript:Create('Outgoing Form Update','RepOffice/RepOfficeUpdate.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.RepOfficeOutgoingFormUpdateN).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p11i1"",[""Outgoing Form Update"",""javascript:Create('Outgoing Form Update','RepOffice/RepOfficeUpdateN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.RepOfficeAmend).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p11i2"",[""Rep Office Shipment Handling"",""javascript:Create('Rep Office Shipment Handling','RepOffice/RepOfficeAmendN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.RepOfficeDownloadShipment).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p11i2"",[""Rep Office Download Shipment"",""javascript:Create('Rep Office Download Shipment','Reports/RepOfficeShipmentDownload.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.ViewRepOfficeOutgoing).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p11i2"",[""View RepOffice Outgoing"",""javascript:Create('View RepOffice Outgoing','RepOffice/ViewRepOfficeOutgoing.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");

        strMenu.Append(@"stIT(""p0i11"",[],""p0i1"");
                        stIT(""p0i12"",[""          RepOffice Outgoing"","""",,,,"""","""",,,,,,,""MenuImages/XPbanner2_logout.gif"",,,,,,""MenuImages/XPbanner2_logout.gif""],""p0i2"");
                        stBS(""p14"",[,0],""p0i1"");");

        if (strSubMenu.Length > 0)
        {
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
        }
        strMenu.Append(@"stES();");
        #endregion

        #region Verification
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Verification).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p12i0"",[""Verification Form"",""javascript:Create('Verification Form','Reports/verificationform.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Verification).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p12i0"",[""Verification Form"",""javascript:Create('Verification Form','Reports/VerificationFormNew.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");

        strMenu.Append(@"stIT(""p0i11"",[],""p0i1"");
                        stIT(""p0i13"",[""          Verification"","""",,,,"""","""",,,,,,,""MenuImages/XPbanner2_logout.gif"",,,,,,""MenuImages/XPbanner2_logout.gif""],""p0i2"");
                        stBS(""p15"",[,0],""p0i1"");");

        if (strSubMenu.Length > 0)
        {
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
        }
        strMenu.Append(@"stES();");
        #endregion

        #region Stockist
        //if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.StockiestPickup).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
        //    strSubMenu.Append(@"stIT(""p12i0"",[""Stock Pickup"",""javascript:Create('Stock Pickup','Stockiest/StockiestSearch.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.StockiestPickup).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p12i0"",[""Stock Pickup"",""javascript:Create('Stock Pickup','Stockiest/StockiestSearchNew.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.StockiestPickupBulk).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p12i0"",[""Stock Pickup (Bulk)"",""javascript:Create('Stock Pickup (Bulk)','Stockiest/StockiestSearchBulk.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i10"");");

        strMenu.Append(@"stIT(""p0i11"",[],""p0i1"");
                        stIT(""p0i13"",[""          Stockist"","""",,,,"""","""",,,,,,,""MenuImages/XPbanner2_logout.gif"",,,,,,""MenuImages/XPbanner2_logout.gif""],""p0i2"");
                        stBS(""p15"",[,0],""p0i1"");");

        if (strSubMenu.Length > 0)
        {
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
        }
        strMenu.Append(@"stES();");
        #endregion

        #region Kitting
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Kitting).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i0"",[""Kitting"",""javascript:Create('Kitting','Kitting/Kitting1LevelN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Kitting_Custom).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i1"",[""Kitting (Custom)"",""javascript:Create('Kitting (Custom)','Kitting/KittingExtra.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Kitting_Multi_Level).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i3"",[""Kitting (Multi Level)"",""javascript:Create('Kitting (Multi Level)','Kitting/Kitting.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Putaway_Kitting).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i4"",[""Putaway"",""javascript:Create('Kitting Putaway','Kitting/Putaway.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Un_kitting).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i2"",[""Un-kitting"",""javascript:Create('Un-kitting','Kitting/UnKitting1LevelN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.CustomKit).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i4"",[""Custom Kitting"",""javascript:Create('Custom Kitting','Kitting/CKitting/CKitting.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.CustomUnKit).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i2"",[""Custom un-kitting"",""javascript:Create('Custom Un-Kitting','Kitting/CKitting/CUKitting.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");

        strMenu.Append(@"stIT(""p0i7"",[],""p0i1"");
                        stIT(""p0i8"",[""          Kitting"","""",,,,"""","""",,,,,,,""MenuImages/XPbanner2_logout.gif"",,,,,,""MenuImages/XPbanner2_logout.gif""],""p0i2"");
                        stBS(""p9"",[,0],""p0i1"");");

        if (strSubMenu.Length > 0)
        {
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
        }
        strMenu.Append(@"stES();");
        #endregion

        #region Reports
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.Generic_Reports).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i0"",[""Generic Reports"",""javascript:Create('Generic Reports','Reports/ReportsMenu.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.StockReports).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i0"",[""Stock Reports"",""javascript:Create('Stock Reports','Reports/ReportsStockMenu.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.OperationReports).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i0"",[""Operation Reports"",""javascript:Create('Operation Reports','Reports/ReportsOperationMenu.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.KittingReports).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i0"",[""Kitting Reports"",""javascript:Create('Kitting Reports','Reports/ReportsKittingMenu.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.FinanceReports).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i0"",[""Finance Reports"",""javascript:Create('Finance Reports','Reports/ReportsFinanceMenu.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.AccountReports).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i0"",[""Account Reports"",""javascript:Create('Account Reports','Reports/ReportsAccountMenu.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.OutgoingReports).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i0"",[""Outgoing Reports"",""javascript:Create('Outgoing Reports','Reports/ReportsOutgoingMenu.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.KPI_Reports).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i1"",[""KPI Reports"",""javascript:Create('KPI Reports','Reports/KPIReportsMenu.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.StockistReports).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i1"",[""Stockist Reports"",""javascript:Create('Stockist Reports','Reports/StockistReportsMenu.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.ShipmentViewReports).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i1"",[""Shipment View Reports"",""javascript:Create('Shipment View Reports','Reports/ShipmentViewNewN.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.ShipmentOutstandingWarehouse).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i1"",[""Shipment Outstanding by Warehouse"",""javascript:Create('Shipment Outstanding Warehouse','Reports/wsOutstandingByWarehouse.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.ShipmentStatusCheck).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i1"",[""Shipments Status Check"",""javascript:Create('Shipment Status Check Reports','Reports/wsStatusCheck.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.StockTake).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i1"",[""Stock Take Reports"",""javascript:Create('Stock Take Reports','Reports/StockTake2.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.StockTransactionReport).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i1"",[""SOMS Transaction Report"",""javascript:Create('SOMS Trans Report','Reports/StockTransactionReport.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");

        if (CheckWarehouseForVihaanReport())
        {
            if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.VihaanOSReport).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
                strSubMenu.Append(@"stIT(""p8i1"",[""Vihaan Shipment List"",""javascript:Create('Vihaan Shipment List','Reports/VihaanReport.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");
        }

        if (User.IsInRole(ddlWarehouses.SelectedValue + Convert.ToInt32(Modules.DailyEStorePriceReport).ToString() + Convert.ToInt32(AccessLevel.ReadAccess).ToString()))
            strSubMenu.Append(@"stIT(""p8i1"",[""Daily EStore Price Report"",""javascript:Create('Daily EStore Price Reports','Reports/DailyEStorePrice.aspx');"",,,,""MenuImages/arrow_right_gray.gif"",""MenuImages/arrow_right_gray.gif"",9,9,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif"",,,,,,""MenuImages/XPline.gif""],""p0i7"");");

        strMenu.Append(@"stIT(""p0i10"",[],""p0i1"");
                        stIT(""p0i11"",[""          Reports"","""",,,,"""","""",,,,,,,""MenuImages/XPbanner2_logout.gif"",,,,,,""MenuImages/XPbanner2_logout.gif""],""p0i2"");
                        stBS(""p10"",[,0],""p0i1"");");

        if (strSubMenu.Length > 0)
        {
            strMenu.Append(strSubMenu.ToString());
            strSubMenu.Remove(0, strSubMenu.Length);
        }
        strMenu.Append(@"stES();");
        #endregion


        strMenu.Append(@"stIT(""p0i11"",[],""p0i1"");
                        stIT(""p0i12"",[""          Logout"",""javascript:__doPostBack('lnkLogout','')"",,,,"""","""",,,,,,,""MenuImages/XPbanner2_logout.gif"",,,,,,""MenuImages/XPbanner2_logout.gif""],""p0i2"");
                        stBS(""p11"",[,0],""p0i1"");
                        stES();
                        stES();
                        stEM();                       
                      </script>");

        ltlMenu.Text = strMenu.ToString();
    }

    private void userauthentication()
    {
        QI.BLL.WMS.User user = null;
        if (Session["user"] != null)
            user = (QI.BLL.WMS.User)Session["user"];
        else
            Response.Redirect("Default.aspx");

        if (user != null)
        {
            FormsAuthentication.HashPasswordForStoringInConfigFile(DataEncryption.DecryptString(user.Password), "sha1");
            WarehouseUser wuser = null;

            if (ddlWarehouses.SelectedValue != "")
                wuser = WarehouseUser.GetWarehouseUserByID(Convert.ToInt64(ddlWarehouses.SelectedValue), user.UserID);

            string roleslist = "";
            StringBuilder sb = new StringBuilder();
            sb.Append("#");
            if (wuser != null)
            {
                List<Privilege> privileges = Privilege.GetPrivilegesRoleID((int)wuser.RoleID);
                //foreach (Privilege privilege in privileges)
                //{
                //    string warehousemodule = wuser.WarehouseID.ToString() + ((Modules)privilege.ModuleID).ToString();
                //    if (privilege.ReadAccess)
                //        sb.Append("," + warehousemodule + AccessLevel.ReadAccess.ToString());
                //    if (privilege.WriteAccess)
                //        sb.Append("," + warehousemodule + AccessLevel.WriteAccess.ToString());
                //    if (privilege.DeleteAccess)
                //        sb.Append("," + warehousemodule + AccessLevel.DeleteAccess.ToString());
                //    if (privilege.UpdateAccess)
                //        sb.Append("," + warehousemodule + AccessLevel.UpdateAccess.ToString());
                //}
                foreach (Privilege privilege in privileges)
                {
                    string warehousemodule = wuser.WarehouseID.ToString() + privilege.ModuleID.ToString();
                    if (privilege.ReadAccess)
                        sb.Append("," + warehousemodule + Convert.ToInt32(AccessLevel.ReadAccess).ToString());
                    if (privilege.WriteAccess)
                        sb.Append("," + warehousemodule + Convert.ToInt32(AccessLevel.WriteAccess).ToString());
                    if (privilege.DeleteAccess)
                        sb.Append("," + warehousemodule + Convert.ToInt32(AccessLevel.DeleteAccess).ToString());
                    if (privilege.UpdateAccess)
                        sb.Append("," + warehousemodule + Convert.ToInt32(AccessLevel.UpdateAccess).ToString());
                }

            }

            roleslist = sb.ToString().Replace("#,", "").Replace("#", "");
            //roleslist = "1AdministrationReadAccess,1AdministrationWriteAccess,1AdministrationDeleteAccess,1AdministrationUpdateAccess";

            // Create a new ticket used for authentication
            FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                1, // Ticket version
                user.UserID.ToString(),  //txtuserName.Text, // Username to be associated with this ticket
                DateTime.Now, // Date/time issued
                Globals.GetDate().AddMinutes(60), //DateTime.Now.AddMinutes(Session.Timeout), // Date/time to expire
                false, // "true" for a persistent user cookie (could be a checkbox on form)
                ddlWarehouses.SelectedValue, // User-data  (the roles from the user record)
                FormsAuthentication.FormsCookiePath); // Path cookie is valid for

            string[] roles = roleslist.Split(',');

            // Create a new Generic Principal Instance and assign to Current User
            HttpContext.Current.User = new GenericPrincipal(this.User.Identity, roles);
            Cache["UserRoles" + user.UserID.ToString()] = roles;

            // Hash the cookie for transport over the wire

            string hash = FormsAuthentication.Encrypt(ticket);
            HttpCookie cookie = new HttpCookie(
                FormsAuthentication.FormsCookieName, // Name of auth cookie
                hash); // Hashed ticket

            // Add the cookie to the list for outbound response
            Response.Cookies.Add(cookie);

            // Redirect to requested URL, or homepage if no previous page requested
            /// string returnUrl = Request.QueryString["ReturnUrl"];
            ///if (returnUrl == null) returnUrl = "Default.aspx";

            // Don't call the FormsAuthentication.RedirectFromLoginPage since it could
            // replace the authentication ticket we just added...
            ///Response.Redirect(returnUrl, true);              


        }
    }

    public bool CheckWarehouseForVihaanReport()
    {
        try
        {
            bool isValid = false;

            var wmsService = new QI.BLL.WMS.WMSService();
            wmsService.SetClientCredential(new UsernameToken("6D24-314B-D0E8-5B3F-E6F0-ACF7-7C10-F652", "B8E2-3983-B7C5-4BAE-0C92-68B8-B781-DDF5", PasswordOption.SendPlainText));
            wmsService.SetPolicy("ClientPolicy");
            WMSService.Timeout = 5 * 60 * 1000;

            isValid = wmsService.CheckWarehouseForVihaanReport(Convert.ToInt32(this.CurrentWarehouseID));

            return isValid;
        }
        catch (Exception ex)
        {
            WSTracking.InsertWSTracking(null, null, DateTime.Now, "ERROR", "CheckWarehouseForVihaanReport: " + ex.Message, Globals.LoggedinUserID().Value, ex.StackTrace);
            PopupMsg("Internal Error Occurred");
            return false;
        }
    }


}
