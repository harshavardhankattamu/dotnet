using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
namespace WebApplication
{
    public partial class Hello : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        protected void Button1_Click1(object sender, EventArgs e)
        {
            //Label1.Text = "Hello World";
            //int res=int.Parse(TextBox1.Text)+int.Parse(TextBox2.Text);
            //Label1.Text = res.ToString();
            if(int.Parse(TextBox1.Text)> int.Parse(TextBox2.Text))
            {
                Label1.Text = TextBox1.Text;
            }
            else
            {
                Label1.Text = TextBox2.Text;

            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string regrex = "^[0-9A-Za-z]{6,}";
           
            if (TextBox1.Text == "admin")
            {
                if(Regex.IsMatch(TextBox2.Text,@"^[0-9A-Za-z]{6,}$"))
                {
                    Label1.Text = "Valid";
                }
                else
                {
                    Label1.Text = "Invalid";
                }
            }
            else
            {
                Label1.Text = "Invalid";
            }
            
        }
    }
}