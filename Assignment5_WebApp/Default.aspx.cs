using System;

public partial class Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!User.Identity.IsAuthenticated)
        {
            Response.Redirect("Login.aspx");
        }
    }

    protected void RedirectToMember(object sender, EventArgs e)
    {
        Response.Redirect("Member.aspx");
    }

    protected void RedirectToStaff(object sender, EventArgs e)
    {
        Response.Redirect("Staff.aspx");
    }
}
