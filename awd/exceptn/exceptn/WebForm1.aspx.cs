using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace exceptn
{
    
    public class agev : Exception
    {
        public agev(string msg):base(msg) { }
    }
    public partial class WebForm1 : System.Web.UI.Page
    {
        int age;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            age = Convert.ToInt32(TextBox1.Text);
            try
            {
                if (age < 18)
                {
                    throw new agev("invalis");
                }
                else
                {
                    throw new agev("valid");
                }
            }
            catch (agev ex)
            {
                Label1.Text = ex.Message;
            }
        }
    }
}