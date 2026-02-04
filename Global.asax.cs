using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.ModelBinding;
using System.Web.Security;
using System.Web.SessionState;

namespace WebApplication
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            //when u run the application
            Application["c"] = 0;


           //when u start the webserver
        }
        protected void Application_End(object sender, EventArgs e)
        {
            //when the web server is shutdown
        }
        protected void Session_Start(object sender, EventArgs e)
        {
           
            Session["ctr"] = 0;
            Session["l"] = null;
            //logs in
            // u run the application
        }
        protected void Session_End(object sender, EventArgs e)
        {
            //when the user logout / time is expired
        }
        protected void Application_Error(object sender, EventArgs e)
        {
            Response.Redirect("erroe.aspx");
            //calling automatically evertime application encounters error
        }
    }
}