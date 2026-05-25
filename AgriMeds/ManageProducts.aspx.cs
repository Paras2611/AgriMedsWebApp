using System;
using System.Linq;
using System.Web.UI.WebControls;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class ManageProducts : System.Web.UI.Page
    {
        AgriMedsDatabaseEntities db = new AgriMedsDatabaseEntities();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"]?.ToString() != "Admin")
            {
                Response.Redirect("Home.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProducts();
            }
        }

        private void LoadProducts()
        {
            gvProducts.DataSource = db.Products.ToList();
            gvProducts.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int id;
            bool isEdit = int.TryParse(hfProductId.Value, out id);

            if (isEdit)
            {
                var product = db.Products.FirstOrDefault(p => p.ProductId == id);
                if (product == null) return;

                product.ProductName = txtName.Text;
                product.Price = Convert.ToDecimal(txtPrice.Text);
                product.StockQuantity = Convert.ToInt32(txtStock.Text);
                product.ImageUrl = txtImage.Text;
            }
            else
            {
                int newId = db.Products.Any()
                            ? db.Products.Max(p => p.ProductId) + 1
                            : 1;

                Product product = new Product
                {
                    ProductId = newId,
                    ProductName = txtName.Text,
                    Price = Convert.ToDecimal(txtPrice.Text),
                    StockQuantity = Convert.ToInt32(txtStock.Text),
                    ImageUrl = txtImage.Text,
                    IsActive = true,
                    CreatedAt = DateTime.Now,
                    CategoryId = 1 // Temporary default
                };

                db.Products.Add(product);
            }

            db.SaveChanges();
            ClearForm();
            LoadProducts();
        }

        protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int productId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditItem")
            {
                var product = db.Products.FirstOrDefault(p => p.ProductId == productId);
                if (product == null) return;

                hfProductId.Value = product.ProductId.ToString();
                txtName.Text = product.ProductName;
                txtPrice.Text = product.Price.ToString();
                txtStock.Text = product.StockQuantity.ToString();
                txtImage.Text = product.ImageUrl;
            }
            else if (e.CommandName == "DeleteItem")
            {
                var product = db.Products.FirstOrDefault(p => p.ProductId == productId);
                if (product == null) return;

                db.Products.Remove(product);
                db.SaveChanges();
                LoadProducts();
            }
        }

        private void ClearForm()
        {
            hfProductId.Value = "";
            txtName.Text = "";
            txtPrice.Text = "";
            txtStock.Text = "";
            txtImage.Text = "";
        }
    }
}