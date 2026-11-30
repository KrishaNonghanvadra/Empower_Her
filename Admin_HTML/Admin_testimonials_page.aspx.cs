using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Empower_Her_1.Admin_HTML
{
    public partial class Admin_testimonials_page : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) BindTestimonials(); }
        private void BindTestimonials()
        {
            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"SELECT TestimonialId Id,DisplayName UserName,Feedback,
                CASE WHEN Rating IS NULL THEN 'Unrated' ELSE CONVERT(nvarchar(5),Rating)+'/5' END Rating,
                Status
                FROM Testimonials WHERE DisplayName LIKE @Search OR Feedback LIKE @Search OR Status LIKE @Search
                ORDER BY CreatedOn DESC", con))
            {
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 400).Value = "%" + txtSearch.Text.Trim() + "%";
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { DataTable t = new DataTable(); da.Fill(t); gvTestimonials.DataSource = t; gvTestimonials.DataBind(); }
            }
        }
        protected void txtSearch_TextChanged(object sender, EventArgs e) { BindTestimonials(); }

        protected void btnAddTestimonial_Click(object sender, EventArgs e)
        {
            hfTestimonialId.Value = "";
            txtDisplayName.Text = "";
            txtLocation.Text = "";
            txtFeedback.Text = "";
            ddlRating.SelectedValue = "";
            ddlTestimonialStatus.SelectedValue = "Pending";
            lblTestimonialFormTitle.Text = "Add Testimonial";
            lblTestimonialFormError.Text = "";
            pnlTestimonialForm.Visible = true;
        }

        protected void btnSaveTestimonial_Click(object sender, EventArgs e)
        {
            pnlTestimonialForm.Visible = true;
            string displayName = txtDisplayName.Text.Trim();
            string feedback = txtFeedback.Text.Trim();
            if (displayName.Length == 0 || feedback.Length == 0)
            {
                lblTestimonialFormError.Text = "Name and feedback are required.";
                return;
            }

            byte rating;
            object ratingValue = byte.TryParse(ddlRating.SelectedValue, out rating)
                ? (object)rating
                : DBNull.Value;

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand(@"INSERT INTO Testimonials
                    (DisplayName, Location, Feedback, Rating, Status)
                    VALUES (@Name, @Location, @Feedback, @Rating, @Status)", con))
                {
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = displayName;
                    cmd.Parameters.Add("@Location", SqlDbType.NVarChar, 100).Value =
                        string.IsNullOrWhiteSpace(txtLocation.Text) ? (object)DBNull.Value : txtLocation.Text.Trim();
                    cmd.Parameters.Add("@Feedback", SqlDbType.NVarChar, -1).Value = feedback;
                    cmd.Parameters.Add("@Rating", SqlDbType.TinyInt).Value = ratingValue;
                    cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = ddlTestimonialStatus.SelectedValue;
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                pnlTestimonialForm.Visible = false;
                lblTestimonialMessage.Text = "Testimonial saved. Pending testimonials appear publicly after approval.";
                BindTestimonials();
            }
            catch (SqlException)
            {
                lblTestimonialFormError.Text = "Unable to save this testimonial. Check the details and try again.";
            }
        }

        protected void btnCancelTestimonial_Click(object sender, EventArgs e)
        {
            pnlTestimonialForm.Visible = false;
            lblTestimonialFormError.Text = "";
        }

        protected void gvTestimonials_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id; if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
            if (e.CommandName == "DeleteTestimonial")
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Testimonials WHERE TestimonialId=@Id", con))
                { cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id; con.Open(); cmd.ExecuteNonQuery(); }
            }
            else if (e.CommandName == "ToggleTestimonialStatus")
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand("UPDATE Testimonials SET Status=CASE WHEN Status='Approved' THEN 'Rejected' ELSE 'Approved' END WHERE TestimonialId=@Id", con))
                { cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id; con.Open(); cmd.ExecuteNonQuery(); }
            }
            BindTestimonials();
        }
    }
}
