using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Empower_Her_1.Database;

namespace Empower_Her_1.User_HTML
{
    public partial class User_Master_Page : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null ||
                !string.Equals(Convert.ToString(Session["Role"]), "User", StringComparison.OrdinalIgnoreCase))
            {
                Session.Clear();
                Response.Redirect("~/Guest_HTML/Login.aspx", true);
                return;
            }

            BindUserHeader();

            string currentPage = System.IO.Path.GetFileName(
                Request.Url.AbsolutePath
            );
            lnkDashboard.Attributes["class"] = "sidebar-link";
            lnkProducts.Attributes["class"] = "sidebar-link";
            lnkGovernmentSchemes.Attributes["class"] = "sidebar-link";
            lnkFinancialLiteracy.Attributes["class"] = "sidebar-link";
            lnkNotifications.Attributes["class"] = "sidebar-link";
            lnkMyProfile.Attributes["class"] = "sidebar-link";
            lnkSettings.Attributes["class"] = "sidebar-link";
            lnkCourses.Attributes["class"] = "sidebar-link";


            if (currentPage == "User_home_page.aspx")
            {
                lnkDashboard.Attributes["class"] = "sidebar-link active";
            }
            else if (currentPage == "User_My_Products.aspx" || currentPage == "User_Add_Product.aspx")
            {
                lnkProducts.Attributes["class"] = "sidebar-link active";
            }
            else if (currentPage == "User_Government_Schemes.aspx")
            {
                lnkGovernmentSchemes.Attributes["class"] = "sidebar-link active";
            }
            else if (currentPage == "User_Financial_Literacy.aspx")
            {
                lnkFinancialLiteracy.Attributes["class"] = "sidebar-link active";
            }
            else if (currentPage == "User_Notifications.aspx")
            {
                lnkNotifications.Attributes["class"] = "sidebar-link active";
            }
            else if (currentPage == "User_My_Profile.aspx" || currentPage == "User_Edit_Profile.aspx")
            {
                lnkMyProfile.Attributes["class"] = "sidebar-link active";
            }
            else if (currentPage == "User_Change_Password.aspx")
            {
                lnkSettings.Attributes["class"] = "sidebar-link active";
            }
            else if (currentPage == "User_Courses.aspx")
            {
                lnkCourses.Attributes["class"] = "sidebar-link active";
            }

        }

        private void BindUserHeader()
        {
            string userName = Convert.ToString(Session["UserName"]).Trim();
            lblHeaderUserName.Text = Server.HtmlEncode(userName);
            lblHeaderInitial.Text = Server.HtmlEncode(
                string.IsNullOrEmpty(userName) ? "U" : userName.Substring(0, 1).ToUpperInvariant());

            lblUnreadNotificationCount.Visible = false;
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(1) FROM UserNotifications WHERE UserId=@UserId AND IsRead=0", con))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = Convert.ToInt32(Session["UserId"]);
                    con.Open();
                    int unreadCount = Convert.ToInt32(cmd.ExecuteScalar());
                    if (unreadCount > 0)
                    {
                        lblUnreadNotificationCount.Text = unreadCount > 99 ? "99+" : unreadCount.ToString();
                        lblUnreadNotificationCount.Visible = true;
                    }
                }
            }
            catch (SqlException)
            {
                // Keep the shared navigation usable if the notification query fails.
                lblUnreadNotificationCount.Visible = false;
            }
        }
    }
}
