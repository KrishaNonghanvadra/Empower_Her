using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Empower_Her_1
{
    public partial class Testimonials : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            using (SqlConnection con = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand("SELECT DisplayName,ISNULL(Location,'') Location,Feedback,Rating FROM Testimonials WHERE Status='Approved' ORDER BY CreatedOn DESC", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable table = new DataTable(); da.Fill(table); table.Columns.Add("Stars", typeof(string));
                foreach (DataRow row in table.Rows)
                {
                    int rating = row["Rating"] == DBNull.Value ? 0 : Convert.ToInt32(row["Rating"]);
                    row["Stars"] = new string('★', rating) + new string('☆', 5 - rating);
                }
                pnlNoTestimonials.Visible = table.Rows.Count == 0;
                rptTestimonials.DataSource = table; rptTestimonials.DataBind();
            }
        }
    }
}
