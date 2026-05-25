using System;
using System.Linq;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class Products : System.Web.UI.Page
    {
        AgriMedsDatabaseEntities db = new AgriMedsDatabaseEntities();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProducts();
            }
        }

        private void LoadProducts()
        {
            var products = db.Products.Where(p => p.IsActive == true);

            // 🔍 Search Filter
            string search = Request.QueryString["search"];
            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p => p.ProductName.Contains(search));
            }

            // 📂 Category Filter
            string categoryId = Request.QueryString["categoryId"];
            if (!string.IsNullOrEmpty(categoryId))
            {
                int cid = Convert.ToInt32(categoryId);
                products = products.Where(p => p.CategoryId == cid);
            }

            rptProducts.DataSource = products.ToList();
            rptProducts.DataBind();
        }
    }
}