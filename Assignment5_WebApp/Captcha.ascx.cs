using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Assignment5_WebApp
{
    public partial class Captcha : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GenerateCaptcha();
            }
        }

        private void GenerateCaptcha()
        {
            Random rand = new Random();
            int captcha = rand.Next(1000, 9999);
            Session["Captcha"] = captcha.ToString();
            lblCaptcha.Text = captcha.ToString();
        }

        protected void cvCaptcha_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Session["Captcha"] != null && args.Value == Session["Captcha"].ToString())
            {
                args.IsValid = true;
            }
            else
            {
                args.IsValid = false;
            }
        }
    }
}