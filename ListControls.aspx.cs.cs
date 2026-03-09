using System;

namespace WebExposureDemo
{
    public partial class ListControls : System.Web.UI.Page
    {
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            lblResult.Text = "Department: " + ddlDept.SelectedItem.Text +
                             " | Gender: " + rblGender.SelectedItem.Text;
        }
    }
}