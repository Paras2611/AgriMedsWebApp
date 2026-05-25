using System;
using System.Linq;
using System.Web.UI.WebControls;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class ManageOrders : System.Web.UI.Page
    {
        AgriMedsDatabaseEntities db = new AgriMedsDatabaseEntities();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Admin protection
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("Home.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            var orders = (from o in db.Orders
                          join u in db.Users
                          on o.UserId equals u.UserId
                          orderby o.OrderDate descending
                          select new
                          {
                              o.OrderId,
                              UserName = u.FullName,
                              o.OrderDate,
                              o.TotalAmount,
                              o.Status
                          }).ToList();

            gvOrders.DataSource = orders;
            gvOrders.DataBind();
        }

        protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "UpdateStatus")
            {
                int orderId = Convert.ToInt32(e.CommandArgument);

                GridViewRow row = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                DropDownList ddl = (DropDownList)row.FindControl("ddlStatus");

                var order = db.Orders.FirstOrDefault(o => o.OrderId == orderId);
                if (order == null) return;

                order.Status = ddl.SelectedValue;

                db.SaveChanges();
                LoadOrders();
            }
        }
    }
}