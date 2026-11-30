
using System;
using System.Data;
using System.Data.SqlClient;
using Empower_Her_1.Database;

namespace Empower_Her_1.User_HTML
{
    public partial class User_Change_Password : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            Page.Validate();
            if (!Page.IsValid) return;
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT PasswordHash FROM Users WHERE UserId=@Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = Convert.ToInt32(Session["UserId"]);
                    con.Open();
                    string hash = Convert.ToString(cmd.ExecuteScalar());
                    if (!PasswordHasher.VerifyPassword(CP.Text, hash))
                    {
                        lblSuccessMessage.ForeColor = System.Drawing.Color.Red;
                        lblSuccessMessage.Text = "Current password is incorrect.";
                        return;
                    }
                }
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand("UPDATE Users SET PasswordHash=@Hash WHERE UserId=@Id", con))
                {
                    cmd.Parameters.Add("@Hash", SqlDbType.NVarChar, 255).Value = PasswordHasher.HashPassword(Np.Text);
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = Convert.ToInt32(Session["UserId"]);
                    con.Open(); cmd.ExecuteNonQuery();
                }
                lblSuccessMessage.ForeColor = System.Drawing.Color.Green;
                lblSuccessMessage.Text = "Password updated successfully.";
                CP.Text = "";
                Np.Text = "";
                Cnp.Text = "";
            }
            catch (SqlException) { lblSuccessMessage.ForeColor = System.Drawing.Color.Red; lblSuccessMessage.Text = "Unable to update your password. Please try again."; }
        }
    }
}
