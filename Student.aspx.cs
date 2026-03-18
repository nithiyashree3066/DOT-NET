using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Xml;

namespace Demo
{
    public partial class Student : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLoad_Click(object sender, EventArgs e)
        {
            XmlDocument doc = new XmlDocument();

            doc.Load(Server.MapPath("student.xml"));

            XmlNodeList nodes = doc.SelectNodes("//student");

            DataTable dt = new DataTable();

            dt.Columns.Add("ID");
            dt.Columns.Add("Name");
            dt.Columns.Add("Department");

            foreach (XmlNode node in nodes)
            {
                dt.Rows.Add(
                    node["id"].InnerText,
                    node["name"].InnerText,
                    node["department"].InnerText
                );
            }

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
    }
}