using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Empower_Her_1.User_HTML
{
    public partial class User_Courses : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) BindCourses(); }

        private void BindCourses()
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"SELECT c.CourseId, c.CourseTitle, ISNULL(c.Category,'') Category,
                ISNULL(c.Description,'') Description, ISNULL(c.ThumbnailUrl,'../User_Images/courses_image1.jpg.png') ThumbnailUrl,
                ISNULL((SELECT TOP 1 VideoUrl FROM CourseLessons l WHERE l.CourseId=c.CourseId ORDER BY LessonNumber), '#') VideoUrl
                FROM Courses c WHERE c.Status='Active' AND (c.CourseTitle LIKE @Search OR ISNULL(c.Category,'') LIKE @Search)
                ORDER BY c.CreatedOn DESC", con))
            {
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 400).Value = "%" + txtSearch.Text.Trim() + "%";
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable(); da.Fill(table);
                    rptCourses.DataSource = table; rptCourses.DataBind();
                    lblCourseMessage.Text = table.Rows.Count == 0 ? "No courses are available yet." : "";
                }
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e) { BindCourses(); }

        protected void rptCourses_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Enroll") return;
            int courseId; if (!int.TryParse(Convert.ToString(e.CommandArgument), out courseId)) return;
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand("INSERT INTO CourseEnrollments(UserId,CourseId) SELECT @UserId,@CourseId WHERE EXISTS(SELECT 1 FROM Courses WHERE CourseId=@CourseId AND Status='Active')", con))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = Convert.ToInt32(Session["UserId"]);
                    cmd.Parameters.Add("@CourseId", SqlDbType.Int).Value = courseId;
                    con.Open();
                    if (cmd.ExecuteNonQuery() == 0) lblCourseMessage.Text = "This course is no longer available.";
                    else lblCourseMessage.Text = "You are enrolled in this course.";
                }
            }
            catch (SqlException ex) { lblCourseMessage.Text = ex.Number == 2627 ? "You are already enrolled in this course." : "Unable to enroll right now. Please try again."; }
            BindCourses();
        }
    }
}
