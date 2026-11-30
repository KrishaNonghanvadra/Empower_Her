using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Empower_Her_1.Database;
using System.Data.SqlClient;

namespace Empower_Her_1.Admin_HTML
{
    public partial class Admin_home_page : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadDashboard();
        }

        private void LoadDashboard()
        {
            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"SELECT
                (SELECT COUNT(*) FROM Users) UsersCount,
                (SELECT COUNT(*) FROM Products) ProductsCount,
                (SELECT COUNT(*) FROM GovernmentSchemes) SchemesCount,
                (SELECT COUNT(*) FROM Courses) CoursesCount,
                (SELECT COUNT(*) FROM FinancialLiteracyTopics) TopicsCount,
                (SELECT COUNT(*) FROM Notifications) NotificationsCount,
                (SELECT COUNT(*) FROM Testimonials) TestimonialsCount", con))
            {
                con.Open(); using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return;
                    litUsers.Text = r["UsersCount"].ToString(); litProducts.Text = r["ProductsCount"].ToString();
                    litSchemes.Text = r["SchemesCount"].ToString(); litCourses.Text = r["CoursesCount"].ToString();
                    litTopics.Text = r["TopicsCount"].ToString(); litNotifications.Text = r["NotificationsCount"].ToString();
                    litTestimonials.Text = r["TestimonialsCount"].ToString();
                }
            }
        }
    }
}
