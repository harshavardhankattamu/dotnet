using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebApplication.Models;

namespace WebApplication
{
    
    public partial class login : System.Web.UI.Page
    {
       
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Login1_Authenticate(object sender, AuthenticateEventArgs e)

        {
            onlineEntities d= new onlineEntities();
            var res = (from t in d.registrations
                       where t.uname == Login1.UserName && t.password == Login1.Password
                       select t).Count();
            if (res > 0)
            {
                Session["l"] = Login1.UserName;
                Response.Redirect("Products.aspx");
            }
            {
                Login1.FailureText = "Failed";
            }
        }
    }
}