using System;
using System.Linq;
using System.Web.UI.WebControls;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class CartPage : System.Web.UI.Page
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
                LoadCart();
            }
        }

        private void LoadCart()
        {
            int userId = Convert.ToInt32(Session["UserId"]);

            var cart = db.Carts.FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
            {
                ShowEmptyCart();
                return;
            }

            var items = (from ci in db.CartItems
                         join p in db.Products
                         on ci.ProductId equals p.ProductId
                         where ci.CartId == cart.CartId
                         select new
                         {
                             ci.CartItemId,
                             p.ProductName,
                             p.Price,
                             ci.Quantity,
                             Total = p.Price * ci.Quantity
                         }).ToList();

            if (!items.Any())
            {
                ShowEmptyCart();
                return;
            }

            gvCart.DataSource = items;
            gvCart.DataBind();

            decimal grandTotal = items.Sum(x => x.Total);
            lblGrandTotal.Text = grandTotal.ToString("0.00");

            gvCart.Visible = true;
            btnCheckout.Visible = true;
        }

        private void ShowEmptyCart()
        {
            lblMessage.Text = "Your cart is empty.";
            gvCart.Visible = false;
            btnCheckout.Visible = false;
            lblGrandTotal.Text = "0.00";
        }

        protected void gvCart_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int cartItemId = Convert.ToInt32(e.CommandArgument);

            var item = db.CartItems.FirstOrDefault(ci => ci.CartItemId == cartItemId);
            if (item == null) return;

            if (e.CommandName == "RemoveItem")
            {
                db.CartItems.Remove(item);
            }
            else if (e.CommandName == "UpdateItem")
            {
                GridViewRow row = (GridViewRow)((Button)e.CommandSource).NamingContainer;
                TextBox txtQty = (TextBox)row.FindControl("txtQty");

                int newQty;
                if (int.TryParse(txtQty.Text, out newQty) && newQty > 0)
                {
                    item.Quantity = newQty;
                }
            }

            db.SaveChanges();
            LoadCart();
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            Response.Redirect("Checkout.aspx");
        }
    }
}