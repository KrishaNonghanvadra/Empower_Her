using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Empower_Her_1.User_HTML
{
    public partial class User_Government_Schemes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) BindSchemes(); }

        private void BindSchemes()
        {
            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"SELECT SchemeId,SchemeName,ISNULL(Category,'') Category,ISNULL(Description,'') Description
                FROM GovernmentSchemes WHERE Status='Active' AND (SchemeName LIKE @Search OR ISNULL(Category,'') LIKE @Search OR ISNULL(Description,'') LIKE @Search)
                ORDER BY CreatedOn DESC", con))
            {
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 400).Value = "%" + txtSearch.Text.Trim() + "%";
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable(); da.Fill(table); rptSchemes.DataSource = table; rptSchemes.DataBind();
                    lblSchemeMessage.Text = table.Rows.Count == 0 ? "No active schemes are available." : "";
                }
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e) { BindSchemes(); }

        protected void rptSchemes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Apply") return;
            int schemeId; if (!int.TryParse(Convert.ToString(e.CommandArgument), out schemeId)) return;
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand("INSERT INTO SchemeApplications(UserId,SchemeId) SELECT @UserId,@SchemeId WHERE EXISTS(SELECT 1 FROM GovernmentSchemes WHERE SchemeId=@SchemeId AND Status='Active')", con))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = Convert.ToInt32(Session["UserId"]);
                    cmd.Parameters.Add("@SchemeId", SqlDbType.Int).Value = schemeId;
                    con.Open();
                    lblSchemeMessage.Text = cmd.ExecuteNonQuery() == 0 ? "This scheme is no longer active." : "Your application has been recorded.";
                }
            }
            catch (SqlException ex) { lblSchemeMessage.Text = ex.Number == 2627 ? "You have already applied for this scheme." : "Unable to record your application. Please try again."; }
        }
    }
}
