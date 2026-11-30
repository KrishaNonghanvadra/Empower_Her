using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Empower_Her_1.Admin_HTML
{
    public partial class Admin_financial_literacy_page : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) BindTopics(); }

        private void BindTopics()
        {
            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"SELECT TopicId AS Id, TopicTitle, Category, Status
                FROM FinancialLiteracyTopics
                WHERE TopicTitle LIKE @Search OR Category LIKE @Search OR Status LIKE @Search
                ORDER BY CreatedOn DESC", con))
            {
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 400).Value = "%" + txtSearch.Text.Trim() + "%";
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable(); adapter.Fill(table);
                    gvTopics.DataSource = table; gvTopics.DataBind();
                }
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e) { BindTopics(); }
        protected void btnAddTopic_Click(object sender, EventArgs e)
        {
            hfTopicId.Value = ""; txtTopicTitle.Text = txtTopicCategory.Text = txtTopicContent.Text = "";
            ddlTopicStatus.SelectedValue = "Active"; lblTopicFormTitle.Text = "Add Topic"; lblTopicFormMessage.Text = ""; pnlTopicForm.Visible = true;
        }

        protected void gvTopics_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id; if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
            if (e.CommandName == "DeleteTopic")
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM FinancialLiteracyTopics WHERE TopicId=@Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id; con.Open(); cmd.ExecuteNonQuery();
                }
                lblMessage.Text = "Topic deleted."; BindTopics();
            }
            else if (e.CommandName == "EditTopic")
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT TopicTitle,Category,Content,Status FROM FinancialLiteracyTopics WHERE TopicId=@Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id; con.Open(); using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) { lblMessage.Text = "Topic not found."; return; }
                        hfTopicId.Value = id.ToString(); txtTopicTitle.Text = Convert.ToString(r["TopicTitle"]);
                        txtTopicCategory.Text = Convert.ToString(r["Category"]); txtTopicContent.Text = Convert.ToString(r["Content"]);
                        ddlTopicStatus.SelectedValue = Convert.ToString(r["Status"]);
                    }
                }
                lblTopicFormTitle.Text = "Edit Topic"; lblTopicFormMessage.Text = ""; pnlTopicForm.Visible = true;
            }
        }

        protected void btnSaveTopic_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTopicTitle.Text) || string.IsNullOrWhiteSpace(txtTopicCategory.Text))
            { pnlTopicForm.Visible = true; lblTopicFormMessage.Text = "Title and category are required."; return; }
            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con; int id;
                if (int.TryParse(hfTopicId.Value, out id))
                { cmd.CommandText = "UPDATE FinancialLiteracyTopics SET TopicTitle=@Title,Category=@Category,Content=@Content,Status=@Status WHERE TopicId=@Id"; cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id; }
                else cmd.CommandText = "INSERT INTO FinancialLiteracyTopics(TopicTitle,Category,Content,Status) VALUES(@Title,@Category,@Content,@Status)";
                cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = txtTopicTitle.Text.Trim();
                cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value = txtTopicCategory.Text.Trim();
                cmd.Parameters.Add("@Content", SqlDbType.NVarChar, -1).Value = string.IsNullOrWhiteSpace(txtTopicContent.Text) ? (object)DBNull.Value : txtTopicContent.Text.Trim();
                cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = ddlTopicStatus.SelectedValue;
                con.Open(); cmd.ExecuteNonQuery();
            }
            pnlTopicForm.Visible = false; lblMessage.Text = "Topic saved."; BindTopics();
        }
        protected void btnCancelTopic_Click(object sender, EventArgs e) { pnlTopicForm.Visible = false; }
    }
}
