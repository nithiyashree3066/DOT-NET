using Npgsql;
using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication
{
    public partial class DataControlsIUDAspx : System.Web.UI.Page
    {
        string conn = ConfigurationManager.ConnectionStrings["pgcon"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
            }
        }

        void LoadData()
        {
            using (NpgsqlConnection con = new NpgsqlConnection(conn))
            {
                string query = "SELECT * FROM students";
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        protected void InsertData(object sender, EventArgs e)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(conn))
            {
                string query = "INSERT INTO students(id,name,department) VALUES(@id,@name,@dept)";
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@dept", txtDept.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }

        protected void UpdateData(object sender, EventArgs e)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(conn))
            {
                string query = "UPDATE students SET name=@name, department=@dept WHERE id=@id";
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@dept", txtDept.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }

        protected void DeleteData(object sender, EventArgs e)
        {
            using (NpgsqlConnection con = new NpgsqlConnection(conn))
            {
                string query = "DELETE FROM students WHERE id=@id";
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));

                con.Open();
                cmd.ExecuteNonQuery();
            }
            LoadData();
        }

        // Paging
        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            LoadData();
        }
    }
}