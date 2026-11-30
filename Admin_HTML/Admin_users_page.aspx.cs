
using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Empower_Her_1.Admin_HTML
{
    public partial class Admin_users_page : Page
    {
        // ----------------------------------------------------------------
        // PAGE LOAD
        // ----------------------------------------------------------------
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindUsers();
            }
        }

        // ----------------------------------------------------------------
        // DISPLAY / SEARCH USERS
        // ----------------------------------------------------------------
        private void BindUsers()
        {
            string search = "%" + txtSearch.Text.Trim() + "%";

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        UserId  AS Id,
                        FullName AS Name,
                        Email,
                        ISNULL(MobileNumber, '') AS Phone,
                        JoinedOn,
                        Status
                    FROM Users
                    WHERE
                        FullName       LIKE @Search
                        OR Email       LIKE @Search
                        OR MobileNumber LIKE @Search
                        OR Status      LIKE @Search
                    ORDER BY UserId DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Search", search);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        gvUsers.DataSource = dt;
                        gvUsers.DataBind();
                    }
                }
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BindUsers();
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Text    = "";
            lblMessage.Text   = "";
            BindUsers();
        }

        // ----------------------------------------------------------------
        // OPEN ADD USER POPUP
        // ----------------------------------------------------------------
        protected void btnAddUser_Click(object sender, EventArgs e)
        {
            ClearForm();
            lblFormTitle.Text  = "Add User";
            btnSaveUser.Text   = "Add User";
            pnlUserForm.Visible  = true;
            pnlViewUser.Visible  = false;
        }

        // ----------------------------------------------------------------
        // SAVE (INSERT or UPDATE)
        // ----------------------------------------------------------------
        protected void btnSaveUser_Click(object sender, EventArgs e)
        {
            Page.Validate("UserForm");

            if (!Page.IsValid)
            {
                pnlUserForm.Visible = true;
                return;
            }

            string name   = txtName.Text.Trim();
            string email  = txtEmail.Text.Trim();
            string phone  = txtPhone.Text.Trim();
            string status = ddlStatus.SelectedValue;

            int editingId;
            bool isEditing = int.TryParse(hfUserId.Value, out editingId)
                             && editingId > 0;

            if (!isEditing && !System.Text.RegularExpressions.Regex.IsMatch(txtInitialPassword.Text, @"^(?=.*[A-Z])(?=.*[a-z])(?=.*[0-9])(?=.*[^A-Za-z0-9]).{8,}$"))
            {
                pnlUserForm.Visible = true;
                lblMessage.Text = "New users need a password with 8+ characters, uppercase, lowercase, number and symbol.";
                return;
            }

            // Prevent duplicate account identifiers.
            if (IsEmailOrMobileTaken(email, phone, isEditing ? editingId : (int?)null))
            {
                pnlUserForm.Visible = true;
                lblMessage.Text     = "";
                cvEmail.ErrorMessage = "This email or phone number is already registered.";
                cvEmail.IsValid     = false;
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    if (isEditing)
                    {
                        // UPDATE existing user
                        string sql = @"
                            UPDATE Users
                            SET FullName       = @Name,
                                Email          = @Email,
                                MobileNumber   = @Phone,
                                Status         = @Status,
                                PasswordHash   = CASE WHEN @PasswordHash IS NULL THEN PasswordHash ELSE @PasswordHash END
                            WHERE UserId = @UserId";

                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            cmd.Parameters.Add("@Name",   SqlDbType.NVarChar, 100).Value = name;
                            cmd.Parameters.Add("@Email",  SqlDbType.NVarChar, 150).Value = email;
                            cmd.Parameters.Add("@Phone",  SqlDbType.NVarChar, 20).Value  = phone;
                            cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value  = status;
                            cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = string.IsNullOrEmpty(txtInitialPassword.Text) ? (object)DBNull.Value : PasswordHasher.HashPassword(txtInitialPassword.Text);
                            cmd.Parameters.AddWithValue("@UserId", editingId);

                            int rows = cmd.ExecuteNonQuery();

                            if (rows == 0)
                            {
                                lblMessage.Text = "User not found.";
                                pnlUserForm.Visible = false;
                                BindUsers();
                                return;
                            }
                        }

                        lblMessage.Text = "✔ User updated successfully.";
                    }
                    else
                    {
                        // Store a password hash for admin-created accounts.
                        string sql = @"
                            INSERT INTO Users
                                (FullName, Email, PasswordHash, MobileNumber, Status, Role)
                            VALUES
                                (@Name, @Email, @PasswordHash, @Phone, @Status, 'User')";

                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            cmd.Parameters.Add("@Name",         SqlDbType.NVarChar, 100).Value  = name;
                            cmd.Parameters.Add("@Email",        SqlDbType.NVarChar, 150).Value  = email;
                            cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value  = PasswordHasher.HashPassword(txtInitialPassword.Text);
                            cmd.Parameters.Add("@Phone",        SqlDbType.NVarChar, 20).Value   = phone;
                            cmd.Parameters.Add("@Status",       SqlDbType.NVarChar, 20).Value   = status;

                            cmd.ExecuteNonQuery();
                        }

                        lblMessage.Text = "✔ User added successfully.";
                    }
                }

                pnlUserForm.Visible = false;
                ClearForm();
                BindUsers();
            }
            catch (SqlException ex)
            {
                lblMessage.Text = "Database error: " + ex.Message;
                pnlUserForm.Visible = true;
            }
        }

        // ----------------------------------------------------------------
        // GRID ACTIONS: VIEW / EDIT / DELETE
        // ----------------------------------------------------------------
        protected void gvUsers_RowCommand(
            object sender, GridViewCommandEventArgs e)
        {
            int userId;

            if (!int.TryParse(
                    Convert.ToString(e.CommandArgument), out userId))
                return;

            lblMessage.Text = "";

            if (e.CommandName == "ViewUser")
            {
                LoadUserIntoView(userId);
            }
            else if (e.CommandName == "EditUser")
            {
                LoadUserIntoForm(userId);
            }
            else if (e.CommandName == "DeleteUser")
            {
                DeleteUser(userId);
            }
        }

        // ----------------------------------------------------------------
        // LOAD USER FOR VIEW POPUP
        // ----------------------------------------------------------------
        private void LoadUserIntoView(int userId)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string sql = @"
                    SELECT UserId, FullName, Email,
                           ISNULL(MobileNumber,'') AS MobileNumber,
                           JoinedOn, Status
                    FROM   Users
                    WHERE  UserId = @UserId";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    con.Open();

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            lblViewId.Text     = r["UserId"].ToString();
                            lblViewName.Text   = r["FullName"].ToString();
                            lblViewEmail.Text  = r["Email"].ToString();
                            lblViewPhone.Text  = r["MobileNumber"].ToString();
                            lblViewJoined.Text = Convert.ToDateTime(
                                r["JoinedOn"]).ToString("dd-MM-yyyy");
                            lblViewStatus.Text = r["Status"].ToString();
                        }
                        else
                        {
                            lblMessage.Text = "User not found.";
                            return;
                        }
                    }
                }
            }

            pnlUserForm.Visible = false;
            pnlViewUser.Visible = true;
        }

        // ----------------------------------------------------------------
        // LOAD USER FOR EDIT POPUP
        // ----------------------------------------------------------------
        private void LoadUserIntoForm(int userId)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string sql = @"
                    SELECT UserId, FullName, Email,
                           ISNULL(MobileNumber,'') AS MobileNumber, Status
                    FROM   Users
                    WHERE  UserId = @UserId";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    con.Open();

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read())
                        {
                            lblMessage.Text = "User not found.";
                            BindUsers();
                            return;
                        }

                        hfUserId.Value        = r["UserId"].ToString();
                        txtName.Text          = r["FullName"].ToString();
                        txtEmail.Text         = r["Email"].ToString();
                        txtPhone.Text         = r["MobileNumber"].ToString();
                        ddlStatus.SelectedValue = r["Status"].ToString();
                    }
                }
            }

            lblFormTitle.Text   = "Edit User";
            btnSaveUser.Text    = "Update User";
            pnlViewUser.Visible = false;
            pnlUserForm.Visible = true;
        }

        // ----------------------------------------------------------------
        // DELETE USER
        // ----------------------------------------------------------------
        private void DeleteUser(int userId)
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string sql = "DELETE FROM Users WHERE UserId = @UserId";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                pnlUserForm.Visible = false;
                pnlViewUser.Visible = false;
                lblMessage.Text     = "✔ User deleted successfully.";
                BindUsers();
            }
            catch (SqlException ex)
            {
                // Error number 547 = FK constraint violation
                if (ex.Number == 547)
                {
                    lblMessage.Text =
                        "⚠ Cannot delete: this user has existing products or records. " +
                        "Please remove them first.";
                }
                else
                {
                    lblMessage.Text = "Database error: " + ex.Message;
                }
            }
        }

        // ----------------------------------------------------------------
        // DUPLICATE EMAIL CHECK
        // ----------------------------------------------------------------
        private bool IsEmailOrMobileTaken(string email, string phone, int? excludeUserId)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string sql = excludeUserId.HasValue
                    ? "SELECT COUNT(1) FROM Users WHERE (Email = @Email OR MobileNumber = @Phone) AND UserId <> @ExcludeId"
                    : "SELECT COUNT(1) FROM Users WHERE Email = @Email OR MobileNumber = @Phone";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;
                    cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = phone;

                    if (excludeUserId.HasValue)
                        cmd.Parameters.AddWithValue("@ExcludeId", excludeUserId.Value);

                    con.Open();
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        // ----------------------------------------------------------------
        // HELPERS
        // ----------------------------------------------------------------
        protected void btnCancelForm_Click(object sender, EventArgs e)
        {
            pnlUserForm.Visible = false;
            ClearForm();
        }

        protected void btnCloseView_Click(object sender, EventArgs e)
        {
            pnlViewUser.Visible = false;
        }

        private void ClearForm()
        {
            hfUserId.Value          = "";
            txtName.Text            = "";
            txtEmail.Text           = "";
            txtPhone.Text           = "";
            txtInitialPassword.Text = "";
            ddlStatus.SelectedValue = "Active";
        }
    }
}
