using System;
using System.Linq;
using System.Web.UI.WebControls;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class ViewMyOrders : System.Web.UI.Page
    {
        AgriMedsDatabaseEntities db = new AgriMedsDatabaseEntities();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            int userId = Convert.ToInt32(Session["UserId"]);

            var orders = db.Orders
                           .Where(o => o.UserId == userId)
                           .OrderByDescending(o => o.OrderDate)
                           .ToList();

            if (!orders.Any())
            {
                lblMessage.Text = "You have not placed any orders yet.";
                gvOrders.Visible = false;
                return;
            }

            gvOrders.DataSource = orders;
            gvOrders.DataBind();
        }

        protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ViewOrder")
            {
                int orderId = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("OrderDetails.aspx?orderId=" + orderId);
            }
        }
    }
}