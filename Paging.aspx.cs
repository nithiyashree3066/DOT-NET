using System;
using System.Data;
using System.Configuration;
using Npgsql;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication
{
    public partial class Paging : System.Web.UI.Page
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

        // EDIT
        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            LoadData();
        }

        // CANCEL EDIT
        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            LoadData();
        }

        // UPDATE
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            string id = GridView1.DataKeys[e.RowIndex].Value.ToString();

            string name = ((TextBox)GridView1.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
            string dept = ((TextBox)GridView1.Rows[e.RowIndex].Cells[3].Controls[0]).Text;

            using (NpgsqlConnection con = new NpgsqlConnection(conn))
            {
                string query = "UPDATE students SET name=@name, department=@dept WHERE id=@id";
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(id));
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@dept", dept);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            GridView1.EditIndex = -1;
            LoadData();
        }

        // DELETE
        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string id = GridView1.DataKeys[e.RowIndex].Value.ToString();

            using (NpgsqlConnection con = new NpgsqlConnection(conn))
            {
                string query = "DELETE FROM students WHERE id=@id";
                NpgsqlCommand cmd = new NpgsqlCommand(query, con);

                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(id));

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadData();
        }

        // PAGING
        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            LoadData();
        }
    }
}