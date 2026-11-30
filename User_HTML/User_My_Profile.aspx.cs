using Empower_Her_1.Database;
using System;
using System.Data.SqlClient;
using System.Linq;

namespace Empower_Her_1.User_HTML
{
    public partial class User_My_Profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadProfile();
        }

        private void LoadProfile()
        {
            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(@"SELECT FullName, Email, MobileNumber, VillageCity, State, AboutMe, JoinedOn
                FROM Users WHERE UserId=@Id AND Status='Active'", con))
            {
                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(Session["UserId"]));
                con.Open(); using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) { Response.Redirect("~/Guest_HTML/Login.aspx", true); return; }
                    litName.Text = Server.HtmlEncode(Convert.ToString(r["FullName"]));
                    litEmail.Text = Server.HtmlEncode(Convert.ToString(r["Email"]));
                    litMobile.Text = Server.HtmlEncode(Convert.ToString(r["MobileNumber"]));
                    string city = Convert.ToString(r["VillageCity"]), state = Convert.ToString(r["State"]);
                    litLocation.Text = Server.HtmlEncode(string.Join(", ", new[] { city, state }.Where(x => !string.IsNullOrWhiteSpace(x))));
                    litAbout.Text = Server.HtmlEncode(Convert.ToString(r["AboutMe"]));
                    litJoined.Text = Convert.ToDateTime(r["JoinedOn"]).ToString("dd MMMM yyyy");
                }
            }
        }
    }
}
