using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class PaymentReport : System.Web.UI.Page
    {
        ReportDocument rpt = new ReportDocument();

        protected void Page_Load(object sender, EventArgs e)
        {
            BindPaymentData();
        }

        protected void ddlMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindPaymentData();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BindPaymentData();
        }

        private void BindPaymentData()
        {
            using (AgriMedsDatabaseEntities db = new AgriMedsDatabaseEntities())
            {
                try
                {
                    string selectedMethod = ddlMethod.SelectedValue;

                    // 1. LINQ Query to fetch Payment records
                    var query = (from p in db.Payments
                                 select new
                                 {
                                     p.PaymentId, // Or TransactionId if you named it that
                                     p.OrderId,
                                     p.PaymentMethod,
                                     p.PaymentStatus,
                                     p.Order.TotalAmount,
                                     p.PaymentDate
                                 });

                    // 2. Apply Filter
                    if (selectedMethod != "All")
                    {
                        query = query.Where(x => x.PaymentMethod == selectedMethod);
                    }

                    var rawList = query.ToList();

                    // 3. Transformation to resolve Nullable types (The Crystal Fix)
                    var formattedData = rawList.Select(x => new
                    {
                        TransactionId = x.PaymentId.ToString(),
                        OrderId = x.OrderId,
                        PaymentMethod = x.PaymentMethod ?? "Unknown",
                        PaymentStatus = x.PaymentStatus ?? "Pending",
                        // CRITICAL: Force cast to non-nullable decimal
                        AmountPaid = (decimal)(x.TotalAmount ?? 0m),
                        PaymentDate = x.PaymentDate ?? DateTime.Now
                    }).ToList();

                    // 4. Bind to Report
                    rpt.Load(Server.MapPath("~/Report/PaymentRpt.rpt"));

                    // Connection info to bypass login popup
                    ConnectionInfo ci = new ConnectionInfo { IntegratedSecurity = true };
                    foreach (Table table in rpt.Database.Tables)
                    {
                        TableLogOnInfo logOnInfo = table.LogOnInfo;
                        logOnInfo.ConnectionInfo = ci;
                        table.ApplyLogOnInfo(logOnInfo);
                    }

                    rpt.SetDataSource(formattedData);
                    CRViewer.ReportSource = rpt;
                }
                catch (Exception ex)
                {
                    string msg = ex.Message.Replace("'", "");
                    Response.Write("<script>alert('Payment Report Error: " + msg + "');</script>");
                }
            }
        }

        protected void Page_Unload(object sender, EventArgs e)
        {
            if (rpt != null)
            {
                rpt.Close();
                rpt.Dispose();
            }
        }
    }
}