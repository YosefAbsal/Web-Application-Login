using System;
using System.Web;
using System.Web.Security;
using System.Xml.Linq;
using System.Linq;

namespace Assignment5_WebApp
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // Load the XML file
            string xmlFilePath = Server.MapPath("~/Member.xml");
            XDocument xmlDoc = XDocument.Load(xmlFilePath);

            // Check credentials
            var user = xmlDoc.Descendants("Member")
                .Where(m => m.Element("Username").Value == username &&
                            m.Element("Password").Value == password)
                .FirstOrDefault();

            if (user != null)
            {
                // Login successful
                FormsAuthentication.SetAuthCookie(username, false);

                // Retrieve the Return URL
                string returnUrl = Request.QueryString["ReturnUrl"];

                if (!string.IsNullOrEmpty(returnUrl))
                {
                    // Redirect to the Return URL
                    Response.Redirect(returnUrl);
                }
                else
                {
                    // No Return URL, redirect to Member.aspx by default
                    Response.Redirect("Member.aspx");
                }
            }
            else
            {
                // Login failed
                lblMessage.Text = "Invalid username or password.";
            }
        }
    }
}
