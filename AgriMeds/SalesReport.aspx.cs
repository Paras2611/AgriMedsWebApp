using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class SalesReport : System.Web.UI.Page
    {
        ReportDocument rpt = new ReportDocument();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Always bind on Load to preserve report state during postbacks
            BindReport();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            BindReport();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtCustomerSearch.Text = "";
            BindReport();
        }

        private void BindReport()
        {
            using (AgriMedsDatabaseEntities db = new AgriMedsDatabaseEntities())
            {
                try
                {
                    string filterName = txtCustomerSearch.Text.Trim();

                    // Step 1: Raw Query with optional filter
                    var query = (from o in db.Orders
                                 join u in db.Users on o.UserId equals u.UserId
                                 select new
                                 {
                                     o.OrderId,
                                     o.OrderDate,
                                     u.FullName,
                                     o.Status,
                                     o.TotalAmount
                                 });

                    // Apply filter only if user entered text
                    if (!string.IsNullOrEmpty(filterName))
                    {
                        query = query.Where(x => x.FullName.Contains(filterName));
                    }

                    var rawData = query.ToList();

                    // Step 2: Fix Nullable Types for Crystal Reports
                    var formattedData = rawData.Select(x => new
                    {
                        OrderId = x.OrderId,
                        OrderDate = x.OrderDate ?? DateTime.Now,
                        CustomerName = x.FullName ?? "N/A",
                        OrderStatus = x.Status ?? "Unknown",
                        // CRITICAL FIX: Cast to non-nullable decimal
                        TotalAmount = (decimal)(x.TotalAmount ?? 0m)
                    }).ToList();

                    // Step 3: Load and Bind Report
                    rpt.Load(Server.MapPath("~/Report/SalesRpt.rpt"));

                    // Setup ConnectionInfo to avoid Login Prompt
                    ConnectionInfo ci = new ConnectionInfo { ServerName = "", DatabaseName = "", UserID = "", Password = "", IntegratedSecurity = true };
                    foreach (Table table in rpt.Database.Tables)
                    {
                        TableLogOnInfo logOnInfo = table.LogOnInfo;
                        logOnInfo.ConnectionInfo = ci;
                        table.ApplyLogOnInfo(logOnInfo);
                    }

                    rpt.SetDataSource(formattedData);
                    CrystalReportViewer1.ReportSource = rpt;
                }
                catch (Exception ex)
                {
                    string msg = ex.Message.Replace("'", "").Replace("\r\n", " ");
                    Response.Write("<script>alert('Filter Error: " + msg + "');</script>");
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