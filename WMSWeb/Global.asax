<%@ Application Language="C#" %>
<%@ Import Namespace="System.Security.Principal" %>
<%@ Import Namespace="QI.BLL.WMS" %>

<script RunAt="server">

    void Application_Start(object sender, EventArgs e)
    {
        // Code that runs on application startup

    }

    void Application_End(object sender, EventArgs e)
    {
        //  Code that runs on application shutdown

    }

    void Application_Error(object sender, EventArgs e)
    {
        // Code that runs when an unhandled error occurs

    }

    void Session_Start(object sender, EventArgs e)
    {
        // Code that runs when a new session is started

    }

    void Session_End(object sender, EventArgs e)
    {
        // Code that runs when a session ends. 
        // Note: The Session_End event is raised only when the sessionstate mode
        // is set to InProc in the Web.config file. If session mode is set to StateServer 
        // or SQLServer, the event is not raised.

        if (Session["AuditID"] != null)
        {
            Audit.UpdateAuditLogOut(Convert.ToInt64(Session["AuditID"]), QI.Globals.GetDate());
        }
    }

    protected void Application_AuthenticateRequest(object sender, EventArgs e)
    {
        if (HttpContext.Current.User != null)
        {
            if (HttpContext.Current.User.Identity.IsAuthenticated)
            {
                if (HttpContext.Current.User.Identity is FormsIdentity)
                {
                    // Get Forms Identity From Current User
                    FormsIdentity id = (FormsIdentity)HttpContext.Current.User.Identity;
                    // Get Forms Ticket From Identity object
                    FormsAuthenticationTicket ticket = id.Ticket;
                    // Retrieve stored user-data (our roles from db)
                    string userData = ticket.UserData;
                    ////// string[] roles = userData.Split(',');
                    string[] roles = new String[] { "" };

                    if (HttpContext.Current.Cache["UserRoles" + HttpContext.Current.User.Identity.Name.ToString()] != null)
                        roles = (string[])HttpContext.Current.Cache["UserRoles" + HttpContext.Current.User.Identity.Name.ToString()];
                    else if (!string.IsNullOrEmpty(userData))
                    {
                        if (QI.Globals.IsNumeric(userData))
                        {
                            WarehouseUser wuser = WarehouseUser.GetWarehouseUserByID(Convert.ToInt64(userData), Convert.ToInt32(HttpContext.Current.User.Identity.Name));

                            StringBuilder sb = new StringBuilder();
                            string roleslist = "";
                            if (wuser != null)
                            {
                                System.Collections.Generic.List<Privilege> privileges = Privilege.GetPrivilegesRoleID((int)wuser.RoleID);

                                foreach (Privilege privilege in privileges)
                                {
                                    string warehousemodule = wuser.WarehouseID.ToString() + privilege.ModuleID.ToString();
                                    if (privilege.ReadAccess)
                                        sb.Append("," + warehousemodule + Convert.ToInt32(QI.AccessLevel.ReadAccess).ToString());
                                    if (privilege.WriteAccess)
                                        sb.Append("," + warehousemodule + Convert.ToInt32(QI.AccessLevel.WriteAccess).ToString());
                                    if (privilege.DeleteAccess)
                                        sb.Append("," + warehousemodule + Convert.ToInt32(QI.AccessLevel.DeleteAccess).ToString());
                                    if (privilege.UpdateAccess)
                                        sb.Append("," + warehousemodule + Convert.ToInt32(QI.AccessLevel.UpdateAccess).ToString());
                                }
                                roleslist = sb.ToString().Replace("#,", "").Replace("#", "");
                                roles = roleslist.Split(',');
                                HttpContext.Current.Cache["UserRoles" + HttpContext.Current.User.Identity.Name.ToString()] = roles;
                            }
                        }
                    }


                    // Create a new Generic Principal Instance and assign to Current User
                    HttpContext.Current.User = new GenericPrincipal(id, roles);
                }
            }
        }
    }


    protected void Application_EndRequest(object sender, EventArgs e)
    {
        //if (Response.Cookies.Count > 0)
        //{
        //    foreach (string s in Response.Cookies.AllKeys)
        //    {
        //        if (s == FormsAuthentication.FormsCookieName || s.ToLower() == "asp.net_sessionid")
        //        {
        //            Response.Cookies[s].Secure = true;
        //            Response.Cookies[s].HttpOnly = true;
        //        }
        //    }
        //}
    }
</script>

