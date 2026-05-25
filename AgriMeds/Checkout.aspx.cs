using System;
using System.Linq;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class Checkout : System.Web.UI.Page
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
                LoadAddresses();
                LoadSummary();
            }
        }

        private void LoadAddresses()
        {
            int userId = Convert.ToInt32(Session["UserId"]);

            var addresses = db.UserAddresses
                              .Where(a => a.UserId == userId)
                              .ToList();

            ddlAddress.DataSource = addresses;
            ddlAddress.DataTextField = "AddressLine1";
            ddlAddress.DataValueField = "AddressId";
            ddlAddress.DataBind();
        }

        private void LoadSummary()
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            var cart = db.Carts.FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
            {
                lblGrandTotal.Text = "0";
                return;
            }

            var items = from ci in db.CartItems
                        join p in db.Products
                        on ci.ProductId equals p.ProductId
                        where ci.CartId == cart.CartId
                        select new
                        {
                            ci.ProductId,
                            p.ProductName,
                            ci.Quantity,
                            Price = (decimal?)p.Price ?? 0,
                            Total = ((decimal?)p.Price ?? 0) * ci.Quantity
                        };

            var itemList = items.ToList();

            gvSummary.DataSource = itemList;
            gvSummary.DataBind();

            decimal grandTotal = itemList.Sum(x => x.Total);
            lblGrandTotal.Text = grandTotal.ToString();
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            int addressId = Convert.ToInt32(ddlAddress.SelectedValue);

            var cart = db.Carts.FirstOrDefault(c => c.UserId == userId);
            if (cart == null) return;

            var cartItems = db.CartItems
                              .Where(ci => ci.CartId == cart.CartId)
                              .ToList();

            if (!cartItems.Any()) return;

            int newOrderId = db.Orders.Any()
                ? db.Orders.Max(o => o.OrderId) + 1
                : 1;

            decimal totalAmount = 0;

            foreach (var ci in cartItems)
            {
                var product = db.Products.FirstOrDefault(p => p.ProductId == ci.ProductId);
                decimal price = (decimal?)product?.Price ?? 0;
                totalAmount += price * ci.Quantity;
            }

            Order order = new Order
            {
                OrderId = newOrderId,
                UserId = userId,
                AddressId = addressId,
                OrderDate = DateTime.Now,
                TotalAmount = totalAmount,
                Status = "Pending"
            };

            db.Orders.Add(order);

            foreach (var ci in cartItems)
            {
                var product = db.Products.FirstOrDefault(p => p.ProductId == ci.ProductId);
                decimal price = (decimal?)product?.Price ?? 0;

                int newOrderItemId = db.OrderItems.Any()
                    ? db.OrderItems.Max(x => x.OrderItemId) + 1
                    : 1;

                OrderItem oi = new OrderItem
                {
                    OrderItemId = newOrderItemId,
                    OrderId = newOrderId,
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    Price = price
                };

                db.OrderItems.Add(oi);

                if (product != null)
                    product.StockQuantity -= ci.Quantity;
            }

            db.CartItems.RemoveRange(cartItems);

            db.SaveChanges();

            Response.Redirect("MakePayment.aspx?orderId=" + newOrderId);
        }
    }
}