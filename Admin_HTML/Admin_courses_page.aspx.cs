using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Empower_Her_1.Admin_HTML
{
    public partial class Admin_courses_page : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindCourses();
        }

        private void BindCourses()
        {
            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT c.CourseId AS Id, c.CourseTitle, ISNULL(c.Category,'') AS Category,
                       (SELECT COUNT(*) FROM CourseLessons l WHERE l.CourseId=c.CourseId) AS Lessons,
                       (SELECT COUNT(*) FROM CourseEnrollments e WHERE e.CourseId=c.CourseId) AS Enrolled,
                       c.Status
                FROM Courses c
                WHERE c.CourseTitle LIKE @Search OR ISNULL(c.Category,'') LIKE @Search OR c.Status LIKE @Search
                ORDER BY c.CreatedOn DESC", con))
            {
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 400).Value = "%" + txtSearch.Text.Trim() + "%";
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    gvCourses.DataSource = table;
                    gvCourses.DataBind();
                }
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e) { BindCourses(); }

        protected void btnAddCourse_Click(object sender, EventArgs e)
        {
            hfCourseId.Value = ""; txtCourseTitle.Text = txtCourseCategory.Text = txtCourseDescription.Text = "";
            ddlCourseStatus.SelectedValue = "Active"; lblCourseFormTitle.Text = "Add Course"; lblCourseFormMessage.Text = "";
            pnlCourseForm.Visible = true;
        }

        protected void gvCourses_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
            if (e.CommandName == "DeleteCourse")
            {
                try
                {
                    using (SqlConnection con = DBConnection.GetConnection())
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Courses WHERE CourseId=@Id", con))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                    lblMessage.Text = "Course deleted.";
                }
                catch (SqlException ex) { lblMessage.Text = ex.Number == 547 ? "This course has lessons or enrollments and cannot be deleted." : "Unable to delete the course."; }
                BindCourses();
            }
            else if (e.CommandName == "EditCourse")
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT CourseTitle,Category,Description,Status FROM Courses WHERE CourseId=@Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id; con.Open(); using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) { lblMessage.Text = "Course not found."; return; }
                        hfCourseId.Value = id.ToString(); txtCourseTitle.Text = Convert.ToString(r["CourseTitle"]);
                        txtCourseCategory.Text = Convert.ToString(r["Category"]); txtCourseDescription.Text = Convert.ToString(r["Description"]);
                        ddlCourseStatus.SelectedValue = Convert.ToString(r["Status"]);
                    }
                }
                lblCourseFormTitle.Text = "Edit Course"; lblCourseFormMessage.Text = ""; pnlCourseForm.Visible = true;
            }
        }

        protected void btnSaveCourse_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCourseTitle.Text)) { pnlCourseForm.Visible = true; lblCourseFormMessage.Text = "Course title is required."; return; }
            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;
                int id;
                if (int.TryParse(hfCourseId.Value, out id))
                {
                    cmd.CommandText = "UPDATE Courses SET CourseTitle=@Title,Category=@Category,Description=@Description,Status=@Status WHERE CourseId=@Id";
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                }
                else cmd.CommandText = "INSERT INTO Courses(CourseTitle,Category,Description,Status) VALUES(@Title,@Category,@Description,@Status)";
                cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = txtCourseTitle.Text.Trim();
                cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(txtCourseCategory.Text) ? (object)DBNull.Value : txtCourseCategory.Text.Trim();
                cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value = string.IsNullOrWhiteSpace(txtCourseDescription.Text) ? (object)DBNull.Value : txtCourseDescription.Text.Trim();
                cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = ddlCourseStatus.SelectedValue;
                con.Open(); cmd.ExecuteNonQuery();
            }
            pnlCourseForm.Visible = false; lblMessage.Text = "Course saved."; BindCourses();
        }

        protected void btnCancelCourse_Click(object sender, EventArgs e) { pnlCourseForm.Visible = false; }
    }
}
