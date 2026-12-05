using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Data.SqlClient;

namespace adswads.com.admin
{
    public partial class Default : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataTable dt;
        protected void Page_Load(object sender, EventArgs e)
        {
           //(@AdDetail nvarchar(255)
           //,@AdContact nvarchar(255)
           //,@AdTypeID int
           //,@AdCityID int
           //,@AdDate datetime
           //,@AdEmail nvarchar(100)
           //,@AdIP nvarchar(20)
           //,@AdCDate datetime
           //,@AdVisible bit)

            for (int i = 0; i < 100; i++)
            {
                cmd = new SqlCommand();
                con = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);
                cmd.Connection = con;
                cmd.CommandText = "AddAd";
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AdDetail", "" + i + " Bike wanted cd70 Immaculate condition color Shalimar Rose Lahore REgistred, Contact Tariq Mahmood");
                cmd.Parameters.AddWithValue("@AdContact", "233420" + i );
                cmd.Parameters.AddWithValue("@AdTypeID", 6);
                cmd.Parameters.AddWithValue("@AdCityID", 1);
                cmd.Parameters.AddWithValue("@AdDate", System.DateTime.Now);
                cmd.Parameters.AddWithValue("@AdEmail", "del@del.com");
                cmd.Parameters.AddWithValue("@AdIP", Request.Params["REMOTE_ADDR"]);
                cmd.Parameters.AddWithValue("@AdCDate", System.DateTime.Now);
                cmd.Parameters.AddWithValue("@AdVisible", 1);

                con.Open();
                int rcount = cmd.ExecuteNonQuery();
                con.Close();
            }          
           
        }
    }
}
