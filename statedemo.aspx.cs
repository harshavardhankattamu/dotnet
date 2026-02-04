using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication
{
    public partial class statedemo : System.Web.UI.Page
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ListBox1.Items.Add("india");
                ListBox1.Items.Add("Singpore");
                ListBox1.Items.Add("canada");
                ListBox1.Items.Add("UK");
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Session["ctr"] = (int)Session["ctr"] + 1;
            Label1.Text = Session["ctr"].ToString();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            Application["c"] = (int)Application["c"] + 1;
            Label2.Text = Application["c"].ToString();
        }

        protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Label3.Text = ListBox1.Text;
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            string name = "raj";
            int age = 23;
            Response.Redirect("page2.aspx?a=" + name + "&b=" + age);
        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            ViewState["v"]=(int)ViewState["v"] + 1;
            Label4.Text = ViewState["v"].ToString();
        }
    }
}