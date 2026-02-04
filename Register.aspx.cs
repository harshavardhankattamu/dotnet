using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebApplication.Models;

namespace WebApplication
{
    
    public partial class Register : System.Web.UI.Page
    {
        onlineEntities c = new onlineEntities();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
        {
            //india ,canada, singpore
            //using args we can access textbox value
            if (args.Value == "India" || args.Value == "Singpore")
            {
                args.IsValid= true;//represents valid
            }
            else
            {
                args.IsValid = false;//it throws error message
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                registration r = new registration();
                r.uname = TextBox2.Text;
                r.password = TextBox3.Text;
                if (RadioButton1.Checked)
                {
                    r.gender = true;
                }
                else
                {
                    r.gender = false;
                }
                r.age = int.Parse(TextBox7.Text);
                r.email = TextBox5.Text;
                r.nationality = TextBox6.Text;
                c.registrations.Add(r);
                int i = c.SaveChanges();
                if (i > 0)
                {
                    Label1.Text = "new User is creatde";
                }
            }
        }
    }
}