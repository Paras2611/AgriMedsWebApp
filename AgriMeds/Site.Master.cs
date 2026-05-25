using System;

namespace AgriMeds
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] != null)
            {
                phGuest.Visible = false;
                phUser.Visible = true;
                lblUser.Text = "Hello, " + Session["UserName"];
            }
            else
            {
                phGuest.Visible = true;
                phUser.Visible = false;
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Home.aspx");
        }
    }
}