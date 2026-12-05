using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Data.SqlClient;
using System.Web.Configuration ;
/// <summary>
/// Summary description for Data
/// </summary>
public class DataFromDB
{
	public DataFromDB()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    SqlConnection con ;
    SqlCommand cmd;
    SqlDataAdapter da;
    DataSet dsAllTables;
    public DataSet  GetAllTables()
    {
        con = new SqlConnection(WebConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString);
        cmd = new SqlCommand();
        cmd.Connection = con;
        
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.CommandText = "GetAllTables";
        dsAllTables = new DataSet();
        da = new SqlDataAdapter(cmd);
        con.Open();
        da.Fill(dsAllTables);
        con.Close();
        dsAllTables.Tables[0].TableName = "Ads";
        dsAllTables.Tables[1].TableName = "Type";
        dsAllTables.Tables[2].TableName = "City";
        dsAllTables.Relations.Add(new DataRelation("Ads_Type", dsAllTables.Tables["Type"].Columns["TypeID"], dsAllTables.Tables["Ads"].Columns["AdTypeID"]));

        return dsAllTables;

    }
}
