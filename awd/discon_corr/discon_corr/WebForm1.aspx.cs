using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;

namespace discon_corr
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        DataSet ds=new DataSet();
        protected void Page_Load(object sender, EventArgs e)
        {


        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDBFilename=C:\Users\ancel\source\repos\discon\discon\App_Data\Database1.mdf;integrated security=True");
            SqlDataAdapter da = new SqlDataAdapter("select * from stud",con);
            da.Fill(ds,"studs");

            ViewState["dataset"]=ds;
            ds = (DataSet)ViewState["dataset"];
            DataRow newRow = ds.Tables["studs"].NewRow();
            newRow["id"]=Convert.ToInt32(TextBox1.Text);
            newRow["name"]=TextBox2.Text;
            ds.Tables["studs"].Rows.Add(newRow);
            SqlCommandBuilder cb = new SqlCommandBuilder(da);
            da.Update(ds, "studs");
            GridView1.DataSource = ds.Tables["studs"];
            GridView1.DataBind();

            
            
        }
    }
}