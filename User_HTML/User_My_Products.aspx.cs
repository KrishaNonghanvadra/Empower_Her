
using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Empower_Her_1.User_HTML
{
    public partial class User_My_Products : Page
    {
        // ----------------------------------------------------------------
        // PAGE LOAD
        // ----------------------------------------------------------------
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindProducts();
            }
        }

        // ----------------------------------------------------------------
        // LOAD PRODUCTS FROM DATABASE FOR THE LOGGED-IN USER
        // ----------------------------------------------------------------
        private void BindProducts()
        {
            int sellerId = GetSessionUserId();

            if (sellerId <= 0)
            {
                lblMessage.Text    = "⚠ Please log in to see your products.";
                pnlNoProducts.Visible = false;
                return;
            }

            string search = "%" + txtSearch.Text.Trim() + "%";

            using (SqlConnection con = DBConnection.GetConnection())
            {
                string sql = @"
                    SELECT ProductId, ProductName, Category,
                           Price, Status,
                           ISNULL(ImageUrl, '') AS ImageUrl
                    FROM   Products
                    WHERE  SellerId = @SellerId
                    AND  ( ProductName LIKE @Search
                           OR Category LIKE @Search
                           OR Status   LIKE @Search )
                    ORDER BY CreatedOn DESC";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@SellerId", sellerId);
                    cmd.Parameters.AddWithValue("@Search",   search);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count == 0)
                        {
                            pnlNoProducts.Visible = true;
                            rptProducts.DataSource = null;
                        }
                        else
                        {
                            pnlNoProducts.Visible = false;
                            rptProducts.DataSource = dt;
                        }

                        rptProducts.DataBind();
                    }
                }
            }
        }

        // ----------------------------------------------------------------
        // SEARCH
        // ----------------------------------------------------------------
        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            BindProducts();
        }

        // ----------------------------------------------------------------
        // REPEATER ITEM COMMAND – Edit / Delete
        // ----------------------------------------------------------------
        protected void rptProducts_ItemCommand(
            object source, RepeaterCommandEventArgs e)
        {
            int productId;

            if (!int.TryParse(
                    e.CommandArgument.ToString(), out productId))
                return;

            if (e.CommandName == "EditProduct")
            {
                // Redirect to Add Product page in edit mode
                Response.Redirect(
                    "User_Add_Product.aspx?id=" + productId);
            }
            else if (e.CommandName == "DeleteProduct")
            {
                DeleteProduct(productId);
            }
        }

        // ----------------------------------------------------------------
        // DELETE PRODUCT
        // ----------------------------------------------------------------
        private void DeleteProduct(int productId)
        {
            int sellerId = GetSessionUserId();

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    // Only delete if this seller owns the product
                    string sql = @"
                        DELETE FROM Products
                        WHERE ProductId = @ProductId
                        AND   SellerId  = @SellerId";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@ProductId", productId);
                        cmd.Parameters.AddWithValue("@SellerId",  sellerId);
                        con.Open();

                        int rows = cmd.ExecuteNonQuery();

                        lblMessage.Text = rows > 0
                            ? "✔ Product deleted successfully."
                            : "⚠ Product not found or already removed.";
                    }
                }

                BindProducts();
            }
            catch (SqlException ex)
            {
                lblMessage.Text = "Database error: " + ex.Message;
            }
        }

        // ----------------------------------------------------------------
        // HELPER – get UserId from session (returns 0 if not logged in)
        // ----------------------------------------------------------------
        private int GetSessionUserId()
        {
            object raw = Session["UserId"];

            if (raw == null)
                return 0;

            int id;
            return int.TryParse(raw.ToString(), out id) ? id : 0;
        }
    }
}