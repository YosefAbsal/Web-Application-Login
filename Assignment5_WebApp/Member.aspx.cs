using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Assignment5_WebApp.WordFilterService;

namespace Assignment5_WebApp
{
    public partial class Member : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                string returnUrl = HttpUtility.UrlEncode(Request.RawUrl);
                Response.Redirect("Login.aspx?ReturnUrl=" + returnUrl);
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            string inputText = txtInput.Text;

            try
            {
                // Instantiate the web service client
                WordFilterClient client = new WordFilterClient();

                // Call the filter method
                string filteredText = client.filter(inputText);

                // Display the result
                lblOutput.Text = filteredText;

                // Close the client
                client.Close();
            }
            catch (Exception ex)
            {
                lblOutput.Text = "An error occurred: " + ex.Message;
            }
        }

    }
}