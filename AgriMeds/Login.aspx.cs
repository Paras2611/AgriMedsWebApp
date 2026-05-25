using System;
using System.Linq;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class Login : System.Web.UI.Page
    {
        AgriMedsDatabaseEntities db = new AgriMedsDatabaseEntities();

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            var user = db.Users
                         .FirstOrDefault(u => u.Email == email
                                           && u.PasswordHash == password
                                           && u.IsActive == true);

            if (user == null)
            {
                lblMessage.Text = "Invalid email or password.";
                return;
            }

            // ✅ Set Session
            Session["UserId"] = user.UserId;
            Session["UserName"] = user.FullName;
            Session["Role"] = user.Role;

            // ✅ Redirect based on Role
            if (user.Role == "Admin")
                Response.Redirect("AdminDashboard.aspx");
            else
                Response.Redirect("Home.aspx");
        }
    }
}