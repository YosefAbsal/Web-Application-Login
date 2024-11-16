using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignment5_WebApp
{
    public partial class Staff : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated || !IsUserInRole("Staff"))
            {
                Response.Redirect("Login.aspx");
            }
        }

        private bool IsUserInRole(string role)
        {

            if (Session["UserRole"] != null && Session["UserRole"].ToString() == role)
            {
                return true;
            }
            return false;
        }
    }
}