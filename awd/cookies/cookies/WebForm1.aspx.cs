using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace cookies
{

    public partial class WebForm1 : System.Web.UI.Page
    {
        int ans = 0;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int x = Convert.ToInt32(TextBox1.Text);
            int y = Convert.ToInt32(TextBox2.Text);
            try
            {
                ans = x / y;
                HttpCookie myc = new HttpCookie("div");
                myc.Value = ans.ToString();
                Response.Cookies.Add(myc);
                Response.Redirect("WebForm2.aspx");
            }
            catch (DivideByZeroException ex)
            {
                Label1.Text = ex.Message;
            }

        }
    }
}