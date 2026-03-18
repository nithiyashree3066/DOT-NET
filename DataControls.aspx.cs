using System;
using System.Data;
using System.Configuration;
using Npgsql;

namespace WebApplication
{
    public partial class DataControls : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
            }
        }

        void LoadData()
        {
            string conn = ConfigurationManager.ConnectionStrings["pgcon"].ConnectionString;

            using (NpgsqlConnection con = new NpgsqlConnection(conn))
            {
                string query = "SELECT * FROM students";

                NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // GridView
                GridView1.DataSource = dt;
                GridView1.DataBind();

                // DataList
                DataList1.DataSource = dt;
                DataList1.DataBind();

                // DropDownList
                DropDownList1.DataSource = dt;
                DropDownList1.DataTextField = "department";
                DropDownList1.DataValueField = "id";
                DropDownList1.DataBind();

                // ListBox
                ListBox1.DataSource = dt;
                ListBox1.DataTextField = "name";
                ListBox1.DataValueField = "id";
                ListBox1.DataBind();
            }
        }
    }
}