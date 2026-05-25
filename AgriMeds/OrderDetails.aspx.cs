using System;
using System.Linq;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class OrderDetails : System.Web.UI.Page
    {
        AgriMedsDatabaseEntities db = new AgriMedsDatabaseEntities();
        int orderId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!int.TryParse(Request.QueryString["orderId"], out orderId))
            {
                Response.Redirect("MyOrders.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadOrderDetails();
            }
        }

        private void LoadOrderDetails()
        {
            int userId = Convert.ToInt32(Session["UserId"]);

            var order = db.Orders
                          .FirstOrDefault(o => o.OrderId == orderId
                                            && o.UserId == userId);

            if (order == null)
            {
                Response.Redirect("MyOrders.aspx");
                return;
            }

            lblOrderInfo.Text = "Order ID: " + order.OrderId +
                     " | Date: " +
                     (order.OrderDate.HasValue
                         ? order.OrderDate.Value.ToString("dd-MM-yyyy")
                         : "") +
                     " | Status: " + order.Status;

            var items = from oi in db.OrderItems
                        join p in db.Products
                        on oi.ProductId equals p.ProductId
                        where oi.OrderId == orderId
                        select new
                        {
                            p.ProductName,
                            oi.Quantity,
                            oi.Price,
                            Total = oi.Price * oi.Quantity
                        };

            gvOrderItems.DataSource = items.ToList();
            gvOrderItems.DataBind();

            lblGrandTotal.Text = items.Sum(x => x.Total).ToString();
        }
    }
}