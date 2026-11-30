using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Empower_Her_1.User_HTML
{
    public partial class User_Notifications : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) BindNotifications(); }

        private void BindNotifications()
        {
            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"SELECT n.Title, n.Message, n.CreatedOn
                FROM UserNotifications un INNER JOIN Notifications n ON n.NotificationId=un.NotificationId
                WHERE un.UserId=@UserId ORDER BY n.CreatedOn DESC", con))
            {
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = Convert.ToInt32(Session["UserId"]);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable table = new DataTable(); adapter.Fill(table);
                    rptNotifications.DataSource = table; rptNotifications.DataBind();
                    lblNotificationsMessage.Text = table.Rows.Count == 0 ? "No notifications yet." : "";
                }
            }
        }
    }
}
