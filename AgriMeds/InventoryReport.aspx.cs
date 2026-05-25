using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class InventoryReport : System.Web.UI.Page
    {
        ReportDocument rpt = new ReportDocument();

        protected void Page_Load(object sender, EventArgs e)
        {
            BindInventory();
        }

        protected void chkLowStock_CheckedChanged(object sender, EventArgs e)
        {
            BindInventory();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BindInventory();
        }

        private void BindInventory()
        {
            using (AgriMedsDatabaseEntities db = new AgriMedsDatabaseEntities())
            {
                try
                {
                    // STEP 1: Fetch raw data from the database
                    var rawData = (from p in db.Products
                                   select new
                                   {
                                       // Ensure these match your actual Model property names
                                       p.ProductName,
                                       CategoryName = p.Category != null ? p.Category.CategoryName : "General",
                                       p.Price,
                                       p.StockQuantity, // Use the name from your database model here
                                       FirstSupplier = p.ProductSuppliers.FirstOrDefault()
                                   }).ToList();

                    // STEP 2: Transform for Crystal Reports (strips Nullables)
                    // We map the database names to the names expected by your .xsd Dataset
                    var formattedData = rawData.Select(x => new
                    {
                        ProductName = x.ProductName ?? "Unknown",
                        CategoryName = x.CategoryName,
                        // Fix: Add null check (?? 0) before casting to prevent crash
                        UnitPrice = (decimal)(x.Price),
                        StockQuantity = (int)(x.StockQuantity),
                        SupplierName = x.FirstSupplier != null ? x.FirstSupplier.Supplier.SupplierName : "No Supplier"
                    }).ToList();

                    // STEP 3: Apply the Low Stock filter if checked
                    if (chkLowStock.Checked)
                    {
                        formattedData = formattedData.Where(x => x.StockQuantity < 10).ToList();
                    }

                    // STEP 4: Load and Bind the Report
                    rpt.Load(Server.MapPath("~/Report/InventoryRpt.rpt"));

                    // Connection Info to bypass the database login popup
                    ConnectionInfo ci = new ConnectionInfo { IntegratedSecurity = true };
                    foreach (Table table in rpt.Database.Tables)
                    {
                        TableLogOnInfo logOnInfo = table.LogOnInfo;
                        logOnInfo.ConnectionInfo = ci;
                        table.ApplyLogOnInfo(logOnInfo);
                    }

                    rpt.SetDataSource(formattedData);

                    // Verify the ID 'CrystalReportViewer1' matches your .aspx file
                    CrystalReportViewer1.ReportSource = rpt;
                }
                catch (Exception ex)
                {
                    // Display the actual error message in an alert box
                    string msg = ex.Message.Replace("'", "").Replace("\r\n", " ");
                    Response.Write("<script>alert('Inventory Error: " + msg + "');</script>");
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