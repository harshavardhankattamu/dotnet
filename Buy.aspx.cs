using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebApplication.Models;

namespace WebApplication
{
    public partial class Buy : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            Label1.Text = Request.QueryString["a"].ToString();
            Label2.Text = Request.QueryString["b"].ToString();
            Label3.Text = Request.QueryString["c"].ToString();
            Label4.Text = Request.QueryString["d"].ToString();
            Image2.ImageUrl = Request.QueryString["e"].ToString();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            onlineEntities e1 = new onlineEntities();
            userorder u = new userorder();


            u.username = Session["l"].ToString();
            u.pid = Request.QueryString["a"].ToString();
            u.transdate = DateTime.Now;
            u.qty = int.Parse(TextBox2.Text);
            if (u.qty <= 0)
            {
                Label5.Text = "Min order should be 1";

            }
            else
            {
                e1.userorders.Add(u);
                int i = e1.SaveChanges();
                if (i > 0)
                {
                    Label5.Text = "Sucessfully purchased";
                }


            }
        }
    }
}