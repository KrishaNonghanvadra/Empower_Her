
using Empower_Her_1.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Web.UI;

namespace Empower_Her_1.User_HTML
{
    public partial class User_Add_Product : Page
    {
        // ProductId being edited (0 = add mode)
        private int EditProductId
        {
            get
            {
                int id;
                return int.TryParse(
                    Request.QueryString["id"], out id) ? id : 0;
            }
        }

        // ----------------------------------------------------------------
        // PAGE LOAD
        // ----------------------------------------------------------------
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // If editing an existing product, switch to Edit mode UI
                if (EditProductId > 0)
                {
                    lblPageTitle.Text    = "Edit Product";
                    lblPageSubtitle.Text = "Update the details of your product below.";
                    btnAddProduct.Text   = "Update Product";

                    LoadProductForEdit(EditProductId);
                }
            }
        }

        // ----------------------------------------------------------------
        // LOAD PRODUCT FOR EDITING
        // ----------------------------------------------------------------
        private void LoadProductForEdit(int productId)
        {
            int sellerId = GetSessionUserId();

            using (SqlConnection con = DBConnection.GetConnection())
            {
                // Only allow the seller who owns the product to edit it
                string sql = @"
                    SELECT ProductName, Category, Price, Description
                    FROM   Products
                    WHERE  ProductId = @ProductId
                    AND    SellerId  = @SellerId";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ProductId", productId);
                    cmd.Parameters.AddWithValue("@SellerId",  sellerId);
                    con.Open();

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            txtProductName.Text = r["ProductName"].ToString();
                            txtPrice.Text       = Convert.ToDecimal(
                                r["Price"]).ToString("0.00",
                                    CultureInfo.InvariantCulture);
                            txtDescription.Text = r["Description"].ToString();

                            // Set category drop-down
                            string cat = r["Category"].ToString();
                            if (ddlCategory.Items.FindByValue(cat) != null)
                                ddlCategory.SelectedValue = cat;
                        }
                        else
                        {
                            lblErrorMessage.Text =
                                "Product not found or you do not have " +
                                "permission to edit it.";
                        }
                    }
                }
            }
        }

        // ----------------------------------------------------------------
        // ADD / UPDATE BUTTON CLICK
        // ----------------------------------------------------------------
        protected void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            // Clear messages from a previous attempt
            lblSuccessMessage.Text = "";
            lblErrorMessage.Text   = "";

            // ---- Get the logged-in user ID --------------------------------
            int sellerId = GetSessionUserId();

            if (sellerId <= 0)
            {
                lblErrorMessage.Text = "⚠ You must be logged in to add a product.";
                return;
            }

            // ---- Read form values -----------------------------------------
            string name        = txtProductName.Text.Trim();
            string category    = ddlCategory.SelectedValue;
            string description = txtDescription.Text.Trim();

            decimal price;
            if (!decimal.TryParse(
                    txtPrice.Text.Trim(),
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out price) || price < 0)
            {
                lblErrorMessage.Text = "⚠ Please enter a valid price.";
                return;
            }

            // ---- Handle optional image upload -----------------------------
            string imageUrl = null;

            if (fuProductImage.HasFile)
            {
                if (fuProductImage.PostedFile.ContentLength > 10 * 1024 * 1024)
                {
                    lblErrorMessage.Text = "⚠ Product images must be 10 MB or smaller.";
                    return;
                }

                string ext = Path.GetExtension(
                    fuProductImage.FileName).ToLower();

                string[] allowed = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                bool valid = Array.Exists(allowed, x => x == ext);

                if (!valid)
                {
                    lblErrorMessage.Text = "⚠ Only JPG, PNG, GIF or WEBP images are allowed.";
                    return;
                }

                // Save file to ~/User_Images/Products/
                string folder = Server.MapPath("~/User_Images/Products/");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString("N") + ext;
                string fullPath = Path.Combine(folder, fileName);

                fuProductImage.SaveAs(fullPath);
                imageUrl = "~/User_Images/Products/" + fileName;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    if (EditProductId > 0)
                    {
                        // ---- UPDATE existing product ------------------
                        string sql = @"
                            UPDATE Products
                            SET ProductName = @Name,
                                Category    = @Category,
                                Description = @Description,
                                Price       = @Price"
                            + (imageUrl != null ? ", ImageUrl = @ImageUrl" : "") +
                            @" WHERE ProductId = @ProductId
                               AND   SellerId  = @SellerId";

                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            AddProductParams(
                                cmd, name, category, description,
                                price, imageUrl, sellerId);
                            cmd.Parameters.AddWithValue("@ProductId", EditProductId);

                            cmd.ExecuteNonQuery();
                        }

                        // Redirect back to My Products
                        Response.Redirect("User_My_Products.aspx");
                    }
                    else
                    {
                        // ---- INSERT new product ----------------------
                        string sql = @"
                            INSERT INTO Products
                                (ProductName, Category, Description,
                                 Price, ImageUrl, SellerId, Status)
                            VALUES
                                (@Name, @Category, @Description,
                                 @Price, @ImageUrl, @SellerId, 'Pending')";

                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            AddProductParams(
                                cmd, name, category, description,
                                price, imageUrl, sellerId);

                            cmd.ExecuteNonQuery();
                        }

                        // Redirect to My Products after a successful add
                        Response.Redirect("User_My_Products.aspx");
                    }
                }
            }
            catch (SqlException ex)
            {
                lblErrorMessage.Text = "Database error: " + ex.Message;
            }
        }

        // ----------------------------------------------------------------
        // HELPER – add common SQL parameters
        // ----------------------------------------------------------------
        private void AddProductParams(
            SqlCommand cmd,
            string name,
            string category,
            string description,
            decimal price,
            string imageUrl,
            int sellerId)
        {
            cmd.Parameters.Add("@Name",        SqlDbType.NVarChar, 150).Value = name;
            cmd.Parameters.Add("@Category",    SqlDbType.NVarChar, 100).Value = category;
            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value  =
                (object)description ?? DBNull.Value;

            cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = price;
            cmd.Parameters["@Price"].Precision = 10;
            cmd.Parameters["@Price"].Scale     = 2;

            cmd.Parameters.Add("@ImageUrl", SqlDbType.NVarChar, 500).Value =
                (object)imageUrl ?? DBNull.Value;

            cmd.Parameters.Add("@SellerId", SqlDbType.Int).Value = sellerId;
        }

        // ----------------------------------------------------------------
        // HELPER – get UserId from session (returns 0 if not logged in)
        // ----------------------------------------------------------------
        private int GetSessionUserId()
        {
            object raw = Session["UserId"];
            if (raw == null) return 0;
            int id;
            return int.TryParse(raw.ToString(), out id) ? id : 0;
        }
    }
}
