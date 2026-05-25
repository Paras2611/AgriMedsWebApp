using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class CustomerReport : System.Web.UI.Page
    {
        ReportDocument rpt = new ReportDocument();

        protected void Page_Load(object sender, EventArgs e)
        {
            BindCustomerData();
        }

        protected void chkTopSpenders_CheckedChanged(object sender, EventArgs e)
        {
            BindCustomerData();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BindCustomerData();
        }

        private void BindCustomerData()
        {
            using (AgriMedsDatabaseEntities db = new AgriMedsDatabaseEntities())
            {
                try
                {
                    // 1. LINQ GroupBy Logic: Calculating totals per user
                    var customerData = (from u in db.Users
                                        join o in db.Orders on u.UserId equals o.UserId
                                        group o by new { u.FullName, u.Email } into g
                                        select new
                                        {
                                            CustomerName = g.Key.FullName,
                                            Email = g.Key.Email,
                                            OrderCount = g.Count(),
                                            TotalAmount = g.Sum(x => x.TotalAmount),
                                            LastDate = g.Max(x => x.OrderDate)
                                        }).ToList();

                    // 2. Transformation to strip Nullables
                    var formattedData = customerData.Select(x => new
                    {
                        CustomerName = x.CustomerName ?? "Member",
                        Email = x.Email ?? "N/A",
                        TotalOrders = x.OrderCount,
                        TotalSpent = (decimal)(x.TotalAmount ?? 0m),
                        LastOrderDate = x.LastDate ?? DateTime.Now
                    }).ToList();

                    // 3. Apply the "Top Spender" filter in memory
                    if (chkTopSpenders.Checked)
                    {
                        formattedData = formattedData.Where(x => x.TotalSpent > 1000).ToList();
                    }

                    // 4. Bind to Report
                    rpt.Load(Server.MapPath("~/Report/CustomerRpt.rpt"));

                    ConnectionInfo ci = new ConnectionInfo { IntegratedSecurity = true };
                    foreach (Table table in rpt.Database.Tables)
                    {
                        table.LogOnInfo.ConnectionInfo = ci;
                        table.ApplyLogOnInfo(table.LogOnInfo);
                    }

                    rpt.SetDataSource(formattedData);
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
            if (rpt != null) { rpt.Close(); rpt.Dispose(); }
        }
    }
}