
using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Empower_Her_1
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            string name = txtFullName.Text.Trim();
            string city = txtVillageCity.Text.Trim();
            string email = txtEmail.Text.Trim();
            string mobile = txtMobile.Text.Trim();
            string password = txtPassword.Text;

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string checkQuery = @"SELECT COUNT(*) FROM Users
                                          WHERE Email = @Email OR MobileNumber = @Mobile";

                    using (SqlCommand checkCmd =
                        new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.Add(
                            "@Email", SqlDbType.NVarChar, 150).Value = email;
                        checkCmd.Parameters.Add(
                            "@Mobile", SqlDbType.NVarChar, 20).Value = mobile;

                        int count = Convert.ToInt32(
                            checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            lblRegisterMessage.Text =
                                "This email or mobile number is already registered.";
                            return;
                        }
                    }

                    // Hash password before storing it
                    string passwordHash =
                        PasswordHasher.HashPassword(password);

                    // Insert new user
                    string insertQuery = @"
                        INSERT INTO Users
                        (
                            FullName,
                            Email,
                            PasswordHash,
                            MobileNumber,
                            VillageCity,
                            Role,
                            Status
                        )
                        VALUES
                        (
                            @Name,
                            @Email,
                            @PasswordHash,
                            @Mobile,
                            @City,
                            'User',
                            'Active'
                        )";

                    using (SqlCommand cmd =
                        new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.Add(
                            "@Name", SqlDbType.NVarChar, 100).Value = name;

                        cmd.Parameters.Add(
                            "@Email", SqlDbType.NVarChar, 150).Value = email;

                        cmd.Parameters.Add(
                            "@PasswordHash", SqlDbType.NVarChar, 255)
                            .Value = passwordHash;

                        cmd.Parameters.Add(
                            "@Mobile", SqlDbType.NVarChar, 20).Value = mobile;

                        cmd.Parameters.Add(
                            "@City", SqlDbType.NVarChar, 100).Value = city;

                        int rows = cmd.ExecuteNonQuery();

                        lblRegisterMessage.ForeColor =
                            System.Drawing.Color.Green;

                        if (rows == 1)
                        {
                            lblRegisterMessage.ForeColor =
                                System.Drawing.Color.Green;
                            lblRegisterMessage.Text = "Registration successful. You can now log in.";
                            txtFullName.Text = txtVillageCity.Text = txtEmail.Text = txtMobile.Text = "";
                        }
                    }
                }

                //Response.Redirect("~/Guest_HTML/Login.aspx");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    lblRegisterMessage.Text =
                        "This email or mobile number is already registered.";
                }
                else
                {
                    lblRegisterMessage.Text = "Unable to complete registration. Please try again.";
                }
            }
            catch (Exception)
            {
                lblRegisterMessage.Text = "Unable to complete registration. Please try again.";
            }
        }
    }
}
