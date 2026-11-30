using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Empower_Her_1.User_HTML
{
    public partial class User_Edit_Profile : System.Web.UI.Page
    {
        private int UserId { get { return Convert.ToInt32(Session["UserId"]); } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadProfile();
        }

        private void LoadProfile()
        {
            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("SELECT FullName,Email,MobileNumber,Gender,DateOfBirth,VillageCity,State,Pincode FROM Users WHERE UserId=@Id", con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = UserId;
                con.Open(); using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return;
                    txtName.Text = Convert.ToString(r["FullName"]);
                    txtEmail.Text = Convert.ToString(r["Email"]);
                    txtMobile.Text = Convert.ToString(r["MobileNumber"]);
                    txtGender.Text = Convert.ToString(r["Gender"]);
                    if (r["DateOfBirth"] != DBNull.Value) txtDateOfBirth.Text = Convert.ToDateTime(r["DateOfBirth"]).ToString("yyyy-MM-dd");
                    txtCity.Text = Convert.ToString(r["VillageCity"]);
                    txtState.Text = Convert.ToString(r["State"]);
                    txtPincode.Text = Convert.ToString(r["Pincode"]);
                }
            }
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim(), email = txtEmail.Text.Trim();
            if (name.Length == 0 || email.Length == 0) { lblProfileMessage.Text = "Name and email are required."; return; }
            DateTime birthDate;
            object dob = DateTime.TryParseExact(txtDateOfBirth.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate) ? (object)birthDate : DBNull.Value;
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(@"UPDATE Users SET FullName=@Name, Email=@Email, MobileNumber=@Mobile,
                        Gender=@Gender, DateOfBirth=@DOB, VillageCity=@City, State=@State, Pincode=@Pincode WHERE UserId=@Id", con))
                    {
                        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;
                        cmd.Parameters.Add("@Mobile", SqlDbType.NVarChar, 20).Value = (object)txtMobile.Text.Trim() ?? DBNull.Value;
                        cmd.Parameters.Add("@Gender", SqlDbType.NVarChar, 20).Value = (object)txtGender.Text.Trim() ?? DBNull.Value;
                        cmd.Parameters.Add("@DOB", SqlDbType.Date).Value = dob;
                        cmd.Parameters.Add("@City", SqlDbType.NVarChar, 100).Value = (object)txtCity.Text.Trim() ?? DBNull.Value;
                        cmd.Parameters.Add("@State", SqlDbType.NVarChar, 100).Value = (object)txtState.Text.Trim() ?? DBNull.Value;
                        cmd.Parameters.Add("@Pincode", SqlDbType.NVarChar, 10).Value = (object)txtPincode.Text.Trim() ?? DBNull.Value;
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = UserId;
                        cmd.ExecuteNonQuery();
                    }
                }
                Session["UserName"] = name;
                Response.Redirect("User_My_Profile.aspx", true);
            }
            catch (SqlException ex)
            {
                lblProfileMessage.Text = ex.Number == 2627 || ex.Number == 2601 ? "That email address is already in use." : "Unable to save your profile. Please try again.";
            }
        }
    }
}
