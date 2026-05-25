using System;
using System.Linq;
using AgriMeds.Models;

namespace AgriMeds
{
    public partial class Register : System.Web.UI.Page
    {
        AgriMedsDatabaseEntities db = new AgriMedsDatabaseEntities();

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                string email = txtEmail.Text.Trim();

                if (db.Users.Any(u => u.Email == email))
                {
                    lblMessage.Text = "Email already registered.";
                    return;
                }

                int newUserId = db.Users
                   .OrderByDescending(u => u.UserId)
                   .Select(u => u.UserId)
                   .FirstOrDefault() + 1;

                User user = new User
                {
                    UserId = newUserId,
                    FullName = txtName.Text.Trim(),
                    Email = email,
                    Phone = txtPhone.Text.Trim(),
                    PasswordHash = txtPassword.Text.Trim(),
                    Role = "Customer",
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                db.Users.Add(user);
                db.SaveChanges();

                int newAddressId = 1;

                if (db.UserAddresses.Any())
                    newAddressId = db.UserAddresses.Max(a => a.AddressId) + 1;

                UserAddress address = new UserAddress
                {
                    AddressId = newAddressId,
                    UserId = newUserId,
                    AddressLine1 = txtAddressLine1.Text.Trim(),
                    City = txtCity.Text.Trim(),
                    State = txtState.Text.Trim(),
                    Pincode = txtPincode.Text.Trim()
                };

                db.UserAddresses.Add(address);
                db.SaveChanges();

                Response.Redirect("Login.aspx");
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.InnerException?.Message ?? ex.Message;
            }
        }
    }
}