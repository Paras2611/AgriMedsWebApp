using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class OrderStatusReport : System.Web.UI.Page
    {
        ReportDocument rpt = new ReportDocument();

        protected void Page_Load(object sender, EventArgs e)
        {
            BindStatusReport();
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindStatusReport();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BindStatusReport();
        }

        private void BindStatusReport()
        {
            using (AgriMedsDatabaseEntities db = new AgriMedsDatabaseEntities())
            {
                try
                {
                    string selectedStatus = ddlStatus.SelectedValue;

                    // 1. Fetch raw data with Joins
                    var query = (from o in db.Orders
                                 join u in db.Users on o.UserId equals u.UserId
                                 select new
                                 {
                                     o.OrderId,
                                     o.OrderDate,
                                     CustomerName = u.FullName,
                                     // Ensure this matches your column for 'Paid'/'Pending' status
                                     CurrentStatus = o.Status,
                                     o.TotalAmount
                                 });

                    // 2. Conditional Filtering
                    if (selectedStatus != "All")
                    {
                        query = query.Where(x => x.CurrentStatus == selectedStatus);
                    }

                    var rawList = query.ToList();

                    // 3. Transformation to remove Nullable<> for Crystal Reports
                    var finalData = rawList.Select(x => new
                    {
                        OrderId = x.OrderId,
                        OrderDate = x.OrderDate ?? DateTime.Now,
                        CustomerName = x.CustomerName ?? "Guest",
                        PaymentStatus = x.CurrentStatus ?? "Pending",
                        // Explicit cast fix for Nullable Decimal
                        GrandTotal = (decimal)(x.TotalAmount ?? 0m)
                    }).ToList();

                    // 4. Report Binding
                    rpt.Load(Server.MapPath("~/Report/OrderStatusRpt.rpt"));

                    // Connection setup to bypass login prompts
                    ConnectionInfo ci = new ConnectionInfo { IntegratedSecurity = true };
                    foreach (Table table in rpt.Database.Tables)
                    {
                        TableLogOnInfo logOnInfo = table.LogOnInfo;
                        logOnInfo.ConnectionInfo = ci;
                        table.ApplyLogOnInfo(logOnInfo);
                    }

                    rpt.SetDataSource(finalData);
                    CRViewer.ReportSource = rpt;
                }
                catch (Exception ex)
                {
                    Response.Write("<script>alert('Error: " + ex.Message.Replace("'", "") + "');</script>");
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