using System;
using System.Linq;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        AgriMedsDatabaseEntities db = new AgriMedsDatabaseEntities();

        protected void Page_Load(object sender, EventArgs e)
        {
            // 🔐 Admin Protection
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Admin")
            {
                Response.Redirect("Home.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            lblUsers.Text = db.Users.Count().ToString();
            lblProducts.Text = db.Products.Count().ToString();
            lblOrders.Text = db.Orders.Count().ToString();

            decimal revenue = db.Orders
                                .Where(o => o.Status == "Paid")
                                .Sum(o => (decimal?)o.TotalAmount) ?? 0;

            lblRevenue.Text = revenue.ToString();
        }
    }
}