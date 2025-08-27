using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace login
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        private object lblMessage;

        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnLogin_click(object sender, EventArgs e)
        {
            string validUsername = "bhuvana";
            string validPassword = "1234";

            string enteredUsername = txtusername.Text.Trim();
            string enteredPassword = txtpassword.Text;

            if(validUsername==enteredUsername && validPassword == enteredPassword)
            {
                Response.Redirect("welcome.aspx");
            }
            else
            {
                lblMessage = "please enter correct details";
            }
        }
    }
}