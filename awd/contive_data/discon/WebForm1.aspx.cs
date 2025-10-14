using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace discon
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(@"Data Source =(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\ancel\source\repos\discon\discon\App_Data\Database1.mdf;
Integrated Security=True");
        SqlCommand inst, delt;
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            inst = new SqlCommand("insert into stud(id,name)values(@id,@name)",con);
            inst.Parameters.AddWithValue("@id",Convert.ToInt32(TextBox2.Text));
            inst.Parameters.AddWithValue("@name",TextBox1.Text);
            con.Open();
            inst.ExecuteNonQuery();
            GridView1.DataBind();
            con.Close();

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            
            
                
                delt = new SqlCommand("delete from stud where id=@id", con);
                delt.Parameters.AddWithValue("@id", Convert.ToInt32(TextBox2.Text));
                con.Open();
                delt.ExecuteNonQuery();
                GridView1.DataBind();
                con.Close();
            
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter("Select * from stud", con);
            da.Fill(ds, "Students");
            GridView2.DataSource=ds.Tables["Students"];
            GridView2.DataBind();
        }

        protected void GridView1_SelectedIndexChanged1(object sender, EventArgs e)
        {
            GridViewRow row = GridView1.SelectedRow;
            TextBox1.Text = row.Cells[2].Text;
            TextBox2.Text = row.Cells[1].Text;
        }
    }
}