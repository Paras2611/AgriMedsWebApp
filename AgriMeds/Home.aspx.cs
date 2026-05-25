using System;
using System.Linq;
using AgriMeds.Models;   // Your EDMX namespace

namespace AgriMeds
{
    public partial class Home : System.Web.UI.Page
    {
        AgriMedsDatabaseEntities db = new AgriMedsDatabaseEntities();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
                LoadFeaturedProducts();
            }
        }

        private void LoadCategories()
        {
            rptCategories.DataSource = db.Categories.ToList();
            rptCategories.DataBind();
        }

        private void LoadFeaturedProducts()
        {
            rptProducts.DataSource = db.Products
                                       .Where(p => p.IsActive == true)
                                       .Take(8)
                                       .ToList();
            rptProducts.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Response.Redirect("Products.aspx?search=" + txtSearch.Text.Trim());
        }
    }
}