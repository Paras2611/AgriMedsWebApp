using System;
using System.Linq;
using AgriMeds.Models;
using System.Net.Mail;
namespace AgriMeds
{
    public partial class OrderSuccess : System.Web.UI.Page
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
                Response.Redirect("Home.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadOrder();
            }
        }

        private void LoadOrder()
        {
            int userId = Convert.ToInt32(Session["UserId"]);

            var order = db.Orders
                          .FirstOrDefault(o => o.OrderId == orderId
                                            && o.UserId == userId);

            if (order == null)
            {
                Response.Redirect("Home.aspx");
                return;
            }

            lblOrderId.Text = order.OrderId.ToString();
            lblAmount.Text = (order.TotalAmount ?? 0).ToString();
            lblStatus.Text = order.Status;
        }

        protected void btnMyOrders_Click(object sender, EventArgs e)
        {
            Response.Redirect("MyOrders.aspx");
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            Response.Redirect("Products.aspx");
        }
    }
}