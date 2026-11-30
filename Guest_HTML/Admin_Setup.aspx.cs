using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Security;

namespace Empower_Her_1
{
    public partial class Admin_Setup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!CanUseSetup()) pnlSetupForm.Visible = false;
        }

        private bool CanUseSetup()
        {
            if (!Request.IsLocal)
            {
                lblSetupMessage.Text = "Administrator setup is available only from this computer.";
                return false;
            }
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM Users WHERE Role='Admin' AND Status='Active'", con))
                {
                    con.Open();
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        lblSetupMessage.Text = "An active Admin account already exists. This one-time setup is closed. Sign in to open the admin panel.";
                        return false;
                    }
                }
                return true;
            }
            catch (SqlException)
            {
                lblSetupMessage.Text = "The account database is unavailable. Start the app locally and try again.";
                return false;
            }
        }

        protected void btnPromote_Click(object sender, EventArgs e)
        {
            if (!CanUseSetup()) { pnlSetupForm.Visible = false; return; }
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            if (email.Length == 0 || password.Length == 0)
            {
                lblSetupMessage.Text = "Enter the registered email and current password.";
                return;
            }

            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        using (SqlCommand check = new SqlCommand("SELECT COUNT(1) FROM Users WITH (UPDLOCK,HOLDLOCK) WHERE Role='Admin' AND Status='Active'", con, tx))
                        {
                            if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                            {
                                tx.Rollback(); pnlSetupForm.Visible = false;
                                lblSetupMessage.Text = "An active Admin account already exists. This one-time setup is closed.";
                                return;
                            }
                        }

                        int userId = 0; string userName = null, passwordHash = null;
                        using (SqlCommand getUser = new SqlCommand("SELECT UserId,FullName,PasswordHash FROM Users WITH (UPDLOCK,HOLDLOCK) WHERE Email=@Email AND Role='User' AND Status='Active'", con, tx))
                        {
                            getUser.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;
                            using (SqlDataReader reader = getUser.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    userId = Convert.ToInt32(reader["UserId"]);
                                    userName = Convert.ToString(reader["FullName"]);
                                    passwordHash = Convert.ToString(reader["PasswordHash"]);
                                }
                            }
                        }

                        if (userId == 0)
                        {
                            tx.Rollback();
                            lblSetupMessage.Text = "The account could not be verified. Check the email and password.";
                            return;
                        }

                        if (!PasswordHasher.VerifyPassword(password, passwordHash))
                        {
                            tx.Rollback(); lblSetupMessage.Text = "The account could not be verified. Check the email and password."; return;
                        }

                        using (SqlCommand promote = new SqlCommand("UPDATE Users SET Role='Admin' WHERE UserId=@UserId AND Role='User' AND Status='Active'", con, tx))
                        {
                            promote.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                            if (promote.ExecuteNonQuery() != 1) { tx.Rollback(); lblSetupMessage.Text = "Unable to set up the admin account. Please retry."; return; }
                        }
                        tx.Commit();

                        Session.Clear();
                        Session["UserId"] = userId;
                        Session["UserName"] = userName;
                        Session["Role"] = "Admin";
                        Response.Redirect("~/Admin_HTML/Admin_home_page.aspx", true);
                    }
                    catch (SqlException)
                    {
                        if (tx.Connection != null) tx.Rollback();
                        lblSetupMessage.Text = "Unable to set up the admin account. Please retry.";
                    }
                    catch (Exception)
                    {
                        if (tx.Connection != null) tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
