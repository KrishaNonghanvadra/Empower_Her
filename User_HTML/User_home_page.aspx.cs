using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Empower_Her_1.User_HTML
{
    public partial class User_home_page : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) LoadDashboard(); }

        private void LoadDashboard()
        {
            int userId = Convert.ToInt32(Session["UserId"]);
            litUserName.Text = Server.HtmlEncode(Convert.ToString(Session["UserName"]));
            using (SqlConnection con = DBConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(@"SELECT
                    (SELECT COUNT(*) FROM CourseEnrollments WHERE UserId=@UserId) Enrollments,
                    (SELECT COUNT(*) FROM Products WHERE SellerId=@UserId) Products,
                    (SELECT COUNT(*) FROM GovernmentSchemes WHERE Status='Active') Schemes,
                    (SELECT COUNT(*) FROM Courses WHERE Status='Active') Courses", con))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId; con.Open(); using (SqlDataReader r = cmd.ExecuteReader())
                    { if (r.Read()) { litEnrollments.Text = r["Enrollments"].ToString(); litProducts.Text = r["Products"].ToString(); litSchemes.Text = r["Schemes"].ToString(); litCourses.Text = r["Courses"].ToString(); } }
                }
                using (SqlCommand cmd = new SqlCommand(@"SELECT TOP 1 c.CourseTitle,c.Description FROM CourseEnrollments e
                    INNER JOIN Courses c ON c.CourseId=e.CourseId WHERE e.UserId=@UserId ORDER BY e.EnrollmentDate DESC", con))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read()) { litLatestCourse.Text = Server.HtmlEncode(Convert.ToString(r["CourseTitle"])); litLatestCourseDescription.Text = Server.HtmlEncode(Convert.ToString(r["Description"])); }
                        else { litLatestCourse.Text = "Find your next course"; litLatestCourseDescription.Text = "Browse current learning opportunities."; }
                    }
                }
                using (SqlCommand cmd = new SqlCommand(@"SELECT TOP 3 n.Message,n.CreatedOn FROM UserNotifications un
                    INNER JOIN Notifications n ON n.NotificationId=un.NotificationId WHERE un.UserId=@UserId ORDER BY n.CreatedOn DESC", con))
                {
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { DataTable t = new DataTable(); da.Fill(t); rptRecentNotifications.DataSource = t; rptRecentNotifications.DataBind(); }
                }
            }
        }
    }
}
