using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignment5_WebApp
{
    public partial class LoginControl : System.Web.UI.UserControl
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text.Trim();

                // Validate user credentials 
                if (ValidateUser(username, password))
                {
                    // Create authentication ticket
                    FormsAuthentication.SetAuthCookie(username, false);

                    // Store user profile in a cookie
                    HttpCookie profileCookie = new HttpCookie("UserProfile");
                    profileCookie["UserName"] = username;
                    profileCookie["LastLoginTime"] = DateTime.Now.ToString();
                    profileCookie.Expires = DateTime.Now.AddDays(7); // Cookie expires in 7 days
                    Response.Cookies.Add(profileCookie);

                    // Session Management
                    Session["UserRole"] = GetUserRole(username); // Implement GetUserRole method

                    // Redirect to the requested page or default page
                    string returnUrl = Request.QueryString["ReturnUrl"];
                    if (!string.IsNullOrEmpty(returnUrl))
                        Response.Redirect(returnUrl);
                    else
                        Response.Redirect("Default.aspx");
                }
                else
                {
                    lblErrorMessage.Text = "Invalid username or password.";
                }
            }
        }

        private bool ValidateUser(string username, string password)
        {
            return !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password);
        }

        private string GetUserRole(string username)
        {
            if (username.Equals("staff", StringComparison.OrdinalIgnoreCase))
            {
                return "Staff";
            }
            else
            {
                return "Member";
            }
        }
    }
}