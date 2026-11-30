
using Empower_Her_1.Database;
using System;
using System.Data.SqlClient;

namespace Empower_Her_1
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Showing the login page must always allow the visitor to enter
            // credentials. Clear any prior role/session on the initial GET so
            // an existing admin session cannot bypass the login form.
            if (!IsPostBack && Session["UserId"] != null)
            {
                Session.Clear();
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            string emailOrMobile = txtEmailMobile.Text.Trim();
            string password = txtPassword.Text;

            lblLoginError.Visible = false;

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string sql = @"
                        SELECT UserId, FullName, Role, PasswordHash
                        FROM Users
                        WHERE (Email = @Login OR MobileNumber = @Login)
                          AND Status = 'Active'";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@Login", emailOrMobile);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedHash =
                                    reader["PasswordHash"].ToString();

                                bool passwordCorrect =
                                    PasswordHasher.VerifyPassword(
                                        password, storedHash);

                                if (passwordCorrect)
                                {
                                    string userId =
                                        reader["UserId"].ToString();

                                    string userName =
                                        reader["FullName"].ToString();

                                    string role =
                                        reader["Role"].ToString();

                                    Session["UserId"] = userId;
                                    Session["UserName"] = userName;
                                    Session["Role"] = role;

                                    reader.Close();

                                    if (role == "Admin")
                                    {
                                        Response.Redirect(
                                            "~/Admin_HTML/Admin_home_page.aspx");
                                    }
                                    else
                                    {
                                        Response.Redirect(
                                            "~/User_HTML/User_home_page.aspx");
                                    }

                                    return;
                                }
                            }
                        }
                    }
                }

                lblLoginError.Text =
                    "Invalid email/mobile or password, or account is inactive.";

                lblLoginError.Visible = true;
            }
            catch (SqlException)
            {
                lblLoginError.Text = "Unable to connect to the account database. Please try again later.";
                lblLoginError.Visible = true;
            }
        }
    }
}
