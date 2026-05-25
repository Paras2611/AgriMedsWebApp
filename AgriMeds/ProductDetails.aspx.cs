using System;
using System.Linq;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class ProductDetails : System.Web.UI.Page
    {
        AgriMedsDatabaseEntities db = new  AgriMedsDatabaseEntities();
        int productId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["id"], out productId))
            {
                Response.Redirect("Products.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProduct();
            }
        }

        private void LoadProduct()
        {
            var product = db.Products
                            .FirstOrDefault(p => p.ProductId == productId
                                              && p.IsActive == true);

            if (product == null)
            {
                lblMessage.Text = "Product not found.";
                pnlProduct.Visible = false;
                return;
            }

            pnlProduct.Visible = true;

            lblName.Text = product.ProductName;
            lblPrice.Text = product.Price.ToString();
            lblDescription.Text = product.Description;
            imgProduct.ImageUrl = product.ImageUrl;
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            int quantity = Convert.ToInt32(txtQuantity.Text);

            var cart = db.Carts.FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    CartId = db.Carts.Any() ? db.Carts.Max(c => c.CartId) + 1 : 1,
                    UserId = userId,
                    CreatedAt = DateTime.Now
                };

                db.Carts.Add(cart);
                db.SaveChanges();
            }

            var existingItem = db.CartItems
                                 .FirstOrDefault(ci => ci.CartId == cart.CartId
                                                    && ci.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                CartItem item = new CartItem
                {
                    CartItemId = db.CartItems.Any() ? db.CartItems.Max(ci => ci.CartItemId) + 1 : 1,
                    CartId = cart.CartId,
                    ProductId = productId,
                    Quantity = quantity
                };

                db.CartItems.Add(item);
            }

            db.SaveChanges();

            Response.Redirect("Cart.aspx");
        }
    }
}