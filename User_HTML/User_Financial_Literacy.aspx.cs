using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Empower_Her_1.User_HTML
{
    public partial class User_Financial_Literacy : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) LoadContent(); }

        private void LoadContent()
        {
            int topicCount = 0;
            using (SqlConnection con = DBConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SELECT TopicTitle,Category,ISNULL(Content,'') Content FROM FinancialLiteracyTopics WHERE Status='Active' ORDER BY CreatedOn DESC", con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable topics = new DataTable(); da.Fill(topics); topicCount = topics.Rows.Count; rptTopics.DataSource = topics; rptTopics.DataBind();
                }
                using (SqlCommand cmd = new SqlCommand(@"SELECT TOP 4 c.CourseTitle,
                    (SELECT COUNT(*) FROM CourseLessons l WHERE l.CourseId=c.CourseId) LessonCount
                    FROM Courses c WHERE c.Status='Active' AND (c.Category LIKE '%finance%' OR c.Category LIKE '%financial%')
                    ORDER BY c.CreatedOn DESC", con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable courses = new DataTable(); da.Fill(courses); rptCourses.DataSource = courses; rptCourses.DataBind();
                    if (topicCount == 0 && courses.Rows.Count == 0) lblFinancialMessage.Text = "Learning content will appear here when published by an administrator.";
                }
            }
        }
    }
}
