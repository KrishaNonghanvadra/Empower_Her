using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Empower_Her_1.Admin_HTML
{
    public partial class Admin_government_schemes_page : Page
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) BindSchemes(); }

        private void BindSchemes()
        {
            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"SELECT SchemeId Id,SchemeName,ISNULL(Category,'') Category,Status
                FROM GovernmentSchemes WHERE SchemeName LIKE @Search OR ISNULL(Category,'') LIKE @Search OR Status LIKE @Search
                ORDER BY CreatedOn DESC", con))
            {
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 400).Value = "%" + txtSearch.Text.Trim() + "%";
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { DataTable t = new DataTable(); da.Fill(t); gvSchemes.DataSource = t; gvSchemes.DataBind(); }
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e) { BindSchemes(); }
        protected void btnAddScheme_Click(object sender, EventArgs e) { ClearForm(); lblModalTitle.Text = "Add Government Scheme"; btnSaveScheme.Text = "Add Scheme"; SetReadOnly(false); pnlSchemeModal.Visible = true; }

        protected void gvSchemes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id; if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
            if (e.CommandName == "DeleteScheme")
            {
                try
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM GovernmentSchemes WHERE SchemeId=@Id", con))
                    { cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id; con.Open(); cmd.ExecuteNonQuery(); }
                    lblMessage.Text = "Scheme deleted.";
                }
                catch (SqlException ex) { lblMessage.Text = ex.Number == 547 ? "This scheme has applications and cannot be deleted." : "Unable to delete the scheme."; }
                BindSchemes(); return;
            }
            LoadScheme(id);
            if (e.CommandName == "ViewScheme") { lblModalTitle.Text = "View Government Scheme"; btnSaveScheme.Visible = false; SetReadOnly(true); }
            else if (e.CommandName == "EditScheme") { lblModalTitle.Text = "Edit Government Scheme"; btnSaveScheme.Text = "Update Scheme"; btnSaveScheme.Visible = true; SetReadOnly(false); }
            pnlSchemeModal.Visible = true;
        }

        private void LoadScheme(int id)
        {
            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("SELECT SchemeId,SchemeName,Category,Description,Status FROM GovernmentSchemes WHERE SchemeId=@Id", con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id; con.Open(); using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) { lblMessage.Text = "Scheme not found."; return; }
                    hfSchemeId.Value = id.ToString(); txtSchemeName.Text = Convert.ToString(r["SchemeName"]);
                    string category = Convert.ToString(r["Category"]);
                    if (ddlCategory.Items.FindByValue(category) == null) ddlCategory.Items.Add(new ListItem(category, category));
                    ddlCategory.SelectedValue = category; txtDescription.Text = Convert.ToString(r["Description"]); ddlStatus.SelectedValue = Convert.ToString(r["Status"]);
                }
            }
        }

        protected void btnSaveScheme_Click(object sender, EventArgs e)
        {
            Page.Validate("SchemeForm"); if (!Page.IsValid) { pnlSchemeModal.Visible = true; return; }
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = con; con.Open();
                    int id;
                    if (int.TryParse(hfSchemeId.Value, out id))
                    {
                        cmd.CommandText = "UPDATE GovernmentSchemes SET SchemeName=@Name,Category=@Category,Description=@Description,Status=@Status WHERE SchemeId=@Id";
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    }
                    else cmd.CommandText = "INSERT INTO GovernmentSchemes(SchemeName,Category,Description,Status) VALUES(@Name,@Category,@Description,@Status)";
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = txtSchemeName.Text.Trim();
                    cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value = ddlCategory.SelectedValue;
                    cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value = txtDescription.Text.Trim();
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = ddlStatus.SelectedValue;
                    cmd.ExecuteNonQuery();
                }
                pnlSchemeModal.Visible = false; lblMessage.Text = "Scheme saved."; BindSchemes();
            }
            catch (SqlException) { lblFormMessage.Text = "Unable to save the scheme. Check the fields and try again."; pnlSchemeModal.Visible = true; }
        }

        protected void btnCloseModal_Click(object sender, EventArgs e) { pnlSchemeModal.Visible = false; lblFormMessage.Text = ""; }
        private void ClearForm() { hfSchemeId.Value = ""; txtSchemeName.Text = ""; ddlCategory.SelectedIndex = 0; txtDescription.Text = ""; ddlStatus.SelectedValue = "Active"; lblFormMessage.Text = ""; btnSaveScheme.Visible = true; }
        private void SetReadOnly(bool value) { txtSchemeName.ReadOnly = value; ddlCategory.Enabled = !value; txtDescription.ReadOnly = value; ddlStatus.Enabled = !value; rfvSchemeName.Enabled = !value; rfvCategory.Enabled = !value; rfvDescription.Enabled = !value; }
    }
}
