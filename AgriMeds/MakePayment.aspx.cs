using System;
using System.Linq;
using System.Net;
using System.Net.Mail;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class MakePaymentPage : System.Web.UI.Page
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
            var order = db.Orders.FirstOrDefault(o => o.OrderId == orderId);
            if (order == null)
            {
                Response.Redirect("Home.aspx");
                return;
            }

            lblOrderId.Text = "Order ID: " + order.OrderId;
            lblAmount.Text = "Amount: ₹ " + (order.TotalAmount ?? 0).ToString("0.00");
        }

        protected void ddlPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlUPI.Visible = ddlPaymentMethod.SelectedValue == "UPI";
        }

        protected void btnPay_Click(object sender, EventArgs e)
        {
            var order = db.Orders.FirstOrDefault(o => o.OrderId == orderId);
            if (order == null) return;

            string method = ddlPaymentMethod.SelectedValue;

            if (method == "UPI" && string.IsNullOrWhiteSpace(txtTransactionId.Text))
                return;

            int newPaymentId = db.Payments.Any()
                ? db.Payments.Max(p => p.PaymentId) + 1
                : 1;

            Payment payment = new Payment
            {
                PaymentId = newPaymentId,
                OrderId = orderId,
                PaymentDate = DateTime.Now,
              //  Amount = order.TotalAmount ?? 0,
                PaymentMethod = method,
                TransactionId = method == "UPI" ? txtTransactionId.Text.Trim() : null,
                PaymentStatus = "Paid"
            };

            db.Payments.Add(payment);

            order.Status = "Paid";

            db.SaveChanges();

            try
            {
                SendInvoiceEmail(order);
            }
            catch
            {
            }

            Response.Redirect("OrderSuccess.aspx?orderId=" + orderId);
        }

        private void SendInvoiceEmail(Order order)
        {
            var user = db.Users.FirstOrDefault(u => u.UserId == order.UserId);
            if (user == null) return;

            string html = $@"
            <html>
            <body style='font-family:Arial; background:#f4f4f4; padding:20px;'>
                <div style='max-width:650px; margin:auto; background:#ffffff; padding:25px; border-radius:8px;'>

                    <h2 style='color:#28a745;'>AgriMeds Invoice</h2>
                    <hr/>

                    <p><strong>Customer:</strong> {user.FullName}</p>
                    <p><strong>Email:</strong> {user.Email}</p>
                    <p><strong>Order ID:</strong> {order.OrderId}</p>
                    <p><strong>Date:</strong> {DateTime.Now:dd-MM-yyyy}</p>

                    <table width='100%' cellpadding='10' cellspacing='0' border='1' style='border-collapse:collapse; margin-top:20px;'>
                        <tr style='background:#28a745; color:white;'>
                            <th align='left'>Description</th>
                            <th align='right'>Amount</th>
                        </tr>
                        <tr>
                            <td>Order Payment</td>
                            <td align='right'>₹ {(order.TotalAmount ?? 0):0.00}</td>
                        </tr>
                    </table>

                    <h3 style='text-align:right; margin-top:20px;'>
                        Total: ₹ {(order.TotalAmount ?? 0):0.00}
                    </h3>

                    <p style='margin-top:30px;'>
                        Thank you for shopping with <strong>AgriMeds</strong>.
                    </p>

                    <hr/>
                    <p style='font-size:12px; color:gray; text-align:center;'>
                        © {DateTime.Now.Year} AgriMeds | All Rights Reserved
                    </p>

                </div>
            </body>
            </html>";

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress("yourgmail@gmail.com");
            mail.To.Add(user.Email);
            mail.Subject = "AgriMeds - Invoice #" + order.OrderId;
            mail.Body = html;
            mail.IsBodyHtml = true;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com");
            smtp.Port = 587;
            smtp.Credentials = new NetworkCredential(
                "yourgmail@gmail.com",
                "YOUR_APP_PASSWORD");
            smtp.EnableSsl = true;

            smtp.Send(mail);
        }
    }
}