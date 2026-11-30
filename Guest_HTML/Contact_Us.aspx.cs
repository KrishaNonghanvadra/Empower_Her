using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Empower_Her_1
{
    public partial class Contact_Us : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnSendMessage_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                using (SqlCommand cmd = new SqlCommand("INSERT INTO ContactMessages(FullName,Email,Subject,Message) VALUES(@Name,@Email,@Subject,@Message)", con))
                {
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = txtName.Text.Trim();
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = txtEmail.Text.Trim();
                    cmd.Parameters.Add("@Subject", SqlDbType.NVarChar, 200).Value = txtSubject.Text.Trim();
                    cmd.Parameters.Add("@Message", SqlDbType.NVarChar, -1).Value = txtMessage.Text.Trim();
                    con.Open(); cmd.ExecuteNonQuery();
                }
                lblSuccessMessage.Text = "Your message has been sent successfully! Thank you for contacting us.";
                txtName.Text = txtEmail.Text = txtSubject.Text = txtMessage.Text = "";
            }
            catch (SqlException) { lblSuccessMessage.Text = "Unable to send your message right now. Please try again later."; }
        }
    }
}
