using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Empower_Her_1.Admin_HTML
{
    public partial class Admin_notifications_page : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) { ddlType.SelectedValue = "General"; ddlSendTo.SelectedValue = "All Users"; } }

        protected void btnOpenNotification_Click(object sender, EventArgs e)
        {
            lblResult.Text = "";
            pnlNotificationModal.Visible = true;
        }

        protected void btnCancelNotification_Click(object sender, EventArgs e)
        {
            pnlNotificationModal.Visible = false;
            lblResult.Text = "";
        }

        protected void btnSendNotification_Click(object sender, EventArgs e)
        {
            pnlNotificationModal.Visible = true;
            string title = txtTitle.Text.Trim(), message = txtMessage.Text.Trim();
            if (title.Length == 0 || message.Length == 0) { lblResult.Text = "Enter both a title and message."; return; }
            string audience = ddlSendTo.SelectedValue;
            string sendTo = audience == "All Users" ? "All Users" : "Selected Users";
            using (SqlConnection con = DBConnection.GetConnection())
            {
                con.Open(); SqlTransaction tx = con.BeginTransaction();
                try
                {
                    int notificationId;
                    using (SqlCommand cmd = new SqlCommand(@"INSERT INTO Notifications(Title,Message,Type,SendTo)
                        VALUES(@Title,@Message,@Type,@SendTo); SELECT CAST(SCOPE_IDENTITY() AS int);", con, tx))
                    {
                        cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = title;
                        cmd.Parameters.Add("@Message", SqlDbType.NVarChar, -1).Value = message;
                        cmd.Parameters.Add("@Type", SqlDbType.NVarChar, 50).Value = ddlType.SelectedValue;
                        cmd.Parameters.Add("@SendTo", SqlDbType.NVarChar, 30).Value = sendTo;
                        notificationId = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    string recipients = audience == "Course Students"
                        ? @"SELECT DISTINCT u.UserId FROM Users u INNER JOIN CourseEnrollments e ON e.UserId=u.UserId WHERE u.Status='Active'"
                        : @"SELECT UserId FROM Users WHERE Status='Active'";
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO UserNotifications(UserId,NotificationId) SELECT UserId,@NotificationId FROM (" + recipients + ") r", con, tx))
                    { cmd.Parameters.Add("@NotificationId", SqlDbType.Int).Value = notificationId; cmd.ExecuteNonQuery(); }
                    tx.Commit(); pnlNotificationModal.Visible = false; lblResult.Text = "Notification sent to the selected audience."; txtTitle.Text = ""; txtMessage.Text = "";
                }
                catch (SqlException) { tx.Rollback(); lblResult.Text = "Unable to send the notification. Please try again."; }
                catch { tx.Rollback(); lblResult.Text = "Unable to send the notification. Please try again."; }
            }
        }
    }
}
